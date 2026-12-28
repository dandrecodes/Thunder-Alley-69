using Godot;
namespace Bellflower;

public partial class Main
{
    void CompleteTestShift(string name="")
    {
        for(int i=1;i<=5;i++) {
            int step=i;
            Step(name==""?"":$"{name}-{step}",()=>{
                if(_shift is not {} shift)return;
                Expect(_screen==Page.Work && shift.Step==step && _garage!.Car==shift.Order.Car &&
                    _garage.Car!=_game.Active && _game.Jobs==shift.Number-1,"Work on the customer’s car");
                var at=_garage!.Screen(_garage.Auto.Target(shift.Order));
                Expect(R(42,101,1516,657).HasPoint(at),$"{shift.Order.Slot} marker {at} off screen");
                Press(shift.NeedsPart?shift.Left==shift.Order.Replacement!.Spec?Key.Key1:Key.Key2:Key.E);
            },name==""?3:12);
        }
        Step("",()=>Expect(_shift==null && _job==null && _screen!=Page.Work,"Return the customer's car"));
    }

    void ShiftChecks()
    {
        if(_args.Contains("--fleet")){ShiftFleetChecks();return;}
        _store=new(System.IO.Path.Combine(_folder,"shifts.json"));
        _game.Opened=true;
        _game.Cash=0;
        Ledger();Save();
        var first=new ShopShift(_game);
        var wheel=first.Order.Replacement!.Spec;
        Step("HelpWanted",wait:16);
        PointerClick("Help Wanted","Ticket");
        PointerClick("Bolt","Wheels");
        PointerClick("Bolt","Parts");
        KeyShot(Key.E);KeyShot(Key.Enter);KeyShot(Key.F);
        Step("",()=>Expect(_shift?.NeedsPart==true && _game.Cash==0,"Repeated action keys cannot choose a part"));
        PointerClick((first.Left==wheel?first.Right:first.Left).Name,"Retry");
        Step("",()=>Expect(_wrongPart && _shift!.NeedsPart && _game.Cash==0 && !_job!.NewOn,"Reject the wrong part without charging"));
        PointerClick(wheel.Name,"Fitted");
        Step("",()=>Expect(_job!.NewOn && !_wrongPart,"Show the requested wheels before they’re secured"));
        PointerClick("Cancel shift","Canceled");
        Step("",()=>Expect(_screen==Page.Ledger && _game.Jobs==0 && _game.ClockSeconds==Career.Wake*60 &&
            _store.Load()!.Cash==0 && _game.Cars.Count==0,"Cancellation is free"));
        KeyShot(Key.W);
        Step("",()=>Expect(_shift!.Quote==first.Quote && _job!.Car.ModelId==first.Order.Car.ModelId,"Retry same job"));
        PointerClick("Bolt","");PointerClick("Bolt","");PointerClick(wheel.Name,"");
        PointerClick("Bolt","Lower");PointerClick("Bolt","Paid");
        Step("",()=>{
            var saved=_store.Load()!;
            Expect(_screen==Page.Ledger && saved.Jobs==1 && saved.Cash==38 && saved.Time=="2:00 PM" &&
                saved.Cars.Count==0 && saved.Shelf.Count==0,"Complete an install without owning a car");
            _game=saved;
            var car=Car.Create(Catalogue.Models["comet"]);
            car.Change(Slot.Carb,null,_game.Shelf);
            _game.Cars.Add(car);_game.ActiveId=car.Id;
            Home();
        });
        Guid spare=default,player=default;
        Step("",()=>{spare=_game.Shelf.Single().Id;player=Owned.Id;});
        KeyShot(Key.V);KeyShot(Key.D);KeyShot(Key.Key4,"Cleaner",16);
        PadPress(JoyButton.A);
        Step("Controller",()=>Expect(_shift!.NeedsPart&&_pad,"Remove the cleaner by controller"));
        Step("Chrome",()=>{
            var shift=_shift!;
            var pick=shift.Left==shift.Order.Replacement!.Spec?JoyButton.X:JoyButton.Y;
            _Input(new InputEventJoypadButton{ButtonIndex=pick,Pressed=true});
        },14);
        PadPress(JoyButton.A);
        Step("BackHome",()=>Expect(_screen==Page.Garage && _garage!.Car==Owned && _game.Cash==80 &&
            _game.Minutes==20*60 && _game.Jobs==2,"Complete by controller and restore personal project"));
        KeyShot(Key.S);
        KeyShot(Key.Pagedown,"SavingForPart");
        KeyShot(Key.W);
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Store && _item==1 && _game.Jobs==2 && _game.Cash==80,
            "Cancel to the same part without payment"));
        KeyShot(Key.W,"Cooling",15);
        CompleteTestShift("Cooling");
        Step("Store",()=>Expect(_screen==Page.Store && _garage!.Car==Owned && _game.Jobs==3 &&
            _game.Minutes==26*60 && _item==1,"Return to the same part with the shift pay"));
        KeyShot(Key.Escape);
        KeyShot(Key.M);
        for(int i=3;i<8;i++) {
            int index=i;
            KeyShot(Key.W,$"Map-{index}",14);
            CompleteTestShift($"Map-{index}");
            Step("",()=>{
                var saved=_store.Load()!;
                Expect(_screen==Page.City && saved.Jobs==index+1 && saved.ActiveId==player &&
                    !saved.Active!.Running && saved.Shelf.Single().Id==spare && saved.Learned.Count==0,"Save only shift earnings and time");
                if(index==3)Expect(saved.Day==1&&saved.Time=="8:00 AM","Overnight job brings one new Ledger");
            });
        }
        KeyShot(Key.G,"Garage",14);
        Step("",()=>{
            Expect(_screen==Page.Garage && _garage!.Car==Owned && _game.Cash==416 && _game.JobPay==66,
                "Eight paid shifts and capped wages");
            GD.Print("TEST 8 customer installs / 4 entry points / keyboard, mouse and controller / $416 earned");
        });
    }

    void ShiftFleetChecks()
    {
        var tickets=Enumerable.Range(0,3000)
            .Select(i=>new ShopShift(new Career{MarketSeed=14,Jobs=i}))
            .DistinctBy(s=>(s.Order.Car.ModelId,s.Order.Replacement!.Code))
            .GroupBy(s=>s.Order.Car.ModelId).ToArray();
        int checks=0;
        Expect(tickets.Length==Catalogue.Models.Count,"Every car can visit the shop");
        foreach(var group in tickets)Step("",()=>{
            // All tickets for one model share the same stock geometry.
            var bay=Workshop(group.First().Order.Car);
            foreach(var ticket in group) {
                var job=ticket.Order;
                while(!job.Done) {
                    ShowShiftStep(bay,job);
                    bay.Update(0,true);
                    var target=bay.Auto.Target(job);
                    var point=bay.Screen(target);
                    Expect(!bay.Camera.IsPositionBehind(bay.Auto.Root.ToGlobal(target)) &&
                        R(73,130,1433,612).HasPoint(point) && !R(0,0,625,180).HasPoint(point) &&
                        !R(1215,0,385,140).HasPoint(point),$"{group.Key} {job.Slot} {job.Point} at {point}");
                    if(job.Slot==Slot.Cleaner)Expect((bay.Auto.Nodes["Air"].Visible||bay.Auto.Nodes["AirChrome"].Visible)
                        ==!ticket.NeedsPart,"Air cleaner visibility on "+group.Key);
                    Expect(ticket.Advance(ticket.NeedsPart?job.Replacement!.Spec:null),"Advance customer job");
                    checks++;
                }
            }
        },1);
        Step("",()=>GD.Print($"TEST {tickets.Length} models / {tickets.Sum(g=>g.Count())} customer jobs / {checks} visible markers"));
    }
}
