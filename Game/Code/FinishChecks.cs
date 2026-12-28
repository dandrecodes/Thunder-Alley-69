using Godot;

namespace Bellflower;

public partial class Main
{
    // Repeat the same garage views at known levels of wear, without modifying a career.
    void FinishChecks()
    {
        OpenShowroom("210");
        _hideLabels=true;
        var ids=_args.Where(Catalogue.Models.ContainsKey).ToArray();
        bool all=_args.Contains("--all");
        if(all)ids=Catalogue.Models.Keys.ToArray();
        else if(ids.Length==0)ids=["210","f100","charger","corvette","pickup","rambler","deuce"];
        Step("",CheckPartFinishes,24);
        foreach(string id in ids) {
            var car=Car.Create(Catalogue.Models[id]);
            // Sample the same wear pattern across reruns, repairs and views.
            var rng=new Random(Catalogue.Models.Keys.ToList().IndexOf(id)+1955);
            var bytes=new byte[16];
            foreach(var part in car.Fitted.Values) {
                rng.NextBytes(bytes);
                part.Id=new Guid(bytes);
            }
            foreach(int wear in all ? new[]{73} : new[]{0,35,68,90}) {
                var label=$"{id}-{wear:00}";
                Step(label+"-exterior",()=>{
                    car.Patina=wear*.01;
                    foreach(var part in car.Fitted.Values)part.Wear=car.Patina;
                    _garage!.Put(car);
                    var paint=Finishes(_garage.Auto.Body,"CoachPaint").First();
                    Expect(paint.GetShaderParameter("panel_index").AsInt32()>=0,id+" has no panel map");
                    Expect(Mathf.IsEqualApprox(paint.GetShaderParameter("wear").AsSingle(),(float)car.Patina),id+" paint condition");
                    Expect(paint.GetShaderParameter("fiberglass").AsBool()==(id is "avanti" or "corvette"),id+" body material");
                    float exposure=paint.GetShaderParameter("exposure").AsSingle();
                    if(car.Model.Year>=1965)Expect(exposure==0,id+" is too recent for rust");
                    if(car.Model.Year<=1956)Expect(exposure==1,id+" age missing from finish");
                    _garage.Yaw=1.03f;
                    _garage.Elevation=.124f;
                    _garage.Framing=1.01f;
                },7);
                if(!all) {
                    Step(label+"-side",()=>{_garage!.Yaw=-1.63f;_garage.Elevation=.037f;_garage.Framing=.874f;},4);
                    if(id=="charger")Step(label+"-rear",()=>{_garage!.Yaw=-2.59f;_garage.Elevation=.238f;_garage.Framing=1.06f;},4);
                    Step(label+"-wheel",()=>_garage!.Select(Viewpoint.FrontWheel),5);
                }
                Step(label+"-engine",()=>_garage!.Select(Viewpoint.Engine),5);
                if(all)continue;
                Step(label+"-carb",()=>_garage!.Select(Viewpoint.Carburetor,null,true),4);
                Step(label+"-gear",()=>_garage!.Select(Viewpoint.Gearbox),4);
                Step(label+"-panels",()=>{
                    _garage!.Reset();
                    _garage.Hood=_garage.Trunk=_garage.Passenger=true;
                    _garage.Yaw=1.19f;
                    _garage.Elevation=.32f;
                },5);
            }
            if(!all&&id=="210") {
                Step("210-refitted-engine",()=>{
                    foreach(var slot in new[]{Slot.Carb,Slot.Cleaner})
                        car.Fitted[slot]=Part.Create(car[slot].Spec,builtYear:CalendarYear);
                    _garage!.Put(car);
                    _garage.Select(Viewpoint.Engine);
                },6);
                Step("210-refitted-carb",()=>_garage!.Select(Viewpoint.Carburetor,null,true),4);
                Step("210-repainted-engine",()=>{
                    car.Patina=0;
                    _garage!.Put(car);
                    _garage.Select(Viewpoint.Engine);
                },6);
            }
        }
        Step("",()=>GD.Print($"TEST Reviewed finishes on {ids.Length} cars"));
    }

    static IEnumerable<ShaderMaterial> Finishes(Node root,string shader)
    {
        var resource=Shop.Load<Shader>($"Materials/{shader}.gdshader");
        foreach(var mesh in Shop.Walk(root).OfType<MeshInstance3D>()) {
            if(mesh.Mesh==null)continue;
            for(int i=0;i<mesh.Mesh.GetSurfaceCount();i++)
                if(mesh.GetSurfaceOverrideMaterial(i) is ShaderMaterial coat&&coat.Shader==resource)yield return coat;
        }
    }

    void CheckPartFinishes()
    {
        Expect(PartFinish.Exposure(1969,1965)==0&&PartFinish.Exposure(1969,0)==0,"rust on new or undated hardware");
        Expect(PartFinish.Exposure(1969,1961) is >0 and <1&&PartFinish.Exposure(1974,1961)==1,"calendar ageing");
        foreach(string id in new[]{"charger","f100","falcon"}) {
            var striped=Car.Create(Catalogue.Models[id]);
            striped.Livery=2;
            _garage!.Put(striped);
            var display=_garage.Auto;
            var bands=Finishes(display.Body,"CoachPaint").Where(m=>m.GetShaderParameter("scheme").AsInt32()==2).ToArray();
            if(id=="charger") {
                Expect(display.Nodes["StripeLeftDoor"].Visible&&display.Nodes["StripeLeftBody"].Visible,"missing fitted stripe");
                Expect(bands.Length==0,"painted band overlaps Charger stripe");
            } else {
                Expect(bands.Length>0,id+" has no painted side stripe");
                var band=bands[0].GetShaderParameter("side_band").AsVector3();
                Expect(band.X>striped.Model.FrontZ&&band.Y<striped.Model.RearZ&&band.X<0&&band.Y>0,id+" stripe spans a wheel");
                if(id=="f100")Expect(band.Z>.49f,"stripe below F-100 door");
            }
        }
        GD.Print("TEST Checked fitted and painted side stripes.");
        var car=Car.Create(Catalogue.Models["210"]);
        foreach(var (slot,part) in car.Fitted)part.Wear=.12+.033*(int)slot;
        _garage!.Put(car);
        var model=_garage.Auto;
        var maps=new HashSet<string>();
        void CheckGrain(ShaderMaterial coat)
        {
            var profile=coat.GetShaderParameter("profile").AsVector4();
            var map=coat.GetShaderParameter("micro").As<Texture2D>();
            Expect(map!=null&&map.GetWidth()>0&&profile.X>0&&profile.Y>0&&profile.Z>0&&profile.W>0,
                "missing part texture or surface response");
            maps.Add(map!.ResourcePath.GetFile().GetBaseName());
        }
        foreach(var coat in Finishes(model.Root,"Salvage").Distinct())CheckGrain(coat);
        // One independently named mesh from each serviceable assembly.
        string[] samples=["Crankcase","PistonHeads","Banks","Chain","Manifold","TwoBarrel","Air",
            "Leads","Plugs","Manifolds","LeftPipe","Radiator","Flywheel","Transmission","Driveline",
            "RearEnd","Drum","Springs","Dampers","StockLinks","Steel","Rubber"];
        float Decay(ShaderMaterial m)=>m.GetShaderParameter("decay").AsSingle();
        float Exposure(ShaderMaterial m)=>m.GetShaderParameter("exposure").AsSingle();
        Vector2 Pattern(ShaderMaterial m)=>m.GetShaderParameter("variation").AsVector2();
        ShaderMaterial Sample(Slot s)=>Finishes(model.Root.Named<Node3D>(samples[(int)s])!,"Salvage").First();
        foreach(var slot in Components.All) {
            var part=car[slot];
            var fitted=Sample(slot);
            Expect(Mathf.IsEqualApprox(Decay(fitted),(float)part.Wear)&&Exposure(fitted)==1,slot+" finish on car");
            var loose=new Hardware(_garage.Root,part.Spec,part,car);
            var same=Finishes(loose.Pivot,"Salvage").Where(m=>Pattern(m)==Pattern(fitted)).ToArray();
            Expect(same.Length>0&&same.All(m=>Decay(m)==Decay(fitted)&&Exposure(m)==1),slot+" finish on table");
            foreach(var coat in same.Distinct())CheckGrain(coat);
            loose.Pivot.Free();
        }
        foreach(var grain in new[]{"SandCast","ToolSteel","BakedEnamel","BuffedMetal","FrictionLining","Vulcanized","WovenCord"})
            Expect(maps.Contains(grain),"missing part finish "+grain);
        GD.Print($"TEST Checked {maps.Count} part textures on fitted and loose assemblies.");
        var block=car[Slot.Block];
        block.Wear=.78;
        block.Check=Check.Unknown;
        model.RefreshWear();
        Expect(Decay(Sample(Slot.Block))==.39f,"untested engine reveals its condition");
        block.Check=Check.Tested;
        model.RefreshWear();
        Expect(Decay(Sample(Slot.Block))==.78f,"engine test did not refresh wear");
        block.Rebuild();
        model.RefreshWear();
        Expect(Decay(Sample(Slot.Block))<.03f&&Decay(Sample(Slot.Heads))>.15f,"rebuilding changed the wrong parts");
        var replacement=Part.Create(car[Slot.Carb].Spec,builtYear:CalendarYear);
        var job=new WorkOrder(car,Slot.Carb,replacement);
        while(!job.Done&&!job.NewOn)job.Advance(true);
        model.RefreshWear(job);
        Expect(Decay(Sample(Slot.Carb))==0&&Exposure(Sample(Slot.Carb))==0,"replacement inherited wear or age");
        Expect(Decay(Sample(Slot.Intake))>.2f,"new carburetor cleaned the intake");
        // Inline engines have one manifold. The two V8 layouts have two.
        var layouts=Catalogue.Models.Values.DistinctBy(m=>(m.Engine.Layout,m.Engine.Early)).ToArray();
        foreach(var body in layouts) {
            var example=Car.Create(body,wear:.62);
            foreach(var part in new[]{example[Slot.Block],example[Slot.Headers],
                Part.Create(example.Shop(Slot.Headers).First(s=>s.Key=="long"),.62,builtYear:body.Year)}) {
                var piece=new Hardware(_garage.Root,part.Spec,part,example);
                string bank=part.Slot==Slot.Headers&&part.Spec.Grade>0?"Headers":"Manifolds";
                Expect(piece.Pivot.Named<Node3D>(bank)!=null&&
                    (piece.Pivot.Named<Node3D>(bank+"R")!=null)==(body.Engine.Cylinders==8),
                    body.Title+" exhaust banks in parts viewer");
                Expect(Finishes(piece.Pivot,"Salvage").Any(m=>Mathf.IsEqualApprox(Decay(m),(float)part.Wear)),
                    body.Title+" missing bench wear");
                piece.Pivot.Free();
            }
        }
        GD.Print($"TEST Inspected engines, cast manifolds and tube headers on {layouts.Length} engine layouts.");
        GD.Print("TEST Finishes matched on all 22 assemblies. Inspection, rebuild and replacement checks passed.");
    }
}
