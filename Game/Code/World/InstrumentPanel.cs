using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public sealed partial class CarModel
{
    // Blender supplies the instrument range, sweep in milliradians and character positions.
    // A zero sweep signifies the horizontal scale used on the two early Ford clusters.
    readonly struct Dial(Node3D needle,int travel,int full)
    {
        readonly Vector3 _rest=needle.Position;
        public void Indicate(float value)
        {
            float input=2f*Math.Clamp(value/full,0f,1f)-1f;
            if(travel==0) {
                float offset=input*.124f;
                needle.Transform=new Transform3D(new Basis(X,Up+X*(offset/.109f),Z),_rest+X*offset);
            } else needle.Rotation=V(0,0,-travel*.001f*input);
        }
    }
    Dial _speed,_tach,_temp;
    Label3D? _mileage;
    int _miles;
    bool _engraved;
    public void Instruments()
    {
        if(_engraved)return;
        _engraved=true;
        foreach(var (key,place) in Nodes) {
            if(!key.StartsWith("Mark_",StringComparison.Ordinal))continue;
            var pieces=key.Split('_');
            var value=pieces[3];
            double height=int.Parse(pieces[2])*.0001;
            bool count=value=="ODO";
            var stamp=Sign(place,count?"00000":value,Vector3.Zero,height,count?"ecd4a7":"ede2bc",
                count?"SpecialElite-Regular":"BarlowCondensed-SemiBold",lit:true,pixels:54);
            if(count)_mileage=stamp;
        }
        SetMileage(0);
    }
    public void SetMileage(double meters)
    {
        int miles=(int)(Car.Odometer+meters/1609.344)%100000;
        if(_mileage==null||_miles==miles)return;
        _miles=miles;_mileage.Text=miles.ToString("00000");
    }
    void InstrumentsSetup()
    {
        foreach(var key in Nodes.Keys) {
            if(!key.StartsWith("Sweep_",StringComparison.Ordinal))continue;
            var spec=key.Split('_');
            var dial=new Dial(Nodes[spec[1]+"Needle"],int.Parse(spec[2]),int.Parse(spec[3]));
            switch(spec[1]) {
                case "Speed":_speed=dial;break;
                case "Temp":_temp=dial;break;
                case "Tach":_tach=dial;break;
            }
        }
        _speed.Indicate(0);
        _tach.Indicate(0);
        _temp.Indicate(0);
        if(Detail)Instruments();
    }
    static StandardMaterial3D Luminous(bool pointer)
    {
        var m=ColorMat(pointer?"ed5e24":"e7d7ad",.58f);
        m.EmissionEnabled=true;
        m.Emission=ColorOf(pointer?"ff5121":"f4d28e");
        m.EmissionEnergyMultiplier=pointer?.69f:.38f;
        return m;
    }
}
