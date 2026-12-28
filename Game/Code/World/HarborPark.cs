using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

public sealed partial class Roadway
{
    void Marquee(Node3D house)
    {
        var panel=Group(house,"Rooftop marquee",V(0,7.65,1.83));
        panel.Rotation=V(0,-.32,0);
        var frame=ColorMat("48271f");
        var neon=Glow("ff5021",_night?3.2f:.23f);
        var bulbs=Glow("ffd471",_night?5:.41f);
        Box(panel,frame,default,V(8.8,2.12,.26));
        Box(panel,ColorMat("9f2319"),V(0,0,.14),V(8.5,1.88,.04));
        foreach(int s in new[]{-1,1}) {
            Box(panel,neon,V(0,s*.957,.19),V(8.59,.042,.063),false);
            Box(panel,neon,V(s*4.28,0,.19),V(.042,1.93,.063),false);
            Box(panel,frame,V(s*2.7,-1.38,0),V(.14,.8,.16));
            for(int i=0;i<5;i++)Ball(panel,bulbs,V(s*3.99,.69-i*.345,.21),V(.07,.07,.065),7,false);
        }
        Sign(panel,"Harbor",V(-.12,.288,.205),1.55,"fff0b9","Yellowtail-Regular",lit:true);
        Sign(panel,"D R A G W A Y",V(0,-.58,.211),.49,"ffefca",lit:true);
        if(_night)Bulb(panel,V(0,.17,.78),"ff5f2c",2.2,5);
    }

    static readonly (string Name,string Ink,string Paint)[] Sponsors=[
        ("COASTAL   SPEED   SHOP","ffdf88","173f56"),("REDLINE   OIL","fff4ce","a93921"),
        ("PACIFIC   TIRES","fff8d6","174564"),("GOLDEN   STATE   CAMS","3b2117","efa431"),
        ("LONG BEACH   HEADERS","ffda86","562332"),("FIREBOLT   PLUGS","fff5c9","ad2418")
    ];
    void Trackside(Node3D cell,Scenery trim,Scenery lit,int side,int a,int b)
    {
        Vector3 P(double station,double gap,double y)=>At(station,(_w+gap)*side,y);
        var red=ColorOf("d23220");var blue=ColorOf("1e6099");
        if(a==0) {
            // Alternating, folded pennants along the front of each grandstand.
            int first=side<0?24:0;
            for(int d=first;d<=96;d+=24) {
                trim.Rod(P(d,3.83,0),P(d,3.83,6.44),.057,_iron);
                if(d==96)break;
                Vector3 Tie(double q)=>P(d+q,3.83,6.32-.87*Sin(PI*q/24));
                for(int i=0;i<20;i++) {
                    var p=Tie(1.2*i);var q=Tie(1.2*i+.99);
                    trim.Rod(p,Tie(1.2*(i+1)),.018,_iron,4);
                    var tip=(p+q)*.5f+V(.33,-.83,.22);
                    var tint=(i%3) switch {0=>red,1=>_porcelain,_=>blue};
                    lit.Triangle(p,q,tip,tint);
                }
            }
        }
        for(int d=a+16;d<b;d+=48) {
            if(d<0||d>408||side<0&&d==16)continue;
            int n=(d/48*2+(side>0?1:0))%Sponsors.Length;
            var ad=Sponsors[n];
            bool stands=d<96;
            double yaw=-side*(stands?1.57:1.02);
            var pos=P(d,stands?3.72:7.8,stands?2.43:2.68);
            var front=Z.Rotated(Up,(float)yaw);
            var right=X.Rotated(Up,(float)yaw);
            float height=stands?1.17f:2.61f;
            float width=stands?10.4f:12.6f;
            trim.Solid(pos,V(width+.22,height+.22,.23),_shadow,yaw);
            lit.Panel(pos+front*.128f,right*width,Up*height,ColorOf(ad.Paint));
            foreach(int s in new[]{-1,1}) {
                var post=pos+right*(s*width*.37f);
                trim.Rod(post-Up*pos.Y,post,.11,_iron);
                lit.Panel(pos+front*.14f+Up*(s*(height*.5f-.09f)),right*(width-.2f),Up*.047f,ColorOf(ad.Ink));
            }
            Sign(cell,ad.Name,pos+front*.16f,stands?.86:1.31,ad.Ink,"BarlowCondensed-ExtraBoldItalic",yaw,true);
            if(!stands && ad.Name.Length<17) {
                for(int s=-1;s<=1;s+=2)for(int t=0;t<3;t++) {
                    var mark=pos+front*.159f+right*(s*(5.89f-.385f*t));
                    var skew=right*.44f+Up*1.89f;
                    lit.Panel(mark,right*.19f,skew,ColorOf(ad.Ink));
                }
            }
            if(!stands) {
                for(int k=-1;k<=1;k++) {
                    var arm=pos+right*(k*4.5f)+Up*1.58f;
                    trim.Rod(arm-Up*.5f,arm,.046,_iron);
                    trim.Rod(arm,arm+front,.046,_iron);
                    lit.Solid(arm+front,V(.61,.17,.3),_porcelain,yaw);
                }
                Local(cell,d,pos+front*2+Up*1.43f,"ffd38d",2.6,6.6);
            }
        }
        // Club parking behind the catch fence, with sight lines through the gaps.
        if(a>=96 && a<384) {
            for(int j=0;j<8;j++) {
                var d=a+6+j*4.41;
                Park(cell,d,side*(_w+14.9),a+j+side,side*1.23,-.135);
                if(j%3==0)Venues.Figure(trim,P(d+1,11.97,-.1),_rng,1.75,false,-side*1.45);
            }
            Flood(cell,a+3,P(a+3,3.57,10.48),P(a+17,15,.2),"ffb868",5.5,33,57,false);
            // Canvas pit awnings and service tables on the hardstand.
            if((a==192)==(side>0)) {
                for(int j=0;j<3;j++) {
                    var foot=P(a+52+j*11,15,-.16);
                    var dye=j==1?red:blue;
                    foreach(int s in new[]{-1,1}) {
                        var edge=foot+X*(s*3.1f);
                        for(int k=-1;k<=1;k+=2)
                            trim.Rod(edge+Z*(k*4),edge+Z*(k*4)+Up*3.08f,.077,_iron);
                        for(int k=0;k<10;k++) {
                            var center=foot+Z*(-4.05f+k*.9f);
                            var stripe=k%2==0?dye:_porcelain;
                            trim.Solid(center+V(s*1.64,3.53,0),V(3.28,s*-.91,0),Up*.085f,Z*.9f,stripe);
                            trim.Solid(center+V(s*3.24,2.91,0),V(.08,.31,.91),stripe);
                        }
                    }
                    Park(cell,a+52+j*11,side*(_w+15),j+1,-side*1.55,-.136);
                    lit.Solid(foot+Up*3.46f,V(.27,.12,2.1),_porcelain);
                    Local(cell,a+52+j*11,foot+Up*2.96f,"fff0c7",3.1,6.3);
                    for(int k=0;k<4;k++)Venues.Figure(trim,foot+V(side*-2.9,0,k*.87-3.5),_rng,1.74,false,-side*1.27);
                }
            }
        }
        foreach(int feet in new[]{60,330,660,1000,1320}) {
            double d=feet*.3048;
            if(d<a || d>=b)continue;
            var p=P(d,1.04,1.41);
            trim.Solid(p-Up*.72f,V(.11,1.66,.11),_iron);
            trim.Solid(p,V(1.53,1,.13),_shadow);
            lit.Panel(p+Z*.075f,X*1.45f,Up*.88f,ColorOf("55221b"));
            Sign(cell,feet.ToString(),p+Z*.09f,.656,"fff1c8",lit:true);
            lit.Solid(p+Up*.52f,V(1.47,.054,.18),_yellow);
        }
        if(a==192 && side>0)WaterTank(cell,trim,lit,P(242,27,0));
    }

    void WaterTank(Node3D cell,Scenery trim,Scenery lit,Vector3 foot)
    {
        var teal=ColorOf("246575");
        var cream=ColorOf("f8e0af");
        for(int i=0;i<6;i++) {
            Vector3 Leg(int j)=>Z.Rotated(Up,(float)(j*PI/3))*3.2f;
            trim.Rod(foot+Leg(i)*1.5f-Up,foot+Leg(i)+Up*15,.19,_iron);
            for(int j=0;j<3;j++) {
                var p=foot+Up*(5*j);
                foreach(int s in new[]{-1,1})
                    trim.Rod(p+Leg(i)*(1.5f-j/6f),p+Up*5+Leg(i+s)*(1.5f-(j+1)/6f),.058,_iron);
            }
        }
        trim.Rod(foot+Up*11,foot+Up*15,.8,teal,24,6);
        trim.Rod(foot+Up*15,foot+Up*21,4.8,cream,24);
        foreach(int h in new[]{15,20})trim.Rod(foot+Up*h,foot+Up*(h+.83f),4.87,teal,24);
        trim.Rod(foot+Up*21,foot+Up*23,5.24,teal,24,.052);
        lit.Solid(foot+Up*23.25f,V(.33,.49,.33),ColorOf("ff4217"));
        var dir=Z.Rotated(Up,-.61f);
        Sign(cell,"HARBOR",foot+Up*18+dir*4.85f,1.76,"9b271d","BarlowCondensed-ExtraBoldItalic",-.61,true);
        Flood(cell,242,foot+dir*9+Up*10,foot+Up*18,"ffeac5",7.5,19,38,false);
    }

    void Waterfront()
    {
        // A high port crossing behind the traps. Its supports and cranes are
        // outside the runoff, even when the camera coasts beyond the finish.
        var iron=ColorOf("415558");var oxide=ColorOf("a4492c");
        var amber=ColorOf("ffb650");var red=ColorOf("ff4227");
        Scenery beams=new(),lights=new();
        Vector3 B(double x,double y)=>At(585+x*.16,x,y);
        for(int i=-27;i<27;i++) {
            double x=i*10, y=23-.00027*x*x;
            beams.Rod(B(x,y),B(x+10,23-.00027*(x+10)*(x+10)),1.76,iron,5);
            lights.Solid(B(x,y+1.9),V(.55,.42,.59),amber);
            double Cable(double u)=>u>90?69-(u-90)*.334:28+41*Pow(u/90,2);
            beams.Rod(B(x,Cable(Abs(x))),B(x+10,Cable(Abs(x+10))),.44,iron,7);
            beams.Rod(B(x,y),B(x,Cable(Abs(x))),.12,iron,5);
            lights.Solid(B(x,Cable(Abs(x))+.28),V(.71,.65,.64),_porcelain);
        }
        foreach(int s in new[]{-1,1}) {
            var tower=B(90*s,0);
            for(int j=-1;j<=1;j+=2) {
                var p=tower+V(j*3,0,j*9);
                beams.Solid(p+Up*34,V(3.6,76,4.4),iron);
                lights.Solid(p+Up*72,V(1,.87,1),red);
            }
            for(int k=0;k<5;k++) {
                var p=tower+Up*(22+10*k);
                beams.Rod(p-V(3,0,9),p+V(3,0,9),1.1,iron);
                beams.Rod(p-V(3,0,9),p+V(3,10,9),.61,iron);
                beams.Rod(p+V(3,0,9),p+V(-3,10,-9),.61,iron);
            }
            for(int i=0;i<3;i++) {
                var foot=At(307+i*69+(s>0?35:0),s*(68+12*(i%2)));
                var pivot=foot+Up*(22+i*3);
                var end=pivot+V(-s*30,9+i*3,4);
                var mast=pivot+Up*16;
                for(int k=-1;k<=1;k+=2) {
                    beams.Rod(foot+V(s*k*6,-2,0),pivot+X*(s*k*3),1.08,oxide);
                    beams.Rod(pivot+X*(s*k*3),mast,.46,oxide);
                }
                beams.Solid(pivot,V(11,4.1,6),oxide);
                beams.Rod(pivot+X*(s*14),end,.92,oxide);
                beams.Rod(mast,end,.17,iron);
                beams.Rod(mast,pivot+X*(s*14),.19,iron);
                beams.Rod(end,end-Up*16,.1,iron);
                beams.Solid(end-Up*16,V(1,1.67,1),iron);
                lights.Solid(mast,V(.68,.7,.7),red);
                lights.Solid(end,V(.57,.54,.57),amber);
                lights.Panel(pivot+Z*3.08f,X*6,Up*1.4f,amber);
            }
        }
        beams.Build(Root,_color,false);
        lights.Build(Root,_lit,false);
    }
}
