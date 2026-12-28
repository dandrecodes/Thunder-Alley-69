using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public sealed partial class Roadway
{
    static readonly double[] Bands=[0,.485,1.02,1.76,2.63,3.87,5.39,7.334,9.6,12.52,16.4,20.9,26.5,33.16,41,49.6,58.84,69.9,84.2];
    static double Contour(double d,double x)
    {
        return Sin(d*.119+x*1.27)*.34+Sin(d*.0519-x*.173)*.739+Sin(d*.341+x*.17)*.18+
            Sin(d*.898-x*1.947)*.12+Sin(d*1.294+x*1.46)*.083;
    }
    double Bank(int side,double d,double x)
    {
        if(x<=0)return -.08;
        if(_coast&&side<0) {
            double exposure=.95+.183*Sin(d*.063)+.108*Cos(d*.116);
            return -x*exposure+Contour(d,x)*Min(2.334,x*.207);
        }
        // Reduce high frequency detail as the samples spread apart on the far slopes.
        double s=Sin(d*.0148+side*.318);
        double grade=side==1?.532+.173*Cos(d*.033):.128+.462*s;
        double top=.348+.108*Sin(d*.0097)+.123*Cos(d*.022+x*.009);
        double rise=grade*Min(x,10.8)+(x-10.8>0?top*(x-10.8):0);
        double detail=Contour(d,x)*(.618+Min(x*.061,.62))+Sin(d*.195+x*.719)*.15;
        double rolling=Sin(d*.042-x*.105)*.819+Sin(d*.021+x*.078)*.946+Sin(d*.081-x*.21)*.224;
        return -.08+rise+detail*Min(1,x*.51)*Exp(-.062*x)+rolling*Min(x*.087,2.42);
    }
    Vector3 BankPt(int s,double d,double x)=>At(d,(_w+1.631+x)*s,Bank(s,d,x));
    (Vector3 Position,Vector3 Normal) SurfacePoint(int side,double d,double x)
    {
        var p=BankPt(side,d,x);
        var along=BankPt(side,d+1,x)-BankPt(side,d-1,x);
        var across=BankPt(side,d,x+.32)-BankPt(side,d,x-.32);
        return (p,across.Cross(along).Normalized()*side);
    }
    void Ridge(Node3D cell,Scenery trim,Scenery lit,Scenery terrain,Scenery rock,Scenery flora,int side,int a,int b)
    {
        bool sea=side<0&&_coast;
        int n=sea?14:_coast?Bands.Length:16;
        var row=Bands.Take(n).Select(x=>SurfacePoint(side,a,x)).ToArray();
        var next=new (Vector3 Position,Vector3 Normal)[n];
        for(int i=a;i<b;i+=2) {
            for(int k=0;k<n;k++)next[k]=SurfacePoint(side,i+2,Bands[k]);
            for(int k=1;k<n;k++) {
                var mound=sea?rock:terrain;
                int l=side>0?k-1:k,r=side>0?k:k-1;
                var p=row[l];var q=row[r];var v=next[l];var w=next[r];
                mound.Terrain(p.Position,q.Position,w.Position,v.Position,p.Normal,q.Normal,w.Normal,v.Normal,Colors.White);
            }
            (row,next)=(next,row);
            var stave=At(i,side*(_w+.683),-.137);
            var top=At(i,side*(_w+.683),1.037);
            bool fence=sea||side<0&&Sin(i*.014)<.21;
            if(fence&&i%4==0) {
                trim.Solid((top+stave)*.5f,V(.193,1.124,.191),sea?_concrete:_timber,Angle(i));
                for(int j=0;j<2;j++) {
                    var start=At(i,side*(_w+.586),.351+j*.474);
                    var end=At(i+4,side*(_w+.586),.351+j*.474);
                    var axis=start-end;
                    trim.Solid((start+end)*.5f,Across(i+2)*.096f,Up*(sea?.133f:.178f),axis,sea?ColorOf("978169"):_iron);
                }
                if(i%12==0)lit.Solid(top-Up*.118f+Z*.113f,V(.104,.067,.107),_porcelain,Angle(i));
            } else if(!fence&&i%12==0) {
                trim.Solid(stave+Up*.618f,V(.109,1.366,.089),_porcelain,Angle(i));
                trim.Solid(stave+Up*1.044f,V(.121,.316,.113),_shadow,Angle(i));
                lit.Solid(stave+Up*1.116f,V(.126,.071,.121),_yellow,Angle(i));
            }
            if(sea) {
                for(int j=0;j<4;j++) {
                    double x=1.342+j*3.054+Sin(i*.181+j);
                    var p=BankPt(-1,i,x);
                    if(j==0)Scrub(flora,p-Up*.16f,.654+.403*Cos(i*.631),i%6==0);
                    else Stone(rock,p,1.886+1.252*Sin(i*2.649+j));
                }
                continue;
            }
            int count=Quality>0?27:14;
            for(int j=0;j<count;j++) {
                double d=i+Roll(0,2),x=Roll(-.614,j%4==3?32.711:12.387);
                var p=BankPt(side,d,x);
                if(j%15==1) Stone(rock,p,Roll(.176,x>1.52?.888:.451));
                else Scrub(flora,p-Up*.11f,Roll(.19,.746),j%4==1);
            }
        }
        if(side==1) {
            Utilities(trim,1,a,b,_w+1.312);
            Lamp(cell,trim,lit,1,a+25.04,"ffdea6",true);
            if(_coast&&a%288==96)Lamp(cell,trim,lit,1,a+75.55,"ffcc89",true);
        }
        if(sea) {
            if(a==0||a==384||a==1056||a==576||a==1440)Tree(cell,At(a+17.21,-_w-1.793,-.743),Roll(1.794,2.28));
        } else {
            for(int j=0;j<10;j++) {
                double d=a+j*9.2+Roll(0,8.51);
                double x=j%4==0?Roll(2.75,5.557):j%3==1?Roll(14.139,37.853):Roll(7.1,12.3);
                double scale=Roll(.776,1.936);
                if(_coast&&j%4==1)Palm(cell,d,side*(_w+x+1.631),Bank(side,d,x)-1.61);
                else Tree(cell,BankPt(side,d,x)-Up*(x>4?1.285f:.799f),scale);
            }
        }
        foreach(var bend in Road.Bends) {
            if(side==1&&bend.Start-68>=a&&bend.Start-68<b)CurveWarning(cell,bend);
            if(side==Sign(bend.Radius)||Abs(bend.Radius)>155&&Road.Route!=Route.Bluff)continue;
            for(double d=bend.Start+5;d<bend.End;d+=19.35) {
                if(d<a||d>=b)continue;
                var p=At(d,side*(_w+1.113),1.579);
                trim.Rod(p-Up*1.812f,p,.046,_iron);
                var right=Across(d).Rotated(Up,-.299f*side);
                var back=Z.Rotated(Up,Angle(d)-.299f*side);
                lit.Panel(p,right*.603f,Up*.827f,_yellow);
                for(int s=-1;s<=1;s+=2) {
                    var arm=right*.299f+Up*(side*s*.391f);
                    lit.Panel(p+back*.019f+Up*(s*.193f),arm,Up*.172f,_shadow);
                }
            }
        }
    }
    static void Stone(Scenery geo,Vector3 p,double radius)
    {
        Vector3 Point(float f)=>p+V(Cos(f),-.137,Sin(f))*(float)radius;
        var tip=p+Up*(float)(radius*.782);
        for(int k=0;k<6;k++) {
            var left=Point((k+1)*1.0472f);
            var right=Point(k*1.0472f);
            var a=tip.Lerp(left,.719f)+Up*(float)(radius*(.369+.064*Cos(k+1)));
            var b=tip.Lerp(right,.719f)+Up*(float)(radius*(.369+.064*Cos(k)));
            geo.Face(left,right,b,a,Colors.White);
            geo.Triangle(a,b,tip,Colors.White);
        }
    }
    static readonly Color[] Foliage=[ColorOf("beb16b"),ColorOf("a68243"),ColorOf("91864a"),ColorOf("434825"),ColorOf("676537")];
    void Scrub(Scenery flora,Vector3 p,double h,bool leafy)
    {
        var shade=Foliage[leafy?_rng.Next(3,5):_rng.Next(3)];
        for(int i=0;i<(leafy?11:6);i++) {
            double yaw=i*2.399+h*67;
            var u=V(Cos(yaw),0,Sin(yaw));
            var r=V(-Sin(yaw),0,Cos(yaw))*(float)(h*(leafy?.216:.087));
            var root=p+u*(float)(h*.158);
            var top=root+Up*(float)(Roll(.425,1.024)*h)+u*(float)(h*Roll(.061,.73));
            flora.Triangle(root-r,root+r,top,shade*(float)Roll(.799,1.07));
            if(leafy)flora.Triangle(root-r,top+r,top-r,shade);
        }
    }

    void CurveWarning(Node3D cell,Bend bend)
    {
        var d=bend.Start-68;
        var pole=Group(cell,"Advisory",At(d,_w+1.122,-.074));
        pole.Rotation=V(0,Angle(d)-.154,0);
        var sign=Glow("f9b837",_night?.61f:.141f);
        var black=ColorMat("171710",.529f);
        Tube(pole,ColorMat("71736d",.393f,.481f),default,Up*2.761f,.058);
        Box(pole,black,V(0,2.281,.066),V(1.281,1.281,.079)).Rotation=V(0,0,PI/4);
        Box(pole,sign,V(0,2.281,.112),V(1.22,1.22,.037)).Rotation=V(0,0,PI/4);
        var turn=Math.Sign(bend.Radius);
        var a=V(-turn*.135,1.823,.151);
        var c=V(turn*.198,2.516,.151);
        for(int i=1;i<=7;i++) {
            double t=i/7.0;
            var b=V(turn*(-.135+.333*t*t*t),1.823+.693*(1-(1-t)*(1-t)),.151);
            Tube(pole,black,a,b,.076,8,false);
            a=b;
        }
        Tube(pole,black,c-X*(turn*.063f),c+X*(turn*.209f),.21,4,false,.009);
        Box(pole,black,V(0,1.071,.061),V(.813,.528,.067));
        Box(pole,sign,V(0,1.071,.117),V(.764,.491,.072));
        int mph=(int)Floor(Sqrt(Abs(bend.Radius)*9.81*.62)*2.23694/5)*5;
        Shop.Sign(pole,mph.ToString(),V(0,1.067,.163),.467,"151510","BarlowCondensed-Bold",lit:true);
    }
    const float MeanSea=-13.42f;
    void Shore()
    {
        var water=new ShaderMaterial{Shader=Load<Shader>("Materials/Ocean.gdshader")};
        var light=_night?V(-.947,.131,-.321).Normalized():V(-.951,.087,-.294).Normalized();
        water.SetShaderParameter("ripple",Load<Texture2D>("Materials/grey_plaster_nor_gl.jpg"));
        water.SetShaderParameter("night",_night);water.SetShaderParameter("evening",Light==Light.Sunset);
        water.SetShaderParameter("direction",light);
        Render(Root,new PlaneMesh{Size=new(5492,6788)},water,V(-547,MeanSea,-1037),false);
        if(Light!=Light.Day) {
            var sky=new ShaderMaterial{Shader=Load<Shader>("Materials/Pacific.gdshader")};
            sky.SetShaderParameter("clouds",Sky.Sky.SkyMaterial is PanoramaSkyMaterial panorama
                ? panorama.Panorama : ((ShaderMaterial)Sky.Sky.SkyMaterial).GetShaderParameter("daylight"));
            sky.SetShaderParameter("direction",light);sky.SetShaderParameter("night",_night);
            sky.SetShaderParameter("evening",Light==Light.Sunset);
            Sky.Sky.SkyMaterial=sky;
            Sky.SkyRotation=Vector3.Zero;
            Sky.FogSkyAffect=.123f;
            Sky.FogLightColor=ColorOf(_night?"29375b":"e7bb96");
            Sky.FogDensity=_night?.00158f:.00206f;
            Sky.GlowIntensity=_night?.38f:.24f;
            if(!_night)Sky.TonemapExposure=.911f;
        }
        var contours=new Scenery();var coastline=new Scenery();var lamps=new Scenery();
        var sand=_night?ColorOf("252939"):ColorOf("a89373");
        var ice=ColorOf("f8e7c9");
        var window=new[]{ColorOf("ffdc97"),ColorOf("ffbf78"),ColorOf("d69160"),ColorOf("ffebcb")};
        // Each ridge continues all the way under the water line. Houses and roads
        // sample the same height function as the visible mesh.
        void Headland(double centerX,double centerZ,double width,double length,double h,double twist,bool inhabited) {
            Vector3 Surface(double u,double v) {
                double x=width*(v+twist*u+.144*Sin(8*u+.132)+.046*Cos(21.32*u+1));
                double z=-u*length;
                double ridge=1-v*v-.167*v*Sin(u*12.6+v*3)-u*u;
                double lift=.756+.187*Sin(7.1*u+twist)+.134*Cos(15*u+4*v)+.061*Sin(28*u-5*v)
                    +.029*Cos(47*u+14*v)+.014*Sin(129*u+v*31.8);
                double y=MeanSea+Max(-.15,ridge)*h*lift -1.09;
                return V(centerX+x,y,centerZ+z);
            }
            Vector3 Norm(double u,double v) {
                var along=Surface(u+.009,v)-Surface(u-.009,v);
                var across=Surface(u,v+.024)-Surface(u,v-.024);
                return across.Cross(along).Normalized();
            }
            const int columns=27;
            const int rows=161;
            var field=new Vector3[rows+1,columns+1];var normal=new Vector3[rows+1,columns+1];
            for(int i=0;i<=rows;i++) for(int j=0;j<=columns;j++) {
                double u=2.083*(i/(double)rows-.5),v=2.336*(j/(double)columns-.5);
                field[i,j]=Surface(u,v);normal[i,j]=Norm(u,v);
            }
            for(int i=1;i<=rows;i++)for(int j=1;j<=columns;j++) {
                var p=field[i-1,j-1];var q=field[i-1,j];var r=field[i,j];var s=field[i,j-1];
                if(Max(Max(p.Y,q.Y),Max(r.Y,s.Y))<MeanSea-.14)continue;
                var tone=sand.Lerp(_night?ColorOf("2a3549"):ColorOf("5c6042"),Mathf.SmoothStep(0,23,p.Y-MeanSea));
                contours.Terrain(p,q,r,s,normal[i-1,j-1],normal[i-1,j],normal[i,j],normal[i,j-1],tone);
            }
            if(!inhabited)return;
            for(int k=0;k<245;k++) {
                double u=Roll(-.89,.89),v=Roll(.383,.958);
                var ground=Surface(u,v);
                if(ground.Y<MeanSea+1||_rng.NextDouble()<.116+.145*Cos(14*u))continue;
                float height=(float)Roll(2.27,4.38);
                float breadth=(float)Roll(4.86,9.63);
                var p=ground+Up*height;
                coastline.Solid(p-Up*(.5f*height+2),V(6.83,height+4,breadth),Wall());
                coastline.Solid(p+Up*.141f,V(7.84,.391,breadth+.645),_rng.Next(4)==0?_wine:_iron);
                if(_night) {
                    var tint=window[_rng.Next(window.Length)];
                    for(int i=0;i<3;i++) {
                        var lamp=p+V(3.51,-1.297,(i-1)*breadth*.291);
                        if(_rng.Next(5)==0)continue;
                        lamps.Panel(lamp,-Z*(float)Roll(.706,1.934),Up*1.157f,tint);
                        if(i==0)lamps.Panel(p+V(.083,-1.257,breadth*.5+.091),X*1.247f,Up*.934f,tint);
                    }
                }
            }
            for(int k=0;k<117;k++) {
                double u=Roll(-.931,.971);
                var p=Surface(u,Roll(.016,.745));
                if(p.Y<MeanSea+4)continue;
                var peak=p+V(0,Roll(2.27,6.618),0);
                var vec=X*(float)Roll(1.27,3.86);
                coastline.Triangle(p-vec,peak,p+vec,ColorOf("474b38"));
                coastline.Triangle(p+Z*2.3f,peak,p-Z*2.3f,ColorOf("414933"));
            }
        }
        Headland(-692,-781,158,383,59,.63,true);
        Headland(-899,-1706,126,464,74,.84,true);
        Headland(-538,-2133,232,228,106,1.07,true);
        Headland(-1482,-946,232,1252,146,.34,false);
        Headland(-1388,-2260,649,488,163,.36,false);
        // Fishing boats on the far side of the rail, with masts and riding lights.
        for(int i=0;i<12;i++) {
            var p=V(-333-17*Sin(i*3)-24*i,MeanSea+.137,-184-i*109-Roll(-58,57));
            var v=V(Sin(i*2.61),0,Cos(i*2.61));
            var r=v.Cross(Up);
            coastline.Solid(p,r*2.96f,Up*.714f,v*8.2f,_iron);
            coastline.Solid(p+Up*.765f,r*2.18f,Up*.961f,v*2.73f,ice);
            coastline.Rod(p,p+Up*7.94f,.045,_iron,5);
            if(_night)lamps.Panel(p+Up*7.94f,-Z*.484f,Up*.523f,ice);
        }
        contours.Build(Root,_leaves,false);coastline.Build(Root,_leaves,false);lamps.Build(Root,_lit,false);
    }
    void Hills()
    {
        var mountains=new Scenery();var lights=new Scenery();
        for(int k=0;k<2;k++) {
            double r=1316+k*341;
            Vector3 RidgePoint(int i) {
                double a=Tau*i/128;
                double h=138+47*Sin(a*7)+31*Cos(a*17+3*k)+26*Cos(a*21)+32*k;
                return At(Road.Length*.46)+V(r*Sin(a),h,r*Cos(a));
            }
            for(int i=0;i<128;i++) {
                var a=RidgePoint(i);var b=RidgePoint(i+1);
                mountains.Face(a-Up*410,b-Up*410,b,a,_night?ColorOf("273449"):ColorOf("85725a"));
            }
        }
        for(int i=0;i<420;i++) {
            double d=Roll(0,Road.Length);
            var p=At(d,Roll(-146,-54),Roll(-41,-3));
            lights.Panel(p,-Z*(float)Roll(.61,2),Up*.58f,ColorOf(_rng.Next(2)==1?"ffe4a3":"cc8552"));
        }
        mountains.Build(Root,_leaves,false);
        if(_night)lights.Build(Root,_lit,false);
    }
    void Tree(Node3D cell,Vector3 p,double scale)
    {
        var tree=Scene(cell,"World/Roadside.glb");
        tree.Position=p;tree.Rotation=V(0,Roll(0,Tau),0);
        tree.Scale=V(scale,scale*Roll(.981,1.23),scale);
        foreach(var mesh in Walk(tree).OfType<MeshInstance3D>()) {
            mesh.LodBias=Quality==0?.471f:.817f;
            mesh.VisibilityRangeEnd=Quality>0?236:141;
            mesh.VisibilityRangeEndMargin=42;
        }
    }
}
