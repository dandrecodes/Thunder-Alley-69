using Bellflower;

static class ShopShiftChecks
{
    public static void Complete(Career game)
    {
        var shift=new ShopShift(game);
        while(!shift.Order.Done)
            if(!shift.Advance(shift.NeedsPart?shift.Order.Replacement!.Spec:null))
                throw new Exception("Could not advance the shift");
        if(shift.Finish()!="")throw new Exception("Could not finish the shift");
    }

    public static void Run(Action<bool,string> check)
    {
        var jobs=new HashSet<Slot>();
        var styles=new HashSet<(Slot,string)>();
        var models=new HashSet<string>();
        foreach(int seed in new[]{14,0,1,1969,382,54,int.MaxValue,721}) {
            var game=Career.New(seed);
            if(seed!=14) {
                var project=Car.Create(Catalogue.Models["comet"]);
                game.Cars.Add(project);
                game.ActiveId=project.Id;
                project.Change(Slot.Carb,null,game.Shelf);
            }
            game.Cash=0;
            var mine=game.Active;
            var parts=mine?.Fitted.Values.ToArray()??[];
            var spares=game.Shelf.ToArray();
            var previous=new HashSet<Slot>();
            for(int i=0;i<16;i++) {
                int cash=game.Cash,time=game.ClockSeconds,day=game.Day,pay=game.JobPay;
                bool overnight=game.OvernightShift;
                var retry=new ShopShift(game);
                var shift=new ShopShift(game);
                var job=shift.Order;
                var wanted=job.Replacement!.Spec;
                var other=shift.Left==wanted?shift.Right:shift.Left;
                jobs.Add(job.Slot);styles.Add((job.Slot,wanted.Key));models.Add(job.Car.ModelId);
                if(i%8==0)previous.Clear();
                check(previous.Add(job.Slot),"Varied customer requests");
                check(shift.Steps is 3 or 5 && shift.Pay==Math.Min(38+i*4,66),"Brief shift and existing pay scale");
                check(shift.Customer==retry.Customer && shift.Left==retry.Left && shift.Right==retry.Right &&
                    retry.Order.Car.ModelId==job.Car.ModelId && retry.Quote==shift.Quote,"Stable ticket on retry");
                check(job.Car!=mine && job.Car.FitIssue(other)=="" && job.Car.FitIssue(wanted)=="" &&
                    shift.Left!=shift.Right && (shift.Left==wanted || shift.Right==wanted),"Shop supplies two distinct fitting options");
                int actions=0,picks=0;
                while(!job.Done) {
                    check(shift.Finish()!="" && shift.Step==actions+1 && !shift.Advance(other),"No early payment or wrong part");
                    if(shift.NeedsPart) {
                        picks++;
                        check(!shift.Advance() && shift.Advance(wanted) && job.NewOn,"Install requires a deliberate part selection");
                    } else check(!shift.Advance(wanted) && shift.Advance(),"Work the marked assembly");
                    actions++;
                }
                check(picks==1 && actions==shift.Steps && !shift.Advance() && game.Cash==cash && game.ClockSeconds==time &&
                    game.Jobs==i && game.Day==day,"Nothing charged before handoff");
                check(shift.Finish()=="" && job.Car[job.Slot]==job.Replacement && job.Car.Running,"Customer leaves with the requested part");
                while(!retry.Order.Done)retry.Advance(retry.NeedsPart?retry.Order.Replacement!.Spec:null);
                check(shift.Finish()!="" && retry.Finish()!="" && game.Cash==cash+pay && game.Jobs==i+1 &&
                    game.LastJob==day,"Each shift pays once, even with duplicate tickets");
                check(game.Day==day+(overnight?1:0) && game.ClockSeconds==(overnight?Career.Wake*60:time+Career.ShiftMinutes*60),
                    "One shift of time, including overnight");
                check(game.Active==mine && game.Shelf.SequenceEqual(spares) && game.Learned.Count==0 &&
                    (mine==null?game.Cars.Count==0:mine.Fitted.Values.SequenceEqual(parts)&&!mine.Running),
                    "Work without a car or a running project and keep every part");
            }
        }
        check(jobs.Count==8 && styles.Count==16 && models.Count>30,"Cover all requests across different cars");
        Console.WriteLine($"Shop shifts / {jobs.Count} jobs / {styles.Count} requests / {models.Count} car models");
    }
}
