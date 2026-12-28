using Godot;
namespace Bellflower;

public partial class Main
{
    void YardChecks()
    {
        _game.Opened=true;
        Options.AdaptiveResolution=false;
        if(_args.Contains("--ultra"))Options.Quality=2;
        if(_args.Contains("--low"))Options.Quality=0;
        ApplyOptions();
        if(_args.Contains("--night"))_game.SkipTo(Career.Dark);
        else if(_args.Contains("--sunset"))_game.SkipTo(Career.Sunset);
        if(_args.Contains("--dusk"))_game.SkipTo(Career.Dark-5);
        if(_args.Contains("--bare")) {
            Ledger();
            Click("Auto Wrecking","01-No-car");
            KeyShot(Key.W,"02-No-car-yard",18);
            Step("",()=>Expect(_yard is {Walking:true} && _game.Active==null,"Walk before buying a car"));
            KeyShot(Key.Escape);
            KeyShot(Key.Escape);
            Step("",()=>Expect(_screen==Page.Ledger&&_game.Active==null,"Counter leads back to the Ledger"));
            return;
        }
        var car=Car.Create(Catalogue.Models[_args.Contains("--demo")?"comet":"mustang"]);
        _game.Cars.Add(car);_game.ActiveId=car.Id;
        City();
        KeyShot(Key.Y,"01-Counter");
        if(_args.Contains("--demo")){YardWalkthrough();return;}
        if(_args.Contains("--all")) {YardFleet();return;}
        PointerClick("Walk the yard","");
        Step("02-Entry",()=>Expect(_yard is {Walking:true,Facing:0},"First donor at the gate"),24);
        if(_args.Contains("--gallery")||_args.Contains("--office")||_args.Contains("--flicker")) {YardPerimeter();return;}
        KeyShot(Key.E);
        Until("open hood",()=>_yard!.Inspecting);
        Step("03-Bay",wait:15);
        if(_args.Contains("--parts")) {YardHardware();return;}
        var initial=_game.ClockSeconds;
        int money=_game.Cash;
        int count=_game.Ads.Count;
        SalvagePull order=null!;
        Step("",()=>{
            order=_picks[_pick]!;
            Expect(order.Job.Slot==Slot.Carb && order.Items.Count==2,"Test donor has a carburetor and cleaner");
            Expect(_yard!.Auto.Nodes["WingNut"].Visible,"Cleaner fitted");
        });
        Click("Pull part","04-Wing",30);
        PointerClick("Bolt","");
        Step("05-Fuel",()=>Expect(!_yard!.Auto.Nodes["WingNut"].Visible,"Cleaner lifted"),21);
        Click("Bolt","06-Link",26);
        Click("Bolt","07-Nut",26);
        for(int i=0;i<4;i++)KeyShot(Key.E,wait:7);
        Click("Bolt","08-Quote",22);
        Step("",()=>Expect(order.Job.Done && _game.Cash==money && _game.Shelf.Count==0 && _game.ClockSeconds==initial,
            "Lifting the carb has no cost before checkout"));
        PointerClick("Pay Walt","");
        Step("09-Picked",()=>{
            Expect(_game.Cash==money-order.Price && _game.Shelf.SequenceEqual(order.Items) &&
                _game.ClockSeconds==initial+order.Minutes*60 && _game.Ads.Count==count,"Pay the displayed price and time once");
            var saved=_store.Load();
            Expect(saved?.Salvage?.Cars[0].Fitted.ContainsKey(Slot.Carb)==false &&
                saved.Shelf[0].Id==order.Main.Id && saved.Shelf[0].Wear==order.Main.Wear,"Save the same hardware and depleted donor");
            Expect(!_yard!.Auto.Nodes["TwoBarrel"].Visible,"No phantom carburetor");
            _toast="";
        },24);
        KeyShot(Key.Escape);
        Until("close hood",()=>_yard!.Walking);
        void Turn(float yaw,float pitch=-.12f) {
            var motion=new Vector2(_yard!.Yaw-yaw,_yard.Pitch-pitch)/.00252f;
            _Input(new InputEventMouseMotion {Relative=motion,ScreenRelative=motion});
        }
        Step("10-Walk",()=>Turn(0),13);
        KeyShot(Key.F2);
        Hold(Key.W,10);
        Step("",()=>Expect(_yard!.Feet.Y>6.25f,"Radio pauses walking"));
        Lift(Key.W);
        KeyShot(Key.Escape);
        Hold(Key.W);
        Until("walk along the aisle",()=>_yard!.Feet.Y<.36f);
        Lift(Key.W,20);
        Step("11-Donor",()=>Turn(-Mathf.Pi/2,-.194f),15);
        Step("",()=>Expect(_yard!.Facing==4,"Face B2 using mouse look"));
        Hold(Key.W);
        Until("walk up to bumper",()=>_yard!.Feet.X>1.70f);
        Lift(Key.W,17);
        Step("",()=>{
            var bay=_yard!.Bays[4];
            float gap=-bay.Local(_yard.Feet).Y-bay.Length*.5f;
            Expect(gap is >.33f and <.46f,"Angled bumper stops the player");
            _Input(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=true});
            _Input(new InputEventMouseButton {ButtonIndex=MouseButton.Left,Pressed=false});
        });
        Until("open second donor",()=>_yard!.Inspecting);
        PadPress(JoyButton.DpadDown);
        PadPress(JoyButton.A);
        Step("",()=>Expect(_yard!.Selected==4 && _pull!=null && _pick>0,"Controller selects a part on B2"));
        PadPress(JoyButton.A);
        PadPress(JoyButton.B);
        Step("12-Cancel",()=>{
            Expect(_pull==null && _yard!.Inspecting && _game.Shelf.Count==2 &&
                _game.Cash==money-order.Price && _game.ClockSeconds==initial+order.Minutes*60,"Cancel restores donor without payment");
            _toast="";
        });
        PadPress(JoyButton.B);
        Until("close second hood",()=>_yard!.Walking);
        Step("",()=>Turn(0));
        Hold(Key.A);
        Until("move to aisle",()=>_yard!.Feet.X<.5f);
        Lift(Key.A,14);
        Hold(Key.W);
        Until("walk up to Walt",()=>_yard!.AtCounter);
        Lift(Key.W,14);
        Step("13-Office",()=>Turn(0,.068f),14);
        KeyShot(Key.E);
        Step("",()=>Expect(_screen==Page.Market && _yard==null && Listings(Source.Yard).Count()==10,"Counter stock remains for sale"));
        KeyShot(Key.W,wait:14);
        Step("",()=>Expect(_yard!.Facing==0 && !_yard.Donors[0].Car.Fitted.ContainsKey(Slot.Carb),"Return to the same stock"));
        KeyShot(Key.Escape);
        KeyShot(Key.Escape);
        KeyShot(Key.G,wait:20);
        Step("",()=>Expect(_screen==Page.Garage&&_garage!.Car==car,"Leave yard for own garage"));
    }

    // A deterministic 30 fps playthrough for the movie writer. Input still
    // goes through the regular walkthrough, fasteners, price and shelf.
    void YardWalkthrough()
    {
        void Pan(float yaw,float pitch,int frames) {
            float y=0,p=0;
            Until("turn",()=>{
                var yard=_yard!;
                if(_tick==1) {y=yard.Yaw;p=yard.Pitch;}
                float t=Mathf.SmoothStep(0,1,(float)_tick/frames);
                var motion=new Vector2(yard.Yaw-Mathf.Lerp(y,yaw,t),yard.Pitch-Mathf.Lerp(p,pitch,t))/.00252f;
                _Input(new InputEventMouseMotion {Relative=motion,ScreenRelative=motion});
                return _tick>=frames;
            });
        }
        if(_args.Contains("--neon")) {
            KeyShot(Key.W,wait:32);
            Pan(-.019f,-.312f,40);
            Hold(Key.W,20);Lift(Key.W,4);
            Pan(-.019f,-.143f,26);
            Step("02-Puddle",()=>Expect(Math.Abs(_yard!.Feet.Y-4.71f)<.22f,"Stand by the wet ruts"),35);
            Hold(Key.W,14);
            Pan(-.017f,.132f,60);
            Lift(Key.W,8);
            Step("03-Sign",wait:45);
            Hold(Key.W,4);
            Pan(0,.552f,29);
            Lift(Key.W,9);
            Step("04-Tubes",()=>Expect(_yard!.Feet.Y< -3 && _yard.Walking,"Look up under the sign"),64);
            return;
        }
        Step("",wait:53);
        KeyShot(Key.W,wait:38);
        Pan(.031f,-.081f,34);
        Step("",wait:25);
        Pan(1.519f,-.047f,49);
        Hold(Key.W,76);Lift(Key.W,5);
        Pan(1.173f,.019f,23);
        Step("02-Stacks",()=>Expect(_yard!.Feet.X< -5.8f,"Walk past A1 to the stripped cars"),24);
        Pan(.662f,.057f,26);
        Step("",wait:18);
        Pan(-.052f,-.208f,32);
        Hold(Key.D,76);Lift(Key.D,6);
        Pan(.964f,-.171f,36);
        Hold(Key.W,19);Lift(Key.W);
        Pan(1.035f,-.376f,20);
        KeyShot(Key.E,wait:72);
        Step("",()=>Expect(_yard!.Selected==0 && _picks[0]!.Job.Slot==Slot.Carb,"Standing at A1"),6);
        KeyShot(Key.E,wait:49);
        for(int n=0;n<8;n++)KeyShot(Key.E,wait:n is 0 or 1 or 2 or 6?32:n==7?70:18);
        Step("",()=>Expect(_pull!.Job.Done,"At checkout"),3);
        KeyShot(Key.E,wait:54);
        Step("",()=>Expect(_game.Shelf.Count==2&&Owned.FitIssue(_game.Shelf[0].Spec)=="","Both parts on the shelf"),3);
        KeyShot(Key.Escape,wait:19);
        Pan(0,-.093f,27);
        Hold(Key.D,19);Lift(Key.D);
        Hold(Key.W,61);Lift(Key.W,6);
        Pan(1.548f,-.159f,44);
        Step("",wait:28);
        Pan(-1.311f,-.043f,78);
        Step("",wait:26);
        Pan(-.01f,-.517f,48);
        Step("03-Tracks",wait:18);
        Pan(-.01f,.111f,34);
        Step("04-Alameda",wait:35);
        Hold(Key.W,43);
        Pan(-.01f,-.046f,39);
        Lift(Key.W,6);
        Step("",()=>Expect(_yard!.AtCounter,"Reach office"),23);
        KeyShot(Key.E,wait:20);
    }

    void YardHardware()
    {
        foreach(var slot in SalvageLot.Parts) {
            Click("Yard "+slot);
            Click("Pull part",slot+"-First",24);
            Until(slot+" fasteners",()=>{
                var job=_pull!.Job;
                if(job.Done)return true;
                if(_tick%7==0) {
                    var pt=_yard!.Project(_yard.Auto.Target(job));
                    Expect(R(25,108,1025,674).HasPoint(pt),job.Point+" on engine");
                    Press(Key.E);
                }
                return false;
            });
            Step(slot+"-Ticket",wait:18);
            KeyShot(Key.Escape,wait:21);
            Step("",()=>Expect(_game.Cash==725 && _game.Shelf.Count==0 && _yard!.Auto.Nodes["WingNut"].Visible,"Cancel on the counter restores parts"));
        }
        KeyShot(Key.Escape);
        Until("walk",()=>_yard!.Walking);
        KeyShot(Key.Escape);
    }

    void YardPerimeter()
    {
        void WalkTo(string name,float x,float z,float angle,float pitch=-.11f) {
            Step(name,()=>{
                var yard=_yard!;
                var goal=new Vector2(x,z);
                yard.Stop();
                yard.Look(yard.Yaw,yard.Pitch);
                for(int i=0;i<290&&yard.Feet.DistanceTo(goal)>.072f;i++)yard.Move(.032f,goal-yard.Feet,false);
                Expect(yard.Feet.DistanceTo(goal)<.09f,$"Walk to {name} via {goal}, stopped at {yard.Feet}");
                yard.Stop();
                yard.Look(-angle,-pitch);
                yard.Move(0,default,false);
            },15);
        }
        if(_args.Contains("--flicker")) {
            if(_args.Contains("--rain"))WalkTo("03-Lit",-.42f,4.711f,-.019f,-.129f);
            else WalkTo("03-Lit",-.451f,-3.638f,-.099f,.557f);
            Until("loose contact in the E",()=>_yard!.Neon.Contact<.01f);
            Step("04-Dim",wait:2);
            Until("neon recovers",()=>_yard!.Neon.Contact==1);
            Step("05-Restored",wait:13);
            Step("",()=>CheckNeonTiming(_yard!.Neon));
            return;
        }
        if(_args.Contains("--office")) {
            WalkTo("03-Ground",-.133f,5.83f,-.024f,-.455f);
            WalkTo("04-Alameda",.916f,-.883f,.146f,.105f);
            WalkTo("05-Counter",-.236f,-4.67f,.057f,.023f);
            WalkTo("06-Door",1.237f,-5.467f,-.306f,-.105f);
            WalkTo("07-Return",1.237f,-5.4f,2.928f,-.262f);
            WalkTo("08-Treads",.211f,-1.347f,2.872f,-.763f);
            WalkTo("09-Side",.127f,1.527f,1.411f,-.251f);
            WalkTo("10-Yard",-.125f,3.641f,.053f,-.153f);
            WalkTo("11-Neon",-.451f,-3.638f,-.099f,.557f);
            WalkTo("12-Glass",1.356f,-5.197f,.998f,.577f);
            WalkTo("13-Puddles",-.42f,4.711f,-.019f,-.129f);
            WalkTo("14-Reflection",.743f,4.587f,.209f,-.55f);
            return;
        }
        WalkTo("03-West",-.61f,6.18f,1.196f);
        WalkTo("04-Stack",-6.11f,5.99f,1.192f,.035f);
        WalkTo("05-Aisle",-8.82f,5.66f,-.066f,-.041f);
        WalkTo("06-Pickup",-8.82f,.144f,.743f,.053f);
        WalkTo("07-Rear",-8.82f,-4.581f,-2.474f);
        WalkTo("08-West-bays",-8.82f,.35f,-1.108f);
        WalkTo("09-Gate",-8.82f,5.65f,-1.665f);
        WalkTo("10-Entry",-.25f,6.18f,-.496f);
        WalkTo("11-East",4.14f,6.114f,-1.328f);
        WalkTo("12-Ranchero",8.82f,5.664f,-.794f,.086f);
        WalkTo("13-East-bays",8.82f,-.15f,1.04f);
        WalkTo("14-East-rear",8.82f,-4.745f,2.384f);
        WalkTo("15-East-stack",8.82f,-.35f,-.81f,-.206f);
    }

    void CheckNeonTiming(AlamedaNeon sign)
    {
        // Advance only the sign. Check long quiet intervals and brief dips
        // without waiting several minutes or changing the career clock.
        foreach(int fps in new[]{30,120}) {
            int fall=-1,rise=-1,count=0;
            bool dim=sign.Contact<.98f;
            for(int frame=0;frame<fps*180;frame++) {
                sign.Tick(1f/fps);
                bool now=sign.Contact<.98f;
                Expect(sign.Contact>=0&&sign.Contact<=1,"Contact stays in range");
                if(now&&!dim) {
                    if(rise>=0)Expect(frame-rise>=12*fps&&frame-rise<=32*fps,"Interval between flickers");
                    fall=frame;
                    count++;
                }
                if(!now&&dim) {
                    if(fall>=0)Expect(frame-fall>.18f*fps&&frame-fall<.5f*fps,"Short dip in the E");
                    rise=frame;
                }
                dim=now;
            }
            Expect(count is >=5 and <=14,"Occasional flicker");
            GD.Print($"TEST Neon {count} dips in 180 s at {fps} fps");
        }
    }

    void YardFleet()
    {
        int checkedCars=0,points=0;
        var models=Catalogue.Models.Values.ToArray();
        for(int offset=0;offset<models.Length;offset+=SalvageLot.Capacity) {
            int batch=offset;
            Step("",()=>{
                var yard=_game.VisitYard();
                for(int i=0;i<yard.Cars.Count;i++)yard.Cars[i]=Car.Create(models[(batch+i)%models.Length],0,.72,Check.Visual);
                Press(Key.W);
            },8);
            Step("",()=>{
                var yard=_yard!;
                foreach(int i in new[]{0,3,1,4,2,5}) {
                    if(batch+i>=models.Length)continue;
                    yard.Look(yard.Yaw,0);
                    for(int j=0;j<80 && yard.Feet.Y>WreckingYard.Lane(i)+.056;j++)
                        yard.Move(.05f,Vector2.Up,false);
                    yard.Stop();
                    yard.Look(WreckingYard.Side(i)*Mathf.Pi/2,0);
                    yard.Move(0,default,false);
                    Expect(yard.Facing==i,"Reach "+SalvageLot.Bay(i));
                    yard.Open();yard.Update(.55f,null);
                    var auto=yard.Auto;
                    foreach(var slot in SalvageLot.Parts) {
                        var work=new WorkOrder(auto.Car,slot,null);
                        while(!work.Done) {
                            yard.Update(.54f,work);
                            var pt=yard.Project(auto.Target(work));
                            Expect(R(110,146,876,618).HasPoint(pt),auto.Model.Id+" "+work.Point+" on screen");
                            points++;
                            work.Advance();
                        }
                    }
                    yard.Close();yard.Update(.48f,null);
                    checkedCars++;
                }
            });
            KeyShot(Key.Escape);
        }
        Step("",()=>{
            Expect(checkedCars==models.Length,"Cover every donor model");
            GD.Print($"YARD {checkedCars} models, {points} tool positions");
        });
    }
}
