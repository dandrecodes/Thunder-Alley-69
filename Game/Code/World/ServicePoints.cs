using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

public sealed partial class CarModel
{
    void AttachDriveline()
    {
        // Chassis and rear suspension follow wheelbase. Bellhousing and flywheel
        // instead mate to the block, with a slip yoke spanning the distance.
        var gear=Gear!;
        var factor=(float)EngineScale;
        var origin=V(0,Lowered,EngineZ+.582*factor);
        var housing=gear.GlobalTransform.AffineInverse()*Chassis.GlobalTransform
            *new Transform3D(Basis.Identity.Scaled(Vector3.One*factor),origin);
        foreach(string key in new[]{"Transmission","Flywheel","PressurePlate","DriveTabs"})Nodes[key].Transform=housing;
        foreach(string key in new[]{"StreetPlate","RacePlate","Converter"})
            Nodes[key].Transform=housing*new Transform3D(new Basis(X,Mathf.Pi*.5f),V(0,.44,-.212));
        var shaft=Nodes["Driveline"];
        // The tailshaft moves with the transmission when the ride height
        // changes. Aim the propeller shaft at the center of the rear axle,
        // keeping the yoke and its service point in the shaft's frame.
        var start=housing*V(0,.44,.499);
        var span=V(0,.354,1.398)-start;
        var axes=new Basis(X,span.Normalized().Cross(X),span/.92f);
        shaft.Transform=new Transform3D(axes,start-axes*V(0,.402,.485));
    }
    Vector3 IntakeOffset=>Car.Engine.Layout=="V8"?Vector3.Zero:X*.224f;
    void PositionInduction()
    {
        if(IntakeOffset==Vector3.Zero)return;
        foreach(string key in new[]{"SingleBarrel","TwoBarrel","FourBarrel","ThreeDeuces","DualQuads",
            "Air","AirChrome","WingNut","Blower","FuelLine","Ports1","Ports2","Ports4","Ports6","Ports8",
            "W_Wing","W_CarbStud0","W_CarbStud1","W_CarbStud2","W_CarbStud3","W_Fuel","W_Link"})
            Nodes[key].Position+=IntakeOffset;
    }
    void CollectAnchors()
    {
        foreach(var (id,n) in Nodes)
            if(id.StartsWith("W_",StringComparison.Ordinal))Marks[id[2..]]=Root.ToLocal(n.GlobalPosition);
        var tire=Wheels[0].GetChild<Node3D>(0);
        Vector3 WheelAt(Vector3 p)=>Root.ToLocal(tire.ToGlobal(p));
        if(Car.Auto)for(int i=0;i<6;i++)Marks["Pressure"+i]=Marks["Converter"+i];
        for(int i=0;i<5;i++) {
            double a=i*4*PI/5;
            Marks["SteelLug"+i]=WheelAt(V(.092,.068*Cos(a),.068*Sin(a)));
            Marks["MagLug"+i]=WheelAt(V(.121,.058*Cos(a),.058*Sin(a)));
        }
        Marks["Knuckle"]=WheelAt(V(.055,0,0));
        Marks["Hub0"]=WheelAt(V(.047,.068,0));
        Marks["Hub1"]=WheelAt(V(.047,-.055,.04));
        Marks["Jack"]=V(-Model.Width*.0127+.12,.211,Model.FrontZ+.58);
        Vector3 GearAt(Vector3 p)=>Root.ToLocal(Gear!.ToGlobal(p));
        Marks["Yoke"]=Root.ToLocal(Nodes["Driveline"].ToGlobal(V(0,.346,.567)));
        Marks["Case"]=Root.ToLocal(Nodes["Transmission"].ToGlobal(V(0,.281,.121)));
        Marks["Flywheel"]=Root.ToLocal(Nodes["Flywheel"].ToGlobal(V(0,.44,-.178)));
        // Aim at the exposed fill plug on the crowned differential cover.
        Marks["Carrier"]=GearAt(V(0,.367,1.608));
        Marks["Single1"]=Marks["Pipe1"]; Marks["Single3"]=Marks["Pipe3"];
        Vector3 EngineAt(Vector3 p)=>Root.ToLocal(Motor!.ToGlobal(p));
        for(int i=0;i<Car.Engine.Cylinders;i++) {
            var plug=Marks["Plug"+i];
            Marks["Plug"+i]+=V(Sign(plug.X)*.014,.004,0)*(float)EngineScale;
        }
        Marks["Ground"]+=V(-.005,.021,.003)*(float)EngineScale;
        Marks["CoverOff"]=EngineAt(V(0,.65,-.413));
        Marks["Chain"]=EngineAt(V(0,.593,-.424));
        Marks["BankOff"]=Marks["Head2"];
        Marks["TopEnd"]=EngineAt(V(IntakeOffset.X,.924,0));
        Marks["Base"]=EngineAt(V(IntakeOffset.X,.806,0));
    }
    // The new hardware can sit in a different place from the part just removed.
    void ServiceHardware(bool mags,int links,bool dual)
    {
        string lug=mags?"MagLug":"SteelLug";
        for(int i=0;i<5;i++)Marks["Lug"+i]=Marks[lug+i];
        string link=links switch {1=>"AntiRollLink",2=>"TractionLink",_=>"StockLink"};
        for(int i=0;i<4;i++)Marks["LinkBolt"+i]=Marks[link+i];
        Marks["Pipe1"]=Marks[dual?"Twin0":"Single1"];
        Marks["Pipe3"]=Marks[dual?"Twin2":"Single3"];
    }
    public Vector3 Target(WorkOrder w)
    {
        if(w.Point=="CoverOff")return Marks["Hose"];
        if(w.Point=="Lift"&&w.Slot==Slot.Clutch&&Car.Auto&&(!w.OldOff||w.NewOn))return Marks["Flywheel"]+Z*.174f;
        if(Marks.TryGetValue(w.Point,out var mark))return mark;
        Vector3 engine=V(0,Belt-.159,EngineZ);
        return w.Slot switch {
            Slot.Carb or Slot.Cleaner or Slot.Block=>Marks["TopEnd"],Slot.Intake=>Marks["Base"],
            Slot.Cooling=>Marks["Hose"],Slot.Clutch=>Marks["Flywheel"],Slot.Gearbox=>Marks["Case"],
            Slot.Cam=>Marks["Cam"],Slot.Pistons=>Marks["Cylinder0"],Slot.Heads=>Marks["BankOff"],
            Slot.Springs=>Marks[Model.Chassis==Bellflower.Model.FordPickup?"Leaf1":"Coil1"],Slot.Shocks=>Marks["Damper0"],Slot.Bars=>Marks["LinkBolt0"],
            Slot.Axle or Slot.Diff=>Marks["Carrier"],Slot.Exhaust=>Marks["Pipe1"],
            Slot.Wheels or Slot.Tires or Slot.Brakes=>Wheels[0].Position-X*.072f,
            Slot.Ignition=>Marks["Distributor"],Slot.Plugs=>Marks["Plug0"],Slot.Headers=>Marks["Header0"],
            _=>engine
        };
    }
}
