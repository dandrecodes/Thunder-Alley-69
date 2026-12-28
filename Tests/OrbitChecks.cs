using Bellflower;
using System.Text.Json.Nodes;

static class OrbitChecks
{
    public static void Run(Action<bool,string> check)
    {
        var starts=new HashSet<int>();
        foreach(int seed in new[]{0,14,1007,19690712,int.MaxValue}) {
            var game=Career.New(seed);
            var lot=new DriveIn(game);
            var seen=new HashSet<string>();
            var names=new HashSet<string>();
            string[] previous=[];
            var trios=new HashSet<string>();
            for(int visit=0;visit<39;visit++) {
                if(visit%13==0) {
                    seen.Clear();
                    names=game.Rivals.Select(r=>r.Name).ToHashSet();
                }
                game.ArriveAtOrbit();
                var order=lot.Lineup();
                var guests=order.Where(DriveIn.IsGuest).ToArray();
                if(visit==0) {
                    starts.Add(guests[0]);
                    check(order.Take(2).SequenceEqual(new[]{0,4}),"Frank and Denny introduce the Orbit");
                }
                check(order.SequenceEqual(lot.Lineup())&&guests.Length==3&&order.Distinct().Count()==15&&
                    Enumerable.Range(0,12).All(order.Contains),"Consistent lineup with every club racer");
                check(guests.Select(i=>(i-13)/13).Distinct().Count()==3,"Three different classes of guest cars");
                trios.Add(string.Join(",",guests.Order()));
                var parked=lot.ParkedCars();
                var models=parked.Select(c=>c.ModelId).Concat(guests.Select(i=>game.Driver(i).Car.ModelId)).ToArray();
                check(parked.Length==4&&!models.Intersect(previous).Any(),"All seven visiting cars rotate, including at circuit boundaries");
                previous=models;
                check(lot.ParkedCars().Select(c=>(c.ModelId,c.Plate,c.Finish,c.Roof)).SequenceEqual(
                    parked.Select(c=>(c.ModelId,c.Plate,c.Finish,c.Roof))),"Stable paint and registration while browsing");
                var cars=order.Select(i=>game.Driver(i).Car).Concat(parked).ToArray();
                check(cars.Select(c=>c.ModelId).Distinct().Count()==19&&cars.Select(c=>c.Plate).Distinct().Count()==19,
                    "Separate cars and plates for all racers and spectators");
                foreach(int id in guests) {
                    var guest=game.Driver(id);
                    check(seen.Add(guest.Car.ModelId)&&names.Add(guest.Name)&&guest.Car.Running&&guest==game.Driver(id),
                        "Each guest visits once per rotation and keeps their own car");
                    var offer=lot.Quote(id,guest.Route);
                    check(!guest.Pink&&!offer.Ladder&&!game.Enter(id,true).Ladder&&offer.Opponent==id&&
                        DriveIn.Style(id) is >=0 and <13,"Visiting drivers offer friendly races only");
                }
            }
            check(trios.Count>30,"Repeat visits bring different combinations of guests");
            check(seen.Count==39&&seen.Concat(game.Rivals.Select(r=>r.Car.ModelId)).ToHashSet().SetEquals(Catalogue.Models.Keys),
                "Every model has an Orbit driver");
            check(game.Guests.Count==0&&game.Races==0&&game.Day==0&&game.Minutes==Career.Dinner&&game.Cash==725,
                "Browsing never adds race records, fees or extra time");
        }
        check(starts.Count>=3,"Different careers open with different cars");

        var season=Career.New(137);
        var seasonLot=new DriveIn(season);
        // A club model leaves all 39 guests eligible. Use a fresh test car
        // for each start so its wear doesn't end the exercise early.
        for(int visit=0;visit<13;visit++) {
            season.ArriveAtOrbit();
            foreach(int id in seasonLot.Lineup().Where(DriveIn.IsGuest)) {
                var car=Car.Create(Catalogue.Models["mustang"]);
                season.Cars=[car];
                season.ActiveId=car.Id;
                var visitor=season.Driver(id);
                var invitation=seasonLot.Quote(id,visitor.Route,5);
                var run=season.Start(invitation);
                run.Stage();
                for(int i=0;i<31000&&!run.Over;i++)run.Tick(new InputState(1),ShiftMode.Assisted,false,false,true);
                check(run.Over&&run.Rival==visitor&&run.Other!.Car==visitor.Car,
                    "Run the advertised course against "+visitor.Name);
                season.Complete(run);
            }
        }
        check(season.Guests.Count==39&&season.Guests.Values.All(g=>g.Meetings==1)&&
            season.Standings.Sum()==0&&season.Races==39,"Every guest completes a race without advancing club standings");
        check(season.Guests["tempest"].Car[Slot.Headers].Spec.Key=="long"&&season.Guests["dart"].Car.Livery==3,
            "Guests keep their custom parts and paint");
        GarageStore.Validate(season);

        var driver=Career.New(14);
        driver.Buy(driver.Ads[0]);
        driver.ArriveAtOrbit();
        var diner=new DriveIn(driver);
        var opponent=diner.Lineup().First(DriveIn.IsGuest);
        var rival=driver.Driver(opponent);
        var entry=diner.Quote(opponent,Route.Boulevard,5);
        check(driver.Blocked(diner.Quote(opponent,Route.Harbor,pink:true))!="","No title races against a guest");
        var race=driver.Start(entry);
        race.Stage();
        for(int i=0;i<31000&&!race.Over;i++)race.Tick(new InputState(1),ShiftMode.Assisted,false,false,true);
        check(race.Over&&race.Other!.Car==rival.Car,"Race the car the visitor brought");
        var slip=driver.Complete(race);
        check(driver.Guests.Count==1&&driver.Rivals.All(r=>r.Meetings==0)&&driver.Standings.Sum()==0&&
            rival.Meetings==1&&Math.Abs(slip.Change)==5,"Guest result keeps the bet separate from the cup");
        var path=Path.Combine(AppContext.BaseDirectory,"fixtures","orbit-"+Guid.NewGuid().ToString("N")+".json");
        var store=new GarageStore(path);
        try {
            store.Write(driver);
            var loaded=store.Load()!;
            check(loaded.OrbitVisits==1&&new DriveIn(loaded).Lineup().SequenceEqual(diner.Lineup())&&
                loaded.Driver(opponent).Car.Id==rival.Car.Id&&loaded.Driver(opponent).Meetings==1,
                "Guest identity, history and lineup survive loading");
            var last=new HashSet<int>();
            var visitors=new HashSet<string>();
            for(int visit=0;visit<14;visit++) {
                var guests=new DriveIn(loaded).Lineup().Where(DriveIn.IsGuest).ToHashSet();
                check(guests.Count==3&&!guests.Overlaps(last),"A fresh group on every visit");
                last=guests;
                foreach(int id in guests)visitors.Add(loaded.Driver(id).Car.ModelId);
                loaded.ArriveAtOrbit();
            }
            check(!visitors.Contains(loaded.Active!.ModelId)&&visitors.Contains(rival.Car.ModelId)&&
                loaded.Driver(opponent).Meetings==1,"Guests skip the player's model and remember previous races");
            var old=JsonNode.Parse(File.ReadAllText(path))!.AsObject();
            old.Remove("Guests");old.Remove("OrbitVisits");
            File.WriteAllText(path,old.ToJsonString());
            var legacy=store.Load()!;
            check(legacy.Guests.Count==0&&legacy.OrbitVisits==0&&legacy.Active!.Id==driver.Active!.Id,
                "A pre-rotation save still loads");
        } finally {
            File.Delete(path);
            File.Delete(store.Backup);
        }
        // Twelve locals could buy up almost an entire group of guest cars.
        for(int i=0;i<12;i++)driver.Rivals[i].Car=Car.Create(Catalogue.Models[OrbitGuest.Groups[0][i].Model]);
        driver.Rivals[6].WaitingForRace=true;
        var crowded=diner.Lineup();
        check(crowded[0]==6&&crowded.Select(i=>driver.Driver(i).Car.ModelId).Distinct().Count()==15,
            "A buyer still gets first call when a guest group is depleted");
    }
}
