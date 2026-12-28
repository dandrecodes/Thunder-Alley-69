using Godot;
using static System.Math;
using static Bellflower.Shop;

namespace Bellflower;

public sealed partial class Roadway
{
    readonly List<Mesh> _traffic=[];
    ShaderMaterial? _shade;
    void StockTraffic()
    {
        var depot=Scene(Root,"World/Parked.glb");
        foreach(var n in Walk(depot).OfType<MeshInstance3D>())_traffic.Add(n.Mesh);
        depot.Free();
        _shade=new ShaderMaterial{Shader=Load<Shader>("Materials/Contact.gdshader")};
        _shade.SetShaderParameter("density",.69f);
    }
    void Park(Node3D cell,double d,double x,int seed,double rotation,double height=.124)
    {
        var car=Render(cell,_traffic[Abs(seed)%_traffic.Count],null,At(d,x,height));
        car.Rotation=V(0,Angle(d)+rotation,0);
        car.LodBias=Quality==0?.52f:.813f;
        car.VisibilityRangeEnd=Quality==0?105:201;
        car.VisibilityRangeEndMargin=23;
        var pad=Quad(car,_shade!,Up*.019f,2.923,6.93);
        pad.Rotation=V(-PI/2,0,0);
    }
    void Curb(Node3D cell,Scenery trim,Scenery lit,int side,int station)
    {
        int index=Abs(station/32+side*3);
        double d=station+(side>0?1:14);
        if(d<41)return;
        double slot=d+16.896;
        if(Road.Route==Route.Foundry) {
            if(index%5==1)Park(cell,slot,side*(_w+1.897),index*7,side==1?.036:PI);
            return;
        }
        if(index%4!=0||station<105) {
            Park(cell,slot,side*(_w+1.748),index,side==1?-.021:PI-.009);
            if(index%5==2)Park(cell,slot+6.982,side*(_w+1.831),index+5,side==1?.009:PI+.018);
        }
        var f=Ahead(slot);
        var r=Across(slot);
        for(int i=0;i<2;i++){
            var p=At(slot+3.13+i*6.943,side*(_w+.478),.122);
            trim.Rod(p,p+Up*1.049f,.047,_iron,6);
            trim.Solid(p+Up*1.113f,V(.173,.298,.184),_fern,Angle(slot));
            trim.Rod(p+Up*1.274f-r*.089f,p+Up*1.274f+r*.089f,.134,_iron,12);
            trim.Rod(p+Up*1.275f-r*.094f,p+Up*1.275f+r*.094f,.084,_porcelain,10);
            trim.Solid(p+Up*1.049f+f*.097f,V(.074,.042,.013),_shadow,Angle(slot));
        }
        // The shop spill lights and curb fixtures are staggered between the utility poles.
        if(index%4==2) {
            var p=At(d+9.486,side*(_w+3.673),.127);
            var u=Up;
            trim.Solid(p+u*.44f,V(.706,.832,.619),_yellow,Angle(d));
            trim.Solid(p+u*.792f,V(.741,.421,.688),_wine,Angle(d));
            lit.Panel(p+u*.784f-f*.362f,r*.548f,u*.258f,_porcelain);
            for(int k=0;k<4;k++)trim.Solid(p+u*(.734f+.036f*k)-f*.372f,r*.349f,u*.017f,f*.018f,_shadow);
            var foot=At(d+10.521,side*(_w+3.132),.132);
            Venues.Figure(trim,foot,_rng,Roll(1.62,1.871),false,Angle(d)-side*1.48);
        }
    }
    static readonly (string Name,string Note,string Tint)[] Blades=[
        ("Walt’s","BAR-B-Q","ff7a49"),("Palace","LIQUOR","59e8dc"),("Laurel","BOWL","ffd476"),
        ("Roller","SKATE","f87b90"),("Pacific","TIRES","ff6134"),("Frosty","FREEZE","79e6ff"),
        ("Silver","DINER","ffc378"),("Tony’s","PIZZA","f1674b")
    ];
    void Blade(Node3D cell,Scenery trim,Scenery lit,int side,double d,int index)
    {
        var ad=Blades[index%Blades.Length];
        var angle=Angle(d)-side*.264;
        var p=At(d,side*(_w+3.763),4.531);
        var v=Z.Rotated(Up,(float)angle);
        var r=X.Rotated(Up,(float)angle);
        var tint=ColorOf(ad.Tint);
        var color=index%2==0?_maroon:ColorOf("154751");
        trim.Rod(p-Up*4.57f,p+Up*2.807f,.133,_iron,10);
        trim.Rod(p+Up*.117f,p+Up*2.627f,.279,color,9);
        trim.Solid(p+Up*1.297f,r*4.09f,Up*2.374f,v*.394f,color);
        for(int s=-1;s<=1;s+=2) {
            lit.Panel(p+Up*(1.297f+s*1.089f)+v*.208f,r*3.956f,Up*.043f,tint);
            lit.Panel(p+Up*1.297f+r*(s*1.96f)+v*.206f,r*.042f,Up*2.193f,tint);
            for(int j=0;j<7;j++)lit.Panel(p+Up*(.412f+.293f*j)+r*(s*1.779f)+v*.244f,r*.069f,Up*.069f,_porcelain);
        }
        Venues.Neon(cell,ad.Name,p+Up*1.627f+v*.241f,1.26,ad.Tint,"Yellowtail-Regular",2.35,angle,_night);
        Venues.Neon(cell,ad.Note,p+Up*.724f+v*.237f,.661,"fff1ca","BarlowCondensed-Bold",1.87,angle,_night);
        for(int j=0;j<4;j++) {
            var a=p+Up*2.803f+r*(1.453f*side);
            var b=(r*Mathf.Cos(j*.785398f)+Up*Mathf.Sin(j*.785398f))*(j%2==0?.952f:.724f);
            lit.Rod(a-b,a+b,.023,tint,6);
        }
        Local(cell,d,p+v*.42f,ad.Tint,2.96,8.456);
    }
    void Canopy(Scenery trim,Scenery lit,Vector3 wall,Vector3 across,Vector3 normal,double w,Color stripe,int number)
    {
        // Canvas awnings and valances cast shadows over the taller plate glass.
        int segments=2*(int)(w*.905);
        for(int k=0;k<segments;k++) {
            var a=wall+across*(float)(w*(k/(double)segments-.5));
            var b=wall+across*(float)(w*((k+1d)/segments-.5));
            var slope=normal*1.45f-Up*.59f;
            var color=k%2==0?stripe:_porcelain;
            trim.Face(a,b,b+slope,a+slope,color,Up);
            trim.Solid((a+b)*.5f+slope-Up*.079f,b-a,Up*.178f,normal*.053f,color);
        }
        if(number%3==0)lit.Panel(wall+normal*1.36f-Up*.841f,across*(float)w,Up*.028f,_yellow);
    }
}
