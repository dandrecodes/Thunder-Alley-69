using Godot;
using static Bellflower.Shop;

namespace Bellflower;
public static class Venues
{
    public static Label3D Neon(Node3D parent,string words,Vector3 pos,double height,string color,
        string font="BarlowCondensed-Bold",double power=2.1,double yaw=0,bool night=true)
    {
        var sign=Sign(parent,words,pos,height,color,font,yaw,true,height>1?160:96);
        if(night) {
            Color c=ColorOf(color);var a=(float)power;
            sign.Modulate=new Color(c.R*a,c.G*a,c.B*a,1);
        }
        return sign;
    }
    public static void Burst(Node3D group,Vector3 point,Material lit,Material metal,double size)
    {
        Ball(group,metal,point,Vector3.One*(float)(size*.116),13,false);
        for(int i=0;i<8;i++) {
            double angle=Math.PI*i/4;
            var tip=point+V(Math.Cos(angle),Math.Sin(angle),0)*(float)(size*(i%2==0?1:.68));
            Tube(group,lit,point,tip,size*.012,7,false);
            Ball(group,lit,tip,Vector3.One*(float)(size*.049),8,false);
        }
        Ball(group,lit,point+Z*.093f,Vector3.One*(float)(size*.082),9,false);
    }
    public static void Figure(Scenery body,Vector3 feet,Random rng,double h=1.77,bool sitting=false,double yaw=0)
    {
        // Keep the three existing random draws so traffic and course props stay put.
        var cloth=ColorOf(new[]{"955149","ebe6cc","4c5e6d","53727a","d4bc91","6e3a35","e2c58e","bbc3c0"}[rng.Next(8)]);
        int cut=rng.Next(2),look=rng.Next(4);
        if(sitting&&look==3)look=cut;
        if(!sitting&&look==3&&cut==0)look=2;
        float scale=(float)h/(look switch {1=>1.62f,2=>1.82f,_=>1.77f});
        var rotation=new Basis(Up,(float)yaw).Scaled(Vector3.One*scale);
        body.Spectator((sitting?"Seat":"Fan")+look,new Transform3D(rotation,feet),cloth);
    }
    public static Node3D Diner(Node3D parent,Vector3 pos,double yaw,bool night=true,bool full=true)
    {
        var diner=Group(parent,"Orbit Drive-In",pos);diner.Rotation=V(0,yaw,0);
        var steel=ColorMat("a9a49a",.245f,.74f);
        var charcoal=ColorMat("262b2b",.55f,.242f);
        var red=ColorMat("a73424",.341f,.324f);
        var wall=ColorMat("e3c491",.759f);
        var teal=ColorMat("469c98",.311f,.36f);
        var tile=Map("concrete_pavement",3.53,"ebe6da");
        var frosted=Glow("ffcc76",night?2.82f:.12f);
        var tube=Glow("ff3f1c",night?5.64f:.38f);
        var white=Glow("ffebb2",night?4.07f:.7f);
        var front=Group(diner,"Counter");
        Box(front,tile,V(0,.108,-2.54),V(25,.216,12.9));
        Box(front,wall,V(0,1.857,-7.033),V(21.66,3.398,.241));
        Box(front,teal,V(0,.579,-.058),V(22.7,.714,.156));
        Box(front,steel,V(0,.965,-.021),V(22.81,.089,.246));
        Box(front,wall,V(0,3.736,-3.241),V(22.7,.413,8.293));
        for(int d=-1;d<=1;d+=2) {
            Box(front,wall,V(d*11.23,1.866,-3.575),V(.169,3.367,7.27));
            Box(front,red,V(d*11.101,1.88,-3.575),V(.164,.34,7.256));
        }
        var glaze=WindowGlass(new(.305f,.533f,.587f,.17f),.126f);
        Quad(front,glaze,V(0,2.291,.013),22.587,2.593);
        Scenery details=new(),diners=new();
        Random rand=new(299);
        for(int k=-8;k<=8;k++) {
            double x=1.397*k;
            details.Solid(V(x,2.288,.061),V(.066,2.73,.11),ColorOf("675b50"));
            details.Solid(V(x,2.277,-6.568),V(.095,2.53,.151),ColorOf("9a5b3d"));
            if(k%2==0) {
                Tube(front,charcoal,V(x,2.809,-1.619),V(x,3.623,-1.619),.016,6,false);
                Ball(front,frosted,V(x,2.775,-1.619),V(.21,.19,.21),12,false);
                Box(front,red,V(x,2.721,-6.822),V(2.26,.73,.096),false);
                for(int j=0;j<4;j++)details.Solid(V(x-.04,2.916-j*.13,-6.766),V(1.761+rand.NextDouble()*.15,.069,.028),ColorOf("f0cf90"));
            }
            if(Math.Abs(k)<7) {
                details.Rod(V(x,.21,-2.19),V(x,.956,-2.19),.058,ColorOf("a49783"));
                details.Rod(V(x,.879,-2.19),V(x,1.071,-2.19),.281,ColorOf("c22c1f"),12);
                if(k%3==0||k==1)Figure(diners,V(x,.379,-2.19),rand,rand.NextDouble()*.19+1.591,true);
                if(k==3||k==-3||k==0)Figure(diners,V(x,.212,-4.01),rand,1.718);
            }
        }
        details.Solid(V(0,3.113,.044),V(22.57,.073,.099),ColorOf("5e4b37"));
        details.Solid(V(0,2.921,-6.582),V(22.189,.137,.352),ColorOf("cca577"));
        details.Solid(V(0,.766,-3.298),V(20.551,1.1,.524),ColorOf("8b3931"));
        details.Solid(V(0,1.344,-3.223),V(20.81,.099,.946),ColorOf("f2e3c8"));
        for(int j=0;j<20;j++) {
            var a=V(-9.5+j,1.4,-3.277);
            details.Rod(a,a+Up*.218f,.029,ColorOf("c13522"),6,.815);
            details.Rod(a+X*.095f,a+X*.095f+Up*.199f,.031,ColorOf("d5a636"));
        }
        details.Build(front);diners.Build(front);
        var canopy=Group(diner,"Canopy",V(0,4.39,1.36));
        canopy.Rotation=V(-.056,0,.063);
        Box(canopy,wall,default,V(31,.327,9.937));
        Box(canopy,red,V(0,.097,0),V(31.117,.168,10.02));
        Box(canopy,tube,V(0,.121,5.036),V(31.116,.062,.055),false);
        Box(canopy,white,V(0,-.136,5.012),V(31.017,.043,.051),false);
        for(int s=-1;s<=1;s+=2) {
            Box(canopy,tube,V(s*15.578,.113,0),V(.056,.062,10.013),false);
            for(int d=-1;d<=1;d+=2)
                Tube(diner,steel,V(s*10.94,.128,3.907),V(s*10.94+1.213*d,4.44+.738*s,4.21),.119,9,true,.76);
        }
        for(int i=-6;i<=6;i++) {
            var p=V(2.34*i,-.175,3.618);
            Tube(canopy,white,p,p-Up*.069f,.188,12,false);
            if(i%2==0)Tube(canopy,white,p-Z*3.239f,p-Z*3.239f-Up*.067f,.173,12,false);
        }
        foreach(int i in new[]{-2,-1,0,1,2}) {
            if(!full&&i%2!=0)continue;
            Bulb(diner,V(i*4.668,2.548,-2.527),"ffb963",night?4.6:1.1,5.844);
            Bulb(diner,V(i*5.358,3.168,2.259),"ffbf79",night?4.1:.35,7.73);
        }
        var sign=Group(diner,"Neon",V(-1.19,6.922,4.982));
        Tube(sign,charcoal,V(-2,-2.823,-.23),V(-2,1.19,-.23),.091);
        Tube(sign,charcoal,V(2.78,-2.557,-.23),V(2.78,1.22,-.23),.081);
        for(int k=0;k<2;k++)Box(sign,charcoal,V(0,k*.631-.418,-.227),V(7.077,.072,.1));
        Neon(sign,"Orbit",V(-.243,.846,.025),3.137,"ff3016","Yellowtail-Regular",2.55,0,night).Rotation=V(0,0,.118);
        Neon(sign,"D R I V E - I N",V(1.08,-.813,.028),.84,"ffdd8c","Barlow-Bold",1.56,0,night);
        Burst(sign,V(4.203,1.282,.047),white,red,1.327);
        if(night) {
            Bulb(diner,V(-.39,5.962,3.016),"ff3515",2.5,6.55);
            Bulb(diner,V(3.26,4.904,5.905),"ff4326",1.6,5.3);
        }
        for(int k=-3;k<=3;k++) {
            double x=3.664*k;
            if(k!=0) {
                Box(diner,charcoal,V(x,.142,6.003),V(1.767,.284,.294));
                Box(diner,wall,V(x,.286,6.003),V(1.771,.021,.298));
            }
            Box(diner,wall,V(x+1.84,.009,8.799),V(.077,.012,5.71),false);
        }
        return diner;
    }

    public static void Streetlamp(Node3D root,Vector3 floor,float yaw,bool night,bool shadow=false)
    {
        var lamp=Group(root,"Light",floor);lamp.Rotation=V(0,yaw,0);
        var pole=ColorMat("63686a",.453f,.519f);var light=Glow("ffefc8",night?6.1f:.3f);
        Tube(lamp,pole,default,V(0,7.212,0),.113,9,true,.56);
        Tube(lamp,pole,V(0,6.406,0),V(1.539,7.629,0),.038,6);
        Tube(lamp,pole,V(0,7.133,0),V(.816,7.569,0),.067,8,true,.67);
        Tube(lamp,pole,V(.816,7.569,0),V(2.539,7.7,0),.047,7);
        Ball(lamp,pole,V(2.679,7.681,0),V(.52,.164,.231),11);
        Ball(lamp,light,V(2.679,7.573,0),V(.444,.126,.196),11,false);
        if(night)Spot(lamp,V(2.67,7.355,0),V(4.96,.066,0),"ffe5bb",12.3,21.31,61,shadow);
    }
    public static void Skyline(Node3D root,Vector3 center,bool night,int seed,int count=143,double radius=255,double arc=Math.Tau,double from=0)
    {
        var _aerial=ColorOf("545965");
        Scenery mass=new(),windows=new();Random rnd=new(seed);
        Color[] swatches=[ColorOf("ffd181"),ColorOf("fff4e1"),ColorOf("ff9f53"),ColorOf("9dc8f1")];
        for(int i=0;i<count;i++) {
            double angle=from+i*arc/count;
            var dir=V(Math.Sin(angle),0,Math.Cos(angle));var side=V(Math.Cos(angle),0,-Math.Sin(angle));
            var p=center+dir*(float)(radius*(.87+rnd.NextDouble()*.27));
            float high=(float)(2.7+rnd.NextDouble()*rnd.NextDouble()*29);
            float width=(float)(6.19+rnd.NextDouble()*15);
            mass.Solid(p+Up*(high*.5f-6.5f),V(width,high+13,10),ColorOf(night?"1f2739":i%3==0?"a28873":i%3==1?"737e81":"b7ac99"),angle);
            var roof=p+Up*high;
            mass.Solid(roof,V(width+.21,.32,10.18),ColorOf(night?"263349":"787873"),angle);
            if(i%3!=0)mass.Solid(roof+Up*.87f,V(width*.39,1.72,4),ColorOf(night?"212939":"868785"),angle);
            if(i%7==0) {
                mass.Rod(roof,roof+Up*5.8f,.09,_aerial,5);
                if(night)windows.Solid(roof+Up*5.91f,V(.36,.4,.36),ColorOf("ff4921"));
            }
            for(int j=0;j<high/3;j++)for(int k=0;k<width/2;k++) {
                if(night && rnd.NextDouble()<.565)continue;
                var v=p+Up*(1.83f+j*2.71f)-dir*5.08f+side*(k*1.867f-width*.428f);
                if(!night) {
                    if(i%5==1 && (k+j)%5==0)continue;
                    mass.Panel(v,-side*(i%2==1?1.57f:1.07f),Up*(i%4==0?.82f:1.29f),ColorOf((k+j+i)%7==0?"77848a":"374857"));
                    continue;
                }
                windows.Panel(v,-side*(float)(.655+rnd.NextDouble()),Up*.812f,swatches[rnd.Next(4)]);
            }
        }
        mass.Build(root,shadow:false);windows.Build(root,Scenery.Finish(true,true),false);
    }
}
