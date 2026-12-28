using Godot;
using static System.Math;
namespace Bellflower;

public partial class Main
{
    bool _compareRival;
    int _bookIndex;
    Page _bookFrom;
    void Book()
    {
        if(_game.Slips.Count==0){Tell("Run a time trial or a race to file your first slip.");return;}
        _bookFrom=_screen;
        _bookIndex=0;
        _compareRival=false;
        SetPage(Page.Book);
    }
    void CloseBook()
    {
        if(_bookFrom==Page.City)City();
        else if(_bookFrom==Page.Finish)SetPage(Page.Finish);
        else Home();
    }
    void Again()
    {
        var e=_event;
        if(e.Solo) {
            _event=_game.Solo(e.Route,e.Free);
            _entryReturn=Page.Board;
        } else {
            if(_entryReturn==Page.Orbit){Approach(e.Opponent,e.Route,e.Stake);return;}
            bool progress=e.Ladder&&e.Opponent<12&&_game.Standings[e.Opponent/4]==e.Opponent%4;
            _event=e.Kind==RaceKind.Burnout?_game.Burnout(e.Opponent):_game.Enter(e.Opponent,progress,false,e.Route);
            _rival=e.Opponent;
            _entryReturn=Page.Board;
        }
        string check=_game.Blocked(_event);
        if(check!=""){Tell(check);return;}
        MeetAt(Page.Entry,_event.Solo?Owned:_game.Driver(_event.Opponent).Car);
    }
    void FlagStamp(double x,double y,int sign)
    {
        DrawLine(P(x,y+27),P(x+sign*13,y-16),Ink,2.6f,true);
        for(int i=0;i<6;i++)for(int j=0;j<4;j++) {
            if((i+j)%2!=0)continue;
            Vector2 Pt(double f,double h)=>P(x+sign*(13+f*5.4-h*1.72),y-16+Sin(f*.98)*2.28+h*5.6+f*1.737);
            DrawColoredPolygon([Pt(i,j),Pt(i+1,j),Pt(i+1,j+1),Pt(i,j+1)],Ink);
        }
    }
    void SlipHeader(Slip slip,double x)
    {
        var name=Cap(Course.Get(slip.Route).Name);
        Centered(name,x+38,264,285,43,Ink,Callout);
        FlagStamp(x+38,284,-1);FlagStamp(x+322,284,1);
        RuleAt(x-4,317,367,Rule,3);RuleAt(x-4,322,367,Ink);
    }
    static string ClockReading(double value)=>value>0?value.ToString("0.000"):"—";
    void Card(Slip slip,string who,bool rival=false,bool right=false)
    {
        int x=right?866:378;
        SlipHeader(slip,x);
        Centered(who,x-9,332,379,26,Ink,Bold);
        string name=rival?slip.TheirCar:slip.Title;
        Centered(name,x-11,369,382,23,Pen,Type);
        void Figure(int row,string label,string figure,string unit,bool small=false) {
            int y=400+row*53;
            Text(label,x-9,y+8,small?22:29,Ink,Bold,128);
            RuleAt(x+134,y+42,229,Opacity(Rule,.628),1.3);
            Right(figure,x+105,y-5,180,small?38:47,Pen,Hand);
            Text(unit,x+303,y+11,22,Pen,Medium,76);
        }
        double elapsed=rival?slip.TheirTime:slip.ET;
        double trap=rival?slip.TheirMph:slip.MPH;
        double reaction=rival?slip.TheirReaction:slip.Reaction;
        double dial=rival?slip.TheirDial:slip.Dial;
        Figure(0,"E.T.",ClockReading(elapsed),"sec");
        Figure(1,"SPEED",trap>0?Speed(trap).ToString("0.0"):"—",SpeedUnit);
        Figure(2,"REACTION",elapsed>0?reaction.ToString("0.000"):"—","sec",true);
        Figure(3,dial>0?"DIAL-IN":"60 FT",ClockReading(dial>0?dial:rival?slip.TheirSixty:slip.Sixty),"sec",true);
        double half=rival?slip.TheirEighth:slip.Eighth;
        string note=dial>0&&elapsed>0?elapsed<dial?"Under by "+(dial-elapsed).ToString("0.000")+" sec":"Over by "+(elapsed-dial).ToString("0.000")+" sec":
            half>0?"⅛ mi     "+half.ToString("0.000")+" sec":slip.Light.ToString();
        if(slip.Kind==RaceKind.Burnout)note="Burnout  /  "+Drive.Tread(rival?slip.TheirBurnoutHeat:slip.BurnoutHeat);
        Centered(note,x-9,622,385,27,Pen,Hand);
        Centered(rival?slip.Date:slip.Horsepower+" hp     /     "+slip.Light+"     /     "+slip.Date,x-11,664,383,17,Rule,Type);
    }
    void SetupNotes(Slip slip)
    {
        const int x=865;
        SlipHeader(slip,x);
        Centered("SHOP NOTES",x,333,360,26,Ink,Bold);
        Paragraph(slip.Build.Replace("   /   ","  •  "),x-4,383,371,28,Pen,Hand,3,1.06);
        RuleAt(x-7,479,375,Rule);
        Text("TUNE",x-5,488,21,Ink,Bold);
        var tune=slip.Tune.Split("   /   ");
        for(int i=0;i<tune.Length;i++)Text(tune[i],x-5+(i%2)*190,520+38*(i/2),27,Pen,Hand,184);
        RuleAt(x-7,605,375,Rule);
        Text("WHEELSPIN",x-5,619,21,Ink,Bold);
        Right(slip.Spin.ToString("0.0")+" sec",x+123,610,232,33,Pen,Hand);
        Text("0 TO 60 MPH",x-5,653,21,Ink,Bold);
        Right(ClockReading(slip.SixtyMph)+" sec",x+123,647,232,33,Pen,Hand);
    }
    void DrawResults()
    {
        bool book=_screen==Page.Book;
        if(book&&_game.Slips.Count==0)return;
        var run=book?_game.Slips[_bookIndex]:_lastSlip!;
        var older=_game.Slips.Skip(_game.Slips.IndexOf(run)+1).FirstOrDefault(s=>s.Route==run.Route&&s.Valid&&s.CarId==run.CarId);
        bool versus=_compareRival&&run.Rival!="";
        bool compare=!versus&&older!=null;
        Photo("Slips",Full);
        // Day and sunset runs use the same clipboard. Cover the floodlights in
        // the photograph with the logbook header outside the night session.
        if((book?_game.CurrentLight:run.Light)!=Light.Night) {
            Fill(R(0,0,1600,126),Coal);
            RuleAt(0,125,1600,Amber,3);
        }
        string result=book?"Time slips":run.Result;
        string money=run.Change!=0?Change(run.Change)+"     /     ":"";
        string detail=book?run.Result+"    /    "+run.Date:money+(run.News!=""?run.News:run.Date);
        Plaque(result,detail,26,22,Min(836,Max(Max(245,Width(result,32,Bold)),Width(detail,22,Medium))+54),run.Valid&&run.Won?Teal:Amber);
        CashTag(false);
        if(book) {
            void Move(int n) {_bookIndex=Wrap(_bookIndex+n,_game.Slips.Count);_compareRival=false;}
            Fill(R(1158,24,268,51),Panel,5);
            ArrowButtons(1164,30,_game.Slips.Count,_bookIndex,Move,253);
            if(_game.Slips.Count==1)Centered("1 slip",1164,35,253,22,Cream,Medium);
        }
        if(compare)Card(older!,"PREVIOUS RUN");
        else Card(run,book?"YOUR RUN":run.Kind==RaceKind.Practice?"PRACTICE":"YOUR RUN");
        if(versus)Card(run,Cap(run.Rival),true,true);
        else if(compare)Card(run,book?"SELECTED RUN":"THIS RUN",false,true);
        else SetupNotes(run);
        string note=run.Notes;
        if(compare&&run.Valid) {
            double dt=run.ET-older!.ET;
            double ds=Speed(run.MPH-older.MPH);
            note=Abs(dt)<.0005?"Same elapsed time":Abs(dt).ToString("0.000")+" sec "+(dt<0?"quicker":"slower");
            note+="    /    "+(ds>=0?"+":"−")+Abs(ds).ToString("0.0")+" "+SpeedUnit;
        }
        Centered(note,323,724,972,35,Pen,Hand);
        Centered(compare?run.Build+"     /     "+run.Tune:run.Tune,308,776,998,22,Rule,Medium);
        if(book)BackButton(CloseBook);
        else {
            Cmd(25,825,181,"Garage",Key.G,Home);
            _escape=Home;
        }
        if(run.Rival!="")
            Cmd(219,825,247,versus?(older!=null?"Compare runs":"Shop notes"):"Compare rival",Key.C,()=>_compareRival=!_compareRival);
        if(!book&&_game.Slips.Count>0)Cmd(480,825,172,"Logbook",Key.L,Book);
        if(!book&&!Owned.Auto)Cmd(665,825,197,"Clutch lesson",Key.K,OfferClutchLesson,size:20);
        Cmd(875,825,134,"Map",Key.M,City);
        Cmd(1023,825,192,"Drive-in",Key.O,Orbit);
        if(book)Cmd(1229,825,345,"Garage",Key.G,Home,true);
        else if(!Owned.Running)Cmd(1229,825,345,"Check the car",Key.E,Home,true);
        else if(_event.Pink)Cmd(1229,825,345,"Your cars",Key.E,Fleet,true);
        else Cmd(1229,825,345,_event.Solo?"Run again":"Rematch",Key.E,Again,true);
    }
}
