using Godot;
using static Bellflower.Shop;

namespace Bellflower;
public partial class Main
{
    int _fleet;
    void Fleet()
    {
        _fleet=_game.Cars.IndexOf(Owned);
        SetPage(Page.Fleet);PreviewFleet(0);
    }
    void PreviewFleet(int n)
    {
        _fleet=Wrap(_fleet+n,_game.Cars.Count);
        var bay=Workshop(_game.Cars[_fleet]);bay.Yaw=.93f;bay.Offset=-.31f;bay.Framing=1.36f;bay.Update(0,true);
    }
    void DrawFleet()
    {
        Car car=_game.Cars[_fleet];
        CashTag(false);
        Fill(R(27,26,473,851),Coal,7,8);
        HeadingAt("Your garage","Car keys",57,51,401);
        ArrowButtons(282,95,_game.Cars.Count,_fleet,PreviewFleet);
        int start=_fleet/6*6;
        foreach(var c in _game.Cars.Skip(start).Take(6)) {
            int i=_game.Cars.IndexOf(c);
            var r=R(49,169+(i-start)*69,428,64);
            bool hot=Hit(r,c.Id.ToString(),()=>PreviewFleet(i-_fleet));
            Fill(r,c==car?Active:hot?Over:ButtonColor,4);
            Text(c.Model.Title,64,r.Position.Y+5,24,Cream,Bold,390);
            Text(c.Plate,64,r.Position.Y+34,18,Faint,Type,167);
            Right(!c.Running?"Needs work":c==Owned?"In the shop":"Ready",229,r.Position.Y+33,228,18,!c.Running?Alert:Teal,Medium);
        }
        Text(car.Badge,56,602,23,Gold,Medium,419);
        Text($"{car.Wins} wins     /     {car.Starts} starts     /     {car.Odometer:N0} mi",57,642,21,Faint,Medium,409);
        Button(R(53,697,420,53),car==Owned?"Back to the garage":"Use this car",()=>{_game.ActiveId=car.Id;Save();Home();},Key.E,true);
        void Sell()
        {
            var amount=car.SalePrice;
            if(Commit(_game.Sell(car),$"Sold your {car.Model.Name} for {Money(amount)}."))Home();
        }
        bool allow=_game.Cars.Count>1&&(!car.Running||_game.Running>1);
        Button(R(53,762,420,47),allow?"Sell for "+Money(car.SalePrice):"Keep your last running car",allow?()=>Confirm("Sell the "+car.Model.Short+"?","Installed parts go with the car. Your shelf stays in the garage.","Sell for "+Money(car.SalePrice),Sell,true):null,Key.S);
        BackButton(Home,"Garage",52,817,183);
        Cmd(246,817,227,_game.AdFor(car.Id)==null?"Place ad":"View ad",Key.G,()=>Sales(car.Id));
        Shortcut(Key.N,Ledger);
    }
    void DrawGarage()
    {
        var bay=_garage!; var car=Owned;var auto=bay.Auto;
        if(bay.View==Viewpoint.Clock){DrawClock();return;}
        if(bay.AtWall){DrawWorkroom(bay);return;}
        var cam=bay.Camera;
        var p=car.Model;double length=p.Length*.0127;
        var visiblePins=new List<(Vector2 At,string Hint,Action Act,double Score)>();
        bool outside=bay.View==Viewpoint.Outside;
        void Pin(Vector3 where,string caption,Action act,bool tool=false)
        {
            if(cam.IsPositionBehind(where))return;
            var pos=cam.UnprojectPosition(where);
            if(!R(39,103,1522,668).HasPoint(pos))return;
            if(tool) {
                var eye=cam.GlobalPosition;
                double distance=where.DistanceTo(eye);
                if(distance>13)return;
                bool blocks=false;
                for(int i=1;i<32;i++) {
                    var q=eye.Lerp(where,i/32f);
                    if(Math.Abs(q.X)<p.Width*.0127&&Math.Abs(q.Z)<length&&q.Y<(Math.Abs(q.Z)>.59*length?auto.Belt:p.Height*.0254)){blocks=true;break;}
                }
                if(blocks)return;
            }
            double score=pos.DistanceTo(_pointer);
            visiblePins.Add((pos,caption,act,score));
        }
        void Hood()
        {
            if(!outside)bay.Reset();
            else bay.Hood=!bay.Hood;
        }
        void Door() {bay.Door=!bay.Door;}
        void Passenger(){bay.Passenger=!bay.Passenger;}
        void Trunk(){bay.Trunk=!bay.Trunk;}
        void Cabin()=>bay.Select(Viewpoint.Cabin);
        void Under()=>bay.Select(Viewpoint.Gearbox);
        void OpenEngine()=>bay.Select(Viewpoint.Engine);
        if(outside) {
            bool left=cam.Position.X<0;
            if(cam.Position.Z<length*.62f)Pin(V(0,auto.Belt+auto.Hood*.754,-length*.707+auto.Hood*.236),bay.Hood?"Close hood":"Open hood",Hood);
            if(cam.Position.Z>-length*.42){
                var gate=auto.HasGate;
                var point=gate?auto.At("Trunk")+V(0,.311*(1-auto.Trunk),.31*auto.Trunk):V(0,auto.Belt+auto.Trunk*.56,length*.823);
                Pin(point,(bay.Trunk?"Close ":"Open ")+auto.RearPanel.ToLowerInvariant(),Trunk);
            }
            if(Math.Abs(cam.Position.X)>1.011) {
                var swing=left?auto.Door:auto.Passenger;
                bool driver=left;
                Pin(V((left?-1:1)*(p.Width*.0127+swing*.71),auto.Belt-.041,-.172-.39*swing),swing>.4?"Close door":"Open door",driver?Door:Passenger);
            }
            if(bay.Hood)Pin(V(0,auto.Belt-.06,auto.EngineZ),"Inspect engine",OpenEngine);
            foreach(var (label,where) in bay.Objects) {
                Pin(where,label,WorkroomAction(label),true);
            }
        }
        var closest=visiblePins.Count==0?default:visiblePins.MinBy(x=>x.Score);
        foreach(var pin in visiblePins.OrderByDescending(pin=>pin.Score)) {
            var at=pin.At;
            bool over=Hit(R(at.X-23,at.Y-23,46,46),pin.Hint,pin.Act);
            if(!Options.Hints&&!over||_dragging)continue;
            bool hot=over||pin==closest&&pin.Score<86;
            bool emphasis=hot||pin.Hint=="Open hood"&&Options.Hints&&_game.Races==0;
            if(!emphasis&&pin.Score>215)continue;
            DrawCircle(at,emphasis?10:6,Opacity(Dark,.53));
            DrawCircle(at,emphasis?9:5,emphasis?Gold:Cream,false,2,true);
            if(emphasis) {
                Vector2 to=at+P(42,-47);
                var w=Width(pin.Hint,20,Medium)+24;
                if(to.X+w>1566)to=at+P(-w-48,-47);
                DrawLine(at,to+P(7,12),Gold,1.4f,true);
                Fill(R(to.X,to.Y-8,w,37),Panel,4,3);
                Text(pin.Hint,to.X+12,to.Y-3,20,Cream,Medium);
            }
        }
        CashTag();
        int offers=Listings(Source.Trunk).Length;
        if(offers>0&&outside) Cmd(307,23,222,offers==1?"Drive-in offer":offers+" offers",Key.O,()=>StartOffer(Listings(Source.Trunk)[0]),size:21);
        if(outside) {
            Cmd(540,23,247,SalesLabel,Key.G,()=>Sales(),CallCount>0,size:20);
            var buyer=_game.Rivals.FirstOrDefault(r=>r.WaitingForRace);
            if(buyer!=null)Cmd(798,23,326,buyer.First+" at the Orbit",Key.K,Orbit,size:20);
        }
        if(outside)Cmd(1135,23,209,"Walk to bench",Key.V,()=>GoToWall(0),size:21);
        Cmd(1355,23,83,"Menu",Key.None,Title,size:20);
        var badge=car.Running?car.Badge:car.Issue;
        if(car.Running&&car.Weakest is {Warned:true} worn)badge=worn.Slot.Label()+" needs attention";
        Plaque(car.Model.Title,badge,25,784,413,car.Running?Amber:Alert);
        if(!outside) {
            if(bay.View==Viewpoint.Cabin) {
                Cmd(741,757,247,Listening?_radio.Label:"Radio off",Key.F2,ToggleRadio,size:20);
                Cmd(1015,823,178,"Center view",Key.R,bay.CenterDash,size:19);
                if(Options.Hints)Text(_pad?"Right stick   Look around":"Drag to look around     /     Scroll to zoom",479,834,20,Cream,Medium,521,1,true);
            }
            Cmd(1205,823,160,"Tools",Key.B,()=>Bench());
            BackButton(bay.Reset,"Step back",1377,823,196);
            Shortcut(Key.E,bay.Reset); Shortcut(Key.H,bay.Reset); Shortcut(Key.C,bay.Reset);
            Shortcut(Key.U,bay.Reset);Shortcut(Key.T,TuneUp);return;
        }
        if(car.Panels.Count>0)
            Button(R(25,722,413,51),"Body repairs    /    "+Money(car.Panels.Price()),BodyRepairs,Key.X,id:"Body repairs",dark:true);
        else Shortcut(Key.X,BodyRepairs);
        Fade(R(444,789,1156,111),false,0,.54);
        Cmd(457,823,163,bay.Hood?"Close hood":"Hood",Key.E,Hood);
        Cmd(629,823,121,"Tools",Key.B,()=>Bench());
        Cmd(759,823,115,"Tune",Key.T,TuneUp);
        Cmd(883,823,117,"Paint",Key.P,BodyShop);
        Cmd(1009,823,123,"Wash",Key.W,OfferWash);
        Cmd(1141,823,113,"Cars",Key.F,Fleet);
        Cmd(1263,823,179,"Newspaper",Key.N,Ledger);
        Cmd(1451,823,123,"Map",Key.M,City,true);
        if(Options.Hints) {
            string helper=_pad?"Right stick   Orbit      D-pad   Move      A   Select":"Drag to orbit     /     Scroll to zoom     /     R  Reset";
            Text(helper,466,783,18,Cream,Medium,447,0,true);
            Text($"D  Door      L  {auto.RearPanel}      C  Cabin      U  Underbody      H  Hints",920,783,18,Cream,Medium,645,2,true);
        }
        Shortcut(Key.D,()=>{if(cam.Position.X<0)Door();else Passenger();});
        Shortcut(Key.L,Trunk);Shortcut(Key.C,Cabin);Shortcut(Key.U,Under);
        Shortcut(Key.R,bay.Reset);Shortcut(Key.I,OpenEngine);
        Shortcut(Key.H,()=>{Options.Hints=!Options.Hints;Save();});
        Shortcut(Key.S,()=>Store());
        Shortcut(Key.Space,()=>bay.Spinning=!bay.Spinning);
        _escape=Title;
    }
}
