using Bellflower;
using static System.Math;

static class EngineMotionChecks
{
    public static void Run(Action<bool,string> check)
    {
        var car=Car.Create(Catalogue.Models["210"]);
        var stock=new Dyno(car);
        double IdleShake(int hz=60) {
            var setup=new Dyno(car);
            var motion=new EngineMotion();
            double sum=0;
            for(int frame=0;frame<hz*5;frame++) {
                motion.Advance(1d/hz,setup.Idle,setup,0);
                if(frame>=hz)sum+=motion.Roll*motion.Roll;
            }
            return Sqrt(sum/(hz*4));
        }
        double clean=IdleShake();
        check(clean is >0 and <.0006,"subtle stock idle");
        car.Tune.Mixture=-7;
        check(IdleShake()>clean*2,"lean idle");
        car.Tune=Tune.Factory(car.Engine);
        car.Tune.Idle=450;
        check(IdleShake()>clean*2,"low idle");
        car.Tune=Tune.Factory(car.Engine);
        car.Tune.Timing+=8;
        check(IdleShake()>clean*1.5,"mistimed idle");
        car.Tune=Tune.Factory(car.Engine);
        foreach(var slot in new[]{Slot.Plugs,Slot.Carb,Slot.Ignition,Slot.Intake,Slot.Pistons,Slot.Heads,Slot.Block}) {
            car[slot].Wear=.85;
            check(IdleShake()>clean*1.15,"rough idle from "+slot);
            car[slot].Wear=0;
        }
        car[Slot.Plugs].Wear=.85;
        double rough=IdleShake();
        var bad=new Dyno(car);
        var quiet=new EngineMotion();
        var jolted=new EngineMotion();
        for(int frame=0;frame<120;frame++) {
            quiet.Advance(1d/60,bad.Idle,bad,0);
            jolted.Advance(1d/60,bad.Idle,bad,0,frame==60?1:0);
            double difference=Abs(jolted.Roll-quiet.Roll);
            if(frame==59)check(difference==0,"no early kick");
            if(frame==60)check(difference>.001,"kick on the audible frame");
            if(frame==119)check(difference<.00001,"kick settles");
        }
        foreach(int hz in new[]{30,120,144})check(Abs(IdleShake(hz)/rough-1)<.08,"consistent vibration at "+hz+" fps");
        car[Slot.Plugs].Wear=0;
        check(IdleShake()==clean,"repair restores idle");

        var rev=new EngineMotion();
        double rpm=stock.Idle;
        double pull=0,recoil=0;
        for(int i=0;i<300;i++) {
            var gas=i<60?1:0;
            double target=gas==1?stock.Redline*.878:stock.Idle;
            rpm+=(target-rpm)*(1-Exp(-(gas==1?3.7:1.93)/60));
            rev.Advance(1d/60,rpm,stock,gas);
            if(i<60)pull=Min(pull,rev.Roll);
            else recoil=Max(recoil,rev.Roll);
            if(i==59)check(Abs(rev.Roll)<.001,"settles at steady revs");
        }
        check(pull<-.004 && recoil>.001 && Abs(rev.Roll)<.001,"throttle reaction, recoil and return to idle");
        rev.Advance(.016,0,null,0);
        check(rev.Roll==0 && rev.FanAngle==0,"parked engine returns to rest");
    }
}
