using Bellflower;

static class TransmissionChecks
{
    static Car Build(Model model, string box)
    {
        var car = Car.Create(model);
        car.Fitted[Slot.Gearbox] = Part.Create(car.Shop(Slot.Gearbox).Single(p => p.Key == box));
        var coupling = box == "R" ? "stall" : car.Auto ? "fluid" : "disc";
        car.Fitted[Slot.Clutch] = Part.Create(car.Shop(Slot.Clutch).Single(p => p.Key == coupling));
        return car;
    }

    static Race Stage(Car car)
    {
        var race = new Race(car,new Entry {Kind=RaceKind.Practice,Route=Route.Harbor},null,0);
        race.Stage();
        return race;
    }

    static Drive Quarter(Model model,string box, ShiftMode mode,bool prep=false)
    {
        var car = Build(model,box);
        if (prep) {
            if (!car.Auto) car.Fitted[Slot.Clutch]=Part.Create(car.Shop(Slot.Clutch).Single(p=>p.Key=="race"));
            foreach (var (slot,key) in new[]{(Slot.Tires,"slick"),(Slot.Diff,"lsd"),(Slot.Axle,"3.73")})
                car.Fitted[slot]=Part.Create(car.Shop(slot).Single(p=>p.Key==key));
            car.Tune.Pressure=16;
            car.Tune.Launch+=100*(int)Math.Round((new Dyno(car).OptimumLaunch-car.Tune.Launch)/100);
        }
        var race = Stage(car);
        var d = race.Player;
        for (int i=0; i<16000 && !race.PlayerDone; i++) {
            bool shift = !d.Setup.Automatic && mode!=ShiftMode.Assisted && d.Started &&
                d.Rpm>=d.BestShift && d.ShiftTime<=0 && d.Gear<d.Setup.Gears.Length;
            bool holding = prep && !d.Started && race.Timer<Race.AssistedReaction;
            bool clutch = mode==ShiftMode.Clutch && (shift || holding);
            race.Tick(new(1,Shift:shift?1:0,Clutch:clutch),mode,false,holding && !clutch,launchAssist:!prep);
        }
        if (!d.Finished || d.BadShifts!=0) throw new Exception(model.Id+" "+box+" "+mode);
        return d;
    }

    static void Controls(Action<bool,string> check)
    {
        var model=Catalogue.Models["mustang"];
        foreach (var box in new[]{"4","A","R"})
        foreach (var mode in Enum.GetValues<ShiftMode>()) {
            var race=Stage(Build(model,box));
            string name=box+" "+mode;
            while(race.Timer<.22) race.Tick(new(.5),mode,false,false,launchAssist:false);
            check(!race.Player.Started,name+" waits past green without the assist");
            race.Tick(new(.5),mode,false,true,launchAssist:false);
            race.Tick(new(.5),mode,false,false,launchAssist:false);
            check(race.Player.Started && !race.Player.Red && race.Player.Reaction>.22 &&
                race.Player.LaunchRpm<race.Player.Car.Tune.Launch-100,name+" player controls reaction and rpm");
            var foul=Stage(Build(model,box));
            foul.Tick(new(1),mode,false,true);
            foul.Tick(new(1),mode,false,false);
            check(foul.Player.Red,name+" release overrides assist on a foul");
            var green=Stage(Build(model,box));
            for(int i=0;i<600&&!green.Player.Started;i++) green.Tick(new(1),mode,false,false);
            check(green.Player.Started && green.Player.Reaction>=Race.AssistedReaction &&
                green.Player.Reaction<Race.AssistedReaction+Race.Step,name+" assisted reaction");
        }
        var bracket=new Race(Build(model,"4"),new Entry{Kind=RaceKind.Bracket,Route=Route.Harbor,Dial=15,RivalDial=17},null,0);
        bracket.Stage();
        while(bracket.Timer<.04) bracket.Tick(new(1,Clutch:true),ShiftMode.Clutch,false,false,launchAssist:false);
        check(!bracket.Player.Started && bracket.LaunchHeld,"clutch holds through staggered start");
        bracket.Tick(new(1),ShiftMode.Clutch,false,false,launchAssist:false);
        check(bracket.Player.Started && bracket.Player.Reaction is >.04 and <.06 && !bracket.Player.Red,"clutch beats assist on driver's green");
        var gearbox=bracket.Player.Car[Slot.Gearbox];
        double before=gearbox.Damage;
        bracket.Tick(new(1,Shift:1),ShiftMode.Clutch,false,false);
        check(bracket.Player.BadShifts==1 && bracket.Player.Gear==1 && gearbox.Damage>before,"missed clutch shift damages gearbox");
    }

    public static void Run(Action<bool,string> check)
    {
        Controls(check);
        LessonChecks(check);
        List<double> advantage = [], raceGap = [], clutchGain = [], manualGain = [], stripGap=[];
        foreach (var m in Catalogue.Models.Values) {
            var stock = Quarter(m,"A",ShiftMode.Assisted);
            var built = Quarter(m,"R",ShiftMode.Assisted);
            var assisted = Quarter(m,"4",ShiftMode.Assisted);
            var manual = Quarter(m,"4",ShiftMode.Manual);
            var clutch = Quarter(m,"4",ShiftMode.Clutch);
            var stripAuto = Quarter(m,"R",ShiftMode.Assisted,true);
            var stripManual = Quarter(m,"4",ShiftMode.Clutch,true);
            stripGap.Add(stripAuto.Elapsed-stripManual.Elapsed);
            advantage.Add(stock.Elapsed-clutch.Elapsed);
            raceGap.Add(built.Elapsed-clutch.Elapsed);
            clutchGain.Add(manual.Elapsed-clutch.Elapsed);
            manualGain.Add(assisted.Elapsed-manual.Elapsed);
            check(built.Car.Running && built.Setup.Automatic && built.Setup.ShiftDelay<stock.Setup.ShiftDelay,m.Id+" built automatic");
            foreach (var mode in new[]{ShiftMode.Manual,ShiftMode.Clutch}) {
                var other = Quarter(m,"A",mode);
                check(stock.Reaction==other.Reaction && stock.SixtyFoot==other.SixtyFoot && stock.Elapsed==other.Elapsed && stock.Trap==other.Trap,m.Id+" automatic ignores "+mode);
            }
            if (m.Id is "mustang" or "camaro" or "charger" or "comet" or "f100" or "chevelle")
                Console.WriteLine($"{m.Id} stock auto {stock.Elapsed:F3} race auto {built.Elapsed:F3} assisted {assisted.Elapsed:F3} manual {manual.Elapsed:F3} clutch {clutch.Elapsed:F3} strip auto {stripAuto.Elapsed:F3} clutch {stripManual.Elapsed:F3}");
        }
        static double Median(List<double> sorted) => (sorted[(sorted.Count-1)/2]+sorted[sorted.Count/2])/2;
        foreach (var (name,times) in new[]{("stock auto - clutch",advantage),("race auto - clutch",raceGap),("assisted - manual",manualGain),("manual - clutch",clutchGain),("strip",stripGap)}) {
            times.Sort();
            Console.WriteLine($"{name} min {times.First():F3} median {Median(times):F3} mean {times.Average():F3} max {times.Last():F3} positive {times.Count(t=>t>0)}");
        }
        check(Median(advantage) is >=.3 and <=.6 && advantage.Count(t=>t>=.3 && t<=.6)>advantage.Count/2,"typical stock quarter-mile advantage");
        check(Median(raceGap)<Median(advantage) && Math.Abs(Median(stripGap))<.2,"race automatics close the gap");
        check(stripGap.First()<0 && stripGap.Last()>0,"either gearbox can win on slicks");
        check(Median(manualGain)>.05 && Median(clutchGain)>.02,"clean manual and clutch shifts improve ET");
    }

    static void LessonChecks(Action<bool,string> check)
    {
        var game=Career.New(14);
        var owned=Build(Catalogue.Models["mustang"],"4");
        game.Cars.Add(owned);
        game.ActiveId=owned.Id;
        ClutchLesson Launch(bool guided) {
            var lesson=new ClutchLesson(game,guided);
            lesson.Tick(new(1));
            check(!lesson.Race.IsStaged,"coach waits for clutch");
            for(int i=0;i<600&&lesson.Race.Timer<.1;i++)lesson.Tick(new(1,Clutch:true));
            lesson.Tick(new(1));
            check(lesson.Race.Player.Started&&!lesson.Race.Player.Red,"practice launch");
            return lesson;
        }
        var before=System.Text.Json.JsonSerializer.Serialize(game);
        var red=new ClutchLesson(game,true);
        red.Tick(new(1,Clutch:true));red.Tick(new(1));
        check(red.Result==ClutchLesson.Outcome.RedLight,"coach catches jumping the light");
        var miss=Launch(false);
        miss.Tick(new(1,Shift:1));
        check(miss.Result==ClutchLesson.Outcome.Missed,"coach catches missed clutch");
        var early=Launch(false);
        early.Tick(new(1,Shift:1,Clutch:true));
        for(int i=0;i<100;i++)early.Tick(new(1));
        check(early.Result==ClutchLesson.Outcome.Early,"coach catches early shift");
        var late=Launch(false);
        for(int i=0;i<5000;i++)late.Tick(new(1));
        check(late.Result==ClutchLesson.Outcome.Late,"real time drill runs past the shift point");
        check(System.Text.Json.JsonSerializer.Serialize(game)==before,"lesson leaves career and parts intact");
        foreach(var model in Catalogue.Models.Values) {
            var car=Car.Create(model);
            game.Cars.Clear(); game.Cars.Add(car); game.ActiveId=car.Id;
            var lesson=Launch(true);
            var d=lesson.Race.Player;
            check(lesson.Loaner==car.Auto && !d.Setup.Automatic && !d.RecordWear,model.Id+" manual or loaner");
            for(int i=0;i<6000 && !lesson.AtMark;i++)lesson.Tick(new(1));
            check(lesson.AtMark,model.Id+" reaches amber");
            var time=lesson.Race.Timer;
            for(int i=0;i<240;i++)lesson.Tick(new(1,Clutch:true));
            check(lesson.Race.Timer==time,model.Id+" waits at amber");
            lesson.Tick(new(1,Shift:1,Clutch:true));
            for(int i=0;i<120;i++)lesson.Tick(new(1,Clutch:true));
            check(d.Gear==2 && lesson.Result==ClutchLesson.Outcome.Running,"wait for release");
            lesson.Tick(new(1));
            for(int i=0;i<100 && lesson.Result==ClutchLesson.Outcome.Running;i++)lesson.Tick(new(1));
            check(lesson.Result==ClutchLesson.Outcome.Clean,model.Id+" guided shift");
        }
    }
}
