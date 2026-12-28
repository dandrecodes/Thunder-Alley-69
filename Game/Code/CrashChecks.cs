using Godot;
using System.Diagnostics;
using static Bellflower.ImpactZone;
namespace Bellflower;

public partial class Main
{
    void CrashChecks()
    {
        _game.Opened=true;
        Options.Weather=1;
        Options.Cockpit=false;
        Options.Hints=false;
        Options.AdaptiveResolution=false;
        if(_args.Contains("--ultra"))Options.Quality=2;
        if(_args.Contains("--low"))Options.Quality=0;
        ApplyOptions();
        var car=Car.Create(Catalogue.Models["mustang"]);
        car.Finish="af2220";
        car.Roof=car.Finish;
        car.RoadDirt=0;
        _game.Cars.Add(car);
        _game.ActiveId=car.Id;
        _game.Cash=410;
        Home();
        if(_args.Contains("--all")) {
            foreach(var model in Catalogue.Models.Values)CheckBodyModel(model);
            return;
        }
        if(_args.Contains("--gallery")){DamageGallery();return;}
        Step("01-Straight",wait:28);
        bool scrape=false;
        _sounds.Played+=cue=>{ if(cue==Cue.BarrierScrape)scrape=true; };
        Step("",()=>{_event=_game.Solo(Route.Foundry,false);StartRun();},20);
        Until("time trial",()=>_screen==Page.Run&&_race!=null);
        Step("02-Rail",()=>{
            var race=_race!;
            AdvanceTo(9.2);
            var d=race.Player;
            Expect(d.Started,"Race start");
            d.Position=103;d.Gear=3;
            d.Speed=28;d.Heading=.45;
            d.Side=d.Track.Width-car.Model.Width*.0127-.48;
            race.Tick(new(.19),ShiftMode.Manual,false,false);
            Expect(d.Scrapes==1&&d.LastZone==RightFront&&car.Panels[RightFront]>.65,"Front corner on rail");
            GD.Print($"TEST Rail hit {d.LastZone} {d.ImpactStrength:F3}, wheel {car[Slot.Wheels].Health:F3}");
        },30);
        Step("",()=>{
            Expect(scrape&&_track!.Player.Model.DeformedMeshes>0,"Collision sound and live bodywork");
            var lamps=_track!.Player.Model.Beams;
            float left=lamps.Single(b=>b.Position.X<0).LightEnergy;
            float right=lamps.Single(b=>b.Position.X>0).LightEnergy;
            Expect(left>0&&right>0&&right<.5*left,"Damaged lamp loses output on the hit side");
            GD.Print($"TEST Headlight output left {left:F1}, right {right:F1}");
            AdvanceTo(250);
        },14);
        Until("collision result",()=>_screen==Page.Finish);
        Step("03-Slip",()=>{
            Expect(_lastSlip!.Notes.Contains("Right front fender"),_lastSlip.Notes);
            Expect(CurrentTip()?.Id=="impact","First collision tip");
            Expect(_store.Load()?.Active?.Panels[RightFront]==car.Panels[RightFront],"Save at finish");
        });
        Step("04-Garage",()=>{Home();_toast="";},32);
        Click("Body repairs","05-Fender",28);
        Step("",()=>Expect(_panel==RightFront&&_garage!.Auto.ScarredSurfaces>0&&CurrentTip()?.Id=="body-repairs","Inspect bent fender"));
        KeyShot(Key.Space,"06-Preview",18);
        Step("",()=>Expect(_showRepair&&_garage!.Auto.DeformedMeshes==0&&car.Panels.Count==1,"Preview only"));
        KeyShot(Key.B,"06-Wheels",22);
        Step("",()=>Expect(_screen==Page.Bench&&_slot==Slot.Wheels&&_garage!.Car==Owned&&_garage.Camera.Position.X>0,"Inspect the wheel that took the hit"));
        KeyShot(Key.Escape);
        KeyShot(Key.X);
        KeyShot(Key.Space);
        KeyShot(Key.Escape);
        Step("",()=>{
            Expect(_screen==Page.Garage&&Owned.Panels.Count==1,"Cancel preview");
            car.Panels.Strike(LeftDoor,.74);
            car.Panels.Strike(Rear,.94);
            car.Panels.Strike(LeftRear,.14);
            car.Panels.Strike(Front,.83);
        });
        KeyShot(Key.X);
        Click("Left door","07-Door",18);
        KeyShot(Key.Space,"07-Preview",18);
        Click("Rear end","08-Rear",18);
        KeyShot(Key.Space,"08-Preview",18);
        Click("Left rear quarter","09-Brush",18);
        Click("Front end","10-Front",18);
        int total=0,start=0;
        double wear=0;
        Step("",()=>{
            total=car.Panels.Price();start=_game.Cash;
            wear=car[Slot.Wheels].Health;
            _game.Cash=car.Panels.Price(Front);
        });
        Step("",()=>Expect(_buttons.All(b=>b.Label!="Repair all"||b.Action==null),"Limit repair to cash"));
        KeyShot(Key.E);
        Step("",()=>{
            Expect(_game.Cash==0&&car.Panels.Count==4&&car.Panels[Front]==0,"One panel");
            _game.Cash=start-(total-car.Panels.Price());
        });
        KeyShot(Key.A);
        Step("11-Repaired",()=>{
            _toast="";
            Expect(_screen==Page.Garage&&_game.Cash==start-total&&car.Panels.Count==0,"Complete body repairs");
            Expect(Owned[Slot.Wheels].Health==wear&&_store.Load()?.Active?.Panels.Count==0,"Separate part wear");
        },25);
        Step("",()=>{_event=_game.Solo(Route.Foundry,true);_event.Light=Light.Night;StartRun();},20);
        Until("practice",()=>_screen==Page.Run&&_race!=null);
        Step("",()=>{
            var d=_race!.Player;
            Expect(_track!.Player.Model.Beams.Count==2&&_track.Player.Model.Beams.All(b=>b.LightEnergy==70),"Headlights after repair");
            d.Strike(Rear,15,0);
            Expect(d.Panels.Count==1&&car.Panels.Count==0,"Temporary practice damage");
        });
        Until("temporary mesh deformation",()=>_track!.Player.Model.DeformedMeshes>0);
        Step("",()=>{
            LeaveRoad();Home();
            Expect(_garage!.Auto.DeformedMeshes==0&&Owned.Panels.Count==0,"Clean return from practice");
            GD.Print("TEST Body shop, damage, sound, preview, cost, saved repairs, practice");
        });
        Step("",()=>{
            _game.Rivals[1].Car=Car.Create(car.Model,16);
            _game.Rivals[1].Car.Finish="24849b";
            _event=new(){Route=Route.Foundry,Kind=RaceKind.Street,Opponent=1,Light=Light.Night};
            StartRun();
        });
        Until("double impact",()=>_screen==Page.Run&&_race!=null);
        Step("",()=>{
            AdvanceTo(10);
            var race=_race!;
            var a=race.Player;var b=race.Other!;
            a.Side=b.Side=0;
            a.Heading=b.Heading=a.Yaw=b.Yaw=0;
            a.Speed=33;b.Speed=10;
            a.Position=126;
            b.Position=a.Position+car.Model.Length*.0254*.972;
            race.Tick(new(.23),ShiftMode.Manual,false,false);
            Expect(a.LastZone==Front&&b.LastZone==Rear&&a.Panels.Count==1&&b.Panels.Count==1,"Two car contact");
            _track!.Update(.01,Options);
            a.Strike(LeftDoor,8,15);
        },1);
        Until("both cars reshaped",()=>!_track!.Player.Model.Shaping&&!_track.Other!.Model.Shaping);
        Step("12-Contact",()=>{
            var a=_track!.Player.Model;var b=_track.Other!.Model;
            Expect(a.DeformedMeshes>0&&b.DeformedMeshes>0&&a.Car.Panels[Rear]==0&&b.Car.Panels[Front]==0,"Same model, separate damage");
            Expect(a.Car.Panels.Count==2&&b.Car.Panels.Count==1,"Retain a second impact during processing");
            GD.Print("TEST Same model, separate damage, consecutive impacts");
        },17);
        Step("",()=>{
            _race!.Player.Strike(RightRear,15,3);
            _track!.Update(.01,Options);
            LeaveRoad();
            Home();
            Expect(Owned.Panels.Count==3,"Leave during impact");
        },12);
        Step("13-Guide",()=>{_chapter=Array.FindIndex(Chapters,c=>c.Name=="After a crash");OpenSettings(true);});
        KeyShot(Key.Escape);
    }

    void DamageGallery()
    {
        foreach(var (id,zone,damage) in new (string,ImpactZone,double)[]{
            ("f100",RightFront,.98),("f100",RightDoor,.92),("f100",LeftRear,.98),
            ("deuce",Front,1),("pickup",RightFront,.95),("belair",Front,.9),
            ("corvette",LeftFront,1),("charger",Rear,1),("comet",LeftDoor,.55),
            ("gto",RightFront,.88),("elcamino",RightRear,.83),("delivery",Rear,.9)}) {
            Step(id+"-"+zone,()=>{
                var car=Car.Create(Catalogue.Models[id]);
                car.RoadDirt=0;
                _game.Cars.Add(car);
                _game.ActiveId=car.Id;
                car.Panels.Strike(zone,damage);
                BodyRepairs();
                Expect(_garage!.Auto.ScarredSurfaces>0,"Inspect "+id);
            },19);
            if(id is "f100" or "charger" or "comet")KeyShot(Key.Space,id+"-"+zone+"-Preview",15);
        }
    }

    void CheckBodyModel(Model model)
    {
        var car=Car.Create(model);
        CarModel copy=null!,comparison=null!;
        Mesh[] stock=[],original=[];
        MeshInstance3D[] meshes=[];
        double main=0,maxStep=0,prep=0;
        Step("",()=>{
            comparison=new CarModel(_garage!.Root,car.Preview(),false);
            comparison.Root.Visible=false;
            original=Shop.Walk(comparison.Body).OfType<MeshInstance3D>().Select(m=>m.Mesh).ToArray();
            copy=new CarModel(_garage!.Root,car,false);
            copy.Root.Visible=false;
            meshes=Shop.Walk(copy.Body).OfType<MeshInstance3D>().ToArray();
            stock=meshes.Select(m=>m.Mesh).ToArray();
            long stage=Stopwatch.GetTimestamp();
            copy.PrepareImpacts();
            prep=Stopwatch.GetElapsedTime(stage).TotalMilliseconds;
            copy.Pose(1,.5f,.9f,.3f);
        },2);
        foreach(var zone in BodyDamage.Zones) {
            bool start=true;
            Until(model.Id+" "+zone,()=>{
                if(start) {
                    car.Panels.Straighten(null);
                    car.Panels.Strike(zone,.95);
                    start=false;
                }
                long begin=Stopwatch.GetTimestamp();
                copy.ShowDamage(car.Panels,racing:true);
                double ms=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;
                main+=ms;maxStep=Math.Max(maxStep,ms);
                if(copy.Shaping)return false;
                Expect(copy.DeformedMeshes>0&&copy.ScarredSurfaces>0,model.Id+" "+zone+" missing body damage");
                Expect(copy.Door==.5f&&copy.Hood==1&&copy.Passenger==.3f&&copy.Trunk==.9f,"Preserve moving panels");
                foreach(var m in meshes)
                    Expect(m.Mesh.GetAabb().IsFinite()&&m.Mesh.GetAabb().Size.Length()<10,model.Id+" mesh bounds");
                return true;
            });
        }
        Step("",()=>{
            Expect(original.SequenceEqual(Shop.Walk(comparison.Body).OfType<MeshInstance3D>().Select(m=>m.Mesh)),"Separate cars");
            car.Panels.Straighten(null);
            copy.ShowDamage(car.Panels);
            Expect(stock.SequenceEqual(meshes.Select(m=>m.Mesh)),model.Id+" restore original surfaces");
            GD.Print($"TEST {model.Id} 8 panels, main {main/8:F2} max {maxStep:F2} prep {prep:F1} ms");
            copy.ReleaseImpacts();
            comparison.Root.Free();
            copy.Root.Free();
        },1);
    }
}
