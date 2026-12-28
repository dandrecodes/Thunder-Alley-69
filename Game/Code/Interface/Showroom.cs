using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    Model[] _collection=[];
    int _exhibit;
    bool _hideLabels;
    void OpenShowroom(string id="f100")
    {
        _collection=Catalogue.Models.Values.OrderBy(m=>m.Year).ThenBy(m=>m.Make).ThenBy(m=>m.Name).ToArray();
        _hideLabels=false;
        Exhibit(Math.Max(0,Array.FindIndex(_collection,m=>m.Id==id)));
    }
    void Exhibit(int index)
    {
        // Showroom cars never enter the market, the player's collection or a save.
        _exhibit=Wrap(index,_collection.Length);
        var car=Car.Create(_collection[_exhibit]);
        SetPage(Page.Showroom);
        var bay=Workshop(car);
        bay.Update(0,true);
    }
    void DrawShowroom()
    {
        var bay=_garage!;
        var model=bay.Car.Model;
        var car=bay.Car;
        bool outside=bay.View==Viewpoint.Outside;
        bool inside=bay.View==Viewpoint.Cabin;
        void MoveBy(int d)=>Exhibit(_exhibit+d);
        void Index(){_hideLabels=false;SetPage(Page.CarIndex);}
        void Reset(){if(inside)bay.CenterDash();else bay.Reset();}
        void Back(){if(outside)Title();else bay.Reset();}
        void Detail(Viewpoint mode){if(bay.View==mode)bay.Reset();else bay.Select(mode);}
        void SetAngle(float yaw){
            bay.Reset();bay.Yaw=yaw;bay.Elevation=.027f;
        }
        void Hood(){if(outside)bay.Hood=!bay.Hood;else Detail(Viewpoint.Engine);}
        void Door(){
            if(bay.Camera.Position.X<0)bay.Door=!bay.Door;
            else bay.Passenger=!bay.Passenger;
        }
        void Lid(){
            if(!outside)bay.Reset();
            bay.Trunk=!bay.Trunk;
            if(bay.Trunk) {bay.Yaw=2.797f;bay.Elevation=.329f;}
        }
        _escape=Back;
        _turn=MoveBy;
        Shortcut(Key.H,()=>_hideLabels=!_hideLabels);
        Shortcut(Key.Key1,()=>SetAngle(.018f));
        Shortcut(Key.Key2,()=>SetAngle(1.571f));
        Shortcut(Key.Key3,()=>SetAngle(3.14159f));
        Shortcut(Key.R,Reset); Shortcut(Key.V,Index);
        Shortcut(Key.C,()=>Detail(Viewpoint.Cabin));
        Shortcut(Key.I,()=>Detail(Viewpoint.Engine));
        Shortcut(Key.U,()=>Detail(Viewpoint.Gearbox));
        Shortcut(Key.L,Lid); Shortcut(Key.E,Hood);
        if(outside) {
            Shortcut(Key.D,Door);
            Shortcut(Key.Space,()=>bay.Spinning=!bay.Spinning);
        }
        if(_hideLabels)return;
        Fade(R(0,0,1600,164),false,.69,0);
        Fade(R(0,727,1600,173),false,0,.79);
        Text(model.Title,44,21,42,Cream,Bold,827,0,true);
        Text($"{car.Badge}     /     {model.Engine.HP} hp     /     {model.Wheelbase:0.#} in wheelbase",46,73,22,Gold,Medium,830,0,true);
        Fill(R(990,32,193,48),Panel,5,3);
        ArrowButtons(994,36,_collection.Length,_exhibit,MoveBy,185);
        Cmd(1196,32,177,"All cars",Key.V,Index);
        BackButton(Back,outside?"Menu":"Step back",1385,32,176);
        string tips=outside?(_pad?"Right stick   Orbit      /      Bumpers   Switch cars":
            "Drag to orbit      /      Scroll to zoom      /      1   Front      2   Side      3   Rear      /      H   Hide controls"):
            inside?(_pad?"Right stick   Look around":"Drag to look around      /      Scroll to zoom      /      H   Hide controls"):
            "Scroll to zoom      /      H   Hide controls";
        Centered(tips,80,772,1440,20,Cream,Medium);
        if(outside) {
            Cmd(41,815,187,bay.Spinning?"Stop":"Rotate",Key.Space,()=>bay.Spinning=!bay.Spinning,selected:bay.Spinning);
            Cmd(240,815,145,"Hood",Key.E,Hood,selected:bay.Hood);
            Cmd(397,815,151,"Door",Key.D,Door,selected:bay.Door||bay.Passenger);
            Cmd(560,815,165,bay.Auto.RearPanel,Key.L,Lid,selected:bay.Trunk);
            Cmd(737,815,168,"Cabin",Key.C,()=>Detail(Viewpoint.Cabin),true);
            Cmd(917,815,172,"Engine",Key.I,()=>Detail(Viewpoint.Engine));
            Cmd(1101,815,227,"Underbody",Key.U,()=>Detail(Viewpoint.Gearbox));
            Cmd(1340,815,219,"Reset view",Key.R,Reset);
        } else {
            Cmd(282,815,178,"Cabin",Key.C,()=>Detail(Viewpoint.Cabin),selected:inside);
            Cmd(472,815,185,"Engine",Key.I,()=>Detail(Viewpoint.Engine),selected:bay.View==Viewpoint.Engine);
            Cmd(669,815,227,"Underbody",Key.U,()=>Detail(Viewpoint.Gearbox),selected:bay.View==Viewpoint.Gearbox);
            Cmd(908,815,182,bay.Auto.RearSpace,Key.B,()=>Detail(Viewpoint.Trunk),selected:bay.View==Viewpoint.Trunk);
            Cmd(1102,815,217,inside?"Center view":"Exterior",Key.R,Reset);
        }
    }

    void DrawCarIndex()
    {
        Fill(Full,Opacity(Dark,.935));
        Text("Thunder Alley ’69",56,24,49,Cream,Script,358);
        Text("CAR SHOWROOM",447,48,34,Amber,Callout,218);
        Right($"{_collection.Length} cars    /    {_collection[0].Year} to {_collection[^1].Year}",671,52,607,23,Faint,Medium);
        void Back()=>SetPage(Page.Showroom);
        BackButton(Back,"Showroom",1307,41,232);
        int rows=(_collection.Length+3)/4;
        for(int i=0;i<_collection.Length;i++) {
            int which=i;
            var m=_collection[i];
            double x=57+374*(i/rows), y=121+54*(i%rows);
            var rect=R(x,y,360,51);
            var isHere=i==_exhibit;
            bool over=Hit(rect,m.Title,()=>Exhibit(which));
            if(over||isHere)Fill(rect,over?Over:Active,4);
            RuleAt(x+3,y-1,350,Hairline,1);
            Text("’"+(m.Year%100),x+12,y+10,24,Gold,Bold,53);
            Text(m.Make+" "+m.Name,x+64,y+11,22,Cream,Medium,287);
        }
        Text("Choose a car to inspect it in the garage.",69,846,22,Faint,Medium);
        Right("Showroom visits leave your career unchanged.",820,846,712,22,Teal,Medium);
    }
}
