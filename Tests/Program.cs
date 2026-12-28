using Bellflower;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string Data(string path) => File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Data",path+".txt"));
Catalogue.Load(Data("engines"),Data("vehicles"));
int checks=0;
void CheckThat(bool pass,string msg) {
    checks++; if(!pass) throw new Exception("Check failed: "+msg);
}
Console.WriteLine($"{Catalogue.Models.Count} cars  /  {Catalogue.Engines.Count} engines  /  {Catalogue.Parts.Count} parts");
CheckThat(Catalogue.Models.Count == 52,"roster");
TransmissionChecks.Run(CheckThat);
HandlingChecks.Run(CheckThat);
CrashChecks.Run(CheckThat);
SalvageChecks.Run(CheckThat);
if(args.Contains("--handling")) {
    HandlingChecks.Fleet(CheckThat);
    Console.WriteLine($"{checks} checks passed");
    return;
}
BurnoutChecks.Run(CheckThat);
ShopShiftChecks.Run(CheckThat);
var strip=Course.Get(Route.Harbor);
CheckThat(strip.Width==9 && strip.Length==402.336,"Harbor keeps the standing quarter on an 18 m strip");
foreach(var model in Catalogue.Models.Values) {
    double halfWidth=model.Width*.0127;
    CheckThat(strip.Lane-halfWidth>1 && strip.Lane+halfWidth<strip.Width-1,"Strip clearance for "+model.Title);
}
{
    var issued=new HashSet<string>();
    var series=new Random(1969);
    CheckThat(Catalogue.Models.Values.Where(Registration.Commercial).Select(m=>m.Id).ToHashSet()
        .SetEquals(["pickup","f100","delivery","elcamino","ranchero"]),"commercial registrations");
    foreach(var model in Catalogue.Models.Values) {
        CheckThat(Registration.Valid(model,model.Plate)&&Registration.Prefixes(model).Contains(model.Plate[0])
            &&issued.Add(model.Plate),"catalogue plate "+model.Id);
        for(int i=0;i<32;i++) {
            string plate=Registration.Issue(model,series,issued);
            CheckThat(Registration.Valid(model,plate)&&Registration.Prefixes(model).Contains(plate[0]),"issued plate "+model.Id);
        }
    }
    var market=Career.New(1969);
    for(int i=0;i<8;i++) {
        market.Day=i;
        Market.Generate(market);
        var cars=market.Ads.Select(a=>a.Car).OfType<Car>().Concat(market.Rivals.Select(r=>r.Car)).ToList();
        CheckThat(cars.All(c=>Registration.Valid(c.Model,c.Plate))&&cars.Count==Registration.InUse(market).Count,"unique plates in classifieds");
    }
}
if (args.Length == 0 || args.Contains("--fit")) PartsFitChecks.Run();
if (args.Contains("--fit")) return;
EngineMotionChecks.Run(CheckThat);
EngineAudioChecks.Run(CheckThat, args.Contains("--audio"));
if (args is ["--engine-wear", var wearPath]) {
    EngineAudioChecks.WriteWearComparison(wearPath);
    return;
}
if (args is ["--engine-demo", var modelId, var wavePath]) {
    EngineAudioChecks.WriteDemo(modelId, wavePath);
    return;
}
if (args is ["--engine-comparison", var comparisonId, var comparisonPath]) {
    EngineAudioChecks.WriteComparison(comparisonId, comparisonPath);
    return;
}
Drive Run(Car car, Route route=Route.Harbor, bool wear=false, double skill=1)
{
    var track = Course.Get(route);
    var r = new Drive(car,track,-track.Lane,wear);
    const double step = 1/120.0;
    for(int i=0;i<300;i++) r.Stage(new InputState(1),step);
    r.Leave(.17);
    for(int i=0;i<30000 && !r.Finished && !r.Failed;i++) r.Tick(r.Driver(skill,step),step);
    return r;
}
void Report(Drive r) {
    Console.WriteLine($"{r.Car.ModelId,-10} {r.Track.Route,-10} {r.Setup.Horsepower,3} hp   0-60 {r.SixtyMph,5:F2}   ET {r.Elapsed,5:F2}   MPH {r.Trap,5:F1}   spin {r.SpinSeconds,4:F2}   scrapes {r.Scrapes}   {r.Reason}");
}
var baseline = new Dictionary<string,Drive>();
foreach (var m in Catalogue.Models.Values) {
    var car = Car.Create(m);
    CheckThat(car.Running && car.Fitted.Count==Components.All.Length, m.Title + " stock");
    foreach(var (slot,p) in car.Fitted) {
        CheckThat(p.Slot==slot && car.FitIssue(p.Spec)=="", $"{m.Title} {slot} {p.Spec.Name} {car.FitIssue(p.Spec)}");
        CheckThat(car.Shop(slot).Contains(p.Spec),m.Title+" replacement");
    }
    var r = Run(car);
    baseline[m.Id]=r;
    CheckThat(r.Finished && !r.Red && r.Trap>25,m.Title + " finish");
    if (args.Contains("--all") || new[]{"210","falcon","mustang","charger","runner","nova","pickup"}.Contains(m.Id)) Report(r);
}
foreach(var route in Enum.GetValues<Route>().Skip(1)) {
    var d=Run(Car.Create(Catalogue.Models["mustang"]),route,true);
    Report(d);
    CheckThat(d.Finished,route+" route completion");
}

foreach(var (id,et,mph) in new[]{("mustang",16.4,81.5),("runner",15.0,93),("nova",15.1,93)}) {
    CheckThat(Math.Abs(baseline[id].Elapsed/et-1)<.05,id+" elapsed time");
    CheckThat(Math.Abs(baseline[id].Trap/mph-1)<.05,id+" trap speed");
}
var savePath=Path.Combine(AppContext.BaseDirectory,"fixtures","test-"+Guid.NewGuid().ToString("N")+".json");
var store=new GarageStore(savePath);
void SalesChecks() {
    var summer=Career.New(14);
    var ford=Car.Create(Catalogue.Models["comet"]);
    var chevy=Car.Create(Catalogue.Models["210"]);
    summer.Cars.Add(ford);summer.ActiveId=ford.Id;
    CheckThat(summer.Advertise(ford.Id,100)!="" && summer.Cash==725,"Keep last car");
    summer.Cars.Add(chevy);
    ford.Finish="aa2027";ford.Tune.Timing=11;ford.Odometer=12345;
    var part=Part.Create(Catalogue.Parts["Intake/SBC/blower"],.15);
    summer.Shelf.Add(part);
    int asking=ford.SalePrice*5/4;
    CheckThat(summer.Advertise(ford.Id,asking)=="" && summer.Advertise(part.Id,99999)=="" && summer.Cash==719,"Pay for two ads");
    CheckThat(summer.AdFor(ford.Id)!.Call==null && summer.AcceptCall(ford.Id)!="","Wait for a buyer");
    summer.NextDay();
    var call=summer.AdFor(ford.Id)!.Call!;
    CheckThat(call.Driver>=0 && summer.AdFor(part.Id)!.Call==null,"Driver calls and overpriced ad waits");
    CheckThat(summer.Counter(ford.Id,asking)=="" && call.Offer==asking && summer.Counter(ford.Id,asking)!="","Counter once");
    store.Write(summer);
    summer=store.Load()!;
    CheckThat(summer.AdFor(ford.Id)!.Call!.Countered && summer.AcceptCall(ford.Id)=="" &&
        summer.ActiveId==chevy.Id && summer.Cash==719+asking && summer.AcceptCall(ford.Id)!="","Sell once after loading");
    store.Write(summer);
    summer=store.Load()!;
    int buyer=new DriveIn(summer).Lineup()[0];
    var rival=summer.Rivals[buyer];
    CheckThat(buyer==call.Driver && rival.Car.Id==ford.Id && rival.Car[Slot.Block].Id==ford[Slot.Block].Id &&
        rival.Car.Tune.Timing==11 && rival.Car.Finish==ford.Finish && rival.Car.Odometer==12345 && rival.BoughtFromPlayer,"Diner buyer kept the car");
    var race=summer.Start(new DriveIn(summer).Quote(buyer,Route.Boulevard,5));
    CheckThat(race.Other!.Car==rival.Car,"Race the actual sold car");
    race.Abandon();summer.Complete(race);
    CheckThat(!rival.WaitingForRace && rival.BoughtFromPlayer,"Resume normal lineup after racing");
    int cash=summer.Cash;
    CheckThat(summer.Advertise(part.Id,part.Value)=="" && summer.Cash==cash,"No charge to change asking price");
    summer.NextDay();
    var sale=summer.AdFor(part.Id)!;
    sale.Call=null;
    CheckThat(summer.AcceptCall(part.Id)!="" && summer.Shelf.Count==1,"Decline and keep the part");
    summer.NextDay();
    int amount=sale.Call!.Offer;
    CheckThat(summer.AcceptCall(part.Id)=="" && summer.Cash==cash+amount && summer.Shelf.Count==0 && summer.MyAds.Count==0,"Part sold");
    summer.Shelf.Add(part);
    summer.Advertise(part.Id,100);
    summer.Sell(part);
    CheckThat(summer.MyAds.Count==0,"Quick sale withdraws ad");
    summer.Cars.Add(Car.Create(Catalogue.Models["nova"]));
    summer.Advertise(chevy.Id,200);
    summer.NextDay();
    summer.Cars.Last()[Slot.Block].Damage=1;
    CheckThat(summer.AcceptCall(chevy.Id)!="" && summer.Running==1,"Protect final running car at handover");
    summer.Withdraw(chevy.Id);
    GarageStore.Validate(summer);
    File.Delete(savePath); File.Delete(store.Backup);
}
SalesChecks();
var diner=Career.New();
var lot=new DriveIn(diner);
CheckThat(lot.Lineup().Length==15&&lot.Lineup()[0]==0&&!lot.Lineup().Contains(12),"First diner visit");
var opening=lot.Quote(0,Route.Harbor);
CheckThat(opening.Ladder&&opening.Prize==88&&opening.Stake==15,"Frank opens with the regular purse");
var road=lot.Quote(0,Route.Boulevard,50);
CheckThat(road.Kind==RaceKind.Street&&road.Ladder&&road.Route==Route.Boulevard&&road.Stake==30&&road.Prize==30,"Frank matches the boulevard bet");
foreach(var route in new[]{Route.Boulevard,Route.Bluff,Route.Canyon,Route.Foundry})
    for(int i=0;i<12;i++)
        foreach(int ask in new[]{5,50}) {
            var offer=lot.Quote(i,route,ask);
            CheckThat(offer.Prize==offer.Stake&&offer.EventPrize==0,"Street bets match on "+route);
        }
CheckThat(lot.Quote(8,Route.Harbor,30).Prize==103,"Bracket purse includes extra money");
CheckThat(lot.Quote(0,Route.Harbor,50).Stake==45,"Home course advantage");
CheckThat(lot.Quote(0,Route.Harbor,5).Prize<opening.Prize,"Less risk means a smaller prize");
CheckThat(lot.Quote(8,Route.Harbor).Bracket&&!lot.Quote(8,Route.Bluff).Bracket,"Bracket rules stay at Harbor");
CheckThat(diner.Cash==725&&diner.Races==0&&diner.Day==0&&diner.Rivals[0].Meetings==0,"Passing and countering are free");
diner.Standings[0]=1;
CheckThat(lot.Lineup()[0]==1&&!lot.Quote(0,Route.Harbor).Ladder&&lot.Quote(1,Route.Canyon).Ladder,"Rank follows the next rival");
diner.Rivals[1].Meetings=2;
var title=lot.Quote(1,Route.Foundry,pink:true);
CheckThat(title.Pink&&!title.Ladder&&title.Stake==0&&title.Prize==0&&title.Route==Route.Foundry,"Pink slips replace the cash offer");
diner.Standings[0]=diner.Standings[1]=4;
var cupOffer=lot.Quote(12,Route.Canyon);
CheckThat(cupOffer.Prize==645&&cupOffer.Stake==75,"Invitational purse follows the event onto the road");
CheckThat(lot.Lineup()[0]==12&&lot.Lineup().Distinct().Count()==16&&lot.Quote(12,Route.Canyon).Kind==RaceKind.Invitational,"Vince approaches after qualifying");
diner.Cash=9;
CheckThat(lot.Quote(12,Route.Harbor,500).Stake==9,"Only bet available cash");
OrbitChecks.Run(CheckThat);

string Edition(Career game)=>string.Join("|",game.Ads.Where(a=>a.Source==Source.Paper)
    .Select(a=>$"{a.Car?.ModelId}{a.Part?.Code}:{a.Price}:{a.Seller}:{a.Pitch}"));
void CheckPitches(Career game) {
    var lines=game.Ads.Where(a=>a.Source==Source.Paper).Select(a=>a.Pitch.Trim()).ToArray();
    CheckThat(lines.All(s=>s.Length>0)&&lines.Distinct(StringComparer.OrdinalIgnoreCase).Count()==lines.Length,
        "Unique seller descriptions across both newspaper pages");
}
Listing[] PaperParts(Career game)=>game.Ads.Where(a=>a.Source==Source.Paper && a.Part!=null).ToArray();
(int current,int other,int special) CheckMix(Career game,params Car[] cars) {
    var specs=PaperParts(game).Select(a=>a.Part!.Spec).ToArray();
    int special=specs.Count(Market.Special);
    int current=specs.Count(s=>!Market.Special(s) && cars.Any(c=>c.FitIssue(s)==""));
    int other=specs.Length-special-current;
    CheckThat(specs.Length==14 && specs.Distinct().Count()==14 && current is 5 or 6 && other is 5 or 6 && special is 2 or 3,"Balanced paper");
    return (current,other,special);
}
var firstCars=new HashSet<string>();
for(int seed=0;seed<100;seed++) {
    var summer=Career.New(seed);
    var paper=summer.Ads.Where(a=>a.Source==Source.Paper).ToArray();
    var cars=paper.Where(a=>a.Car!=null).ToArray();
    var parts=paper.Where(a=>a.Part!=null).ToArray();
    firstCars.Add(cars[0].Car!.ModelId);
    CheckThat(cars.Length==16 && cars.Select(a=>a.Car!.ModelId).Distinct().Count()==16,"Two pages of distinct cars");
    CheckThat(parts.Length==14 && parts.Select(a=>a.Part!.Code).Distinct().Count()==14,"Two pages of distinct parts");
    CheckThat(cars.Take(8).Count(a=>a.Price<=725 && a.Car!.Running)>=3,"Three affordable runners on page one");
    CheckMix(summer,cars.Take(3).Select(a=>a.Car!).ToArray());
    CheckPitches(summer);
    var oldLines=paper.Select(a=>a.Pitch).ToHashSet();
    cars[1].Circled=parts[2].Circled=true;
    string carLine=cars[1].Pitch,partLine=parts[2].Pitch;
    summer.NextDay();
    CheckPitches(summer);
    CheckThat(summer.Ads.Contains(cars[1])&&summer.Ads.Contains(parts[2])&&cars[1].Pitch==carLine&&parts[2].Pitch==partLine,
        "Keep circled ad descriptions");
    CheckThat(!summer.Ads.Any(a=>a.Source==Source.Paper&&!a.Circled&&oldLines.Contains(a.Pitch)&&a.Car?.ModelId!="210"),
        "Fresh copy for new listings");
}
var projects=Career.New(14);
var daily=Car.Create(Catalogue.Models["210"]);
var project=Car.Create(Catalogue.Models["comet"]);
projects.Cars.Add(daily); projects.ActiveId=daily.Id;
int currentTotal=0,otherTotal=0,specialTotal=0;
for(int day=1;day<=5;day++) {
    if(day==2)projects.Cars.Add(project);
    if(day==4)projects.ActiveId=project.Id;
    projects.NextDay();
    var active=projects.Active!;
    var other=active==daily?project:daily;
    var mix=CheckMix(projects,active);
    currentTotal+=mix.current; otherTotal+=mix.other; specialTotal+=mix.special;
    if(day>1) {
        var deal=PaperParts(projects).First(a=>!Market.Special(a.Part!.Spec) && active.FitIssue(a.Part.Spec)!="" && other.FitIssue(a.Part.Spec)=="");
        if(day==2)CheckThat(projects.Buy(deal)=="" && projects.Shelf.Contains(deal.Part!) && projects.Active==daily,"Store another car’s part");
    }
    CheckThat(projects.Ads.Where(a=>a.Source is Source.Yard or Source.Swap && a.Part!=null)
        .All(a=>active.FitIssue(a.Part!.Spec)==""),"Other markets still use the active car");
}
CheckThat((currentTotal,otherTotal,specialTotal)==(28,28,14),"40/40/20 over five editions");
CheckThat(Market.Special(Catalogue.Parts["Cleaner/round/mesh"]) &&
    Market.Special(Catalogue.Parts["Intake/SBC/blower"]) && !Market.Special(Catalogue.Parts["Intake/SBC/four"]),"Universal and rare parts");
var fleetPaper=Career.New(55);
foreach(var model in Catalogue.Models.Values) {
    var vehicle=Car.Create(model);
    fleetPaper.Cars.Clear();
    fleetPaper.Cars.Add(vehicle);
    fleetPaper.ActiveId=vehicle.Id;
    var kept=PaperParts(fleetPaper).First(a=>!a.Circled);
    kept.Circled=true;
    fleetPaper.NextDay();
    CheckThat(PaperParts(fleetPaper).Contains(kept),"Circled part stays in the paper");
    CheckMix(fleetPaper,vehicle);
}
foreach(var adToKeep in PaperParts(projects))adToKeep.Circled=true;
projects.ActiveId=daily.Id;
var savedParts=PaperParts(projects).Select(a=>a.Id).ToArray();
projects.NextDay();
CheckThat(savedParts.SequenceEqual(PaperParts(projects).Select(a=>a.Id)),"Circled ads survive a change of car");
projects.NextDay(); projects.NextDay();
CheckMix(projects,daily);
CheckThat(firstCars.Count>=10,"Varied starters");
var replay=Career.New(27);
store.Write(replay);
var resumed=store.Load()!;
CheckThat(resumed.MarketSeed==27 && Edition(resumed)==Edition(replay),"Keep current edition when loading");
replay.NextDay(); resumed.NextDay();
CheckThat(Edition(replay)==Edition(resumed) && Edition(replay)!=Edition(Career.New(27)),"Repeatable next edition");
var oldEdition=Career.New(14);
var oldCars=oldEdition.Ads.Where(a=>a.Source==Source.Paper&&a.Car!=null).ToArray();
oldCars[1].Pitch=oldCars[12].Pitch="Fresh oil. A little rough cold.";
oldCars[12].Circled=true;
PaperParts(oldEdition)[10].Pitch=PaperParts(oldEdition)[0].Pitch;
store.Write(oldEdition);
var corrected=store.Load()!;
CheckPitches(corrected);
CheckThat(corrected.Ads.Single(a=>a.Id==oldCars[12].Id) is {Circled:true,Pitch:"Fresh oil. A little rough cold."}
    && corrected.Ads[0].Pitch=="265 V8. 3-speed. Runs rough.","Preserve marked and special listings on load");
CheckThat(corrected.Ads.Select(a=>(a.Id,a.Price,a.Seller)).SequenceEqual(oldEdition.Ads.Select(a=>(a.Id,a.Price,a.Seller)))
    && Edition(store.Load()!)==Edition(corrected),"Correct old ads consistently without rerolling the market");
File.Delete(store.Backup);
File.Delete(savePath);
var c=Career.New(14);
CheckThat(c.Cash==725 && c.Weekend && c.Active==null && c.Ads.Count==50 && c.Ads[0].Car?.ModelId=="210","Opening test edition");
var ad=c.Ads.First(a=>a.Car?.ModelId=="210");
foreach(var (wear,label,percent) in new[]{(.23,"Good",77),(.25,"Okay",75),(.60,"Worn",40),(.90,"Very worn",10),(1.0,"Failed",0)}) {
    var tire=Part.Create(ad.Car![Slot.Tires].Spec,wear,Check.Visual);
    CheckThat(tire.Reading==label,"visual condition "+label);
    tire.Check=Check.Tested;
    CheckThat(tire.Reading==$"{label}  {percent}%","tested condition "+label);
}
CheckThat(!ad.Car![Slot.Block].Visible,"untested");
ad.Inspect(false); CheckThat(!ad.Car![Slot.Block].Visible && ad.Car[Slot.Tires].Visible,"visual inspection");
ad.Inspect(true); CheckThat(ad.Car![Slot.Block].Visible,"compression test");
CheckThat(c.Buy(ad)=="" && c.Buy(ad)!="" && c.Cash==400 && c.Active!=null,"purchase");
var chev=c.Active!;
CheckThat(c.Sell(chev)!="" && c.Blocked(c.Enter(1,false,true))!="","final running car");
var stock=new Dyno(chev);
var carb=Catalogue.Parts["Carb/4/v600"];
CheckThat(chev.FitIssue(carb)!="","wrong intake");
var keep=chev[Slot.Carb];
var assembly=chev[Slot.Intake];
var intakeOffer=c.Ads.First(a=>a.Source==Source.Trunk);
CheckThat(c.Buy(intakeOffer)=="" && c.Cash==370,"trunk offer");
var order=new WorkOrder(chev,Slot.Intake,c.Shelf.Single());
int jobStart=c.Minutes;
order.Advance();
CheckThat(order.Finish(c)!="" && chev[Slot.Intake]==assembly && c.Minutes==jobStart,"cancel keeps assembly and time");
while(!order.Done) order.Advance();
CheckThat(order.Finish(c)=="" && !chev.Running && c.Shelf.Contains(keep) && c.Shelf.Contains(assembly),"intake change");
CheckThat(c.Minutes==jobStart+90,"Charge time for a completed intake swap");
CheckThat(c.Blocked(c.Solo(Route.Canyon,true))!="","incomplete build");
CheckThat(c.Buy(carb)=="","buy carb");
var carbJob=new WorkOrder(chev,Slot.Carb,c.Shelf.Last());
while(!carbJob.Done) carbJob.Advance(true);
CheckThat(carbJob.Finish(c)=="" && chev.Running,"carb change");
var improved=new Dyno(chev);
CheckThat(stock.Horsepower<improved.Horsepower,"more power");
double engineBefore=chev[Slot.Block].Health;
chev.Tune=Tune.Factory(chev.Engine);
CheckThat(engineBefore==chev[Slot.Block].Health,"tuning never repairs");
c.Options.LaunchAssist=false;
c.Options.Shifts=ShiftMode.Manual;
store.Write(c); c.Cash-=5; store.Write(c);
var restored=store.Load()!;
CheckThat(!restored.Options.LaunchAssist && restored.Options.Shifts==ShiftMode.Manual,"independent driver preferences persist");
CheckThat(restored.Active!.Id==chev.Id && restored.Shelf.Any(p=>p.Id==keep.Id && p.Wear==keep.Wear),"serials and wear");
CheckThat(restored.Active[Slot.Carb].BuiltYear==c.Date.Year&&restored.Shelf.Single(p=>p.Id==keep.Id).BuiltYear==1955,
    "new parts and factory takeoffs retain separate ages after a swap and reload");
CheckThat(Part.Create(chev[Slot.Block].Spec,builtYear:c.Date.Year).Attached.All(p=>p.BuiltYear==c.Date.Year),
    "new crate engine includes new components");
var undated=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(savePath))!;
undated["Options"]!.AsObject().Remove("LaunchAssist");
undated["Cars"]![0]!["Fitted"]!["Block"]!.AsObject().Remove("BuiltYear");
File.WriteAllText(savePath,undated.ToJsonString());
CheckThat(store.Load()?.Options is {LaunchAssist:true,Shifts:ShiftMode.Manual},"legacy launch default preserves shifting preference");
CheckThat(store.Load()?.Active?[Slot.Block].BuiltYear==0&&store.Notice=="","load a part without a build year");
File.WriteAllText(savePath,"{incomplete");
CheckThat(store.Load()?.Cash==c.Cash+5 && store.Notice!="","backup recovery");
store.Write(c); CheckThat(store.Load()?.Cash==c.Cash,"recovered save");
var original=File.ReadAllText(savePath);
var prior=File.ReadAllText(store.Backup);
void CorruptSave(Action<System.Text.Json.Nodes.JsonNode> mutate,string message) {
    var data=System.Text.Json.Nodes.JsonNode.Parse(original)!;
    mutate(data);
    File.WriteAllText(savePath,data.ToJsonString());
    var recovered=store.Load();
    CheckThat(recovered?.Cash==c.Cash+5 && store.Notice!="" && File.ReadAllText(store.Backup)==prior,message);
}
CorruptSave(j=>j["Options"]!["Weather"]=4,"recover from invalid weather");
CorruptSave(j=>j["ClockSeconds"]=Career.LastCall*60+1,"recover from a clock beyond last call");
CorruptSave(j=>j["ClockSeconds"]=Career.Wake*60-1,"recover from a clock before the morning edition");
CorruptSave(j=>j["Options"]!["Quality"]=47,"recover from invalid quality preset");
CorruptSave(j=>j["Options"]=null,"recover from null options");
CorruptSave(j=>j["Cars"]![0]!["Livery"]=9,"recover from unknown paint");
CorruptSave(j=>j["Ads"]![0]!["Owner"]=40,"recover from invalid seller");
CorruptSave(j=>j["Rivals"]![0]!["Route"]=844,"recover from unknown route");
CorruptSave(j=>j["Rivals"]![1]!["Car"]!["Id"]=chev.Id.ToString(),"recover from duplicate vehicle ID");
CorruptSave(j=>j["Version"]=42,"preserve unknown save version");
store.Write(c); CheckThat(File.ReadAllText(store.Backup)==prior && store.Load()?.Cash==c.Cash,"keep known good backup during recovery");
File.Delete(savePath); File.Delete(store.Backup);
var ford=Car.Create(Catalogue.Models["falcon"]);
{
    var legacy=Career.New();var truck=Car.Create(Catalogue.Models["f100"],42,.3);
    legacy.Opened=true;legacy.Cars.Add(truck);legacy.ActiveId=truck.Id;
    legacy.Rivals[1].Car=Car.Create(truck.Model);
    legacy.Ads[0].Car=Car.Create(truck.Model);
    truck.Plate="HCG 156";
    var leaves=truck[Slot.Springs];
    var compact=ford[Slot.Springs].Spec;
    legacy.Shelf.Add(Part.Create(compact));
    CheckThat(truck.FitIssue(compact)!=""&&ford.FitIssue(leaves.Spec)!="","F-100 separates truck and compact springs");
    CheckThat(truck.FitIssue(Catalogue.Parts["Axle/Ford F-100/3.25"])=="","replacement truck ratio");
    CheckThat(new WorkOrder(truck,Slot.Springs,Part.Create(leaves.Spec)).Steps.Any(step=>step.Anchor=="Leaf"),"F-100 uses leaf spring clamps");
    store.Write(legacy);
    var old=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(savePath))!;
    old["Version"]=1;
    File.WriteAllText(savePath,old.ToJsonString().Replace("/Ford F-100/","/Ford compact/"));
    var loaded=store.Load()!;
    CheckThat(loaded.Version==Career.Format&&loaded.Active!.Id==truck.Id&&loaded.Active.Running,"load first-format truck");
    var plates=new[]{loaded.Active!.Plate,loaded.Rivals[1].Car.Plate,loaded.Ads[0].Car!.Plate};
    CheckThat(plates.Distinct().Count()==3&&plates.All(p=>Registration.Valid(truck.Model,p))&&
        store.Load()!.Active!.Plate==plates[0],"stable commercial plates for old saves");
    CheckThat(loaded.Active![Slot.Springs].Id==leaves.Id&&loaded.Active[Slot.Springs].Wear==leaves.Wear&&
        loaded.Active[Slot.Springs].Spec==leaves.Spec,"truck migration keeps wear and serial");
    CheckThat(loaded.Rivals[1].Car[Slot.Tires].Spec.Fit==truck.Model.Chassis&&
        loaded.Ads[0].Car![Slot.Shocks].Spec.Fit==truck.Model.Chassis&&loaded.Shelf[0].Spec==compact,
        "truck migration includes ads and rivals and preserves loose parts");
    store.Write(loaded);CheckThat(store.Load()!.Active![Slot.Springs].Id==leaves.Id,"resave truck without changing parts");
    File.Delete(savePath);File.Delete(store.Backup);
}
CheckThat(ford.FitIssue(Catalogue.Parts["Gearbox/Ford 6-bolt/4"])!="" && ford.FitIssue(Catalogue.Parts["Gearbox/Ford 5-bolt/4"])=="","Ford bell pattern");
var crate=Part.Create(Catalogue.Parts["Block/Ford 6-bolt/f289k"]);
var oldEngine=ford[Slot.Block];
var oldCam=ford[Slot.Cam];
var spares=new List<Part>{crate};
CheckThat(ford.Change(Slot.Block,crate,spares)=="" && ford.Engine.Id=="f289k" && ford.Running && oldEngine.Attached.Contains(oldCam),"engine swap");
CheckThat(ford.Change(Slot.Block,oldEngine,spares)=="" && ford[Slot.Cam]==oldCam && ford.Running,"engine return");
foreach(var model in Catalogue.Models.Values) {
    var a=Car.Create(model);
    foreach(var engine in a.Shop(Slot.Block).ToArray()) {
        var copy=Car.Create(model);
        var fresh=Part.Create(engine);
        var inventory=new List<Part>{fresh};
        CheckThat(copy.Change(Slot.Block,fresh,inventory)=="" && copy.Fitted.Values.All(p=>copy.FitIssue(p.Spec)=="") && copy.Running,"crate "+engine.Name+" in "+model.Title);
    }
    foreach(var slot in Components.All) {
        var job=new WorkOrder(a,slot,Part.Create(a[slot].Spec));
        int clicks=0;
        while(!job.Done && clicks++<250) job.Advance();
        CheckThat(job.Done && clicks>=2,model.Id+" "+slot);
    }
}
var publicCar=Car.Create(Catalogue.Models["mustang"]);
var tires=publicCar[Slot.Tires]; tires.Wear=.996;
var warning=Run(publicCar,Route.Harbor,true);
CheckThat(warning.Finished && tires.Warned && tires.Health>0,"wear warning");
var broken=Run(publicCar,Route.Harbor,true);
CheckThat(broken.Failed && !publicCar.Running && tires.Health==0,"failure after warning");
var flat=Career.New();flat.Cars.Add(publicCar);flat.ActiveId=publicCar.Id;
CheckThat(tires.Damage>=0 && tires.Wear<=1,"ordinary failure preserves valid wear and damage");
store.Write(flat);
flat=store.Load()!;
CheckThat(flat.Active!.Issue.StartsWith("Tires failed") && flat.Active[Slot.Tires].Id==tires.Id,"save and reload after tire failure");
CheckThat(flat.Repair(flat.Active[Slot.Tires])=="" && flat.Active.Running && flat.Active[Slot.Tires].Id!=tires.Id,"replace failed consumable");
var wornBlock=flat.Active[Slot.Block];
wornBlock.Wear=.997;
wornBlock.Use(.1,.003,0,.4,false,.12);
CheckThat(wornBlock.Warned && wornBlock.Wear>=.997 && wornBlock.Health>0,"warning protection never unwinds wear");
wornBlock.Use(.1,.01,0,.4,true,.12);
CheckThat(!flat.Active.Running && wornBlock.Damage>=0 && wornBlock.Wear<=1,"wear alone can safely fail an engine");
store.Write(flat);
var failedBlock=store.Load()!;
CheckThat(!failedBlock.Active!.Running && failedBlock.Repair(failedBlock.Active[Slot.Block])=="" &&
    failedBlock.Active[Slot.Block].Id==wornBlock.Id && failedBlock.Active.Running,"rebuild a failed engine after loading");
File.Delete(savePath); File.Delete(store.Backup);
var poor=Car.Create(Catalogue.Models["210"]);
poor.Tune.Mixture=-8; poor.Tune.Timing=21;
var lean=Run(poor,Route.Boulevard,true);
CheckThat(lean.Water>baseline["210"].Water && poor[Slot.Pistons].Damage>0,"knock hurts parts");
Slip Play(Career game, Entry e, bool auto=true) {
    var race=game.Start(e);
    race.Stage();
    for(int i=0;i<31000 && !race.Over;i++) race.Tick(new InputState(1),ShiftMode.Assisted,!auto,false,auto);
    CheckThat(race.Over,"race ends");
    return game.Complete(race);
}
{
    var wash=Career.New(14);
    wash.Opened=true;
    var coupe=Car.Create(Catalogue.Models["charger"]);
    var spareCar=Car.Create(Catalogue.Models["210"]);
    wash.Cars.AddRange([coupe,spareCar]);wash.ActiveId=coupe.Id;
    coupe.Patina=.36;coupe.RoadDirt=0;
    Play(wash,wash.Solo(Route.Harbor,true));
    CheckThat(coupe.RoadDirt==0,"Practice leaves the paint clean");
    Play(wash,wash.Solo(Route.Harbor,false));
    var firstFilm=coupe.RoadDirt;
    var opponent=wash.Rivals[0].Car;
    var rivalFilm=opponent.RoadDirt;
    Play(wash,wash.Enter(0));
    CheckThat(firstFilm>0&&coupe.RoadDirt>firstFilm&&opponent.RoadDirt>rivalFilm&&spareCar.RoadDirt==0,
        "Dirt builds per run on both entrants only");
    store.Write(wash);
    CheckThat(store.Load()!.Active!.RoadDirt==coupe.RoadDirt,"Save accumulated road dirt");
    var clockBefore=wash.ClockSeconds;
    int balance=wash.Cash;
    var tireHealth=coupe[Slot.Tires].Health;
    var milesBefore=coupe.Odometer;
    CheckThat(wash.Wash()==""&&wash.ClockSeconds==clockBefore+1800&&wash.Cash==balance,"Free half-hour wash");
    CheckThat(coupe.RoadDirt==0&&coupe.WetSeconds==Car.DrySeconds&&coupe.Patina==.36&&coupe[Slot.Tires].Health==tireHealth&&
        coupe.Odometer==milesBefore,"Wash preserves paint and mechanical wear");
    wash.TickClock(6);
    wash.ActiveId=spareCar.Id;
    wash.TickClock(13);
    store.Write(wash);
    var afterWash=store.Load()!;
    var rinsed=afterWash.Cars[0];
    CheckThat(afterWash.GarageWater is {Age:19,DripTime:6,ModelId:"charger"} water &&
        water.CarId==rinsed.Id,"Tracks stay on the floor and drips stop on a car change");
    CheckThat(rinsed.RoadDirt==0&&rinsed.WetSeconds==Car.DrySeconds-19,"Drying continues on parked cars and survives reload");
    wash.Spend(1);
    wash.TickClock(12);
    CheckThat(coupe.WetSeconds==0 && wash.GarageWater?.Age==91,"Tyre prints linger after the paint dries");
    wash.TickClock(WashWater.Lifetime-91);
    CheckThat(wash.GarageWater==null,"Waiting dries the floor");
    wash.Wash();wash.NextDay();
    CheckThat(spareCar.WetSeconds==0&&wash.GarageWater==null,"Car and floor dry overnight");
    spareCar[Slot.Tires].Wear=1;
    CheckThat(wash.Wash()!=""&&wash.Time=="8:00 AM","Can't drive a failed car to the wash");
    File.Delete(savePath);File.Delete(store.Backup);
}
{
    var clock=Career.New(14);
    CheckThat(clock.Time=="8:00 AM"&&clock.Period==DayPeriod.Morning,"New career starts at 8");
    var carAd=clock.Ads[0];
    clock.Cash=5000;
    CheckThat(clock.Buy(carAd)==""&&clock.Time=="9:00 AM"&&clock.Active!=null,"Bring home the first car");
    CheckThat(clock.Buy(carAd)!=""&&clock.Time=="9:00 AM","Failed purchase is free");
    var car=clock.Active!;
    int oldCash=clock.Cash;
    clock.Cash=0;
    bool blocked=false;
    try {clock.Start(clock.Enter(0));} catch(InvalidOperationException){blocked=true;}
    CheckThat(blocked&&clock.Time=="9:00 AM","Blocked race never skips to night");
    clock.Cash=oldCash;
    var change=car.Tune.Copy();
    clock.ApplyTune(change);CheckThat(clock.Time=="9:00 AM","Unchanged tune is free");
    change.Idle+=50;clock.ApplyTune(change);
    CheckThat(clock.Time=="9:15 AM"&&clock.Service()==""&&clock.Time=="9:45 AM","Tune and service times");
    CheckThat(Career.JobMinutes(Slot.Block)>Career.JobMinutes(Slot.Carb)&&
        Career.JobMinutes(Slot.Carb)>Career.JobMinutes(Slot.Cleaner),"Job durations reflect the work involved");
    clock.TickClock(59);CheckThat(clock.Time=="9:45 AM","Sweep second hand");
    clock.TickClock(1);CheckThat(clock.Time=="9:46 AM","Minute hand carries seconds");
    clock.TickClock(18);
    clock.SkipTo(12*60);CheckThat(clock.Period==DayPeriod.Afternoon&&clock.Time=="12:00 PM"&&clock.ClockSeconds==12*3600,"Noon on the dot");
    var noon=clock.Solo(Route.Harbor,true);
    CheckThat(clock.Start(noon).Event.StartPeriod==DayPeriod.Afternoon&&noon.Light==Light.Day,"Afternoon practice light");
    clock.SkipTo(Career.Sunset);CheckThat(clock.Period==DayPeriod.Sunset,"Evening");
    CheckThat(clock.VisitDiner()&&!clock.VisitDiner()&&clock.Time=="7:30 PM","Diner advances to dinner only once");
    var paper=clock.Ads.Select(a=>a.Id).ToArray();
    var test=clock.Solo(Route.Harbor,true);
    CheckThat(test.Light==Light.Sunset&&Play(clock,test).Valid&&clock.Time=="7:30 PM","Practice uses current sunlight");
    var dusk=clock.Solo(Route.Harbor,false);dusk.Light=Light.Sunset;
    CheckThat(Play(clock,dusk).Valid&&clock.Time=="7:45 PM","Optional sunset time trial");
    var ticket=Play(clock,clock.Solo(Route.Harbor,false));
    CheckThat(ticket.Date.Contains("8:30 PM")&&clock.Time=="8:45 PM"&&clock.Period==DayPeriod.Night,"Direct night start and return");
    var heat=car[Slot.Cooling].Heat;
    CheckThat(heat>0&&clock.Start(clock.Enter(0)).Player.Water>76,"The next start is warm");
    double afterRest=Drive.StartingWater(car,30);
    clock.Spend(30);
    CheckThat(Math.Abs(clock.Start(clock.Enter(0)).Player.Water-afterRest)<.000001,"Rest estimate matches the next start");
    CheckThat(car[Slot.Cooling].Heat>0&&car[Slot.Cooling].Heat<heat&&!clock.VisitDiner(),"Pit stop cools motor without turning time back");
    clock.SkipTo(22*60+30);
    Play(clock,clock.Enter(0));
    CheckThat(clock.Time=="10:45 PM"&&clock.Day==0&&clock.Ads.Select(a=>a.Id).SequenceEqual(paper),"Night drag preserves current edition");
    clock.SkipTo(23*60+50);
    Play(clock,clock.Solo(Route.Harbor,false));
    CheckThat(clock.Time=="12:05 AM"&&clock.Day==0&&clock.Date==Career.FirstDay.AddDays(1)&&
        clock.EditionDate==Career.FirstDay&&clock.Period==DayPeriod.Night,"Midnight changes only the wall date");
    clock.TickClock(17);
    store.Write(clock);
    var night=store.Load()!;
    CheckThat(night.ClockSeconds==clock.ClockSeconds&&night.CurrentLight==Light.Night,"Saved second and light");
    var oldFile=System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(savePath))!.AsObject();
    oldFile.Remove("ClockSeconds");File.WriteAllText(savePath,oldFile.ToJsonString());
    CheckThat(store.Load()!.Time=="8:00 AM","Earlier careers retain their day and start in the morning");
    File.Delete(savePath);File.Delete(store.Backup);
    night.Spend(600);
    CheckThat(night.Minutes==Career.LastCall&&night.CurrentLight==Light.Night&&Play(night,night.Solo(Route.Harbor,false)).Valid,"Still racing at last call");
    night.NextDay();
    CheckThat(night.Day==1&&night.Date==clock.Date&&night.Time=="8:00 AM"&&night.Active![Slot.Cooling].Heat<.01&&
        !night.Ads.Select(a=>a.Id).SequenceEqual(paper),"Sleep advances one edition and cools the car");
    ShopShiftChecks.Complete(night);CheckThat(night.Day==1&&night.Time=="2:00 PM","Day shift leaves the evening free");
    night.SkipTo(23*60);ShopShiftChecks.Complete(night);
    CheckThat(night.Day==2&&night.Time=="8:00 AM","Overnight shift finishes in the morning");
    var idle=Career.New(14);
    idle.Buy(idle.Ads[0]);
    var radiator=idle.Active![Slot.Cooling];
    var brakes=idle.Active[Slot.Brakes];
    var clutch=idle.Active[Slot.Clutch];
    brakes.Heat=radiator.Heat=clutch.Heat=1;
    var idleHealth=brakes.Health;
    idle.Spend(30);
    CheckThat(brakes.Heat<clutch.Heat&&clutch.Heat<radiator.Heat&&brakes.Health==idleHealth,"Rest cools parts at different rates without fixing wear");
    idle.SkipTo(Career.Dark-1);
    var lastLight=idle.Solo(Route.Harbor,false);lastLight.Light=Light.Sunset;
    idle.TickClock(60);
    CheckThat(idle.Start(lastLight).Event.Light==Light.Night&&idle.Period==DayPeriod.Night,"Outdated entry cannot rewind the evening");
}
double before=chev.Odometer;
foreach(bool win in new[]{true,false}) {
    var match=Career.New();
    var racer=Car.Create(Catalogue.Models["nova"]);
    match.Cars.Add(racer); match.ActiveId=racer.Id;
    int cash=match.Cash, other=match.Rivals[0].Cash, delta=win?30:-30;
    var result=Play(match,new DriveIn(match).Quote(0,Route.Boulevard,30),win);
    CheckThat(result.Won==win&&result.Change==delta&&match.Cash==cash+delta&&match.Rivals[0].Cash==other-delta,"Settle the street bet");
}
var practice=Play(c,c.Solo(Route.Boulevard,true));
CheckThat(practice.Valid && c.Day==0 && c.Races==0 && chev.Odometer==before && chev[Slot.Block].Health==engineBefore,"practice");
var first=Play(c,c.Enter(0,true));
CheckThat(first.Valid && c.Day==0 && chev.Odometer>before && chev[Slot.Block].Health<engineBefore,"recorded wear");
Console.WriteLine($"Opening run {first.ET:0.00} vs {first.TheirTime:0.00}  {first.Result}");
int wins=c.Wins;
var foul=Play(c,c.Enter(1),false);
CheckThat(!foul.Valid && !foul.Won && c.Wins==wins && c.Standings[0]<=1,"red light");
var bracket=Play(c,c.Enter(8,true));
CheckThat(bracket.Valid && bracket.Dial>0 && bracket.TheirDial>0,"bracket race");
var bust=c.Enter(8);bust.Dial+=2;
CheckThat(!Play(c,bust).Won,"breakout");
CheckThat(c.CurrentLight==Light.Night && c.Races==4 && c.Day==0 && c.Slips.All(s=>s.Light==Light.Night),"Four runs in one night");
GarageStore.Validate(c);
var allAds=new HashSet<string>();
for(int i=0;i<52;i++){
    foreach(var a in c.Ads.Where(x=>x.Source==Source.Paper && x.Car!=null)) allAds.Add(a.Car!.ModelId);
    c.NextDay();
    GarageStore.Validate(c);
}
CheckThat(allAds.Count==52,"every model in paper");
var progress=Career.New(); progress.Cash=30000;
var spare=Car.Create(Catalogue.Models["210"]);var hero=Car.Create(Catalogue.Models["nova"]);
progress.Cars.AddRange([spare,hero]); progress.ActiveId=hero.Id;
void Fit(Car a,Slot slot,string key) {
    var part=Part.Create(a.Shop(slot).First(p=>p.Key==key));
    progress.Shelf.Add(part); CheckThat(a.Change(slot,part,progress.Shelf)=="","upgrade "+key);
}
Fit(hero,Slot.Tires,"wide"); Fit(hero,Slot.Cam,"street"); Fit(hero,Slot.Headers,"long"); Fit(hero,Slot.Heads,"port");
Fit(hero,Slot.Clutch,"race"); Fit(hero,Slot.Brakes,"disc"); Fit(hero,Slot.Axle,"3.73"); Fit(hero,Slot.Bars,"roll");
hero.Tune.Timing=12; hero.Tune.Mixture=2;
for(int i=0;i<12;i++) {
    var entry=progress.Enter(i,true);
    var s=Play(progress,entry);
    CheckThat(entry.Kind==RaceKind.Street ? s.Change==entry.Stake : s.Change>entry.Stake,"Only drag events add prize money during club progression");
    Console.WriteLine($"{progress.Rivals[i].Name,-18}  {s.ET,6:F2} v {s.TheirTime,6:F2}  {s.Result}");
    CheckThat(s.Won, "reachable club "+i);
    GarageStore.Validate(progress);
}
CheckThat(progress.Invitational && progress.ClubWins==3 && Play(progress,progress.Enter(12)).Won && progress.Cups==1,"cup");
Play(progress,progress.Enter(1));
CheckThat(progress.Rivals[1].Trust && progress.Rivals[1].Upgrades>0 && progress.Ads.Any(a=>a.Owner==1),"rival trades");
var wager=progress.Enter(1,false,true);
CheckThat(progress.Blocked(wager)=="" && !Play(progress,wager,false).Won && progress.Cars.Count==1 && progress.Active==spare,"lost title");
GarageStore.Validate(progress);
Console.WriteLine($"{checks} checks passed");
