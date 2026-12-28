using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    readonly record struct Tip(string Id,string Place,string Title,string Body);
    Tip? _tip;
    bool _tutorials,_releaseLaunch;
    string TutorialFile=>_qa?"user://test/tutorials.cfg":"user://tutorials.cfg";

    void InitTutorials()
    {
        // Ordinary automated tours drive the underlying UI. The tutorial tour
        // starts clean, even if the player has turned off tips on this machine.
        if(_qa){_tutorials=_args.Contains("--tutorials");return;}
        using var config=new ConfigFile();
        _tutorials=config.Load(TutorialFile)!=Error.Ok || config.GetValue("guide","enabled",true).AsBool();
    }

    void SetTutorials(bool enabled)
    {
        _tutorials=enabled;
        using var config=new ConfigFile();
        config.SetValue("guide","enabled",enabled);
        if(config.Save(TutorialFile)!=Error.Ok)Tell("Couldn’t save your tutorial setting. It still applies until you quit.",7);
    }

    void ReplayTips()
    {
        _game.SeenTips.Clear();
        SetTutorials(true);
        Save();
        Tell("Tips will appear again as you play.");
    }

    void CheckTutorial()
    {
        if(!_tutorials || _tip!=null || _dialog!=null || _busy!=0 || _lesson!=null)return;
        if(CurrentTip() is not {} tip || _game.SeenTips.Contains(tip.Id))return;
        ShowTip(tip);
    }
    void ShowTip(Tip tip)
    {
        _tip=tip;
        _pressed="";_dragging=false;_focus=tip.Id=="clutch-lesson"?"Start lesson":"Got it";
        if(_pad)_keyboard=true;
        if(_screen==Page.Run)Input.MouseMode=Input.MouseModeEnum.Visible;
    }

    void DismissTip(bool disable)
    {
        if(_tip is not {} tip)return;
        _game.SeenTips.Add(tip.Id);
        _tip=null;
        _focus="";
        ResetBindings();
        if(_screen==Page.Run) {
            Input.MouseMode=Input.MouseModeEnum.Hidden;
            _releaseLaunch=true;
        }
        if(disable)SetTutorials(false);
        Save();
    }

    Tip? CurrentTip()
    {
        if(_radioOpen)return new("radio","AM radio","Pick a station",
            "Pick a preset and adjust the volume. You can keep the radio on in the garage and switch it off during races.");
        return _screen switch {
            Page.Showroom=>new("showroom","Showroom","Take a look around",
                "Try the hood, door or cabin. Choose All cars to see the collection. Nothing you do here changes your garage."),
            Page.CarIndex=>new("index","Showroom","Pick a car to inspect",
                "Choose a model to see it up close. Use the arrows in the showroom to compare it with the next car."),
            Page.Ledger when _game.Active==null=>new("first-car","Bellflower Ledger","Find your first car",
                $"You’ve got {Money(_game.Cash)}. Pick a car you can afford, then choose “Call seller” to inspect it. Save a few bucks for parts."),
            Page.Ledger=>new("paper","Bellflower Ledger","Keep an eye out for parts",
                "Look under Speed Parts and check both pages. Circle an ad to keep it in the next edition while you shop around."),
            Page.Seller when _ad?.Part!=null=>new("used-part","Used parts","Check the fit first",
                "Check which car the part fits. Inspect it for wear, then make an offer. Anything you buy goes on your shelf."),
            Page.Seller when _ad?.Haggled==true=>new("price","Negotiation","That’s the final price",
                $"The seller wants {Money(_ad.Price)}. Buy it if the price is right, or choose Pass to keep looking."),
            Page.Seller=>new("seller","Seller’s garage","Look under the hood",
                "Choose Inspect for a free look. A $5 full test reveals hidden wear. Try Make an offer before you buy."),
            Page.Garage when _garage!.View==Viewpoint.Clock=>new("clock","Garage clock","Make plans for tonight",
                "The crowd meets at the Orbit at 7:30 PM. Skip ahead for a night run or sleep until morning for a fresh paper."),
            Page.Garage when _garage!.AtWall=>_wall switch {
                1=>new("service-wall","Service bay","Pick up a shift",
                    "Choose Work a shift to fit a part on a customer’s car. The shop supplies the parts and pays you when you finish."),
                2=>new("rack","Parts rack","See what’s on the shelf",
                    "Select Parts shelf to check your spares, or Racing clubs to see who you still need to beat."),
                _=>new("wall","Workbench","The shop is yours",
                    "Select an object to use it. Try the radio or check the classifieds. Use the buttons along the bottom to change walls.")
            },
            Page.Garage when _garage!.View==Viewpoint.Cabin=>new("cab","Garage","Get behind the wheel",
                "Look around the cabin, then choose Step back to return to the car. Use the Map to find a place to drive."),
            Page.Garage when _garage!.View!=Viewpoint.Outside=>new("detail","Garage","Take a closer look",
                "Choose Tools to check the parts on your car. Step back returns you to the garage controls."),
            Page.Garage when !Owned.Running=>new("stopped","Garage","Get it running again",
                "Open Tools and check the missing or failed part. Fit a spare from the shelf or find a replacement at the speed shop."),
            Page.Garage when CallCount>0=>new("phone","Garage","You’ve got a buyer",
                "Choose the buyer call at the top of the garage to see the offer. You can counter or turn it down without losing your ad."),
            Page.Garage=>new("garage","Home garage","Make it yours",
                "Use Tools to check the car or Tune to smooth out the idle. For a free practice run, open Map and pick Harbor Dragway."),
            Page.Fleet=>new("fleet","Garage","Choose your ride",
                "Browse your cars, then choose Use this car to switch keys. You can sell a spare now or place an ad and name your price."),
            Page.MyAds when _game.AdFor(_selling)?.Call!=null=>new("buyer","My classifieds","Hear the buyer out",
                "Compare the offer with your asking price. Accept it, ask for more or decline and wait for another call."),
            Page.MyAds=>new("ads","My classifieds","Set your asking price",
                "Pick a spare car or shelf part and adjust the price. Place the ad, then check for calls the next morning."),
            Page.Market when _source==Source.Yard=>new("yard","Salvage yard","Hunt for a bargain",
                "Inspect a project car or used part at the counter. Choose Walk the yard to open hoods and pull parts from six donor cars yourself."),
            Page.Market when _source==Source.Swap=>new("swap","Swap meet","Shop the weekend stalls",
                "Select a part and check the fit. Choose Inspect to look it over and make an offer before the stalls close."),
            Page.Market=>new("trunk","Drive-in","See what’s for sale",
                "Choose a part and inspect it. Compare its condition with what’s already on your car before making an offer."),
            Page.Bench when !Owned.Fitted.ContainsKey(_slot)=>new("missing","Tools","Fill that empty spot",
                "Check the shelf for a matching part. If you don’t have one, open the speed shop and buy a replacement."),
            Page.Bench=>new("bench","Tools","Start with a test",
                "Pick a part and choose Test to check its condition. If it’s worn out, rebuild it or fit a replacement from your shelf."),
            Page.Store=>new("parts","Speed shop","Buy the right parts",
                "Choose a section and compare parts. Buy and fit starts the job now. To shelf saves the part for later."),
            Page.PreviewPart=>new("inspect","Parts bench","Look it over",
                "Rotate the part to see it from every side. Compare its specs with your setup before you decide what to fit."),
            Page.Work when _shift!=null=>null,
            Page.Work=>new("work","Shop manual","One bolt at a time",
                "Select the marked fastener or use the action button. Follow each step until the job is done. Cancel job puts everything back."),
            Page.Tune=>new("tune","Tune-up","Listen to the idle",
                "Adjust the mixture one step at a time. Look for steady vacuum and listen for a smoother idle. Choose Save tune to keep your changes."),
            Page.Paint when _repairMode=>new("body-repairs","Body repairs","Inspect the damage",
                "Select a panel to see its repair cost and time. Preview the repair for free. Use Tools to check the parts behind the panel."),
            Page.Paint=>new("paint","Paint booth","Try a new finish",
                "Choose a section and a color, then turn the car to check the result. You only pay when you choose Apply changes."),
            Page.City when _game.Cash<5=>new("cash","Around town","Running on fumes?",
                "Choose Work to fit a part for a customer. The shop supplies the parts. You can also run free practice at any course."),
            Page.City=>new("map","Around town","Find your first run",
                "Try the quarter mile at Harbor Dragway. For a race, head to the Orbit Drive-In. Drivers meet there at 7:30 PM."),
            Page.Orbit when _bargain=>new("counter","Orbit Drive-In","Set your terms",
                "Choose a course and adjust the bet. Make the offer to hear the driver’s answer. You can still walk away."),
            Page.Orbit when _game.Driver(_rival).BoughtFromPlayer=>new("reunion","Orbit Drive-In","Recognize that car?",
                "That driver bought your old ride. Look under the hood to see what’s changed before you settle on a bet."),
            Page.Orbit=>new("orbit","Orbit Drive-In","Size up the competition",
                "A driver pulls up beside you. Look under the hood, change the bet or pass. Choose See lineup to pick a specific driver."),
            Page.RivalCar=>new("rival","Orbit Drive-In","Know what you’re up against",
                "Check the parts from three angles. Choose Ask for a rev to hear the engine. Going back keeps your deal."),
            Page.Offer=>new("offer","Drive-in offer","Check the intake",
                "Inspect the intake before buying. A four-barrel intake needs a matching carburetor, so budget for both."),
            Page.Board=>new("course","Course board","Try a practice run",
                "Practice in the current light for free. A time trial takes 15 minutes and records your run. Night starts are available right away."),
            Page.Entry when !Owned.Auto&&Options.Shifts==ShiftMode.Clutch&&!_event.Pink&&!_event.Bracket=>LessonTip(),
            Page.Entry when _event.Pink=>new("pink","Pink slips","Your keys are on the line",
                "Lose this race and the other driver keeps your car and its fitted parts. Back out now if you’d rather race for cash."),
            Page.Entry when _event.Bracket=>new("bracket","Bracket race","Set your dial-in",
                "Pick a time you can repeat. The slower car leaves first. Watch your own light and avoid going quicker than your dial."),
            Page.Entry when _event.Free=>new("practice","Free practice","Set up for the start",
                "Choose Clutch lesson for a guided launch and shift, or Go to the start for a full run. Neither costs money or wears out your car."),
            Page.Entry=>new("entry","Race entry","Check the stakes",
                "Review what you risk and what you can win. Pick your camera and shifting mode, then choose Go to the start."),
            Page.Run when _race is {Preparing:true}=>new("burnout","Harbor Dragway","Warm up the rear tires",
                "Hold "+(_pad?"RT":"W")+" to spin the tires. Lift in the green band. Too much heat costs grip and wears out the tires. Once you reach the line, give it gas again and leave on green."),
            Page.Run when _race is {IsStaged:false}=>LaunchTip(),
            Page.Pause=>new("pause","Paused","Take a breather",
                "Choose Driving controls for a reminder or Resume to get back on the road. Check the stakes before withdrawing."),
            Page.Finish when !_event.Free && _lastSlip?.CarId==Owned.Id && Owned.Panels.Count>0=>new("impact","Time slip","Check the car after a hit",
                "Open Body repairs in the garage to inspect the damage. If the car took a hard hit, use Tools to check for damaged parts too."),
            Page.Finish when _lastSlip is {Valid:false}=>new("foul","Time slip","See what went wrong",
                "Check the result and the shop notes. If the car needs repairs, head to the garage. Try free practice before the next race."),
            Page.Finish when _lastSlip?.Kind==RaceKind.Practice=>new("practice-finish","Time slip","Beat your own time",
                "Check your elapsed time and speed. Run again to try a different launch, or go back to the garage to tune the car."),
            Page.Finish=>new("result","Time slip","Read your slip",
                "Compare elapsed time and finish speed. Open the logbook to see what changed between runs."),
            Page.Book=>new("book","Logbook","Find the faster setup",
                "Browse your recorded runs. Compare times on the same course and check which parts and tune you used."),
            _=>null
        };
    }

    Tip LaunchTip()
    {
        if(!Options.LaunchAssist)
            return new("timed-launch","Start line","Time your launch",
                !Owned.Auto&&Options.Shifts==ShiftMode.Clutch
                    ?"Hold the clutch (Shift or X) and give it gas. Release the clutch on your green. Hold it again for each shift."
                    :"Hold Space or the A button and give it gas with W or RT. Release Space or A on your green. An early start loses the race.");
        if(!Owned.Auto&&Options.Shifts!=ShiftMode.Assisted)
            return new(Options.Shifts==ShiftMode.Clutch?"clutch":"shift","Start line","Watch the tach",
                Options.Shifts==ShiftMode.Clutch
                    ?"Hold W or RT to launch. Hold Shift or X while you change gears with E and Q or the bumpers."
                    :"Hold W or RT to launch. Shift up with E or the right bumper and down with Q or the left bumper.");
        return new("launch","Start line","Wait for green",
            "Hold W or the right trigger through the countdown. You’ll launch on green. Steer with A and D or the left stick.");
    }

    void DrawTutorial(Tip tip)
    {
        ResetBindings(false);
        Fill(Full,new Color(.015f,.021f,.023f,.72f));
        var green=ColorOf("153d38");
        Fill(R(408,246,784,408),ColorOf("f4e5c8"),10,24);
        Fill(R(408,246,784,76),green,9);
        Fill(R(408,304,784,18),green);
        RuleAt(408,321,784,Amber,4);
        // A shop sign with a small chequered flag at the leading edge.
        for(int y=0;y<4;y++)for(int x=0;x<5;x++)
            if((x+y)%2==0)Fill(R(448+x*8,268+y*8,8,8),Cream);
        Text("Bellflower",504,257,37,Cream,Script);
        Text("SPEED SHOP",667,275,20,Gold,Bold);
        Right(Cap(tip.Place),808,272,340,22,Cream,Bold);
        Text(tip.Title,451,342,49,Ink,Bold,698);
        Paragraph(tip.Body,453,416,694,28,Ink,Body,3,1.25);
        RuleAt(452,536,696,Opacity(Rule,.31));
        if(tip.Id=="clutch-lesson") {
            Button(R(452,558,258,61),"Maybe later",()=>DismissTip(false),Key.Escape,size:25);
            Button(R(834,558,314,61),"Start lesson",AcceptLesson,Key.Enter,true,size:26);
            _escape=()=>DismissTip(false);
            return;
        }
        Button(R(452,558,314,61),"I know what to do",()=>DismissTip(true),size:25);
        Button(R(890,558,258,61),"Got it",()=>DismissTip(false),Key.Enter,true,size:26);
        _escape=()=>DismissTip(false);
        Centered("Turn off tutorials",452,623,314,18,Rule,Medium);
        Centered("Keep showing tips",890,623,258,18,Rule,Medium);
    }
}
