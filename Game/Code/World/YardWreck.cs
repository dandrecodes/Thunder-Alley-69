using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public sealed partial class CarModel
{
    // Use the donor's suspension geometry even when the engine, transmission
    // and exhaust have gone. The pickup has its own leaf springs and beam.
    internal void SalvageAxles(Material iron)
    {
        var gear=Scene(Chassis,"Cars/RunningGear.glb");
        AlignRunningGear(gear);
        bool truck=Model.Chassis==Bellflower.Model.FordPickup;
        foreach(var part in gear.GetChildren()) {
            string name=part.Name;
            bool keep=name is "RearEnd" or "RearCover" or "Dampers" or "StockLinks"
                || (truck?name is "TruckBeam" or "TruckLeaves":name is "Suspension" or "Springs");
            if(!keep)part.Free();
        }
        foreach(var mesh in Walk(gear).OfType<MeshInstance3D>())mesh.MaterialOverride=iron;
    }

    Aabb LocalBounds(MeshInstance3D mesh)=>Root.GlobalTransform.AffineInverse()*mesh.GlobalTransform*mesh.GetAabb();
    internal float FrameBottom()=>Walk(Nodes["Frame"]).OfType<MeshInstance3D>().Min(m=>LocalBounds(m).Position.Y);

    // Flatten the canopy around the belt line, leaving the chassis and axles
    // at their original heights. The returned roof height locates the next car.
    internal float FlattenRoof()
    {
        Show("DoorLeft",false);Show("DoorRight",false);
        float sill=(float)Belt;
        float peak=sill;
        foreach(var name in new[]{"Top","CabRoof","Windshield"}) {
            if(!Nodes.TryGetValue(name,out var node))continue;
            node.Scale=V(1,.69,1);
            var p=node.Position;
            node.Position=V(p.X,sill+(p.Y-sill)*.69,p.Z);
            foreach(var mesh in Walk(node).OfType<MeshInstance3D>())peak=Math.Max(peak,LocalBounds(mesh).End.Y);
        }
        return peak;
    }
    float _jammedHood,_looseDeck;
    internal void WreckPose(float lift)=>Pose(Mathf.Lerp(_jammedHood,1,lift),trunk:_looseDeck);

    // Removal and weathering belong to this instance. The driver's car and
    // the tow-away project can use the same Blender assets without inheriting it.
    internal void StripBody(int bay,bool stacked=false)
    {
        // These stationary cars never take another hit. Discard the original
        // vertex buffers now that the deformed meshes have been uploaded.
        ReleaseImpacts();
        bool strippedCab=stacked||bay==1;
        foreach(var mat in _materials.Values.OfType<ShaderMaterial>()) {
            if(mat.Shader.ResourcePath.EndsWith("YardGlass.gdshader",StringComparison.Ordinal)) {
                mat.SetShaderParameter("front_damage",strippedCab?2:bay is 2 or 4?0:1);
            }
            if(!mat.Shader.ResourcePath.EndsWith("CoachPaint.gdshader",StringComparison.Ordinal))continue;
            mat.SetShaderParameter("gloss",.17f);
            mat.SetShaderParameter("wear",.993f);
            mat.SetShaderParameter("yard_loss",stacked?.24f:.165f);
        }
        bool bare=bay is 1 or 5;
        if(bare||stacked)Show("FrontPlate",false);
        Show("BackPlate",false);
        if(bare) {
            Show("Nose",false);
            Show("LampDoors",false);
            Show("LightGlass",false);
        }
        if(stacked||bay is 1 or 4) {
            Show(bay<3?"DoorRight":"DoorLeft",false);
            if(stacked && bay%2==0) {Show("DoorRight",false);Show("DoorLeft",false);}
        }
        if(bay is 2 or 4)Show("Trunk",false);
        if(strippedCab) {
            // The mirror and windshield mount belong to Dashboard in the
            // Blender model. The InsideMirror node is just a camera marker.
            foreach(var (name,node) in Nodes)
                if(name is "Dashboard" or "GloveBox" or "Column" or "Steering" ||
                   name.EndsWith("Needle",StringComparison.Ordinal) || name.StartsWith("Mark_",StringComparison.Ordinal))
                    node.Hide();
        }
        if(stacked) {
            Show("Seats",false);
            if(bay%2==1)Show("Hood",false);
        }
        if(!stacked && bay is 0 or 3 or 5) {
            // A bent tie rod leaves one wheel toed in with positive or
            // negative camber. Move its contact patch out with the tread.
            int hit=bay==0?1:0;
            float side=hit==1?1:-1;
            float toe=side*(bay==3?-.264f:.421f);
            float tilt=side*(bay==3?.079f:.201f);
            Wheels[hit].Rotation=V(0,toe,tilt);
            Wheels[1-hit].Rotation=V(0,toe*.23,0);
            var contact=Shadows[hit+1];
            contact.Rotation=V(0,toe,0);
            contact.Position+=contact.Basis.X*(float)(Math.Sin(tilt)*Model.Radius);
        }
        _jammedHood=bay switch {0=>.056f,1=>.245f,3=>.029f,4=>.016f,5=>.141f,_=>0};
        _looseDeck=HasGate?0:bay is 0 or 5?.195f:0;
        WreckPose(0);
    }
}
