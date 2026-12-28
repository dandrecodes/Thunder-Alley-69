using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    void DrawTitle()
    {
        Fade(R(0,0,852,900),true,.94,0);
        Fade(R(0,634,1600,266),false,0,.68);
        void Mark(float x,float y,Color c,Color second)
        {
            Text("Thunder",x+55,y+100,148,c,Script,478);
            Text("Alley",x+151,y+220,157,second,Script,308);
            Text("’69",x+449,y+252,99,c,Callout,136);
            for(int i=0;i<3;i++) {
                DrawColoredPolygon([P(x+74,y+313+i*10),P(x+161-i*6,y+309+i*10),P(x+157-i*6,y+317+i*10)],second);
            }
        }
        Text("B E L L F L O W E R     /     C A L I F O R N I A",78,80,19,Cream,Bold,460);
        RuleAt(78,115,36,Amber,3);
        Mark(4,7,Dark,Dark);Mark(2,4,ColorOf("7b3821"),ColorOf("963522"));Mark(0,0,Cream,Amber);
        bool loaded=_game.Opened&&!_loadFailed;
        var first=loaded?(_game.Active==null?"Continue in the Ledger":"Continue in the garage"):_loadFailed?"New career":"Open the classifieds";
        Button(R(80,483,366,64),first,Begin,Key.Enter,true,size:27);
        if(loaded)Text($"{_game.ShortDate}  {_game.Time}     {Money(_game.Cash)}",83,556,19,Faint,Type,385);
        else Text("$725   /   SATURDAY, JULY 12",83,558,20,Faint,Type,404);
        void Menu(string title,Key key,int i,Action callback) {
            var r=R(78,602+i*46,354,44);
            var over=Hit(r,title,callback,key);
            Text(title,84,r.Position.Y+6,24,over?Amber:Cream,Medium,265);
            if(!_pad)Right(ShortKey(key),310,r.Position.Y+8,101,20,over?Amber:Faint,Bold);
            if(over)Bar(72,r.Position.Y+10,24,Amber,4);
        }
        Menu("Car showroom",Key.V,0,()=>OpenShowroom());
        Menu("Driver’s handbook",Key.H,1,()=>OpenSettings(true));
        Menu("Settings",Key.O,2,()=>OpenSettings());
        Menu("Radio",Key.F2,3,ToggleRadio);
        if(loaded) Menu("New career",Key.N,4,NewCareer);
        void Quit()=>GetTree().Quit();
        Menu("Quit",Key.Q,loaded?5:4,Quit);
        _escape=()=>Confirm("Leave Bellflower?","Your saved career stays on this computer.","Quit",Quit);
        var car=ShowCar;
        Right($"{car.Model.Title}    /    {car.Engine.Short}",822,806,710,25,Cream,Medium);
        Right(loaded&&_game.Active!=null?car.Plate:"BELLFLOWER LEDGER    •    FOR SALE",822,842,710,17,Amber,Bold);
    }
    void DrawOptions()
    {
        Fill(Full,Opacity(Dark,.938));
        HeadingAt("Thunder Alley ’69","Settings",232,30);
        string Toggle(bool b)=>b?"On":"Off";
        void Row(int i,string name,string value,string note,Action<int> change) {
            var y=130+i*52;
            RuleAt(234,y,1132);
            Text(name,236,y+10,26,Cream,Bold,279);
            Text(note,522,y+14,20,Faint,Body,484);
            Button(R(1030,y+4,48,44),"‹",()=>change(-1),id:name+" down",size:31);
            Button(R(1086,y+4,222,44),value,()=>change(1),active:true,id:name);
            Button(R(1316,y+4,48,44),"›",()=>change(1),id:name+" up",size:31);
        }
        Row(0,"Launch assist",Toggle(Options.LaunchAssist),Options.LaunchAssist?"Hold the throttle to leave on green.":"Hold Space or A. Release on your green.",_=>Options.LaunchAssist=!Options.LaunchAssist);
        Row(1,"Shifting",Options.Shifts switch {ShiftMode.Clutch=>"Manual + clutch",ShiftMode.Manual=>"Manual",_=>"Assisted"},
            "Automatics always shift themselves.",n=>Options.Shifts=(ShiftMode)Wrap((int)Options.Shifts+n,3));
        Row(2,"Starting camera",Options.Cockpit?"Cockpit":"Chase","Press C during a run to switch views.",_=>Options.Cockpit=!Options.Cockpit);
        Row(3,"Speed and distance",Options.Metric?"km/h and km":"mph and mi","Cockpit instruments stay in miles per hour.",_=>Options.Metric=!Options.Metric);
        Row(4,"Driving hints",Toggle(Options.Hints),"Show launch, corner speed and slide recovery tips.",_=>Options.Hints=!Options.Hints);
        Row(5,"Camera movement",Toggle(Options.Shakes),"Follow the car’s suspension and acceleration.",_=>Options.Shakes=!Options.Shakes);
        Row(6,"Effects volume",Options.Volume+"%","Adjust engines, weather and sound effects.",n=>{
            Options.Volume=Math.Clamp(Options.Volume+5*n,0,100);ApplyOptions();});
        Row(7,"Detail",new[]{"Low","High","Ultra"}[Options.Quality],"Updates lighting and antialiasing on the next scene.",n=>{
            Options.Quality=Wrap(Options.Quality+n,3); ApplyOptions();
            if(_garage!=null&&_returnPage!=Page.Pause) {
                CloseShop();Workshop(ShowCar);
            }
        });
        Row(8,"Full screen",Toggle(Options.Fullscreen),"Press F11 to toggle full screen.",_=>Fullscreen());
        Row(9,"Weather",Options.Weather switch {1=>"Clear",2=>"Showers",_=>"Auto"},
            "Changes next scene. Tire grip stays the same.",n=>{
                Options.Weather=Wrap(Options.Weather+n,3);
                if(_garage!=null&&_returnPage!=Page.Pause) {CloseShop();Workshop(ShowCar);}
            });
        Row(10,"Adaptive resolution",Toggle(Options.AdaptiveResolution),
            "Adjust 3D resolution to target 60 fps.",_=>{
                Options.AdaptiveResolution=!Options.AdaptiveResolution;
                ApplyOptions();
            });
        Row(11,"Tutorials",Toggle(_tutorials),"Show a tip the first time you try something.",_=>SetTutorials(!_tutorials));
        Row(12,"Travel cinematics",Toggle(Options.TravelCinematics),"Watch your car pass by. Press Space to skip.",_=>Options.TravelCinematics=!Options.TravelCinematics);
        Button(R(926,815,202,55),"Replay tips",ReplayTips,Key.T,size:21);
        Button(R(1144,815,218,55),"Done",CloseSettings,Key.Enter,true);
        Button(R(690,815,220,55),"Radio",ToggleRadio,Key.F2);
        BackButton(CloseSettings,"Back",234,815);
    }
    int _chapter;
    static readonly (string Name,string Sub,(string Key,string Text)[] Tips)[] Chapters=[
        ("Getting started","Bellflower, California   •   July 1969",[
            ("The Ledger","You have $725. Select an ad and call the seller. Check the car and test it before you make an offer."),
            ("First build","The ’55 runs rough. Check the plugs and adjust the idle mixture and timing. A four-barrel carb needs a matching intake."),
            ("Your first run","Practice free at Harbor Dragway or meet a driver at the Orbit. Races start after dark and take 15 minutes. You can also choose sunset."),
            ("The summer cup","Beat four drivers in a club to win it. Win two clubs and race Vince in the Summer Invitational. You can keep playing after the cup."),
            ("Time and money","Press Y in the garage to skip ahead or sleep until 8 AM. Short on cash? Press W on the map or in the Ledger to fit a part for a customer.")]),
        ("In the garage","Mouse, keyboard and controller",[
            ("Look around","Drag to orbit or use the right stick. Scroll to zoom. After a race, press W to wash off road dirt. A wash takes 30 minutes."),
            ("Walk to the bench","Press V and switch walls with A or D. Select the phone to check offers or the time slip to see your best quarter-mile run."),
            ("Tools","Press B for parts or T to tune. Select an assembly and a part. Click each fastener or press E. Esc cancels an unfinished job."),
            ("Controller","Use the D-pad to move and A to select. B goes back. Use the bumpers to turn pages. Press View for the map."),
            ("Keyboard","Use Tab or the arrow keys, then Enter. N opens the paper. M opens the map. G takes you home from the map. Esc goes back.")]),
        ("At the line","The tree counts down five amber lights",[
            ("Accelerate and brake","Use W and S, the arrow keys, or the right and left triggers. Steer with A and D, the arrow keys, or the left stick."),
            ("Launch","With launch assist on, hold the throttle to leave on green. To time it yourself, hold Space or A with the throttle and release on your green."),
            ("Shifting","Press K at race entry for a free clutch lesson. Shift up with E or down with Q. In clutch mode hold Shift or X during each change."),
            ("Bracket rules","Set your dial to a time you can repeat. The slower dial leaves first. Run quicker than your dial and you risk losing the race."),
            ("View and pause","Use C or Y to change cameras. Press Esc or Start to pause. Drive through the finish line.")]),
        ("Cornering","Try a few turns in free practice. Press H while driving to switch hints on or off.",[
            ("Turn in","Brake before the bend. Tap A or D for small corrections, or move the left stick partway. Keep a little gas on through the turn."),
            ("Understeer","If the nose runs wide, ease off the gas and steer a little less. Give the front tires a chance to grip."),
            ("Oversteer","If the rear slides left, ease off the gas and steer left. If it slides right, steer right. Straighten the wheel as the rear settles."),
            ("Corner exit","Add power as you straighten up. Too much gas while turning can break the rear tires loose."),
            ("Setup","Try wide oval tires for more grip in bends. Lowering springs and a heavy anti-roll bar reduce lean. Save drag slicks for the strip.")]),
        ("After a crash","Practice damage clears when you leave. Racing damage stays with the car.",[
            ("What took the hit?","A brush can scrape the paint. A harder hit can bend a panel and damage the parts behind it. Left and right are from the driver’s seat."),
            ("Front and rear","Watch the temperature gauge after a front hit. Check the radiator. After a rear hit, check the exhaust and axle."),
            ("Corners and doors","A hard corner hit can dim a lamp or make a tire rub. Check the wheels and suspension. A door hit alone damages the bodywork."),
            ("Inspect the body","Press X in the garage. Select a panel to see the cost and time. Press Space to compare the damage with a free repair preview."),
            ("Pay for repairs","Choose Repair panel or Repair all. Use Tools to fix mechanical parts separately. Dents lower the resale value.")]),
        ("Keep it running","Each individual part carries its history",[
            ("Inspection","A visual check finds external wear. A bench test also reveals hidden wear and gives you the remaining condition."),
            ("Heat and wear","Long runs, wheelspin, heat and missed shifts shorten part life. Service the car every 12 competition miles. A service doesn’t undo wear."),
            ("Repairs","Check very worn parts before you race. Damage can end a run. Rebuild a worn part or replace it. Some items, including tires, need replacements."),
            ("Tuning","Look for steady vacuum, listen to the idle and read the plugs. Excess ignition advance can cost power and damage the engine."),
            ("Pink slips","Some rivals will race for titles after two meetings. You must have a spare running car. You keep any loose parts on your shelf.")])
    ];
    void DrawHandbook()
    {
        Fill(Full,Opacity(Dark,.938));
        HeadingAt($"Driver’s handbook    /    {Pad(_chapter+1)}    of    {Pad(Chapters.Length)}",Chapters[_chapter].Name,190,57);
        Text(Chapters[_chapter].Sub,192,154,23,Faint,Medium);
        int i=0;
        foreach(var (key,description) in Chapters[_chapter].Tips) {
            double y=231+114*i++;
            RuleAt(192,y,1204);
            Text(key,194,y+22,29,Gold,Bold,287);
            Paragraph(description,502,y+19,868,23,Cream,Body,3);
        }
        void Move(int n){_chapter=Wrap(_chapter+n,Chapters.Length);}
        ArrowButtons(1183,87,Chapters.Length,_chapter,Move,211);
        BackButton(CloseSettings,"Back",190,813);
        Button(R(1140,809,255,53),_chapter==Chapters.Length-1?"Done":"Next chapter",()=>{if(_chapter==Chapters.Length-1)CloseSettings();else Move(1);},Key.Enter,true);
    }
}
