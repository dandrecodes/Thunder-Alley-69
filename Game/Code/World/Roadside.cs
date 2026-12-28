using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public sealed partial class Roadway
{
    FlybyShot? _pass;
    // A downhill exit for the panning shots only. The tyres, pavement and
    // verges follow the same vertical curve. The race courses stay unchanged.
    internal RoadPoint SurfaceAt(double d,double side=0)
    {
        var p=Road.At(d,side);
        if(_pass is not {} shot||(_urban&&Abs(side)>_w+6.4))return p;
        double x=(d-shot.Station)*shot.Direction-(shot.Set==Backdrop.Canyon?16:10);
        if(x<=0)return p;
        const double ramp=18, grade=.159;
        double rise=Min(x,ramp),fall=Clamp(x-37,0,ramp);
        double drop=grade*(rise*rise/(2*ramp)+Clamp(x-ramp,0,19)+fall-fall*fall/(2*ramp));
        return p with {Y=p.Y-drop,Slope=p.Slope-shot.Direction*grade*(rise-fall)/ramp};
    }

    // Build only the road visible from the roadside cameras.
    void Roadside(FlybyShot shot)
    {
        int start=shot.Set==Backdrop.Canyon?(shot.Pan?192:96):0;
        int end=_coast&&shot.Pan?384:start+96;
        for(int i=start-96;i<=end;i+=96) Section(i,i+96,true);
        if(_coast) {
            Shore();
        }
        else if(!_urban) {
            Hills();
            for(int i=0;i<23;i++) {
                double d=shot.Station+i*3.7-41;
                Tree(Root,BankPt(1,d,Roll(4,12))-Up*.55f,Roll(1.4,2.75));
            }
            CurveWarning(Root,new Bend(shot.Station+74,shot.Station+128,-120));
            if(Quality>0&&Light!=Light.Day)Mist(At(shot.Station+13,7,.5),false);
            if(shot.Pan&&_night) {
                var signs=new Scenery();var lamps=new Scenery();
                Lamp(Root,signs,lamps,1,shot.Station-31,"ffd3a2",true);
                signs.Build(Root,_color);lamps.Build(Root,_lit,false);
            }
        }
        else {
            var trim=new Scenery();var lit=new Scenery();
            int side=-shot.Bank;
            bool port=shot.Set==Backdrop.Port;
            if(shot.Pan) {
                // The shop lots remain level above the cut on either side.
                for(int i=0;i<2;i++) {
                    int s=i*2-1;
                    var wall=At(shot.Station+83,s*(_w+6.55),-3.15);
                    trim.Solid(wall,V(.51,6.6,139),_concrete);
                    for(int j=0;j<34;j++) {
                        var p=wall+V(-s*.26,3.88,68-j*4);
                        trim.Rod(p-Up*.69f,p,.043,_iron);
                        trim.Rod(p,p-Z*4,.051,_iron);
                    }
                    if(s!=side)for(int j=0;j<4;j++)Lamp(Root,trim,lit,s,shot.Station-22-j*24);
                }
                CrossStreet(-49,"ORANGE");
                if(!port) {
                    Utilities(trim,-side,-96,96,15.9);
                    for(int i=0;i<4;i++) {
                        Palm(Root,8-17*i,11.8);
                        Park(Root,3-17*i,9.74,i+2,.04);
                    }
                    Storefront(Root,trim,lit,-9,-side);
                }
            }
            for(int i=-2;i<=3;i++) {
                Lamp(Root,trim,lit,side,shot.Station+8+i*27,port?"ffaf58":"ffe1ad");
                double station=shot.Station+11+i*19;
                if(!port && !(shot.Set==Backdrop.Neon&&Abs(station-48)<4))
                    Palm(Root,station,side*10.8);
            }
            Utilities(trim,side,-96,160,port?13:31,port);
            Venues.Skyline(Root,At(25),_night,73,110,shot.Set==Backdrop.Home?318:221);
            for(int i=-4;i<9;i++) {
                if(!port)Tree(Root,At(i*12,side*Roll(32,40),-.45),Roll(1.72,3.62));
                if(i is >-2 and <6)continue;
                double d=i*16;
                Lamp(Root,trim,lit,-side,d);
                if(!port)Palm(Root,d+6,side*12);
                if(port) {
                    if(i%2==0)Warehouse(Root,trim,lit,-side,(int)d);
                }
                else {
                    Tree(Root,At(d,-side*14),2.85);
                    Neighborhood.Bungalow(Root,At(d,-side*21,.09),side*PI/2,"cebca3");
                }
                if(!shot.Pan||d<shot.Station)Park(Root,d+3,-side*10,i+7,.03);
            }
            if(port)Quayside(trim,lit);
            else {
                Box(Root,Map("asphalt_02",4.326,"aaa398"),At(25,side*32,-.135),V(38,.51,190));
                for(int i=-4;i<=8;i++)Palm(Root,i*11,side*Roll(33,44),0);
                switch(shot.Set) {
                    case Backdrop.Home:Porches(trim);break;
                    case Backdrop.Neon:
                        Venues.Diner(Root,At(24,-23,.13),PI/2,_night,true);
                        Motel(Root,trim,lit,-1,48,true);
                        MotorCourt(trim);
                        Park(Root,17,-14,2,-2.12);
                        Park(Root,21,-15,5,-2.13);
                        Park(Root,31,-15,7,-2.02);
                        Local(Root,24,At(24,-12,2.65),"32dedf",4,12);
                        Local(Root,33,At(33,-12,2.8),"ff3657",5,13);
                        break;
                    case Backdrop.Service:
                        GasStation(Root,true);
                        RepairBay(trim,lit);
                        Park(Root,10,16,3,-.52);
                        Park(Root,30,15,6,-.88);
                        break;
                }
                if(shot.Set!=Backdrop.Home) {
                    Storefront(Root,trim,lit,-13,side);
                    Storefront(Root,trim,lit,72,side);
                    Storefront(Root,trim,lit,96,side);
                    Storefront(Root,trim,lit,117,side);
                    CrossStreet(139,"CLARK");
                    for(int i=0;i<5;i++) {
                        Lamp(Root,trim,lit,-side,67+i*28);
                        Palm(Root,69+i*24,-side*11);
                    }
                    Park(Root,2,side*10.15,4,.07);
                    if(!shot.Pan)Park(Root,60,side*10.15,8,-.05);
                }
            }
            Plant(Root);
            trim.Build(Root,_color);lit.Build(Root,_lit,false);
        }
        if(_night) {
            Sky.BackgroundEnergyMultiplier=.088f;
            Sky.GlowIntensity=.45f;
            Sky.FogLightColor=ColorOf(_urban?"324677":"3c5279");
            Sky.FogLightEnergy=.68f;
            // A broad pool of light from the camera bank picks out the passing body.
            var spot=Spot(Root,At(shot.Station-3,shot.Bank*7,7),At(shot.Station),
                _urban?"ffdeb1":"cedbff",_urban?8.3:5.7,23,56,Quality>0);
            spot.ShadowBlur=1.45f;
            spot.LightVolumetricFogEnergy=.42f;
            if(_bounce!=null)_bounce.Basis=Basis.LookingAt(V(-shot.Bank,-.56,.28).Normalized(),Up);
        }
        if(Light==Light.Sunset) {
            Root.Add(new DirectionalLight3D{LightColor=ColorOf("ffc398"),LightEnergy=.72f,
                LightCullMask=2,Basis=Basis.LookingAt(V(-shot.Bank,-.41,.51).Normalized(),Up)});
        }
        StaticGeometry.Batch(Root);
    }

    OmniLight3D? _arc,_tv;
    GpuParticles3D? _sparks;
    internal void AnimateRoadside(double t)
    {
        if(_tv!=null)_tv.LightEnergy=(float)(1.18+.33*Sin(t*9)+.47*Sin(t*22));
        if(_arc==null)return;
        _sparks!.Emitting=Sin(8*t)+Cos(13*t)>.34;
        _arc.LightEnergy=_sparks.Emitting?(float)(4.7+2.2*Sin(103*t)):0;
    }
    void Mist(Vector3 at,bool steam)
    {
        var fade=new GradientTexture1D{Gradient=new Gradient {
            Colors=[new Color(1,1,1,0),Colors.White,new Color(1,1,1,0)],Offsets=[0,.21f,1]}};
        Root.Add(new GpuParticles3D{
            Position=at,Preprocess=3,Amount=26,Lifetime=3.6,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off,
            VisibilityAabb=new Aabb(V(-12,-4,-16),V(24,23,34)),
            ProcessMaterial=new ParticleProcessMaterial {
                Direction=steam?Up:Z,Spread=21,InitialVelocityMin=.4f,InitialVelocityMax=steam?2.4f:4,
                Gravity=steam?V(.23,.43,-.46):V(-.16,0,0),ColorRamp=fade,
                Color=new Color(.69f,.76f,.84f,steam?.083f:.043f),
                ScaleMin=steam?1.4f:4,ScaleMax=steam?4.4f:9
            },
            DrawPass1=new QuadMesh{Material=new ShaderMaterial{Shader=Load<Shader>("Materials/Mist.gdshader")}}
        });
    }

    void MotorCourt(Scenery trim)
    {
        var chrome=ColorMat("abbaab",.23f,.64f);
        var ribbon=Glow("1affed",_night?4:.35f);
        for(int j=0;j<2;j++) {
            double h=3.15*j;
            var ledge=At(48,-18.1,h+3.14);
            Box(Root,ribbon,ledge,V(.09,.062,22.5));
            Box(Root,chrome,ledge-Up*2,V(.06,.071,22.5));
            for(int k=-18;k<=18;k++)trim.Rod(ledge+V(0,-3.16,k*.61),ledge+V(0,-2,k*.61),.019,_iron);
            for(int k=-2;k<=2;k++) {
                var door=At(48+4.093*k-1,-19.08,h);
                trim.Solid(door+Up*1.24f,V(.16,2.46,.95),_fern);
                trim.Solid(door+V(.106,1.18,.32),V(.06,.11,.06),_porcelain);
                Box(Root,Glow("ffc271",_night?4:.5f),door+V(.27,2.35,.71),V(.128,.29,.12));
                if(_night&&k%2==0)Bulb(Root,door+V(.48,2.31,.71),"ffbd67",1.81,3.4);
            }
        }
        if(_night) {
            Spot(Root,At(48,-11,6),At(49,-4),"fb3349",14,17,58);
            Spot(Root,At(39,-10,6),At(41,-3),"13cdff",13,16,58);
            Spot(Root,At(24,-11,4.6),At(25,1),"23cccc",14,20,58);
            Spot(Root,At(18,-12,4.6),At(19,3),"fb3458",18,21,53);
        }
        Park(Root,42,-15.7,7,PI/2+.041);
        Park(Root,53,-15.7,3,PI/2-.094);
        Venues.Figure(trim,At(32,-12.3,.13),_rng,1.72,false,-.4);
        Venues.Figure(trim,At(33,-12.4,.13),_rng,1.77,false,2.3);
        // Glass telephone booth and a chrome fire hydrant at the edge of the lot.
        var phone=Group(Root,"Telephone",At(12,-11.6,.13));
        for(int i=-1;i<=1;i+=2)for(int j=-1;j<=1;j+=2)
            Box(phone,chrome,V(i*.45,1.11,j*.45),V(.061,2.22,.061));
        var glass=WindowGlass(new Color(.24f,.43f,.48f,.33f),.17f);
        for(int j=-1;j<=1;j+=2)Box(phone,glass,V(0,1.13,j*.45),V(.85,2.2,.02));
        Box(phone,chrome,V(0,2.31,0),V(1,.31,1));
        Box(phone,Glow("ffecd2",_night?1.7f:.26f),V(.51,2.31,0),V(.04,.252,.96));
        Sign(phone,"PHONE",V(.55,2.31,0),.225,"214048","BarlowCondensed-Bold",PI/2);
        Box(phone,ColorMat("202330"),V(-.26,1.29,0),V(.269,.612,.388));
        var hydrant=At(34,-8.73,.13);
        trim.Rod(hydrant,hydrant+Up*.794f,.15,_yellow,10);
        trim.Rod(hydrant+V(0,.47,-.27),hydrant+V(0,.47,.27),.081,_yellow,10);
        Ball(Root,chrome,hydrant+Up*.79f,V(.163,.109,.163));
    }

    void Porches(Scenery trim)
    {
        string[] paints=["babba5","e6c7a4","b2c6bd","e1bd85","eee1c9"];
        var windows=new List<ShaderMaterial>();
        var grass=Map("rock_ground_02",3.51,"7a8844");
        var walk=Map("concrete_pavement",2.81,"c9bda9");
        var bush=Garage.Shrub(553,1);
        var yard=Group(Root,"Magnolia Street");
        for(int i=0;i<5;i++) {
            double d=6+i*17;
            Neighborhood.Bungalow(yard,At(d,-19,.148),PI/2,paints[i],i,windows);
            Box(yard,grass,At(d,-15.75,.087),V(6.61,.113,16.98));
            Box(yard,walk,At(d+.34,-15.74,.115),V(6.77,.086,1.21));
            Box(yard,walk,At(d-6.8,-17.8,.086),V(12,.16,3.2));
            if(i!=2)Park(yard,d-6.92,-17,i+4,PI/2+.042,.17);
            var shed=Group(yard,"Carport",At(d-7.14,-21,.15));
            shed.Rotation=V(0,PI/2,0);
            var stucco=Map("white_plaster_02",2.48,paints[i]);
            for(int j=-1;j<=1;j+=2)Box(shed,stucco,V(j*1.59,1.39,-2.63),V(.13,2.78,5.34));
            Box(shed,stucco,V(0,1.39,-5.29),V(3.24,2.78,.18));
            Box(shed,stucco,V(0,2.82,-2.51),V(3.46,.26,6.42));
            if(i==2) {
                Box(shed,Glow("ffdaa5",2.41f),V(0,2.65,-2.72),V(1.73,.061,.214));
                Bulb(shed,V(0,2.32,-2.7),"ffbf91",2.82,6);
                Park(yard,d-7.14,-23,i+2,-PI/2,.17);
            } else for(int j=0;j<8;j++)
                Box(shed,walk,V(0,.23+.33*j,-.023),V(3.06,.321,.088));
            var loop=At(d-2.88,-15,.167);
            for(int j=0;j<63;j++) {
                Vector3 Coil(int n)=>loop+V(.42*Cos(n*.31),n*.00151,.51*Sin(n*.31));
                trim.Rod(Coil(j),Coil(j+1),.013,_fern,4);
            }
            for(int j=0;j<7;j++) {
                var p=At(d-4.6+j*1.54,-17.4,.11);
                if(j==3)continue;
                var shrub=Render(yard,bush,_fronds,p);
                shrub.Scale=V(1.5,Roll(.61,1.27),1.73);
                shrub.Rotation=V(0,Roll(-.62,.62),0);
            }
            for(int j=0;j<35;j++) {
                var foot=At(d+5.42,-12.6-.303*j,.11);
                trim.Solid(foot+Up*.46f,V(.26,.92,.079),_porcelain);
                trim.Rod(foot+Up*.92f,foot+Up*1.057f,.135,_porcelain,4,.01);
            }
            var letter=At(d-3.86,-11.78,.144);
            trim.Rod(letter,letter+Up*1.08f,.073,_timber);
            trim.Rod(letter+V(-.25,1.11,0),letter+V(.19,1.11,0),.137,_iron,12);
            trim.Solid(letter+V(.05,1.24,.15),V(.05,.281,.042),_wine);
            Local(yard,d,At(d,-17,2.413),"ffbd72",3.36,7.43);
            if(i%2==0&&_night)_tv=Bulb(yard,At(d+3,-18,1.3),"76c7ff",1.5,4);
            if(i%2==1)Tree(yard,At(d+4.5,-14,.09),1.85);
        }
        foreach(var w in windows)w.SetShaderParameter("lamps",_night?1f:Light==Light.Sunset?.47f:0);
    }

    void RepairBay(Scenery trim,Scenery lit)
    {
        var shop=Group(Root,"Speed shop",At(45,20,.13));
        shop.Rotation=V(0,-PI/2,0);
        var wall=Map("white_plaster_02",3.4,"ddc69d");
        var red=ColorMat("852921");var tire=ColorMat("1d1d21");
        Box(shop,wall,V(0,2.51,-6),V(16,5.02,.3));
        Box(shop,red,V(0,4.63,-2.92),V(16,.92,6.52));
        Venues.Neon(shop,"BELLFLOWER   •   SPEED SHOP",V(0,4.63,.372),.795,
            "ffd99c","BarlowCondensed-ExtraBoldItalic",1.93,0,_night);
        for(int j=0;j<=3;j++)Box(shop,wall,V(j*5-7.5,2.11,-2.86),V(.65,4.24,6.18));
        for(int j=-1;j<=1;j++) {
            for(int k=0;k<(j==0?3:9);k++)
                Box(shop,ColorMat("8b8b83"),V(j*5,4.1-.154*k,.19),V(4.36,.137,.08));
            for(int s=-1;s<=1;s+=2)
                Box(shop,Glow("ffebbc",3),V(j*5,3.88,-3+s),V(2.28,.071,.103));
            if(j!=1)Park(Root,45-j*5,22.8,5+j,-PI/2,.13);
            Local(Root,45-j*5,At(45-j*5,21.9,3.12),"ffe8cb",5.3,8);
        }
        for(int j=0;j<3;j++)for(int k=0;k<5-j;k++) {
            var p=V(5+.77*j,.25+.217*k,1.17);
            Tube(shop,tire,p,p+Up*.208f,.371,24);
        }
        for(int j=-3;j<=3;j++) {
            var p=At(45+j*2,16,4.46);
            trim.Rod(p,p+Z*2+Up*.15f,.015,_iron);
            lit.Triangle(p,p+Z*.68f,p+V(.08,-.82,.37),j%2==0?_wine:_porcelain);
        }
        for(int s=-1;s<=1;s+=2)trim.Rod(At(45+s*6,16),At(45+s*6,16,4.61),.043,_iron);
        Venues.Figure(trim,At(40,19,.13),_rng,1.76,false,-1);
        Venues.Figure(trim,At(42,20,.13),_rng,1.82,false,-2);
        if(Quality>0) {
            Prop(shop,"metal_tool_chest",V(3.6,0,.52),1.23,-.36);
            Prop(shop,"oil_tin",V(3.5,1.24,.52),.26,.17);
            Prop(shop,"tool_cart",V(4.92,0,-1.64),1.08,.05);
            _arc=Bulb(shop,V(4.72,1.14,-1.78),"9cdfff",0,6);
            _sparks=shop.Add(new GpuParticles3D {
                Position=V(4.72,1.13,-1.78),Amount=47,Lifetime=.48,
                ProcessMaterial=new ParticleProcessMaterial {Direction=V(-1,.2,1),Spread=56,
                    InitialVelocityMin=1.4f,InitialVelocityMax=3.9f,Gravity=V(0,-12,0)},
                DrawPass1=new BoxMesh{Size=V(.012,.036,.012),Material=Glow("ffae53",6)}
            });
        }
    }

    void Quayside(Scenery trim,Scenery lit)
    {
        PipeBridges([9,44,86]);
        Warehouse(Root,trim,lit,-1,-24);
        Warehouse(Root,trim,lit,-1,72);
        // Receding gantries and the cable bridge beyond the wharf.
        var deck=At(22,-133,16);
        var bridge=ColorOf("3b4951");
        trim.Solid(deck,V(9,2,300),bridge);
        foreach(int side in new[]{-1,1}) {
            var foot=deck+Z*side*47;
            for(int n=-1;n<=1;n+=2) {
                var p=foot+X*4*n;
                trim.Solid(p,V(2.4,71,3.1),bridge);
                lit.Solid(p+Up*36,V(.58,.46,.63),_wine);
                for(int k=1;k<11;k++) {
                    float run=k*4.6f;
                    trim.Rod(p+Up*(19+1.51f*k),p+Z*run*side,.115,bridge);
                    trim.Rod(p+Up*(19+1.51f*k),p-Z*run*side,.115,bridge);
                }
            }
        }
        for(int k=-18;k<19;k++)lit.Solid(deck+V(4.6,1.26,k*8),V(.5,.39,.57),ColorOf("ffbf77"));
        if(Quality>0) {
            Prop(Root,"barrel_03",At(16,-10,.13),.98);
            Prop(Root,"wooden_crate_01",At(18,-10,.13),1.15,.13);
            Mist(At(9,-7.48,7.96),true);
            Mist(At(44,-7.48,7.96),true);
        }
        for(int i=0;i<4;i++) {
            double d=25+i*5;
            var tower=At(d,-89,26+i*2);
            trim.Rod(tower-Up*37,tower,1.64,_iron,12,.63);
            for(int j=0;j<4;j++)trim.Rod(tower-Up*(j*3+1.3f),tower-Up*j*3,1.26,_wine,12);
            lit.Solid(tower,V(.38,.57,.38),ColorOf("f83511"));
            if(Quality>0)Mist(tower,true);
        }
        var oxide=ColorOf("ac4b2f");var steel=ColorOf("434956");
        var amber=ColorOf("ffb04e");
        for(int i=-1;i<4;i++) {
            double d=17+i*22;
            var p=At(d,-47-Abs(i)*7);
            var crown=p+Up*(27+i*2);
            var boom=p+V(2,24,-16);
            var cab=p+Up*16;
            foreach(int s in new[]{-1,1}) {
                trim.Rod(p+Z*s*4-Up,cab+Z*s*2,.67,oxide);
                trim.Rod(cab+Z*s*2,crown,.31,oxide);
                trim.Rod(cab+Z*s*6,boom,.48,oxide);
                trim.Rod(crown,cab+Z*s*6,.102,steel);
            }
            trim.Rod(boom,crown,.105,steel);
            trim.Rod(boom,boom-Up*12,.06,_shadow);
            trim.Solid(boom-Up*12,V(.7,.96,.57),_iron);
            trim.Solid(cab,V(5,2.86,6),oxide);
            for(int j=0;j<6;j++) {
                float z=(j%2==0?1:-1)*(4-j*.32f);
                trim.Rod(p+V(0,j*2.5,z),p+V(0,(j+1)*2.5,-z),.16,oxide);
            }
            lit.Solid(cab+X*2.52f,V(.12,.77,4.8),amber);
            lit.Solid(crown,V(.37,.45,.36),ColorOf("ff3015"));
            Local(Root,d,cab+X*3,"ffae54",6,12);
        }
        // Staggered cargo, railings and a lattice fence in front of the wharf.
        for(int i=0;i<7;i++) {
            var p=At(7+i*9,-26,.3);
            for(int k=0;k<1+i%3;k++) {
                var mid=p+Up*(1.2f+k*2.43f);
                trim.Solid(mid,V(3,2.4,8.71),k%2==0?_fern:_wine);
                for(int j=-15;j<=15;j++)trim.Solid(mid+V(1.54,0,j*.27),V(.095,2.39,.094),_iron);
            }
        }
        for(int i=0;i<60;i++) {
            var p=At(i+7,-14,.12);
            if(i%3==0)trim.Rod(p,p+Up*2.36f,.052,_iron);
            trim.Rod(p+Up*2.03f,p+Up*2.03f-Z,.034,_iron);
            for(int j=0;j<6;j++) {
                var a=p-Z*(j/6f);
                trim.Rod(a,a+Up*2-Z,.006,_iron,3);
                trim.Rod(a,a+Up*2+Z,.006,_iron,3);
            }
        }
    }
}
