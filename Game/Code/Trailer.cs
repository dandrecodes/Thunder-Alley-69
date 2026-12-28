#if TOOLS
using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

// Offline camera cues for Godot Movie Maker. The tour always uses its own
// test career and disables the radio. Frame marks are the edit's source of truth.
public partial class Main
{
    const int FilmRate=60;
    void FilmReel()
    {
        int index=Array.IndexOf(_args,"--reel")+1;
        if(index>=_args.Length)throw new ArgumentException("Supply a reel name after --reel.");
        string take=_args[index];
        _tutorials=false;
        _scriptedRun=true;
        _game.Opened=true;
        Options.Quality=2;
        Options.AdaptiveResolution=false;
        Options.TravelCinematics=false;
        Options.Weather=_args.Contains("--rain")?2:1;
        Options.Hints=false;
        Options.Volume=68;
        ApplyOptions();
        _toast="";
        Step("",wait:18);
        switch(take) {
            case "sun": FilmRun(Route.Harbor,"camaro","mustang",Light.Sunset,true);break;
            case "boulevard": FilmRun(Route.Boulevard,"mustang","camaro",Light.Night);break;
            case "foundry": FilmRun(Route.Foundry,"corvette","charger",Light.Night);break;
            case "bluff": FilmRun(Route.Bluff,"camaro","mustang",Light.Sunset);break;
            case "canyon": FilmRun(Route.Canyon,"charger","gto",Light.Night);break;
            case "shop": FilmShop();break;
            case "line": FilmLine();break;
            case "passes": FilmPasses();break;
            case "alameda": FilmParts();break;
            case "paired": FilmRun(Route.Harbor,"charger","fairlane",Light.Night,true);break;
            case "starter": FilmStarter();break;
            case "showdown": FilmWager();FilmShowdown();break;
            default:throw new ArgumentException("Unknown reel "+take);
        }
        Step("",()=>GD.Print($"END {take} frame {Engine.GetProcessFrames()}"),4);
    }

    void Shot(string name,double seconds,Action<int,float> frame,bool hud=false)
    {
        int i=0,n=(int)Round(seconds*FilmRate);
        Until(name,()=>{
            if(i==0) {
                GD.Print($"SHOT {name} {Engine.GetProcessFrames()} {n}");
                FilmHud(hud);
            }
            frame(i,(float)i/(n-1));
            return ++i>=n;
        },n+1);
    }
    void FilmHud(bool on) {SelfModulate=on?Colors.White:Colors.Transparent;QueueRedraw();}
    static void Lens(Camera3D lens,Vector3 from,Vector3 to,float fov)
    {
        lens.Near=.05f;
        lens.GlobalPosition=from;
        lens.LookAt(to,Up);
        lens.Fov=fov;
    }
    static Car PictureCar(string id)
    {
        var car=Car.Create(Catalogue.Models[id]);
        car.Patina=.04;
        car.Finish=car.Roof=id switch {
            "charger"=>"d74112","mustang"=>"c91e1b",
            "camaro"=>"f3b526","corvette"=>"d91e1b","gto"=>"4c9aaf","fairlane"=>"1768a1",_=>car.Finish
        };
        return car;
    }

    void FilmShop()
    {
        Step("",Ledger,1);
        Shot("paper",3.3,(i,t)=>{
            if(i==95)Press(Key.Down);
            if(i==143)Press(Key.Up);
        },true);
        KeyShot(Key.E,"",19);
        Shot("seller",2.6,(i,t)=>{
            if(i==28)Press(Key.I);
            if(i==91)Press(Key.F);
        },true);
        KeyShot(Key.O,"",17);
        KeyShot(Key.E,"",23);
        Step("",()=>Expect(_screen==Page.Garage&&Owned.ModelId=="210","Buying the 210"));
        Shot("asfound",3.1,(i,t)=>{
            var g=_garage!;
            g.Yaw=.48f+t*.68f;g.Framing=1.01f;g.Elevation=.042f+t*.073f;
            g.Update(0,true);
        });
        Shot("hood",2.8,(i,t)=>{
            var g=_garage!;
            if(i==10){g.Hood=true;_sounds.Play(Cue.HoodLatchOpen);}
            Lens(g.Camera,V(2.34-t*1.36,1.02+t*1.25,-4.61+t*1.4),V(.02,.89,-1.32),35-t*7);
        });
        Step("",()=>{_slot=Slot.Carb;OpenJob(new WorkOrder(Owned,_slot,null));},20);
        Shot("wrench",5.55,(i,t)=>{
            if(i is 29 or 91 or 132 or 174 or 208 or 240 or 272)Bolt();
        },true);
        Step("",()=>{_job=null;Home();TuneUp();},19);
        Shot("tune",4,(i,t)=>{
            if(i==12)ReadSetting(1);
            if(i is 42 or 67 or 92 or 123)ChangeSetting(1);
            if(i is 66 or 168)_testRev=_time+.49;
        },true);
        Step("",()=>{Home();BodyShop();},18);
        Shot("repaint",4,(i,t)=>{
            var g=_garage!;
            g.Yaw=.88f+.4f*t;
            if(i is 48 or 81 or 114 or 147) {
                _trial.Finish=i switch {48=>"ddad2c",81=>"195a8a",114=>"141414",_=>"cf4218"};
                _respray=true;NewFinish();
            }
            if(i==184){_trial.Livery=1;NewFinish();}
        },true);
        Shot("fresh",3.5,(i,t)=>{
            var g=_garage!;
            g.Offset=0;g.Framing=1.05f;g.Elevation=.123f-.072f*t;g.Yaw=1.14f-.72f*t;
            g.Update(0,true);
        });
    }

    void FilmLine()
    {
        string[] models=["deuce","f100","belair","comet","mustang","camaro","corvette","charger"];
        foreach(string id in models) {
            Step("",()=>{
                var car=PictureCar(id);
                if(id is "mustang" or "camaro" or "charger")car.Livery=1;
                _game.Cars.Add(car);_game.ActiveId=car.Id;
                Home();FilmHud(false);
                _garage!.Yaw=.78f;_garage.Elevation=.051f;
            },20);
            Shot("car-"+id,2.4,(i,t)=>{
                var g=_garage!;
                g.Yaw=.78f-.38f*t;g.Elevation=.047f+.04f*t;g.Framing=1.025f;
                g.Update(0,true);
            });
        }
    }

    void FilmPasses()
    {
        Step("",()=>{SetPage(Page.Book);CloseShop();FilmHud(false);});
        void Pass(string label,string id,Backdrop set,FlybyAngle angle,Light light)
        {
            FlybyScene? view=null;
            Node3D? root=null;
            AudioStreamPlayer? sound=null;
            var shot=new FlybyShot(set,angle,light,light switch {Light.Sunset=>DayPeriod.Sunset,Light.Day=>DayPeriod.Morning,_=>DayPeriod.Night});
            Step("",()=>{
                root=Group(this,"Roadside");
                var car=PictureCar(id);
                var dyno=new Dyno(car);
                var move=PassMotion.For(dyno,shot);
                var task=FlybyAudio.Prepare(dyno,move,shot,Weather==2,default);
                view=new FlybyScene(root,car,shot,move,Options.Quality);
                sound=root.Add(new AudioStreamPlayer {Stream=FlybyAudio.Stream(task.GetAwaiter().GetResult()),VolumeDb=_volume});
            },20);
            Shot(label,shot.Duration,(i,t)=>{
                if(i==0)sound!.Play();
                view!.Frame((double)i/FilmRate,1d/FilmRate);
            });
            Step("",()=>root!.Free(),3);
        }
        if(Weather==2) {
            Pass("wet","mustang",Backdrop.Neon,FlybyAngle.Pan,Light.Night);
            Pass("port","charger",Backdrop.Port,FlybyAngle.Pan,Light.Night);
            Pass("storm","corvette",Backdrop.Neon,FlybyAngle.Low,Light.Night);
        } else {
            Pass("coast","camaro",Backdrop.Pacific,FlybyAngle.Pan,Light.Sunset);
            Pass("cliffs","corvette",Backdrop.Pacific,FlybyAngle.Wide,Light.Sunset);
            Pass("dusk","deuce",Backdrop.Service,FlybyAngle.Low,Light.Sunset);
            Pass("night","charger",Backdrop.Neon,FlybyAngle.Pan,Light.Night);
            Pass("hills","mustang",Backdrop.Canyon,FlybyAngle.Pan,Light.Night);
        }
    }

    void FilmParts()
    {
        _game.SkipTo(_args.Contains("--rain")?Career.Dark:Career.Sunset);
        var car=Car.Create(Catalogue.Models["comet"]);
        _game.Cars.Add(car);_game.ActiveId=car.Id;
        Step("",WalkYard,12);
        Shot("aisle",3.8,(i,t)=>{
            var yard=_yard!;
            Lens(yard.Camera,V(.71-1.45*t,1.07+.59*t,6.09-3.55*t),V(-.58+.84*t,1.87,-4.54),60-9*t);
        });
        Shot("stacks",2.8,(i,t)=>{
            var yard=_yard!;
            Lens(yard.Camera,V(-3.27-3.71*t,1.25+.25*t,5.75),V(-7.96,1.55,3.06),59);
        });
        Shot("approach",2.5,(i,t)=>{
            var yard=_yard!;
            Lens(yard.Camera,V(-.41,1.56,4.76-3.36*t),V(0,.31+1.92*t,-6.08),48);
        });
        Shot("pick",3.2,(i,t)=>{
            if(i==61)Press(Key.E);
        },true);
        Click("Pull part","",10);
        Shot("pull",4.7,(i,t)=>{
            if(i is 31 or 68 or 107 or 137 or 155 or 173 or 191 or 220)Press(Key.E);
        },true);
    }

    void FilmWager()
    {
        _game.Cars.Add(PictureCar("charger"));
        _game.Rivals[3].Car=PictureCar("fairlane");
        _game.Cars.Add(PictureCar("210"));
        _game.ActiveId=_game.Cars[0].Id;
        _game.SkipTo(Career.Dark);
        _game.Rivals[3].Meetings=2;
        Step("",()=>Approach(3),1);
        Until("Meet at the drive-in",()=>_lot!=null&&_screen==Page.Orbit);
        Shot("visitor",3.8,(i,t)=>{
            Lens(_lot!.Camera,V(-.38-1.69*t,1.04+.44*t,2.17),V(-1.48,1.21,-.69),49);
        });
        Shot("challenge",1.8,(i,t)=>{},true);
        KeyShot(Key.B,"",3);
        Shot("negotiate",3.4,(i,t)=>{
            if(i==29)Press(Key.Key2);
            if(i is 53 or 69 or 85 or 101)Press(Key.D);
            if(i==129)Press(Key.Key1);
            if(i==162)Press(Key.Escape);
        },true);
        KeyShot(Key.P,"",8);
        Shot("slips",3.8,(i,t)=>{
            Expect(_screen==Page.Entry&&_event.Pink,"Pink slip entry");
        },true);
    }

    void FilmStarter()
    {
        var car=PictureCar("charger");
        _game.Cars.Add(car);
        _game.ActiveId=car.Id;
        _game.Rivals[3].Car=PictureCar("fairlane");
        _event=new Entry {Opponent=3,Route=Route.Harbor,Kind=RaceKind.HeadsUp,Light=Light.Night};
        Step("",StartRun,4);
        Until("Staging",()=>_screen==Page.Run&&_track!=null);
        Step("",()=>FilmHud(false),24);
        Shot("hero",4.6,(i,t)=>{
            var p=_track!.Player;
            var cam=_track.Camera;
            Lens(cam,p.ToGlobal(V(-4.97+t*1.19,.69+t*.4,-6.39-t*.44)),p.ToGlobal(V(0,.7,-.31)),34);
            cam.GlobalRotate(Up,.217f);
        });
        Shot("close",2,(i,t)=>{
            var p=_track!.Player;
            Lens(_track.Camera,p.ToGlobal(V(-1.87+t*.91,.47,-3.64)),p.ToGlobal(V(-.1,.54,-2.21)),31);
        });
    }

    void FilmShowdown()
    {
        KeyShot(Key.Enter,"",9);
        Shot("title",1.95,(i,t)=>Expect(_dialog!=null,"Pink slip confirmation"),true);
        KeyShot(Key.Enter,"",3);
        Until("At Harbor",()=>_screen==Page.Run&&_race!=null&&_track!=null);
        Step("",()=>{FilmHud(false);Expect(_race!.Event.Pink,"Race for both cars");},25);
        Shot("pink",20.68,(i,t)=>{
            var race=_race!;
            var tr=_track!;
            var cam=tr.Camera;
            var p=tr.Player;
            var w=tr.World;
            if(i==0)race.Stage();
            double d=race.Player.Position+p.Coast;
            if(i%12==0||Abs(d-402.3)<2)GD.Print($"FINAL {i} {d:F2} m vs {race.Other!.Position+tr.Other!.Coast:F2} m");
            if(i<231)Lens(cam,w.At(5.86+i*.0025,.53-i*.0016,1.89),w.At(9.7,0,2.22),42);
            else if(i<303)Lens(cam,p.ToGlobal(V(-3.65,.55,-3.65+.022*(i-231))),p.ToGlobal(V(.25,.68,-.23)),40);
            else if(i==303)FilmHud(true);
            else if(i>=444&&i<540) {
                if(i==444)FilmHud(false);
                Lens(cam,p.ToGlobal(V(4.25,6.4,8.03)),p.ToGlobal(V(4.25,.53,-1.1)),45);
            } else if(i==540) {Options.Cockpit=true;FilmHud(true);}
            else if(i==684)Options.Cockpit=false;
            else if(i>=828) {
                if(i==828)FilmHud(false);
                if(d<279)Lens(cam,p.ToGlobal(V(4.25,1.12,-11.8)),p.ToGlobal(V(4.25,.67,.03)),39);
                else if(d<341)Lens(cam,w.At(d-9.8,-1.55,4.66),w.At(d+.26,0,.33),40);
                else Lens(cam,w.At(407.2,-8.82,1.36),w.At(401.7,-.44,.65),51);
            }
            _crossed=0;
            for(int j=0;j<2;j++) {
                tr.RollOut(Race.Step);
                race.Tick(new(1),ShiftMode.Assisted,false,false,true);
            }
        });
        Step("",()=>{
            Expect(_race!.Over,"Both cars at the finish");
            GD.Print($"RESULT TIME {_race.Player.TotalTime:F4} vs {_race.Other!.TotalTime:F4}");
            EndRun();FilmHud(true);
        },18);
        Shot("ticket",1.8,(i,t)=>{},true);
    }

    void FilmRun(Route route,string player,string other,Light light,bool strip=false)
    {
        var car=PictureCar(player);
        _game.Cars.Add(car);
        _game.ActiveId=car.Id;
        var rival=_game.Rivals[3];
        rival.Car=PictureCar(other);
        _event=new Entry {Opponent=3,Route=route,Kind=strip?RaceKind.Burnout:RaceKind.Street,Light=light};
        Step("",StartRun,4);
        Until("On track",()=>_screen==Page.Run&&_track!=null);
        Step("",()=>{FilmHud(false);GD.Print($"RACE {route} {_event.Light}");},28);
        void Roll(int ticks)
        {
            var race=_race!;
            for(int j=0;j<ticks&&!race.PlayerDone;j++) {
                _track!.RollOut(Race.Step);
                race.Tick(new(1),ShiftMode.Assisted,false,false,autopilot:true);
            }
        }
        void Rail(Vector3 offset,Vector3 target,float fov)
        {
            var rig=_track!.Player;
            Lens(_track.Camera,rig.ToGlobal(offset),rig.ToGlobal(target),fov);
        }
        void Change(bool cockpit,bool hud)
        {
            Options.Cockpit=cockpit;
            FilmHud(hud);
        }
        if(strip) {
            Shot("burnout",6.4,(i,t)=>{
                if(i==0)_race!.Stage();
                Roll(2);
                if(i<84)Rail(V(-4.65,.6,-5.3+i*.013),V(0,.7,-.31),34);
                else if(i<182)Rail(V(-2.8,.45,1.8+.017*(i-84)),V(0,.64,.82),39);
                else if(i<290)Rail(V(-4.66,1.25,-4.4),V(0,.78,0),33);
                else Rail(V(.65,1.22,6.42),V(1.38,.92,-.4),41);
            });
            Shot("tree",3.5,(i,t)=>{
                Roll(2);
                if(i<105)Rail(V(-3.62,.51,-4.61+t*1.65),V(0,.59,-.48),32);
                else if(i==105)FilmHud(true);
            });
            Shot("launch",12,(i,t)=>{
                Roll(2);
                if(i%60==0)GD.Print($"DRAG {i} {_race!.Timer:F2} {_race.Player.Mph:F1} mph vs {_race.Other!.Mph:F1} mph");
                if(i==138)Change(false,false);
                if(i>=138&&i<266)Rail(V(4.25,1.03,-11.22),V(4.25,.62,.08),42);
                if(i==266)Change(true,true);
                if(i==448)Change(false,false);
                if(i>=449&&i<567)Rail(V(-3.92,.57,3.91),V(0,.72,.17),40);
                if(i==567)Change(false,true);
            },true);
        } else {
            Step("",()=>{_race!.Stage();Roll(420+(_args.Contains("--rolling")?1440:0));},4);
            Shot("race",17,(i,t)=>{
                Roll(2);
                if(i%60==0)GD.Print($"DRIVE {i} {_race!.Timer:F2} {_race.Player.Mph:F1} mph {_race.Player.Position:F1} m, gap {_race.Player.Position-_race.Other!.Position:F1} m");
                if(i==152)Change(false,true);
                if(i==397)Change(true,true);
                if(i==697)Change(false,false);
                if(i<152)Rail(V(1.22+3.6*t,.64+t*4,-6.54),V(1.08,.61,0),39);
                else if(i>697&&i<862)Rail(V(1.19,.39,5.4),V(.2,.54,-1),36);
                else if(i==862)Change(false,true);
            });
        }
    }
}
#endif
