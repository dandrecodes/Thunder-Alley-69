using Godot;
using static System.Math;
namespace Bellflower;

public partial class Main
{
    PartsTable? _table;
    Part? _inspected;
    void CloseTable()
    {
        if(_table==null)return;
        _table.Root.Free();_table=null;
    }
    void OpenTable(Spec spec,Part? piece,string label,bool outside)
    {
        CloseTable();CloseShop();
        _inspected=piece;
        var owner=piece!=null&&_game.Active?.Fitted.GetValueOrDefault(spec.Slot)==piece?_game.Active:null;
        _table=new(this,spec,piece,label,Options.Quality,outside,owner,_game.CurrentLight);
    }
    void InspectPart(Spec spec,Part? piece)
    {
        SetPage(Page.PreviewPart);
        OpenTable(spec,piece,piece==null?Money(spec.Price):"",false);
    }
    void UpdateTable(double dt)
    {
        if(_table==null)return;
        double stick=ControlAxis(JoyAxis.RightX);
        double up=ControlAxis(JoyAxis.RightY);
        double x=(Held(Key.D)?1:0)-(Held(Key.A)?1:0)+(Abs(stick)>.127?stick:0);
        double y=(Held(Key.W)?1:0)-(Held(Key.S)?1:0)+(Abs(up)>.127?up:0);
        if(_dialog==null)_table.Orbit(x*dt*2.231,y*dt*1.35);
        _table.Update();
    }
    void TableKeys()
    {
        Cmd(800,823,230,"Reset view",Key.R,_table!.Reset);
        string help=_pad?"Right stick   Turn part":"Drag to turn     /     Scroll to zoom";
        Fill(R(28,199,344,44),Panel,5);
        Centered(help,42,207,318,20,Cream,Medium);
    }
    void ReturnToParts()
    {
        if(_inspected==null)ResumeStore();
        else { int shelf=_shelf;Bench(_slot);_shelf=shelf; }
    }
    void DrawPart()
    {
        var spec=_table!.Piece.Item;
        var part=_inspected;
        bool sale=part==null;
        bool fitted=!sale&&Owned.Fitted.GetValueOrDefault(spec.Slot)==part;
        string location=sale?"Bellflower Speed Shop":fitted?"On your car":"On your shelf";
        Plaque(spec.Name,location,w:Max(391,Width(spec.Name,32,Bold)+76));
        TableKeys();
        ShopHeader(spec.Slot.Label(),Mounting(spec));
        if(sale) {
            Text("RETAIL",1060,165,22,Gold,Bold);Text(Money(spec.Price),1060,207,40,Cream,Bold);
        } else {
            Text("CONDITION",1060,165,22,Gold,Bold);
            Text(part!.Reading,1060,207,36,ConditionInk(part),Bold);
            if(part.Visible)Meter(1061,273,480,part.Health,ConditionInk(part));
        }
        Text(spec.Name,1061,318,30,Cream,Bold,477);
        Paragraph(spec.Details,1061,378,477,23,Faint,Body,3);
        FitNote(spec,1061,488,481);
        if(part is {Visible:true}) {
            Paragraph(part.Health<.46?part.Slot.Fault()+".":"No major faults found.",1061,548,479,22,part.Health<.46?Alert:Teal,Body,3);
            Text($"{part.Miles:N1} mi    /    Rebuilds  {part.Rebuilds}",1061,630,22,Faint,Medium,480);
        }
        if(part!=null&&part.Check!=Check.Tested)Button(R(1061,697,480,53),"Bench test    /    5 min",()=>{
            part.Check=Check.Tested;
            _game.Spend(5);
            _table.Piece.RefreshWear();
            Save();
        },Key.I);
        if(sale) {
            bool funds=_game.Cash>=spec.Price;
            Button(R(1061,785,480,58),funds?"Buy and fit":"Short "+Money(spec.Price-_game.Cash),
                funds?()=>{if(Commit(_game.Buy(spec)))BeginWork(_game.Shelf[^1]);}:null,Key.E,funds);
        } else if(fitted)Button(R(1061,785,480,58),"Workbench",ReturnToParts,Key.E,true);
        else {
            bool fits=Owned.FitIssue(spec)==""&&part!.Health>0;
            Button(R(1061,785,480,58),fits?"Fit this part":"Workbench",fits?()=>BeginWork(part):ReturnToParts,Key.E,true);
        }
        BackButton(ReturnToParts,"Back",26,823,160);
    }
}
