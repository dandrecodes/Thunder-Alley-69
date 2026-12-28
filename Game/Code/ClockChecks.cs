using Godot;
namespace Bellflower;

public partial class Main
{
    // Exercise the phone on the wall, including its mouse hit area. A separate
    // test build can omit Elena's picture and the sunset panorama.
    void PhoneChecks()
    {
        _store=new(System.IO.Path.Combine(_folder,"phone-test.json"));
        if(_args.Contains("--fixture")) {
            _game=new GarageStore(System.IO.Path.Combine(_folder,"start.json")).Load()
                ??throw new InvalidOperationException("Missing phone test career");
        } else {
            _game.Opened=true;
            Expect(_game.Buy(_game.Ads[0])=="","Buy the starter car");
            _game.SkipTo(13*60+50);
        }
        Home();
        var offer=Listings(Source.Trunk).First();
        int cash=_game.Cash,pay=_game.JobPay;
        void CheckOffer() {
            Expect(_screen==Page.Offer&&_ad==offer&&_garageOffer,"Open the garage offer");
            Expect((_offerPhoto==null)==_args.Contains("--no-photo"),"Expected photo or text offer");
            Expect(_escape!=null&&new[]{Key.E,Key.F,Key.Escape}.All(k=>_buttons.Any(b=>b.Key==k)),
                "Inspect, buy and pass must all respond");
        }
        Step("Garage",wait:20);
        KeyShot(Key.O,"Afternoon");
        Step("",CheckOffer);
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Garage&&_game.Cash==cash&&!offer.Sold,"Pass from the garage"));
        KeyShot(Key.V);KeyShot(Key.D);
        PointerClick("Work a shift","Shift");
        CompleteTestShift();
        Step("Sunset",wait:18);
        Step("",()=>{
            _toast="";
            var saved=_store.Load();
            Expect(_screen==Page.Garage&&_garage!.Period==DayPeriod.Sunset&&
                saved?.Cash==cash+pay&&saved.Period==DayPeriod.Sunset,"Save shift at sunset");
        });
        KeyShot(Key.V,"Workbench",15);
        PointerClick("Call the drive-in","Call");
        Step("",CheckOffer);
        PointerClick("Inspect intake","Inspect");
        Step("",()=>Expect(_screen==Page.Seller&&_table!=null,"Inspect the part"));
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Garage&&_game.Cash==cash+pay&&!offer.Sold,"Return from inspection"));
        KeyShot(Key.V);PointerClick("Call the drive-in point","CallAgain");
        PointerClick("Pass","Back");
        Step("",()=>{Expect(_screen==Page.Garage&&!offer.Sold,"Pass by mouse");WaitUntil(Career.Dark);});
        KeyShot(Key.V);KeyShot(Key.Key5,"Night");
        Step("",CheckOffer);
        KeyShot(Key.F,"Bought",16);
        Step("",()=>{
            var saved=_store.Load();
            Expect(offer.Sold&&saved?.Cash==cash+pay-offer.Price&&
                saved.Shelf.Count(p=>p.Id==offer.Part!.Id)==1&&saved.Minutes==Career.Dark+5,
                "Charge once and save the intake");
            Home();
        });
        KeyShot(Key.V);
        PointerClick("Call the drive-in","NoOffer");
        Step("",()=>Expect(_screen==Page.Orbit,"Visit the drive-in when there is no offer"));
    }

    void ClockChecks()
    {
        if(_args.Contains("--low")||_args.Contains("--ultra")) {
            Options.Quality=_args.Contains("--low")?0:2;
            CloseShop();ApplyOptions();
        }
        if(_args.Contains("--metric"))Options.Metric=true;
        _game.Opened=true;
        _game.Buy(_game.Ads[0]);
        if(_args.Contains("--direct")){DirectRuns();return;}
        var spare=Part.Create(Catalogue.Parts["Intake/SBC/blower"],.13);
        _game.Shelf.Add(spare);
        _game.Advertise(spare.Id,spare.Value);
        var issue=_game.Ads.Where(a=>a.Source==Source.Paper).Select(a=>a.Id).ToArray();
        Home();
        void Verify(int minute,DayPeriod period) {
            var bay=_garage!;
            Expect(_screen==Page.Garage&&_game.Minutes==minute&&bay.Period==period&&
                bay.DisplaySeconds==_game.ClockSeconds,$"Clock at {Career.At(minute)} / {_game.Time} / {bay.Period}");
            foreach(var (node,cycle) in new[]{("ClockHour",43200),("ClockMinute",3600),("ClockSecond",60)}) {
                var hand=bay.Root.Named<Node3D>(node)!;
                double expected=-Math.Tau*(_game.ClockSeconds%cycle)/cycle;
                Expect(Math.Abs(Math.IEEERemainder(hand.Rotation.Z-expected,Math.Tau))<.001,node+" angle");
            }
            GD.Print($"TEST {period} / {_game.ShortDate} {_game.Time} / three hands in sync / {CallCount} calls");
        }
        void ViewStreet(string name)=>Step(name,()=>{_garage!.Yaw=.081f;_garage.Elevation=.046f;},25);
        void Finish(string shot) {
            Step("",()=>{Expect(_event.Light==Light.Night&&_game.CurrentLight==Light.Night,"Night stage");AdvanceTo(58);});
            Step(shot,()=>{if(_screen==Page.Run)EndRun();Expect(_screen==Page.Finish,"Quarter-mile result");},13);
        }
        Step("Morning",()=>Verify(9*60,DayPeriod.Morning),32);
        ViewStreet("MorningStreet");
        KeyShot(Key.V,"Workbench",23);
        KeyShot(Key.Key1,"MorningClock",19);
        int second=0;
        Step("",()=>{Expect(_garage!.View==Viewpoint.Clock,"Choose the physical clock");second=_game.ClockSeconds;});
        Until("second hand",()=>_game.ClockSeconds>second,350);
        Step("",()=>Verify(9*60,DayPeriod.Morning));
        KeyShot(Key.Escape);
        Step("",()=>Expect(_garage!.View==Viewpoint.ToolWall,"Return to the workbench"));
        KeyShot(Key.Escape);
        KeyShot(Key.M,"Map");
        KeyShot(Key.W,"Shift");
        CompleteTestShift();
        KeyShot(Key.G);
        Step("Afternoon",()=>{_toast="";Verify(15*60,DayPeriod.Afternoon);},28);
        ViewStreet("AfternoonStreet");
        PointerClick("View clock","AfternoonClock");
        KeyShot(Key.E,"Sunset",33);
        Step("",()=>Verify(Career.Sunset,DayPeriod.Sunset));
        ViewStreet("SunsetStreet");
        KeyShot(Key.Y);
        KeyShot(Key.O,"",21);
        Step("Diner",()=>{
            Expect(_screen==Page.Orbit&&_game.Time=="7:30 PM"&&_lot!.Period==DayPeriod.Sunset,"Dinner time");
            _lot!.Update(2.3);
        },21);
        KeyShot(Key.E,"StartTime");
        KeyShot(Key.L,"GoldStart");
        Step("",()=>Expect(_event.Light==Light.Sunset&&_game.Minutes==Career.Dinner,"Previewing an earlier start is free"));
        KeyShot(Key.L);KeyShot(Key.Enter,"NightRace",36);
        Finish("Slip");
        KeyShot(Key.E,"",19);
        Step("Rematch",()=>{
            Expect(_screen==Page.Orbit&&_game.Time=="8:45 PM"&&_lot!.Period==DayPeriod.Night,"Night rematch");
            _lot!.Update(2.3);
        },19);
        KeyShot(Key.E);KeyShot(Key.Enter,"SecondRace",28);
        Finish("SecondSlip");
        KeyShot(Key.G,"Night",34);
        Step("",()=>{
            Verify(21*60,DayPeriod.Night);
            Expect(_game.Day==0&&_game.Races==2&&_game.Slips.Count==2&&CallCount==0&&
                _game.Ads.Where(a=>a.Source==Source.Paper).Select(a=>a.Id).SequenceEqual(issue),"Two races, one edition");
            var loaded=_store.Load()!;
            Expect(loaded.Minutes==_game.Minutes&&loaded.Active![Slot.Cooling].Heat>0,"Saved warm engine and time");
            _game=loaded;Home();
        });
        ViewStreet("NightStreet");
        KeyShot(Key.V,"NightBench",21);
        PointerClick("Clock face","NightClock");
        Step("",()=>Expect(_garage!.View==Viewpoint.Clock,"Open the clock by its face"));
        KeyShot(Key.W);
        Step("",()=>{Verify(21*60+30,DayPeriod.Night);_game.SkipTo(22*60+30);Save();Home();});
        KeyShot(Key.M);KeyShot(Key.Key1);KeyShot(Key.E,"LateEntry");
        KeyShot(Key.Enter,"LateStart",23);
        Finish("LateSlip");
        KeyShot(Key.G,"LateReturn",25);
        Step("",()=>Verify(22*60+45,DayPeriod.Night));
        KeyShot(Key.Y,"ReturnClock",22);
        KeyShot(Key.Escape);
        Step("",()=>{_game.SkipTo(23*60+45);Save();Home();});
        KeyShot(Key.Y);KeyShot(Key.W,"PastMidnight",23);
        Step("",()=>{
            Verify(24*60+15,DayPeriod.Night);
            Expect(_game.Date==Career.FirstDay.AddDays(1)&&_game.EditionDate==Career.FirstDay&&CallCount==0,"Paper held overnight");
        });
        KeyShot(Key.Y,"LateClock",18);
        KeyShot(Key.R,"Sleep");KeyShot(Key.Escape);
        Step("",()=>Expect(_game.Day==0&&CallCount==0,"Cancel sleep"));
        KeyShot(Key.R);KeyShot(Key.Enter);
        Step("NextMorning",()=>{
            _toast="";Verify(Career.Wake,DayPeriod.Morning);
            Expect(_game.Day==1&&CallCount==1&&_game.Date==_game.EditionDate&&
                !_game.Ads.Where(a=>a.Source==Source.Paper).Select(a=>a.Id).SequenceEqual(issue),"New issue and buyer call");
        },29);
        KeyShot(Key.Y);KeyShot(Key.N,"SkipToNight",27);
        Step("",()=>Verify(Career.Dark,DayPeriod.Night));
        Step("NightParts",()=>Seller(_game.Ads.First(a=>a.Source==Source.Yard&&a.Part!=null)),24);
        Step("",()=>{Expect(_screen==Page.Seller&&_table!=null,"Outdoor parts at night");City();});
        KeyShot(Key.Key1,"AfterDarkBoard",22);
        KeyShot(Key.P,"PracticeEntry");
        KeyShot(Key.Enter,"PracticeNight",24);
        Step("",()=>{Expect(_event.Free&&_game.CurrentLight==_event.Light,"Practice uses the current light");AdvanceTo(58);});
        Step("",()=>{if(_screen==Page.Run)EndRun();Expect(_screen==Page.Finish&&_game.Races==3,"Practice costs no time");});
        KeyShot(Key.G);
        Step("",()=>Verify(Career.Dark,DayPeriod.Night));
    }
    void DirectRuns()
    {
        Home();
        Step("Garage",()=>Expect(_game.Period==DayPeriod.Morning,"Direct start in the morning"),24);
        KeyShot(Key.O,"PhoneOffer");
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Garage&&_game.Time=="9:00 AM","Passing on a phone offer is free"));
        KeyShot(Key.M);KeyShot(Key.Key1,"DayBoard",21);
        KeyShot(Key.P);KeyShot(Key.Enter,"DayPractice",24);
        Step("",()=>{Expect(_event.Free&&_event.Light==Light.Day&&_game.Time=="9:00 AM","Morning practice");AdvanceTo(55);});
        Step("PracticeResult",()=>{if(_screen==Page.Run)EndRun();});
        KeyShot(Key.G);
        KeyShot(Key.M);KeyShot(Key.Key1);KeyShot(Key.T,"Schedule");
        KeyShot(Key.Escape);
        Step("",()=>Expect(_game.Time=="9:00 AM"&&_screen==Page.Board,"Preview preserves morning"));
        KeyShot(Key.T);KeyShot(Key.Enter,"NightTrial",28);
        Step("",()=>{Expect(_event.Light==Light.Night&&_game.Time=="8:30 PM","Auto-skip straight to night");AdvanceTo(57);});
        Step("",()=>{if(_screen==Page.Run)EndRun();});
        KeyShot(Key.G,"Return",23);
        Step("",()=>Expect(_game.Time=="8:45 PM"&&_game.Day==0&&_game.Races==1&&_garage!.Period==DayPeriod.Night,"Time trial returns after dark"));
        Step("Neighborhood",()=>_roofView=8,25);
        Step("",()=>_roofView=-1);
        KeyShot(Key.Y,"Clock",17);KeyShot(Key.R);KeyShot(Key.Enter);
        Step("",()=>{_toast="";Expect(_game.Time=="8:00 AM","New edition");});
        KeyShot(Key.M);KeyShot(Key.Key1);KeyShot(Key.T);KeyShot(Key.L);KeyShot(Key.Enter,"SunsetTrial",25);
        Step("",()=>{Expect(_event.Light==Light.Sunset&&_game.Minutes==Career.Sunset,"Sunset by choice");AdvanceTo(57);});
        Step("SunsetResult",()=>{if(_screen==Page.Run)EndRun();});
        KeyShot(Key.G,"SunsetReturn",28);
        Step("",()=>Expect(_game.Time=="6:15 PM"&&_garage!.Period==DayPeriod.Sunset,"Sunset return"));
        Step("",()=>{_game.SkipTo(Career.Dark-5);Seller(_game.Ads.First(a=>a.Source==Source.Yard&&a.Part!=null));});
        KeyShot(Key.F,"EveningInspection",21);
        Step("",()=>Expect(_game.Time=="8:55 PM"&&_table!=null&&_game.Period==DayPeriod.Night,"Outdoor inspection at sundown"));
        Step("",Home);
    }
}
