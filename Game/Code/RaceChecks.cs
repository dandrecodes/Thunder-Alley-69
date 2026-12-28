using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    void MirrorChecks()
    {
        string id=_args.SkipWhile(a=>a!="--ride").Skip(1).FirstOrDefault()??"210";
        _game.Opened=true;_game.Buy(_game.Ads[0]);
        var ride=Car.Create(Catalogue.Models[id]);
        _game.Cars.Add(ride);_game.ActiveId=ride.Id;
        Options.Quality=2;
        Options.Cockpit=true;
        ApplyOptions();
        Step("Mirror-"+id+"-Stage",()=>{
            _event=_game.Enter(1,route:Route.Harbor);
            _event.Light=_args.Contains("--day")?Light.Day:Light.Night;
            StartRun();
        },26);
        double first=0;
        foreach(int sign in new[]{-1,1}) {
            var tag="Mirror-"+id+(sign<0?"-Left":"-Right");
            Step(tag,()=>{
                _race!.Player.Position=188;
                _race.Player.Side=0;
                _race.Other!.Position=174;
                _race.Other.Side=sign*2.25;
            },17);
            Step("",()=>{
                Expect(_track!.Cabin&&_track.Mirror!.Active,"Mirror inactive");
                using var image=_track.Mirror!.ReadImage();
                Expect(image.SavePng(System.IO.Path.Combine(_folder,tag+"-Glass.png"))==Error.Ok,"Mirror image");
                // The camera faces aft. The shader flips U for the driver.
                var car=_track.Other!.GlobalPosition+Godot.Vector3.Up*.91f;
                double lane=_track.Mirror.DriverX(car);
                GD.Print($"TEST Mirror {id} / car side {sign} / virtual x {lane:F3}");
                if(sign<0)first=lane;
                else Expect(first<.5&&lane>.5,"The mirror reversed the two lanes");
            },1);
        }
        KeyShot(Key.C);
        Step("",()=>Expect(!_track!.Cabin&&!_track.Mirror!.Active,"Rear camera still rendering in chase view"));
        Step("",()=>{LeaveRoad();SetPage(Page.Book);});
    }
    void CheckRoads()
    {
        string id=_args.SkipWhile(a=>a!="--ride").Skip(1).FirstOrDefault()??"210";
        _game.Opened=true;
        _game.Buy(_game.Ads[0]);
        if(id!="210") {
            Car car=Car.Create(Catalogue.Models[id]);
            _game.Cars.Add(car);_game.ActiveId=car.Id;
        }
        if(_args.Contains("--metric"))Options.Metric=true;
        if(_args.Contains("--low"))Options.Quality=0;
        if(_args.Contains("--ultra"))Options.Quality=2;
        ApplyOptions();
        var routes=Course.All.Where(c=>_args.Contains(c.Route.ToString().ToLowerInvariant())).ToArray();
        if(routes.Length==0)routes=Course.All;
        var light=_args.Contains("--gold")?Light.Sunset:_args.Contains("--day")?Light.Day:Light.Night;
        foreach(var c in routes) {
            string prefix=c.Route+"-"+light+"-"+id;
            Step(prefix+"-1",()=>{
                _event=_game.Enter(1,route:c.Route);
                _event.Light=light;
                Options.Cockpit=false;
                StartRun();
            },29);
            Step(prefix+"-2",()=>{
                CheckPose();
                if(c.Drag)CheckStripClearance(_track!.World);
                bool wet=Options.Weather==2 || (Options.Weather==0 && light==Light.Night && c.Route is Route.Bluff or Route.Foundry);
                Expect(_track!.World.Air.Wet==wet,"Weather did not match the route and settings");
                Press(Key.C);_race!.Stage();
                AdvanceTo(2.31);
            });
            Step(prefix+"-3",()=>{Press(Key.C);AdvanceTo(3.62);});
            Step(prefix+"-4",()=>AdvanceTo(7.79));
            Step(prefix+"-5",()=>AdvanceTo(12.8));
            if(_args.Contains("--headlights")) {
                // Hold the road position for the driver's view and an approaching observer.
                Camera3D? observer=null;
                Step(prefix+"-beam",()=>{
                    var beams=_track!.Player.Model.Beams;
                    Expect(beams.Count==(light==Light.Day?0:2),"Headlight count for time of day");
                    Expect(beams.All(b=>b.ShadowEnabled && b.LightProjector!=null),"Missing low-beam pattern");
                    Press(Key.C);
                },20);
                Step(prefix+"-front",()=>{
                    var view=_track!;
                    var car=view.Player;
                    observer=view.World.Root.Add(new Camera3D { Current=true,Fov=36 });
                    observer.GlobalPosition=car.ToGlobal(V(-2.3,1.25,-9));
                    observer.LookAt(car.ToGlobal(V(0,.7,-1.5)),Up);
                },20);
                Step(prefix+"-pattern",()=>{
                    var car=_track!.Player;
                    observer!.GlobalPosition=car.ToGlobal(V(0,7,5));
                    observer.LookAt(car.ToGlobal(V(0,0,-10)),Up);
                    observer.Fov=58;
                },20);
                Step("",()=>{
                    observer!.Free();
                    _track!.Camera.Current=true;
                    Press(Key.C);
                },4);
            }
            if(_args.Contains("--glass")) {
                Camera3D? observer=null;
                Step(prefix+"-driver",()=>Press(Key.C),18);
                Step(prefix+"-windshield",()=>{
                    Expect(_track!.Cabin,"Windshield view");
                    Press(Key.C);
                    var car=_track.Player;
                    observer=_track.World.Root.Add(new Camera3D { Current=true,Fov=31 });
                    observer.GlobalPosition=car.ToGlobal(V(-1.28,1.81,-3.32));
                    observer.LookAt(car.ToGlobal(V(0,car.Model.Driver.Y,-.54)),Up);
                },18);
                Step(prefix+"-side",()=>{
                    var car=_track!.Player;
                    Expect(!_track.Cabin,"Exterior glass after leaving the cockpit");
                    observer!.GlobalPosition=car.ToGlobal(V(-3.15,1.51,.94));
                    observer.LookAt(car.ToGlobal(V(-.4,car.Model.Driver.Y,.15)),Up);
                },18);
                Step("",()=>{
                    observer!.Free();
                    _track!.Camera.Current=true;
                },4);
            }
            if(_args.Contains("--rear-lights")) {
                // Compare the same asphalt and viewing angle with the brake on and off.
                double previousBrake=0;
                Step(prefix+"-running",()=>{
                    previousBrake=_race!.Player.Braking;
                    _race.Player.Braking=0;
                },14);
                Step(prefix+"-braking",()=>_race!.Player.Braking=1,14);
                Step("",()=>_race!.Player.Braking=previousBrake);
            }
            if(c.Drag && _args.Contains("--strip")) {
                foreach(int station in new[]{202,270,302,385,433,556}) {
                    Step(prefix+"-m"+station,()=>{
                        _race!.Player.Position=station;
                        _race.Other!.Position=station+7;
                        _track!.Update(0,Options);
                    },14);
                }
            }
            if(c.Drag && _args.Contains("--gauges")) {
                // Freeze the isolated review race at the shift point and redline.
                Step(prefix+"-shift",()=>{
                    var car=_race!.Player;
                    Expect(!_track!.Cabin && car.Started,"Chase gauges after launch");
                    car.Rpm=car.BestShift;
                    car.Gear=1;
                    car.Speed=35/2.2369363;
                    car.Message("Shift up");
                });
                Step(prefix+"-metric",()=>{
                    var car=_race!.Player;
                    Options.Metric=true;
                    car.Speed=100/3.6;
                    car.Gear=car.Setup.Gears.Length;
                    car.Rpm=car.Setup.Redline;
                    car.CueLeft=0;
                    car.Water=110;
                    Expect(Math.Abs(Speed(car.Mph)-100)<.001,"Metric speed");
                });
                Step("",()=>Options.Metric=_args.Contains("--metric"));
            }
            if(!c.Drag) {
                Step(prefix+"-6",()=>AdvanceTo(22.69));
                Step(prefix+"-7",()=>{Press(Key.C);AdvanceTo(35.673);});
                Step(prefix+"-8",()=>{Press(Key.C);AdvanceTo(46.137);});
            }
            Step("",()=>{
                CheckPose();
                GD.Print($"TEST {c.Route} in {light} / audio {_engine.Streaming} {_foe.Streaming} / {GetTree().GetNodeCount()} nodes");
                LeaveRoad();SetPage(Page.Book);
            },1);
        }
    }
    void CheckStripClearance(Roadway world)
    {
        // Check the actual batches, including distant skyline geometry. A single
        // mesh can contain structures on both sides, so inspect triangles.
        var width=(float)world.Road.Width;
        var corridor=new Aabb(V(-width,.035,-672),V(2*width,4.8,684));
        int triangles=0;
        void Check(Mesh mesh,Transform3D pose) {
            if(!corridor.Intersects(pose*mesh.GetAabb()))return;
            var vertices=mesh.GetFaces();
            for(int i=0;i<vertices.Length;i+=3) {
                var p=pose*vertices[i];
                var bounds=new Aabb(p,Vector3.Zero).Expand(pose*vertices[i+1]).Expand(pose*vertices[i+2]);
                triangles++;
                if(corridor.Intersects(bounds))
                    throw new InvalidDataException($"Track obstructed at {bounds}");
            }
        }
        void Scan(Node n) {
            if(n is RaceVehicle || n.Name=="Starting lights")return;
            if(n is MeshInstance3D m && m.Mesh!=null)Check(m.Mesh,m.GlobalTransform);
            if(n is MultiMeshInstance3D batch && batch.Multimesh is {} set) {
                // The rain shader scatters these camera-centred quads in the vertex stage.
                if(set.Mesh is QuadMesh { Material: ShaderMaterial rain } &&
                    rain.Shader?.ResourcePath=="res://Assets/Materials/Rain.gdshader")return;
                for(int i=0;i<set.InstanceCount;i++)Check(set.Mesh,batch.GlobalTransform*set.GetInstanceTransform(i));
            }
            foreach(var child in n.GetChildren())Scan(child);
        }
        Scan(world.Root);
        Expect(triangles>0,"No drag strip geometry checked");
        GD.Print($"CLEARANCE Harbor / {width*2} m wide through 672 m / {triangles} triangles in overlapping batches");
    }
    void CheckPose()
    {
        var view=_track!;var drive=_race!.Player;
        float gap=view.World.At(drive.Position+view.Player.Coast,drive.Side).DistanceTo(view.Player.GlobalPosition);
        GD.Print($"TEST {view.World.Road.Route} / distance {drive.Position:F1} at {drive.Mph:F1} mph / pose error {gap:F3} / driver {view.Player.Model.Driver}");
        Expect(gap<.071,"Body diverged from simulation");
        Expect(_engine.Failure==null&&_foe.Failure==null,"Engine startup");
    }
    void AdvanceTo(double clock)
    {
        Expect(_screen==Page.Run&&_race!=null,"Missing race");
        var race=_race!;
        if(!race.IsStaged)race.Stage();
        while(race.Clock<clock&&!race.PlayerDone)
            race.Tick(new(1),ShiftMode.Assisted,false,false,!race.Event.Course.Drag);
        _track!.Update(0,Options);
    }
    partial void RunChecks()
    {
        int day=0,cash=0;
        double miles=0;
        Step("31-Strip",()=>{
            day=_game.Day;cash=_game.Cash;miles=Owned.Odometer;
            Press(Key.Enter);
        },36);
        Step("32-Cockpit",()=>{CheckPose();Press(Key.C);AdvanceTo(2.169);},21);
        Step("33-Green",()=>{
            Expect(_engine.Streaming&&_foe.Streaming&&_track!.Cabin,"Cockpit and both engines");
            AdvanceTo(3.681);
        });
        KeyShot(Key.Escape,"34-Pause");
        Step("",()=>Expect(_screen==Page.Pause,"Pause"));
        KeyShot(Key.Escape);
        KeyShot(Key.C);
        Step("35-Harbor",()=>AdvanceTo(12.78),12);
        Step("36-Finish",()=>{CheckPose(); AdvanceTo(59);},5);
        Step("37-Slips",()=>{
            if(_screen==Page.Run)EndRun();
        },12);
        Step("",()=>{
            Expect(_lastSlip!=null&&_game.Slips.Count==1,"Time saved");
            Expect(_game.Day==day&&_game.Cash==cash+_lastSlip!.Change&&Owned.Odometer>miles+.249,"Payout or wear");
            Expect(_store.Load()?.Slips.Count==1,"Slip lost on disk");
            Expect(_lastSlip!.Change==(_lastSlip.Won?98:-25),"Negotiated stakes settled");
            GD.Print("TEST Quarter ",_lastSlip!.ET," at ",_lastSlip.MPH," / opponent ",_lastSlip.TheirTime," / ",_lastSlip.Result);
        });
        KeyShot(Key.C,"38-Setup");
        KeyShot(Key.L,"39-Book");
        KeyShot(Key.Escape);
        KeyShot(Key.E,"40-Rematch",18);
        Step("",()=>Expect(_screen==Page.Orbit&&_rival==0&&(!_lastSlip!.Won||!_terms.Ladder),"Rematch"));
        KeyShot(Key.G,"41-Return",16);
        KeyShot(Key.V,"Room-Record",16);
        Step("",()=>Expect(_garage!.BestTime==_lastSlip!.ET.ToString("0.000"),"Time on workbench does not match the quarter-mile slip"));
        KeyShot(Key.Key2);
        Step("",()=>Expect(_screen==Page.Book&&_game.Slips[_bookIndex]==_lastSlip,"No record at workbench"));
        KeyShot(Key.Escape);
        PointerClick("Cars","42-Keys");
        Step("",()=>Expect(_screen==Page.Fleet,"Press/release lost across a redraw"));
        KeyShot(Key.Escape);
    }
    void PointerClick(string id,string photo)
    {
        Vector2 point=default;
        Step("",()=>{
            var target=_buttons.FirstOrDefault(x=>x.Label==id);
            Expect(target.Action!=null,"Control not found. "+id);
            point=target.Bounds.GetCenter();
            _Input(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=true,Position=point});
        },4);
        Step(photo,()=>{
            _Input(new InputEventMouseButton{ButtonIndex=MouseButton.Left,Pressed=false,Position=point});
        },7);
    }
}
