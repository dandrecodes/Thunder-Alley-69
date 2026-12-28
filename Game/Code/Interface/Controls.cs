using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    readonly record struct Target(Rect2 Bounds,string Label,Action Action,Key Key,bool Primary);
    sealed record Dialog(string Title,string Description,string Accept,Action Action,bool Caution);
    readonly List<Target> _buttons=[];
    Dialog? _dialog;
    string _focus="",_hover="",_pressed="",_toast="";
    double _until;
    bool _pad,_keyboard,_dragging;
    Vector2 _pointer=new(-128,-128);
    double _dragLength;
    Action? _escape;
    Action<int>? _turn;
    readonly Dictionary<Key,Action> _shortcuts=[];
    static readonly Color Over=ColorOf("3c453f");
    static readonly Color Active=ColorOf("39615c");
    static readonly Color ButtonColor=ColorOf("292d2c");
    bool Hot(Rect2 area,string name)=>_keyboard?_focus==name:area.HasPoint(_pointer);
    bool Hit(Rect2 area,string name,Action? act,Key key=Key.None,bool primary=false)
    {
        if(act==null)return false;
        _buttons.Add(new(area,name,act,key,primary));
        if(!Hot(area,name))return false;
        _hover=name;
        return true;
    }
    void Shortcut(Key key,Action act)=>_shortcuts[key]=act;
    void Button(Rect2 area,string label,Action? act,Key key=Key.None,bool primary=false,bool active=false,
        string id="",int size=23,bool dark=false,bool danger=false,Color? disabledInk=null,string padKey="")
    {
        if(id=="")id=label;
        bool enabled=act!=null,hot=Hit(area,id,act,key,primary);
        Color background=primary?Amber:active?Active:dark?Panel:ButtonColor;
        if(danger)background=ColorOf("b84530");
        if(hot)background=primary?ColorOf("ffdb86"):danger?ColorOf("e36c50"):Over;
        if(_pressed==id)background=Active;
        var color=enabled?(primary&&!danger?Dark:Cream):disabledInk??Dim;
        var note=enabled?(primary&&!danger?Dark:hot?Cream:Gold):Dim;
        Fill(area,enabled?background:ColorOf("252727"),5,dark?4:0);
        if(hot||active)RuleAt(area.Position.X+3,area.End.Y-3,area.Size.X-6,hot?Gold:Teal,3);
        float height=area.Size.Y;
        bool show=key!=Key.None && !_pad;
        var keyText=ShortKey(key);
        if(_pad&&(hot||padKey!="")) {keyText=padKey!=""?padKey:"A";show=true;}
        if(show) {
            float kw=Math.Max(24,Width(keyText,18,Bold)+12);
            Rect2 badge=R(area.Position.X+12,area.Position.Y+(height-25)*.5,kw,25);
            Fill(badge,Opacity(note,.136f),3); Centered(keyText,badge.Position.X,badge.Position.Y+.5,badge.Size.X,18,note,Bold);
            Text(label,badge.End.X+10,area.Position.Y+(height-1.24*size)*.5,size,color,Medium,area.Size.X-kw-32);
        } else Centered(label,area.Position.X+8,area.Position.Y+(height-1.24*size)*.5,area.Size.X-16,size,color,Medium);
    }
    void Cmd(double x,double y,double w,string text,Key key,Action? act,bool main=false,int size=22,bool selected=false)
        =>Button(R(x,y,w,49),text,act,key,main,selected,size:size,dark:true);
    void BackButton(Action act,string title="Back",double x=26,double y=827,double w=145)
    {
        _escape=act;Cmd(x,y,w,title,Key.Escape,act);
    }
    void ArrowButtons(double x,double top,int count,int i,Action<int> move,double width=178)
    {
        if(count<2)return;
        _turn=move;
        Button(R(x,top,43,40),"‹",()=>move(-1),id:"previous",size:30);
        Centered($"{i+1} / {count}",x+48,top+6,width-96,22,Cream);
        Button(R(x+width-43,top,43,40),"›",()=>move(1),id:"next",size:30);
        Shortcut(Key.Pageup,()=>move(-1));
        Shortcut(Key.Pagedown,()=>move(1));
    }
    void Confirm(string title,string detail,string label,Action act,bool warning=false)
    {
        _dialog=new(title,detail,label,act,warning);
        _focus="Cancel"; ResetBindings();
    }
    void CloseDialog() { _dialog=null; _focus=""; ResetBindings(); }
    void OverlayDialog(Dialog d)
    {
        ResetBindings(false);
        Fill(Full,new Color(.013f,.021f,.02f,.67f)); Fill(R(477,284,646,332),Coal,9,20);
        RuleAt(502,286,596,d.Caution?Alert:Amber,4);
        Text(d.Title,515,315,40,Cream,Bold,570);
        Paragraph(d.Description,515,386,570,24,Faint,Body,4);
        void Go() {CloseDialog();d.Action();}
        Button(R(514,533,228,54),"Cancel",CloseDialog,Key.Escape);
        Button(R(754,533,332,54),d.Accept,Go,Key.Enter,true,danger:d.Caution);
        _escape=CloseDialog;
    }
    void Tell(string message,double duration=3.3)
    {
        if(message.Length==0)return;
        _toast=message; _until=_time+duration;QueueRedraw();
    }
    void DrawMessage()
    {
        if(_time>=_until || _toast=="")return;
        double w=Math.Min(996,Math.Max(176,Width(_toast,24,Medium)+58));
        float y=_screen is Page.Book or Page.Ledger?144:_screen==Page.MyAds?24:104;
        Fill(R(800-w*.5,y,w,50),Coal,5,8);
        Bar(800-w*.5+8,y+9,32,Amber,4);
        Centered(_toast,800-w*.5+19,y+10,w-37,24,Cream,Medium);
    }
    void ResetBindings(bool draw=true)
    {
        _buttons.Clear(); _shortcuts.Clear(); _turn=null;_escape=null;_hover="";
        if(draw){_pressed="";QueueRedraw();}
    }
    void MoveFocus(Vector2 direction)
    {
        if(_buttons.Count==0)return;
        var origin=_buttons.FirstOrDefault(b=>b.Label==(_keyboard||_tip!=null&&_hover==""?_focus:_hover));
        _keyboard=true;
        var best=_buttons.FirstOrDefault(b=>b.Primary);
        if(best.Action==null)best=_buttons[0];
        if(origin.Action!=null){
            float score=99999;
            best=origin;
            foreach(var b in _buttons) {
                var offset=b.Bounds.GetCenter()-origin.Bounds.GetCenter();
                float forward=offset.Dot(direction);
                if(forward<4)continue;
                float cross=Math.Abs(offset.Cross(direction));
                float weight=forward+cross*3.24f+cross*cross/(forward+20);
                if(weight<score){score=weight;best=b;}
            }
        }
        _focus=best.Label;QueueRedraw();
    }
    void Use(Action? a)
    {
        if(a==null)return;
        var game=_game;
        int cash=game.Cash,plays=_sounds.Plays;
        var page=_screen;
        var bay=_garage;
        bool hood=bay?.Hood==true,trunk=bay?.Trunk==true,door=bay?.Door==true,passenger=bay?.Passenger==true;
        a();
        QueueRedraw();
        // A specific effect takes the place of the ordinary button click.
        if(_sounds.Plays!=plays)return;
        if(game==_game&&cash!=game.Cash) {
            _sounds.Play(Cue.CashRegisterBell);
            return;
        }
        if(page==_screen&&bay!=null&&bay==_garage&&page is Page.Garage or Page.Showroom or Page.Seller or Page.Paint) {
            if(hood!=bay.Hood) {_sounds.Play(bay.Hood?Cue.HoodLatchOpen:Cue.HoodSlam);return;}
            if(trunk!=bay.Trunk) {_sounds.Play(bay.Trunk?Cue.TrunkLatchOpen:Cue.TrunkSlam);return;}
            if(door!=bay.Door||passenger!=bay.Passenger) {
                bool opened=door!=bay.Door?bay.Door:bay.Passenger;
                _sounds.Play(opened?Cue.CarDoorOpen:Cue.CarDoorClose);
                return;
            }
        }
        _sounds.Play(Cue.MenuButtonClick);
    }
    void Press(Key key,bool repeat=false)
    {
        if(_busy>0)return;
        if(key==Key.F11) { if(!repeat)Fullscreen();return; }
        if(_tip==null&&_dialog==null&&key is Key.F2 or Key.F3 or Key.F4 or Key.F5) {
            if(!repeat)RadioKey(key);
            return;
        }
        if(key==Key.Escape) {if(!repeat) Use(_escape);return;}
        if(_tip==null&&_screen==Page.Run) { if(!repeat)DriveKey(key);return; }
        if(_shortcuts.TryGetValue(key,out var act)) {
            if(!repeat || key is Key.Left or Key.Right or Key.A or Key.D or Key.Minus or Key.Equal) Use(act);
            return;
        }
        if(key is Key.Left or Key.Right or Key.Up or Key.Down) {
            if(_turn!=null && key is Key.Left or Key.Right && !_pad) { _turn(key==Key.Left?-1:1);QueueRedraw();return; }
            MoveFocus(key switch{Key.Left=>Vector2.Left,Key.Right=>Vector2.Right,Key.Up=>Vector2.Up,_=>Vector2.Down});return;
        }
        if(repeat)return;
        if(key==Key.Tab) {
            _keyboard=true;int i=_buttons.FindIndex(b=>b.Label==_focus);
            if(_buttons.Count>0) _focus=_buttons[(i+1)%_buttons.Count].Label;
            QueueRedraw();return;
        }
        if(key is Key.Enter or Key.KpEnter) {
            var current=_keyboard?_buttons.FirstOrDefault(b=>b.Label==_focus):default;
            if(current.Action==null)current=_buttons.FirstOrDefault(b=>b.Primary);
            if(current.Action!=null){Use(current.Action);return;}
        }
        if(key!=Key.None)Use(_buttons.LastOrDefault(b=>b.Key==key).Action);
    }
    int PadId=>Input.GetConnectedJoypads() is {Count:>0} pads?pads[0]:0;
    double ControlAxis(JoyAxis axis)=>Input.GetJoyAxis(PadId,axis);
    bool Held(Key k)=>Input.IsKeyPressed(k);
    public override void _Input(InputEvent input)
    {
        if(_trip!=null||_wash!=null) {
            if(input is InputEventKey {Pressed:true,Echo:false,Keycode:Key.Escape or Key.Space or Key.Enter or Key.KpEnter}
                or InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Left}
                or InputEventJoypadButton {Pressed:true,ButtonIndex:JoyButton.A or JoyButton.B}) {
                if(_wash!=null)_wash.Skip=true;
                else _trip!.Skip();
            }
            GetViewport().SetInputAsHandled();
            return;
        }
        if(_review || _busy>0 || _game==null)return;
        if(_yard!=null && YardInput(input))return;
        switch(input) {
            case InputEventMouseMotion motion:
                _pointer=motion.Position;
                if(motion.Relative.LengthSquared()>.003f){_keyboard=_pad=false;}
                if(_dragging) {
                    _dragLength+=motion.Relative.Length();
                    if(_dragLength>4) {
                        if(_table!=null)_table.Orbit(motion.Relative.X*.0065f,motion.Relative.Y*.0048f);
                        else _garage?.Orbit(motion.Relative.X*.0065f,motion.Relative.Y*.0045f);
                    }
                }
                QueueRedraw();break;
            case InputEventMouseButton mouse:
                _keyboard=_pad=false;_pointer=mouse.Position;
                var over=_buttons.LastOrDefault(b=>b.Bounds.HasPoint(_pointer));
                if(mouse.ButtonIndex==MouseButton.Left) {
                    if(mouse.Pressed) {
                        _dragging=over.Action==null&&CanOrbit;_dragLength=0;
                        _pressed=over.Label??"";
                    } else {
                        _dragging=false;
                        if(_dragLength<4&&_pressed==over.Label)Use(over.Action);
                        _pressed="";
                    }
                }
                if(mouse.ButtonIndex==MouseButton.Right&&mouse.Pressed)Press(Key.Escape);
                if(mouse.ButtonIndex is MouseButton.WheelDown or MouseButton.WheelUp && mouse.Pressed) {
                    int step=mouse.ButtonIndex==MouseButton.WheelDown?1:-1;
                    if(_tip==null&&!_radioOpen&&_table!=null&&over.Action==null)_table.Zoom=Math.Clamp(_table.Zoom+.084*step,.58,1.612);
                    else if(CanOrbit&&over.Action==null&&_garage!=null)
                        _garage.Distance=Math.Clamp(_garage.Distance+step*.082f,.43f,1.52f);
                    else _turn?.Invoke(step);
                }
                QueueRedraw();break;
            case InputEventKey k when k.Pressed:
                _pad=false;Press(k.Keycode,k.Echo);break;
            case InputEventJoypadMotion stick when _screen==Page.Run && Math.Abs(stick.AxisValue)>.2:
                _pad=true;break;
            case InputEventJoypadButton joy when joy.Pressed:
                _pad=true;
                switch(joy.ButtonIndex) {
                    case JoyButton.DpadUp when _screen==Page.Run&&_tip==null:Press(Key.F3);break;
                    case JoyButton.DpadRight when _screen==Page.Run&&_tip==null:Press(Key.F4);break;
                    case JoyButton.DpadDown when _screen==Page.Run&&_tip==null:Press(Key.F5);break;
                    case JoyButton.A:Press(Key.Enter);break;
                    case JoyButton.B:Press(Key.Escape);break;
                    case JoyButton.X:Press(Key.X);break;
                    case JoyButton.Y:Press(Key.Y);break;
                    case JoyButton.DpadDown:MoveFocus(Vector2.Down);break;
                    case JoyButton.DpadUp:MoveFocus(Vector2.Up);break;
                    case JoyButton.DpadLeft:MoveFocus(Vector2.Left);break;
                    case JoyButton.DpadRight:MoveFocus(Vector2.Right);break;
                    case JoyButton.LeftShoulder:if(_turn!=null){_turn(-1);QueueRedraw();}else Press(Key.Q);break;
                    case JoyButton.RightShoulder:if(_turn!=null){_turn(1);QueueRedraw();}else Press(Key.E);break;
                    case JoyButton.Start:Press(Key.Escape);break;
                    case JoyButton.Back:Press(Key.M);break;
                }
                break;
        }
    }
}
