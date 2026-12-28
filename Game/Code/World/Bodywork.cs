using Godot;
using static System.MathF;
using Arrays=Godot.Collections.Array;
using static Bellflower.ImpactZone;

namespace Bellflower;

public sealed partial class CarModel
{
    // Always work from the closed, undamaged car. The factory meshes are
    // shared by all cars of this model. Nothing here edits them in place.
    sealed record Stamping(MeshInstance3D Node,Mesh Original,Transform3D Rest,Material?[] Coats)
    {
        public readonly Aabb Bounds=Rest*Original.GetAabb();
        public Arrays[]? Stock;
        public Fold[]? Updates;
        public int ZoneMask,Marks;
        public void Read()
        {
            Stock??=Enumerable.Range(0,Coats.Length).Select(Original.SurfaceGetArrays).ToArray();
        }
    }
    readonly List<Stamping> _stampings=[];
    readonly List<(Label3D Label,Vector3 Origin,Vector3 Point)> _badges=[];
    readonly List<(SpotLight3D Light,Vector3 Origin,Basis Basis,float Power)> _originalLamps=[];
    readonly Dictionary<StandardMaterial3D,ShaderMaterial> _cracks=[];
    readonly Dictionary<SpotLight3D,float> _rearBeam=[];
    Vector3 _frontPlate,_rearPlate;
    BodyDamage? _shownDamage;
    int _shownRevision=-1;
    internal int DeformedMeshes { get; private set; }
    internal int ScarredSurfaces { get; private set; }

    void RememberBody()
    {
        var open=(Hood,Door,Trunk,Passenger);
        Pose();
        Transform3D inverse=Body.GlobalTransform.AffineInverse();
        _frontPlate=inverse*Nodes["FrontPlate"].GlobalPosition;
        _rearPlate=inverse*Nodes["BackPlate"].GlobalPosition;
        var elements=Shop.Walk(Body);
        if(Motor!=null)elements=elements.Concat(Shop.Walk(Nodes["Radiator"])).Concat(Shop.Walk(Nodes["Utilities"]));
        foreach(var node in elements) {
            if(node is Label3D label) {
                _badges.Add((label,label.Position,inverse*label.GlobalPosition));
                continue;
            }
            if(node is not MeshInstance3D mesh || mesh.Mesh==null)continue;
            if(mesh.GetParent().Name.ToString() is "Seats" or "Steering" or "Column" or "Dashboard"
                or "GloveBox" or "SpeedNeedle" or "TachNeedle" or "TempNeedle" or "Top" or "CabRoof" or "Windshield")continue;
            var original=mesh.Mesh;
            var coats=new Material?[original.GetSurfaceCount()];
            for(int i=0;i<coats.Length;i++)coats[i]=mesh.GetSurfaceOverrideMaterial(i);
            _stampings.Add(new(mesh,original,inverse*mesh.GlobalTransform,coats));
        }
        foreach(var light in Beams.Concat(RearLights))_originalLamps.Add((light,light.Position,light.Basis,light.LightEnergy));
        Pose(open.Hood,open.Door,open.Trunk,open.Passenger);
    }

    // Work in metres in body space. The same deformation field reaches the
    // valance, bumper, hood edge, bezels and paint across their separate meshes.
    readonly struct Dent
    {
        readonly float _side,_end,_width,_length,_center,_height,_depth,_force,_axle,_radius;
        readonly Vector3 _bracket;
        readonly bool _wreck;
        public Dent(ImpactZone zone,double level,Model model,float doorZ,Vector3 frontPlate,Vector3 rearPlate,bool wreck)
        {
            _wreck=wreck;
            _side=zone is Front or Rear?0:zone is LeftFront or LeftDoor or LeftRear?-1:1;
            _end=zone is LeftDoor or RightDoor?0:zone is Front or LeftFront or RightFront?-1:1;
            _bracket=_end<0?frontPlate:rearPlate;
            _width=(float)(model.Width*.0127);
            _length=(float)(model.Length*.0127);
            _center=_end==0?doorZ:_length*_end;
            _radius=(float)model.Radius;
            _axle=(float)(_end<0?model.FrontZ:model.RearZ);
            _height=ContactHeight(model);
            _force=(float)level;
            _depth=Mathf.SmoothStep(.12f,1,_force);
        }

        public bool Near(Aabb box)
        {
            if(box.Position.Y>_height+.74f || box.End.Y<.10f)return false;
            if(_side!=0 && (_side>0?box.End.X:-box.Position.X)<.15f*_width)return false;
            if(_end==0)return box.End.Z>_center-1.08f && box.Position.Z<_center+1.08f;
            return (_end>0?box.End.Z:-box.Position.Z)>_length-1.48f;
        }

        public Vector3 Offset(Vector3 p,out float mark)
        {
            mark=0;
            // Keep bumper, bracket and fasteners together around the plate.
            if(_end!=0 && Abs(p.Z-_bracket.Z)<.18f) {
                var q=(p-_bracket).Abs();
                float rim=Max(q.X-.182f,Max(q.Y-.098f,q.Z-.087f));
                if(rim<.09f)p=_bracket.Lerp(p,Mathf.SmoothStep(0,.09f,rim));
            }
            float h=p.Y-_height, x=_side*p.X/_width;
            float d=_end!=0?_length-_end*p.Z:Abs(p.Z-_center);
            if(h<-.54f || h>.74f || d>1.48f || _side!=0 && x<.15f)return default;
            float lateral=_side==0?1-Mathf.SmoothStep(.3f,1.04f,Abs(p.X)/_width):
                Mathf.SmoothStep(_end==0?.59f:.15f,.91f,x);
            if(lateral==0)return default;
            if(_end==0) {
                // Broad door skin dent with two tighter, slanted crease lines.
                float z=p.Z-_center;
                float u=z/(.69f+.36f*_force), v=h/.46f;
                float dent=lateral*Max(0,1-u*u-v*v);
                if(dent<=0)return default;
                mark=_force*dent;
                float fold=Abs(h+.12f*z-.012f*Sin(z*14));
                float ridge=1-Mathf.SmoothStep(0,.066f,fold);
                float lower=1-Mathf.SmoothStep(0,.078f,Abs(h-.21f*z+.134f));
                float push=_depth*dent*(.045f*dent+.018f*ridge+.009f*lower);
                if(_wreck)push*=2.12f;
                return new(-_side*push,-.12f*push,0);
            }
            // Compress the end progressively. Buckle the deck or hood above
            // the rail and leave clearance around the wheel and glass.
            float span=_side==0?1.12f:1.18f;
            float body=lateral*(1-Mathf.SmoothStep(.03f,span,d))*
                (1-Mathf.SmoothStep(.40f,.73f,h))*Mathf.SmoothStep(-.53f,-.23f,h);
            if(body<=0)return default;
            mark=_force*body;
            if(_depth==0)return default;
            float wheel=1-Mathf.SmoothStep(_radius+.035f,_radius+.39f,Abs(p.Z-_axle));
            float guard=wheel*(1-Mathf.SmoothStep(2.04f*_radius,2.44f*_radius,p.Y))*Mathf.SmoothStep(.39f,.73f,Abs(p.X)/_width);
            float crush=body*_depth;
            float diagonal=Abs(p.X)*.175f+.018f*Sin(13*p.X);
            float crease=Max(0,1-Abs(d-.49f+diagonal)*5.6f);
            float ripple=Sin(d*22+diagonal*15+h*8);
            float top=Mathf.SmoothStep(.04f,.34f,h);
            float sideFold=1-Mathf.SmoothStep(0,.084f,Abs(h+.125f*d+.046f*ripple));
            float inwards=_side*crush*(.092f+.054f*sideFold+.014f*ripple)*(1-.97f*guard);
            float up=crush*(top*(.13f*crease+.014f*ripple+.012f)-.048f*(1-top)*(.58f+.42f*sideFold))*(1-.9f*guard);
            float shortening=crush*(_side==0?.205f:.192f)*(.96f+.04f*ripple)*(1-.99f*guard);
            if(_wreck) {
                // A total loss can fold beyond repair. Preserve the wheel wells
                // and motor mounts while kinking the upper skin and bumper.
                float buckled=crush*(1-guard);
                float ridge=Max(0,1-Abs(d-.644f+.276f*p.X+.036f*Sin(9*p.X))*5.3f);
                float sag=.48f+.46f*Sin(3.6f*p.X+.72f);
                up+=buckled*(top*(.104f*ridge+.026f*crease+.027f*ripple)
                    -(1-top)*(.046f+.154f*sag));
                inwards*=1.62f;
                shortening+=buckled*(.048f+.067f*sag+.016f*ripple);
            }
            return new(-inwards,up,-_end*shortening);
        }
    }

    static float ContactHeight(Model model)=>System.Math.Clamp((float)model.Height*.0107f,.51f,.68f);

    static Vector3 Crush(Vector3 p,Dent[] dents,out float scuff)
    {
        Vector3 delta=default;
        scuff=0;
        foreach(var dent in dents) {
            var offset=dent.Offset(p,out float hit);
            scuff=Max(hit,scuff);
            // Adjacent zones share their lip. Do not fold it twice.
            if(Abs(offset.X)>Abs(delta.X))delta.X=offset.X;
            if(Abs(offset.Y)>Abs(delta.Y))delta.Y=offset.Y;
            if(Abs(offset.Z)>Abs(delta.Z))delta.Z=offset.Z;
        }
        return delta;
    }

    // Only plain managed arrays and value types reach the worker threads.
    // Reading meshes, assigning materials and updating the scene stay on the
    // game thread. Leaving a race can safely discard an unfinished calculation.
    sealed class Fold(Transform3D rest,Vector3[] points,Vector3[] normals,Dent[] dents,bool shell,Vector3? plate,float height)
    {
        public bool Moved,Marked;
        public float Peak;
        public readonly Vector3[] Points=points,Normals=normals;
        public Vector2[]? Scars;

        public void Calculate()
        {
            var inverse=rest.Basis.Inverse();
            if(shell)Scars=new Vector2[Points.Length];
            for(int i=0;i<Points.Length;i++) {
                var p=rest*Points[i];
                // The backing, bolts and raised digits stay together.
                var delta=Crush(plate??p,dents,out float hit);
                if(Scars!=null) {
                    Scars[i]=new(hit,p.Y-height);
                    Marked|=hit>0;
                    Peak=Max(hit,Peak);
                }
                if(delta.LengthSquared()<1e-10f)continue;
                Points[i]+=inverse*delta;
                Moved=true;
                if(plate!=null)continue;
                // Bend the smooth normals in their local tangent planes.
                // Avoid smoothing over the sharp edges of the chrome.
                var n=(rest.Basis*Normals[i]).Normalized();
                var tangent=n.Cross(Abs(n.Y)<.91f?Vector3.Up:Vector3.Right).Normalized()*.003f;
                var bitangent=n.Cross(tangent);
                var t=tangent+Crush(p+tangent,dents,out _)-delta;
                var b=bitangent+Crush(p+bitangent,dents,out _)-delta;
                var normal=t.Cross(b).Normalized();
                if(normal.Dot(n)>.18f)Normals[i]=(inverse*normal).Normalized();
            }
        }
    }

    readonly double[] _depths=new double[BodyDamage.Zones.Length];
    Task? _pending;
    internal bool Shaping=>_pending!=null;
    Dent[] _dents=[];
    static readonly ParallelOptions Workers=new(){MaxDegreeOfParallelism=4};

    Dent ToolFor(ImpactZone zone,double strength)=>new(zone,strength,Model,Nodes["DoorLeft"].Position.Z+.57f,_frontPlate,_rearPlate,_wreck);

    // GPU readback is much slower than the dent itself. Take a CPU snapshot
    // during staging, restricted to the cars and meshes in this race.
    public void PrepareImpacts()
    {
        if(_stampings.Count==0)RememberBody();
        var all=BodyDamage.Zones.Select(z=>ToolFor(z,1)).ToArray();
        foreach(var part in _stampings)
            if(all.Any(d=>d.Near(part.Bounds)))part.Read();
    }

    public void ReleaseImpacts()
    {
        foreach(var part in _stampings) {
            if(part.Stock!=null)foreach(var surface in part.Stock)surface.Dispose();
            part.Stock=null;
        }
    }

    public void ShowDamage(BodyDamage panels,bool racing=false)
    {
        if(_pending!=null) {
            if(!_pending.IsCompleted&&racing)return;
            _pending.GetAwaiter().GetResult();
            _pending=null;
            ApplyFolds();
        }
        if(_shownDamage==panels && _shownRevision==panels.Revision)return;
        _shownDamage=panels;
        _shownRevision=panels.Revision;
        if(_stampings.Count==0) {
            if(panels.Count==0)return;
            RememberBody();
        }
        int changed=0;
        var tools=new List<(int Bit,Dent Dent)>();
        foreach(var z in BodyDamage.Zones) {
            int bit=1<<(int)z;
            if(panels[z]!=_depths[(int)z])changed|=bit;
            _depths[(int)z]=panels[z];
            if(panels[z]>0)tools.Add((bit,ToolFor(z,panels[z])));
        }
        if(changed==0)return;
        _dents=tools.Select(t=>t.Dent).ToArray();
        var work=new List<Fold>();
        foreach(var part in _stampings) {
            int mask=0;
            foreach(var (bit,dent) in tools)
                if(dent.Near(part.Bounds))mask|=bit;
            if(((mask|part.ZoneMask)&changed)==0)continue;
            part.ZoneMask=mask;
            if(mask==0) { part.Updates=[];continue; }
            var affected=tools.Where(t=>(t.Bit&mask)!=0).Select(t=>t.Dent).ToArray();
            part.Read();
            var stock=part.Stock!;
            part.Updates=new Fold[stock.Length];
            for(int i=0;i<stock.Length;i++) {
                string? name=part.Original.SurfaceGetMaterial(i)?.ResourceName;
                bool shell=name is "Paint" or "Decal" or "Roof" or "Chrome" or "Nickel" or "Polish" or "LetterChrome" or "Iron" or "Satin" or "Alloy"
                    or "Ruby" or "Brake" or "Headlamp" or "Lens";
                var points=stock[i][(int)Mesh.ArrayType.Vertex].AsVector3Array();
                var normals=stock[i][(int)Mesh.ArrayType.Normal].AsVector3Array();
                Vector3? plate=null;
                if(name=="Plate"||part.Node.Name=="Registration")
                    plate=(part.Rest*points[0]).Z<0?_frontPlate:_rearPlate;
                part.Updates[i]=new(part.Rest,points,normals,affected,shell,plate,ContactHeight(Model));
                work.Add(part.Updates[i]);
            }
        }
        void Calculate()=>Parallel.ForEach(work,Workers,fold=>fold.Calculate());
        if(racing&&work.Count>0)_pending=Task.Run(Calculate);
        else {Calculate();ApplyFolds();}
    }

    Material? ImpactFinish(Stamping part,int i,Fold[] folds)
    {
        var coat=part.Coats[i];
        if(folds.Length==0 || folds[i].Peak<.37f || coat is not StandardMaterial3D glass)return coat;
        string name=part.Original.SurfaceGetMaterial(i)?.ResourceName??"";
        if(name is not ("Headlamp" or "Lens" or "Ruby" or "Brake"))return coat;
        if(_cracks.TryGetValue(glass,out var cover))return cover;
        cover=new ShaderMaterial{Shader=Shop.Load<Shader>("Materials/CrackedLens.gdshader")};
        cover.SetShaderParameter("original",glass.AlbedoColor);
        cover.SetShaderParameter("metal",glass.Metallic);
        cover.SetShaderParameter("gloss_roughness",glass.Roughness);
        cover.SetShaderParameter("bulb",glass.Emission);
        cover.SetShaderParameter("power",glass.EmissionEnabled?glass.EmissionEnergyMultiplier:0);
        _cracks.Add(glass,cover);
        return cover;
    }

    void ApplyFolds()
    {
        foreach(var part in _stampings) {
            if(part.Updates is not {} folds)continue;
            part.Updates=null;
            part.Marks=folds.Count(f=>f.Marked);
            Mesh next=part.Original;
            if(folds.Any(f=>f.Moved||f.Marked)) {
                var pressed=new ArrayMesh();
                for(int i=0;i<folds.Length;i++) {
                    var f=folds[i];
                    using var arrays=part.Stock![i].Duplicate();
                    if(f.Moved) {
                        arrays[(int)Mesh.ArrayType.Vertex]=f.Points;
                        arrays[(int)Mesh.ArrayType.Normal]=f.Normals;
                    }
                    if(f.Marked)arrays[(int)Mesh.ArrayType.TexUV2]=f.Scars!;
                    pressed.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
                    pressed.SurfaceSetMaterial(i,part.Original.SurfaceGetMaterial(i));
                }
                next=pressed;
            }
            if(next==part.Node.Mesh)continue;
            var previous=part.Node.Mesh;
            part.Node.Mesh=next;
            if(previous!=part.Original)previous.Dispose();
            for(int i=0;i<part.Coats.Length;i++)part.Node.SetSurfaceOverrideMaterial(i,ImpactFinish(part,i,folds));
        }
        DeformedMeshes=_stampings.Count(p=>p.Node.Mesh!=p.Original);
        ScarredSurfaces=_stampings.Sum(p=>p.Marks);
        foreach(var (label,rest,point) in _badges) {
            var delta=Crush(point,_dents,out _);
            label.Position=rest+label.GetParent<Node3D>().GlobalBasis.Inverse()*Body.GlobalBasis*delta;
        }
        foreach(var (light,rest,basis,power) in _originalLamps) {
            var delta=Crush(rest,_dents,out float pressure);
            float output=1-.8f*Mathf.SmoothStep(.37f,.83f,pressure);
            if(rest.Z>0)_rearBeam[light]=output;
            else light.LightEnergy=power*output;
            light.Position=rest+delta;
            light.Basis=basis*new Basis(Vector3.Up,-delta.X*1.12f)*new Basis(Vector3.Right,delta.Y*1.65f);
        }
    }
}
