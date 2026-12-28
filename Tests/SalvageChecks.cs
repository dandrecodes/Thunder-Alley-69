using Bellflower;

static class SalvageChecks
{
    static void Remove(SalvagePull pull) {
        while(!pull.Job.Done)pull.Job.Advance();
    }
    public static void Run(Action<bool,string> check)
    {
        var seen=new HashSet<string>();
        int seed=1;
        foreach(var model in Catalogue.Models.Values) {
            var c=Career.New(seed++);
            var own=Car.Create(model);
            c.Cars.Add(own);c.ActiveId=own.Id;
            var ads=c.Ads.Select(a=>a.Id).ToArray();
            var yard=c.VisitYard();
            check(yard.Cars.Select(car=>car.ModelId).Distinct().Count()==6 && c.Ads.Select(a=>a.Id).SequenceEqual(ads),"six distinct donors leave the counter intact");
            check(yard.Cars[0].Engine.Family==own.Engine.Family && yard.Cars[0].Fitted.Values.Any(p=>p.Slot is Slot.Cooling or Slot.Ignition or Slot.Headers && p.Spec.Grade>0 && own.FitIssue(p.Spec)==""),
                "compatible find for "+model.Id);
            check(ReferenceEquals(c.VisitYard(),yard) && yard.Cars.All(car=>!car.Running && car.Panels.Count>0),"same wrecks on return");
            GarageStore.Validate(c);
            c.Cash=10000;
            foreach(var car in yard.Cars) {
                seen.Add(car.ModelId);
                foreach(var slot in SalvageLot.Parts) {
                    if(!car.Fitted.ContainsKey(slot))continue;
                    var pull=new SalvagePull(car,slot);
                    check(pull.Price>=pull.Items.Sum(p=>p.Value) && pull.Items.All(p=>p.Visible),"visible wear and no instant resale windfall");
                    int funds=c.Cash,items=c.Shelf.Count;
                    check(c.Collect(pull)!="" && c.Shelf.Count==items && c.Cash==funds,"finish the job first");
                    Remove(pull);
                    check(c.Collect(pull)=="" && c.Cash==funds-pull.Price && c.Shelf.Count==items+pull.Items.Count &&
                        pull.Items.All(p=>c.Shelf.Contains(p)&&!car.Fitted.ContainsKey(p.Slot)),"transfer original pieces once");
                    check(c.Collect(pull)!="" && c.Cash==funds-pull.Price,"cannot double claim");
                }
            }
            GarageStore.Validate(c);
        }
        check(seen.Count>=40,"varied inventory");
        var folder=Path.Combine(Path.GetTempPath(),"ThunderYard-"+Guid.NewGuid().ToString("N"));
        var store=new GarageStore(Path.Combine(folder,"yard.json"));
        try {
            var c=Career.New(14);
            store.Write(c);
            check(store.Load() is {Salvage:null},"no yard data required in existing saves");
            var donor=c.VisitYard().Cars[0];
            var twin=Career.New(14).VisitYard().Cars[0];
            check(donor.ModelId==twin.ModelId && donor.Fitted.Values.Select(p=>(p.Code,p.Wear)).SequenceEqual(twin.Fitted.Values.Select(p=>(p.Code,p.Wear))),"career seed supplies same donor and wear");
            var whole=new SalvagePull(donor,Slot.Intake);
            var carb=new SalvagePull(donor,Slot.Carb);
            Remove(whole); Remove(carb);
            int time=c.ClockSeconds;
            c.Cash=0;
            check(c.Collect(whole)!="" && c.ClockSeconds==time && c.Shelf.Count==0 && donor.Fitted.ContainsKey(Slot.Intake),"no money no changes");
            c.Cash=carb.Price;
            check(c.Collect(carb)=="" && c.ClockSeconds==time+60*carb.Minutes && c.Cash==0,"only spend on checkout");
            c.Cash=500;
            check(c.Collect(whole)!="" && c.Cash==500 && donor.Fitted.ContainsKey(Slot.Intake),"requote when attached hardware changes");
            store.Write(c);
            var read=store.Load()!;
            var car=read.VisitYard().Cars[0];
            check(car.Id==donor.Id && !car.Fitted.ContainsKey(Slot.Carb) && !car.Fitted.ContainsKey(Slot.Cleaner) && read.Shelf.Any(p=>p.Id==carb.Main.Id && p.Wear==carb.Main.Wear),"picked parts persist");
            var matching=Car.Create(car.Model);
            read.Cars.Add(matching);read.ActiveId=matching.Id;
            var recovered=read.Shelf.First(p=>p.Id==carb.Main.Id);
            check(matching.Change(Slot.Carb,recovered,read.Shelf)=="" && matching[Slot.Carb].Id==carb.Main.Id,"fit a yard part");
            var stale=new SalvagePull(car,Slot.Headers);
            Remove(stale);
            read.NextDay();
            check(read.Salvage==null && read.VisitYard().Cars.All(v=>v.Id!=car.Id) && read.Collect(stale)!="" && matching[Slot.Carb]==recovered,"refresh after sleep without losing installed parts");
            var set=new SalvagePull(read.VisitYard().Cars[0],Slot.Intake);
            Remove(set);
            check(set.Items.Count>=2 && read.Collect(set)=="" && set.Items.All(read.Shelf.Contains),"intake includes the mounted carb");
            GarageStore.Validate(read);
            read.Shelf.Add(read.Salvage!.Cars[1][Slot.Block]);
            try {GarageStore.Validate(read);check(false,"duplicate item accepted");}
            catch(InvalidDataException){check(true,"reject duplicate identities");}
        } finally {
            if(Directory.Exists(folder))Directory.Delete(folder,true);
        }
    }
}
