using Godot;
namespace Bellflower;

public partial class Main
{
    void WrenchChecks()
    {
        _game.Opened=true;_game.Buy(_game.Ads[0]);
        Home();
        int actions=0,misses=0;
        var errors=new HashSet<string>();
        bool probe=_args.Contains("--rays");
        var sample=_args.Where(Catalogue.Models.ContainsKey).ToHashSet();
        var seen=new HashSet<string>();
        var surfaces=new Dictionary<Mesh,TriangleMesh>();
        List<(MeshInstance3D Node,TriangleMesh Surface,Aabb Bounds)> geometry=[];
        void Prepare(Garage bay) {
            if(!probe)return;
            geometry.Clear();
            foreach(var node in Shop.Walk(bay.Auto.Root).OfType<MeshInstance3D>()) {
                if(node.Mesh==null||node.Mesh is not ArrayMesh mesh||bay.Auto.Shadows.Contains(node))continue;
                if(!surfaces.TryGetValue(mesh,out var tree))surfaces.Add(mesh,tree=mesh.GenerateTriangleMesh());
                geometry.Add((node,tree,mesh.GetAabb()));
            }
        }
        void Probe(Garage bay,WorkOrder job,Vector3 aim) {
            var eye=bay.Camera.GlobalPosition;
            var start=eye+eye.DirectionTo(aim)*bay.Camera.Near;
            float gap=.029f;
            string obstacle="";
            foreach(var (node,surface,bounds) in geometry) {
                if(!node.IsVisibleInTree())continue;
                var world=node.GlobalTransform.AffineInverse();
                var a=world*start;var b=world*aim;
                if(!bounds.IntersectsSegment(a,b))continue;
                using var hit=surface.IntersectSegment(a,b);
                if(hit.Count==0)continue;
                float delta=(node.GlobalTransform*hit["position"].AsVector3()).DistanceTo(aim);
                if(delta<=gap)continue;
                obstacle=node.GetParent().Name;gap=delta;
            }
            if(obstacle!="") {
                string id=job.Slot+" "+job.Point+" "+obstacle;
                if(seen.Add(bay.Car.ModelId+" "+id))GD.Print($"COVER {bay.Car.ModelId} {id} {gap*1000:F0} mm");
            }
        }
        Step("Shop-TwoTone",()=>{
            _trial=Owned.Preview();
            _trial.Livery=5;
            var bay=Workshop(_trial);
            bay.Yaw=-1.479f;bay.Elevation=.114f;
        },24);
        Step("",Home);
        // Evaluate every socket by projection, then capture one position per operation.
        void CheckMark(Garage bay,WorkOrder job) {
            var local=bay.Auto.Target(job);
            var pt=bay.Screen(local);
            if(!pt.IsFinite()||!R(73,130,1433,612).HasPoint(pt)||bay.Camera.IsPositionBehind(bay.Auto.Root.ToGlobal(local))) {
                string key=job.View+" "+job.Point;
                if(errors.Add(key))GD.Print($"MARK {bay.Car.ModelId} {job.Slot} {key} {pt}");
                misses++;
            }
            if(probe)Probe(bay,job,bay.Auto.Root.ToGlobal(local));
            actions++;
        }
        if(_args.Contains("--fleet")) {
            foreach(var (id,model) in Catalogue.Models.Where(pair=>sample.Count==0||sample.Contains(pair.Key)))Step("",()=>{
                var car=Car.Create(model);var bay=Workshop(car);
                foreach(var slot in Components.All) {
                    var job=new WorkOrder(car,slot,Part.Create(car[slot].Spec));
                    bay.Select(job.View,job);
                    while(!job.Done) {
                        if(probe&&job.Count==0)bay.Auto.Appearance(job);
                        bay.Update(0,true);
                        if(probe&&geometry.Count==0)Prepare(bay);
                        CheckMark(bay,job);job.Advance();
                    }
                }
                geometry.Clear();
                foreach(var surf in surfaces.Values)surf.Dispose();
                surfaces.Clear();
            },1);
        } else foreach(var slot in Components.All) {
            Step("",()=>{
                var fresh=Part.Create(Owned[slot].Spec);
                _game.Shelf.Add(fresh);_slot=slot;BeginWork(fresh);
            },4);
            var stub=new WorkOrder(Owned,slot,Part.Create(Owned[slot].Spec));
            while(!stub.Done) {
                var action=stub.Current;
                string anchor=action.Anchor;
                bool photograph=stub.Count==0&&(
                    (action.Count>1&&action.Remove)||
                    anchor=="Lift"&&!action.Remove||slot is Slot.Plugs or Slot.Block&&anchor is "Ground" or "Fuel" or "Hose" or "Mount"&&action.Remove);
                var name=photograph?"Bench-"+slot+"-"+anchor:"";
                Step(name,()=>{
                    Expect(_screen==Page.Work&&_job!.Slot==slot&&_job.Current==action,"Unexpected operation "+slot);
                    _garage!.Update(0,true);CheckMark(_garage,_job!);
                    _lastBolt=-1;
                },photograph?5:1);
                Step("",()=>Press(Key.E),2);
                stub.Advance();
            }
            Step("",()=>{
                Expect(_job==null&&_screen==Page.Bench,"Install did not finish "+slot);
                Expect(_store.Load()!.Active![slot].Id==Owned[slot].Id,"Replaced part missing from disk");
            },2);
        }
        Step("",()=>{
            GD.Print($"TEST Workbench / {actions} steps / {misses} outside working area / {errors.Count} unique");
            Expect(misses==0,"A job marker left the working area.");
            if(probe) {
                GD.Print($"TEST Sight lines / {seen.Count} positions blocked by more than 29 mm");
                Expect(seen.Count==0,"Check the obstructed work positions in the log.");
            }
            if(!_args.Contains("--fleet"))Expect(Owned.Running&&_game.Learned.Count==22,"All jobs learned");
            Home();
        });
    }
}
