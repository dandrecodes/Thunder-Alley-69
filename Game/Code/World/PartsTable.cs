using Godot;
using static System.Math;
using static Bellflower.Shop;
namespace Bellflower;

public sealed class PartsTable
{
    public readonly Node3D Root;
    public readonly Camera3D Camera;
    public readonly Hardware Piece;
    readonly Node3D _label;
    readonly Label3D _price;
    public void Price(string price)=>_price.Text=price;
    public double Yaw=.152,Elevation=.643,Zoom=1;
    readonly double _diameter,_height,_tilt,_depth;
    readonly Node3D? _support;
    public PartsTable(Node parent,Spec item,Part? piece,string label,int quality,bool outside,Car? owner=null,Light light=Light.Day)
    {
        Root=Group(parent,"PartsTable");
        Camera=Root.Add(new Camera3D {Name="Parts camera",Fov=39.2f,Near=.008f,Far=160,Current=true});
        var sky=Atmosphere.Sky(Root,outside?light:Light.Day,!outside,quality);
        MotionBlur.Attach(Camera,quality);
        sky.SsaoRadius=.261f;
        sky.SsaoIntensity=2.173f;
        sky.AmbientLightEnergy=outside?.639f:.431f;
        sky.AmbientLightSkyContribution=.81f;
        sky.FogEnabled=true;sky.FogDensity=outside?.00231f:.00073f;sky.FogSkyAffect=.318f;
        sky.SkyRotation=V(0,outside?-.396:1.92,0);
        sky.AdjustmentContrast=1.117f;
        sky.TonemapExposure=outside?.903f:.911f;
        sky.BackgroundEnergyMultiplier=outside?.742f:.756f;
        Piece=new Hardware(Root,item,piece,owner);
        if(quality>0) {
            foreach(var surface in Walk(Piece.Pivot).OfType<VisualInstance3D>())surface.Layers=2;
            Root.Add(new ReflectionProbe {
                Position=V(0,.64,0),Size=V(4.8,2.7,3.7),BoxProjection=!outside,
                MaxDistance=15,Intensity=.94f,CullMask=1,EnableShadows=quality==2,
                UpdateMode=ReflectionProbe.UpdateModeEnum.Once
            });
        }
        _diameter=Piece.Diameter;
        _tilt=item.Slot==Slot.Clutch&&item.Value!=1?1.189:0;
        _height=Piece.Size.Y*Cos(_tilt)+Piece.Size.Z*Sin(_tilt);
        _depth=Piece.Size.Z*Cos(_tilt)+Piece.Size.Y*Sin(_tilt);
        double unit=Clamp(_diameter,.139,.813);
        double wood=Max(1.435,_diameter*1.082);
        var timber=Map("wood_table_worn",1.107,"c1a57e");
        var planks=Map("brown_planks_04",1.842,"916945");
        var iron=Map("rusty_metal_02",1.37,"706859");
        for(int j=-4;j<=4;j++)Box(Root,timber,V(0,-.032,j*.271),V(wood*2,.063,.2695));
        for(int s=-1;s<=1;s+=2) {
            Box(Root,planks,V(0,-.133,.98*s),V(wood*1.934,.179,.046));
            for(int t=-1;t<=1;t+=2)
                Box(Root,iron,V((wood-.156)*s,-.511,.978*t),V(.084,.894,.076));
        }
        if(_tilt>0) {
            // Keep the hub off the table and show the springs through the clutch face.
            _support=Group(Root,"Display rest");
            Box(_support,planks,V(0,.013,.035),V(.164,.026,.154));
            for(int s=-1;s<=1;s+=2) {
                Box(_support,iron,V(.05*s,.076,-.017),V(.012,.164,.015)).Rotation=V(-.385,0,0);
                Box(_support,iron,V(.05*s,.028,.075),V(.013,.045,.012)).Rotation=V(-.385,0,0);
            }
        }
        // The label is set on the wood, beyond the edges of the part.
        _label=Group(Root,"Tag",V(1,0,0));
        var stringMat=ColorMat("b29e76",.833f);
        var card=Map("grey_plaster",.46,"ffe2a2");
        Box(_label,card,V(0,.003,0),V(.136,.006,.082));
        Tube(_label,ColorMat("8a5222"),V(-.052,.006,0),V(-.052,.008,0),.007,18);
        Tube(_label,ColorMat("3f2a1c"),V(-.052,.008,0),V(-.052,.009,0),.004,14);
        Tube(_label,stringMat,V(-.052,.011,0),V(-.097,.005,-.057),.0016,5);
        Tube(_label,stringMat,V(-.097,.005,-.057),V(-.129,.009,-.092),.0016,5);
        _price=Shop.Sign(_label,label,V(.009,.007,0),label.Length>3?.044:.057,"352527","Caveat",pixels:100);
        _price.Rotation=V(-PI/2,0,0);
        _label.Rotation=V(0,-.301,0);_label.Scale=Vector3.One*(float)Clamp(unit/.472,.397,1.435);
        _label.Visible=label!=""&&_diameter<1.36;
        var dark=ColorMat("342e29",.685f);var chrome=ColorMat("a29b8c",.393f,.761f);
        var mat=Map("plywood",2.3,"6c4d34");
        if(_diameter<1.2) {
            // A tray of loose fasteners, a rag and a couple of period hand tools.
            double x=-Max(.226,unit*.663);
            double z=-Max(.164,unit*.394);
            var tray=Group(Root,"Tray",V(x,0,z));tray.Rotation=V(0,.227,0);
            Box(tray,iron,V(0,.007,0),V(.219,.014,.187));
            for(int s=-1;s<=1;s+=2) {
                Box(tray,iron,V(.108*s,.023,0),V(.005,.044,.183));
                Box(tray,iron,V(0,.023,.093*s),V(.221,.044,.005));
            }
            Random rnd=new(414);
            for(int i=0;i<12;i++) {
                Vector3 p=V(-.067+i%4*.043,.024+i/7*.016,-.074+Floor(i/4d)*.05);
                var axis=Z.Rotated(Up,(float)(rnd.NextDouble()-.541))*.051f;
                Tube(tray,chrome,p,p+axis,.005f,9);Tube(tray,dark,p,p+axis*.218f,.01,6);
            }
            Prop(Root,"small_oil_can_01",V(.321+unit*.318,0,-.328-unit*.554),.192,.346);
            Prop(Root,"metal_toolbox",V(-.622,0,-.689-unit*.374),.246,-.081);
            Hardware.Tool(Root,"Ratchet",V(-.063-unit*.717,0,.121),1.46);
            Hardware.Tool(Root,"SocketRail",V(.257+unit*.523,0,-.067),1.385);
            var spare=Instance("World/ShopEquipment.glb");
            var rag=spare.Named<Node3D>("Rag")!;
            Hardware.MoveTo(rag,Root);
            rag.Position=V(.124+unit*.228,.006,-unit*.609-.117);rag.Rotation=V(0,.64,0);
            var fabric=Map("grey_plaster",.164,"a63521");
            foreach(var mesh in Walk(rag).OfType<MeshInstance3D>())mesh.MaterialOverride=fabric;
            spare.Free();
        }
        Box(Root,mat,V(1.025,.071,-.923),V(.521,.142,.286));
        if(outside) {
            if(light==Light.Night)Meetup.Evening(sky);
            SwapLot(quality,light);
        }
        else {
            MachineRoom();
            Atmosphere.WorkshopBounce(sky,Root,quality);
            if(quality==2)foreach(var part in Walk(Piece.Pivot).OfType<GeometryInstance3D>())
                part.GIMode=GeometryInstance3D.GIModeEnum.Dynamic;
        }
        var warm=Bulb(Root,V(.57,.824,-.108),"ffdfa5",.491,2.431);
        warm.LightSpecular=.547f;
        if(quality>0) {
            Camera.Attributes=new CameraAttributesPractical{
                DofBlurFarEnabled=true,DofBlurFarTransition=.974f,DofBlurAmount=.092f };
        }
        Reset();
        Update();
        if(outside)new Conditions(Root,sky,quality).Update(Camera,0);
    }
    void MachineRoom()
    {
        var wood=Map("raw_plank_wall",2.23,"957456");
        var peg=Pegboard();
        Box(Root,wood,V(0,.047,-1.364),V(8.4,4.9,.18));
        Quad(Root,peg,V(-.136,.614,-1.258),2.929,1.141);
        var metal=ColorMat("bdbbb3",.32f,.722f);var dark=ColorMat("321d15");
        for(int i=0;i<12;i++) {
            var p=V(-1.293+.123*i,.802,-1.18);
            double radius=.054-i*.00187,len=.474-.012*i;
            Tube(Root,metal,p,p-Up*(float)len,radius*.292,8);
            for(int s=0;s<2;s++) {
                var a=p-Up*(float)(len*s);
                Tube(Root,metal,a,a+Z*.017f,radius,14);
                Tube(Root,dark,a,a+Z*.019f,radius*.614,6);
            }
        }
        var light=Spot(Root,V(-1.543,1.945,.733),V(0,0,-.144),"ffe1b9",3.71,5.6,54,true);
        light.LightSize=.271f;light.ShadowBias=.016f;
        Spot(Root,V(.419,1.296,-1.071),default,"fff4d9",1.93,3.1,63);
    }
    void SwapLot(int quality,Light light)
    {
        if(light==Light.Night) {
            Atmosphere.Sun(Root,V(-1,-.65,-.48),"bad1ff",.236f,32);
            Spot(Root,V(-1.2,1.97,.786),default,"ffedcf",3.42,5.8,55,quality>0);
            Spot(Root,V(.947,1.254,-.84),default,"c4deff",2.04,3.41,65);
        } else if(light==Light.Sunset)Atmosphere.Sun(Root,V(-1,-.32,-.61),"ffb36a",2.31f,32);
        else Atmosphere.Sun(Root,V(-1,-1.338,-.717),"ffe1b3",2.993f,32);
        var dirt=Map("dry_ground_01",6.247,"ceb382");
        Box(Root,dirt,V(0,-.997,-12),V(192,.143,108));
        var planks=Map("wood_table_worn",2.841,"a4937d");
        var frame=ColorMat("676156",.439f,.714f);
        var canopy=ColorMat("b9b296",.87f);
        Random rng=new(82);
        Scenery crowd=new();
        foreach(var (model,x,z,yaw) in new[]{("f100",-3.812,-7.209,.017),("ranchero",3.138,-8.892,-.429),("custom",-10.369,-9.682,.714)})
        {
            var car=new CarModel(Root,Car.Create(Catalogue.Models[model]),false,false,false);
            car.Root.Position=V(x,-.923,z);
            car.Root.Rotation=V(0,yaw+PI,0);
        }
        for(int j=-1;j<=1;j++) {
            double x=j*5.772;
            var booth=Group(Root,"Swap stall",V(x,-.914,-12.688));
            if(light!=Light.Day)Bulb(booth,V(0,2.6,.38),"ffca86",3.17,5.2);
            Box(booth,planks,V(0,.887,0),V(4.313,.117,1.282));
            for(int s=-1;s<=1;s+=2) {
                for(int d=-1;d<=1;d+=2) {
                    Tube(booth,frame,V(s*1.771,0,.47*d),V(s*1.771,.863,.47*d),.037);
                    Tube(booth,frame,V(s*2.521,0,1.514*d),V(s*2.521,2.611,1.514*d),.046);
                }
                Box(booth,canopy,V(1.31*s,2.976,0),V(2.749,.047,3.666)).Rotation=V(0,0,-s*.292);
            }
            for(int k=0;k<9;k++) {
                var pt=V(-1.865+.476*k,.943,rng.NextDouble()*.706-.371);
                Box(booth,k%2==0?canopy:frame,pt+Up*.119f,V(.4,.239,.342));
            }
            for(int k=0;k<3;k++)Venues.Figure(crowd,V(x+rng.NextDouble()*3,-.922,-10.71+rng.NextDouble()*1.7),rng,1.58+rng.NextDouble()*.263,false,rng.NextDouble()*Tau);
        }
        crowd.Build(Root);
        var leaf=Scenery.Foliage();
        var palm=Neighborhood.Palm(812,9.367f,quality>0?1:0);
        for(int j=-7;j<=7;j++) {
            var tree=Render(Root,palm,leaf,V(j*6.204,-1,-23-rng.NextDouble()*13),false);
            tree.Rotation=V(0,rng.NextDouble()*Tau,0);
        }
        Neighborhood.Bungalow(Root,V(-12.232,-.914,-15.224),.18,"e3caa3");
        Neighborhood.Bungalow(Root,V(11.228,-.914,-18.761),-.176,"a8b4b3");
    }
    public void Reset()
    {
        Zoom=1;Yaw=Piece.Item.Slot is Slot.Headers or Slot.Bars?.091:.23;
        Elevation=Piece.Item.Slot switch {
            Slot.Clutch when _tilt>0=>.226,
            Slot.Headers or Slot.Cam or Slot.Clutch or Slot.Brakes or Slot.Intake or Slot.Wheels or Slot.Tires or Slot.Axle or Slot.Pistons or Slot.Heads=>.849,
            Slot.Cooling or Slot.Block or Slot.Carb=>.389,
            _=>.591
        };
    }
    public void Orbit(double dx,double dy)
    {
        Yaw+=dx;Elevation=Clamp(Elevation+dy,.112,1.461);
    }
    public void Update()
    {
        double max=Max(.132,_diameter);
        double depth=Max(_depth,_depth*Abs(Cos(Yaw))+Piece.Size.X*Abs(Sin(Yaw))*.698);
        double vertical=Max(_height,depth*Sin(Elevation)+_height*Cos(Elevation));
        double distance=Zoom*Max(max*1.824,vertical*2.192);
        if(Piece.Item.Slot is Slot.Headers or Slot.Bars)distance*=1.106;
        Piece.Pivot.Position=V(0,_height*.503+(_support!=null?.013:0),0);
        Piece.Pivot.Basis=new Basis(Up,(float)Yaw)*new Basis(X,(float)_tilt);
        if(_support!=null)_support.Rotation=V(0,Yaw,0);
        _label.Position=V(max*.486,.001,max*(_tilt>0||Piece.Item.Slot is Slot.Cooling or Slot.Bars?.213:.409));
        Camera.Position=Piece.Pivot.Position+V(0,Sin(Elevation)*distance,Cos(Elevation)*distance);
        var aim=Piece.Pivot.Position-Camera.Position;
        Camera.Basis=Basis.LookingAt(aim,Up)*new Basis(Up,-.206f)*new Basis(X,.016f);
        if(Camera.Attributes is CameraAttributesPractical a) a.DofBlurFarDistance=(float)(distance+max*.626);
    }
}
