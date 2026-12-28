using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    WreckingYard? _yard;
    SalvagePull? _pull;
    SalvagePull?[] _picks=[];
    int _pick;
    bool _yardFocused=true,_waitForW;
    bool YardActive=>_yardFocused&&!_radioOpen&&_tip==null&&_dialog==null&&_busy==0;
    void WalkYard()
    {
        Transition("Opening the gate at Alameda Auto Wrecking…",()=>{
            CloseShop();
            SetPage(Page.Yard);
            bool fresh=_game.Salvage==null;
            _yard=new WreckingYard(this,_game);
            _waitForW=Held(Key.W);
            if(fresh)Save();
        });
    }
    void CloseYard()
    {
        YardCursor(false);
        _sounds.StopBuzz();
        _yard!.Root.Free();
        _yard=null;_pull=null;_picks=[];
    }
    void YardCursor(bool grab)
    {
        if(_qa)return;
        var mode=grab?Input.MouseModeEnum.Captured:Input.MouseModeEnum.Visible;
        if(Input.MouseMode!=mode)Input.MouseMode=mode;
    }
    bool YardInput(InputEvent ev)
    {
        if(!YardActive)return false;
        var yard=_yard!;
        if(yard.Walking) {
            if(ev is InputEventMouseMotion motion) {
                var turn=motion.ScreenRelative;
                if(turn.LengthSquared()>.01f) {
                    _pad=_keyboard=false;
                    yard.Look(turn.X*.00252f,turn.Y*.00252f);
                }
                return true;
            }
            if(ev is InputEventMouseButton {ButtonIndex:MouseButton.Left} click) {
                _pad=false;
                if(click.Pressed)Use(YardAction);
                return true;
            }
            if(ev is InputEventJoypadMotion stick && Math.Abs(stick.AxisValue)>.25)_pad=true;
        } else if(yard.Inspecting && _pull==null && ev is InputEventJoypadButton {Pressed:true} press
            && press.ButtonIndex is JoyButton.DpadUp or JoyButton.DpadDown or JoyButton.DpadLeft or JoyButton.DpadRight) {
            _pad=true;
            CyclePick(press.ButtonIndex is JoyButton.DpadUp or JoyButton.DpadLeft?-1:1);
            return true;
        }
        return false;
    }
    void TickYard(float dt)
    {
        var yard=_yard!;
        YardCursor(yard.Walking && YardActive);
        if(!Held(Key.W))_waitForW=false;
        if(!YardActive) {yard.Stop();_sounds.StopBuzz();return;}
        if(yard.Walking) {
            static float Stick(double value)=>(float)(Math.Sign(value)*Math.Max(0,Math.Abs(value)-.18)/.82);
            int Axis(Key positive,Key negative)=>(Held(positive)?1:0)-(Held(negative)?1:0);
            yard.Look((Axis(Key.Right,Key.Left)+Stick(ControlAxis(JoyAxis.RightX)))*2.12f*dt,
                (Axis(Key.Down,Key.Up)+Stick(ControlAxis(JoyAxis.RightY)))*1.53f*dt);
            var move=new Vector2(Axis(Key.D,Key.A)+Stick(ControlAxis(JoyAxis.LeftX)),
                Axis(Key.S,Key.W)+(_waitForW?1:0)+Stick(ControlAxis(JoyAxis.LeftY)));
            int steps=yard.Steps;
            yard.Move(dt,move,Held(Key.Shift)||Input.IsJoyButtonPressed(PadId,JoyButton.LeftStick));
            if(yard.Steps!=steps)_sounds.Play(yard.Steps%2==1?Cue.YardStepLeft:Cue.YardStepRight);
        }
        yard.Update(dt,_pull?.Job);
        _sounds.NeonBuzz(yard.Neon.Transformer,yard.Neon.BuzzAt(yard.Camera.GlobalPosition));
        QueueRedraw();
    }
    void LeaveYard()=>Market(Source.Yard);
    void YardAction()
    {
        var yard=_yard!;
        if(!yard.Walking)return;
        yard.Move(0,default,false);
        if(yard.AtCounter) {LeaveYard();return;}
        if(yard.Facing<0){Tell("Walk up to the front of a numbered car and face the hood.",2.6);return;}
        yard.Open();
        _sounds.Play(Cue.HoodLatchOpen);
        YardCursor(false);
        _focus="";_keyboard=false;
        ResetBindings();
        PickList();
    }
    void PickList()
    {
        var car=_yard!.Auto.Car;
        _picks=SalvageLot.Parts.Select(slot=>car.Fitted.ContainsKey(slot)?new SalvagePull(car,slot):null).ToArray();
        _pick=Math.Max(0,Array.FindIndex(_picks,p=>p!=null));
    }
    void CyclePick(int amount)
    {
        for(int j=1;j<=_picks.Length;j++) {
            int i=Wrap(_pick+amount*j,_picks.Length);
            if(_picks[i]!=null) {_pick=i;break;}
        }
        _keyboard=false;_focus="";
        QueueRedraw();
    }
    void YardBack()
    {
        var yard=_yard!;
        if(_pull!=null) {
            _pull=null;yard.ClearParts();yard.Auto.Appearance();
            var old=_pick;
            PickList();_pick=old;
            Tell("Parts back in place. No charge.",2.2);
        } else {
            yard.Close();
            _sounds.Play(Cue.HoodSlam);
            _picks=[];
        }
        _focus="";_keyboard=false;
        ResetBindings();
    }
    void BeginPull()
    {
        if(_picks[_pick] is not {} pick||_game.Cash<pick.Price)return;
        _pull=pick;_toast="";
        _lastBolt=-1;
        _yard!.Auto.Appearance(pick.Job);
        _focus="";_keyboard=false;
        ResetBindings();
    }
    Vector2 YardMark(WorkOrder job)
    {
        var pt=_yard!.Project(_yard.Auto.Target(job));
        return pt.IsFinite()?pt.Clamp(P(64,134),P(1014,754)):P(538,446);
    }
    void YardBolt()
    {
        if(_pull?.Job is not {Done:false} job)return;
        _toolAt=YardMark(job);_lastBolt=_time;_removing=job.Current.Remove;
        _sounds.Play(job.Fasten?Cue.SocketWrenchRatchet:Cue.MetalPartClunk);
        job.Advance();
        _yard!.Auto.Appearance(job);
        if(job.Done)_yard.ShowParts(_pull);
        _focus="";_keyboard=false;
        ResetBindings();
    }
    void PayWalt()
    {
        if(_pull is not {} pull)return;
        string note=pull.Items.Count==1?pull.Main.Spec.Name+" is on your shelf.":$"{pull.Items.Count} parts added to your shelf.";
        if(!Commit(_game.Collect(pull),note))return;
        _pull=null;
        _yard!.ClearParts();
        _yard.Auto.Appearance();
        _yard.SetTime(_game);
        PickList();
        _focus="";_keyboard=false;
        ResetBindings();
    }

    void DrawYard()
    {
        var yard=_yard!;
        if(yard.Walking)DrawAisle(yard);
        else if(yard.Inspecting)DrawUnderHood(yard);
        else _escape=yard.Close;
    }
    void DrawAisle(WreckingYard yard)
    {
        CashTag();
        Fill(R(27,669,215,205),Panel,6,5);
        Centered("PARTS COUNTER",31,676,206,17,Faint,Medium);
        var center=P(134,783);
        foreach(int s in new[]{-1,1})
            foreach(int row in new[]{-1,1})
                Fill(R(center.X+s*86-7,center.Y+row*33-29,14,58),Over,3);
        for(int i=0;i<yard.Donors.Count;i++) {
            var bay=yard.Bays[i];
            var p=center+P(bay.Center.X*8.3,bay.Center.Y*10.3);
            bool here=yard.Facing==i;
            bool gone=!SalvageLot.Parts.Any(yard.Donors[i].Car.Fitted.ContainsKey);
            DrawSetTransform(p,-bay.Yaw+WreckingYard.Side(i)*Mathf.Pi/2);
            Fill(R(-23,-14,46,28),here?Gold:gone?ButtonColor:Active,3);
            Centered(SalvageLot.Bay(i),-23,-13,46,19,here?Dark:gone?Dim:Cream,Bold);
            DrawSetTransform(default);
        }
        var you=center+P(yard.Feet.X*7.39,yard.Feet.Y*10.3);
        var ahead=new Vector2(-Mathf.Sin(yard.Yaw),-Mathf.Cos(yard.Yaw));
        DrawColoredPolygon([you+ahead*14,you+ahead.Rotated(2.27f)*9,you-ahead*3,you+ahead.Rotated(-2.27f)*9],Gold);
        bool target=yard.Facing>=0||yard.AtCounter;
        if(yard.Facing>=0) {
            var auto=yard.Donors[yard.Facing];
            var latch=auto.Root.ToGlobal(V(0,auto.Belt-.025,-auto.Model.Length*.0127+.279));
            var dot=yard.Camera.UnprojectPosition(latch);
            if(!yard.Camera.IsPositionBehind(latch) && R(28,28,1544,844).HasPoint(dot)) {
                DrawCircle(dot,12,Opacity(Dark,.68));
                DrawCircle(dot,11,Gold,false,2,true);
                DrawCircle(dot,4,Cream);
            }
        } else {
            DrawCircle(Center,4,Opacity(Dark,.62),false,3,true);
            DrawCircle(Center,3,target?Gold:Cream);
        }
        if(target) {
            int i=yard.Facing;
            string car=i<0?"Walt’s parts counter":SalvageLot.Bay(i)+"    "+yard.Donors[i].Model.Title;
            string key=_pad?"A":"E";
            float w=Math.Max(468,Width(car,30,Bold)+70);
            Fill(R(800-w/2,679,w,98),Panel,6,6);
            RuleAt(800-w/2+4,679,w-8,Gold,3);
            Centered(car,810-w/2,689,w-20,30,Cream,Bold);
            Centered(key+"    "+(i<0?"Browse the counter":"Open hood"),810-w/2,730,w-20,23,Gold,Medium);
        }
        string help=_pad?"Left stick   Walk       Right stick   Look       A   Inspect       B   Counter":
            "WASD   Walk       Shift   Hurry       Mouse or arrows   Look       E   Inspect       Esc   Counter";
        float wide=Width(help,21,Medium)+48;
        Fill(R(800-wide/2,823,wide,51),Panel,5,4);
        Centered(help,800-wide/2,834,wide,21,Cream,Medium);
        _escape=LeaveYard;
        Shortcut(Key.E,YardAction);
        Shortcut(Key.Enter,YardAction);
        Shortcut(Key.KpEnter,YardAction);
    }

    void DrawUnderHood(WreckingYard yard)
    {
        var car=yard.Auto.Car;
        Fill(R(1085,24,488,852),Panel,8,8);
        Text(SalvageLot.Bay(yard.Selected)+"    /    "+car.Engine.Short,1111,42,24,Gold,Bold,254);
        Right(_game.Time+"     "+Money(_game.Cash),1368,42,178,22,Cream,Medium);
        Text(car.Model.Title,1110,80,34,Cream,Bold,436);
        RuleAt(1111,135,435,Amber,3);
        var pick=_picks[_pick];
        if(_pull==null) {
            Text(_pad?"D-pad   Choose a part":"Choose a part",1111,151,21,Faint,Medium);
            Right("PRICE",1467,151,78,20,Faint,Bold);
            for(int i=0;i<_picks.Length;i++) {
                var entry=_picks[i];
                int row=i;
                var slot=SalvageLot.Parts[i];
                var y=193+i*64;
                var box=R(1105,y,448,58);
                bool hot=entry!=null && Hit(box,"Yard "+slot,()=>{_pick=row;_keyboard=false;});
                bool on=entry!=null&&i==_pick;
                Fill(box,on?Active:hot?Over:ButtonColor,4);
                Text(entry?.Main.Spec.Name??slot.Label(),1120,y+13,22,entry==null?Dim:Cream,Medium,259);
                if(entry!=null) {
                    var item=entry.Main;
                    Right(item.Reading,1384,y+16,92,18,ConditionInk(item),Medium);
                    Right(Money(entry.Price),1482,y+12,56,24,Gold,Bold);
                } else Right("Gone",1426,y+16,107,19,Dim,Medium);
                if(on)Bar(1105,y+5,48,Gold,4);
            }
            if(pick==null)Text("Nothing left to pull from this engine.",1111,627,24,Cream,Medium,436);
            else {
                _turn=CyclePick;
                Shortcut(Key.Up,()=>CyclePick(-1));Shortcut(Key.Down,()=>CyclePick(1));
                Shortcut(Key.Left,()=>CyclePick(-1));Shortcut(Key.Right,()=>CyclePick(1));
                for(int i=0;i<_picks.Length;i++) {
                    int n=i;
                    if(_picks[n]!=null)Shortcut((Key)((int)Key.Key1+n),()=>_pick=n);
                }
                var info=pick.Main.Spec;
                bool fits=_game.Active?.FitIssue(info)=="";
                string fit=PartFit(info);
                if(!fits && info.Slot==Slot.Carb && !fit.StartsWith("Fits your"))fit="Needs a "+info.Fit+"-barrel intake.";
                Text(fit,1111,595,23,fits?Teal:Gold,Medium,433);
                Right(Career.Duration(pick.Minutes),1382,632,162,21,Cream,Medium);
                Text("Time to remove",1112,632,21,Faint,Medium,224);
                string detail=pick.Items.Count==1?info.Details:
                    "Includes "+string.Join(" and ",pick.Items.Skip(1).Select(p=>p.Slot.Label().ToLowerInvariant()))+".";
                Paragraph(detail,1111,667,433,20,Faint,Body,2);
                bool enough=_game.Cash>=pick.Price;
                Button(R(1105,737,448,56),enough?"Pull part":"Short by "+Money(pick.Price-_game.Cash),enough?BeginPull:null,Key.E,true,id:"Pull part",padKey:"A");
            }
            BackButton(YardBack,"Close hood",1105,808,448);
            return;
        }

        var job=_pull.Job;
        Text(job.Done?"Ready to buy":job.Job,1111,162,32,Gold,Bold,432);
        if(job.Done) {
            Paragraph("Pay Walt to put these parts on your garage shelf. Cancel to leave them here.",1111,218,423,22,Cream,Body,4);
            Button(R(1105,737,448,56),"Pay "+Money(_pull.Price),PayWalt,Key.E,true,id:"Pay Walt",padKey:"A");
        } else {
            Text(job.Progress,1111,221,23,Teal,Medium,427);
            var step=job.Current;
            Meter(1111,265,425,(job.Stage+(float)job.Count/step.Count)/job.Steps.Count,Gold,5);
            string hint=step.Anchor=="Lift"?"Lift the part clear. You can still cancel before you pay.":step.Hint;
            Paragraph(hint,1111,303,421,23,Cream,Body,4);
            DrawTool(job,job.Action,yard);
            Text(_pad?"Press A to use the tool.":"Click the marked spot or press E.",1111,727,21,Faint,Medium,430);
        }
        Text("PARTS TO TAKE",1111,453,20,Faint,Bold);
        RuleAt(1111,492,430,Dim);
        int ix=0;
        foreach(var item in _pull.Items) {
            int y=509+ix++*41;
            Text(item.Spec.Name,1111,y,23,Cream,Medium,295);
            Right(item.Reading,1412,y+2,129,21,ConditionInk(item),Medium);
        }
        RuleAt(1111,641,430,Dim);
        Text(Career.Duration(_pull.Minutes),1111,659,26,Cream,Medium);
        Right("Total   "+Money(_pull.Price),1332,655,210,29,Gold,Bold);
        BackButton(YardBack,"Cancel",1105,808,448);
    }
}
