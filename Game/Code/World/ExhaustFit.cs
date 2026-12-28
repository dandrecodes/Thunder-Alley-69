using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// The center section stays with the frame. Match the rear bend to the
// bumper and the front pipes to the engine, on the car and on the cart.
static partial class ExhaustFit
{
    public static readonly string[] Bends=["Outlet","Shallow","Offset","Turn","Drop","High","Down","Ports"];
    // The Blender sweep reads this table too. Setbacks are in millimeters.
    static readonly Dictionary<string,(string Shape,int Setback)> Outlets=
        Godot.FileAccess.GetFileAsString("res://Data/exhaust.txt")
            .Split('\n',StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries)
            .Where(row=>!row.StartsWith('#')).Select(row=>row.Split('|'))
            .ToDictionary(f=>f[0],f=>(f[1],int.Parse(f[2],System.Globalization.CultureInfo.InvariantCulture)));

    public static string Bend(Model? model)=>model==null?"Outlet":Outlets[model.Id].Shape;

    public static Vector3 Mouth(Model m,int side)
    {
        var (bend,setback)=Outlets[m.Id];
        double y=bend switch {"Shallow"=>.252,"Offset"=>.215,"Turn"=>.188,"Drop"=>.155,
            "High"=>.343,"Down"=>.236,"Ports"=>.333,_=>.299};
        double z=(m.FrontZ+m.RearZ)/2+(bend=="Ports"?2.545:2.493)*m.Wheelbase*.0254/2.80;
        if(m.Id=="corvette")z=m.Length*.0127-setback*.001;
        else if(m.Id!="tbird")z=Math.Min(z,m.Length*.0127-setback*.001);
        return V(side*(bend=="Ports"?.765:.48)*m.Width*.0127/.94,y*m.Radius/.35,z);
    }

    public static void Fit(Model? model,Func<string,Node3D?> find,bool loose=false)
    {
        string chosen=Bend(model);
        double stretch=1;
        const double joint=1.823,lip=2.493;
        if(model!=null&&model.Id!="tbird") {
            // Bumper and tail panel ports need a fixed outlet position.
            double inset=Outlets[model.Id].Setback*.001;
            double scale=model.Wheelbase*.0254/2.80;
            double stock=(model.FrontZ+model.RearZ)/2+lip*scale;
            double end=model.Length*.0127-inset;
            // The long tail of the Sting Ray needs a longer outlet than stock.
            if(model.Id!="corvette")end=Math.Min(stock,end);
            stretch+=(end-stock)/((lip-joint)*scale);
        }
        // These cars carry flat mufflers inboard of their frame rails.
        string run=model?.Id=="mustang"||model?.Brand=="Chevy"?"RunLow":"Run";
        foreach(string side in new[]{"Left","Right"}) {
            foreach(string kind in new[]{"Run","RunLow"}) {
                if(find(side+kind) is not {} center)continue;
                if(kind==run)center.Visible=true;
                else if(loose)center.Free();
                else center.Visible=false;
            }
            // The small prewar cars carry the motor behind the front axle.
            // Slide the first clamp and its wrench mark back as a unit.
            if(find(side+"Hanger") is {} hanger)hanger.Position=Z*FirstShift(model);
            foreach(string shape in Bends) {
                if(find(side+shape) is not { } tip)continue;
                if(shape!=chosen) {
                    if(loose)tip.Free();
                    else tip.Visible=false;
                    continue;
                }
                tip.Visible=true;
                tip.Scale=V(1,1,stretch);
                tip.Position=V(0,0,joint*(1-stretch));
            }
        }
    }
    static float FirstShift(Model? model)=>model?.Year switch {<1935=>.18f,<1942=>.15f,_=>0};
}
