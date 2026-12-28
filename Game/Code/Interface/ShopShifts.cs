using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    ShopShift? _shift;
    Page _shiftReturn;
    bool _shiftWall,_wrongPart;

    void StartShift()
    {
        _shiftReturn=_screen;
        _shiftWall=_screen==Page.Garage&&_garage!.AtWall;
        _wrongPart=false;
        _shift=new(_game);
        OpenJob(_shift.Order);
    }

    static void ShowShiftStep(Garage bay,WorkOrder job)
    {
        // Show whose car this is at the lift, then move in to the actual bolts.
        bool wide=job.Current.Anchor=="Jack";
        if(wide) {
            bay.Yaw=-1.04f;
            bay.Elevation=job.Stage==0?.107f:-.025f;
        }
        bay.Select(wide?Viewpoint.Outside:job.View,job);
    }

    void LeaveShift(bool paid)
    {
        _shift=null;
        _job=null;
        switch(_shiftReturn) {
            case Page.Garage:
                Home();
                if(_shiftWall&&!paid)GoToWall(_wall);
                break;
            case Page.Store:ResumeStore();break;
            case Page.City:CloseShop();City();break;
            default:CloseShop();Ledger();break;
        }
        if(!paid)Tell("Shift canceled. No time or money spent.");
    }

    void ShiftStep(Spec? choice=null)
    {
        if(_shift is not {} shift)return;
        var job=shift.Order;
        var at=MarkLocation();
        bool removing=job.Current.Remove,fasten=job.Fasten;
        if(!shift.Advance(choice)) {
            _wrongPart=choice!=null;
            return;
        }
        _wrongPart=false;
        _focus="";
        ResetBindings();
        if(!job.Done) {
            _toolAt=at;_lastBolt=fasten && job.Current.Anchor!="Jack"?_time:-1;_removing=removing;
            _sounds.Play(fasten?Cue.SocketWrenchRatchet:Cue.MetalPartClunk);
            ShowShiftStep(_garage!,job);
            return;
        }
        bool overnight=_game.OvernightShift;
        string result=shift.Finish();
        LeaveShift(result=="");
        if(result!=""){Tell(result);return;}
        if(Save())Tell($"{shift.Customer} paid you {Money(shift.Pay)}. "+(overnight?"A new Ledger is here.":_game.Time));
    }

    void DrawShift(ShopShift shift)
    {
        var job=shift.Order;
        // A paper job ticket stays in sight while the camera follows the tool.
        Fill(R(26,23,572,132),ColorOf("f6e7bf"),3,7);
        Text("BELLFLOWER  SPEED  SHOP",45,34,20,Pencil,Bold);
        Right($"NO. {shift.Number:0000}",406,35,172,19,Pencil,Type);
        RuleAt(45,62,533,Opacity(Rule,.65),1.5);
        Text($"{shift.Customer}    /    {job.Car.Model.Title}",45,67,28,Ink,Bold,532);
        Text("“"+shift.Quote+"”",45,102,24,Pen,Medium,532);
        string end=_game.OvernightShift?"8:00 AM  /  New Ledger":
            $"{Career.Duration(Career.ShiftMinutes)}   /   Finish at {Career.At(_game.Minutes+Career.ShiftMinutes)}";
        Plaque($"Shift pay   {Money(shift.Pay)}",end,1243,23,331,Teal);

        DrawTool(job,shift.NeedsPart?"Choose a part below":shift.Action);
        Fill(R(26,786,1276,89),Panel,6,6);
        Text($"STEP   {shift.Step}  /  {shift.Steps}",47,802,22,Gold,Bold,156);
        for(int i=0;i<shift.Steps;i++)
            RuleAt(48+150.0*i/shift.Steps,843,150.0/shift.Steps-6,i+1<shift.Step?Teal:i+1==shift.Step?Gold:Hairline,6);
        Bar(216,801,59,Hairline,2);
        if(shift.NeedsPart) {
            Text(_wrongPart?"Try the other part":"Fit the requested part",240,801,23,_wrongPart?Alert:Cream,Medium,268);
            Text("The shop supplies both.",240,833,19,Faint,Body,268);
            void Option(Spec part,double x,Key key,Key pad) {
                void Pick()=>ShiftStep(part);
                Button(R(x,802,368,56),part.Name,Pick,key,active:_wrongPart&&part==job.Replacement!.Spec,padKey:pad.ToString());
                Shortcut(pad,Pick);
            }
            Option(shift.Left,534,Key.Key1,Key.X);
            Option(shift.Right,917,Key.Key2,Key.Y);
        } else {
            string status=shift.Step==shift.Steps?$"Last step pays {Money(shift.Pay)}":
                shift.Step==1?"The shop supplies the parts":job.NewOn?job.Replacement!.Spec.Name+" in place":
                job.Fasten?"One action handles the whole set":shift.Action;
            Text(status,242,797,25,Cream,Medium,1032);
            Text(shift.Hint,242,833,21,Faint,Body,1032);
        }
        _escape=()=>LeaveShift(false);
        Button(R(1320,805,254,49),"Cancel shift",_escape,Key.Escape,dark:true,padKey:"B");
    }
}
