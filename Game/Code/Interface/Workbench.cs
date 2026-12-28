using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    Slot _slot=Slot.Intake;
    int _shelf,_item;
    bool _hints;
    WorkOrder? _job;
    Dyno _setup=null!;
    double _lastBolt=-1;
    Vector2 _toolAt;
    bool _removing;
    Page _storeReturn=Page.Garage;
    static readonly Key[] GroupKeys=[Key.Key1,Key.Key2,Key.Key3,Key.Key4,Key.Key5];

    void PartView(Slot part)
    {
        _slot=part;_item=0;_shelf=0;
        var bay=_garage!;
        var view=WorkOrder.ViewFor(part);
        if(view==Viewpoint.Carburetor&&part==Slot.Cleaner)view=Viewpoint.Engine;
        bay.Select(view,null,part is Slot.Intake or Slot.Carb or Slot.Ignition or Slot.Plugs);
        bay.Offset=_screen==Page.Store?.08f:.137f;
        bay.Distance=view switch {Viewpoint.Carburetor or Viewpoint.Ignition=>1.07f,Viewpoint.FrontWheel=>1.04f,_=>1.2f};
        if(view is Viewpoint.Gearbox or Viewpoint.Exhaust or Viewpoint.RearAxle or Viewpoint.FrontWheel)bay.Update(0,true);
    }
    void Bench(Slot? slot=null)
    {
        if(Depart(Place.Home,()=>Bench(slot)))return;
        _job=null;SetPage(Page.Bench);
        Workshop(Owned);_setup=new(Owned);
        PartView(slot??_slot);_garage!.Update(0,true);
    }
    void Store(Slot? slot=null)
    {
        if(_game.Active==null){Tell("Get a car to check parts against first.");return;}
        if(Depart(Place.Shop,()=>Store(slot)))return;
        _storeReturn=_screen;
        SetPage(Page.Store);
        Workshop(Owned);PartView(slot??_slot);
        _garage!.Update(0,true);
    }
    void CloseStore()
    {
        if(_storeReturn==Page.Bench)Bench(_slot);
        else if(_storeReturn==Page.City)City();
        else Home();
    }
    void ResumeStore()
    {
        var from=_storeReturn;
        int item=_item;
        Store(_slot);
        _storeReturn=from;
        _item=item;
    }
    Part[] Shelf()=>_game.Shelf.Where(p=>p.Slot==_slot).OrderBy(p=>Owned.FitIssue(p.Spec)!="").ThenByDescending(p=>p.Health).ToArray();
    void PartTabs(bool shop=false)
    {
        int group=_slot.Page();
        void Pick(int tab) {
            var valid=Components.Groups[tab];
            Slot? empty=valid.Where(s=>!Owned.Fitted.ContainsKey(s)).Cast<Slot?>().FirstOrDefault();
            PartView(empty??valid[0]);
        }
        for(int i=0;i<Components.Groups.Length;i++) {
            int tab=i;
            Button(R(26+188*i,23,179,51),Components.Sections[i],()=>Pick(tab),GroupKeys[i],active:group==i,dark:true,size:21);
        }
        var slots=Components.Groups[group];
        Fill(R(27,98,323,71+slots.Length*62),Coal,6,7);
        Text(shop?"ORDER PARTS":"ASSEMBLIES",48,115,20,Amber,Bold,226);
        for(int i=0;i<slots.Length;i++) {
            var s=slots[i];
            var p=Owned.Fitted.GetValueOrDefault(s);
            int stored=_game.Shelf.Count(r=>r.Slot==s);
            double y=153+i*62;
            Rect2 area=R(37,y,303,58);
            bool hot=Hit(area,s.Label(),()=>PartView(s));
            if(s==_slot||hot) {
                Fill(area,s==_slot?Active:Over,4);
                if(!shop)Fill(R(44,y+30,288,24),Coal,3);
            }
            else RuleAt(48,y+56,279);
            Text(s.Label(),49,y+4,21,Cream,Medium,257);
            if(!shop) {
                Text(p?.Reading??"Empty",49,y+31,16,p==null?Alert:ConditionInk(p),Medium,125);
                if(stored>0)Right(stored+" on shelf",171,y+31,155,16,Gold,Medium);
            } else Text(p?.Spec.Name??"Empty",49,y+30,17,p==null?Alert:Faint,Medium,275);
        }
        void Move(int n)=>PartView(slots[Wrap(Array.IndexOf(slots,_slot)+n,slots.Length)]);
        Shortcut(Key.Up,()=>Move(-1));Shortcut(Key.Down,()=>Move(1));
        Shortcut(Key.A,()=>Pick(Wrap(group-1,5)));Shortcut(Key.D,()=>Pick(Wrap(group+1,5)));
    }
    void ShopHeader(string heading,string detail)
    {
        Fill(R(1032,20,543,858),Coal,8,10);
        Text(heading,1061,43,36,Cream,Bold,331);
        Text(detail,1063,93,20,Faint,Medium,368);
        Right(_game.Time,1434,92,109,21,Gold,Medium);
        Right(Money(_game.Cash),1394,45,149,32,Gold,Bold);
        RuleAt(1061,133,482);
    }
    static string Mounting(Spec s) => s.Slot switch {
        Slot.Block=>$"{s.Fit} mount package",Slot.Pistons=>Catalogue.Engines[s.Fit].Label,
        Slot.Intake or Slot.Carb=>s.Mates,Slot.Cleaner=>"Round neck",
        Slot.Clutch or Slot.Gearbox=>s.Fit+" bellhousing",_=>s.Fit
    };
    string MovesToShelf(Part? to)
    {
        var also=Owned.DetachFor(_slot,to?.Spec).Where(s=>s!=_slot).ToArray();
        if(also.Length==0)return "";
        if(_slot==Slot.Block)return "The old engine goes on your shelf with its gearbox and accessories.";
        return "The "+string.Join(" and ",also.Select(s=>s.Label().ToLowerInvariant()))+" goes on your shelf too.";
    }
    void DrawStore()
    {
        PartTabs(true);
        ShopHeader("Bellflower Speed Shop",Owned.Model.Title+"   /   "+Owned.Engine.Short);
        var list=Owned.Shop(_slot).ToArray();
        int shown=6;
        int start=_item/shown*shown;
        void Move(int n){_item=Wrap(_item+n,list.Length);}
        Text(Cap(_slot.Label()),1062,155,21,Amber,Bold,302);
        ArrowButtons(1360,146,list.Length,_item,Move,184);
        for(int i=start;i<Math.Min(start+shown,list.Length);i++) {
            int index=i;var s=list[index];
            var box=R(1054,204+(i-start)*59,497,54);
            bool hot=Hit(box,s.Id,()=>_item=index);
            Fill(box,index==_item?Active:hot?Over:ButtonColor,4);
            Text(s.Name,1068,box.Position.Y+11,24,Cream,Medium,356);
            Right(Money(s.Price),1430,box.Position.Y+10,101,25,Gold,Bold);
        }
        if(list.Length>0){
            var part=list[_item];
            Cmd(741,739,237,"View part",Key.Z,()=>InspectPart(part,null));
            Text(Mounting(part),1062,573,21,Gold,Medium,477);
            Paragraph(part.Details,1062,613,474,21,Cream,Body,3);
            string compatibility=MovesToShelf(Part.Create(part));
            if(compatibility!="")Paragraph(compatibility,1062,700,471,19,Teal,Medium,2);
            void Buy(bool install)
            {
                if(!Commit(_game.Buy(part)))return;
                var next=_game.Shelf[^1];
                if(install)BeginWork(next);
                else { Tell(part.Name+" is on the shelf."); }
            }
            bool funds=_game.Cash>=part.Price;
            Button(R(1060,788,222,57),"To shelf   /   "+Career.Duration(Career.ShopMinutes),funds?()=>Buy(false):null,Key.S,size:20);
            Button(R(1293,788,251,57),funds?"Buy and fit":"Short "+Money(part.Price-_game.Cash),funds?()=>Buy(true):null,Key.E,funds);
        } else {
            Paragraph(_slot==Slot.Carb?"Fit an intake before choosing a carburetor.":"No matching parts in stock.",1063,243,454,24,Cream);
            if(_slot==Slot.Carb)Button(R(1062,349,462,52),"Browse intakes",()=>PartView(Slot.Intake),Key.I,true);
        }
        BackButton(CloseStore,_storeReturn==Page.City?"Map":_storeReturn==Page.Bench?"Workbench":"Garage",27,821,193);
        if(_storeReturn!=Page.Bench)Cmd(233,821,238,"Workbench",Key.B,()=>Bench());
        else Cmd(233,821,238,"Garage",Key.G,Home);
        Cmd(485,821,225,"Newspaper",Key.N,Ledger);
        Cmd(722,821,254,"Work a shift",Key.W,StartShift);
    }
    void DrawBench()
    {
        var part=Owned.Fitted.GetValueOrDefault(_slot);
        PartTabs();
        ShopHeader(_slot.Label(),Owned.Model.Title+"   /   "+Owned.Engine.Short);
        Text("ON THE CAR",1062,157,19,Amber,Bold);
        if(part!=null) {
            Right(part.Reading,1270,154,268,22,ConditionInk(part),Medium);
            Text(part.Spec.Name,1061,193,32,Cream,Bold,480);
            string note=part.Visible&&part.Health<=.4?part.Slot.Fault()+". "+part.Spec.Details:part.Spec.Details;
            Paragraph(note,1062,246,474,20,part.Visible&&part.Health<=.4?Gold:Faint,Body,3);
            if(part.Check==Check.Tested) {
                var label=part.Overdue?"Service due":$"{part.SinceService:0.0} mi since service";
                Text($"{part.Miles:N1} mi    /    {label}    /    Rebuilds  {part.Rebuilds}",1062,324,19,part.Overdue?Alert:Faint,Medium,479);
                Meter(1061,358,477,part.Health,ConditionInk(part));
            } else Text("Test to reveal hidden wear.",1062,325,20,Faint);
            bool tested=part.Check==Check.Tested;
            void Test(){part.Check=Check.Tested;_game.Spend(5);_garage!.Auto.RefreshWear();Commit("","Checked "+_slot.Label().ToLowerInvariant()+".");}
            Button(R(1060,384,119,48),tested?"Tested":"Test",tested?null:Test,Key.I,size:20);
            RepairButton(part,R(1188,384,195,48),true);
            Button(R(1393,384,149,48),"Remove",_slot==Slot.Block?null:()=>BeginWork(null),Key.X,size:20);
        } else {
            Text("Empty",1060,202,32,Alert,Bold);
            Paragraph("Fit a compatible part from your shelf or buy one at the speed shop. The car can’t race with a part missing.",1062,273,454,21,Faint,Body,4);
        }
        if(part!=null)Cmd(746,104,255,"View fitted part",Key.J,()=>InspectPart(part.Spec,part));
        RuleAt(1061,463,482);
        var stock=Shelf();
        _shelf=Wrap(_shelf,stock.Length);
        Text("ON YOUR SHELF",1062,490,20,Amber,Bold);
        ArrowButtons(1353,482,stock.Length,_shelf,n=>_shelf=Wrap(_shelf+n,stock.Length),190);
        if(stock.Length>0) {
            var p=stock[_shelf];
            Cmd(746,675,255,_game.AdFor(p.Id)==null?"Place ad":"View ad",Key.G,()=>Sales(p.Id));
            Cmd(746,737,255,"View shelf part",Key.Z,()=>InspectPart(p.Spec,p));
            Text(p.Spec.Name,1061,542,29,Cream,Bold,477);
            Text(p.Reading+"     /     "+Mounting(p.Spec),1062,587,21,ConditionInk(p),Medium,479);
            string fit=Owned.FitIssue(p.Spec);
            string note=fit!=""?fit:MovesToShelf(p);
            if(note=="")note=p.Spec.Details;
            Paragraph(note,1062,632,472,21,fit==""?Faint:Gold,Body,3);
            void Sell() {
                if(Commit(_game.Sell(p),"Part sold for "+Money(p.Value)+"."))_shelf=0;
            }
            if(p.Check!=Check.Tested)
                Button(R(1062,726,225,48),"Test on bench",()=>{p.Check=Check.Tested;_game.Spend(5);_garage!.OnCart(_game.Shelf);Save();},Key.Y,size:20);
            else RepairButton(p,R(1062,726,225,48),false);
            Button(R(1299,726,242,48),"Sell for "+Money(p.Value),()=>Confirm("Sell this part?",p.Spec.Name+" will leave your shelf.","Sell for "+Money(p.Value),Sell),Key.V,size:20);
            bool usable=fit==""&&p.State!=Condition.Failed;
            Button(R(1060,790,482,58),usable?"Fit this part    /    "+Career.Duration(Career.JobMinutes(_slot)):fit!=""?"Doesn’t fit":"Needs repair",usable?()=>BeginWork(p):null,Key.E,usable);
        } else {
            Text("Nothing here yet",1062,550,29,Cream,Bold,456);
            Paragraph("Parts you remove, buy or trade stay here until you use them. Select another assembly to check its shelf.",1063,615,448,21,Faint,Body,4);
            Button(R(1061,787,482,58),"Find a matching part",()=>Store(_slot),Key.E,true);
        }
        Plaque(Owned.Running?$"{_setup.Horsepower} hp  /  {_setup.PeakRpm:N0} rpm":"Needs work",Owned.Running?_setup.Diagnosis:Owned.Issue,27,695,616,Owned.Running?Amber:Alert);
        BackButton(Home,"Garage",27,820,181);
        Cmd(219,820,210,"Speed shop",Key.S,()=>Store(_slot));
        Cmd(441,820,231,"Service $8   /   "+Career.Duration(Career.ServiceMinutes),Key.L,()=>{if(Commit(_game.Service(),"Fresh oil. Lubricated and checked all fitted parts.")){_setup=new(Owned);_garage!.Auto.RefreshWear();}},size:20);
        Cmd(683,820,150,"Tune",Key.T,TuneUp);
        Cmd(843,820,158,"Paper",Key.N,Ledger);
    }
    void RepairButton(Part part,Rect2 r,bool fitted)
    {
        bool replace=part.Slot.Consumable();
        string label=replace?"Replace":"Rebuild";
        void Pay(){
            if(Commit(_game.Repair(part),replace?"Replacement installed.":"Rebuilt "+part.Spec.Name+".")) {
                _setup=new(Owned);
                if(fitted)_garage!.Auto.RefreshWear();
                else _garage!.OnCart(_game.Shelf);
            }
        }
        bool eligible=part.Health<.981 && (part.Rebuilds==0||replace||part.Health<1-Math.Min(.2,.025*(part.Rebuilds+1)));
        Button(r,eligible?label+" "+Money(part.Cost):part.State.Label(),eligible?Pay:null,fitted?Key.R:Key.Y,size:20,disabledInk:ConditionInk(part));
        if(eligible&&fitted)Centered(Career.Duration(Career.JobMinutes(part.Slot)),r.Position.X,r.End.Y+3,r.Size.X,18,Faint,Medium);
    }
    void BeginWork(Part? replacement)
    {
        if(Depart(Place.Home,()=>BeginWork(replacement)))return;
        void Start()=>OpenJob(new WorkOrder(Owned,_slot,replacement));
        if(replacement==null){
            string message="The car needs this part to run. You can refit it from the shelf. "+MovesToShelf(null);
            Confirm("Remove the "+_slot.Label().ToLowerInvariant()+"?",message,"Start removal",Start);
        } else Start();
    }
    void OpenJob(WorkOrder job)
    {
        var bay=Workshop(job.Car);
        _job=job;
        _toast="";_hints=Options.Hints;
        _lastBolt=-1;
        if(_shift!=null)ShowShiftStep(bay,job);
        else bay.Select(job.View,job);
        bay.Update(0,true);
        SetPage(Page.Work);
    }
    void Bolt(bool repeat=false)
    {
        if(_job==null||_job.Done)return;
        if(_shift!=null){ShiftStep();return;}
        var job=_job;
        bool fast=job.Fasten;
        _toolAt=MarkLocation();_lastBolt=_time;_removing=job.Current.Remove;
        _sounds.Play(fast?Cue.SocketWrenchRatchet:Cue.MetalPartClunk);
        job.Advance(repeat&&_game.Learned.Contains(_slot));
        if(!job.Done) { _garage!.Auto.Appearance(job);return; }
        string label=job.Replacement==null?"Removed "+_slot.Label().ToLowerInvariant()+".":job.Replacement.Spec.Name+" fitted.";
        if(!Commit(job.Finish(_game)))return;
        _job=null;
        var next=_slot==Slot.Intake&&!Owned.Fitted.ContainsKey(Slot.Carb)?Slot.Carb:
            _slot==Slot.Gearbox&&!Owned.Fitted.ContainsKey(Slot.Clutch)?Slot.Clutch:_slot;
        if(next!=_slot)label+=" "+Owned.Issue;
        Workshop(Owned,true,true);Bench(next);
        Tell(label);
    }
    Vector2 MarkLocation()
    {
        var g=_garage!;var pt=g.Screen(g.Auto.Target(_job!));
        return pt.IsFinite()?pt.Clamp(P(74,131),P(1505,741)):Center;
    }
    void DrawWork()
    {
        var job=_job!;
        if(_shift!=null){DrawShift(_shift);return;}
        var key=job.Current;
        var count=key.Count>1?$"{job.Count} of {key.Count}    /    ":"";
        Plaque(job.Job,$"{count}Step {job.Stage+1} of {job.Steps.Count}    /    {Career.Duration(job.Minutes)}",27,24,Math.Min(921,Math.Max(420,Width(job.Job,32,Bold)+62)));
        Meter(42,105,348,(job.Stage+(float)job.Count/key.Count)/job.Steps.Count,Amber,3);
        DrawTool(job,job.Action);
        if(job.Fasten&&_game.Learned.Contains(_slot))
            Cmd(1260,25,313,"Finish this set",Key.F,()=>Bolt(true));
        if(_hints) {
            Fill(R(27,790,874,85),Panel,5,6);Bar(39,805,53,Gold,4);
            Paragraph(job.Current.Hint,59,806,818,22,Cream,Body,2);
        }
        Cmd(1172,825,158,_hints?"Hide hint":"Hint",Key.H,()=>_hints=!_hints);
        BackButton(()=>{_job=null;Bench(_slot);Tell("Job canceled. Parts are back in place.");},"Cancel job",1341,825,233);
    }
    void DrawTool(WorkOrder job,string action,WreckingYard? yard=null)
    {
        var at=yard==null?MarkLocation():YardMark(job);
        void Turn() {if(yard!=null)YardBolt();else Bolt();}
        var key=job.Current;
        if(job.Fasten) {
            var auto=yard?.Auto??_garage!.Auto;
            for(int i=0;i<key.Count;i++) {
                if(i==job.Count||!auto.Marks.TryGetValue(key.Anchor+i,out var p))continue;
                var dot=yard?.Project(p)??_garage!.Screen(p);
                if(!R(25,128,yard==null?1540:1028,632).HasPoint(dot))continue;
                DrawCircle(dot,6,Opacity(Dark,.7));
                if(i<job.Count)DrawCircle(dot,5,Teal);
                else DrawCircle(dot,5,Opacity(Cream,.7f),false,1.51f,true);
            }
        }
        float pulse=(float)(.5+.5*Math.Sin(_time*5.4));
        DrawCircle(at,20+5*pulse,Opacity(Dark,.29f),false,6,true);
        DrawCircle(at,20+5*pulse,Gold,false,2.6f,true);
        var w=Math.Clamp(Width(action,23,Medium)+88,179,427);
        double x=at.X>(yard==null?822:548)?at.X-w-61:at.X+61;
        double y=at.Y>224?at.Y-94:at.Y+48;
        DrawLine(at,P(x<at.X?x+w:x,y+23),Gold,1.6f,true);
        if(_shift?.NeedsPart==true) {
            Fill(R(x,y,w,48),Panel,5,4);
            Centered(action,x,y+8,w,23,Gold,Medium);
        } else {
            Hit(R(at.X-39,at.Y-39,78,78),"Bolt",Turn);
            Button(R(x,y,w,48),action,Turn,Key.E,true,size:23,dark:true,padKey:"A");
        }
        double dt=_time-_lastBolt;
        if(dt<.218&&_lastBolt>=0) {
            var last=_toolAt;float a=(float)(.32+dt*5*(_removing?1:-1));
            var end=last+P(Math.Cos(a),Math.Sin(a))*102;
            DrawLine(last+P(1,4),end+P(1,4),Opacity(Dark,.7),19,true);
            DrawLine(last,end,Dim,13,true);DrawLine(last,end,White,3,true);
            DrawCircle(last,17,Faint,false,7,true);DrawCircle(end,10,Faint);
        }
    }
}
