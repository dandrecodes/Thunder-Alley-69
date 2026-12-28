using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public sealed partial class CarModel
{
    public readonly Car Car;
    public readonly Model Model;
    public readonly int DisplayYear;
    readonly float _exposure;
    public readonly Node3D Root, Body, Chassis;
    public readonly Node3D? Motor, Gear;
    public readonly List<Node3D> Wheels=[];
    readonly List<Node3D[]> _wheelPieces=[];
    readonly List<MeshInstance3D>[] _rubber=[[],[],[],[]];
    readonly float[] _load=[-1,-1,-1,-1];
    public void Deflect(float pitch,float roll,float lift=0)
    {
        for(int i=0;i<4;i++) {
            float weight=Math.Clamp(.69f+(i<2?-pitch:pitch)*9+(i%2==0?roll:-roll)*6,0,1.25f)
                *Math.Clamp(1-lift*8,0,1);
            if(Math.Abs(weight-_load[i])<.013f)continue;
            _load[i]=weight;
            foreach(var mesh in _rubber[i])mesh.SetInstanceShaderParameter("tire_load",weight);
        }
    }
    float _glow;
    public void BrakeGlow(double heat)
    {
        float glow=Mathf.SmoothStep(.69f,1.38f,(float)heat);
        if(Math.Abs(glow-_glow)<.005f)return;
        _glow=glow;
        foreach(var (key,coat) in _finish)
            if(key.Slot==Slot.Brakes)coat.SetShaderParameter("brake_heat",glow);
    }
    public readonly List<MeshInstance3D> Shadows=[];
    public readonly bool[] TireFitted=new bool[4];
    public readonly Dictionary<string,Node3D> Nodes=new();
    public readonly Dictionary<string,Vector3> Marks=new();
    public readonly List<SpotLight3D> Beams=[];
    public readonly List<SpotLight3D> RearLights=[];
    // The rear lenses are the light source. Keep the projected spill soft,
    // especially on clear-coated wet asphalt at a grazing angle.
    const float RunningLens=1.85f, BrakeLens=5.8f;
    const float RunningSpill=.18f, BrakeSpill=.43f;
    // Preserve the fluting and the darker backing of a red lens as it lights.
    readonly List<(StandardMaterial3D Lens,float Brightness)> _tailGlass=[];
    public readonly double Belt, EngineScale, EngineZ;
    public Vector3 Driver => At("DriverEye");
    public bool HasGate=>Model.Shape is "truck" or "ute" or "buck" or "wagon";
    public string RearPanel=>HasGate?"Tailgate":Model.Shape=="panel"?"Hatch":"Trunk";
    public string RearSpace=>Model.Shape is "wagon" or "panel"?"Cargo area":HasGate?"Bed":"Trunk";
    public float Hood,Door,Passenger,Trunk;
    // From the driver's seat, lean a little toward the center for the garage
    // inspection. Maintain a separate, forward-facing view for racing.
    public Vector3 DashEye=>Driver+V(.153,-.008,.065);
    public static readonly Vector3 DashDirection=V(.142,-.318,-1).Normalized();
    public const float DashFov=69.5f, RoadFov=76.7f, RoadYaw=-.049f, RoadPitch=-.187f;
    public static readonly Vector3 RoadEyeOffset=V(.032,-.055,.053);
    public bool Detail;
    public float Lowered => Car.Grade(Slot.Springs)==1 ? -.0381f:0;
    public int Index {get;set;}
    readonly bool _lamps;
    (bool Long,bool Dual)? _exhaust;
    readonly Dictionary<string,Material> _materials=[];
    readonly Dictionary<(Slot Slot,string Material),ShaderMaterial> _finish=[];
    readonly List<ShaderMaterial> _washable=[];
    Vector2 _roadFilm=Vector2.Inf;
    public void UpdateRoadFilm()
    {
        var film=new Vector2((float)Car.RoadDirt,Math.Clamp((float)Car.WetSeconds/Car.DrySeconds,0,1));
        if(film==_roadFilm)return;
        _roadFilm=film;
        foreach(var mat in _washable)mat.SetShaderParameter("road_film",film);
    }
    readonly Dictionary<string,List<MeshInstance3D>> _components=[];
    readonly Node3D _steering;
    public float SteeringAngle {get;private set;}
    readonly Vector3 _hoodRest, _hoodOffset;
    readonly Transform3D _motorRest;
    readonly (Node3D Tube,Vector3 Tank,Vector3 Port)[] _coolantLines=[];
    readonly bool _wreck;
    public CarModel(Node3D parent, Car car,bool detail=true,bool lights=false,bool shine=true,bool wreck=false)
    {
        _wreck=wreck;
        Car=car;Model=car.Model; Detail=detail; _lamps=lights;
        Root=Group(parent,"Car_"+Model.Id);
        DisplayYear=PartFinish.CalendarYear(Root);
        _exposure=PartFinish.Exposure(DisplayYear,Model.Year);
        Chassis=Group(Root,"Suspension");
        Body=Install(Chassis,Model.Id);
        Body.Name="Bodywork";
        Body.Position=Up*Lowered;
        _steering=Nodes["Steering"];
        // The mechanical datum is fixed even when a tall hood needs a
        // different hinge line to clear its cowl.
        _hoodRest=Nodes["Hood"].Position;
        _hoodOffset=Nodes.TryGetValue("HoodAxis",out var pivot)?pivot.Position-_hoodRest:Vector3.Zero;
        Belt=_hoodRest.Y+.031;
        (EngineScale,EngineZ)=EngineMount.For(Model,Belt);
        if(detail) {
            Motor=Install(Chassis,car.Engine.Layout switch { "I4"=>"Four","I6"=>"Six",_=>car.Engine.Early?"Flathead":"V8" });
            Motor.Position=V(0,Lowered,EngineZ);
            Motor.Scale=Vector3.One*(float)EngineScale;
            _motorRest=Motor.Transform;
            _coolantLines=new[]{"UpperHose","LowerHose"}.Select(name=>
                (Nodes[name],Nodes[name+"Tank"].Position,Nodes[name+"Port"].Position)).ToArray();
            // Anchor the rear of the master cylinder and harness in front of the
            // body-specific firewall. Keep 13 mm for the engine's idle movement.
            if(Nodes.TryGetValue("Bulkhead",out var wall)&&Nodes.TryGetValue("FirewallParts",out var harness)) {
                double back=Motor.ToLocal(wall.GlobalPosition).Z;
                harness.Position=V(0,0,Math.Min(0,back-.526));
            }
            Gear=Install(Chassis,"RunningGear");
            AlignRunningGear(Gear);
            ExhaustFit.Fit(Model,key=>Nodes.GetValueOrDefault(key));
            AttachDriveline();
            PositionInduction();
            MillPlates();
        }
        double r=Model.Radius;
        Contact(0,0,Model.Width*.044,Model.Length*.036,.72f);
        for (int i=0;i<4;i++) {
            int sign=i%2==0?-1:1;
            double thick=WheelTrim.Width(car.Fitted.GetValueOrDefault(Slot.Tires)?.Spec,i>1);
            double track=WheelTrim.TrackOffset(Model,i>1,thick);
            var baseNode=Group(Root,"Wheel"+i,V(sign*track,r,i<2?Model.FrontZ:Model.RearZ));
            Contact(baseNode.Position.X,baseNode.Position.Z,.69*thick,.84,.91f,true);
            var wheel=Scene(baseNode,"Cars/Wheel.glb");
            wheel.Scale=V(sign*thick*r/.35,r/.35,r/.35);
            Wheels.Add(baseNode);
            var pieces=Walk(wheel).OfType<Node3D>().Where(n=>n is not MeshInstance3D && n.GetChildren().Any(c=>c is MeshInstance3D)).ToArray();
            _wheelPieces.Add(pieces);
            foreach(var m in Walk(wheel).OfType<MeshInstance3D>()) {
                Surface(m,true);
                if(m.GetParent().Name.ToString() is "Rubber" or "WhiteRing" or "NarrowWhite" or "Redline" or "Slick")
                    _rubber[i].Add(m);
                // One set of tyres has one condition but four different scuff patterns.
                if(i>0)m.SetInstanceShaderParameter("wheel_shift",V(i*.297,i*.173,i*.421));
            }
            DressWheel(i,car.Fitted.GetValueOrDefault(Slot.Wheels)?.Spec,car.Fitted.GetValueOrDefault(Slot.Tires)?.Spec,
                car.Fitted.GetValueOrDefault(Slot.Brakes)?.Spec,false);
        }
        if(Model.Id=="f100") {
            // The crest and both model spears are on the opening hood.
            foreach(int s in new[]{-1,1}) {
                string end=s<0?"L":"R";
                Sign(Nodes["TruckMedal"+end],"F-100",Vector3.Zero,.032,"332e26","BarlowCondensed-SemiBold",s*Math.PI/2);
                Sign(Nodes["TruckSpear"+end],"F  O  R  D",Vector3.Zero,.026,"211d1b","BarlowCondensed-Bold",s*Math.PI/2);
            }
            Sign(Nodes["TruckCrest"],"Ford",Vector3.Zero,.026,"f5ebcf","Yellowtail-Regular",yaw:Math.PI).Rotation=V(.46,Math.PI,0);
        }
        if(Model.Id=="charger") {
            foreach(int s in new[]{-1,1}) {
                if(!Nodes.TryGetValue(s<0?"SailLeft":"SailRight",out var sail))continue;
                var badge=Sign(sail,"Charger",default,.048,car.Blackout?"504d47":"e7ded1","Yellowtail-Regular",pixels:96);
                badge.Rotation=V(-.37,s*Math.PI/2,.015*s);
            }
        }
        if(Model.Id=="210") {
            for(int s=-1;s<=1;s+=2) {
                if(!Nodes.TryGetValue(s<0?"ScriptLeft":"ScriptRight",out var mount))continue;
                var color=car.Blackout?"333333":"f1eae1";
                var logo=Sign(mount,"Chevrolet",V(0,0,0),.054,color,"Yellowtail-Regular",s*Math.PI/2,pixels:94);
                logo.Rotation=V(-.077,s*Math.PI/2,-s*.069);
                var shade=Sign(mount,"Chevrolet",V(-.001*s,-.003,0),.054,"38342c","Yellowtail-Regular",pixels:94);
                shade.Rotation=logo.Rotation;shade.RenderPriority=1;
            }
        }
        Deflect(0,0);
        BodyScripts();
        _washable.Add(NumberPlate.Mount(Nodes["BackPlate"],car,true,DisplayYear,shine));
        _washable.Add(NumberPlate.Mount(Nodes["FrontPlate"],car,false,DisplayYear,shine));
        UpdateRoadFilm();
        if(Nodes.ContainsKey("NightLamps")) {
            Show("NightLamps",lights);
            Show("LightGlass",lights);
            Show("LampDoors",!lights);
        }
        if(lights && shine) {
            foreach(string side in new[]{"Left","Right"}) {
                // The artist sets each lamp center, including vertically stacked
                // pairs. Use the middle of the pair for one beam on each side.
                string first="Lamp"+side+"1",second="Lamp"+side+"2";
                if(Nodes.ContainsKey(first)) {
                    Vector3 pos=At(first);
                    if(Nodes.ContainsKey(second))pos=(pos+At(second))*.5f;
                    AddHeadlight(pos-Z*.048f);
                }
                if(Nodes.ContainsKey("Tail"+side)) {
                    var pos=At("Tail"+side)+Z*.046f;
                    var back=Spot(Chassis,pos,pos+V(0,-.49,1),"ff180d",RunningSpill,2.12,62);
                    back.LightSpecular=.018f;
                    RearLights.Add(back);
                }
            }
        }
        InstrumentsSetup();
        if(Detail)CollectAnchors();
        Appearance();
        ShowDamage(Car.Panels);
    }

    void AlignRunningGear(Node3D gear)
    {
        gear.Scale=V(Model.Width*.0127/.94,Model.Radius/.35,Model.Wheelbase*.0254/2.80);
        gear.Position=V(0,0,(Model.FrontZ+Model.RearZ)/2);
    }

    // All labels are children of their stampings, including opening deck lids.
    void BodyScripts()
    {
        string chrome=Car.Blackout?"353536":"eeeae2";
        string gold=Car.Blackout?"534b39":"ecc36b";
        void Word(string mount,string word,double height,double yaw,string color,bool script=true) {
            if(!Nodes.TryGetValue(mount,out var anchor))return;
            var edge=V(-Math.Sin(yaw)*.001,-.0019,-Math.Cos(yaw)*.001);
            string font=script?"Yellowtail-Regular":"BarlowCondensed-SemiBold";
            Sign(anchor,word,edge,height,"3b3730",font,yaw,pixels:84).RenderPriority=1;
            Sign(anchor,word,Vector3.Zero,height,color,font,yaw,pixels:84);
        }
        // Names belong to the body. Engine callouts are separately removable.
        var (name,size,script)=Model.Id switch {
            "impala"=>("Impala SS",.048,true), "nova"=>("Nova SS",.044,true),
            "chevelle"=>("Chevelle",.048,true), "camaro"=>("Camaro",.050,true),
            "elcamino"=>("El Camino",.050,true), "biscayne"=>("Biscayne",.043,true),
            "gto"=>("G T O",.052,false), "catalina"=>("Catalina",.048,true),
            "gp"=>("G R A N D   P R I X",.029,false), "firebird"=>("Firebird",.049,true),
            "tempest"=>("Tempest",.043,true), "riviera"=>("Riviera",.048,true),
            "gs"=>("GS",.059,false), "442"=>("4 – 4 – 2",.044,false),
            "f85"=>("F-85",.047,false), "comet"=>("Caliente",.050,true),
            "cougar"=>("C O U G A R",.039,false), "cyclone"=>("CYCLONE",.040,false),
            "galaxie"=>("Galaxie",.048,true), "fairlane"=>("Fairlane",.048,true),
            "torino"=>("G T",.044,false), "amx"=>("AMX",.049,false),
            "javelin"=>("Javelin",.050,true), "rambler"=>("American",.046,true),
            "gtx"=>("G T X",.044,false), "coronet"=>("R/T",.058,false),
            "runner"=>("road runner",.040,false), "dart"=>("Swinger",.047,true),
            "d330"=>("330",.045,false), "savoy"=>("Savoy",.041,true),
            "barracuda"=>("Barracuda",.047,true), "signet"=>("Signet",.047,true),
            _=>("",0d,false)
        };
        Word("AvantiScript","Avanti",.055,Math.PI,chrome);
        Word("ChevyNose","Chevrolet",.032,Math.PI,Model.Id=="belair"?gold:chrome);
        Word("ChevyRear","Chevrolet",.032,0,Model.Id=="belair"?gold:chrome);
        foreach (var (side,yaw) in new[]{("Left",-Math.PI/2),("Right",Math.PI/2)}) {
            Word("BelAir"+side,"Bel Air",.048,yaw,gold);
            Word("Delivery"+side,"Chevrolet",.043,yaw,chrome);
            Word("Mustang"+side,"M U S T A N G",.025,yaw,chrome,false);
            Word("Vee"+side,"289",.023,yaw,chrome,false);
            if(size>0)Word("SideName"+side,name,size,yaw,chrome,script);
            Word("FordBird"+side,"Thunderbird",.029,yaw,chrome);
        }
    }

    void Contact(double x,double z,double w,double l,float strength,bool tire=false)
    {
        var m = new ShaderMaterial { Shader=Load<Shader>("Materials/Contact.gdshader") };
        m.SetShaderParameter("density",strength);
        m.SetShaderParameter("tire",tire);
        var shape=new SurfaceTool();
        shape.Begin(Mesh.PrimitiveType.Triangles);
        void Vertex(Vector2 point) {
            shape.SetUV(point*.5f+Vector2.One*.5f);
            shape.SetNormal(Up);
            shape.AddVertex(V(point.X*w*.5,0,point.Y*l*.5));
        }
        const int sides=32;
        for(int i=0;i<sides;i++) {
            Vertex(Vector2.Zero);
            Vertex(Vector2.FromAngle(i*Mathf.Tau/sides));
            Vertex(Vector2.FromAngle((i+1)*Mathf.Tau/sides));
        }
        Shadows.Add(Render(Root,shape.Commit(),m,V(x,.006,z),false));
        shape.Dispose();
    }
    Node3D Install(Node3D parent,string file)
    {
        var obj=Scene(parent,"Cars/"+file+".glb");
        // Some bodies have a contoured stripe split at each door. A second,
        // horizontal stripe would run past its ends and across the fenders.
        bool fittedStripe=file==Model.Id && Car.Livery==2 && obj.FindChild("StripeLeftDoor",true,false)!=null;
        foreach(var n in Walk(obj).OfType<Node3D>()) {
            Nodes[n.Name]=n;
            if(n is MeshInstance3D m) Surface(m,file!=Model.Id,fittedStripe);
        }
        return obj;
    }
    void Surface(MeshInstance3D mi,bool mechanical=false,bool fittedStripe=false)
    {
        if(mi.Mesh==null)return;
        for(int i=0;i<mi.Mesh.GetSurfaceCount();i++) {
            var original=mi.Mesh.SurfaceGetMaterial(i);
            if (original is not StandardMaterial3D sm) continue;
            string name=sm.ResourceName;
            string owner=mi.GetParent().Name.ToString();
            if(mechanical) {
                if(name=="Shadow")continue;
                Slot slot=PartFinish.Assembly(owner);
                bool rim=Model.Id=="f100"&&name=="Black"&&owner=="Steel";
                var id=(slot,rim?"TruckWheel":name);
                if(!_finish.TryGetValue(id,out var coat)) {
                    coat=PartFinish.Component(sm,slot,Car.Fitted.GetValueOrDefault(slot)?.Spec,Car.Engine,
                        rim?Car.Finish:null,slot==Slot.Wheels&&Car.Blackout);
                    _finish[id]=coat;
                    if(slot is Slot.Tires or Slot.Wheels)_washable.Add(coat);
                }
                mi.SetSurfaceOverrideMaterial(i,coat);
                continue;
            }
            if(!_components.TryGetValue(name,out var elements)) _components[name]=elements=[];
            elements.Add(mi);
            // Use the closed position so the pattern stays attached when a panel opens.
            bool painted=name is "Paint" or "Roof" or "Decal";
            var p=painted?Chassis.ToLocal(mi.GlobalPosition):Vector3.Zero;
            bool dash=owner is "Dashboard" or "GloveBox";
            bool panelColor=Car.Livery==4&&owner is "DoorLeft" or "DoorRight";
            bool tailGlass=(name is "Ruby" or "Brake") && (owner is "Tail" or "Bed" or "Trunk");
            bool metal=(name is "Chrome" or "LetterChrome" or "Polish" or "Nickel" or "Iron" or "Satin" or "Alloy")
                && (owner is "Body" or "Nose" or "Tail" or "Hood" or "HoodSkin" or "BlowerHood" or "BlowerCowl"
                    or "Scoop" or "HoodDetails" or "HoodBadges" or "FenderBadges" or "Trunk" or "DoorLeft" or "DoorRight" or "Fenders" or "Bed"
                    or "Cowl" or "Sills" or "Top" or "Windshield" or "Frame" or "Tank" or "NoseBrace" or "Apron");
            string key=metal?name+"Outside":name=="Paint"&&dash?"DashPaint":painted?name+p+(panelColor?"Door":""):
                name is "Ruby" or "Brake" or "Headlamp" or "Lens" or "Glass"?name+owner:name;
            if (!_materials.TryGetValue(key,out var mat)) {
                mat=name switch {
                    _ when metal=>PartFinish.BodyMetal(sm,Car,_exposure),
                    "Paint" when dash=>ColorMat(Car.Finish,.29f,.34f),
                    "Paint"=>Paint(Car.Finish,Car,p,_exposure,plain:fittedStripe||Car.Livery==4&&!panelColor),
                    "Roof"=>Paint(Car.Roof,Car,p,_exposure,true),
                    "Decal"=>Paint("e9e4ce",Car,p,_exposure,plain:true),
                    "Cabin"=>Upholstery(Car.Trim),
                    "Pointer" or "Letter"=>Luminous(name=="Pointer"),
                    "Tyre"=>ColorMat("302f2e",.73f),
                    "Tread"=>ColorMat("2d2c2b",.69f),
                    "Block" or "Cover"=>ColorMat(Car.Engine.Color,.324f,.47f),
                    "Ruby" when owner is "Steering" or "Dashboard"=>ColorMat("7e1a18",.36f,.21f),
                    _ when tailGlass=>TailLens(sm,name=="Ruby"),
                    "Headlamp" when _lamps && owner=="LightGlass"=>_reflector??=Glow("fff0ca",15),
                    "Lens" when _lamps && owner=="LightGlass"=>_prisms??=Glow("ffe3ae",8.5f),
                    "Headlamp" when owner=="LightGlass"=>ColorMat("5b6065",.136f,.921f),
                    "Lens" when owner=="LightGlass"=>ColorMat("c1c6c7",.119f,.789f),
                    "Chrome" or "Polish" when Car.Blackout=>ColorMat("272729",.36f,.72f),
                    "Glass"=>Glass(owner,mi,i),
                    _=>sm
                };
                _materials[key]=mat;
                if((painted||metal||name=="Glass")&&mat is ShaderMaterial exterior)_washable.Add(exterior);
            }
            if(mat!=sm) mi.SetSurfaceOverrideMaterial(i,mat);
        }
    }
    static StandardMaterial3D Upholstery(string tint)
    {
        var trim=SurfaceDetail(new(){ResourceName="Cabin",AlbedoColor=ColorOf(tint),Roughness=.56f});
        trim.NormalTexture=Load<Texture2D>("Materials/brown_leather_nor_gl.jpg");
        trim.NormalScale=.43f;
        trim.Uv1Scale=Vector3.One*1.8f;
        return trim;
    }

    StandardMaterial3D TailLens(StandardMaterial3D original,bool flute)
    {
        var glass=(StandardMaterial3D)original.Duplicate();
        glass.EmissionEnabled=true;
        glass.Emission=ColorOf(flute?(_lamps?"ff0e08":"ff1c08"):"f70603");
        float brightness=flute?1.18f:(_lamps?.72f:.84f);
        glass.EmissionEnergyMultiplier=_lamps?brightness*RunningLens:0;
        _tailGlass.Add((glass,brightness));
        return glass;
    }
    void MillPlates()
    {
        if(Motor==null)return;
        // A local word mark and displacement identify the installed motor after a swap.
        var engine=Car.Engine;
        if(engine.Layout=="V8"&&!engine.Early) {
            var label=engine.Family switch {
                "SBC" or "BBC"=>"Chevrolet","Windsor" or "FE" or "Ford Y"=>"Ford",
                "LA" or "B" or "RB" or "Hemi"=>engine.Name,_=>Model.Make
            };
            for(int s=-1;s<=1;s+=2) {
                var normal=Up.Rotated(Z,-s*.698f);
                var p=V(.185*s,.594,.012*s+.011)+normal*.292f;
                var basis=new Basis(-Z*s,normal.Cross(-Z*s),normal);
                var l=Sign(Nodes["Rockers"],label,p,label.Length>10?.039:.05,"f4ddb9","Yellowtail-Regular",pixels:88);
                l.Basis=basis;
                var shade=Sign(Nodes["Rockers"],label,p+Z*.001f-Up*.0018f,.05,"4e3220","Yellowtail-Regular",pixels:88);
                shade.Basis=basis;shade.RenderPriority=1;shade.FontSize=l.FontSize;shade.PixelSize=l.PixelSize;
            }
        }
        var badge=Sign(Nodes["Air"],engine.Cubes.ToString(),V(0,1.0018,-.063),.042,"ead091","BarlowCondensed-ExtraBoldItalic");
        badge.Basis=new Basis(-X,Z,Up);
    }
    public void RefreshWear(WorkOrder? job=null)
    {
        foreach(var (key,material) in _finish) {
            var part=Car.Fitted.GetValueOrDefault(key.Slot);
            if(job is {NewOn:true}) {
                if(job.Slot==key.Slot)part=job.Replacement;
                else if(job.Slot==Slot.Block&&key.Slot.OnEngine())
                    part=job.Replacement?.Attached.FirstOrDefault(p=>p.Slot==key.Slot)??part;
            }
            PartFinish.Apply(material,part,DisplayYear);
        }
    }
    // Door meshes include the whole door. Measure only glass vertices, once per
    // model. Most bodies also combine the front and rear panes in one surface.
    static readonly Dictionary<(string Model,string Owner),(Vector4 Main,Vector4 Back)> _paneFrames=[];
    internal ShaderMaterial Glass(string owner,MeshInstance3D mesh,int surface,bool inside=false)
    {
        bool side=owner is "DoorLeft" or "DoorRight" or "Top";
        bool windshield=owner=="Windshield";
        if(!_paneFrames.TryGetValue((Model.Id,owner),out var frames)) {
            using var arrays=mesh.Mesh.SurfaceGetArrays(surface);
            var points=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Vector4 Frame(bool back) {
                Vector2 low=Vector2.Inf,high=-Vector2.Inf;
                foreach(var p in points) {
                    if(windshield && (p.Z>=0)!=back)continue;
                    var xy=new Vector2(side?p.Z:p.X,p.Y);
                    low=low.Min(xy);
                    high=high.Max(xy);
                }
                if(!low.IsFinite())return new(0,0,1,1);
                return new(low.X,low.Y,Mathf.Max(.01f,high.X-low.X),Mathf.Max(.01f,high.Y-low.Y));
            }
            frames=(Frame(false),windshield?Frame(true):default);
            _paneFrames[(Model.Id,owner)]=frames;
        }
        bool broken=_wreck&&!inside&&(windshield||side);
        ShaderMaterial glass=new(){Shader=Load<Shader>(inside?"Materials/InsideGlass.gdshader":
            broken?"Materials/YardGlass.gdshader":"Materials/Glazing.gdshader")};
        if(broken) {
            int seed=Model.Year+Model.Pounds;
            bool right=Car.Panels[ImpactZone.RightFront]>=Car.Panels[ImpactZone.LeftFront];
            glass.SetShaderParameter("strike",new Vector2((right?.715f:.261f)+(seed%11-5)*.019f,.37f+seed%9*.038f));
            glass.SetShaderParameter("seed",(float)(seed%57));
            glass.SetShaderParameter("missing",owner==(right?"DoorRight":"DoorLeft") || seed%3==0);
        }
        glass.SetShaderParameter("film",Load<Texture2D>("Materials/Satin.png"));
        glass.SetShaderParameter("residue",Load<Texture2D>("Materials/Wear.png"));
        glass.SetShaderParameter("frame",frames.Main);
        glass.SetShaderParameter("back_frame",frames.Back);
        glass.SetShaderParameter("windshield",windshield);
        glass.SetShaderParameter("side_pane",side);
        glass.SetShaderParameter("sun_band",windshield && Model.Year>=1955);
        if(inside)glass.SetShaderParameter("road_film",_roadFilm);
        if(owner=="Nose")glass.SetShaderParameter("lamp_cover",true);
        return glass;
    }
    public string Summary => string.Join(" ",_components.Keys);
    public void Show(string id,bool yes)
    {
        if(Nodes.TryGetValue(id,out var node))node.Visible=yes;
    }
    public void Appearance(WorkOrder? work=null,bool clean=false)
    {
        // The standard skin and the opening for the blower share the
        // same hinge, including on the less detailed road models.
        bool cutHood=Nodes.ContainsKey("BlowerHood")&&Car.Fitted.GetValueOrDefault(Slot.Intake)?.Spec.Key=="blower";
        Show("HoodSkin",!cutHood);
        Show("BlowerHood",cutHood);
        Show("BlowerCowl",cutHood&&!Car.Scoop);
        Show("Scoop",Car.Scoop);
        Show("HoodDetails",!Car.Scoop&&!cutHood);
        bool originalEngine=Car.Fitted.GetValueOrDefault(Slot.Block)?.Spec.Key==Model.EngineId&&work?.Slot!=Slot.Block;
        Show("HoodBadges",originalEngine);
        Show("FenderBadges",originalEngine);
        if(Model.Year<1935)Show("Utilities",false);
        foreach(var a in Nodes.Keys.Where(s=>s.StartsWith("Stripe",StringComparison.Ordinal))) Show(a,Car.Livery==2);
        RefreshWear(work);
        if (!Detail)return;
        bool Has(Slot s) => work?.Slot==s && (work.OldOff || work.NewOn)?work.NewOn:Car.Fitted.ContainsKey(s);
        Spec? Part(Slot s) => work?.Slot==s && work.NewOn?work.Replacement?.Spec:Car.Fitted.GetValueOrDefault(s)?.Spec;
        bool heads=Has(Slot.Heads)&&work?.Cleared("BankOff")!=true;
        bool assembled=heads&&work?.Cleared("TopEnd")!=true;
        bool induction=assembled&&Has(Slot.Intake);
        var bore=induction&&Has(Slot.Carb)&&work?.CarbClear!=true?Part(Slot.Carb)?.Fit:"";
        bool raised=induction&&Part(Slot.Intake)?.Key=="blower";
        bool air=!string.IsNullOrEmpty(bore) && Has(Slot.Cleaner) && !(work?.CleanerOff??false) && !clean && !raised && bore is not ("6" or "8");
        Show("Air",air && Part(Slot.Cleaner)?.Grade==0);
        Show("AirChrome",air && Part(Slot.Cleaner)?.Grade==1);
        Show("WingNut",air);
        Show("SingleBarrel",bore=="1"); Show("TwoBarrel",bore=="2");
        Show("FourBarrel",bore=="4"); Show("ThreeDeuces",bore=="6"); Show("DualQuads",bore=="8");
        Show("Blower",raised); Show("Manifold",induction);
        foreach(int n in new[]{1,2,4,6,8})Show("Ports"+n,induction&&Part(Slot.Intake)?.Value==n&&!raised);
        foreach(string key in new[]{"SingleBarrel","TwoBarrel","FourBarrel","ThreeDeuces","DualQuads"})
            if(Nodes.TryGetValue(key,out var n)) n.Position=IntakeOffset+Up*(raised?.127f:0);
        var pipes=heads&&Has(Slot.Headers)&&!(work?.Slot==Slot.Block&&work.Current.Anchor=="Mount");
        Show("Headers",pipes && Part(Slot.Headers)?.Grade>0);
        Show("HeadersR",pipes && Part(Slot.Headers)?.Grade>0);
        Show("ManifoldsR",pipes && Part(Slot.Headers)?.Grade==0);
        Show("Manifolds",pipes && Part(Slot.Headers)?.Grade==0);
        Show("Banks",heads);
        bool expose=work?.Cleared("TopEnd")==true;
        Show("Rockers",heads&&!expose);
        Show("ValveGear",heads&&!expose);
        Show("Tank",work?.Slot is not (Slot.Diff or Slot.Axle));
        Show("Deck",!heads);Show("PistonHeads",!heads&&Has(Slot.Pistons));
        bool front=work?.Cleared("CoverOff")==true;
        Show("Chain",front&&work?.Cleared("Chain")!=true);
        Show("CamPlate",front);Show("CamDrive",front&&Has(Slot.Cam));
        Show("DriveBelt",!front);
        Show("TimingLid",!front);
        Show("NoseBrace",!front);
        Show("Ignition",assembled&&Has(Slot.Ignition));
        Show("Plugs",heads&&Has(Slot.Plugs));
        Show("Leads",assembled&&Has(Slot.Plugs)&&Has(Slot.Ignition)&&work?.Slot is not (Slot.Plugs or Slot.Headers));
        Show("Utilities",Model.Year>=1935&&work?.Current.Anchor is not ("Header" or "Plug" or "Mount" or "Head" or "BankOff" or "Cylinder"));
        Show("Radiator",!front&&Has(Slot.Cooling));
        Show("Fan",!front&&Has(Slot.Cooling));
        Show("FuelLine",!string.IsNullOrEmpty(bore)&&work?.Current.Anchor is not ("Lift" or "CarbStud" or "Runner" or "Mount"));
        bool dual=Part(Slot.Exhaust)?.Grade>0;
        ServiceHardware(Part(Slot.Wheels)?.Grade>0,Part(Slot.Bars)?.Grade??0,dual);
        bool tubes=Part(Slot.Headers)?.Grade>0;
        Show("LeftPipe",Has(Slot.Exhaust));
        Show("RightPipe",Has(Slot.Exhaust)&&dual);
        if(_exhaust!=(tubes,dual)) {
            var mesh=ExhaustFit.Connect(Nodes["LeftPipe"],Model,new(EngineScale,EngineZ),Lowered,
                Car.Engine.Cylinders<8,tubes,dual);
            Surface(mesh,true);
            _exhaust=(tubes,dual);
        }
        Show("StockLinks",Has(Slot.Bars)&&Part(Slot.Bars)?.Grade==0);
        Show("Traction",Has(Slot.Bars)&&Part(Slot.Bars)?.Grade==2);
        Show("AntiRoll",Has(Slot.Bars)&&Part(Slot.Bars)?.Grade==1);
        bool truck=Model.Chassis==Bellflower.Model.FordPickup;
        bool springs=Has(Slot.Springs)&&work?.Current.Anchor is not ("Mount" or "Header");
        Show("Suspension",!truck);Show("TruckBeam",truck);
        Show("Springs",!truck&&springs);Show("TruckLeaves",truck&&springs);
        Show("Dampers",Has(Slot.Shocks)&&work?.Current.Anchor is not ("Header" or "Mount"));
        var box=Has(Slot.Gearbox)&&work?.Cleared("Case")!=true;
        Show("Transmission",box);
        Show("Driveline",box&&work?.Cleared("Yoke")!=true);
        Show("Flywheel",!box&&Has(Slot.Block));
        bool clutch=!box&&Has(Slot.Clutch)&&Part(Slot.Clutch)?.Value!=1;
        Show("StreetPlate",clutch&&Part(Slot.Clutch)?.Grade==0); Show("RacePlate",clutch&&Part(Slot.Clutch)?.Grade==1);
        Show("PressurePlate",clutch&&work?.Cleared("Pressure")!=true);
        Show("Converter",!box&&Has(Slot.Clutch)&&Part(Slot.Clutch)?.Value==1);
        Show("DriveTabs",!box&&Has(Slot.Clutch)&&Part(Slot.Clutch)?.Value==1);
        Show("RearCover",Has(Slot.Axle) && Has(Slot.Diff));
        if (Motor!=null) Motor.Visible=Has(Slot.Block);
        for(int i=0;i<Wheels.Count;i++){
            var service=work?.View==Viewpoint.FrontWheel&&i==0;
            bool off=service&&work!.Stage>=2&&work.Current.Anchor is not ("Lug" or "Jack");
            bool rim=Has(Slot.Wheels)&&!off;
            bool brake=Has(Slot.Brakes)&&(!service||work!.Cleared("Knuckle")==false);
            DressWheel(i,rim?Part(Slot.Wheels):null,rim&&Has(Slot.Tires)?Part(Slot.Tires):null,
                brake?Part(Slot.Brakes):null,service&&work!.Current.Anchor!="Jack");
        }
    }
    void DressWheel(int i,Spec? rim,Spec? tire,Spec? brakes,bool uncovered)
    {
        var faces=WheelTrim.Rims(rim,uncovered);
        var rubber=WheelTrim.Rubber(rim==null?null:tire,i>1);
        TireFitted[i]=rubber.Length>0;
        Shadows[i+1].Visible=TireFitted[i];
        bool disc=brakes?.Grade==2&&i<2;
        foreach(var piece in _wheelPieces[i]) {
            string key=piece.Name.ToString();
            piece.Visible=key switch {
                "Disc"=>disc,"Drum"=>brakes!=null&&!disc,_=>faces.Contains(key)||rubber.Contains(key)
            };
        }
    }
    public Vector3 At(string name)
    {
        if(Nodes.TryGetValue(name,out var n))return Root.ToLocal(n.GlobalPosition);
        return Vector3.Zero;
    }
    public void Pose(float hood=0,float door=0,float trunk=0,float passenger=0)
    {
        Hood=hood;Door=door;Trunk=trunk;Passenger=passenger;
        var bonnet=Nodes["Hood"];
        bonnet.Rotation=V(hood*1.166,0,0);
        bonnet.Position=_hoodRest+_hoodOffset-bonnet.Basis*_hoodOffset;
        Nodes["DoorLeft"].Rotation=V(0,-door*1.14,0);
        Nodes["DoorRight"].Rotation=V(0,passenger*1.14,0);
        float swing=trunk;
        if(Nodes.TryGetValue("GateWindow",out var window)) {
            // On a wagon, only the visible span of glass between the
            // channels remains above the belt as the window winds down.
            float exposed=Math.Clamp(1-trunk/.31f,0,1);
            window.Visible=exposed>.002f;
            if(window.Visible)window.Scale=V(1,exposed,exposed);
            swing=Math.Clamp((trunk-.31f)/.69f,0,1);
        }
        Nodes["Trunk"].Rotation=V(swing*(HasGate?Math.PI/2:-.956),0,0);
    }
    EngineMotion _motion;
    public void Animate(float turns,float steer,float roll,float pitch,float rpm,float mph,float temp,bool braking,
        double delta,Dyno? setup=null,double throttle=0,int misfires=0,float tailExposure=1,
        float? frontTurns=null,float turnPerMetre=0)
    {
        for(int i=0;i<Wheels.Count;i++) {
            // The inside front wheel turns more sharply. Only the driven
            // wheels spin up under power, and the outside pair roll farther.
            float x=Wheels[i].Position.X;
            float angle=i<2?Mathf.Atan2(Mathf.Sin(steer),Mathf.Cos(steer)-x*Mathf.Sin(steer)/(float)(Model.Wheelbase*.0254)):0;
            float spin=(i<2?frontTurns??turns:turns)-turnPerMetre*x;
            Wheels[i].Basis=new Basis(Up,-angle)*new Basis(X,-spin);
        }
        Chassis.Rotation=V(pitch,0,roll);
        SteeringAngle=-steer*8;
        _steering.Basis=new Basis(V(0,.318,.948).Normalized(),SteeringAngle);
        _speed.Indicate(mph);
        _tach.Indicate(rpm);
        _temp.Indicate(temp-50);
        float intensity=braking?(_lamps?BrakeLens:2.14f):_lamps?RunningLens:0;
        foreach(var (lens,brightness) in _tailGlass) {
            float power=brightness*intensity*tailExposure;
            if(lens.EmissionEnergyMultiplier==power)continue;
            lens.EmissionEnergyMultiplier=power;
            if(_cracks.TryGetValue(lens,out var cover))cover.SetShaderParameter("power",power);
        }
        foreach(var lamp in RearLights)lamp.LightEnergy=(braking?BrakeSpill:RunningSpill)*_rearBeam.GetValueOrDefault(lamp,1f);
        if(Motor!=null) {
            _motion.Advance(delta,rpm,setup,throttle,misfires);
            // Rock about the crankshaft, keeping the flywheel centered on the gearbox.
            var crank=Up*.44f;
            var basis=new Basis(Z,(float)_motion.Roll);
            var swing=new Transform3D(basis,crank-basis*crank);
            Motor.Transform=_motorRest*swing;
            // These groups share the engine mesh origin but bolt to the body.
            Nodes["Radiator"].Transform=Nodes["Utilities"].Transform=swing.Inverse();
            // The hoses are children of the fixed tank. Shear along the run
            // so the tank seat stays put and the other seat follows the casting.
            foreach(var (tube,tank,port) in _coolantLines) {
                var slope=(swing*port-port)/(port.Z-tank.Z);
                tube.Transform=new Transform3D(new Basis(X,Up,Z+slope),-tank.Z*slope);
            }
            if(Nodes.TryGetValue("Fan",out var fan)) {
                fan.Basis=new Basis(Z,(float)_motion.FanAngle);
                fan.Position=V(0,.618,0)-fan.Basis*V(0,.618,0);
            }
        }
    }

}
