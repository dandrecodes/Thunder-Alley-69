using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// Development camera for the assembled exhaust. Every proof starts with a
// fresh catalog car. No garage state, job or career is opened.
sealed class PipeReview
{
    readonly string _system;
    readonly bool _swap;
    readonly bool _lowered;
    public readonly string[] Shots;

    public PipeReview(string[] args,Node3D root,Godot.Environment world)
    {
        const string key="--system=";
        _system=args.FirstOrDefault(a=>a.StartsWith(key,StringComparison.Ordinal))?[key.Length..]??"stock";
        if (_system is not ("stock" or "single" or "dual" or "long" or "longsingle"))
            throw new ArgumentException("Choose stock, single, dual, long or longsingle for --system.");
        _lowered=args.Contains("--lowered");
        _swap=args.Contains("--swap8");
        string tag=_system+(_swap?"-v8":"")+(_lowered?"-low":"");
        Shots=[tag+"-under",tag+"-flange",tag+"-floor"];
        world.AmbientLightEnergy=1.2f;
        world.TonemapExposure=1.15f;
        Spot(root,V(-1.6,-2,-2),V(-.3,.27,-1.1),"fff7ec",4.5,5,59);
        Spot(root,V(1.6,-2,-2),V(.3,.27,-1.1),"e9f5ff",4.5,5,59);
        Spot(root,V(0,-2,1.8),V(0,.28,.34),"fffbf5",3,5,58);
    }

    public Car Build(Model body)
    {
        var c=Car.Create(body);
        if (_swap) {
            var engine=c.Shop(Slot.Block).Select(s=>Catalogue.Engines[s.Key])
                .First(e=>e.Cylinders==8 && !e.Early);
            c=BenchBuild.Create(body,engine,0);
        }
        void Install(Slot slot,string key)
        {
            var part=Part.Create(c.Shop(slot).First(s=>s.Key==key));
            var issue=c.Change(slot,part,[part]);
            if (issue!="")throw new InvalidOperationException(issue);
        }
        if (_system is "long" or "longsingle")Install(Slot.Headers,"long");
        if (_system is "single" or "longsingle")Install(Slot.Exhaust,"pipe");
        if (_system is "dual" or "long" && c.Shop(Slot.Exhaust).Any(s=>s.Key=="dual"))
            Install(Slot.Exhaust,"dual");
        if (_lowered)Install(Slot.Springs,"low");
        GD.Print($"PIPES {body.Id} {c.Engine.Id} {c[Slot.Headers].Spec.Key} {c[Slot.Exhaust].Spec.Key}");
        return c;
    }

    public void Aim(CarModel model,Camera3D camera,int shot)
    {
        if (shot==0) {
            foreach(var shadow in model.Shadows)shadow.Visible=false;
            camera.Position=V(0,-1.51,model.EngineZ+.462);
            camera.LookAt(V(0,.26,model.EngineZ+.462),V(0,0,1));
            camera.Fov=29;
        } else if (shot==1) {
            camera.Position=V(.183,-.771,model.EngineZ+1.13);
            camera.LookAt(V(0,.26,model.EngineZ+.50),V(0,0,1));
            camera.Fov=33;
        } else {
            camera.Position=V(0,-4.34,0);
            camera.LookAt(V(0,.28,0),V(1,0,0));
            camera.Fov=39;
        }
    }
}
