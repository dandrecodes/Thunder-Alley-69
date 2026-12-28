using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// Keep the same material and wear rules on the car, on the cart and at a seller.
static class PartFinish
{
    // Order matches the surface constants in Salvage.gdshader.
    enum Surface { NonMetal, Enamel, Iron, Alloy, Plated, Brass, Rubber, Sidewall }
    enum Residue { None, Pan, Inline, Bank, Transmission, HeadFace, Piston, Plug, Manifold, Crown }

    public static int CalendarYear(Node view) =>
        view.GetTree().CurrentScene is Main main?main.CalendarYear:Career.FirstDay.Year;

    // Allow scuffs, dirt and dulling immediately. Hold back rust through
    // four model years and fade it in over the next nine. A clean surface
    // is still clean at any age. Undated parts only show wear and grime.
    public static float Exposure(int year,int builtYear) =>
        builtYear<=0?0:Mathf.SmoothStep(4f,13f,year-builtYear);

    public static Slot Assembly(string node) => node switch {
        "Banks" or "Rockers" or "ValveGear"=>Slot.Heads, "PistonHeads"=>Slot.Pistons,
        "CamDrive" or "Chain" or "CamPlate"=>Slot.Cam,
        "Blower" or "Manifold" or "Ports1" or "Ports2" or "Ports4" or "Ports6" or "Ports8"=>Slot.Intake,
        "SingleBarrel" or "TwoBarrel" or "FourBarrel" or "ThreeDeuces" or "DualQuads" or "FuelLine"=>Slot.Carb,
        "WingNut" or "AirChrome" or "Air"=>Slot.Cleaner,
        "Ignition" or "Leads"=>Slot.Ignition, "Plugs"=>Slot.Plugs,
        "Radiator" or "UpperHose" or "LowerHose" or "Fan"=>Slot.Cooling,
        "Headers" or "Manifolds" or "HeadersR" or "ManifoldsR"=>Slot.Headers,
        "Transmission"=>Slot.Gearbox, "RearEnd" or "RearCover"=>Slot.Diff, "Driveline"=>Slot.Axle,
        "LeftPipe" or "RightPipe" or "LeftRun" or "RightRun" or "LeftRunLow" or "RightRunLow" or "LeftDrop" or "RightDrop" or "LeftOutlet" or "RightOutlet"
            or "LeftHanger" or "RightHanger" or "LeftPorts" or "RightPorts"
            or "LeftHigh" or "RightHigh" or "LeftDown" or "RightDown"
            or "LeftTurn" or "RightTurn" or "LeftOffset" or "RightOffset" or "LeftShallow" or "RightShallow"=>Slot.Exhaust,
        "AntiRoll" or "Traction" or "StockLinks"=>Slot.Bars,
        "Suspension" or "Dampers"=>Slot.Shocks, "Springs" or "TruckLeaves" or "TruckBeam"=>Slot.Springs,
        "Flywheel" or "DriveTabs" or "Converter" or "RacePlate" or "StreetPlate" or "PressurePlate"=>Slot.Clutch,
        "Drum" or "Disc"=>Slot.Brakes,
        "Rubber" or "Slick" or "WhiteRing" or "NarrowWhite" or "Redline"=>Slot.Tires,
        "Steel" or "Hubcap" or "TruckCap" or "FullCover" or "SportCover" or "StyledFord" or "StyledCap" or "Rally" or "RallyCap" or "Spinner" or "WireWheel" or "WireCap" or "Mag"=>Slot.Wheels,
        _=>Slot.Block
    };

    // A hidden internal fault still needs a bench test. Match the visual
    // estimate everywhere, including the cart and an installation in progress.
    public static float Wear(Part? part) =>
        part==null?0:part.Slot.Inside()&&!part.Visible?.39f:(float)(1-part.Health);

    public static void Apply(ShaderMaterial coat,Part? part,int year)
    {
        coat.SetShaderParameter("decay",Wear(part));
        coat.SetShaderParameter("exposure",Exposure(year,part?.BuiltYear??0));
        coat.SetShaderParameter("variation",WearOffset((uint)(part?.Id.GetHashCode()??0)));
    }

    public static ShaderMaterial Component(StandardMaterial3D mat,Slot slot,Spec? spec,EngineSpec? engine,
        string? wheelPaint=null,bool blackout=false,bool loose=false)
    {
        int grade=spec?.Grade??0;
        var tint=mat.ResourceName switch {
            "Black" when wheelPaint!=null=>ColorOf(wheelPaint),
            "Block" or "Cover" when engine!=null=>ColorOf(engine.Color),
            "Tyre"=>ColorOf("302f2e"), "Tread"=>ColorOf("2d2c2b"),
            "Alloy" when slot==Slot.Intake&&grade==0=>ColorOf("827c6f"),
            "Red" or "Enamel" when slot==Slot.Shocks=>ColorOf(grade switch {0=>"302e2a",1=>"bb792d",_=>"a32c1c"}),
            "Bleu" when slot==Slot.Clutch&&grade==1=>ColorOf("c34a2b"),
            "Cast" when slot==Slot.Heads&&grade>0=>ColorOf("9b9b91"),
            "Carb"=>ColorOf("968572"),"Brass"=>ColorOf("a58452"),_=>mat.AlbedoColor
        };
        var coat=Create(mat,tint,slot,blackout);
        // The bench has dedicated meshes for bare heads, pistons and plugs.
        var residue=slot switch {
            Slot.Block=>Residue.Pan,
            Slot.Heads when loose=>Residue.HeadFace,
            Slot.Heads=>engine?.Layout is "I4" or "I6"?Residue.Inline:Residue.Bank,
            Slot.Gearbox=>Residue.Transmission,
            Slot.Pistons=>loose?Residue.Piston:Residue.Crown,
            Slot.Plugs when loose=>Residue.Plug,
            Slot.Headers=>Residue.Manifold,
            _=>Residue.None
        };
        coat.SetShaderParameter("residue",(int)residue);
        if(wheelPaint!=null&&mat.ResourceName=="Black") {
            coat.SetShaderParameter("finish",.27f);
            coat.SetShaderParameter("metallic",.34f);
        }
        return coat;
    }

    static ShaderMaterial Create(StandardMaterial3D mat,Color tint,Slot? slot,bool blackout)
    {
        var surface=mat.ResourceName switch {
            "Tyre" or "Tread"=>Surface.Rubber,
            "Whitewall" or "SideStripe"=>Surface.Sidewall,
            "Iron" or "Cast" or "Gunmetal" or "Satin" or "Metal"=>Surface.Iron,
            "Block" or "Cover" or "Enamel" or "WheelEnamel" or "Blue" or "Bleu" when slot!=Slot.Plugs=>Surface.Enamel,
            "Black" or "Red" when slot is not (Slot.Ignition or Slot.Plugs)=>Surface.Enamel,
            "Chrome" or "Nickel" or "Polish" or "Stainless" or "Spun"=>Surface.Plated,
            "Alloy" or "Machined" or "Carb"=>Surface.Alloy,
            "Brass" or "Copper" or "Copperplate" or "Gold"=>Surface.Brass,
            _=>Surface.NonMetal
        };
        var coat=new ShaderMaterial{Shader=Load<Shader>("Materials/Salvage.gdshader")};
        // Repeat per metre, normal strength, tone variation and roughness response.
        // Use the original material as well as the assembly. A cast aluminium
        // gearbox has a very different surface from a freshly milled piston.
        var (grain,profile)=mat.ResourceName switch {
            "Block"=>("SandCast",new Vector4(3.2f,.38f,.29f,.58f)),
            "Carb" or "Cast"=>("SandCast",new Vector4(4.8f,.46f,.43f,.71f)),
            "Iron" or "Gunmetal"=>("SandCast",new Vector4(2.65f,.47f,.57f,.69f)),
            "Alloy" when slot is Slot.Gearbox or Slot.Intake or Slot.Diff or Slot.Heads
                =>("SandCast",new Vector4(3.45f,.43f,.36f,.66f)),
            "Machined" or "Spun" or "Stainless" or "Satin"=>("ToolSteel",new Vector4(3.1f,.29f,.29f,.65f)),
            "Alloy" or "Brass" or "Copper" or "Copperplate"=>("ToolSteel",new Vector4(4.6f,.23f,.28f,.52f)),
            "Friction" or "Liner" or "Gasket"=>("FrictionLining",new Vector4(4f,.42f,.83f,.69f)),
            "Filter" or "Belt"=>("WovenCord",new Vector4(6.7f,.54f,.85f,.65f)),
            "Tyre" or "Tread" or "Whitewall" or "SideStripe"=>("Vulcanized",new Vector4(2.6f,.43f,.58f,.64f)),
            "Wire" or "Rubber" or "Seal"=>("Vulcanized",new Vector4(6f,.26f,.35f,.45f)),
            "Chrome" or "Polish" or "Nickel" or "Gold"=>("BuffedMetal",new Vector4(2.2f,.083f,.13f,.32f)),
            "Ceramic" or "Bakelite" or "Ivory"=>("BakedEnamel",new Vector4(5f,.095f,.11f,.24f)),
            _=>("BakedEnamel",new Vector4(4.1f,.27f,.12f,.31f))
        };
        coat.SetShaderParameter("profile",profile);
        coat.SetShaderParameter("brushed",grain=="ToolSteel");
        coat.SetShaderParameter("turned",slot==Slot.Wheels && mat.ResourceName is "Spun" or "Stainless"
            || slot==Slot.Brakes && mat.ResourceName is "Nickel" or "Alloy");
        coat.SetShaderParameter("micro",SurfaceMap(grain));
        coat.SetShaderParameter("wear_map",Load<Texture2D>("Materials/Wear.png"));
        bool dark=blackout&&mat.ResourceName is "Chrome" or "Polish";
        coat.SetShaderParameter("base",dark?ColorOf("272729"):tint);
        coat.SetShaderParameter("metallic",dark?.72f:mat.Metallic);
        coat.SetShaderParameter("finish",dark?.36f:mat.Roughness);
        coat.SetShaderParameter("surface",(int)surface);
        coat.SetShaderParameter("exterior",slot==null);
        coat.SetShaderParameter("wheel",slot is Slot.Tires or Slot.Wheels or Slot.Brakes);
        return coat;
    }

    public static ShaderMaterial BodyMetal(StandardMaterial3D mat,Car car,float exposure)
    {
        var coat=Create(mat,mat.AlbedoColor,null,car.Blackout);
        coat.SetShaderParameter("decay",(float)Math.Clamp(car.Patina,0,1));
        coat.SetShaderParameter("exposure",exposure);
        coat.SetShaderParameter("variation",PaintOffset(car));
        return coat;
    }
}
