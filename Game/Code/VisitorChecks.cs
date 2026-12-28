using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    void WindowChecks()
    {
        _game.Opened=true;
        _game.Buy(_game.Ads[0]);
        if(_args.Contains("--after-dark"))_game.SkipTo(Career.Dark);
        Home();
        Step("",Orbit,5);
        if(_args.Contains("--film")) {
            // Screenshots stall the real-time mixer. Synthesize the same
            // engine frames at exactly 30 fps for the comparison reel.
            const int frames=495, samples=FiringOrder.SampleRate/30*2;
            var audio=new byte[frames*samples*2];
            var block=new float[samples];
            FiringOrder? voice=null;
            Dyno? previous=null;
            for(int i=0;i<frames;i++) {
                int frame=i;
                Step($"Frame-{i:000}",()=> {
                    var lot=_lot!;
                    var setup=lot.Setup!;
                    if(previous!=setup) {
                        voice?.Dispose();
                        voice=new FiringOrder(EngineProfile.From(setup));
                        previous=setup;
                    }
                    var state=EngineFrame.Rev(setup,lot.Rpm,lot.Gas,lot.Inspecting?EngineMic.EngineBay:EngineMic.Outside);
                    voice!.Render(state,block);
                    var pcm=System.Runtime.InteropServices.MemoryMarshal.Cast<byte,short>(audio.AsSpan());
                    double gain=lot.Gone?0:Math.Pow(10,lot.EngineVolumeDb/20);
                    for(int j=0;j<samples;j++)
                        pcm[frame*samples+j]=(short)(Math.Clamp(block[j]*gain,-1,1)*32767);
                    if(frame==102)Press(Key.I);
                    if(frame==132)Press(Key.W);
                    if(frame==165)Press(Key.Key2);
                    if(frame==211)Press(Key.Escape);
                    if(frame==243)Press(Key.N);
                },1);
            }
            Step("",()=>{
                voice?.Dispose();
                using var wav=FlybyAudio.Stream(audio);
                Expect(wav.SaveToWav(System.IO.Path.Combine(_folder,"Engine.wav"))==Error.Ok,"Window audio");
                Expect(_rival==4&&_lot!.Parked,"Film ends on Denny");
            });
            return;
        }
        if(_args.Contains("--all")) {
            var models=Catalogue.Models.Values.ToArray();
            int lastRev=-7,revs=0;
            for(int i=0;i<models.Length;i++) {
                int arrival=i;
                var own=Car.Create(models[i]);
                var other=Car.Create(models[(i+7)%models.Length]);
                int id=i%13;
                Step($"Window-{i:00}",()=>{
                    _game.Cars[0]=own;_game.ActiveId=own.Id;
                    _game.Driver(id).Car=other;
                    Approach(id);
                    _lot!.Update(2.21);
                    bool blip=_lot.Gas>.1;
                    _lot.Update(.21);
                    Expect(_lot.Parked&&_lot.Featured==other,"Parked "+other.ModelId);
                    double idle=_lot.Setup!.Idle;
                    if(blip) {
                        Expect(arrival-lastRev>=7&&_lot.Rpm>idle+800,"Occasional arrival rev");
                        lastRev=arrival;
                        revs++;
                        GD.Print($"TEST Arrival {arrival+1} / {other.ModelId} revs to {_lot.Rpm:F0} rpm");
                    } else Expect(_lot.Rpm==idle,"Quiet arrival at idle");
                    _lot.Update(1.3);
                    Expect(_lot.Gas==0&&_lot.Rpm==idle,"Arrival rev settles");
                    GD.Print($"TEST {own.ModelId} at the window / {other.ModelId} under the hood");
                },6);
                Step($"Hood-{i:00}",()=>{
                    InspectRival();
                    _lot!.Update(.6);
                    Expect(_lot.Hood==1&&_lot.Setup?.Car==other&&_lot.Rpm==_lot.Setup.Idle,"Inspect "+other.ModelId);
                },5);
                Step("",()=>{
                    _lot!.Rev();
                    _lot.Update(.48);
                    var setup=_lot.Setup!;
                    Expect(Math.Abs(_lot.Rpm-.88*setup.Redline)<1&&_lot.Gas>.85&&_lot.EngineVolumeDb==-2,
                        "Requested rev follows the engine's redline and raises the sound level for "+other.ModelId);
                    _lot.Update(1.50);
                    Expect(_lot.Rpm==setup.Idle&&_lot.Gas==0&&_lot.EngineVolumeDb==-9,"Back to normal idle for "+other.ModelId);
                    ResumeOffer();
                    _lot!.Update(.48);
                    Expect(_lot.Rpm==_lot.Setup!.Idle,"No rev on returning to a parked rival");
                },1);
            }
            Step("",()=>{
                GD.Print($"TEST {revs} spontaneous revs in {models.Length} arrivals");
                Expect(revs>=models.Length/13&&revs<=(models.Length+6)/7,"Spaced arrival revs");
            });
            return;
        }
        Step("Offer",()=>_lot!.Update(2.5));
        int cash=0,minutes=0,visits=0;
        double wear=0;
        Entry? offer=null;
        Step("",()=>{
            cash=_game.Cash;minutes=_game.Minutes;visits=_game.OrbitVisits;
            wear=_game.Driver(0).Car.Fitted.Values.Sum(p=>p.Wear);
            offer=_terms;
            Expect(_foe.Failure==null&&_foe.Streaming,"Rival engine audio at the window");
        });
        Click("Pop the hood","Hood",21);
        Click("Ask for a rev","",1);
        Step("",()=>{
            _lot!.Update(.46);
            TickMeet();
            Expect(_lot.Rpm>=_lot.Setup!.Redline*.87&&_lot.Rpm<_lot.Setup.Redline&&
                Math.Abs(_foe.VolumeDb-(_volume-2))<.01,"Hear a strong rev under the hood");
            GD.Print($"TEST Requested rev {_lot.Rpm:F0} rpm / {_foe.VolumeDb-_volume:F1} dB");
            _lot.Update(.88);
            double falling=_lot.Rpm;
            _lot.Rev();
            _lot.Update(0);
            Expect(Math.Abs(_lot.Rpm-falling)<1,"Repeat rev picks up from the current speed");
            _lot.Update(.49);
            Expect(_lot.Rpm>falling,"Repeat rev climbs again");
            _lot.Update(1.75);
            TickMeet();
            Expect(_lot.Rpm==_lot.Setup.Idle&&Math.Abs(_foe.VolumeDb-(_volume-9))<.01,"Return to normal idle");
        });
        KeyShot(Key.Right,"Left");
        KeyShot(Key.Right,"Right");
        KeyShot(Key.I,"Returned");
        Step("",()=>Expect(_screen==Page.Orbit&&_terms==offer&&_lot!.Parked&&_lot.Hood==0,"Preserve offer after inspection"));
        KeyShot(Key.E);
        KeyShot(Key.I,"EntryHood",20);
        KeyShot(Key.W,"",1);
        Step("",()=>{
            _lot!.Update(.46);
            Expect(_lot.Rpm>=_lot.Setup!.Redline*.87&&_lot.Gas>.8,"Request the same rev before committing to the race");
        });
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Entry&&_event==offer,"Keep race entry after inspection"));
        KeyShot(Key.Escape);
        Click("Pass","Goodbye",3);
        Step("",()=>{
            Press(Key.I);Press(Key.E);Press(Key.N);
            Expect(_lot!.Passing&&_lot.Next==4&&_screen==Page.Orbit&&_rival==0,"One pending driver");
            _lot.Update(2.3);
            Expect(_lot.Distance>1&&!_lot.Gone,"Outgoing car moves");
        },2);
        Step("Empty",()=>{_lot!.Update(.98);Expect(_lot.Gone&&!_lot.Ready,"Pause");},2);
        Step("",()=>_lot!.Update(1),2);
        Step("Arriving",()=>{Expect(_rival==4&&!_lot!.Parked,"Next arrival");_lot!.Update(.54);},2);
        Step("Next",()=>_lot!.Update(2));
        KeyShot(Key.L,"Lineup");
        int guest=new DriveIn(_game).Lineup().First(DriveIn.IsGuest);
        Click(_game.Driver(guest).Name);
        KeyShot(Key.Space);
        Step("Guest",()=>{Expect(_rival==guest,"Skip to guest");_lot!.Update(2.1);});
        KeyShot(Key.I,"GuestHood",21);
        KeyShot(Key.Escape);
        KeyShot(Key.N);
        KeyShot(Key.G,"Garage",16);
        Step("",()=>{
            Expect(_screen==Page.Garage&&_lot==null,"Exit during departure");
            Expect(_game.Cash==cash&&_game.Minutes==minutes&&_game.OrbitVisits==visits&&_game.Races==0&&
                _game.Driver(0).Car.Fitted.Values.Sum(p=>p.Wear)==wear,"No race, cost, wear, time or visit charge");
            Expect(_foe.Failure==null&&!_foe.Streaming,"Rival engine stops in the garage");
        });
    }

    // Use 30 fixed frames per second for the optional continuous film strip.
    void VisitorChecks()
    {
        _game.Opened=true;_game.Buy(_game.Ads[0]);Home();
        bool film=_args.Contains("--film");
        if(_args.Contains("--after-dark"))_game.SkipTo(Career.Dark);
        if(!film)Step("",CheckFootprints,2);
        Step("",Orbit,2);
        var lineup=_args.Contains("--all")?Enumerable.Range(0,_game.Rivals.Count):new[]{0,1,4,12};
        int last=lineup.Last();
        foreach(int id in lineup) {
            if(id!=0)Step("",()=>Approach(id),1);
            if(!film&&id is not (0 or 1 or 4 or 12)) {
                Step($"{id}-068",wait:69);
                Step($"{id}-112",wait:44);
                Step($"{id}-idle",()=>_lot!.Update(6),6);
                continue;
            }
            for(int frame=0;frame<(film?126:162);frame++) {
                bool still=frame is 3 or 10 or 17 or 24 or 31 or 39 or 46 or 52 or 59 or 68 or 76 or 86 or 112 or 143;
                bool reply=frame==129;
                if(film||still||reply)Step($"{id}-{frame:000}",reply?()=>_lot!.Reply(id%2==0):null,1);
                else Step("",wait:1);
            }
        }
        KeyShot(Key.I);KeyShot(Key.Escape,"Return",7);
        Step("",()=>Expect(_screen==Page.Orbit&&_rival==last,"Return to the same rival"));
    }

    void CheckFootprints()
    {
        float drift=0,error=0,jump=0;
        int poses=0;
        var low=new List<string>();
        for(int id=0;id<_game.Rivals.Count;id++) {
            var actor=new VisitorMotion(this,id,Colors.White);
            var rig=Walk(actor.Root).OfType<Skeleton3D>().Single();
            var joints=Enumerable.Range(0,rig.GetBoneCount()).ToArray();
            var previous=new Vector3[joints.Length];
            var plant=new Vector3[2];
            int[] feet=[rig.FindBone("FootL"),rig.FindBone("FootR")];
            int[] hands=[rig.FindBone("HandL"),rig.FindBone("HandR")];
            int hip=rig.FindBone("Hips");
            float highest=0;
            // Include the complete shift in stance while waiting for an answer.
            for(int frame=0;frame<=2580;frame++) {
                double step=frame/60.0;
                if(frame==526)actor.Reply(step*actor.StepTime,id%2==0);
                if(frame==1340)actor.Reply(step*actor.StepTime,id%2!=0);
                actor.Pose(Vector3.Zero,0,step*actor.StepTime);
                foreach(int bone in joints) {
                    var transform=rig.GetBoneGlobalPose(bone);
                    Expect(transform.IsFinite(),"Non-finite joint pose");
                    var point=rig.ToGlobal(transform.Origin);
                    int parent=rig.GetBoneParent(bone);
                    if(parent>=0) {
                        float length=transform.Origin.DistanceTo(rig.GetBoneGlobalPose(parent).Origin);
                        float rest=rig.GetBoneGlobalRest(bone).Origin.DistanceTo(rig.GetBoneGlobalRest(parent).Origin);
                        error=Math.Max(error,Math.Abs(length-rest));
                    }
                    if(frame>0)jump=Math.Max(jump,point.DistanceTo(previous[bone]));
                    previous[bone]=point;
                }
                for(int j=0;j<2;j++) {
                    int age=(frame+60*j)%120;
                    if(age==13&&step<5)plant[j]=previous[feet[j]];
                    if(age is >=14 and <=43||step>4.25)
                        drift=Math.Max(drift,plant[j].DistanceTo(previous[feet[j]]));
                    if(step>=4&&step<5)highest=Math.Max(highest,previous[hands[j]].Y-previous[hip].Y);
                }
                if(frame is 0 or 60 or 120) {
                    int ahead=frame==60?1:0;
                    Expect(previous[feet[ahead]].Z>previous[feet[1-ahead]].Z+.3f&&
                        previous[hands[ahead]].Z<previous[hands[1-ahead]].Z-.15f,"Arm swing must oppose the leading foot");
                }
                poses++;
            }
            if(highest<=.12f)low.Add($"{_game.Rivals[id].Name} ({highest*100:F1} cm)");
            actor.Root.Free();
        }
        GD.Print($"TEST Visitors / {poses} poses / stance drift {drift*1000:F3} mm / bone error {error*1000:F3} mm / largest joint step {jump*1000:F2} mm");
        Expect(low.Count==0,"Low offer gestures from "+string.Join(", ",low));
        Expect(drift<.001f&&error<.001f&&jump<.07f,"Planted foot, bone length or motion continuity");
    }
}
