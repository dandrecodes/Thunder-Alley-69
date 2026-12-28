using Godot;
using static Bellflower.Shop;

namespace Bellflower;
public sealed partial class Garage
{
    public readonly Dictionary<string,Vector3> Objects=[];
    Node3D _calendar=null!,_cup=null!;
    Node3D _hour=null!,_minute=null!,_second=null!,_fan=null!,_blades=null!;
    public int DisplaySeconds { get; private set; }=Career.Wake*60;
    public void SyncTime(Career game)
    {
        DisplaySeconds=game.ClockSeconds;
        SyncWater(game.GarageWater);
        if(Period!=game.Period)SetPeriod(game.Period);
        SetHands();
    }
    void SetHands()
    {
        double seconds=DisplaySeconds;
        _hour.Rotation=V(0,0,-Math.Tau*(seconds%43200)/43200);
        _minute.Rotation=V(0,0,-Math.Tau*(seconds%3600)/3600);
        _second.Rotation=V(0,0,-Math.Tau*(seconds%60)/60);
    }
    void RunShop()
    {
        double elapsed=Godot.Time.GetTicksMsec()*.001;
        _fan.Rotation=V(-.088,.437*Math.Sin(.579*elapsed),0);
        _blades.Rotation=V(0,0,-Math.Tau*(elapsed*.609%1));
    }
    readonly List<Label3D> _standings=[];
    Label3D _record=null!,_driver=null!,_trap=null!,_clocked=null!;
    public string BestTime=>_record.Text;
    public static Slip? PersonalBest(Career game)=>game.Slips.Where(s=>s.CarId==game.ActiveId&&s.Valid&&s.ET>0&&s.Route==Route.Harbor)
        .MinBy(s=>s.ET);
    public void ShopHistory(Career game)
    {
        SyncTime(game);
        SetDate(game.Date,game.Cups);
        OnCart(game.Shelf);
        _balance.Text="$"+game.Cash;
        _bookDate.Text=game.Date.ToString("MMM dd yyyy",System.Globalization.CultureInfo.InvariantCulture).ToUpperInvariant();
        var best=PersonalBest(game);
        _driver.Text=game.Active?.Plate??"OPEN CLASS";
        _record.Text=best==null?"—.———":$"{best.ET:0.000}";
        _trap.Text=best==null?"TIME TRIAL":$"{best.MPH:0.0}  MPH";
        _clocked.Text=game.Jobs==0?"OPEN":"SHIFTS  "+game.Jobs;
        for(int i=0;i<_standings.Count;i++) {
            int score=game.Standings[i];
            _standings[i].Text=score==4?"CHAMP":$"{score} / 4";
            _standings[i].Modulate=ColorOf(i==1?score==4?"783219":"182f2b":score==4?"ffdc6e":"fff2d7");
        }
    }
    readonly List<(Guid Id,Hardware Model)> _onCart=[];
    public void OnCart(IReadOnlyList<Part> shelf)
    {
        // Put recent takeoffs at actual size on the open tool cart.
        var recent=shelf.Reverse().Where(p=>p.Slot is Slot.Carb or Slot.Intake or Slot.Ignition or Slot.Plugs
            or Slot.Cleaner or Slot.Clutch or Slot.Brakes or Slot.Diff or Slot.Axle or Slot.Pistons or Slot.Shocks)
            .Where(p=>p.Spec.Key!="blower"&&p.Spec.Fit is not ("6" or "8")).Take(2).ToArray();
        if(recent.Select(p=>p.Id).SequenceEqual(_onCart.Select(x=>x.Id))) {
            foreach(var part in _onCart)part.Model.RefreshWear();
            return;
        }
        foreach(var part in _onCart)part.Model.Pivot.Free();
        _onCart.Clear();
        for(int i=0;i<recent.Length;i++) {
            var p=recent[i];
            var piece=new Hardware(_shop,p.Spec,p);
            piece.Stand(V(-3.882,.944,i==0?.832:1.214),.409,Math.PI/2+.028*(i==0?1:-1));
            _onCart.Add((p.Id,piece));
        }
    }
    Label3D _month=null!,_dates=null!;
    MeshInstance3D _today=null!;
    DateTime _lastUpdate;

    public void SetDate(DateTime date,int cups)
    {
        _cup.Visible=cups>0;
        if(_lastUpdate==date)return;
        _lastUpdate=date;
        var start=new DateTime(date.Year,date.Month,1);
        int offset=(int)start.DayOfWeek;
        _month.Text=date.ToString("MMMM  yyyy").ToUpperInvariant();
        string text="";
        for(int i=0;i<offset+DateTime.DaysInMonth(date.Year,date.Month);i++) {
            if(i>0)text+=i%7==0?"\n":"  ";
            text+=i<offset?"   ":$"{i-offset+1:00}";
        }
        _dates.Text=text;
        int n=date.Day-1+offset;
        _today.Position=V(-.161+.053*(n%7),.053-.044*(n/7),.013);
    }
    Label3D _balance=null!,_bookDate=null!;
    void AccountBook(Node3D desk)
    {
        var paper=ColorMat("f1dfb9",.86f);
        var line=ColorMat("607a73",.82f);
        var cloth=ColorMat("20433e",.83f);
        var kraft=ColorMat("c09756",.89f);
        var open=Group(desk,"Cash book",V(-.019,.003,.184));
        open.Rotation=V(0,-.137,0);
        Box(open,cloth,default,V(.498,.006,.336));
        Box(open,cloth,V(0,.012,0),V(.022,.019,.329));
        for(int s=-1;s<=1;s+=2) {
            var page=V(.122*s,.012,0);
            Box(open,paper,page,V(.233,.019,.319));
            for(int i=0;i<10;i++)Box(open,line,page+V(0,.01,-.074+.023*i),V(.203,.0009,.0009));
            Box(open,_red,page+V(.049,.01,.029),V(.001,.001,.206));
        }
        Label3D Ink(string text,double x,double z,double size,string color="273e3f",string font="SpecialElite-Regular")
        {
            var label=Sign(open,text,V(x,.023,z),size,color,font,pixels:36);
            label.Rotation=V(-Math.PI/2,0,0);
            return label;
        }
        Ink("Bellflower",-.121,-.119,.042,"932414","Yellowtail-Regular");
        Ink("CASH  BOOK",.121,-.112,.03,"223e37","BarlowCondensed-Bold");
        _bookDate=Ink("JUL 12 1969",-.146,-.06,.017);
        Ink("Balance",.074,-.061,.016);
        _balance=Ink("$725",.199,-.061,.017,"932414");
        for(int i=0;i<3;i++) {
            var folder=Group(desk,"File",V(.663,.01+i*.021,.068));
            folder.Rotation=V(0,.285-.107*i,0);
            Box(folder,paper,default,V(.329,.018,.235));
            foreach(int side in new[]{-1,1})Box(folder,kraft,V(0,.0097*side,0),V(.34,.0019,.244));
            Box(folder,kraft,V((i-1)*.11,.009,-.128),V(.097,.002,.016));
            if(i==2)Sign(folder,"INVOICES",V(0,.012,.001),.024,"5f301d","SpecialElite-Regular").Rotation=V(-Math.PI/2,0,0);
        }
        var pencil=Group(open,"Pencil",V(-.094,.029,.047));
        pencil.Rotation=V(0,.651,0);
        Tube(pencil,_yellow,-X*.08f,X*.067f,.0048,6);
        Tube(pencil,_metal,X*.067f,X*.076f,.005,9);
        Tube(pencil,_red,X*.076f,X*.082f,.0049,9);
        Tube(pencil,kraft,-X*.08f,-X*.094f,.0048,6,true,.0008);
    }
    void Furnish()
    {
        var store=Scene(_shop,"World/ShopEquipment.glb");
        var props=Group(_shop,"Furnishings");
        var parts=Walk(store).OfType<Node3D>().ToDictionary(n=>n.Name.ToString(),n=>n);
        HashSet<string> used=[];
        Node3D Place(string model,Vector3 spot,double yaw=0,double scale=1)
        {
            var item=parts[model];
            if(!used.Add(model))item=props.Add((Node3D)item.Duplicate());
            item.Position=spot;item.Rotation=V(0,yaw,0);item.Scale=Vector3.One*(float)scale;
            return item;
        }
        void Point(string name,Vector3 at)=>Objects[name]=_shop.ToGlobal(at);
        var wall=Math.PI; var end=wall*.5;
        var cream=ColorMat("eee2bf",.59f); var indigo=ColorMat("24475c",.39f,.42f);
        var sea=ColorMat("41827c",.36f,.41f);
        var red=ColorMat("991f10",.39f,.18f);
        var old=Map("rusty_metal_02",1.7,"7e7f75");
        var shop=Group(props,"Tool wall");
        Place("PegTools",V(.234,2.367,4.253),wall);
        Place("Rotary",V(-1.643,.944,3.765),wall-.322,1.266);
        var tester=Place("Tester",V(-4.344,1.679,-1.307),end,1.186);
        Sign(tester,"TACH  •  DWELL",V(0,.197,.092),.022,"39281c",CalloutName);
        for(int k=0;k<8;k++)Sign(tester,(k*10).ToString(),V(-.129+.037*k,.273-.0049*Math.Pow(k-3.5,2),.091),.014,"562514");
        Place("DropLight",V(-4.329,1.746,-2.071),end);
        Tube(shop,_black,V(-4.336,2.169,-2.071),V(-4.53,2.211,-2.071),.014);
        Tube(shop,_black,V(-4.329,1.772,-2.071),V(-4.296,.385,-2.124),.009);
        Bulb(shop,V(-4.032,2.043,-2.077),"ffca7d",.315,1.956);
        var block=Group(shop,"Rebuild",V(-.413,0,-4.663));
        block.Rotation=V(0,.497,0);
        var carrier=Place("MotorStand",block.Position,block.Rotation.Y);
        var spare=Scene(block,"Cars/V8.glb");
        spare.Rotation=V(0,wall,0);
        spare.Position=V(0,.325,.128);
        foreach(var key in new[]{"Utilities","Deck","PistonHeads","CamDrive","Chain","CamPlate","Plugs","Leads","Blower","Ports1","Ports4","Ports6","Ports8","SingleBarrel","DualQuads","ThreeDeuces","FourBarrel","AirChrome","Ignition","Radiator","Fan","Headers","HeadersR","FuelLine"})
            spare.Named<Node3D>(key)?.Hide();
        foreach(var mesh in Walk(spare).OfType<MeshInstance3D>()) {
            for(int n=0;n<mesh.Mesh.GetSurfaceCount();n++) {
                var m=mesh.Mesh.SurfaceGetMaterial(n);
                if(m.ResourceName is "Block" or "Cover")mesh.SetSurfaceOverrideMaterial(n,indigo);
            }
        }
        Box(shop,sea,V(-4.473,1.766,1.925),V(.074,.617,.496));
        Sign(shop,"FULL",V(-4.429,1.883,1.925),.188,"fff2d0",CalloutName,end);
        Sign(shop,"SERVICE",V(-4.427,1.688,1.925),.143,"ffeeab",CalloutName,end);
        for(int s=-1;s<=1;s+=2) {
            var line=V(-4.431,1.757+s*.258,1.925);
            Tube(shop,cream,line-Z*.201f,line+Z*.201f,.009);
        }
        Spot(shop,V(-2.577,2.831,.318),V(-4.368,.848,-.097),"ffe8bd",1.188,4.98,58,true).ShadowCasterMask=1;
        Spot(shop,V(-.286,2.667,-3.198),V(-.458,1.26,-4.858),"ffeab6",1.627,4.58,61,true).ShadowCasterMask=1;
        var clock=Place("Clock",V(-1.958,2.028,4.219),wall,1.08);
        _hour=parts["ClockHour"];
        _minute=parts["ClockMinute"];
        _second=parts["ClockSecond"];
        // Keep the tips inside the numerals. Only the red hand reaches the ticks.
        _hour.Scale=V(.72,.94,1);
        _minute.Scale=V(.73,.75,1);
        SetHands();
        for(int i=1;i<13;i++) {
            double angle=i*Math.PI/6;
            Sign(clock,i.ToString(),V(.181*Math.Sin(angle),.3+.181*Math.Cos(angle),.073),.056,"322f2a");
        }
        Sign(clock,"WESTERN",V(0,.214,.075),.032,"98291b","BarlowCondensed-ExtraBoldItalic");
        Objects["Garage clock"]=clock.ToGlobal(V(0,.3,.094));
        Place("Cord",V(-2.43,1.786,4.309),wall);
        Place("AirReel",V(-3.047,1.95,4.311),wall);
        Place("Vise",V(.106,.941,3.592),wall-.366);
        Place("Rag",V(-1.216,.942,3.64),wall);
        Place("Bottle",V(-.519,.942,3.687),wall);
        Place("Bottle",V(-.642,.942,3.823),wall);
        Place("Drill",V(-2.16,.942,3.798),wall-.935);
        Place("FireBottle",V(4.359,.644,3.857),wall+.72);
        Place("Jack",V(1.472,0,3.546),wall-.429);
        var log=Place("Clipboard",V(-1.856,1.441,4.276),wall,1.142);
        Sign(log,"HARBOR",V(0,.303,.024),.047,"8a2015",CalloutName);
        _driver=Sign(log,"",V(0,.246,.026),.034,"3c2b20","SpecialElite-Regular");
        _record=Sign(log,"",V(0,.191,.027),.068,"322920",CalloutName);
        _trap=Sign(log,"",V(0,.128,.026),.034,"3c2b20");
        Sign(log,"1 / 4   M I L E",V(0,.069,.026),.023,"792613");
        // Clip the pen to the right edge of the sheet.
        Tube(log,indigo,V(.107,.134,.037),V(.107,.286,.037),.007);
        Tube(log,_metal,V(.107,.121,.037),V(.107,.137,.037),.004);
        Point("Time slips",V(-1.991,1.761,4.227));
        Point("Tools",V(-.59,2.206,4.241));
        Point("Radio",V(-.808,1.59,4.014));
        Point("Classifieds",V(-.914,1.014,3.788));
        Point("Paint",V(1.736,1.081,-5.601));
        Point("Find a car",V(-2.465,2.702,-5.981));
        Point("Call the drive-in",V(-1.64,1.042,3.692));
        Point("Work a shift",V(-3.716,1.268,-2.63));
        Point("Tune up",V(-4.254,1.865,-1.306));
        // Sheet of newsprint on the bench, with a folded corner and a grease pencil.
        var daily=Group(shop,"Ledger",V(-.889,1.002,3.751));
        daily.Rotation=V(-Math.PI*.5,.32,.011);
        Box(daily,cream,default,V(.361,.474,.017));
        Sign(daily,"Bellflower Ledger",V(0,.192,.011),.043,"35251a","UnifrakturCook-Bold");
        Sign(daily,"Classifieds",V(0,.145,.011),.028,"31241c","LibreBaskerville-Italic");
        var ink=new Scenery();
        for(int j=0;j<3;j++) for(int k=0;k<28;k++)
            ink.Panel(V((j-1)*.11,.111-k*.011,.011),X*(k%4==0?.076f:.097f),Up*(k%4==0?.006f:.0025f),ColorOf("726653"));
        ink.Build(daily);
        Tube(daily,_red,V(.126,.058,.018),V(.083,-.092,.018),.006,8);
        Tube(daily,_stud,V(.083,-.092,.018),V(.079,-.108,.018),.006,8,true,.23);
        // A date block, ads from the track and the local AM station.
        _calendar=Group(shop,"Calendar",V(-2.957,2.38,4.28));_calendar.Rotation=V(0,wall,-.044);
        Box(_calendar,cream,default,V(.469,.716,.021));
        Box(_calendar,red,V(0,.134,.012),V(.468,.069,.005));
        _month=Sign(_calendar,"",V(0,.136,.017),.058,"f6e5c7",CalloutName);
        _dates=Sign(_calendar,"",V(0,-.047,.022),.032,"281d16","SpecialElite-Regular");
        _dates.LineSpacing=10;
        _today=Tube(_calendar,ColorMat("d1552e"),default,Z*.001f,.025,15,false);
        var ad=ColorMat("cba787"); ad.AlbedoTexture=Load<Texture2D>("Illustrations/Autos/charger.png");
        ad.Transparency=BaseMaterial3D.TransparencyEnum.AlphaScissor;
        Quad(_calendar,ad,V(0,.247,.016),.392,.212);
        Box(_calendar,_black,V(0,.364,0),V(.476,.018,.027));
        Box(shop,_oak,V(-.544,1.439,4.159),V(1.87,.055,.336));
        var radio=Place("Radio",V(-.808,1.469,4.131),wall,.916);
        Sign(radio,"K B E L",V(.153,.159,.13),.03,"3f3025");
        Prop(shop,"oil_tin",V(-.327,1.468,4.135),.22,3.367);
        for(int i=0;i<4;i++) {
            double x=.237-.074*i;
            Tube(shop,i%2==1?_red:cream,V(x,1.473,4.114),V(x,1.609,4.114),.034);
            Tube(shop,_metal,V(x,1.607,4.114),V(x,1.616,4.114),.034);
        }
        _cup=Place("Trophy",V(-1.256,1.468,4.144),wall);
        // The closed end of the garage houses the bins and the compressor.
        var air=Place("Compressor",V(-4.034,0,-.433),end);
        Sign(air,"S U P E R   A I R",V(0,.327,.253),.057,"efe4b9",CalloutName);
        Place("Locker",V(-4.077,0,-2.788),end);
        var card=Place("Clipboard",V(-3.783,1.087,-2.615),end,.878);
        Sign(card,"TIME CARD",V(0,.314,.024),.043,"453122",CalloutName);
        for(int i=0;i<3;i++)Box(card,_black,V(-.034+.074*i,.166,.022),V(.002,.233,.001));
        _clocked=Sign(card,"OPEN",V(.001,.109,.026),.035,"9e251c",CalloutName);
        Sign(card,"SAT   8 AM     4 PM",V(.001,.246,.025),.021,"483624","SpecialElite-Regular");
        Place("Welder",V(-4.061,0,2.346),end+.144);
        Place("AirReel",V(-4.399,2.143,.075),end);
        Place("Cord",V(-4.389,2.275,-.619),end);
        Prop(shop,"cardboard_box_01",V(-4.027,1.897,-2.628),.334,1.33);
        Prop(shop,"small_oil_can_01",V(-4.083,1.897,-3.09),.225,1.24);
        Prop(shop,"metal_toolbox",V(.046,.944,-5.653),.267,-.175);
        // The shelf rests on steel angles fastened to the stud faces. Keep
        // their lower legs behind the reels, cord and trouble light.
        var oilShelf=Group(shop,"Oil shelf");
        Box(oilShelf,_oak,V(-4.298,2.409,-1.296),V(.499,.063,4.421));
        foreach(int at in new[]{-3,-2,-1,0}) {
            Box(oilShelf,_metal,V(-4.537,2.282,at),V(.02,.192,.054));
            Box(oilShelf,_metal,V(-4.342,2.368,at),V(.371,.019,.052));
            Box(oilShelf,_metal,V(-4.424,2.289,at),V(.239,.018,.03)).Rotation=V(0,0,.584);
            for(int k=0;k<2;k++)
                Tube(oilShelf,_black,V(-4.529,2.217+k*.112,at),V(-4.519,2.217+k*.112,at),.009,6);
        }
        for(int i=0;i<9;i++) {
            var q=V(-4.212,2.441,-1.791+i*.214);
            double height=.199+.067*(i%3);
            Tube(shop,i%2==0?cream:i%3==0?red:_yellow,q,q+Up*(float)height,.086,17);
            Tube(shop,_metal,q+Up*(float)height,q+Up*(float)(height+.011),.091,16);
            Tube(shop,_metal,q,q+Up*.015f,.092);
            Sign(shop,i%3==0?"50":"OIL",q+V(.091,height*.5,0),.064,i%3==0?"fcd48f":"8e311d",CalloutName,end);
        }
        var stop=V(-4.406,1.833,1.104);
        Tube(shop,_metal,stop-X*.049f,stop,.487,36);
        Tube(shop,red,stop,stop+X*.012f,.463,36);
        Tube(shop,cream,stop+X*.012f,stop+X*.024f,.408,36);
        Sign(shop,"Orbit",stop+V(.028,.052,0),.268,"a42318","Yellowtail-Regular",end);
        Sign(shop,"D R I V E - I N",stop+V(.028,-.124,0),.081,"243e45","BarlowCondensed-Bold",end);
        Point("Drive-in",stop);
        // The third wall collects hardware and small memories of the strip.
        Place("FireBottle",V(-.662,.412,-6.042),0);
        Place("Vise",V(2.417,.942,-5.311),.236);
        Place("Rag",V(1.683,.942,-5.37));
        Place("SprayGun",V(1.179,.955,-5.501),1.047);
        foreach(int k in new[]{0,1,2}) {
            double height=k==1?.242:.192;
            var tin=V(1.291+k*.24,.942,-5.844);
            Tube(shop,cream,tin,tin+Up*(float)height,.107,23);
            Tube(shop,k==0?red:k==1?indigo:sea,tin+Up*.068f,tin+Up*.089f,.108,23);
            foreach(float h in new[]{0,(float)height})Tube(shop,_metal,tin+Up*h,tin+Up*(h+.013f),.111,23);
            Sign(shop,"LACQUER",tin+V(0,.146,.11),.038,"4d2927",CalloutName);
        }
        // Keep the desktop, chair and loose objects together when adjusting this corner.
        var office=Group(shop,"Accounts desk",V(-3.67,0,-4.653));
        office.Rotation=V(0,1.25,0);
        Prop(office,"metal_office_desk",default,.794);
        Prop(office,"bar_chair_round_01",V(.184,0,.803),.721,-2.671);
        var desk=Group(office,"Desktop",Up*.795f);
        var drink=Place("Bottle",default);
        drink.Reparent(desk,false);
        drink.Position=V(-.533,0,-.093);
        var deskFan=Place("DeskFan",default,-.431);
        deskFan.Reparent(desk,false);
        deskFan.Position=V(.386,0,-.215);
        _fan=parts["FanHead"];
        _blades=parts["FanBlades"];
        // The cord follows the desktop to a grommet on the back edge.
        Vector3 grommet=V(.053,.005,-.37);
        Tube(desk,_black,grommet-Up*.007f,grommet,.024,16);
        var lead=new[]{deskFan.Position+V(.033,.024,-.076),V(.418,.008,-.344),V(.397,.005,-.381),
            V(.309,.005,-.412),V(.19,.005,-.408),V(.104,.005,-.39),grommet};
        for(int i=1;i<lead.Length;i++)Tube(desk,_black,lead[i-1],lead[i],.0047,7);
        AccountBook(desk);
        Place("Cord",V(.473,2.112,-6.051));
        Place("AirReel",V(3.57,2.32,-6.021));
        var board=V(1.913,2.095,-6.018);
        Box(shop,_stud,board,V(2.105,1.182,.047));
        if(ResourceLoader.Exists("res://Assets/Illustrations/Board.png")){
            var print=ColorMat("fffcf6");print.AlbedoTexture=Load<Texture2D>("Illustrations/Board.png");
            Quad(shop,print,board+Z*.026f,2.028,1.123);
        }
        Point("Racing clubs",board);
        // Felt club pennants and pin heads. Each score follows a saved ladder.
        var pins=Group(shop,"Pennants",V(-.206,2.078,-5.957));
        for(int i=0;i<3;i++) {
            var flag=Place("Flag"+i,pins.Position+V(0,.344*(1-i),0));
            flag.Rotation=V(0,0,.034-.035*i);
            string lettering=i==1?"182f2b":"fff3dc";
            Sign(flag,Career.Clubs[i].ToUpperInvariant(),V(-.159,.013,.013),.078,lettering,CalloutName);
            _standings.Add(Sign(flag,"0 / 4",V(.219,.001,.017),.063,"fff3dc",CalloutName));
        }
        Point("Standings",pins.Position);
        // A lunch pail, a wheeled creeper, and a stool that can stay out of the reversing lane.
        Place("Creeper",V(1.685,.242,-5.65),end-.019);
        Place("Stool",V(-3.26,0,.288),.337);
        Place("CornBroom",V(3.647,0,4.146),wall).RotateZ(.124f);
        Place("Pail",V(.134,.945,4.085),wall-.029);
        Place("Flask",V(.293,.945,3.963),wall);
        // Thumbed shop manuals with contrasting cloth spines, held together by the toolbox.
        for(int j=0;j<3;j++) {
            var guide=Group(shop,"Manual",V(-2.429,.97+j*.054,3.733));
            guide.Rotation=V(0,wall-.11+.103*j,0);
            var cloth=j==0?indigo:j==1?red:sea;
            Box(guide,cream,default,V(.311,.043,.217));
            foreach(int s in new[]{-1,1})Box(guide,cloth,Up*(.024f*s),V(.317,.005,.228));
            Box(guide,cloth,V(0,0,.112),V(.317,.049,.011));
            Sign(guide,new[]{"MOTOR   •   1959","CHASSIS   •   1964","SPEED  TUNING"}[j],V(0,.002,.12),.026,"f7dc9e");
        }
        // Heavy steel stock rack. Parts on the lower rack remain within reach.
        var shelf=Group(shop,"Shelf",V(-1.839,0,-5.691));
        for(int i=0;i<4;i++)Box(shelf,old,V(0,.19+i*.543,0),V(1.831,.049,.676));
        for(int s=-1;s<=1;s+=2)for(int k=-1;k<=1;k+=2)
            Box(shelf,indigo,V(s*.894,1.069,k*.317),V(.046,2.134,.048));
        for(int row=0;row<2;row++)for(int k=0;k<4;k++) {
            var q=V(-.651+.427*k,.249+row*.544,0);
            Box(shelf,(k+row)%3==0?indigo:_stud,q+Up*.153f,V(.398,.329,.562));
            Box(shelf,cream,q+V(0,.191,.283),V(.284,.089,.008));
            Sign(shelf,new[]{"BOLTS","BRACKETS","CHROME","CARBS","GASKETS","BELTS","FILTERS","PLUGS"}[row*4+k],q+V(0,.191,.29),.054,"493326","SpecialElite-Regular");
        }
        Prop(shelf,"metal_jerrycan_green",V(-.462,1.298,0),.464,.261);
        Prop(shelf,"oil_tin",V(.211,1.298,.092),.317,-.181);
        Prop(shelf,"oil_tin",V(.557,1.298,.134),.339,.17);
        Prop(shelf,"wooden_crate_01",V(-.489,1.847,0),.385,.194);
        Prop(shelf,"cardboard_box_01",V(.43,1.847,-.025),.45,-.063);
        Point("Parts shelf",shelf.Position+Up*1.056f);
        // Scuffed plates from the shop wall, in the earlier California colors.
        var plates=new[]{"RJL 347","EZB 142","PJU 599","ZKB 316","XTA 890"};
        for(int i=0;i<plates.Length;i++) {
            var q=V(-3.713+i*.673,2.672,-5.981);
            var metal=Group(shop,"Plate",q);
            metal.Rotation=V(0,0,.102*Math.Sin(i*3.267));
            Box(metal,i%2==0?_yellow:_black,default,V(.594,.283,.023));
            Sign(metal,"CALIFORNIA",V(0,.097,.013),.044,i%2==0?"252428":"f2ad36");
            Sign(metal,plates[i],V(0,-.021,.013),.155,i%2==0?"292729":"fdbc31");
        }
        foreach(var y in new[]{1.689,2.289})Box(shop,_stud,V(-4.513,y,3.124),V(.069,.051,1.103));
        var banner=Group(shop,"PorcelainSign",V(-4.453,1.993,3.124));
        banner.Rotation=V(0,end,-.061);
        Box(banner,cream,default,V(1.306,.879,.051));
        Box(banner,indigo,Z*.025f,V(1.269,.842,.019));
        Sign(banner,"Bellflower",V(0,.164,.046),.279,"ffd67c","Yellowtail-Regular");
        Sign(banner,"SPEED SHOP",V(0,-.114,.046),.241,"fff4d9",CalloutName);
        Sign(banner,"OPEN   8   TO   6",V(0,-.297,.046),.068,"ffc654");
        Point("Speed shop",banner.Position);
        // Two suspended fluorescent strips and cable conduit over the working benches.
        for(int s=-1;s<=1;s+=2) {
            double z=s>0?3.731:-5.492;double x=s>0?-1.194:1.662;
            Box(shop,sea,V(x,2.786,z),V(2.06,.092,.291));
            for(int k=-1;k<=1;k+=2) {
                Tube(shop,_black,V(x+k*.712,2.832,z),V(x+k*.712,3.693,z),.007);
                Tube(shop,_metal,V(x+k*.712,3.689,z),V(x+k*.712,3.71,z),.034,12);
                Tube(shop,Glow("fff3da",2.6f),V(x-.923,2.721,z+k*.068),V(x+.923,2.721,z+k*.068),.021,9);
            }
            Bulb(shop,V(x,2.633,z),"ffe1b3",.59,2.546);
            double rear=s>0?4.288:-6.054;
            Tube(shop,_metal,V(-3.98,2.872,rear),V(3.97,2.872,rear),.014,7);
            Tube(shop,_metal,V(-3.921,2.872,rear),V(-3.921,.168,rear),.014,7);
            Box(shop,indigo,V(-3.921,1.34,rear),V(.173,.284,.137));
        }
        Hardware.Tool(shop,"SocketRail",V(-.258,.946,3.786),wall+.16);
        Hardware.Tool(shop,"Ratchet",V(-.377,.95,3.644),wall-.37);
        Hardware.Tool(shop,"SocketRail",V(-3.684,.951,.991),end+.08);
        Hardware.Tool(shop,"Ratchet",V(-3.69,.96,1.327),end-.029);
        var random=new Random(417);
        var grain=Load<Texture2D>("Materials/rusty_metal_02_Diffuse.jpg");
        var oil=Load<Shader>("Materials/Grease.gdshader");
        foreach(var p in new[]{V(-2.726,0,-.421),V(-.295,0,2.924),V(1.771,0,-1.053),V(.517,0,3.182),V(-3.445,0,-1.673)}) {
            for(int j=0;j<9;j++){
                var mat=new ShaderMaterial {Shader=oil};
                mat.SetShaderParameter("stain",grain);
                mat.SetShaderParameter("amount",.14f+(float)random.NextDouble()*.381f);
                double radius=j==0?.773:.216*random.NextDouble();
                var q=Quad(shop,mat,p+V(random.NextDouble()*.62-.31,.0023,random.NextDouble()*.61-.31),radius,radius*(.7+random.NextDouble()));
                q.Rotation=V(-Math.PI/2,random.NextDouble()*6.28,0);
            }
        }
        SetDate(new DateTime(1969,7,12),0);
    }
    const string CalloutName="BarlowCondensed-ExtraBoldItalic";
}
