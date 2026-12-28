using Godot;
using System.IO;
namespace Bellflower;

public partial class Main
{
    // opt-in preview harness. Never follows the real career save path.
    readonly Queue<(string Photo,int Wait,Action Act)> _steps=[];
    readonly HashSet<string> _narrow=[];
    int _tick;
    string _folder="";
    void RecordTight(string s,int size,int w)
    {
        if(_narrow.Add(s))GD.Print("TIGHT ",_screen," ",s," ",size,"px / ",w);
    }
    void Step(string shot,Action? act=null,int wait=10)=>_steps.Enqueue((shot,wait,act??(()=>{})));
    void KeyShot(Key k,string capture="",int wait=5)=>Step(capture,()=>Press(k),wait);
    void Click(string name,string capture="",int wait=5)=>Step(capture,()=>{
        var target=_buttons.FirstOrDefault(x=>x.Label==name);
        Expect(target.Action!=null,"Control not found. "+name);
        Use(target.Action);
    },wait);
    void Expect(bool ok,string reason)
    {
        if(!ok)throw new InvalidDataException("TEST "+_screen+" / "+reason);
    }
    void StartTour()
    {
        _folder=System.Environment.GetEnvironmentVariable("BELLFLOWER_CAPTURE")??(_qa&&OS.HasFeature("editor")?ProjectSettings.GlobalizePath("res://../QA/Play"):ProjectSettings.GlobalizePath("user://test/screens"));
        Directory.CreateDirectory(_folder);GD.Print("TEST "+_folder);
        _scriptedRun=!_args.Contains("--live")&&!_args.Contains("--transmission")&&!_args.Contains("--clutch");
#if TOOLS
        if(_args.Contains("--reel")) {FilmReel();return;}
#endif
        if(_args.Contains("--burnout")){BurnoutChecks();return;}
        if(_args.Contains("--handling")){HandlingChecks();return;}
        if(_args.Contains("--yard")){YardChecks();return;}
        if(_args.Contains("--crash")){CrashChecks();return;}
        if(_args.Contains("--clutch")){LessonChecks();return;}
        if(_args.Contains("--transmission")){AutomaticChecks();return;}
        if(_args.Contains("--lineup")){LineupChecks();return;}
        if(_args.Contains("--flyby")){FlybyChecks();return;}
        if(_args.Contains("--phone")){PhoneChecks();return;}
        if(_args.Contains("--shifts")){ShiftChecks();return;}
        if(_args.Contains("--clock")){ClockChecks();return;}
        if(_args.Contains("--wash")){WashChecks();return;}
        if(_args.Contains("--tutorials")){TutorialChecks();return;}
        if(_args.Contains("--window")) {WindowChecks();return;}
        if(_args.Contains("--visitors")) {VisitorChecks();return;}
        if(_args.Contains("--sounds")) {SoundChecks();return;}
        if(_args.Contains("--radio")) {RadioChecks();return;}
        if(_args.Contains("--radio-reload")) {RadioReloadChecks();return;}
        if(_args.Contains("--resale")) {
            _game.Opened=true;
            _game.Buy(_game.Ads[0]);
            var comet=Car.Create(Catalogue.Models["comet"]);
            comet.Finish="aa2027";comet.Tune.Timing=11;
            _game.Cars.Add(comet);
            var spare=Part.Create(Catalogue.Parts["Intake/SBC/blower"],.13);
            _game.Shelf.Add(spare);
            Home();
            KeyShot(Key.N,"Ledger");
            KeyShot(Key.G);
            KeyShot(Key.Pagedown,"CarAd",18);
            KeyShot(Key.A);KeyShot(Key.E);
            Step("",()=>Expect(_game.AdFor(comet.Id)!=null && _game.Cash==395,"Car ad fee"));
            KeyShot(Key.Key2,"PartAd",14);
            KeyShot(Key.E);
            KeyShot(Key.W);KeyShot(Key.Enter,"Buyer",18);
            Step("",()=>Expect(CallCount==2 && _selling==comet.Id,"Buyer calls"));
            KeyShot(Key.A);KeyShot(Key.C,"Counter");
            KeyShot(Key.E);KeyShot(Key.Enter,"Sold",18);
            Step("",()=>Expect(_game.Cars.Count==1 && _game.Rivals.Any(r=>r.Car==comet),"Hand over car"));
            KeyShot(Key.G,"PartCall",14);
            KeyShot(Key.E);KeyShot(Key.Enter);
            Step("",()=>{_toast="";Expect(_game.Shelf.Count==0 && _game.MyAds.Count==0,"Sell spare");});
            KeyShot(Key.K,"Arrive",24);
            Step("Reunion",()=>{_lot!.Update(2.3);Expect(_game.Rivals[_rival].Car==comet,"Buyer at the Orbit");});
            KeyShot(Key.E,"RaceDeal");
            Step("",()=>{
                var loaded=_store.Load()!;
                Expect(_screen==Page.Entry && loaded.Start(_event).Other!.Car.Id==comet.Id &&
                    loaded.Rivals[_rival].Car.Tune.Timing==11,"Race the sold car after loading");
            });
            KeyShot(Key.Enter,"Start",20);
            Step("OldCar",()=>{
                AdvanceTo(7);
                Expect(_race!.Other!.Car==comet && _race.Other.Position>0,"Buyer is racing the Comet");
            });
            Step("",()=>AdvanceTo(170),1);
            Until("resale race result",()=>_screen==Page.Finish);
            Step("Rematch",()=>Expect(_game.Races==1 && !_game.Rivals[_rival].WaitingForRace &&
                _store.Load()!.Rivals[_rival].Car.Id==comet.Id,"Keep the buyer's car after racing"));
            return;
        }
        if(_args.Contains("--projects")) {
            _game.Opened=true;
            Expect(_game.Buy(_game.Ads[0])=="","Buy the Chevy");
            var chevy=Owned;
            var comet=Car.Create(Catalogue.Models["comet"]);
            _game.Cars.Add(comet);
            _game.NextDay();
            var deal=Listings(Source.Paper).First(a=>a.Part!=null && !Bellflower.Market.Special(a.Part.Spec) &&
                chevy.FitIssue(a.Part.Spec)!="" && comet.FitIssue(a.Part.Spec)=="");
            _game.Cash=Math.Max(_game.Cash,deal.Price);
            _ad=deal;
            Ledger();
            Step("ProjectLedger",()=>Expect(PartFit(deal.Part!.Spec).Contains("Comet"),"Name the other car"));
            KeyShot(Key.E,"ProjectSeller",18);
            KeyShot(Key.E);
            Step("",()=>Expect(_game.Active==chevy && _game.Shelf.Contains(deal.Part!) &&
                _store.Load()!.Shelf.Any(p=>p.Id==deal.Part!.Id),"Save part for the Comet"));
            return;
        }
        if(_args.Contains("--garage-orbit")) {
            _game.Opened=true;_game.Buy(_game.Ads[0]);
            if(_args.SkipWhile(a=>a!="--ride").Skip(1).FirstOrDefault() is string id) {
                var ride=Car.Create(Catalogue.Models[id]);
                _game.Cars.Add(ride);_game.ActiveId=ride.Id;
            }
            if(_args.Contains("--night"))_game.SkipTo(Career.Dark);
            Home();
            var bay=_garage!;
            Step("Default",wait:25);
            foreach(var (angle,height) in new[]{(75,-.047f),(130,.101f),(180,.49f),(232,.49f),
                    (321,-.047f),(355,-.047f),(0,.101f),(0,.49f),(270,.101f)})
                Step($"Orbit-{angle}-{height}",()=>bay.Orbit(Mathf.DegToRad(angle)-bay.Yaw,height-bay.Elevation),9);
            KeyShot(Key.E,"Orbit-Hood");
            KeyShot(Key.R);
            KeyShot(Key.Space);
            Step("",()=>CheckGarageOrbit(bay));
            return;
        }
        if(_args.Contains("--hoses")){HoseChecks();return;}
        if(_args.Contains("--engine-motion")){EngineMotionChecks();return;}
        if(_args.Contains("--conditions")) {
            // Put all five ratings on one test page and in the same workbench tab.
            var listing=_game.Ads[0];
            var car=listing.Car!;
            listing.Inspect(true);
            foreach(var part in car.Fitted.Values)part.Wear=part.Damage=0;
            car[Slot.Cleaner].Wear=.23;
            car[Slot.Carb].Wear=.50;
            car[Slot.Intake].Wear=.75;
            car[Slot.Headers].Wear=.90;
            car[Slot.Exhaust].Wear=1;
            Step("Conditions-Seller",()=>Seller(listing),32);
            Step("Conditions-Bench",()=>{
                Expect(_game.Buy(listing)=="","Condition preview purchase");
                Bench(Slot.Exhaust);
            },24);
            KeyShot(Key.Up,"Conditions-Meter",18);
            return;
        }
        if(_args.Contains("--plates")){PlateChecks();return;}
        if(_args.Contains("--wear")){FinishChecks();return;}
        if(_args.Contains("--walls")) {
            OpenShowroom();_hideLabels=true;
            Step("",()=>Expect(RoofReview.Check(_garage!)==0,"Roof intersects shop fixtures"),24);
            for(int i=0;i<RoofReview.Count;i++) {
                int index=i;
                Step($"Wall-{i:00}",()=>_roofView=index);
            }
            Step("",()=>{_roofView=-1;Title();});return;
        }
        if(_args.Contains("--exhibit")){ExhibitChecks();return;}
        if(_args.Contains("--bench")){FrameChecks();return;}
        if(_args.Contains("--wrench")){WrenchChecks();return;}
        if(_args.Contains("--mirror")){MirrorChecks();return;}
        if(_args.Contains("--diner")) {
            _game.Opened=true;_game.Buy(_game.Ads[0]);
            if(_args.Contains("--after-dark"))_game.SkipTo(Career.Dark);
            Home();
            Step("",Orbit,14);
            Step("Approach",()=>_lot!.Update(.98),5);
            Step("Invite",()=>_lot!.Update(2.3),8);
            KeyShot(Key.B);
            KeyShot(Key.Key2,"Terms");
            for(int i=0;i<7;i++)KeyShot(Key.D);
            KeyShot(Key.E,"Counter");
            KeyShot(Key.I);
            Step("Inspect",()=>_lot!.Update(.6));
            KeyShot(Key.Key2,"InspectLeft");
            KeyShot(Key.Key3,"InspectRight");
            Step("",()=>Expect(_screen==Page.RivalCar&&_lot is {Inspecting:true,Hood:1,Angle:2}&&
                _lot.Featured==_game.Driver(_rival).Car,"Rival engine and inspection angles"));
            KeyShot(Key.Escape);
            Step("Window",()=>Expect(_lot is {Parked:true,Hood:0}&&_alternate!=null,"Return to the same parked car and both offers"));
            KeyShot(Key.E,"Agreed");
            Step("",()=>Expect(_screen==Page.Entry&&_event.Stake==30&&_event.Prize==30&&_event.Route==Route.Boulevard,"Keep deal after looking at car"));
            KeyShot(Key.Escape);
            KeyShot(Key.N,"Goodbye",3);
            Step("Leaves",()=>{Expect(_lot!.Passing&&_rival==0,"Outgoing driver says goodbye");_lot.Update(2.27);},2);
            Step("Pause",()=>{_lot!.Update(.94);Expect(_lot.Gone&&!_lot.Ready,"Empty lane between drivers");},2);
            Step("",()=>_lot!.Update(1),3);
            Step("Next",()=>_lot!.Update(2.3));
            Step("",()=>Expect(_rival==4&&_game.Day==0&&_game.Races==0,"Passing is free"));
            Step("",()=>Approach(1));
            Step("Elena",()=>_lot!.Update(2.3));
            Step("",()=>Expect(_buttons.Any(b=>b.Key==Key.F&&b.Label=="Elena’s intake"),"Elena offers her own intake"));
            KeyShot(Key.F,"ElenaOffer");
            Step("",()=>Expect(_screen==Page.Offer&&_ad?.Owner==_rival,"Elena's shortcut opens her offer"));
            KeyShot(Key.Escape);
            KeyShot(Key.N);
            KeyShot(Key.Space);
            Step("",()=>{
                Expect(_rival!=1&&_buttons.Any(b=>b.Key==Key.F&&b.Label=="Drive-in parts (1)"),"Passing clears Elena's shortcut");
                var order=new DriveIn(_game).Lineup();
                Approach(order[Wrap(Array.IndexOf(order,8)-1,order.Length)]);
            });
            KeyShot(Key.N);
            KeyShot(Key.Space);
            Step("Ray",()=>_lot!.Update(2.3));
            Step("",()=>Expect(_rival==8&&_lot?.Featured==_game.Driver(8).Car&&
                _buttons.Any(b=>b.Key==Key.F&&b.Label=="Drive-in parts (1)"),"Ray shows the shared parts list"));
            KeyShot(Key.F,"DriveInParts");
            Step("",()=>Expect(_screen==Page.Market&&_source==Source.Trunk&&_ad?.Owner==1,"The intake still belongs to Elena"));
            KeyShot(Key.Escape,"BackToRay");
            Step("",()=>Expect(_screen==Page.Orbit&&_rival==8&&_lot is {Parked:true}&&
                _terms.Opponent==8,"Closing the parts list keeps Ray's race offer"));
            Step("",()=>Approach(0));
            KeyShot(Key.B);
            KeyShot(Key.Key2);
            for(int i=0;i<7;i++)KeyShot(Key.D);
            KeyShot(Key.E);KeyShot(Key.R);
            Step("",()=>Expect(_screen==Page.Entry&&_event.Stake==45&&_event.Prize==118&&_event.Route==Route.Harbor,"Accept the other course"));
            KeyShot(Key.Escape);
            KeyShot(Key.F,"Parts");
            KeyShot(Key.Escape);
            Step("",()=>Expect(_screen==Page.Orbit,"Back from parts"));
            Step("",()=>{_game.Standings[0]=1;_game.Rivals[1].Meetings=2;_game.Cars.Add(Car.Create(Catalogue.Models["falcon"]));Approach(1);});
            KeyShot(Key.P,"Titles");
            Step("",()=>Expect(_event.Pink&&_screen==Page.Entry,"Title race"));
            KeyShot(Key.Escape);
            Step("",()=>{_game.Standings[0]=4;_game.Standings[1]=4;Orbit();});
            Step("Vince",()=>{Expect(_rival==12&&_terms.Kind==RaceKind.Invitational,"Cup invitation");_lot!.Update(2.3);});
            return;
        }
        if(_args.Contains("--routes")) {CheckRoads();return;}
        if(_args.Contains("--live")){LiveChecks();return;}
        if(_args.Contains("--parts")){PartsChecks();return;}
        if(_args.Contains("--room")){
            _game.Opened=true;_game.Buy(_game.Ads[0]);
            Home();Step("Garage-Lagoon",()=>Expect(RoofReview.Check(_garage!)==0,"Roof intersects shop fixtures"),36);
            RoomChecks();return;
        }
        if(_args.Contains("--meet")){
            var ad=_game.Ads[0];_game.Opened=true;_game.Buy(ad);Home();RouteChecks();return;
        }
        Step("00-Title",wait:33);
        KeyShot(Key.H,"01-Help");
        KeyShot(Key.Escape);
        KeyShot(Key.O,"02-Settings");
        KeyShot(Key.Escape);
        KeyShot(Key.Enter,"03-Ledger");
        KeyShot(Key.Pagedown,"03-Ledger-2");
        Step("",()=>{
            var ads=_game.Ads.Where(a=>a.Source==Source.Paper&&!a.Sold).ToArray();
            var pitches=ads.Select(a=>a.Pitch.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);
            Expect(ads.Length==30&&pitches.Count==ads.Length&&!pitches.Contains(""),"Distinct descriptions on both pages");
            Expect(ads.Where(a=>a.Car!=null).All(a=>Registration.Valid(a.Car!.Model,a.Car.Plate)),"Listed registrations");
            GD.Print($"TEST Ledger / {ads.Count(a=>a.Car!=null)} cars / {ads.Count(a=>a.Part!=null)} parts / {pitches.Count} unique descriptions");
        },1);
        Step("",()=>Expect(_sheet==1 && _ad==Listings(Source.Paper).Where(a=>a.Car!=null).ElementAt(8),"Second page car"));
        KeyShot(Key.Up);
        Step("",()=>Expect(_sheet==0 && _ad==Listings(Source.Paper).Where(a=>a.Part!=null).ElementAt(6),"Previous page part"));
        KeyShot(Key.Down);
        KeyShot(Key.E,"03-SecondSeller",12);
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Ledger && _sheet==1,"Return to second page"));
        Click("previous");
        KeyShot(Key.E,"04-Inspect",12);
        KeyShot(Key.I,"05-Hood",36);
        KeyShot(Key.F,"06-Tested");
        KeyShot(Key.O,"07-Haggle");
        KeyShot(Key.E,"08-Garage",16);
        Step("",()=>{
            Expect(_game.Cash==435&&Owned.ModelId=="210","Expected $435 after a test and a $285 offer.");
            Expect(_store.Load()?.Cash==435,"Saving the purchase");
            GD.Print("TEST Purchase and reload passed");
        });
        MoreChecks();
    }
    int _hoseShot=-1;
    void HoseChecks()
    {
        SetPage(Page.Showroom);
        _hideLabels=true;
        foreach(string id in new[]{"210","rambler","willys","deuce","f100","charger","boost"}) {
            Step(id+"-engine",()=>{
                var m=Catalogue.Models[id=="boost"?"210":id];
                var bay=Workshop(BenchBuild.Create(m,m.Engine,id=="boost"?3:0));
                bay.Select(Viewpoint.Engine);
                _hoseShot=-1;
                foreach(string name in new[]{"UpperHose","LowerHose"}) {
                    var line=bay.Auto.Nodes[name];
                    Expect(line.IsVisibleInTree() && line.GetParent()==bay.Auto.Nodes["Radiator"],name+" missing");
                }
            },15);
            Step(id+"-upper",()=>_hoseShot=0,12);
            Step(id+"-lower",()=>_hoseShot=1,12);
        }
    }
    void HoseView()
    {
        var bay=_garage!;
        var motor=bay.Auto.Motor!;
        var lens=bay.Camera;
        bool upper=_hoseShot==0;
        lens.Fov=44;
        lens.GlobalPosition=motor.ToGlobal(!upper?Shop.V(-.33,.175,-.439):
            bay.Auto.Nodes["Blower"].Visible?Shop.V(.242,1.177,-.427):Shop.V(-.172,1.073,-.407));
        lens.LookAt(motor.ToGlobal(upper?Shop.V(.137,.802,-.43):Shop.V(-.17,.405,-.462)),Vector3.Up);
    }
    void EngineMotionChecks()
    {
        _game.Opened=true;
        Expect(_game.Buy(_game.Ads[0])=="","Motion preview purchase");
        Owned.Tune=Tune.Factory(Owned.Engine);
        foreach(var part in Owned.Fitted.Values)part.Wear=part.Damage=0;
        Home();
        var model=_garage!.Auto;
        var motor=model.Motor!;
        var radiator=model.Nodes["Radiator"].GlobalTransform;
        var battery=model.Nodes["Utilities"].GlobalTransform;
        var crank=motor.ToGlobal(Shop.V(0,.44,.37));
        double clean=0;
        void Sample(string name,int frames,Action<double,double> verify)
        {
            double sum=0,peak=0;
            int count=0;
            Until(name,()=>{
                double angle=Math.Abs(motor.Rotation.Z);
                Expect(_screen==Page.Tune && angle<=.01601,"Engine travel");
                Expect(motor.ToGlobal(Shop.V(0,.44,.37)).DistanceTo(crank)<.00001,"Flywheel alignment");
                Expect(radiator.IsEqualApprox(model.Nodes["Radiator"].GlobalTransform)
                    && battery.IsEqualApprox(model.Nodes["Utilities"].GlobalTransform),"Body fixtures moved");
                foreach(string name in new[]{"UpperHose","LowerHose"}) {
                    var hose=model.Nodes[name];
                    var tank=model.Nodes[name+"Tank"];
                    var port=model.Nodes[name+"Port"];
                    Expect(hose.ToGlobal(tank.Position).DistanceTo(tank.GlobalPosition)<.00001f &&
                        hose.ToGlobal(port.Position).DistanceTo(port.GlobalPosition)<.00001f,name+" moved off its seat");
                }
                peak=Math.Max(peak,angle);
                sum+=angle*angle;
                if(++count<frames)return false;
                double rms=Math.Sqrt(sum/count);
                GD.Print($"TEST {name} / RMS {rms*1000:F3} mrad / peak {peak*1000:F3} mrad");
                verify(rms,peak);
                return true;
            });
        }
        Step("Clean",TuneUp,50);
        Sample("Healthy idle",90,(r,p)=>{clean=r;Expect(r>0&&p<.001,"Smooth idle");});
        Step("Lean",()=>ChangeSetting(-8),45);
        Sample("Lean idle",90,(r,p)=>Expect(r>clean*2,"Mixture response"));
        KeyShot(Key.R,"Corrected",70);
        Sample("Corrected idle",60,(r,p)=>Expect(r<clean*1.2,"Mixture recovery"));
        KeyShot(Key.W,"Rev",5);
        Sample("Throttle blip",45,(r,p)=>Expect(p>.003,"Torque reaction"));
        Step("",wait:180);
        Sample("Settled idle",60,(r,p)=>Expect(r<clean*1.2,"Throttle recovery"));
        Step("Worn",()=>{Owned[Slot.Plugs].Wear=.9;_setup=new(_trial);},40);
        long before=0;
        Step("",()=>before=_engine.DeliveredMisfires,1);
        Sample("Worn plugs",180,(r,p)=>{
            long misses=_engine.DeliveredMisfires-before;
            GD.Print($"TEST {misses} missed strokes delivered / {_engine.Underruns} audio skips");
            Expect(misses>0 && _engine.Failure==null && r>clean*3 && p>.004,"Misfire response");
        });
        KeyShot(Key.Escape);
        Step("",()=>Expect(motor.Rotation.IsZeroApprox()&&Owned.Tune.Mixture==0,"Stopped engine"));
    }
    void MoreChecks()
    {
        KeyShot(Key.I,"Garage-Motor",18);
        Step("",()=>Expect(_garage!.View==Viewpoint.Engine&&_escape!=null,"Garage engine controls"));
        KeyShot(Key.Escape);
        KeyShot(Key.C,"Garage-Interior",14);
        Step("",()=>Expect(_garage!.View==Viewpoint.Cabin&&_escape!=null,"Garage cabin controls"));
        KeyShot(Key.Escape);
        KeyShot(Key.U,"Garage-Under",19);
        Step("",()=>Expect(_garage!.View==Viewpoint.Gearbox&&_escape!=null,"Garage underbody controls"));
        KeyShot(Key.Escape);
        Step("09-Workbench-side",()=>{_garage!.Yaw=1.57f;_toast="";});
        Step("10-Workbench-rear",()=>_garage!.Yaw=-2.364f);
        RoomChecks();
        KeyShot(Key.F,"11-Keys");
        KeyShot(Key.Escape);
        KeyShot(Key.B,"12-Tools");
        KeyShot(Key.S,"13-Shop");
        Click("Intake/SBC/four","14-Manifold");
        KeyShot(Key.E,"15-FirstTask");
        KeyShot(Key.E);
        KeyShot(Key.Escape);
        Step("16-Cancel",()=>Expect(_game.Shelf.Any(p=>p.Spec.Key=="four")&&Owned[Slot.Intake].Spec.Value==2,"Cancel kept old intake"));
        KeyShot(Key.E);
        Assemble(Slot.Intake,21);
        Step("17-NoCarb",()=>{
            Expect(!Owned.Fitted.ContainsKey(Slot.Carb)&&Owned[Slot.Intake].Spec.Value==4,"2-barrel moved to shelf");
            Expect(_slot==Slot.Carb&&_screen==Page.Bench,"Missing carb selected");
        });
        KeyShot(Key.S);
        Click("Carb/4/v600","18-OrderCarb");
        KeyShot(Key.E);
        Assemble(Slot.Carb,15);
        Step("19-Fitted",()=>{
            Expect(Owned.Running&&Owned[Slot.Carb].Spec.Value==600,"First carb install");
            Expect(_game.Shelf.Count==2&&_game.Learned.Count==2,"Two used parts saved");
            Expect(_store.Load()?.Active?[Slot.Carb].Spec.Value==600,"Save/load upgrade");
            GD.Print("TEST 600 CFM installed. ",_setup.Horsepower," hp / cash ",_game.Cash);
        });
        NextChecks();
    }
    void CheckGarageOrbit(Garage bay)
    {
        Expect(bay.Spinning,"Garage rotation did not start");
        var yaw=bay.Yaw;
        bay.Update(1.0/60);
        Expect(bay.Yaw>yaw,"Garage rotation did not advance");
        var space=bay.Root.Named<Node3D>("Driveway")!;
        var yard=space.Named<Node3D>("Outside")!;
        var fixtures=Shop.Walk(space).OfType<MeshInstance3D>()
            .Where(n=>n.IsVisibleInTree()&&!yard.IsAncestorOf(n))
            .Select(n=>(Mesh:n,Bounds:(n.GlobalTransform*n.GetAabb()).Grow(.1f)))
            .Where(f=>f.Bounds.End.Y>.2f).ToArray();
        var model=bay.Car.Model;
        var corners=new Vector3[8];
        for(int i=0;i<8;i++)
            corners[i]=Shop.V((i%2==0?-1:1)*model.Width*.0127,i<4?.23:bay.Auto.Belt,(i%4<2?-1:1)*model.Length*.0127);
        var frame=GetViewport().GetVisibleRect();
        foreach(float elevation in new[]{-.047f,.101f,.49f}) {
            bay.Elevation=elevation;
            for(int degree=0;degree<360;degree++) {
                bay.Yaw=Mathf.DegToRad(degree);
                bay.Update(0,true);
                var eye=bay.Camera.GlobalPosition;
                foreach(var corner in corners) {
                    if(!frame.HasPoint(bay.Camera.UnprojectPosition(corner)))
                        throw new InvalidDataException($"Car cropped at {degree} degrees, elevation {elevation}");
                    foreach(var f in fixtures)
                        if(f.Bounds.IntersectsSegment(eye,corner))
                            throw new InvalidDataException($"Blocked at {degree} degrees, elevation {elevation} by {f.Mesh.GetPath()}");
                }
            }
        }
        bay.Orbit(.1f,0);
        Expect(!bay.Spinning,"Manual orbit did not stop rotation");
        GD.Print($"TEST Garage orbit clear at 3 heights across 360 degrees / {fixtures.Length} fixtures");
    }
    void RoomChecks()
    {
        KeyShot(Key.V,"Room-Workbench");
        KeyShot(Key.D,"Room-Service");
        KeyShot(Key.D,"Room-Rack");
        KeyShot(Key.A);
        KeyShot(Key.A);
        KeyShot(Key.Key4,"Room-Paper");
        Step("",()=>Expect(_screen==Page.Ledger,"Workbench newspaper"));
        KeyShot(Key.Escape);
        KeyShot(Key.V);
        KeyShot(Key.D);
        KeyShot(Key.Key4,"Room-Shift");
        Step("",()=>Expect(_screen==Page.Work&&_shift!=null&&_garage!.Car!=Owned,"Customer ticket is missing"));
        KeyShot(Key.Escape);KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Garage&&!_garage!.AtWall,"Could not return to car"));
    }
    void NextChecks()
    {
        KeyShot(Key.T,"20-Tune",34);
        var initial=0d;
        Step("",()=>{initial=_setup.Vacuum;Expect(_engine.Streaming&&_engine.Failure==null,"Engine audio never started");});
        for(int i=0;i<3;i++)KeyShot(Key.A);
        KeyShot(Key.Key2);
        for(int i=0;i<3;i++)KeyShot(Key.D);
        Step("21-Idle",()=>Expect(_setup.Vacuum>initial,"Timing and mixture change vacuum"));
        KeyShot(Key.W,"22-Rev",26);
        Step("",()=>{Expect(_freeRpm>1150&&_engine.Failure==null,"Rev test");GD.Print("TEST Audio ",_freeRpm," rpm, vacuum ",initial," -> ",_setup.Vacuum);});
        KeyShot(Key.Enter);
        KeyShot(Key.P,"23-Paint",20);
        Click("Tangerine","24-Preview");
        KeyShot(Key.H);
        KeyShot(Key.Escape);
        Step("",()=>{
            Expect(_screen==Page.Garage&&Owned.Finish!="cf511f"&&!Owned.Scoop&&_game.Cash==306,"Paint cancel");
            Expect(!_engine.Streaming,"Engine audio did not fade out");
        },20);
        RouteChecks();
    }
    void RouteChecks()
    {
        KeyShot(Key.M,"25-Map");
        KeyShot(Key.Y,"26-Yard");
        KeyShot(Key.Escape);
        KeyShot(Key.O,"",24);
        Step("27-Orbit",()=>_lot!.Update(2.3));
        KeyShot(Key.F,"28-Offer");
        KeyShot(Key.Escape);
        KeyShot(Key.N);
        Step("",()=>_lot!.Update(6),3);
        Step("Orbit-Next",()=>_lot!.Update(2.3));
        KeyShot(Key.Left);
        Step("",()=>_lot!.Update(6),3);
        Step("",()=>_lot!.Update(2.3));
        KeyShot(Key.B);
        KeyShot(Key.Key2);
        for(int i=0;i<7;i++) KeyShot(Key.D);
        KeyShot(Key.E,"Orbit-Counter");
        KeyShot(Key.E,"Orbit-Road");
        Step("",()=>Expect(_screen==Page.Entry&&_event.Route==Route.Boulevard&&_event.Stake==30&&_event.Prize==30,"Road counter"));
        KeyShot(Key.Escape);
        KeyShot(Key.B);
        KeyShot(Key.Key1);
        KeyShot(Key.A,"Orbit-Negotiate");
        KeyShot(Key.E,"29-Club",25);
        KeyShot(Key.E,"30-Entry");
        Step("",()=>Expect(_screen==Page.Entry&&_event.Ladder&&_event.Opponent==0&&_event.Stake==25&&_event.Prize==98,"Frank challenge"));
        RunChecks();
    }
    partial void RunChecks();
    void Assemble(Slot part,int budget)
    {
        for(int i=0;i<budget+8;i++) {
            int n=i;
            Step(n switch{1 or 4 or 8 or 12 or 17=>"Install-"+part+"-"+Pad(n),_=>""},()=>{
                if(_job!=null) {
                    Expect(_job.Slot==part,"Job slot");
                    Press(Key.E);
                }
            },3);
        }
        Step("",()=>Expect(_job==null&&_screen==Page.Bench,"Job did not end"));
    }
    void ExhibitChecks()
    {
        Step("Entry-Title",wait:29);
        var active=_game.ActiveId;
        var listing=ShowCar.Id;
        var saved=_game.Opened;
        var oldCash=_game.Cash;
        var day=_game.Day;
        KeyShot(Key.V,"Ford-Showroom",23);
        Step("",()=>Expect(_screen==Page.Showroom&&_garage!.Car.ModelId=="f100","Showroom entry"));
        KeyShot(Key.C,"Ford-Cabin",12);
        Step("Ford-Glovebox",()=>{_garage!.Orbit(-.682f,-.276f);_garage.Distance=.74f;});
        KeyShot(Key.R,"Ford-Center");
        KeyShot(Key.B,"Ford-Bed",12);
        KeyShot(Key.Escape);
        KeyShot(Key.H,"Ford-Front",11);
        KeyShot(Key.Key2,"Ford-Side");
        KeyShot(Key.Key3,"Ford-Tail");
        KeyShot(Key.L,"Ford-Gate");
        KeyShot(Key.R);
        KeyShot(Key.D,"Ford-Door");
        KeyShot(Key.E,"Ford-Panels");
        KeyShot(Key.I,"Ford-Engine");
        KeyShot(Key.U,"Ford-Lift");
        KeyShot(Key.Escape);
        KeyShot(Key.H);
        KeyShot(Key.V,"Index");
        Click(Catalogue.Models["210"].Title,"Chevy-Showroom");
        KeyShot(Key.C,"Chevy-Cabin");
        KeyShot(Key.Escape);
        KeyShot(Key.Right);
        KeyShot(Key.Left);
        Step("",()=>Expect(_garage!.Car.ModelId=="210","Showroom navigation"));
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Title&&_game.Opened==saved&&_game.ActiveId==active&&_game.Cash==oldCash&&
            _game.Day==day&&_garage!.Car.Id==listing,"Showroom changed the career"));
        if(_args.Contains("--all")) {
            KeyShot(Key.V);
            foreach(var m in Catalogue.Models.Values) {
                KeyShot(Key.V,"",2);
                Click(m.Title,"",2);
                Step("",()=>Expect(_screen==Page.Showroom&&_garage!.Car.Model==m,"Wrong index entry"),2);
            }
            KeyShot(Key.Escape);
        }
    }

    MeshInstance3D? _plateView;
    void PlateChecks()
    {
        OpenShowroom("charger");
        _hideLabels=true;
        bool all=_args.Contains("--all");
        var ids=all?Catalogue.Models.Keys.ToArray():new[]{"charger","f100","210","delivery","elcamino","pickup","ranchero"};
        foreach(string id in ids) {
            Step("",()=>{
                _plateView=null;
                var car=Car.Create(Catalogue.Models[id]);
                car.Patina=id=="charger"?.12:id=="210"?.91:.53;
                _garage!.Put(car);
                Expect(Registration.Valid(car.Model,car.Plate),"plate class "+id);
                foreach(var key in new[]{"FrontPlate","BackPlate"}) {
                    var face=_garage.Auto.Nodes[key].GetNode<MeshInstance3D>("Registration");
                    var size=face.GetAabb().Size;
                    Expect(face.IsVisibleInTree()&&Math.Abs(size.X-.3048)<.001&&Math.Abs(size.Y-.1524)<.001,key+" size "+id);
                }
                GD.Print("TEST Plates ",id," ",car.Plate);
            },2);
            foreach(string end in new[]{"BackPlate","FrontPlate"})
                Step(id+"-"+end,()=>_plateView=_garage!.Auto.Nodes[end].GetNode<MeshInstance3D>("Registration"),all?5:12);
        }
        Step("",()=>{_plateView=null;GD.Print($"TEST {ids.Length*2} license plates");Title();});
    }
    int _roofView=-1;
    void TickTour()
    {
        if(_steps.Count==0){GD.Print("RESULT passed / ",_screen," / $",_game.Cash," / ",_game.Races," events");GetTree().Quit();return;}
        try {
            var step=_steps.Peek();
            if(_tick==0){step.Act();if(_garage!=null&&_garage.Root.Visible&&_screen!=Page.Tune&&_wash==null)_garage.Update(0,true);}
            if(_roofView>=0)RoofReview.Angle(_garage!,_roofView);
            if(_hoseShot>=0)HoseView();
            if(_plateView!=null) {
                var lens=_garage!.Camera;
                lens.Fov=29;
                lens.GlobalPosition=_plateView.ToGlobal(new Vector3(.04f,.042f,.45f));
                lens.LookAt(_plateView.GlobalPosition,Vector3.Up);
            }
            _tick++;
            if(_untilStep!=null) {
                if(!_untilStep()) {
                    Expect(_tick<step.Wait,"Timed out waiting for "+_waiting);
                    return;
                }
                _untilStep=null;
            } else if(_tick<step.Wait)return;
            _tick=0;
            if(step.Photo!="")Capture(step.Photo);
            _steps.Dequeue();
        } catch(Exception ex){GD.PushError("TEST "+ex);SetProcess(false);GetTree().Quit(2);}
    }
    void Capture(string name)
    {
        using var image=GetViewport().GetTexture().GetImage();
        Expect(image.SavePng(Path.Combine(_folder,name+".png"))==Error.Ok,"Snapshot");
        GD.Print("CAPTURE ",name," ",_screen," $",_game.Cash," ",image.GetSize());
    }
}
