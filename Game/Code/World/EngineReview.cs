using Godot;
using static Bellflower.Shop;
namespace Bellflower;

// Development-only model review. Each build is a fresh catalogue car and
// uses the garage installation rules. No career or saved car is opened.
static class EngineReview
{
    public static IEnumerable<int> Run(Node3D root,string[] ids,string mode)
    {
        int builds=0,issues=0,models=0;
        foreach(var id in ids) {
            var body=Catalogue.Models[id];
            bool seen=false;
            foreach(var block in Car.Create(body).Shop(Slot.Block)) {
                var engine=Catalogue.Engines[block.Key];
                if(mode=="boost" && BenchBuild.Count(engine)<4)continue;
                CarModel? view=null;
                int problems;
                try {
                    var c=BenchBuild.Create(body,engine,mode=="boost"?3:0);
                    if(mode!="fit") {
                        Install(c,Slot.Springs,"low");
                        Install(c,Slot.Bars,"traction");
                        Install(c,Slot.Cooling,"deep");
                    }
                    if(mode=="tuned") {
                        Install(c,Slot.Headers,"long");
                        Install(c,Slot.Cleaner,"mesh");
                        if(engine.Cylinders==8)Install(c,Slot.Exhaust,"dual");
                        Install(c,Slot.Intake,engine.Cylinders==8?"trips":"twos");
                        Install(c,Slot.Carb,engine.Cylinders==8?"tri":"big");
                    }
                    view=new CarModel(root,c,true,false,false);
                    problems=Inspect(view);
                    if(problems>0)GD.Print($"FIT {id} {engine.Id} {mode} / {problems} issues");
                } catch(Exception e) {
                    GD.Print($"FIT {id} {engine.Id} {mode} / {e.Message}");
                    problems=1;
                } finally {
                    view?.Root.Free();
                }
                builds++;
                seen=true;
                issues+=problems;
                yield return problems;
            }
            if(seen)models++;
            else if(mode!="boost") {
                GD.Print($"FIT {id} has no available engines");
                yield return 1;
                issues++;
            }
        }
        GD.Print($"ENGINE REVIEW {mode} / {models} bodies / {builds} assemblies / {issues} issues");
    }

    // Blender checks these very same meter-space rings against the body,
    // gearbox, steering and running gear. One set per distinct engine layout.
    public static void ExportCollectors(string[] ids)
    {
        List<object> cases=[];
        foreach(var id in ids) {
            var model=Catalogue.Models[id];
            var mount=EngineMount.For(model);
            var layouts=Car.Create(model).Shop(Slot.Block).Select(s=>Catalogue.Engines[s.Key])
                .Select(e=>e.Layout switch {"I4"=>"Four","I6"=>"Six",_=>e.Early?"Flathead":"V8"}).Distinct();
            bool[] options=[false,true];
            foreach(string layout in layouts)
            foreach(bool lowered in options)
            foreach(bool tubular in options)
            foreach(bool dual in options) {
                var rings=ExhaustFit.Runs(model,mount,lowered?-.0381f:0,layout is "Four" or "Six",tubular,dual);
                cases.Add(new {model=id,layout,lowered,@long=tubular,dual,
                    runs=rings.Select(r=>r.Select(q=>new[]{q.Center.X,q.Center.Y,q.Center.Z,q.Radius}))});
            }
        }
        string path=ProjectSettings.GlobalizePath("res://../QA/Realism/Collectors.json");
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path)!);
        System.IO.File.WriteAllText(path,System.Text.Json.JsonSerializer.Serialize(cases));
        GD.Print($"COLLECTORS {ids.Length} models / {cases.Count} assemblies");
    }

    static void Install(Car c,Slot slot,string key)
    {
        var choice=c.Shop(slot).FirstOrDefault(s=>s.Key==key)
            ?? throw new InvalidOperationException($"No compatible {slot} / {key}");
        var p=Part.Create(choice);
        var reason=c.Change(slot,p,[p]);
        if(reason.Length!=0)throw new InvalidOperationException(reason);
    }

    static int Inspect(CarModel v)
    {
        int issues=0;
        var car=v.Car;
        var nodes=v.Nodes;
        var gear=v.Gear!;
        var motor=v.Motor!;
        void Require(bool condition,string note) {
            if(condition)return;
            issues++;
            GD.Print($"FIT {car.ModelId} {car.Engine.Id} / {note}");
        }
        void At(Vector3 a,Vector3 b,string label) =>
            Require(a.IsFinite()&&b.IsFinite()&&a.DistanceTo(b)<.001f,label+" joint is displaced");
        foreach(var p in car.Fitted.Values) {
            var reason=car.FitIssue(p.Spec);
            Require(reason.Length==0,$"{p.Code} {reason}");
        }
        Require(car.Fitted.Count==Components.All.Length,"Missing stock assemblies");
        Require(nodes["Transmission"].IsVisibleInTree()&&nodes["Driveline"].IsVisibleInTree(),"Missing drivetrain");
        foreach(string name in new[]{"UpperHose","LowerHose"}) {
            var hose=nodes[name];
            Require(hose.IsVisibleInTree()&&hose.GetParent()==nodes["Radiator"],name+" not on radiator");
            foreach(string side in new[]{"Tank","Port"}) {
                var seat=nodes[name+side];
                At(hose.ToGlobal(seat.Position),seat.GlobalPosition,name+side);
            }
        }
        // The contact faces are defined in engine, gearbox and axle space.
        // Compare the assembled world positions, including lowered bodies.
        At(nodes["Transmission"].ToGlobal(V(0,.44,-.212)),motor.ToGlobal(V(0,.44,.370)),"Flywheel");
        At(nodes["Driveline"].ToGlobal(V(0,.402,.485)),nodes["Transmission"].ToGlobal(V(0,.44,.499)),"Yoke");
        At(nodes["Driveline"].ToGlobal(V(0,.402,1.405)),gear.ToGlobal(V(0,.354,1.398)),"Rear axle");
        At(v.Marks["Yoke"],v.Root.ToLocal(nodes["Driveline"].ToGlobal(V(0,.346,.567))),"Yoke tool");
        Require(v.Marks.Values.All(p=>p.IsFinite()),"Invalid tool position");
        double bulkhead=v.At("Bulkhead").Z;
        double kit=Walk(nodes["FirewallParts"]).OfType<MeshInstance3D>()
            .Max(m=>(v.Root.GlobalTransform.AffineInverse()*m.GlobalTransform*m.GetAabb()).End.Z);
        Require(bulkhead-kit>=.005,"Firewall wiring crosses the bulkhead");
        var exhaust=car[Slot.Exhaust];
        var loose=new Hardware(v.Root,exhaust.Spec,exhaust,car);
        try {
            var fitted=nodes["LeftPipe"].Named<MeshInstance3D>("Downpipes")!;
            var preview=loose.Pivot.Named<MeshInstance3D>("Downpipes")!;
            Require(fitted.IsVisibleInTree()&&fitted.Mesh.GetSurfaceCount()==1,"Missing head pipes");
            var a=fitted.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            var b=preview.Mesh.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Require(a.Length==b.Length&&a.Length>0&&a.Zip(b).All(pair=>pair.First.IsFinite()&&
                pair.First.DistanceTo(pair.Second)<.0001f),"Different collector fit on cart");
            foreach(string key in new[]{"LeftHanger","RightHanger"}) {
                var clamp=loose.Pivot.Named<Node3D>(key);
                Require((clamp!=null)==nodes[key].IsVisibleInTree(),$"Cart clamp differs from installed {key}");
                if(clamp!=null)At(clamp.Position,nodes[key].Position,key);
            }
            foreach(string side in new[]{"Left","Right"})
                foreach(string shape in ExhaustFit.Bends) {
                    string key=side+shape;
                    var tip=loose.Pivot.Named<Node3D>(key);
                    bool shown=nodes.TryGetValue(key,out var installed)&&installed.IsVisibleInTree();
                    Require((tip!=null)==shown,$"Cart bend differs from installed {key}");
                    if(tip!=null&&installed!=null)
                        Require(tip.Transform.IsEqualApprox(installed.Transform),$"Different cart length for {key}");
                }
        } finally {loose.Pivot.Free();}
        var boosted=car[Slot.Intake].Spec.Key=="blower";
        Require(nodes["Blower"].IsVisibleInTree()==boosted,"Incorrect blower visibility");
        var original=car.Model.EngineId==car.Engine.Id;
        var closed=motor.GlobalTransform;
        foreach(bool scoop in new[]{false,true}) {
            car.Scoop=scoop;
            v.Appearance();
            void Show(string key,bool expected) {
                if(nodes.TryGetValue(key,out var part))
                    Require(part.IsVisibleInTree()==expected,$"{key} visibility with scoop={scoop}");
            }
            bool cut=boosted&&nodes.ContainsKey("BlowerHood");
            Show("Scoop",scoop);
            Show("HoodSkin",!cut);
            Show("BlowerHood",cut);
            Show("BlowerCowl",cut&&!scoop);
            Show("HoodDetails",!scoop&&!cut);
            Show("HoodBadges",original&&!scoop&&!cut);
            Show("FenderBadges",original);
            Show("RightPipe",car.Grade(Slot.Exhaust)>0);
            foreach(string bend in ExhaustFit.Bends) {
                bool active=bend==ExhaustFit.Bend(car.Model);
                foreach(string side in new[]{"Left","Right"}) {
                    string key=side+bend;
                    Require(nodes.ContainsKey(key),$"Missing exhaust section {key}");
                    Show(key,active&&(side=="Left"||car.Grade(Slot.Exhaust)>0));
                    Require(PartFinish.Assembly(key)==Slot.Exhaust,$"Wrong surface finish for {key}");
                }
            }
            var pos=v.At("Hood");
            v.Pose(hood:1,door:1,trunk:1,passenger:1);
            Require(closed.IsEqualApprox(motor.GlobalTransform),"Panel motion moved the engine");
            v.Pose();
            At(pos,v.At("Hood"),"Hood return");
            issues+=PanelReview.Check(v,engineOnly:true);
        }
        return issues;
    }
}
