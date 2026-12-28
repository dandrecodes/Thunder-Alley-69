using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// Coordinates on the lot use X and Z. The car's forward axis is local -Z.
internal readonly record struct YardBay(Vector2 Center,float Yaw,float Length,float Width)
{
    public Vector2 At(float x,float z)=>Center+new Vector2(x,z).Rotated(-Yaw);
    public Vector2 Local(Vector2 point)=>(point-Center).Rotated(Yaw);
    public Vector2 Nose=>At(0,-Length*.5f);
    public static YardBay Place(int index,Model model)
    {
        // Locate the bumper first so changing models does not close the aisle.
        (float setback,float z,float angle)=index switch {
            0=>(1.93f,4.61f,-14f),
            1=>(2.79f,-.26f,4f),
            2=>(2.12f,-4.54f,9f),
            3=>(2.59f,4.72f,7f),
            4=>(2.19f,.064f,-12.7f),
            _=>(2.61f,-4.75f,7.5f)
        };
        int s=WreckingYard.Side(index);
        float yaw=Rad(90*s+angle);
        float length=(float)(model.Length*.0254);
        var center=new Vector2(setback*s,z)+new Vector2(0,length*.5f).Rotated(-yaw);
        return new(center,yaw,length,(float)(model.Width*.0254));
    }
}

internal readonly record struct YardObstacle(Vector2 Center,Vector2 Half,float Yaw=0)
{
    // Push the walker's round footprint off the closest point on the actual
    // rotated box. Walking obliquely against a fender slides along it.
    public Vector2 Resolve(Vector2 point)
    {
        const float clearance=.29f;
        var local=(point-Center).Rotated(Yaw);
        var nearest=local.Clamp(-Half,Half);
        var outwards=local-nearest;
        if(outwards.LengthSquared()>=clearance*clearance)return point;
        // Steps are smaller than the clearance, so movement cannot jump inside a box.
        return Center+(nearest+outwards.Normalized()*clearance).Rotated(-Yaw);
    }
}
