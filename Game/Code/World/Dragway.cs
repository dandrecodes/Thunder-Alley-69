using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

public sealed partial class Roadway
{
    // Two lanes get independent clocks. A bracket handicap can leave one side
    // staged while the slower car is already partway down the strip.
    const double TreeAt=9.7;
    readonly MeshInstance3D[,] _lamps=new MeshInstance3D[2,9];
    readonly Material[] _on=[Glow("fff0cd",5),Glow("ffad1c",6.7f),Glow("0cff3d",6),Glow("ff2110",6)];
    readonly Material[] _off=[ColorMat("79776a"),ColorMat("563108"),ColorMat("0b451d"),ColorMat("660e0b")];
    readonly int[] _treeFrame=[-2,-2];

    void TreeState(Race race)
    {
        for(int j=0;j<2;j++) {
            var car=j==0?race.Player:race.Other;
            double t=car==null?-999:race.Clock-car.GreenAt;
            int step=car==null||race.Preparing?-1:car.Red?8:t< -2.5?0:t>=0?7:2+(int)Floor((t+2.5)*2);
            if(step==_treeFrame[j])continue;
            _treeFrame[j]=step;
            for(int i=0;i<9;i++) {
                int tint=i<2?0:i<7?1:i-5;
                bool show=step==i||i<=1 && step is >=0 and <7;
                _lamps[j,i].MaterialOverride=show?_on[tint]:_off[tint];
            }
        }
    }
    public void SetTirePaths(RaceVehicle player,RaceVehicle rival)
    {
        Vector4 Patch(RaceVehicle v) {
            var rear=v.Model.Wheels[3].Position;
            var tire=v.State.Car[Slot.Tires].Spec;
            return new(rear.X,rear.Z,(float)(WheelTrim.Width(tire,true)*.105),-(float)Drive.RunUp);
        }
        _surface.SetShaderParameter("left_track",Patch(player));
        _surface.SetShaderParameter("right_track",Patch(rival));
    }
    void BurnoutApron()
    {
        var stand=Group(Root,"Staging apron");
        Scenery trim=new(),lights=new();
        Bleachers(trim,1,-26,23.32);
        // The pits behind the water patches come into view in the tracking shot.
        var gate=Group(stand,"Pit sign",At(-39,15,6.62));
        gate.Rotation=V(0,-2.33,0);
        var neon=Glow("ff4827",_night?5:.33f);
        var ivory=Glow("ffdc8a",_night?6:.5f);
        Box(gate,ColorMat("102a35"),default,V(12,3.35,.3));
        foreach(int s in new[]{-1,1}) {
            Box(gate,ColorMat("494743"),V(s*4,-3.53,0),V(.29,7.31,.27));
            Box(gate,neon,V(0,s*1.53,.19),V(11.75,.067,.06),false);
            for(int i=0;i<6;i++)Ball(gate,ivory,V(s*5.6,1.16-i*.46,.21),V(.077,.077,.05),8,false);
        }
        Sign(gate,"Harbor",V(0,.49,.18),2.18,"fff0b9","Yellowtail-Regular",lit:true);
        Sign(gate,"D R A G W A Y",V(0,-.83,.18),.88,"ffb56a",lit:true);
        if(_night)Bulb(gate,V(0,0,1),"ff5f2c",2.4,6);
        for(int i=0;i<7;i++) {
            Park(stand,-29-i*4,15+(i%2)*1.63,i+1,-1.24,-.09);
            if(i%2==0)Palm(stand,-28-i*4,19+i,-.3);
        }
        Flood(stand,-24,At(-24,12,9),At(-36,14),"ffd289",6.4,26,52,false);
        for(int d=-26;d<=-2;d+=12) {
            var pos=At(d,12,0);
            trim.Rod(pos,pos+Up*6,.058,_iron);
            if(d==-2)break;
            Vector3 Tie(double j)=>pos+V(0,5.93-.68*Sin(PI*j/12),-j);
            for(int i=0;i<12;i++) {
                var a=Tie(i);var b=Tie(i+1);
                trim.Rod(a,b,.017,_iron,4);
                lights.Triangle(a,b,(a+b)*.5f+V(-.235,-.79,.2),
                    (i%3) switch {0=>ColorOf("d13320"),1=>_porcelain,_=>ColorOf("1e6099")});
            }
            var center=pos+V(-.24,2.32,-6);
            trim.Solid(center,V(.2,1.61,11.5),_wine);
            foreach(int s in new[]{-1,1})lights.Solid(center+V(-.11,s*.72,0),V(.04,.048,11.28),_porcelain);
            Sign(stand,d==-26?"HARBOR   DRAGWAY":"PACIFIC   TIRES",center-X*.13f,1.14,"fff3ce","BarlowCondensed-ExtraBoldItalic",-PI/2,true);
            Flood(stand,d,center+V(-1,4.2,0),center+V(3,0,0),"ffd09b",4.5,16,59,false);
        }
        for(int side=-1;side<=1;side+=2) {
            var pole=At(-13,side*10.83);
            trim.Rod(pole,pole+Up*8,.104,_iron,8);
            for(int i=-1;i<=1;i++) {
                var lamp=pole+V(0,8,i*.62);
                trim.Solid(lamp,V(.51,.57,.59),_shadow);
                lights.Solid(lamp+V(-side*.27,-.08,0),V(.04,.4,.49),_porcelain);
            }
            Flood(stand,-13,pole+V(-side*.41,7.87,0),At(-11,side*2),side<0?"e0edff":"ffbb79",9,23,53,side<0);
        }
        trim.Build(stand,_color);lights.Build(stand,_lit,false);
    }

    void Strip()
    {
        var post=Group(Root,"Starting lights",At(TreeAt));
        var iron=ColorMat("17191b",.41f,.443f);var rim=ColorMat("636365",.367f,.716f);
        Tube(post,iron,default,Up*3.34f,.058,9);
        Tube(post,rim,default,Up*.31f,.088,9);
        Box(post,iron,V(0,.08,0),V(.494,.16,.41));
        for(int j=0;j<2;j++) {
            int side=j*2-1;
            Box(post,iron,V(side*.193,2.226,0),V(.326,2.282,.176));
            for(int i=0;i<9;i++) {
                double h=i<2?3.289-i*.171:2.806-(i-2)*.263;
                var p=V(side*.197,h,.099);
                double r=i<2?.062:.113;
                Tube(post,rim,p,p+Z*.051f,r*1.113,16,false);
                _lamps[j,i]=Ball(post,_off[0],p+Z*.048f,V(r,r,r*.534),14,false);
                Box(post,iron,p+V(0,r*1.1,.045),V(r*2.21,.021,.21),false);
            }
        }
        Box(post,iron,V(0,2.977,.105),V(.704,.109,.082));
        Sign(post,"H A R B O R",V(0,2.973,.151),.086,"f1e6c4",lit:true);
        ControlTower();
        // Flank the strip with parallel sectors. Only close the horizon beyond
        // the final 672 m pavement section, never across the racing surface.
        foreach(int side in new[]{-1,1})
            Venues.Skyline(Root,At(312),_night,332+side,59,307,.77*PI,(side<0?1.115:.115)*PI);
        Venues.Skyline(Root,At(660),_night,31,58,258,.7*PI,.65*PI);
        Waterfront();
    }
    void ControlTower()
    {
        var house=Group(Root,"Timing booth",At(15.66,-_w-7.32));
        house.Rotation=V(0,1.03,0);
        var plaster=Map("white_plaster_02",3.2,"f0e1ce");
        var wine=ColorMat("8c3728",.61f,.24f);
        var girder=ColorMat("6a6153",.53f,.587f);
        var timber=Map("brown_planks_04",3.1,"ede5d3");
        var glass=ColorMat("435259",.21f,.327f);
        Box(house,plaster,V(0,1.59,0),V(6.91,3.41,5.23));
        Box(house,timber,V(0,3.532,.3),V(7.237,.415,6.282));
        Box(house,plaster,V(0,4.716,-2.394),V(6.92,2.1,.427));
        Box(house,plaster,V(0,4.059,.2),V(6.987,.753,5.832));
        Box(house,plaster,V(0,6.181,.515),V(7.91,.386,7.05)).Rotation=V(-.052,0,0);
        Box(house,wine,V(0,6.394,4.023),V(7.993,.257,.109));
        Box(house,wine,V(0,4.442,3.089),V(7.109,.092,.167));
        var b=new Scenery();
        for(int i=-3;i<=3;i++) {
            b.Solid(V(i*1.151,5.391,3.039),V(.088,1.888,.123),_porcelain);
            if(i%2!=0)Venues.Figure(b,V(i*.752,3.725,2.389),_rng);
        }
        for(int s=-1;s<=1;s+=2) {
            for(int i=0;i<4;i++)b.Solid(V(3.391*s,5.163,-1.428+i*1.06),V(.137,1.842,.139),_porcelain);
            for(int i=0;i<2;i++) {
                var lamp=V(1.841*s,5.791,1.575-i*2.693);
                Box(house,Glow("ffde97",_night?4:.31f),lamp,V(1.275,.12,.38),false);
                if(_night)Bulb(house,lamp-Vector3.Up*.401f,"ffcf76",2.383,4.974);
            }
            Tube(house,girder,V(s*2.121,5.7,-2),V(s*2.121,7.59,-2),.047);
        }
        b.Build(house);
        Box(house,glass,V(-2.09,1.04,2.637),V(1.21,2.08,.121));
        Box(house,plaster,V(.722,2.441,2.622),V(5.123,1.766,.084));
        Sign(house,"HARBOR",V(.612,2.841,2.681),.958,"94311d","BarlowCondensed-ExtraBoldItalic");
        Sign(house,"DRAGWAY",V(.593,2.092,2.681),.911,"94311d","BarlowCondensed-ExtraBoldItalic");
        Tube(house,girder,V(3.31,5.7,-1.707),V(3.31,11.807,-1.707),.024);
        for(int i=0;i<4;i++)Box(house,girder,V(3.313,11.58-i*.27,-1.707),V(1.38-i*.11,.021,.021));
        for(int i=0;i<16;i++) {
            Box(house,timber,V(-4.017,.134+.219*i,-2.631+.38*i),V(1.15,.141,.428));
            if(i%3==0)Tube(house,girder,V(-4.532,.093+i*.219,-2.631+i*.38),V(-4.532,1.089+i*.219,-2.631+i*.38),.033);
        }
        Tube(house,girder,V(-4.532,1.089,-2.631),V(-4.532,4.375,3.069),.045);
        if(_night)Spot(house,V(.69,3.94,4.209),V(.69,2.33,2.68),"ffe5ab",2.27,5.61,68);
        Marquee(house);
    }
    void DragBlock(Node3D cell,Scenery trim,Scenery lit,int side,int a,int b)
    {
        Vector3 P(double d,double setback,double h)=>At(d,(_w+setback)*side,h);
        Trackside(cell,trim,lit,side,a,b);
        for(int i=a;i<b;i+=3) {
            trim.Solid(P(i,.72,.423),V(.133,1.094,.142),_iron);
            Color stripe=i%12==0 || i%12==3 ? ColorOf("b02c21") : _porcelain;
            for(int k=0;k<2;k++) {
                trim.Solid(P(i+1.5,.607,.387+k*.32),V(.11,.246,3.007),k==0?_iron:stripe);
                trim.Solid(P(i+1.5,.551,.432+k*.32),V(.038,.041,3.007),k==0?_concrete:stripe);
            }
            if(i%12==0)lit.Solid(P(i,.62,.949),V(.099,.081,.088),_porcelain);
            if(i>=0&&i<126) {
                trim.Rod(P(i,1.57,0),P(i,1.57,1.375),.043,_iron,5);
                for(int k=0;k<3;k++)trim.Rod(P(i,1.57,.691+k*.329),P(i+3,1.57,.691+k*.329),.022,_iron,5);
                if(i%9==0 || i<15&&side==1)
                    for(int j=0;j<3;j++)Venues.Figure(trim,P(i+.781*j,2.14+Roll(0,.52),0),_rng,Roll(1.51,1.93),false,-side*1.38);
            }
        }
        for(int d=a+3;d<b;d+=32) {
            double offset=3.27;
            double height=d<110?12.29:10.941;
            trim.Rod(P(d,offset,-.097),P(d,offset,height),.166,_iron,8,.478);
            trim.Rod(P(d,offset,0),P(d,offset,.676),.274,_concrete);
            trim.Solid(P(d,offset,height-.09),V(.277,.61,1.943),_iron);
            for(int i=-1;i<=1;i++) {
                var p=P(d+i*.636,offset-.31,height-.181);
                trim.Rod(p+X*side*.231f,p-X*side*.08f,.257,_shadow,9,1.064);
                lit.Rod(p-X*side*.085f,p-X*side*.156f-Up*.103f,.241,_porcelain,8);
                if(_night)Ball(cell,Glow("ffe9c0",8.79f),p-X*side*.157f-Up*.116f,V(.19,.233,.25),8,false);
            }
            // Each cross-lit pair shares one dominant shadow direction.
            // The fill and spectator lights still illuminate the scene.
            Flood(cell,d,P(d,offset-.66,height-.6),At(d,side*Road.Lane,.12),side>0?"fff0d1":"dbe6ff",10.5,33,57,key:side>0);
            if(d<145)Flood(cell,d,P(d,offset+.31,height-.56),P(d,8,1),"ffdab3",6.6,28,58,key:false);
            Palm(cell,d+11,side*(_w+Roll(15,20)),-.34);
        }
        for(int start=a;start<b;start+=24) {
            if(start<0||start>=96||side<0&&start==0)continue;
            Bleachers(trim,side,start,23.32);
        }
        // Catch fencing above the outer banks, with service sheds and stacked tires.
        if(a>=96) {
            for(int j=0;j<12;j++) {
                var post=P(a+j*8,11.5,.01);
                trim.Rod(post,post+Up*2.07f,.047,_iron,5);
                for(int n=0;n<3;n++)trim.Rod(post+Up*(.75f+n*.62f),post+Up*(.75f+n*.62f)-Z*8,.023,_iron,4);
            }
            if(a>=384 || a==192&&side==1 || a==288&&side<0)return;
            var shed=P(a+29,26,0);
            trim.Solid(shed+Up*1.52f,V(11,3.42,17),_concrete);
            trim.Solid(shed+Up*3.36f,V(12,.29,18),_wine);
            for(int j=-1;j<=1;j++) {
                var door=shed+Z*(j*5.1f)-X*side*5.52f;
                trim.Solid(door+Up*1.31f,V(.12,2.68,4.44),_iron);
                for(int k=0;k<8;k++)trim.Solid(door+Up*(.31f+k*.297f),V(.18,.029,4.37),_shadow);
                for(int k=0;k<3;k++) {
                    var tire=door-X*side*2.21f+Z*1.91f+Up*(.234f*k);
                    trim.Rod(tire,tire+Up*.225f,.36,_shadow,12);
                }
            }
        }
    }
    void Bleachers(Scenery trim,int side,int start,double length)
    {
        for(int i=0;i<7;i++) {
            double x=side*(_w+4.27+i*.913),y=i*.503+.644;
            var p=At(start+length*.5,x,y);
            trim.Solid(p,V(.944,.142,length),ColorOf("887d6c"));
            trim.Solid(p+V(.367*side,.249,0),V(.097,.436,length),_iron);
            trim.Solid(p+V(.321*side,.473,0),V(.338,.114,length),_concrete);
            if(i==6)trim.Rod(p+V(.421*side,1.126,-length*.5),p+V(.421*side,1.126,length*.5),.039,_iron);
            for(double d=.42;d<length-.27;d+=.796) {
                if(d>10.013&&d<11.21||_rng.NextDouble()>(Quality>0?.637:.31))continue;
                Venues.Figure(trim,At(start+d,x+.274*side,y+.059),_rng,Roll(1.443,1.89),_rng.Next(8)>0,-side*1.575+Roll(-.27,.26));
            }
            for(int j=0;j<5;j++)trim.Solid(p+V(0,-y*.51,j*5.616-11.218),V(.156,y+.091,.131),_iron);
        }
    }

    void Finish()
    {
        double d=Road.Length;
        var line=Group(Root,"Finish",At(d));
        line.Rotation=V(0,Angle(d),0);
        var metal=ColorMat("5b554e",.43f,.51f);
        var paint=ColorMat("701e12");
        var bright=Glow("ffeabf",_night?2.1f:.136f);
        var dark=ColorMat("201e1a");
        if(Road.Drag) {
            // Frame the stripe from a distance as well as directly underneath.
            paint=Glow("a42b17",_night?.64f:.15f);
            var amber=Glow("ffae36",_night?5:.38f);
            for(int i=-13;i<=13;i++) {
                Ball(line,amber,V(i*.689,6.56,.166),V(.067,.064,.058),6,false);
                Ball(line,amber,V(i*.689,5.49,.166),V(.067,.064,.058),6,false);
            }
            foreach(int side in new[]{-1,1}) {
                Sign(line,side<0?"HARBOR":"DRAGWAY",V(side*6.81,6.005,.14),.96,"ffde94","BarlowCondensed-ExtraBoldItalic",lit:true);
                var board=V(side*(_w+4.52),3.72,-6.35);
                foreach(int leg in new[]{-1,1}) {
                    var p=board+X*(leg*1.47f);
                    Tube(line,metal,p-Up*4,p,.123);
                }
                Box(line,dark,board,V(5.86,2.22,.21));
                Sign(line,"¼  MILE",board+Up*.41f+Z*.13f,1.02,"fff8ce",lit:true);
                Sign(line,"S H U T   O F F",board-Up*.514f+Z*.13f,.648,"ff8b33",lit:true);
            }
        }
        for(int s=-1;s<=1;s+=2) {
            double x=s*(_w+.527);
            Tube(line,metal,V(x,-.28,0),V(x,6.7,0),.142);
            Tube(line,metal,V(x,-.28,.71),V(x,6.7,.71),.125);
            for(int j=0;j<7;j++)Tube(line,metal,V(x,j*.939,j%2*.71),V(x,(j+1)*.939,(1-j%2)*.71),.056);
            Box(line,bright,V(x,5.97,.776),V(.436,.364,.418));
            if(_night)Spot(line,V(.78*x,5.13,.636),V(.51*x,0,.02),"ffdb91",7.2,18.7,63);
            for(int i=0;i<8;i++)for(int j=0;j<3;j++)
                Box(line,(i+j)%2==0?bright:dark,V((1.975+.292*i)*s,5.663+j*.292,.141),V(.294,.295,.052),false);
        }
        Tube(line,metal,V(-_w-.651,6.646,.02),V(_w+.651,6.646,.02),.061);
        Tube(line,metal,V(-_w-.651,5.348,.02),V(_w+.651,5.348,.02),.061);
        Box(line,paint,V(0,6.03,.022),V(2*_w+1.201,1.314,.174),false);
        Sign(line,"F I N I S H",V(0,5.978,.138),.972,"fff4d2","BarlowCondensed-ExtraBoldItalic",lit:true);
    }
}
