using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    Meetup? _lot;
    Entry _event=new();
    int _rival,_boardChoice;
    Route _where;
    Page _entryReturn;
    void MeetAt(Page page,Car car)
    {
        if(_lot!=null&&(_lot.Period!=_game.Period||_lot.Visit!=_game.OrbitVisits)){_lot.Root.Free();_lot=null;}
        void Arrive() {
            CloseShop();
            _lot??=new Meetup(this,_game);
            _lot.Root.Visible=true;
            int id=page==Page.RivalCar?InspectionId:page==Page.Orbit?_rival:-1;
            _lot.Show(car,id,Owned,page==Page.RivalCar,_screen is Page.Entry or Page.RivalCar or Page.Offer);
            SetPage(page);
        }
        if(_lot==null) {
            Atmosphere.StreamSky(_game.CurrentLight);
            Stream($"Cars/{car.ModelId}.glb");
            if(page==Page.Orbit) {
                Stream($"World/Visitor{VisitorMotion.Look(_rival)}.glb");
                Stream($"Cars/{Owned.ModelId}.glb");
            }
        }
        if(page==Page.Orbit&&Depart(Place.Diner,Arrive))return;
        if(_lot==null)Transition("Orbit Drive-In",Arrive);
        else Arrive();
    }
    Entry _terms=new();
    Entry? _alternate;
    int _ask;
    Route _suggestion;
    bool _bargain;
    string _answer="";
    void Orbit()
    {
        if(_game.Active==null){Ledger();return;}
        _game.ArriveAtOrbit();
        Save();
        Approach(new DriveIn(_game).Lineup()[0]);
    }
    void ResumeOffer()=>MeetAt(Page.Orbit,_game.Driver(_rival).Car);
    void Approach(int id,Route? location=null,int? stake=null)
    {
        _rival=id;
        var driver=_game.Driver(id);
        _terms=new DriveIn(_game).Quote(id,location??driver.Route,stake);
        _alternate=null;
        _answer="";
        _bargain=false;
        MeetAt(Page.Orbit,driver.Car);
    }
    void Clubs()
    {
        if(_game.Active==null){Ledger();return;}
        string scores=string.Join("     /     ",Career.Clubs.Select((name,i)=>name+" "+_game.Standings[i]+"/4"));
        Confirm("Club standings",scores+"\n"+_game.Goal,"Visit the drive-in",Orbit);
    }
    void Another(int direction)
    {
        int[] order=new DriveIn(_game).Lineup();
        PassTo(order[Wrap(Array.IndexOf(order,_rival)+direction,order.Length)]);
    }
    void PassTo(int id)
    {
        if(_lot==null||_lot.Passing||_rival==id)return;
        _lineup=null;
        _lot.Pass(id);
        Stream($"Cars/{_game.Driver(id).Car.ModelId}.glb",$"World/Visitor{VisitorMotion.Look(id)}.glb");
        _focus="";
        ResetBindings();
    }
    bool _showingLine;
    void TickMeet()
    {
        if(_lot==null||_screen is not (Page.Orbit or Page.RivalCar))return;
        if(_screen==Page.Orbit&&_lineup==null&&_showingLine!=(_lot.AtWindow&&!_lot.Gone))QueueRedraw();
        if(_lot.Ready&&_dialog==null&&!_radioOpen) {
            Approach(_lot.Next);
            return;
        }
        if(_lot.Setup is {} engine&&!_lot.Gone&&_dialog==null) {
            _foe.VolumeDb=_volume+_lot.EngineVolumeDb;
            _foe.Rev(engine,_lot.Rpm,_lot.Gas,_lot.Inspecting?EngineMic.EngineBay:EngineMic.Outside);
        } else _foe.Silence();
    }
    string Farewell(Rival driver)
    {
        if(driver.BoughtFromPlayer)return "Guess I’ll take your old ride for a spin myself.";
        if(_answer!="")return "No deal, then. Catch you next time.";
        if(_rival==12)return "The cup can wait. Come find me when you’re ready.";
        if(driver.Meetings>0&&driver.WonLast)return "Still owe you that rematch. See you around.";
        return DriveIn.Style(_rival) switch {
            0=>"Suit yourself. I’m heading down to the strip.",
            1=>"All right. I’ll save you a spot at the lights.",
            2=>"Somebody’s gotta give this rear end a workout.",
            3=>"Maybe next time. Don’t scratch that paint.",
            4=>"I’ll be up on the boulevard if you change your mind.",
            5=>"Your loss. It’s a beautiful night for a run.",
            6=>"No sweat. I’ll take the long way home.",
            7=>"Give me a holler when you’re ready for the curves.",
            8=>"Fair enough. I’ve got a time to beat.",
            9=>"Guess I’ll find somebody else to line up with.",
            10=>"Catch you at the strip, then.",
            _=>"Keep it shiny. See you around."
        };
    }
    void Counter()
    {
        _ask=_terms.Stake;
        _suggestion=_terms.Route;
        _bargain=true;
        SetPage(Page.Orbit);
    }
    void OfferTerms()
    {
        _terms=new DriveIn(_game).Quote(_rival,_suggestion,_ask);
        string venue=_terms.Course.Name;
        _answer=_terms.Stake==_ask
            ? $"Deal. {Money(_ask)} at {venue}. Ready to line up?"
            : $"I won’t put up {Money(_ask)}. I’ll do {Money(_terms.Stake)} at {venue}. What do you say?";
        Route favorite=_game.Driver(_rival).Route;
        _alternate=null;
        if(_terms.Stake<_ask&&favorite!=_suggestion) {
            var home=new DriveIn(_game).Quote(_rival,favorite,_ask);
            if(home.Stake>_terms.Stake) {
                _alternate=home;
                _answer=$"I’ll risk {Money(_terms.Stake)} at {venue}. Come to {home.Course.Name} and I’ll put up {Money(home.Stake)}.";
            }
        }
        _bargain=false;
        _lot?.Reply(_terms.Stake==_ask);
        SetPage(Page.Orbit);
    }
    void CourseBoard(Route route)
    {
        _where=route;
        if(_boardChoice>=12)_boardChoice=0;
        MeetAt(Page.Board,Owned);
    }
    bool _garageOffer;
    Texture2D? _offerPhoto;
    static bool IsElenaIntake(Listing ad)=>ad.Source==Source.Trunk&&ad.Owner==1&&ad.Part?.Code=="Intake/SBC/four";
    void ReturnFromOffer() { if(_garageOffer)Home();else ResumeOffer(); }
    void StartOffer(Listing ad)
    {
        _garageOffer=_screen==Page.Garage;
        _ad=ad;
        if(IsElenaIntake(ad)) {
            // Resolve the photo once on entry. A failed load in _Draw would
            // leave the player without any buttons, including Pass.
            _offerPhoto??=OptionalTexture("Illustrations/Elena.png");
            bool showScene=_offerPhoto==null||_game.CurrentLight!=Light.Night;
            SetPage(Page.Offer);
            if(_garage!=null)_garage.Root.Visible=showScene;
            if(_lot!=null)_lot.Root.Visible=showScene;
        } else Seller(ad);
    }
    void Propose(Entry next)
    {
        if(!Owned.Running) {Tell(Owned.Issue);return;}
        _entryReturn=_screen;
        _event=next;_where=next.Route;
        MeetAt(Page.Entry,next.Solo?Owned:_game.Driver(next.Opponent).Car);
    }
    void ReturnMeet()
    {
        if(_entryReturn==Page.Board)CourseBoard(_where);
        else if(_entryReturn==Page.Orbit)ResumeOffer();
        else Orbit();
    }
    void NightPanel(string heading,string detail)
    {
        Fade(R(788,0,812,900),true,0,.85);
        Fill(R(1003,21,570,857),Coal,8,9);
        Text(heading,1032,46,36,Cream,Bold,395);
        Right(Money(_game.Cash),1410,48,133,33,Gold,Bold);
        Text(detail,1034,96,21,Faint,Medium,502);
        RuleAt(1034,142,506);
    }
    void DrawMeet()
    {
        if(_screen==Page.Offer) {
            var a=_ad!;
            // Frame the nighttime photo for daytime calls. Without the photo
            // the same offer and controls sit over the current scene.
            bool fullScreen=_offerPhoto!=null&&_game.CurrentLight==Light.Night;
            if(fullScreen)DrawTextureRect(_offerPhoto!,Full,false);
            else if(_offerPhoto!=null) {
                Fill(Full,Opacity(Dark,.82));
                Fill(R(337,38,926,563),Cream,4,14);
                DrawTextureRect(_offerPhoto,R(352,53,896,504),false);
                Text("Elena at the Orbit",366,559,27,Ink,Hand,517);
                Right("BELLFLOWER, CALIF.",902,569,330,17,Rule,Type);
                Text(_game.Time,41,37,25,Gold,Bold);
            } else {
                Fill(Full,Opacity(Dark,.62));
                Fill(R(337,276,926,77),Coal,6,8);
                Text(a.Name,374,293,34,Cream,Bold,654);
                Right(_game.Time,1030,297,196,27,Gold,Medium);
            }
            CashTag(false);
            int x=fullScreen?27:337,y=_offerPhoto==null?363:fullScreen?665:627,w=fullScreen?811:926;
            Fill(R(x,y,w,211),Panel,6,8);Bar(x+14,y+23,91,Amber,5);
            Text(a.Seller,x+37,y+14,31,Amber,Bold);
            Text(a.Pitch,x+37,y+58,25,Cream,Medium,w-73);
            Button(R(x+30,y+132,265,53),"Inspect intake",()=>Seller(a),Key.E,true);
            Button(R(x+309,y+132,w-537,53),"Buy for "+Money(a.Price)+"   /   5 min",()=>{
                a.Inspect(false);
                if(!Commit(_game.Buy(a)))return;
                _ad=null;
                if(Owned.FitIssue(a.Part!.Spec)=="")Bench(Slot.Intake);else Home();
                Tell("Elena’s intake is on the shelf.");
            },Key.F);
            BackButton(ReturnFromOffer,"Pass",x+w-212,y+134,177);
            return;
        }
        if(_screen==Page.RivalCar){DrawRivalCar();return;}
        if(_screen==Page.Board){DrawBoard();return;}
        if(_screen==Page.Entry){DrawEntry();return;}
        DrawConversation();
    }
    void DrawConversation()
    {
        if(_lineup!=null){DrawLineup(_lineup);return;}
        var driver=_game.Driver(_rival);
        var offer=_terms;
        _showingLine=_lot!.AtWindow&&!_lot.Gone;
        NightPanel("Orbit Drive-In",_game.ShortDate+"   "+_game.Time+(_lot.Passing?"":"    /    "+driver.Home));
        Cmd(29,23,247,Listening?_radio.Label:"Radio off",Key.F2,ToggleRadio,size:20);
        if(_lot.Passing) {
            if(_showingLine) {
                Text(driver.Name,1033,162,35,Cream,Bold,509);
                Text(driver.Car.Model.Title,1034,208,24,Gold,Medium,510);
                Fill(R(29,719,866,153),Panel,7,8);
                Text(driver.First.ToUpperInvariant(),65,741,21,Gold,Bold);
                Paragraph("“"+Farewell(driver)+"”",65,782,783,26,Cream,Medium,2);
            }
            Text("UP NEXT",1034,334,20,Amber,Bold);
            var next=_game.Driver(_lot.Next);
            Text(next.Name,1034,376,33,Cream,Bold,509);
            Text(next.Car.Model.Title,1034,422,24,Faint,Medium,509);
            Button(R(1032,716,510,56),"Skip to next driver",()=>Approach(_lot.Next),Key.Space);
            Cmd(1032,800,245,"Map",Key.M,City);Cmd(1291,800,251,"Garage",Key.G,Home);
            _escape=City;
            return;
        }
        Text(driver.Name,1033,162,35,Cream,Bold,509);
        Text(driver.Car.Model.Title,1034,208,24,Gold,Medium,510);
        string intro=driver.Quote;
        string words=_game.Cash<5?"Keep your money tonight. A shift at the shop should get you back in the running.":
            _answer!=""?_answer:$"{intro} How about {Money(offer.Stake)} at {offer.Course.Name}?";
        if(_showingLine||_bargain||_answer!="") {
            Fill(R(29,689,866,183),Panel,7,8);
            Bar(49,710,68,Amber,4);
            Text(driver.First.ToUpperInvariant(),65,728,21,Gold,Bold);
            Paragraph("“"+words+"”",65,766,783,26,Cream,Medium,3);
        }
        if(_bargain) {
            Text("WHERE SHOULD WE RACE?",1034,262,20,Amber,Bold);
            for(int i=0;i<Course.All.Length;i++){
                var road=Course.All[i];
                Button(R(1032,301+55*i,510,47),road.Name,()=>_suggestion=road.Route,GroupKeys[i],active:_suggestion==road.Route);
            }
            Text("YOUR STAKE",1034,596,20,Amber,Bold);
            var preview=_game.Enter(_rival,route:_suggestion);
            Right(preview.Label,1195,594,347,21,Teal,Medium);
            void Adjust(int amount)=>_ask=Math.Clamp(_ask+amount,5,Math.Max(5,Math.Min(200,_game.Cash)));
            Button(R(1032,633,116,53),"− $5",_ask>5?()=>Adjust(-5):null,Key.A);
            Centered(Money(_ask),1151,640,270,30,Cream,Bold);
            Button(R(1426,633,116,53),"+ $5",_ask<Math.Min(200,_game.Cash)?()=>Adjust(5):null,Key.D);
            Button(R(1032,717,510,59),"Make the offer",_game.Cash>=_ask?OfferTerms:null,Key.E,true);
            BackButton(()=>{_bargain=false;SetPage(Page.Orbit);},"Keep the last offer",1032,799,510);
            return;
        }
        RuleAt(1033,257,507);
        Text(offer.Course.Name,1034,280,30,Cream,Bold,508);
        string status=offer.Kind==RaceKind.Invitational?"Summer cup":offer.Ladder?"Counts toward the cup":DriveIn.IsGuest(_rival)?"Guest race":"Friendly";
        Text($"{offer.Label}   /   {Distance(offer.Course.Length)}   /   {status}",1034,326,20,Faint,Medium,508);
        Fill(R(1032,372,510,70),Panel,5);
        Text("You risk  "+Money(offer.Stake),1050,391,25,Gold,Medium,213);
        Right("You can win  "+Money(offer.Prize),1257,391,266,25,Teal,Medium);
        bool cash=_game.Cash>=offer.Stake;
        Button(R(1032,465,510,58),cash?(_alternate==null?"You’re on":$"{offer.Course.Name} for {Money(offer.Stake)}"):"You need $5 to race",cash?()=>Propose(offer):null,Key.E,true);
        Button(R(1032,535,510,52),"Change the bet or course",cash?Counter:null,Key.B);
        Button(R(1032,599,245,52),"Pass",()=>Another(1),Key.N);
        Button(R(1291,599,251,52),"See lineup",OpenLineup,Key.L);
        _turn=Another;
        if(_alternate is { } other) {
            Button(R(1032,662,510,48),$"{other.Course.Name} for {Money(other.Stake)}",()=>{
                Propose(other);
            },Key.R,size:21);
        } else if(driver.Pink){
            bool pink=driver.Trust&&_game.Running>=2;
            Button(R(1032,662,510,48),pink?"Race for pink slips":driver.Trust?"Pink slips need a spare car":"Pink slips after two meetings",
                pink?()=>Propose(new DriveIn(_game).Quote(_rival,offer.Route,pink:true)):null,Key.P,size:21);
        }
        var ads=Listings(Source.Trunk);
        Cmd(1032,730,245,"Pop the hood",Key.I,InspectRival);
        // The parts list belongs to the whole drive-in. Only take a shortcut
        // to a personal offer when its seller is at the window.
        bool direct=ads.Length==1&&ads[0].Owner==_rival&&IsElenaIntake(ads[0]);
        Cmd(1291,730,251,direct?"Elena’s intake":$"Drive-in parts ({ads.Length})",Key.F,
            ads.Length==0?null:direct?()=>StartOffer(ads[0]):()=>Market(Source.Trunk),size:20);
        Cmd(1032,800,245,"Map",Key.M,City);Cmd(1291,800,251,"Garage",Key.G,Home);
        _escape=City;
    }
    Page _inspectionFrom;
    int InspectionId=>_inspectionFrom==Page.Entry?_event.Opponent:_rival;
    void InspectRival()
    {
        _inspectionFrom=_screen;
        _sounds.Play(Cue.HoodLatchOpen);
        MeetAt(Page.RivalCar,_game.Driver(InspectionId).Car);
    }
    void DrawRivalCar()
    {
        var d=_game.Driver(InspectionId);
        var car=d.Car;
        bool entry=_inspectionFrom==Page.Entry;
        var deal=entry?_event:_terms;
        NightPanel("Under the hood",d.Name+"    /    "+d.Home);
        Text(car.Model.Title,1034,162,29,Gold,Bold,508);
        Text(car.Engine.Label,1034,207,27,Cream,Medium,508);
        void Part(int row,string label,Slot slot) {
            int y=269+row*54;
            RuleAt(1034,y-11,506);
            Text(label,1034,y,21,Faint,Medium,127);
            Right(car.Fitted.TryGetValue(slot,out var p)?p.Spec.Name:"Missing",1164,y,376,22,Cream,Medium);
        }
        Part(0,"Intake",Slot.Intake);
        Part(1,"Carburetor",Slot.Carb);
        Part(2,"Ignition",Slot.Ignition);
        Part(3,"Exhaust",Slot.Headers);
        Part(4,"Cooling",Slot.Cooling);
        RuleAt(1034,528,506);
        Text($"{d.Meetings} meetings   /   {d.Wins} wins for {d.First}",1034,546,22,Faint,Medium,507);
        Text(deal.Course.Name,1034,591,26,Cream,Bold,362);
        Right(deal.Pink?"Pink slips":Money(deal.Stake)+" stake",1394,594,146,23,Gold,Medium);
        Text("ENGINE VIEW",1034,673,19,Amber,Bold);
        void View(int i) { _lot!.Angle=Wrap(i,3);_lot.Update(0); }
        Button(R(1032,710,160,51),"Front",()=>View(0),Key.Key1,active:_lot!.Angle==0);
        Button(R(1206,710,160,51),"Left",()=>View(1),Key.Key2,active:_lot.Angle==1);
        Button(R(1380,710,160,51),"Right",()=>View(2),Key.Key3,active:_lot.Angle==2);
        _turn=n=>View(_lot.Angle+n);
        void Close() {
            _sounds.Play(Cue.HoodSlam);
            if(entry)MeetAt(Page.Entry,car);else ResumeOffer();
        }
        BackButton(Close,entry?"Back to entry":"Back to offer",1032,799,245);
        Cmd(1291,799,251,"Ask for a rev",Key.W,_lot.Rev);
        Shortcut(Key.I,Close);
    }
    void DrawBoard()
    {
        var route=Course.Get(_where);
        NightPanel(route.Name,route.Style+"    /    "+Distance(route.Length)+"    /    "+_game.Time);
        Text("THE COURSE",1032,171,21,Amber,Bold);
        Paragraph(route.Tip,1032,209,486,23,Cream,Body,3);
        if(_where==Route.Harbor)
            Button(R(1032,278,510,49),"Clutch lesson    /    Free",OfferClutchLesson,Key.K,size:22);
        Button(R(1032,337,510,58),"Free practice    /    "+_game.Period,()=>Propose(_game.Solo(_where,true)),Key.P);
        Button(R(1032,405,510,58),"Time trial    /    Night",()=>Propose(_game.Solo(_where,false)),Key.T);
        Text("CHALLENGE A DRIVER",1034,501,20,Gold,Bold);
        void Choose(int n)=>_boardChoice=Wrap(_boardChoice+n,12);
        ArrowButtons(1362,488,12,_boardChoice,Choose,180);
        var rival=_game.Rivals[_boardChoice];
        Text(rival.Name,1033,553,32,Cream,Bold,427);
        Text(rival.Car.Model.Title,1034,600,22,Faint,Medium,482);
        var next=_game.Enter(_boardChoice,route:_where);
        Button(R(1032,646,510,59),next.Label+"    /    "+Money(next.Stake)+" stake",()=>Propose(next),Key.E,true);
        if(_where==Route.Harbor)
            Button(R(1032,715,510,58),"Burnout drag    /    "+Money(next.Stake)+" stake",()=>Propose(_game.Burnout(_boardChoice)),Key.B);
        BackButton(City,"Map",1032,796,242);Cmd(1292,796,249,"Drive-in",Key.O,Orbit);
        Plaque(Owned.Model.Title,Owned.Running?Owned.Badge:Owned.Issue,25,779,539);
    }
    string Distance(double meters)=>Options.Metric?(meters>999?$"{meters/1000:0.00} km":$"{meters:0} m"):
        meters>=402?$"{meters/1609.344:0.00} mi":$"{meters*3.28084:0} ft";
    string SpeedUnit=>Options.Metric?"km/h":"mph";
    double Speed(double mph)=>Options.Metric?mph*1.609344:mph;
    void DrawEntry()
    {
        var ev=_event;
        var c=ev.Course;
        var rival=ev.Solo?null:_game.Driver(ev.Opponent);
        int start=_game.StartMinute(ev);
        string when=start>_game.Minutes?"Starts at "+Career.At(start):$"{ev.Light}   /   {_game.Time}";
        NightPanel(ev.Label,$"{c.Name}   /   {Distance(c.Length)}   /   {when}");
        void Line(int row,string title,string value,Color? ink=null) {
            double y=165+row*48;
            Text(title,1032,y,21,Faint,Medium,134);Right(value,1181,y,362,22,ink??Cream,Medium);
            RuleAt(1034,y+37,507);
        }
        Line(0,"Your ride",Owned.Model.Title);
        Line(1,"Opponent",rival?.Name??"Solo");
        Line(2,"You risk",ev.Pink?Owned.Model.Short:ev.Stake>0?Money(ev.Stake):"No entry fee",ev.Pink?Alert:Gold);
        Line(3,"You can win",ev.Pink?rival!.Car.Model.Short:ev.Prize>0?Money(ev.Prize):ev.Free?"No wear or time cost":"Recorded time",Teal);
        if(ev.Bracket) {
            void Nudge(int n)=>ev.Dial=Math.Round(Math.Clamp(ev.Dial+n*.05,7.5,44),2);
            Text("DIAL-IN",1035,396,19,Amber,Bold);
            Button(R(1207,381,55,52),"−",()=>Nudge(-1),id:"Quicker dial",size:32);
            Centered(ev.Dial.ToString("0.00")+" sec",1267,390,211,29,Cream,Bold);
            Button(R(1485,381,55,52),"+",()=>Nudge(1),id:"Slower dial",size:31);
            Shortcut(Key.Minus,()=>Nudge(-1));Shortcut(Key.Equal,()=>Nudge(1));
            Paragraph($"Their dial is {ev.RivalDial:F2} s. Watch your light. Beating your dial can cost you the race.",1034,441,501,20,Faint,Body,2);
        } else {
            string note=ev.Kind==RaceKind.Burnout?
                "Hold "+(_pad?"RT":"W")+" to spin the rear tires. Lift in the green band for more grip. Both cars stage automatically, then race heads-up.":
                ev.Free?"Practice in the current light. Repeat the course without spending time or wearing out your car.":ev.Pink?"The winner takes both cars. If you lose, the parts on the car go with it.":c.Tip;
            Paragraph(note,1034,380,501,23,ev.Pink?Alert:Cream,Body,4);
        }
        Button(R(1032,505,248,48),Options.LaunchAssist?"Launch assist on":"Launch assist off",()=>{Options.LaunchAssist=!Options.LaunchAssist;Save();},Key.H,active:Options.LaunchAssist,size:21);
        Button(R(1293,505,246,48),"Clutch lesson",OfferClutchLesson,Key.K,size:21);
        Button(R(1032,564,248,49),Options.Cockpit?"Cockpit":"Chase camera",()=>{Options.Cockpit=!Options.Cockpit;Save();},Key.C,size:21);
        if(Owned.Auto) Centered(Owned.Box=="R"?"Race automatic":"Automatic",1293,574,246,22,Faint,Medium);
        else Button(R(1293,564,246,49),Options.Shifts==ShiftMode.Clutch?"Manual + clutch":Options.Shifts==ShiftMode.Manual?"Manual":"Assisted shifts",CycleShifts,Key.S,size:21);
        string problem=_game.Blocked(ev);
        if(problem==""&&!ev.Free&&_game.Minutes<Career.Dark) {
            bool night=ev.Light==Light.Night;
            string other=night?"sunset at "+Career.At(Math.Max(_game.Minutes,Career.Sunset)):"night at "+Career.At(Career.Dark);
            Button(R(1032,625,507,45),"Switch to "+other,()=>ev.Light=night?Light.Sunset:Light.Night,Key.L,size:21);
        }
        if(problem=="")Text(Options.LaunchAssist?"Hold W or RT to launch on green.":
            !Owned.Auto&&Options.Shifts==ShiftMode.Clutch?"Give it gas. Release Shift or X on green.":
            "Give it gas. Release Space or A on green.",1034,682,20,Faint,Body,505);
        else Paragraph(problem,1034,646,471,23,Alert,Body,3);
        void Enter(){
            if(ev.Pink)Confirm("Put up the title?","You could lose your "+Owned.Model.Title+" and everything on it.","Race for the cars",StartRun,true);
            else StartRun();
        }
        Button(R(1032,722,509,59),ev.Free?"Go to the start":"Go to the start    /    15 min",problem==""?Enter:null,Key.Enter,problem=="",danger:ev.Pink);
        BackButton(ReturnMeet,"Back",1032,799,246);Cmd(1290,799,251,"Garage",Key.G,Home);
        var title=rival?.Car.Model.Title??Owned.Model.Title;
        var subtitle=rival?.Car.Badge??Owned.Badge;
        Plaque(title,subtitle,27,785,628);
        if(rival!=null)Cmd(28,24,251,"Pop the hood",Key.I,InspectRival);
    }
}
