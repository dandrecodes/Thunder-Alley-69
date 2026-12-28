using Bellflower;
using static System.Math;

static class HandlingChecks
{
    static Car Stock(string id="mustang") => Car.Create(Catalogue.Models[id]);
    static void Fit(Car car,Slot slot,string key) =>
        car.Fitted[slot]=Part.Create(car.Shop(slot).Single(p=>p.Key==key));

    // Settle the drivetrain at the chosen entry speed. Release the speed
    // constraint *before* applying the driver's input, even during braking.
    static Drive Roll(Car car,double mph=55,int gear=3,Route route=Route.Foundry,bool wear=false)
    {
        var d=new Drive(car,Course.Get(route),0,wear);
        d.Stage(new(.2),1);
        d.Leave(0);
        d.Gear=Min(gear,d.Setup.Gears.Length);
        for(int i=0;i<90;i++) {
            d.Speed=mph*.44704;
            d.Tick(new(.16),Race.Step,ShiftMode.Manual);
        }
        d.Speed=mph*.44704;
        d.Position=0;
        return d;
    }

    static void RunFor(Drive d,int ticks,InputState input)
    {
        for(int i=0;i<ticks;i++)d.Tick(input,Race.Step,ShiftMode.Manual);
    }

    // Opt-in long sweep. Drive the same physical cars as the player, with
    // no damage accumulation between runs and no competing car in the lane.
    public static void Fleet(Action<bool,string> check)
    {
        foreach(string setup in new[]{"factory","street","strip","worn","keyboard"}) {
            int count=0;
            foreach(var model in Catalogue.Models.Values) {
                var car=Car.Create(model);
                switch(setup) {
                    case "street":
                        Fit(car,Slot.Tires,"wide"); Fit(car,Slot.Springs,"low");
                        Fit(car,Slot.Shocks,"firm"); Fit(car,Slot.Bars,"roll"); Fit(car,Slot.Diff,"lsd");
                        break;
                    case "strip":
                        Fit(car,Slot.Tires,"slick"); Fit(car,Slot.Clutch,car.Auto?"stall":"race");
                        Fit(car,Slot.Shocks,"drag"); Fit(car,Slot.Bars,"traction");
                        Fit(car,Slot.Diff,"lsd"); Fit(car,Slot.Axle,"3.73");
                        break;
                    case "worn":
                        foreach(var slot in new[]{Slot.Wheels,Slot.Tires,Slot.Shocks,Slot.Springs,Slot.Bars,Slot.Brakes})
                            car[slot].Wear=.79;
                        break;
                }
                double[] levels=setup switch { "factory"=>[.5,.8,1], "keyboard"=>[.84], _=>[.5,1] };
                foreach(var course in Course.All.Where(c=>!c.Drag))
                foreach(double skill in levels) {
                    var d=new Drive(car,course,-course.Lane,false);
                    d.Stage(new(1),1);
                    d.Leave(0);
                    int tick=0;
                    InputState held=default;
                    while(!d.Finished&&!d.Failed&&d.Elapsed<240) {
                        var input=d.Driver(skill,Race.Step);
                        if(setup=="keyboard") {
                            // Approximate digital pedals and keys held for 300 ms.
                            if(tick++%36==0)held=new(input.Gas>.32?1:0,input.Brake>.35?1:0,
                                Round(input.Steer,MidpointRounding.AwayFromZero));
                            input=held;
                        }
                        d.Tick(input,Race.Step);
                    }
                    check(d.Finished&&d.Scrapes==0&&double.IsFinite(d.Trap),
                        $"{model.Id} / {setup} / {course.Name} / {skill} / scrapes {d.Scrapes} / {d.Reason}");
                    count++;
                }
            }
            Console.WriteLine($"Handling  /  {setup}  /  {count} road runs clear");
        }
    }

    public static void Run(Action<bool,string> check)
    {
        var stopped=Roll(Stock(),0,1);
        RunFor(stopped,120,new(0,1,1));
        check(stopped.Position==0 && stopped.Side==0 && stopped.Yaw==0 && stopped.BodySlip==0 &&
            stopped.Slip==0 && stopped.TireAngle>.3,"steering at rest turns the wheels only");

        var rolling=Roll(Stock(),7,1);
        RunFor(rolling,60,new(.12,Steer:1));
        check(rolling.Side>.15 && rolling.Yaw>0 && rolling.Slip==0,"low speed turn without tire chatter");

        var untouched=Roll(Stock(),45,3,Route.Canyon);
        untouched.Position=138;
        RunFor(untouched,160,new(.22));
        check(untouched.Heading>.06 && untouched.TireAngle==0 && untouched.Yaw==0,
            "the road can bend under a car with no steering input");

        var right=Roll(Stock());
        var left=Roll(Stock());
        RunFor(right,60,new(.16,Steer:1));
        RunFor(left,60,new(.16,Steer:-1));
        check(right.Side is >.34 and <.62 && right.TireAngle<.15 && right.LatG>.55,"responsive turn-in at 55 mph");
        check(Abs(right.Side+left.Side)+Abs(right.Yaw+left.Yaw)+Abs(right.BodySlip+left.BodySlip)<1e-8,
            "left and right turns mirror each other");
        RunFor(right,55,new(.16,Steer:-1));
        check(right.Yaw<-.1 && right.LatG<-.35,"a quick reversal responds in the new direction");

        foreach(double mph in new[]{45,75}) {
            var tap=Roll(Stock(),mph);
            RunFor(tap,12,new(.16,Steer:1));
            RunFor(tap,348,new(.16));
            check(tap.Side is >.2 and <.62 && Abs(tap.Heading)<.01 && Abs(tap.SideSpeed)<.04 &&
                tap.Scrapes==0 && tap.TimeLost==0,$"100 ms steering tap settles at {mph} mph");
        }
        foreach(double mph in new[]{55,75,100}) {
            var change=Roll(Stock(),mph);
            RunFor(change,48,new(.16,Steer:1));
            RunFor(change,312,new(.16));
            double side=change.Side;
            RunFor(change,600,new(.16));
            check(side is >1.8 and <4.5 && Abs(change.Side-side)<.2 && Abs(change.SideSpeed)<.04 &&
                change.Scrapes==0,$"no delayed swing after a lane change at {mph} mph");
        }

        var flash=Roll(Stock());
        while(flash.Elapsed<2 && flash.Cornering==CornerState.Gripping)
            flash.Tick(new(.16,Steer:1),Race.Step,ShiftMode.Manual);
        check(flash.Cornering==CornerState.Understeer && !flash.Sliding,"ignore brief front slip in driving hints");
        RunFor(flash,20,new(.16,Steer:1));
        check(flash.Sliding,"show sustained understeer");

        Drive Arc(Car car,double steer=.8,double brake=0) {
            var d=Roll(car);
            RunFor(d,135,new(brake==0?.16:0,brake,steer));
            return d;
        }
        var steady=Arc(Stock());
        var push=Arc(Stock(),1);
        check(push.Cornering==CornerState.Understeer && push.FrontSlide>.25 && push.RearSlide<.05 &&
            push.UndersteerSeconds>.25 && push.OversteerSeconds==0,"front grip breaks first at excess steering lock");
        check(steady.Cornering==CornerState.Gripping && steady.LatG>push.LatG && steady.Slip<.05,
            "unwinding the wheel a little yields more lateral grip");
        var hardBrake=Arc(Stock(),brake:1);
        check(hardBrake.Speed<steady.Speed && hardBrake.LatG<steady.LatG*.75 && hardBrake.Side<steady.Side*.7,
            "hard braking leaves less grip for turning");

        Drive Bend(double mph) {
            var d=Roll(Stock(),mph,2,Route.Canyon);
            d.Position=1076;
            RunFor(d,255,new(.23,Steer:1));
            return d;
        }
        var fast=Bend(55);
        var slow=Bend(50);
        check(fast.Side<slow.Side-1 && fast.UndersteerSeconds>.6 && slow.Scrapes==0,"excess entry speed runs wide on Canyon Road");

        Drive Exit(double gas,bool wear=false) {
            var d=Roll(Stock("nova"),35,2,wear:wear);
            RunFor(d,70,new(gas,Steer:.72));
            return d;
        }
        var tail=Exit(1);
        var balanced=Exit(.2);
        check(tail.Cornering==CornerState.Oversteer && tail.Sliding && tail.RearSlide>tail.FrontSlide+.3 &&
            tail.BodySlip<-.065 && tail.Yaw>balanced.Yaw && balanced.Cornering==CornerState.Gripping,
            "rear drive torque swings the tail left in a right turn");
        check(tail.WheelTurn>tail.FrontWheelTurn && tail.OversteerSeconds>0,"driven tires can spin faster than the fronts");
        var freeRev=Roll(Stock("nova"),35,2);
        for(int i=0;i<70;i++)freeRev.Tick(new(1,Steer:.72,Clutch:true),Race.Step,ShiftMode.Clutch);
        check(freeRev.Rpm>tail.Rpm && freeRev.Spin<.01 && freeRev.OversteerSeconds==0 &&
            Abs(freeRev.BodySlip)<Abs(tail.BodySlip),"revving with the clutch down sends no torque to the rear tires");
        var powered=Exit(1);
        var coast=Exit(1);
        RunFor(powered,170,new(1,Steer:.72));
        RunFor(coast,170,new(0));
        RunFor(tail,46,new(.1,Steer:-1));
        RunFor(tail,124,new(.1));
        check(powered.Scrapes>0 && tail.Scrapes==0 && tail.Side<coast.Side-.35 && Abs(tail.BodySlip)<.015 &&
            Abs(tail.Heading)<.03 && tail.Cornering==CornerState.Gripping,"lifting and countersteering catches the slide");
        check(tail.Car.Odometer==0 && tail.Car[Slot.Tires].Wear==0,"practice leaves the tires alone");
        var race=Exit(1,true);
        check(race.Car[Slot.Tires].Wear>Exit(.2,true).Car[Slot.Tires].Wear,"power slides wear race tires faster");

        var wide=Stock(); Fit(wide,Slot.Tires,"wide");
        var slick=Stock(); Fit(slick,Slot.Tires,"slick");
        var worn=Stock(); worn[Slot.Tires].Wear=.85;
        check(Arc(wide).LatG>steady.LatG+.07 && Arc(slick).LatG<steady.LatG-.1 && Arc(worn).LatG<steady.LatG-.1,
            "wide ovals, drag slicks and worn tires give distinct cornering limits");
        var street=Stock();
        Fit(street,Slot.Springs,"low"); Fit(street,Slot.Shocks,"firm"); Fit(street,Slot.Bars,"roll");
        var sport=Arc(street);
        check(sport.Setup.CgHeight<steady.Setup.CgHeight && sport.Setup.Roll<steady.Setup.Roll &&
            sport.Side>steady.Side && sport.Setup.YawResponse>steady.Setup.YawResponse,"street suspension responds sooner");
        var truck=Roll(Stock("f100"));
        check(truck.Setup.RearWeight<steady.Setup.RearWeight && truck.Setup.CgHeight>steady.Setup.CgHeight,
            "a pickup has a taller, more front-heavy setup than a Mustang");

        var strip=Course.Get(Route.Harbor);
        var crossing=new Drive(Stock(),strip,-strip.Lane,false);
        crossing.Stage(new(1),1);
        crossing.Leave(0);
        crossing.Gear=3;
        crossing.Speed=55*.44704;
        RunFor(crossing,180,new(.16,Steer:1));
        check(crossing.Red && crossing.Side>0 && crossing.Reason=="Crossed the centerline",
            "steering across the drag strip still fouls the run");

        var barrier=Roll(Stock());
        for(int i=0;i<360 && barrier.Scrapes==0;i++)
            barrier.Tick(new(.16,Steer:1),Race.Step,ShiftMode.Manual);
        double halfWidth=barrier.Car.Model.Width*.0127;
        check(barrier.Scrapes==1 && barrier.Side+halfWidth<barrier.Track.Width-.2 && barrier.Heading<0,
            "the turning car's nose reaches the barrier before the center of its side");
        Console.WriteLine($"Handling  /  55 mph turn {Abs(left.Side):F3} m in 0.5 s  /  Nova catch {tail.Side:F2} m  /  coast {coast.Side:F2} m");
    }
}
