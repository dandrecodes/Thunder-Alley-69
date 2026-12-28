using Godot;
using static Bellflower.Shop;
using static Bellflower.ImpactZone;
namespace Bellflower;

public partial class Main
{
    bool _repairMode,_showRepair;
    ImpactZone _panel;

    void BodyRepairs()
    {
        _repairMode=true;
        _showRepair=false;
        _trial=Owned.Preview();
        var bay=Workshop(_trial);
        bay.Offset=.346f;
        SetPage(Page.Paint);
        InspectPanel(Owned.Panels.Count==0?Front:Owned.Panels.Worst);
    }

    void InspectPanel(ImpactZone zone)
    {
        if(_showRepair)ComparePanel();
        _panel=zone;
        var bay=_garage!;
        var model=_trial.Model;
        int x=zone is Front or Rear?0:zone is LeftFront or LeftRear or LeftDoor?-1:1;
        int z=zone is LeftDoor or RightDoor?0:zone is Front or LeftFront or RightFront?-1:1;
        bay.Yaw=zone switch {
            Front=>.16f, Rear=>2.978f, LeftDoor or RightDoor=>x*1.39f,
            _=>x*(z<0?.89f:2.25f)
        };
        bay.Elevation=z==0?.073f:.137f;
        bay.Distance=1;
        double door=bay.Auto.Nodes["DoorLeft"].Position.Z+.57;
        bay.InspectPoint=V(x*model.Width*.0103,bay.Auto.Belt*.748,
            z==0?door:z*model.Length*(x==0?.0116:.0095));
        bay.Update(0,true);
    }

    void ComparePanel()
    {
        _showRepair=!_showRepair;
        _trial.Panels=Owned.Panels.Copy();
        if(_showRepair)_trial.Panels.Straighten(_panel);
        _garage!.Auto.ShowDamage(_trial.Panels);
    }

    void PayForBody(ImpactZone? zone)
    {
        if(!Commit(_game.RepairBody(zone)))return;
        if(Owned.Panels.Count==0)Home();
        else {
            _showRepair=false;
            _trial.Panels=Owned.Panels.Copy();
            InspectPanel(Owned.Panels.Worst);
        }
        Tell(zone is {} z?BodyDamage.Label(z)+" repaired.":"Body repairs complete.");
    }

    void DrawRepairs()
    {
        var body=Owned.Panels;
        ShopHeader("Body repairs",Owned.Model.Title);
        Text("PANEL",1064,150,18,Amber,Bold);
        Text("DAMAGE",1305,150,18,Amber,Bold);
        Right("COST",1450,150,90,18,Amber,Bold);
        var zones=BodyDamage.Zones;
        _turn=step=>InspectPanel(zones[Wrap((int)_panel+step,zones.Length)]);
        for(int i=0;i<zones.Length;i++) {
            var zone=zones[i];
            int y=182+i*50;
            var area=R(1059,y,487,46);
            string name=BodyDamage.Label(zone);
            bool hot=Hit(area,name,()=>InspectPanel(zone));
            bool selected=_panel==zone,clear=body[zone]==0;
            var ink=clear?Faint:body[zone]<.48?Gold:Alert;
            Fill(area,selected?Active:hot?Over:ButtonColor,4);
            if(selected)Fill(R(1059,y+5,4,36),Teal,2);
            Text(name,1075,y+9,21,Cream,Medium,219);
            Text(body.Condition(zone),1305,y+9,20,ink,Medium,119);
            if(!clear)Meter(1305,y+38,92,body[zone],ink,2);
            Right(clear?"—":Money(body.Price(zone)),1440,y+9,90,21,clear?Dim:Cream,Medium);
        }
        bool hit=body[_panel]>0;
        bool cosmetic=body[_panel]<.24||_panel is LeftDoor or RightDoor;
        Slot? check=cosmetic?null:_panel switch { Front=>Slot.Cooling,Rear=>Slot.Exhaust,_=>Slot.Wheels };
        string action=!hit?"This panel is clear.":cosmetic?"The damage is cosmetic.":_panel switch {
            Front=>"A crushed grille can cause overheating.",
            Rear=>"Check the exhaust and rear axle.",
            LeftFront or RightFront=>"Tire rub can make the front run wide.",
            _=>"Tire rub can make the rear slide."
        };
        string advice=!hit&&body.Count>0?"Select a damaged panel to see the repair time.":
            cosmetic?"Body repairs cover paint and sheet metal.":"Use Tools to check and repair parts separately.";
        Text(action,1062,603,22,Cream,Medium,482);
        Text(advice,1062,638,20,Faint,Medium,482);
        void Quote(ImpactZone? zone,int y,string label,Key key) {
            int price=body.Price(zone);
            bool pay=price>0&&price<=_game.Cash;
            string quote=price==0?label:label+"    /    "+Money(price)+"    /    "+Career.Duration(body.Minutes(zone));
            Button(R(1061,y,482,61),quote,pay?()=>PayForBody(zone):null,key,pay&&zone!=null,id:label,size:21);
        }
        Quote(_panel,704,"Repair panel",Key.E);
        if(body.Count>1)Quote(null,778,"Repair all",Key.A);
        else Cmd(1061,784,482,"Paint and trim",Key.P,BodyShop);
        Plaque(BodyDamage.Label(_panel),_showRepair?"Repair preview":body.Condition(_panel),26,26,430,_showRepair?Teal:Amber);
        BackButton(Home,"Garage",26,825,182);
        if(hit)Cmd(222,825,304,_showRepair?"Show damage":"Preview repair",Key.Space,ComparePanel,selected:_showRepair);
        Cmd(540,825,208,"Reset view",Key.R,()=>InspectPanel(_panel));
        void OpenTools() {
            Bench(check);
            if(check!=Slot.Wheels)return;
            _garage!.InspectWheel=_panel switch {LeftFront=>0,RightFront=>1,LeftRear=>2,_=>3};
            _garage.Update(0,true);
        }
        Cmd(762,825,235,check==null?"Tools":"Tools   /   "+check.Value.Label(),Key.B,OpenTools,size:21);
    }
}
