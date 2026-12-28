using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public sealed partial class Garage
{
    public readonly Node3D Root;
    public readonly Camera3D Camera;
    public CarModel Auto=null!;
    public Car Car=>Auto.Car;
    public Viewpoint View;
    public bool AtWall=>View is Viewpoint.ToolWall or Viewpoint.ServiceWall or Viewpoint.PartsWall or Viewpoint.Clock;
    public bool Hood,Door,Trunk,Passenger,Spinning;
    float _look,_tilt;
    public void CenterDash() { _look=_tilt=0; Distance=1; }
    public float Yaw=.968f, Elevation=.101f, Distance=1,Offset;
    public WorkOrder? Job;
    public bool Clean;
    public float Lift;
    public float DrivewayDistance;
    public bool Braking;
    public float Framing=1;
    public Vector3? InspectPoint;
    public int? InspectWheel;
    readonly Node3D _lift,_shop;
    readonly SpotLight3D _work;
    RearView? _mirror;
    readonly int _quality;
    readonly StandardMaterial3D _metal=ColorMat("bebbb2",.265f,.76f), _black=ColorMat("282727",.57f,.23f),
        _yellow=ColorMat("f5b938",.45f,.33f),_dark=ColorMat("392b22",.78f),_red=ColorMat("9d2718",.42f,.38f);
    readonly StandardMaterial3D _stud=Map("brown_planks_04",2.65,"d2b288"),_oak=Map("wood_table_worn",2.35,"ebc69a"),
        _siding=Map("raw_plank_wall",2.36,"a38665"),_brick=Map("concrete_pavement",2.6,"c4b29d");
    readonly Conditions _air;
    internal bool Raining=>_air.Wet;
    TailEffects _effects=null!;
    public Garage(Node parent, Car first,int quality=1)
    {
        Root=Group(parent,"BellflowerGarage");_quality=quality;
        Camera=Root.Add(new Camera3D{Name="Orbit",Near=.022f,Far=145,Fov=35,Current=true});
        var env=_environment=Atmosphere.Sky(Root,Light.Day,true,quality);
        var sky=_sky=new ShaderMaterial{Shader=Load<Shader>("Materials/Daylight.gdshader")};
        sky.SetShaderParameter("room",Load<Texture2D>("World/small_workshop.hdr"));
        env.Sky.SkyMaterial=sky;
        env.AmbientLightEnergy=.481f;env.BackgroundEnergyMultiplier=.707f;
        env.AmbientLightColor=ColorOf("e5d8cb");env.SkyRotation=V(0,-.45,0);
        env.TonemapExposure=.925f;
        MotionBlur.Attach(Camera,quality);
        env.AdjustmentSaturation=.95f;
        env.AdjustmentContrast=1.115f;
        env.FogEnabled=true;env.FogDensity=.00073f;env.FogSkyAffect=.06f;
        env.FogLightColor=ColorOf("e2d9c8"); env.FogLightEnergy=1.39f;
        // The local +X drive turns onto world +Z, directly behind the car.
        // The parked vehicle and its lift stay on the engine's -Z forward axis.
        _shop=Group(Root,"Driveway",V(0,0,-.939));
        _shop.Rotation=V(0,-Math.PI/2,0);
        _sun=Atmosphere.Sun(_shop,V(-1,-.492,.504),"fff0d6",3.04f,41);
        _sun.LightAngularDistance=.84f;
        _air=new(Root,env,quality,garage:true);
        sky.SetShaderParameter("showers",_air.Wet);
        if(quality>0)Camera.Attributes=new CameraAttributesPractical {
            // Keep the houses legible at street distance while focusing on the car.
            DofBlurFarTransition=6.8f,DofBlurAmount=.0075f
        };
        Building();
        Workshop();
        Furnish();
        Yard();
        StaticGeometry.Batch(_shop);
        Atmosphere.WorkshopBounce(env,_shop.Named<Node3D>("Shop")!,quality);
        StaticGeometry.Block(_shop,V(0,1.92,-6.24),V(9.3,3.72,.08));
        StaticGeometry.Block(_shop,V(-4.72,1.92,-.88),V(.08,3.72,10.7));
        if(quality>0) {
            _probe=Root.Add(new ReflectionProbe {
                Position=V(.26,1.66,0),Size=V(10.84,4.01,11.46),
                OriginOffset=V(0,-.057,-.195), BoxProjection=true, Interior=false,
                MaxDistance=38,Intensity=.96f, EnableShadows=quality==2,
                CullMask=1,UpdateMode=ReflectionProbe.UpdateModeEnum.Once });
        }
        SetPeriod(DayPeriod.Morning);
        _lift=Group(Root,"Stands");
        foreach(int sign in new[]{-1,1}) foreach(int z in new[]{-1,1}) {
            var p=V(sign*.594,0,z*.945);
            Tube(_lift,_red,p,p+Up*.69f,.165,4,true,.22);
            Tube(_lift,_metal,p+Up*.685f,p+Up*1.326f,.037);
            Box(_lift,_yellow,p+Up*1.326f,V(.133,.032,.14));
            Tube(_lift,_black,p+Up*.53f,p+Up*.53f+X*sign*.141f,.016);
        }
        _work=Spot(Root,V(-1.12,2.98,-2.62),V(0,.68,-1.36),"fff5df",0,4,42,quality>0);
        _work.LightSize=.28f;
        Put(first);
        Update(0,true);
    }

    public void Put(Car car,bool reset=true)
    {
        if(Auto!=null) { Auto.Root.Visible=false;Auto.Root.QueueFree(); }
        _mirror=null;
        foreach(var (id,neighbor) in _neighbors)neighbor.Visible=id!=car.ModelId;
        Auto=new CarModel(Root,car);
        foreach(var m in Walk(Auto.Root).OfType<VisualInstance3D>())m.Layers=2;
        _effects=new(Auto,_quality,false,false);
        if(reset)Reset();
        Auto.Appearance(Job,Clean);
    }
    public void Reset()
    {
        Hood=Trunk=Door=Passenger=Clean=Spinning=false;
        InspectPoint=null;
        InspectWheel=null;
        View=Viewpoint.Outside; Job=null; Yaw=.968f;Elevation=.101f;Distance=1; Framing=1.086f;Offset=0;
        Auto.Appearance();
    }
    public void Select(Viewpoint view,WorkOrder? work=null,bool clean=false)
    {
        View=view; Job=work; Clean=clean;
        if(view==Viewpoint.Cabin)CenterDash();
        Hood=view is Viewpoint.Engine or Viewpoint.Carburetor or Viewpoint.Ignition;
        Door=Passenger=false;Trunk=view==Viewpoint.Trunk;Spinning=false;
        Distance=1;
        Auto.Appearance(work,clean);
    }

    public void Orbit(float dx,float dy)
    {
        if(View==Viewpoint.Cabin) {
            _look=Math.Clamp(_look+dx,-1.49f,1.32f);
            _tilt=Math.Clamp(_tilt+dy,-.481f,.667f);
            return;
        }
        if(View!=Viewpoint.Outside)return;
        Spinning=false; Yaw+=dx; Elevation=Math.Clamp(Elevation+dy,-.047f,.49f);
    }
    public Vector2 Screen(Vector3 local) => Camera.UnprojectPosition(Auto.Root.ToGlobal(local));
    // Keep the orbit inside a convex part of the bay so the smoothed camera
    // also clears the furniture when a drag skips across a corner.
    static double OrbitRadius(Vector3 dir)
    {
        double radius=6.69;
        void Limit(double approach,double clearance)
        {
            if(approach>0)radius=Math.Min(radius,clearance/approach);
        }
        double x=dir.X,z=dir.Z;
        Limit(-x,2.7);          // Floor jack
        Limit(x,3.75);          // Engine stand
        Limit(-z,3.74);         // Stool by the tool cart
        Limit(-x-z,5.45);       // Workbench stool
        Limit(x-z,7.05);        // Desk
        Limit(-x+.32*z,3.07);   // Tire rack and left door track
        Limit(x+.38*z,4.14);    // Trash can and right doorpost
        return radius;
    }

    // The closest bumper can fall below the frame at high angles, even
    // when both sides fit. Tilt just enough to clear the garage controls.
    (Basis,float) FitOrbitHeight(Vector3 eye,Basis basis,float fov)
    {
        const double usableHeight=.72;
        var vehicle=Auto.Model;
        double bottom=0,top=0;
        void Include(Vector3 point)
        {
            var rel=point-eye;
            double angle=Math.Atan2(basis.Y.Dot(rel),-basis.Z.Dot(rel));
            bottom=Math.Min(bottom,angle);
            top=Math.Max(top,angle);
        }
        for(int i=0;i<4;i++) {
            double x=(i%2==0?-1:1)*vehicle.Width*.0127;
            double z=(i<2?-1:1)*vehicle.Length*.0127;
            Include(V(x,.23,z));
            Include(V(x,Auto.Belt,z));
            Include(V(x,0,i<2?vehicle.FrontZ:vehicle.RearZ));
            Include(V(x*.75,vehicle.Height*.0254,z*.4));
        }
        void PanelEdge(Node3D panel,double end)
        {
            Include(panel.Transform*V(0,0,end-panel.Position.Z));
        }
        if(Auto.Hood>0)PanelEdge(Auto.Nodes["Hood"],-vehicle.Length*.0127);
        if(Auto.Trunk>0&&!Auto.HasGate)PanelEdge(Auto.Nodes["Trunk"],vehicle.Length*.0127);
        double half=Math.Max((top-bottom)*.5,Math.Atan(usableHeight*Math.Tan(Rad(fov*.5))));
        float pitch=(float)(Math.Max(0,top-half)+Math.Min(0,bottom+half));
        return (basis*new Basis(X,pitch),(float)(360/Math.PI*Math.Atan(Math.Tan(half)/usableHeight)));
    }

    public void Update(double delta,bool immediate=false,(Dyno? Setup,float Rpm,float Gas,int Misfires) engine=default)
    {
        RunShop();
        Auto.ShowDamage(Car.Panels);
        Auto.UpdateRoadFilm();
        float t=immediate?1:(float)(1-Math.Exp(-delta*10.5));
        float travel=immediate?1:(float)delta*2.14f;
        float Panel(float a,bool open)=>Mathf.MoveToward(a,open?1:0,travel);
        Auto.Pose(Panel(Auto.Hood,Hood),Panel(Auto.Door,Door),Panel(Auto.Trunk,Trunk),Panel(Auto.Passenger,Passenger));
        Auto.Animate(-DrivewayDistance/(float)Car.Model.Radius,0,0,0,engine.Rpm,0,64,Braking,delta,engine.Setup,engine.Gas,engine.Misfires);
        bool beneath=View is Viewpoint.Gearbox or Viewpoint.RearAxle or Viewpoint.Exhaust;
        bool jack=Job?.Current.Anchor=="Jack";
        bool raised=(beneath || View==Viewpoint.FrontWheel || jack) && (Job==null || Job.Stage>0);
        Lift=Mathf.MoveToward(Lift,raised?1.15f:0,travel*1.4f);
        _effects.Engine(engine.Rpm,engine.Gas);
        Auto.Deflect(0,0,Lift);
        _lift.Visible=Lift>.016f;
        _lift.Scale=V(1,(Lift+.187)/1.337,1);
        Auto.Root.Visible=!AtWall;
        Auto.Root.Position=Up*Lift+Z*DrivewayDistance;
        _runoff?.Update(this,ClockFraction);
        if(View==Viewpoint.Cabin&&_quality>0)_mirror??=new RearView(Auto,_quality);
        _mirror?.Update(View==Viewpoint.Cabin,delta,false);
        for(int i=0;i<Auto.Shadows.Count;i++) {
            var pad=Auto.Shadows[i];
            pad.Visible=i==0 || (Lift<.04f && Auto.TireFitted[i-1]);
            if(i==0)pad.SetInstanceShaderParameter("lift",Lift);
            pad.Position=V(pad.Position.X,.006-Lift,pad.Position.Z);
        }
        float side=Distance;
        double motor=Auto.EngineZ, h=Auto.Belt;
        Vector3 eye,focus;
        float fov;
        Vector3 target=Job==null?Vector3.Zero:Auto.Target(Job);
        var scale=(float)Auto.EngineScale;
        switch(jack && View!=Viewpoint.Outside ? Viewpoint.FrontWheel : View) {
            case Viewpoint.Clock:
                focus=Objects["Garage clock"]+_shop.Basis*V(-.33,0,0);
                eye=focus+_shop.Basis*V(0,0,-1.19);fov=44;break;
            case Viewpoint.ToolWall:
                eye=_shop.ToGlobal(V(-1.671,1.51,1.171));focus=_shop.ToGlobal(V(-1.493,1.491,4.297));fov=53;break;
            case Viewpoint.ServiceWall:
                eye=_shop.ToGlobal(V(-1.194,1.467,.18));focus=_shop.ToGlobal(V(-4.47,1.347,.16));fov=69.2f;break;
            case Viewpoint.PartsWall:
                eye=_shop.ToGlobal(V(-.21,1.406,-1.091));focus=_shop.ToGlobal(V(-.255,1.38,-5.988));fov=48.2f;break;
            case Viewpoint.Engine:
                eye=V(-.75,2.16,motor-1.37); focus=V(0,h-.251,motor+.046);fov=49;break;
            case Viewpoint.Carburetor:
            case Viewpoint.Ignition:
                bool top=Job==null || Job.Current.Anchor is "Wing" or "Lift" or "Runner" or "CarbStud" or "Link" or "Fuel" or "Distributor";
                focus=Auto.Marks["Base"]+Up*(.06f*scale);
                if(Job!=null&&top&&Job.Current.Anchor!="Lift")focus=focus.Lerp(target,.38f);
                if(!top) {
                    focus=target; eye=focus+V(target.X>0?.28:-.28,.57,-.35); fov=42;
                } else {
                    double lead=View==Viewpoint.Ignition?-.407:-.252;
                    eye=focus+V(lead,Job==null?.245:.486,Job==null?-.498:-.635)*scale;
                    fov=Job==null?34:43;
                }
                break;
            case Viewpoint.RearWheel:
            case Viewpoint.FrontWheel:
                if(Job==null&&InspectWheel is {} index) {
                    int sideOfCar=index%2==0?-1:1;
                    focus=Auto.Wheels[index].Position+X*(sideOfCar*.082f);
                    eye=focus+V(sideOfCar*1.49,.153,index<2?-.29:.29);
                    fov=46;
                    break;
                }
                focus=V(-.83,Car.Model.Radius,View==Viewpoint.RearWheel?Car.Model.RearZ:Car.Model.FrontZ);
                if(jack)focus=target;
                eye=focus+V(-1.42,.126,-.252);fov=jack?48:44;break;
            case Viewpoint.Gearbox:
                focus=Auto.Marks["Case"];eye=focus+V(-.298,-.982,.727);fov=57;break;
            case Viewpoint.RearAxle:
                focus=V(0,.312,Car.Model.RearZ);eye=focus+V(-.26,-.71,.812);fov=51;break;
            case Viewpoint.Exhaust:
                focus=V(0,.25,0);eye=V(-.42,-.798,.27);fov=72;break;
            case Viewpoint.Cabin:
                eye=Auto.DashEye;
                focus=eye+CarModel.DashDirection.Rotated(X,_tilt).Rotated(Up,_look);
                fov=CarModel.DashFov;break;
            case Viewpoint.Trunk:
                focus=V(0,h-.24,Car.Model.Length*.0127-.52);
                eye=focus+V(-.8,1.3,1.75);fov=Auto.HasGate?56:48;break;
            default:
                if(Spinning)Yaw+=(float)delta*.108f;
                var dir=V(Math.Sin(Yaw),0,-Math.Cos(Yaw));
                double d=OrbitRadius(dir);
                double size=Auto.Model.Length*.0254;
                focus=V(0,Car.Model.Height*.0127+(Hood||Trunk?.234:0),dir.Z*size*.046);
                // Stay below the open overhead door and its crossbars.
                double rise=Math.Min(2.49,focus.Y+Elevation*d);
                eye=dir*(float)d+Up*(float)rise;
                double span=size*(.551+.265*Math.Abs(dir.X))*(Hood||Trunk?1.12:1)*Framing;
                if(InspectPoint is {} point) {
                    focus=point;
                    span=Math.Clamp(size*.439,1.89,2.43);
                }
                fov=(float)(Math.Atan(span/(2*(eye-focus).Length()))*360/Math.PI);
                break;
        }
        bool upperMount=false;
        float near=.022f;
        if(Job!=null&&!jack) {
            var current=Job.Current.Anchor;
            bool narrow=Car.Model.Year<1942||Car.Model.Id=="f100";
            if(View==Viewpoint.Gearbox) {
                bool clutch=Job.Slot==Slot.Clutch && (current=="Pressure"||current=="Lift");
                if(current=="Bell") {
                    var center=Auto.Marks["Flywheel"];
                    var axis=(target-center).Normalized();
                    focus=target;
                    eye=target+(V(0,0,.142)+axis*.006f)*scale;fov=83;
                } else if(clutch) {
                    focus=Auto.Marks["Flywheel"];eye=focus+(Car.Auto?V(.002,-.021,.611):V(-.036,-.158,.545))*scale;fov=49;
                } else {
                    focus=current=="Yoke"?target:Auto.Marks["Case"].Lerp(target,.419f);
                    eye=focus+V(-.227,-.86,.744)*scale;fov=46;
                }
            } else if(View==Viewpoint.RearAxle) {
                if(Job.Slot==Slot.Bars) {
                    focus=target;eye=target+V(-Math.Sign(target.X)*.047,-.665,.169);fov=54;
                } else {
                    focus=Auto.Marks["Carrier"];eye=focus+V(.032,-.257,.509);fov=52;
                }
            } else if(View==Viewpoint.Exhaust) {
                focus=target;eye=focus+V(-.112,-.938,.421);fov=66;
            } else if(View==Viewpoint.FrontWheel) {
                bool internalPart=current is "Coil" or "Leaf" or "Damper" ||current=="Lift"&&Job.Slot is Slot.Springs or Slot.Shocks;
                var hub=Auto.Wheels[0].Position-X*.072f;
                focus=internalPart?target:hub;
                if(!internalPart) {eye=hub+V(-1.14,.057,-.184);fov=47;}
                else {
                    bool leaf=Job.Slot==Slot.Springs&&Car.Model.Chassis==Model.FordPickup;
                    upperMount=!leaf&&target.Y>.48;
                    // Look past the spindle for the lower seat. For the upper
                    // mount, cut away the foreground liner just shy of the nut.
                    var offset=leaf?V(-.244,.153,target.Z<Car.Model.FrontZ?-.295:.295)
                        :upperMount?V(-.223,-.052,.172):V(-.58,-.098,-.319);
                    if(upperMount)near=offset.Length()-.007f;
                    eye=target+offset;fov=upperMount?48:47;
                }
            } else if(current is "CarbStud" or "Runner") {
                focus=Auto.Marks["Base"];
                var offset=current=="CarbStud"?V((target.X-focus.X)*1.83,.762,-.018):V(-.014,.793,.047);
                eye=focus+offset*scale;fov=current=="Runner"?48:29;
            } else if(current=="Fuel"||current=="Link") {
                focus=target;
                var lateral=current=="Link"?-.285:Car.Engine.Layout=="V8"?.285:.054;
                eye=focus+V(lateral,.438,-.19)*scale;fov=37;
            } else if(current=="Distributor"||current=="Lift"&&Job.Slot==Slot.Ignition) {
                focus=target;eye=focus+V(.196,.581,-.168)*scale;fov=41;
            } else if(current=="Plug" ||current=="Lift"&&Job.Slot==Slot.Plugs) {
                focus=target;
                if(narrow&&Car.Engine.Layout=="V8") {
                    eye=focus+V(Math.Sign(target.X)*.034,.087,-.018)*scale;fov=76;
                } else {eye=focus+V(Math.Sign(target.X)*.093,.479,.066)*scale;fov=33;}
            } else if(current=="Header" ||current=="Lift"&&Job.Slot==Slot.Headers) {
                focus=target;double sideOfMotor=Math.Sign(target.X);
                eye=focus+(narrow?V(sideOfMotor*.057,.063,-.019):V(sideOfMotor*.123,.021,-.017))*scale;fov=83;
            } else if(current=="CoverOff") {
                focus=Auto.Marks["Hose"];eye=focus+V(-.372,.526,.166)*scale;fov=61;
            } else if(current is "CoverOff" or "Chain" or "Timing"||current=="Lift"&&Job.Slot==Slot.Cam) {
                focus=Auto.Marks["Cam"];eye=focus+V(-.014,.056,-.135)*scale;fov=92;
            } else if(current is "Rad" or "Hose" ||current=="Lift"&&Job.Slot==Slot.Cooling) {
                focus=target;
                // Reach the lower right mounting bolt from below the battery tray.
                var offset=Job.Point=="Rad3"?V(-.226,-.016,.163)
                    :current=="Rad"?V(target.X>0?-.056:.056,.39,.23):V(target.X>0?-.146:.146,.869,.19);
                eye=focus+offset*scale;fov=46;
            } else if(current is "Head" or "Cylinder" or "BankOff"||current=="Lift"&&Job.Slot is Slot.Heads or Slot.Pistons) {
                focus=V(0,.756*scale,motor).Lerp(target,.408f);
                eye=focus+V(Math.Sign(target.X)*(narrow?.19:.452),1.178,-.391)*scale;fov=51;
            } else if(current is "Ground" or "Mount") {
                focus=target;
                eye=focus+(current=="Mount"?V(Math.Sign(target.X)*.097,.082,-.061):V(target.X>0?-.438:.438,.642,.024))*scale;
                fov=current=="Mount"?71:45;
                if(narrow&&current=="Ground") {
                    eye=target+V(-.332,.225,.025)*scale;fov=55;
                }
            }
        }
        if(raised && beneath && !jack) {
            if(immediate)Lift=1.15f;
            eye.Y=Math.Max(.141f-Lift,eye.Y);
        }
        eye+=Up*Lift; focus+=Up*Lift;
        var dirTo=(focus-eye).Normalized();
        var basis=Basis.LookingAt(dirTo,Math.Abs(dirTo.Y)>.996f?Z:Up);
        if(View==Viewpoint.Outside && InspectPoint==null) {
            // Solve the camera angle for the actual left/right extremes instead of
            // translating the camera through props when a side panel opens.
            var vehicle=Auto.Model;
            double left=2,right=-2;
            for(int i=0;i<8;i++) {
                var rel=V((i%2==0?-1:1)*vehicle.Width*.0127,i<4?.23:h,(i%4<2?-1:1)*vehicle.Length*.0127)-(eye-Up*Lift);
                double angle=Math.Atan2(basis.X.Dot(rel),-basis.Z.Dot(rel));
                left=Math.Min(left,angle);right=Math.Max(right,angle);
            }
            double half=.867-Math.Abs(Offset);
            double l=-Offset-half,r=-Offset+half;
            double low=.08,high=2.8;
            for(int j=0;j<12;j++) {
                double tangent=(low+high)*.5;
                if(Math.Atan(r*tangent)-Math.Atan(l*tangent)<right-left)low=tangent;
                else high=tangent;
            }
            float minimum=(float)(360/Math.PI*Math.Atan(low/1.77778));
            fov=Math.Max(minimum,Offset==0?fov:fov*.824f);
            double screen=Math.Tan(Rad(fov*.5))*1.77778;
            float pan=(float)(left+right-Math.Atan(r*screen)-Math.Atan(l*screen))*.5f;
            basis=basis*new Basis(Up,-pan);
            if(Offset==0)(basis,fov)=FitOrbitHeight(eye-Up*Lift,basis,fov);
        } else if(Math.Abs(Offset)>.0001f) {
            float pan=(float)Math.Atan(Offset*Math.Tan(Rad(fov*.5))*1.77778);
            basis=basis*new Basis(Up,-pan);
        }
        Camera.Near=near;
        Camera.Position=Camera.Position.Lerp(eye,t);
        Camera.Fov=Mathf.Lerp(Camera.Fov,Math.Clamp(fov*side,14,99),t);
        Camera.Quaternion=Camera.Quaternion.Slerp(basis.GetRotationQuaternion(),t);
        _air.Update(Camera,delta,View==Viewpoint.Cabin);
        if(Camera.Attributes is CameraAttributesPractical lens) {
            lens.DofBlurFarEnabled=View==Viewpoint.Outside && Job==null;
            lens.DofBlurFarDistance=Camera.Position.Length()+(float)Car.Model.Length*.0127f+.36f;
        }
        bool service=Job!=null&&!jack;
        bool detail=service&&(focus-eye).Length()<.57f;
        // The cutaway liner would otherwise cast its shadow across the bolt.
        _work.ShadowEnabled=_quality>0&&!upperMount;
        _work.LightSpecular=InspectPoint!=null?0:.5f;
        _work.LightEnergy=Mathf.Lerp(_work.LightEnergy,upperMount?.6f:detail?.074f:service&&Hood?.711f:Hood?2.61f:beneath?1.67f:0,t);
        _work.Position=beneath?V(-.3,.259,.34):V(-1.12,2.98,-2.62);
        _work.Basis=Basis.LookingAt(beneath?V(.3,1,.46):V(1.12,-2.17,1.26),Up);
        if(InspectPoint is {} panel) {
            // Hang a trouble light above the inspected panel. Offset it from
            // the eye so the reflection picks out creases even after dark.
            var outwards=(eye-panel).Normalized();
            _work.Position=panel+outwards*1.55f+Up*1.07f+basis.X*.81f;
            _work.Basis=Basis.LookingAt(panel-_work.Position,Up);
            _work.LightSize=.39f;
            _work.SpotAngle=52;
            _work.LightEnergy=1.17f;
        } else if(service) {
            _work.Position=eye;
            _work.Basis=basis;
            _work.LightSize=.034f;
            _work.SpotAngle=70;
        } else { _work.LightSize=.28f;_work.SpotAngle=42; }
    }

    void Building()
    {
        var wall=Group(_shop,"Shop");
        var floor=Map("concrete_floor_worn_02",5.28,"d6c9bb");floor.Roughness=.842f;
        Box(wall,floor,V(0,-.092,0),V(9.6,.18,13.48));
        var seam=ColorMat("5a534b");
        for(int n=-1;n<=1;n++) {
            Box(wall,seam,V(n*3.01+.31,-.002,0),V(.008,.002,11.32),false);
            Box(wall,seam,V(0,-.002,n*3.01+.38),V(9.55,.002,.009),false);
        }
        Box(wall,_siding,V(0,1.92,-6.24),V(9.46,3.84,.12));
        Box(wall,_siding,V(-4.72,1.92,-.88),V(.122,3.84,10.81));
        Box(wall,_siding,V(4.72,1.92,3.963),V(.121,3.84,1.115));
        Box(wall,_siding,V(4.72,1.92,-5.12),V(.121,3.84,2.27));
        Box(wall,_stud,V(4.72,3.35,-.282),V(.215,1,7.52));
        Box(wall,_stud,V(4.55,2.947,-.281),V(.24,.216,7.57));
        for(int s=-1;s<=1;s+=2) {
            Box(wall,_stud,V(4.64,1.42,-.282+3.628*s),V(.29,2.84,.226));
            Box(wall,_metal,V(4.458,1.374,-.282+3.574*s),V(.045,2.748,.062));
            Box(wall,_metal,V(2.31,2.746,-.282+3.574*s),V(4.331,.044,.075));
            foreach(double x in new[]{.165,2.03,4.26})
                Box(wall,_metal,V(x,2.914,-.282+3.574*s),V(.036,.297,.048));
        }
        // The sectional door rides below the header. Nothing over the opening
        // may extend below the bottom chord into the door or its tracks.
        var shutter=Map("painted_metal_shutter",3.2,"a2927c");
        for(int k=0;k<5;k++) {
            var x=4.11-.535*k;
            Box(wall,shutter,V(x,2.746,-.282),V(.527,.066,7.03));
            Box(wall,_metal,V(x-.253,2.695,-.282),V(.029,.036,7.01));
            foreach(double s in new[]{-1,1})
                Tube(wall,_black,V(x,2.746,-.282+3.48*s),V(x,2.746,-.282+3.575*s),.021,8);
        }
        var trusses=Group(wall,"Trusses");
        // The studs carry a double top plate along the service wall. Put all
        // diagonal web members between the chords, above the wall storage.
        const double bearing=3.055,soffit=3.71,chord=.154;
        Box(trusses,_siding,V(0,soffit+.08,-.89),V(9.6,.16,10.85)).Name="Roof deck";
        var studs=Group(wall,"Service wall studs");
        for(int course=0;course<2;course++)
            Box(trusses,_stud,V(-4.572,bearing-.026-course*.052,-.87),V(.172,.052,10.62));
        for(int n=-6;n<=4;n++) {
            const double height=bearing-.104;
            Box(studs,_stud,V(-4.603,height/2,n),V(.111,height,.098));
            Box(trusses,_stud,V(-.021,soffit-chord/2,n),V(9.252,chord,.111));
            Box(trusses,_stud,V(-.021,bearing+chord/2,n),V(9.252,chord,.117));
            // Paired diagonal boards seat into the top and bottom rails. A
            // narrow end post closes the truss at each bearing.
            double opening=soffit-bearing-2*chord;
            for(int s=-1;s<=1;s+=2)
                Box(trusses,_stud,V(-.021+4.54*s,(bearing+soffit)/2,n),V(.151,opening,.099));
            const double run=.742;
            var rise=opening+.047;
            for(int j=0;j<12;j++) {
                var center=V(-.021+(j-5.5)*run,(bearing+soffit)/2,n);
                var board=Box(trusses,_stud,center,V(Math.Sqrt(run*run+rise*rise),.078,.083));
                board.Rotation=V(0,0,(j%2==0?1:-1)*Math.Atan2(rise,run));
            }
        }
        Box(wall,_siding,V(0,.657,4.55),V(9.6,1.314,.118));
        Box(wall,_siding,V(0,3.386,4.55),V(9.6,.941,.118));
        Box(wall,_siding,V(-2.11,2.12,4.55),V(5.383,1.66,.118));
        Box(wall,_siding,V(3.65,2.12,4.55),V(2.31,1.66,.118));
        Box(wall,_brick,V(0,.137,4.427),V(9.33,.27,.197));
        Box(wall,_brick,V(-4.57,.137,-.88),V(.197,.27,10.81)).Name="Service wall footing";
        Box(wall,_stud,V(0,3,4.412),V(9.56,.213,.198));
        foreach(double x in new[]{-4.56,-3.58,-2.65,-1.71,-.76,.52,2.56,3.61,4.59}) {
            Box(wall,_stud,V(x,1.62,4.445),V(.12,2.77,.168));
            Box(wall,_stud,V(x,1.64,-6.14),V(.093,3.14,.151));
        }
        var sash=Map("wood_table_worn",2,"b49a79");
        for(int n=0;n<=4;n++)Box(wall,sash,V(.56+n*.485,2.118,4.39),V(.046,1.64,.075));
        for(int n=0;n<=3;n++)Box(wall,sash,V(1.53,1.32+n*.519,4.38),V(1.97,.05,.09));
        Box(wall,_stud,V(1.53,1.311,4.347),V(2.12,.13,.213));
        var glass=WindowGlass(new(.58f,.68f,.713f,.16f),.31f);
        Quad(wall,glass,V(1.53,2.086,4.452),1.946,1.596,Math.PI);
        _windowLight=Spot(wall,V(1.52,2.311,4.245),V(.72,.18,1),"ffdd9e",3.67,6.7,53,true);
        var pendants=Group(wall,"Pendants");
        ShopLights(pendants,bearing);
        foreach(double z in new[]{-2.564,.514,3.348}) {
            for(int s=-1;s<=1;s+=2) {
                var p=V(s>0?1.417:-1.935,2.984,z);
                Tube(pendants,_black,p+Up*.178f,V(p.X,soffit-.034,z),.0115);
                Tube(pendants,_dark,V(p.X,soffit-.039,z),V(p.X,soffit,z),.077,16,true,.81);
                Tube(pendants,_dark,p,p+Up*.211f,.227,24,true,.325);
                Tube(pendants,Glow("fff3dd",4.3f),p-Up*.013f,p,.208,24,false);
                Bulb(wall,p-Up*.064f,"ffe5ba",.43,4.11);
            }
        }
        Spot(wall,V(-2.067,2.81,-2.74),V(-.2,.46,-.91),"e3edff",2.63,6.43,56,_quality>0);
        Spot(wall,V(2.2,2.75,-.37),V(.42,.35,-1.19),"d4e1ff",1.175,6.2,63);
        // The broad workbench light reflects straight off the dial into the wall camera.
        Spot(wall,V(-2.46,2.96,2.32),V(-1.55,1.13,4.19),"ffda9f",2.99,4.7,59).LightSpecular=.035f;
    }

    void Workshop()
    {
        var root=Group(_shop,"Tools");
        var paper=Map("white_plaster_02",2.83,"f2dec3");
        void Bench(double x,double z,double l) {
            Box(root,_oak,V(x,.885,z),V(l,.114,.84));
            Box(root,_stud,V(x,.207,z),V(l,.064,.71));
            Box(root,_stud,V(x,.777,z-.31),V(l,.16,.074));
            for(int s=-1;s<=1;s+=2)for(int t=-1;t<=1;t+=2)
                Box(root,_stud,V(x+s*(l/2-.116),.41,z+t*.29),V(.112,.82,.103));
        }
        Bench(-1.728,3.965,4.17);
        Bench(1.464,-5.687,3.1);
        Prop(root,"metal_stool_02",V(-2.96,0,2.885),.723,.43);
        Prop(root,"barrel_03",V(-4.029,0,3.263),.949,-.281);
        Prop(root,"cardboard_box_01",V(-1.86,.247,3.863),.355,-.139);
        Prop(root,"metal_jerrycan_green",V(-.592,.247,3.78),.483,.661);
        Prop(root,"metal_toolbox",V(-2.83,.944,3.85),.249,-.146);
        Prop(root,"desk_lamp_arm_01",V(-3.462,.944,4.109),.68,1.2);
        Prop(root,"small_oil_can_01",V(-.337,.944,4.002),.203);
        Prop(root,"oil_tin",V(-2.365,.944,4.073),.29,-.468);
        Prop(root,"metal_tool_chest",V(-3.977,0,-1.39),1.32,1.476);
        Prop(root,"tool_cart",V(-3.88,0,1.017),.969,1.64);
        Prop(root,"tire_pump",V(2.06,0,3.67),.532,-2.136);
        Prop(root,"metal_trash_can",V(4.044,0,-4.681),.812,-2);
        Prop(root,"wooden_crate_01",V(3.796,0,-5.638),.65,.06);
        Prop(root,"hanging_industrial_lamp",V(-3.631,2.41,-4.583),.84,.3);
        Prop(root,"cardboard_box_01",V(.826,.944,-5.683),.321,.311);
        Prop(root,"industrial_wall_lamp",V(-3.498,1.986,4.289),.35,Math.PI);
        Prop(root,"industrial_pipe_lamp",V(-.251,2.604,4.29),.237,Math.PI);
        var perf=Pegboard();
        Quad(root,perf,V(-.563,2.036,4.301),1.893,1,Math.PI);
        for(int k=0;k<7;k++)Box(root,paper,V(-.932,.947+k*.006,3.863),V(.415,.005,.371)).Rotation=V(0,.162*k,0);
        var box=V(3.39,0,3.802);
        Box(root,_red,box+Up*.73f,V(1.037,1.302,.61));
        for(int s=-1;s<=1;s+=2)Tube(root,_black,box+V(.39*s,.088,-.225),box+V(.39*s,.088,-.333),.088,12);
        for(int i=0;i<9;i++) {
            var pos=box+V(0,1.297-.133*i,-.315);
            Box(root,_red,pos,V(.973,.114,.026));
            Box(root,_metal,pos+V(0,.018,-.022),V(.874,.017,.03));
            Box(root,paper,pos+V(.323,-.022,-.016),V(.148,.032,.009));
        }
        Box(root,_black,box+Up*1.395f,V(1.08,.041,.644));
        Box(root,_red,box+Up*1.617f,V(.91,.401,.54));
        for(int i=0;i<4;i++) {
            Box(root,_metal,box+V(0,1.77-.098*i,-.29),V(.804,.016,.035));
            Box(root,_dark,box+V(0,1.736-.098*i,-.273),V(.891,.006,.012));
        }
        Box(root,_oak,V(3.49,2.131,4.179),V(1.937,.068,.561));
        Box(root,_oak,V(1.495,.74,4.144),V(2.082,.059,.49));
        for(int i=0;i<6;i++) {Tin(V(4.18-i*.285,2.168,4.123),.274+(i%3)*.045,i);Tin(V(.611+.269*i,.774,4.093),.265,i+2);}
        for(int k=0;k<4;k++){
            var p=V(4.18-k*.253,.352,3.183-k*.051);
            var wheel=Scene(root,"Cars/Wheel.glb");
            wheel.Position=p;
            wheel.Rotation=V(0,.138,.081);
            // This rack holds unmounted tires. Wheel.glb also contains every
            // optional cover, brake and tire, all sharing the same origin.
            foreach(var piece in wheel.GetChildren().OfType<Node3D>())
                piece.Visible=piece.Name=="Rubber" || k==0&&piece.Name=="WhiteRing";
        }
        void Tin(Vector3 p,double size,int n)
        {
            Tube(root,n%3==0?_red:n%3==1?_yellow:_black,p,p+Up*(float)size,.112,24);
            foreach(double y in new[]{0,size})Tube(root,_metal,p+Up*(float)y,p+Up*(float)(y+.009),.115,24);
            var a=p+V(0,size*.55,-.111);
            Sign(root,n%3==0?"POWER":n%3==1?"SUN":"LUBE",a,.055,n%3==1?"312e28":"fff0d2","BarlowCondensed-ExtraBoldItalic",Math.PI);
            Sign(root,n%3==0?"SAE 30":"MOTOR OIL",a-Up*.063f,.028,"fff1bd",yaw:Math.PI);
        }
    }


}
