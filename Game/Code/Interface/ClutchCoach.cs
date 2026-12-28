using Godot;
using static Bellflower.Shop;
using Outcome = Bellflower.ClutchLesson.Outcome;

namespace Bellflower;

public partial class Main
{
    ClutchLesson? _lesson;
    Entry _beforeLesson=null!;
    Page _lessonFrom;

    void CycleShifts()
    {
        Options.Shifts=(ShiftMode)Wrap((int)Options.Shifts+1,3);
        Save();
    }

    Tip LessonTip()
    {
        var ride=Owned.Auto||!Owned.Running?"Borrow a four-speed Mustang":"Use your car";
        return new("clutch-lesson","Harbor Dragway","Practice with the clutch?",
            ride+" to launch and shift into second. We’ll pause at the shift point. No fees, wear or career time.");
    }
    void OfferClutchLesson()=>ShowTip(LessonTip());
    void AcceptLesson()
    {
        DismissTip(false);
        _lessonFrom=_screen;
        _beforeLesson=_event;
        BeginLesson(true);
    }

    void BeginLesson(bool guided)
    {
        if(_lesson!=null)LeaveRoad();
        _lesson=new ClutchLesson(_game,guided);
        _event=_lesson.Race.Event;
        Stream($"Cars/{_lesson.Race.Player.Car.ModelId}.glb");
        StartRun();
    }

    void ExitLesson()
    {
        LeaveRoad();
        _lesson=null;
        _event=_beforeLesson;
        if(_lessonFrom==Page.Finish)SetPage(Page.Finish);
        else if(_lessonFrom==Page.Board)CourseBoard(_where);
        else MeetAt(Page.Entry,_event.Solo?Owned:_game.Driver(_event.Opponent).Car);
    }

    void DrawLesson(ClutchLesson lesson)
    {
        var race=lesson.Race;
        var d=race.Player;
        string clutch=_pad?"X":"Shift",gas=_pad?"RT":"W",up=_pad?"RB":"E";
        string title,detail;
        int step;
        if(!race.IsStaged) {
            step=1;
            title=lesson.ClutchDown?$"Keep holding {clutch} and press {gas}":$"Hold {clutch} to press the clutch";
            detail=$"Hold {gas} for gas. Keep both down until your light turns green.";
        } else if(!d.Started) {
            step=2;
            title=race.Timer<0?$"Hold {clutch} and {gas}":$"Release {clutch} now";
            detail=race.Timer<0?$"Watch the lights. On green, release only {clutch}.":$"Keep {gas} down as you pull away.";
            Countdown(race);
        } else if(d.Gear>1) {
            step=4;
            title=lesson.ClutchDown?$"Release {clutch}":"Second gear";
            detail=$"Keep {gas} down as the clutch engages.";
        } else if(lesson.AtMark || d.Rpm>=d.BestShift-245) {
            step=3;
            title=lesson.ClutchDown?$"Hold {clutch} and tap {up}":$"Press and hold {clutch}";
            detail=lesson.WrongGear?$"That was downshift. Use {up} to shift up.":
                lesson.AtMark?$"Paused at the amber mark. Hold {clutch}, tap {up}, then release {clutch}.":
                $"Shift now. Hold {clutch}, tap {up}, then release {clutch}.";
        } else {
            step=3;
            title=lesson.ClutchDown?$"Release {clutch} to accelerate":$"Hold {gas} and watch the tach";
            detail=lesson.WrongGear?$"Use {up} to shift up. Wait for the amber mark.":
                $"At {d.BestShift:N0} rpm, hold {clutch}, tap {up}, then release {clutch}.";
        }
        if(_track!.Cabin)CockpitReadout(d);else ChaseGauges(d);
        Plaque("Harbor Dragway",lesson.Loaner?"Loaner   /   1965 Mustang":d.Car.Model.Title,25,21);
        string mode=lesson.Guided?"GUIDED":"REAL TIME";
        Fill(R(25,671,810,205),Panel,8,8);
        Bar(25,689,166,Amber,5);
        Text($"CLUTCH LESSON     /     {mode}     /     {step} OF 4",53,692,20,Gold,Bold,527);
        Right(_pad?"Start    Pause":"Esc    Pause",601,692,205,20,Faint,Medium);
        Text(title,51,724,39,Cream,Bold,760);
        Text(detail,53,783,24,Cream,Medium,755);
        for(int i=0;i<4;i++)RuleAt(54+i*190,844,181,i<step-1?Teal:i==step-1?Amber:Hairline,5);
    }

    void DrawLessonMenu(ClutchLesson lesson)
    {
        var d=lesson.Race.Player;
        var result=lesson.Result;
        bool paused=result==Outcome.Running,clean=result==Outcome.Clean;
        string clutch=_pad?"X":"Shift",up=_pad?"RB":"E",down=_pad?"LB":"Q";
        var (title,note)=result switch {
            Outcome.Clean=>("Clean shift into second",lesson.Guided?
                "Try it in real time. This time the car keeps moving through the amber mark.":
                $"You hit the mark at full speed. In a race, hold {clutch} and tap {down} to shift down as you slow."),
            Outcome.RedLight=>("You left early",$"Hold {clutch} through the amber lights. Release it when the green light comes on."),
            Outcome.Missed=>("Missed shift",$"Press {clutch} first. Keep it down while you tap {up}, then release {clutch}."),
            Outcome.Early=>("You shifted early",$"Let first gear pull a little longer. Aim for the amber mark at {d.BestShift:N0} rpm."),
            Outcome.Late=>("You held first too long",$"Shift near {d.BestShift:N0} rpm. Hold {clutch} and tap {up} before the needle reaches red."),
            Outcome.Stopped=>("Try another start","Hold the throttle as you release the clutch. Keep the car straight and shift into second."),
            _=>("Lesson paused","Resume where you left off, start again or return to your original event.")
        };
        Fill(Full,Opacity(Dark,.63));
        Fill(R(410,220,780,460),Coal,9,18);
        RuleAt(430,220,740,clean?Teal:Amber,5);
        Text("HARBOR DRAGWAY     /     CLUTCH LESSON",454,252,22,Gold,Bold,700);
        Text(title,452,288,45,Cream,Bold,692);
        Paragraph(note,454,357,687,26,Cream,Body,3);
        string reaction=d.Started&&!d.Red?$"{d.Reaction:F3} s":"—";
        string change=d.LastChange>0?$"{d.LastChange:N0} rpm":"—";
        Text($"Reaction   {reaction}       /       Shift   {change}       /       Target   {d.BestShift:N0} rpm",455,473,22,Faint,Medium,690);
        RuleAt(454,520,690);
        Button(R(454,547,331,57),paused?"Resume":clean?"Try in real time":"Try again",
            paused?ResumeRun:()=>BeginLesson(!clean&&lesson.Guided),Key.Enter,true);
        bool guide=paused||clean||!lesson.Guided;
        Button(R(801,547,343,57),guide?"Restart guided lesson":"Practice in real time",
            ()=>BeginLesson(guide),Key.R);
        string back=_lessonFrom switch { Page.Board=>"Back to Harbor Dragway",Page.Finish=>"Back to time slip",_=>"Back to race entry" };
        Button(R(454,615,690,45),back,ExitLesson,Key.Q,size:21);
        _escape=paused?ResumeRun:ExitLesson;
    }
}
