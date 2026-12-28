using Godot;
using static Bellflower.Shop;

namespace Bellflower;

internal sealed partial class YardScenery
{
    readonly Node3D _yard;
    readonly Action<double,double,double,double> _block;
    readonly Random _rng=new(1969);
    public readonly ShaderMaterial Ground=new(){Shader=Load<Shader>("Materials/YardDirt.gdshader")};
    readonly Material _rust=Map("rusty_metal_02",2.55,"b58063");
    readonly Material _zinc=Map("painted_metal_shutter",2.8,"abb3a9");
    readonly Material _wood=Map("brown_planks_04",1.9,"d8b188");
    readonly Material _red=ColorMat("ab3e29",.56f,.13f), _green=ColorMat("12514e",.54f,.21f);
    readonly Material _ivory=ColorMat("f2dcab",.69f), _iron=ColorMat("554539",.63f,.48f);
    readonly Material _black=ColorMat("201f1e",.91f);
    readonly StandardMaterial3D _bulb=Glow("ffe7bc",1);
    readonly ShaderMaterial _window=Window(true), _pane=Window(false);
    readonly Mesh _tire=new TorusMesh {InnerRadius=.215f,OuterRadius=.338f,Rings=28,RingSegments=12};
    const string Face="BarlowCondensed-ExtraBoldItalic",SignPaint="ffedbe";

    public YardScenery(Node3D root,Action<double,double,double,double> block,int quality,IReadOnlyList<YardBay> bays)
    {
        _yard=Group(root,"Salvage rows");
        _block=block;
        Ground.SetShaderParameter("dirt",Load<Texture2D>("Materials/dry_ground_01_Diffuse.jpg"));
        Ground.SetShaderParameter("soil_normal",Load<Texture2D>("Materials/dry_ground_01_nor_gl.jpg"));
        Ground.SetShaderParameter("gravel",Load<Texture2D>("Materials/rock_ground_02_Diffuse.jpg"));
        Ground.SetShaderParameter("stones",Load<Texture2D>("Materials/rock_ground_02_nor_gl.jpg"));
        Ground.SetShaderParameter("distress",Load<Texture2D>("Materials/RoadWear.png"));
        Ground.SetShaderParameter("dust",Load<Texture2D>("Materials/concrete_floor_worn_02_Diffuse.jpg"));
        Ground.SetShaderParameter("packed_normal",Load<Texture2D>("Materials/concrete_floor_worn_02_nor_gl.jpg"));
        Ground.SetShaderParameter("variation",Load<Texture2D>("Materials/Wear.png"));
        var marks=bays.Select(bay=>{
            var sump=bay.At(0,-bay.Length*.5f+.87f);
            return new Vector4(sump.X,sump.Y,Mathf.Cos(bay.Yaw),Mathf.Sin(bay.Yaw));
        }).ToArray();
        Ground.SetShaderParameter("bays",marks);
        Box(_yard,Ground,V(0,-.135,0),V(222,.27,222),false);
        Fence();
        Counter();
        WreckStacks(quality);
        for(int i=0;i<bays.Count;i++)Marker(i,bays[i]);
        Debris(bays);
        Surroundings(quality);
        StaticGeometry.Batch(_yard);
    }

    public static void Cribbing(CarModel auto)
    {
        // Two old timbers carry each exposed hub. Use the real axle positions,
        // which differ between the truck, hot rods and full-size cars.
        var wood=Map("brown_planks_04",1.27,"ae7951");
        foreach(var wheel in auto.Wheels) {
            var at=wheel.Position;
            float half=(at.Y-.12f)*.5f;
            at.X*=.954f;
            at.Y=half*.5f;
            Box(auto.Root,wood,at,V(.29,half,.479)).Rotation=V(0,.082,0);
            Box(auto.Root,wood,at+Up*half,V(.435,half,.228)).Rotation=V(0,-.047,0);
        }
    }

    void Fence()
    {
        for(int side=-1;side<=1;side+=2) {
            var line=Group(_yard,"Side fence",V(13.51*side,0,0));
            line.Rotation=V(0,-side*Math.PI/2,0);
            Panels(line,-8,8);
            int x=side*9;
            for(int j=0;j<2;j++) {
                var end=Group(_yard,"Back fence",V(x,0,j==0?-7.73:7.73));
                end.Rotation=V(0,j*Math.PI,0);
                Panels(end,-6,6);
            }
        }
        void Panels(Node3D row,int from,int to) {
            for(int i=from;i<to;i++) {
                var mat=_rng.Next(5)==1?_rust:_zinc;
                double h=1.97+_rng.NextDouble()*.108;
                Box(row,mat,V(i+.5,h*.5-.03,0),V(.997,h,.04));
                for(int k=0;k<8;k++)
                    Box(row,mat,V(i+.067+k*.125,h*.5-.03,.021),V(.037,h,.029));
            }
            for(int i=from;i<=to;i+=2)Tube(row,_iron,V(i,0,.078),V(i,2.13,.078),.057,8);
            foreach(double y in new[]{.345,1.62})Box(row,_rust,V((from+to)*.5,y,.056),V(to-from,.08,.065));
            for(int i=from;i<=to;i+=4) {
                Tube(row,_iron,V(i,2.1,.078),V(i,2.48,.28),.027,7);
                for(int k=0;k<3 && i+4<=to;k++) {
                    var at=V(i,2.16+k*.154,.116+k*.08);
                    Tube(row,_iron,at,at+X*4,.007,4,false);
                }
            }
        }
        var gate=Group(_yard,"Tow gate",V(0,0,7.78));
        gate.Rotation=V(0,Math.PI,0);
        for(int side=-1;side<=1;side+=2) {
            Box(gate,_rust,V(3*side,1.51,0),V(.22,3.02,.24));
            Box(gate,_green,V(1.5*side,.63,0),V(2.97,1.26,.058));
            for(int i=0;i<=14;i++)
                Tube(gate,_iron,V((i+.5)*.2*side,1.26,0),V((i+.5)*.2*side,2.3,0),.019,6);
            foreach(double y in new[]{.11,1.25,2.3})Box(gate,_iron,V(1.5*side,y,0),V(3,.096,.098));
            Tube(gate,_iron,V(.04*side,.15,.067),V(2.9*side,1.23,.067),.048,6);
        }
        Box(gate,_ivory,V(0,2.88,0),V(6.87,.812,.152));
        Box(gate,_red,V(0,2.88,.086),V(6.74,.692,.031));
        Sign(gate,"TOW TRUCKS ONLY",V(0,2.89,.106),.61,SignPaint,Face);
        Box(gate,_ivory,V(0,1.71,.083),V(1.46,.58,.043));
        Sign(gate,"NO EXIT",V(0,1.71,.111),.425,"8c2418");
    }

    void Counter()
    {
        var hut=Group(_yard,"Walt's counter",V(0,0,-8.14));
        var trim=Map("raw_plank_wall",2.8,"d8c398");
        // An actual service window. Leave a slot under the sign to pass parts through.
        Box(hut,trim,V(0,1.57,-2.83),V(6.26,3.14,2.02));
        Box(hut,trim,V(-2.57,1.57,-.91),V(1.12,3.14,1.82));
        Box(hut,trim,V(2.18,1.57,-.91),V(1.9,3.14,1.82));
        Box(hut,trim,V(-.39,2.78,-.91),V(3.24,.72,1.82));
        Box(hut,_wood,V(-.39,.544,-.91),V(3.24,1.088,1.82));
        Facade(hut);
        Box(hut,Map("wood_table_worn",1.1,"d1b484"),V(-.39,1.116,.545),V(3.28,.104,1.048));
        foreach(float x in new[]{-1.826f,1.062f}) {
            Box(hut,_green,V(x,.543,.931),V(.086,1.086,.086));
            Tube(hut,_iron,V(x,.536,.913),V(x,1.1,.386),.026);
        }
        _block(-.39,-7.61,3.28,1.07);
        var glass=_pane;
        Quad(hut,glass,V(-.39,2.116,.043),3.22,.662);
        for(int i=0;i<=8;i++) {
            bool full=i<=2||i>=6;
            Box(hut,_green,V(-2+i*.402,full?1.786:2.12,.059),V(.036,full?1.34:.675,.052));
        }
        Quad(hut,glass,V(-1.597,1.472,.043),.805,.658);
        Quad(hut,glass,V(.412,1.472,.043),.805,.658);
        Box(hut,Map("wood_table_worn",1.84,"be946e"),V(-.39,1.128,-.788),V(3.22,.07,1.632));
        StockShelves(hut);
        ServiceBell(hut);
        Box(hut,_bulb,V(-.39,2.361,-.72),V(1.891,.048,.125),false);
        Prop(hut,"metal_toolbox",V(-1.56,1.163,-.536),.259,.234);
        Prop(hut,"cardboard_box_01",V(.665,1.163,-.516),.37,-.193);
        foreach(double y in new[]{1.15,1.81,2.45})
            Box(hut,_green,V(-.392,y,.05),V(3.29,.06,.056));
        Box(hut,_carmine,V(-.39,1.791,.094),V(1.646,.355,.042));
        Letter(hut,"PARTS COUNTER",V(-.39,1.796,.121),.238);
        Prop(hut,"metal_toolbox",V(-1.524,1.17,.274),.243,-.184);
        Prop(hut,"oil_tin",V(.832,1.17,.27),.216,-.421);
        Hardware.Tool(hut,"Ratchet",V(-1.359,1.169,.748),1.26);
        Hardware.Tool(hut,"SocketRail",V(.362,1.169,.273),1.21);
        Prop(hut,"small_oil_can_01",V(-1.664,1.17,.686),.214,.227);
        var notice=Group(hut,"Terms",V(-2.598,1.532,.049));
        Box(notice,_letter,default,V(.806,.622,.073));
        Box(notice,_carmine,V(0,.198,.045),V(.791,.2,.018));
        foreach(int x in new[]{-1,1})
            foreach(int y in new[]{-1,1})
                Tube(notice,_iron,V(x*.362,y*.267,.036),V(x*.362,y*.267,.06),.012,8);
        Sign(notice,"NOTICE",V(0,.201,.057),.158,SignPaint);
        Sign(notice,"CASH ONLY",V(0,-.014,.045),.152,"37251c");
        Sign(notice,"NO RETURNS",V(0,-.202,.045),.126,"37251c");
        Box(hut,Map("brown_planks_04",1.77,"89755d"),V(0,3.17,-1.7),V(6.74,.19,4.92));
        Canopy(hut);
        Marquee(hut);
        foreach(int s in new[]{-1,1}) {
            double mount=s==1?2.917:-2.621;
            Prop(hut,"industrial_wall_lamp",V(mount,2.082,.235),.393,Math.PI);
            Ball(hut,_bulb,V(mount,2.118,.299),V(.082,.078,.082),12,false);
            double x=s==1?3.014:-2.84;
            if(s<0)DrainDrum(_yard,V(x,.038,-7.029));
            else Prop(_yard,"barrel_03",V(x,.034,-7.029),.91,s*.92);
            _block(x,-7.029,.653,.68);
        }
    }

    void Marker(int i,YardBay bay)
    {
        int s=WreckingYard.Side(i);
        var foot=bay.At(s*1.493f,-bay.Length/2+1.06f);
        var p=V(foot.X,0,foot.Y);
        var marker=Group(_yard,"Bay "+SalvageLot.Bay(i),p);
        marker.Rotation=V(0,-s*1.252,0);
        Box(marker,_iron,V(0,.861,0),V(.064,1.722,.064));
        Box(marker,_ivory,V(0,1.534,.051),V(.553,.463,.037));
        Box(marker,s<0?_red:_green,V(0,1.534,.074),V(.504,.41,.018));
        Sign(marker,SalvageLot.Bay(i),V(0,1.54,.09),.36,SignPaint,Face);
        Box(marker,_wood,V(0,.071,0),V(.445,.142,.29));
        _block(p.X,p.Z,.413,.488);
        var stash=bay.At(s*1.631f,bay.Length/2-.86f);
        var at=V(stash.X,0,stash.Y);
        if(i%3==2)at=V(s*9.274,0,-6.366);
        if(i%3==0) {
            Prop(_yard,"wooden_crate_01",at,.49,s*.16);
            Prop(_yard,"metal_jerrycan_green",at+Up*.49f,.445,-.24);
        } else if(i%3==1) {
            Prop(_yard,"barrel_03",at,.917,s*1.03);
        } else Tires(at,4);
        _block(at.X,at.Z,.684,.69);
    }

    void Tires(Vector3 at,int count)
    {
        for(int i=0;i<count;i++) {
            var p=at+V(.035*Math.Sin(i),.109+.213*i,i%2*.035);
            var tire=Render(_yard,_tire,_black,p);
            tire.Scale=V(1,1.73,1);
            Tube(_yard,_black,p-Up*.085f,p+Up*.085f,.334,30);
            Tube(_yard,_iron,p+Up*.071f,p+Up*.09f,.202,26);
            Tube(_yard,_black,p+Up*.089f,p+Up*.092f,.157,22);
            for(int j=0;j<3;j++) {
                var edge=p+Up*((j-1)*.049f);
                Tube(_yard,_black,edge-Up*.017f,edge+Up*.017f,.342,30);
            }
        }
    }

    void WreckStacks(int quality)
    {
        // Only the six numbered bays are for picking. Strip the loose trim and
        // seat each hulk on the roof below it, with the frame down on the steel.
        string[][] piles=[
            ["biscayne","custom","f100"],["f85","falcon"],
            ["delivery","belair"],["old88","ranchero","nova"]
        ];
        for(int i=0;i<piles.Length;i++) {
            int side=i<2?-1:1;
            float z=i%2==0?-3.27f:3.24f;
            var position=V(side*11.138,0,z);
            var pile=piles[i];
            float top=0;
            int count=quality==0?2:pile.Length;
            for(int level=0;level<count;level++) {
                var wreck=Car.Create(Catalogue.Models[pile[level]],69+i*3+level,.997);
                if(wreck.ModelId=="falcon")wreck.Roof=wreck.Finish="4a9d9b";
                if(wreck.ModelId=="biscayne")wreck.Finish="7997ac";
                wreck.Panels.Strike(level==0?ImpactZone.Front:ImpactZone.Rear,.98);
                wreck.Panels.Strike(side>0?ImpactZone.LeftDoor:ImpactZone.RightDoor,.97);
                wreck.Panels.Strike(side>0?ImpactZone.LeftRear:ImpactZone.RightFront,.88);
                wreck.Fitted.Remove(Slot.Wheels);
                wreck.Fitted.Remove(Slot.Tires);
                var shell=new CarModel(_yard,wreck,false,shine:false,wreck:true);
                bool loaded=level+1<count;
                shell.StripBody(side<0?level:3+level,stacked:true);
                shell.SalvageAxles(_iron);
                // Measure each frame. The F-100 rails sit higher than a coupe's.
                float y=top-shell.FrameBottom()-(level==0?.008f:.075f);
                if(level==0)shell.Shadows[0].Position-=Up*y;
                else shell.Shadows[0].Hide();
                shell.Root.Position=position+V(level==0?0:level==1?-.135:.04,y,level==1?.21:-.08);
                double angle=((i+level)%2==0?0:Math.PI)+side*(level==0?.046:level==1?-.191:.152);
                shell.Root.Rotation=V(loaded?0:(i%2==0?-.057:.068),angle,loaded?0:-side*.059);
                if(loaded)top=y+shell.FlattenRoof();
                if(level==0 && i is 1 or 2)LeanDoor(shell,side,position);
            }
            _block(position.X,position.Z,3.18,5.8);
        }
        foreach(int s in new[]{-1,1}) {
            var center=V(s*6.688,0,-7.23);
            for(int i=0;i<=3;i++)
                Box(_yard,_iron,center+V((i-1.5)*1.27,1.06,0),V(.063,2.12,.085));
            for(int i=0;i<3;i++) {
                Box(_yard,_wood,center+Up*(.21f+i*.696f),V(3.91,.078,.8));
                for(int j=-2;j<=2;j++) {
                    var wheel=center+V(j*.716,.596+i*.696,.032);
                    if(i==2 && (j==2||j==-1))continue;
                    var tire=Render(_yard,_tire,_black,wheel);
                    tire.Rotation=V(Math.PI/2,0,0);
                    tire.Scale=V(1,1.748,1);
                    if((i+j)%3==0)continue;
                    Tube(_yard,_rust,wheel-Z*.081f,wheel+Z*.086f,.219,22);
                    Tube(_yard,_iron,wheel+Z*.054f,wheel+Z*.091f,.15,16);
                    Tube(_yard,_zinc,wheel+Z*.09f,wheel+Z*.103f,.07,14);
                    for(int k=0;k<5;k++) {
                        float a=k*Mathf.Tau/5;
                        var stud=wheel+V(.114*Math.Sin(a),.114*Math.Cos(a),.09);
                        Tube(_yard,_black,stud,stud+Z*.008f,.019,7);
                    }
                }
            }
            _block(center.X,center.Z,3.945,.87);
            var pile=V(s*4.65,0,6.94);
            Tires(pile,5);
            Tires(pile+X*s*.793f,3);
            _block(s*5.04,6.94,1.53,.76);
            var crates=V(s*7.69,0,6.86);
            Prop(_yard,"wooden_crate_01",crates,.607,.125);
            Prop(_yard,"wooden_crate_01",crates+Up*.607f,.504,-.175);
            Prop(_yard,"metal_trash_can",crates+X*s, .811, .271);
            _block(s*8.182,6.86,1.983,1.13);
        }
    }

    void LeanDoor(CarModel shell,int side,Vector3 pile)
    {
        // Reuse the actual door, complete with its handle, paint and impact
        // marks. Its lower edge rests on the ground inside the stack boundary.
        var door=shell.Nodes[side<0?"DoorRight":"DoorLeft"];
        door.Reparent(_yard,false);
        door.Show();
        door.Position=default;
        door.Rotation=V(side*.061,side*.118,-side*.36);
        // Rotating the bounding box alone leaves a gap under curved doors.
        var lo=Vector3.Inf;
        var hi=-Vector3.Inf;
        foreach(var mesh in Walk(door).OfType<MeshInstance3D>().Where(m=>m.Visible)) {
            var transform=_yard.GlobalTransform.AffineInverse()*mesh.GlobalTransform;
            foreach(var point in mesh.Mesh.GetFaces()) {
                var p=transform*point;
                lo=lo.Min(p);hi=hi.Max(p);
            }
        }
        var center=(hi+lo)*.5f;
        door.Position=pile+V(-side*1.124-center.X,-lo.Y-.018,-center.Z+.454);
    }

    // Dry grass takes hold at the edge of old pours and where a car
    // shields it from tires. Use the parked pose to keep the lanes clear.
    void Verge(Scenery bits,IReadOnlyList<YardBay> bays)
    {
        var rng=new Random(3489);
        double Rand()=>rng.NextDouble();
        var blades=new[]{"8a8137","a58b4f","b9955c","6f7339","9b8539","b9a156"}.Select(ColorOf).ToArray();
        var stones=new[]{"a58d74","72665a","9f9386","8a7661","b99977","786555"}.Select(ColorOf).ToArray();
        void Clump(double x,double z,double spread,double high) {
            for(int k=0;k<26;k++) {
                var foot=V(x+(Rand()-.5)*spread,-.003,z+(Rand()-.5)*spread*.75);
                double a=Rand()*Math.Tau;
                var dir=V(Math.Cos(a),0,Math.Sin(a));
                var width=dir.Cross(Up)*(.006f+.009f*(float)Rand());
                float h=(float)(high*(.31+.78*Rand()));
                var stem=foot+Up*h*.63f+dir*(float)(Rand()*h*.32);
                var tip=stem+Up*h*(float)(Rand()*.42-.066)+dir*h*(float)(.16+Rand()*.55);
                var blade=blades[rng.Next(blades.Length)];
                bits.Face(foot-width,foot+width,stem+width*.48f,stem-width*.48f,blade*.81f);
                bits.Triangle(stem-width*.48f,stem+width*.48f,tip,blade);
                if(k%8==1) {
                    var head=tip+Up*h*.29f;
                    bits.Triangle(tip-width*.42f,tip+width*.42f,head,ColorOf("d5b972"));
                }
            }
            for(int k=0;k<8;k++) {
                var point=V(x+(Rand()-.5)*spread*1.95,-.007,z+(Rand()-.5)*spread);
                double r=.009+.032*Rand();
                bits.Rod(point,point+V(.004,r*.61,.004),r,stones[rng.Next(stones.Length)],5,.5);
            }
        }
        for(int i=0;i<bays.Count;i++) {
            var b=bays[i];
            int side=WreckingYard.Side(i);
            foreach(float t in new[]{.19f,.51f,.77f}) {
                var p=b.At(side*(b.Width*.48f+.11f),(t-.5f)*b.Length);
                Clump(p.X,p.Y,.31,.086+.128*Rand());
            }
            var sign=b.At(side*1.493f,-b.Length*.5f+1.06f);
            Clump(sign.X+side*.22,sign.Y-.011,.27,.149);
        }
        foreach(int s in new[]{-1,1}) {
            for(int k=0;k<18;k++)
                Clump(s*(9.842+Rand()*.43),(Rand()-.5)*12,.57,.145+.265*Rand());
            for(int k=0;k<6;k++)
                Clump(s*(3.37+.73*Rand()),-7.71+Rand()*1.336,.383,.12+.254*Rand());
            Clump(s*2.767,-6.246,.525,.17);
            Clump(s*1.193,-6.08,.21,.108);
            Clump(s*4.862,6.45,.519,.227);
            Clump(s*7.171,6.512,.271,.209);
        }
    }

    void Debris(IReadOnlyList<YardBay> bays)
    {
        var bits=new Scenery();
        var sand=new[]{"89745f","786556","a88769","c8a681","775743","665947"}.Select(ColorOf).ToArray();
        for(int i=0;i<1650;i++) {
            double x=_rng.NextDouble()*18.8-9.4,z=_rng.NextDouble()*15.3-7.65;
            double d=.006+.022*_rng.NextDouble();
            if(Math.Abs(x)>7.8 || Math.Abs(z)>6.66)d*=1.7;
            bits.Rod(V(x,-.016,z),V(x,d*.47,z+.004),d,sand[_rng.Next(sand.Length)],5,.53);
        }
        for(int i=0;i<162;i++) {
            int side=_rng.Next(2)*2-1;
            var p=i<92?V(side*(13.4-_rng.NextDouble()*.624),0,_rng.NextDouble()*15-7.5)
                :V(side*(4.3+_rng.NextDouble()*4.76),0,(_rng.Next(2)*2-1)*(7.49-_rng.NextDouble()*.461));
            for(int j=0;j<26;j++) {
                var leaf=p+V(_rng.NextDouble()*.37-.18,0,_rng.NextDouble()*.35-.17);
                var tip=leaf+V(_rng.NextDouble()*.19-.08,_rng.NextDouble()*.32+.021,_rng.NextDouble()*.181-.09);
                bits.Triangle(leaf,leaf+V(.015,0,(j%3-1)*.022),tip,ColorOf(j%3==0?"887334":"a99359"));
            }
        }
        Verge(bits,bays);
        bits.Build(_yard,Scenery.Finish(doubleSided:true));
        var card=ColorMat("c0ab81");
        for(int i=0;i<18;i++) {
            var p=V((_rng.Next(2)*2-1)*(2.98+_rng.NextDouble()*5.6),.003,_rng.NextDouble()*14.4-7.2);
            var litter=Group(_yard,"Old ticket",p);
            litter.Rotation=V(0,_rng.NextDouble()*6.28,0);
            Box(litter,card,default,V(.113,.003,.192),false);
            for(int k=0;k<4;k++)
                Box(litter,_iron,V(-.011,.002,-.06+k*.032),V(.067,.001,.004),false);
        }
    }

    void Surroundings(int quality)
    {
        var leaves=Scenery.Foliage(quality==0);
        var palms=new[]{Neighborhood.Palm(393,12.21f),Neighborhood.Palm(412,15.67f),Neighborhood.Palm(249,9.35f)};
        for(int i=0;i<26;i++) {
            double angle=i*2.4,distance=15+_rng.NextDouble()*32;
            var p=V(Math.Sin(angle)*distance,0,Math.Cos(angle)*distance);
            var tree=Render(_yard,palms[i%3],leaves,p);
            tree.Rotation=V(0,i*.734,0);
        }
        var backdrop=new Scenery();
        for(int i=0;i<16;i++) {
            double a=i*.393;
            var at=V(Math.Sin(a)*42,0,Math.Cos(a)*42);
            double h=_rng.Next(4,9);
            backdrop.Solid(at+Up*(float)h/2,V(16,h,12),ColorOf(i%2==1?"9f8668":"b4a393"),a);
            backdrop.Solid(at+Up*(float)h,V(16.36,.55,12.86),ColorOf("554942"),a);
            backdrop.Rod(at,at+Up*(float)(h+1.53),.414,ColorOf("766b61"),10);
        }
        // Two spans of sagging power lines follow the service road.
        for(int i=0;i<5;i++) {
            var p=V(-42+i*21,0,-13.824);
            var wood=ColorOf("594132");
            backdrop.Rod(p,p+Up*9.08f,.155,wood,10,.685);
            backdrop.Solid(p+Up*8.217f,V(.153,.181,3.485),wood);
            backdrop.Rod(p+V(.17,6.42,0),p+V(.17,7.438,0),.313,ColorOf("655c52"),12);
            for(int j=-2;j<=2;j++) {
                var cable=p+V(0,8.505,j*.733);
                backdrop.Rod(cable-Up*.23f,cable,.073,ColorOf("3e4840"),7);
                if(i==4)continue;
                Vector3 Point(float t)=>cable+V(21*t,-3.8*t*(1-t),0);
                for(int k=0;k<10;k++)backdrop.Rod(Point(k*.1f),Point((k+1)*.1f),.017,ColorOf("252624"),5);
            }
        }
        backdrop.Build(_yard);
        Venues.Skyline(_yard,default,false,73,68,129);
        for(int s=-1;s<=1;s+=2) {
            var pole=V(13.117*s,0,s*2.183);
            Tube(_yard,_wood,pole,pole+Up*6.94f,.134,11,true,.72);
            Box(_yard,_iron,pole+Up*6.61f,V(.19,.156,1.743));
            _block(pole.X,pole.Z,.31,.31);
            for(int i=-1;i<=1;i+=2) {
                var at=pole+V(-s*.116,6.668,i*.511);
                var lamp=Group(_yard,"Flood",at);
                lamp.Basis=Basis.LookingAt(V(s,.66,-i*.442),Up);
                Box(lamp,_iron,default,V(.66,.52,.26));
                Box(lamp,_bulb,Z*.139f,V(.543,.412,.033),false);
            }
        }
    }

    public void Lights(Node3D root,bool night,bool gold,int quality,bool wet)
    {
        _bulb.EmissionEnergyMultiplier=night?5.1f:gold?2.4f:.29f;
        _neon.SetShaderParameter("power",night?1f:gold?.92f:.67f);
        float spill=night?.875f:gold?.67f:.21f;
        _cabinet.SetShaderParameter("spill",spill);
        Ground.SetShaderParameter("spill",spill);
        var sky=Atmosphere.Panorama(night?Light.Night:gold?Light.Sunset:Light.Day);
        if(sky!=null) {
            _window.SetShaderParameter("sky_map",sky);
            _pane.SetShaderParameter("sky_map",sky);
            Ground.SetShaderParameter("sky_map",sky);
        }
        _window.SetShaderParameter("lamp",night?.742f:gold?.528f:.124f);
        Ground.SetShaderParameter("wet",wet);
        Ground.SetShaderParameter("dark",night);
        _concrete.SetShaderParameter("wet",wet);
        Bulb(root,V(-.39,2.175,-8.86),"ffdfab",night?1.22:1.68,2.617);
        if(!night&&!gold)return;
        foreach(double x in new[]{-2.74,0,2.74})
            Spot(root,V(x,5.075,-6.967),V(x,3.764,-7.61),"ffdd9e",night?.61:.47,2.86,63);
        for(int s=-1;s<=1;s+=2) {
            Bulb(root,V(s==1?2.917:-2.621,2.12,-7.72),"ffb75c",night?1.77:1.04,5.66);
            var at=V(s*12.823,6.38,s*2.183);
            Spot(root,at,V(-s*.85,0,-s*.84),s<0?"ffcf92":"d3e5ff",night?16.8:3.7,26,59,night && quality>0);
        }
    }
}
