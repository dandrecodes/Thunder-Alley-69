using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// Rows face each other across the aisle. X points across the yard and Z
// points toward the gate. All six hoods use the garage's service anchors.
internal sealed class WreckingYard
{
    public readonly Node3D Root;
    public readonly Camera3D Camera;
    public readonly List<CarModel> Donors=[];
    readonly List<YardObstacle> _solid=[];
    public readonly List<YardBay> Bays=[];
    readonly YardScenery _scene;
    readonly OmniLight3D _workLight;
    Node3D _light=null!;
    Conditions _air=null!;
    DayPeriod _period;
    public bool Raining=>_air.Wet;
    public AlamedaNeon Neon=>_scene.Neon;
    public const float Spacing=4.32f;
    public static float Lane(int index)=>Spacing*(1-index%SalvageLot.RowSize);
    public static int Side(int index)=>index<SalvageLot.RowSize?-1:1;
    public Vector2 Feet {get;private set;}=new(-.16f,6.29f);
    public float Yaw {get;private set;}=.53f;
    public float Pitch {get;private set;}=-.126f;
    public int Selected {get;private set;}=-1;
    public int Facing {get;private set;}=-1;
    public bool AtCounter {get;private set;}
    public CarModel Auto=>Donors[Selected];
    public bool Walking=>Selected<0;
    public bool Inspecting=>!Walking && !_closing && _blend==1;

    bool _closing;
    float _blend,_stride,_bob;
    public int Steps {get;private set;}
    Vector2 _velocity;
    Transform3D _from,_engineView;
    Node3D? _tray;
    float _engineFov;
    const float WalkFov=64;

    public WreckingYard(Node parent,Career c)
    {
        Root=Group(parent,"Alameda Auto Wrecking");
        Camera=Root.Add(new Camera3D{Name="On foot",Fov=WalkFov,Near=.026f,Far=260,Current=true});
        var stock=c.VisitYard();
        for(int i=0;i<stock.Cars.Count;i++) {
            var car=stock.Cars[i];
            var auto=new CarModel(Root,car,shine:false,wreck:true);
            var bay=YardBay.Place(i,car.Model);
            Bays.Add(bay);
            auto.Root.Position=V(bay.Center.X,0,bay.Center.Y);
            auto.Root.Rotation=V(0,bay.Yaw,0);
            auto.StripBody(i);
            if(!car.Fitted.ContainsKey(Slot.Wheels))YardScenery.Cribbing(auto);
            Donors.Add(auto);
            _solid.Add(new(bay.Center,new(bay.Width/2+.06f,bay.Length/2+.065f),bay.Yaw));
        }
        _scene=new YardScenery(Root,Block,c.Options.Quality,Bays);
        _workLight=Bulb(Root,default,"ffebcc",0,2.75);
        _workLight.LightSpecular=.34f;
        SetTime(c);
        Move(0,default,false);
    }

    public void SetTime(Career c)
    {
        if(_light!=null && c.Period==_period)return;
        _light?.Free();
        _light=Group(Root,"Yard lights");
        _period=c.Period;
        int quality=c.Options.Quality;
        bool night=_period==DayPeriod.Night,gold=_period==DayPeriod.Sunset;
        var sky=Atmosphere.Sky(_light,c.CurrentLight,quality:quality);
        if(night) {
            Meetup.Evening(sky);
            sky.AmbientLightEnergy=.79f;
            Atmosphere.Sun(_light,V(.17,-.67,-.86),"c0d6ff",.265f,48);
        } else {
            sky.BackgroundEnergyMultiplier=gold?.52f:.81f;
            sky.AmbientLightEnergy=gold?.55f:.67f;
            sky.FogEnabled=true;sky.FogDensity=.0031f;sky.FogSkyAffect=.13f;
            sky.FogLightColor=ColorOf(gold?"df8f63":"e4c39c");sky.FogLightEnergy=gold?.47f:.71f;
            sky.TonemapExposure=.93f;
            if(gold) {
                sky.AmbientLightSkyContribution=.52f;
                sky.AmbientLightColor=ColorOf("c5bdd4");
                Atmosphere.Sun(_light,V(-.78,-.32,.62),"ffb26c",1.82f,57);
            } else Atmosphere.Sun(_light,_period==DayPeriod.Morning?V(-.6,-.62,.55):V(.72,-.85,.32),"ffe6c1",2.48f,58);
        }
        _air=new(_light,sky,quality);
        _scene.Lights(_light,night,gold,quality,_air.Wet);
    }

    void Block(double x,double z,double width,double depth)
    {
        _solid.Add(new(new((float)x,(float)z),new((float)width*.5f,(float)depth*.5f)));
    }
    Vector2 Slide(Vector2 step)
    {
        var limit=new Vector2(13.06f,7.38f);
        var p=(Feet+step).Clamp(-limit,limit);
        foreach(var obstacle in _solid)p=obstacle.Resolve(p);
        return p.Clamp(-limit,limit);
    }
    public void Look(float right,float down)
    {
        if(!Walking)return;
        Yaw=Mathf.Wrap(Yaw-right,-Mathf.Pi,Mathf.Pi);
        Pitch=Mathf.Clamp(Pitch-down,-1.17f,1.03f);
    }
    public void Stop()=>_velocity=Vector2.Zero;
    public void Move(float dt,Vector2 stick,bool brisk)
    {
        if(!Walking)return;
        var forward=new Vector2(-Mathf.Sin(Yaw),-Mathf.Cos(Yaw));
        var target=(new Vector2(-forward.Y,forward.X)*stick.X-forward*stick.Y).LimitLength()*(brisk?4.25f:2.34f);
        _velocity=_velocity.MoveToward(target,dt*20);
        var start=Feet;
        var step=_velocity*dt;
        int count=1+(int)(step.Length()/.09f);
        for(int i=0;i<count;i++) {
            Feet=Slide(step/count);
        }
        float moved=start.DistanceTo(Feet);
        _stride+=moved/(brisk?1.27f:.934f);
        if(_stride>=1){Steps++;_stride-=1;}
        _bob=Mathf.MoveToward(_bob,moved>.0002f?1:0,dt*7);
        Camera.Position=V(Feet.X,1.632+.016*_bob*Math.Sin(_stride*Math.Tau),Feet.Y);
        Camera.Rotation=V(Pitch,Yaw,0);
        float best=0;
        Facing=-1;
        for(int i=0;i<Donors.Count;i++) {
            var bay=Bays[i];
            var to=bay.Nose-Feet;
            if(to.Length()>3.36f || bay.Local(Feet).Y>-.5f*bay.Length+.72f || Pitch>.49f)continue;
            float alignment=forward.Dot((bay.At(0,-bay.Length*.5f+.77f)-Feet).Normalized());
            float score=alignment-.064f*to.Length();
            if(alignment>.66f && score>best) {best=score;Facing=i;}
        }
        AtCounter=Feet.Y< -5.24f && Math.Abs(Feet.X)<2.61f && forward.Y<-.65f && Facing<0;
    }

    public void Open()
    {
        if(!Walking||Facing<0)return;
        Stop();
        _from=Camera.Transform;
        Selected=Facing;
        _closing=false;
        _blend=0;
    }
    public void Close()
    {
        if(Walking)return;
        Auto.Appearance();
        _closing=true;
    }
    public Vector2 Project(Vector3 local)=>Camera.UnprojectPosition(Auto.Root.ToGlobal(local));
    public void ShowParts(SalvagePull pull)
    {
        _engineView=Camera.Transform;_engineFov=Camera.Fov;
        var center=V(-.39,1.17,-7.57);
        _tray=Group(Root,"At the counter",center);
        var pieces=pull.Items.Select(p=>new Hardware(_tray,p.Spec,p)).ToArray();
        float width=pieces.Sum(p=>p.Size.X+.057f)-.057f;
        float x=-width/2,height=pieces.Max(p=>p.Size.Y);
        foreach(var p in pieces) {
            p.Stand(V(x+p.Size.X*.5,0,0),p.Diameter);
            x+=p.Size.X+.057f;
        }
        // Keep a handwritten tag on the counter where it can be read in the shot.
        var tag=Group(_tray,"Parts ticket",V(Math.Min(.42,width*.38),.002,Math.Min(.409,.114+pieces.Last().Size.Z*.51)));
        tag.Rotation=V(0,-.226,0);
        Box(tag,Map("grey_plaster",.46,"ffe2a4"),default,V(.158,.004,.09));
        Tube(tag,ColorMat("835621"),V(-.062,.002,0),V(-.062,.003,0),.008,12);
        var price=Sign(tag,"$"+pull.Price,V(.008,.003,0),.061,"392519","Caveat");
        price.Rotation=V(-Math.PI/2,0,0);
        double extent=Math.Max(.635,Math.Max(width*1.275,pieces.Max(p=>p.Size.Z)*1.52));
        var aim=center+V(-.023,height*.37,.06);
        var eye=aim+V(-.093,.712,.738)*((float)extent+.103f);
        Camera.Fov=50;
        Camera.Position=eye;
        Camera.Basis=Basis.LookingAt(aim-eye,Up)*new Basis(Up,-Pan(Camera.Fov));
        _workLight.Position=center+V(.47,.742,.27);
        _workLight.LightEnergy=_period==DayPeriod.Night?1.1f:.56f;
    }
    public void ClearParts()
    {
        if(_tray==null)return;
        _tray.Free();_tray=null;
        Camera.Transform=_engineView;
        Camera.Fov=_engineFov;
    }
    static float Pan(float fov)=>Mathf.Atan(.316f*Mathf.Tan(Rad(fov*.5))*16/9);

    public void Update(float dt,WorkOrder? work)
    {
        if(!Walking && _tray==null) {
            _blend=Math.Clamp(_blend+dt*(_closing?-2.8f:2.03f),0,1);
            float t=Mathf.SmoothStep(0,1,_blend);
            Auto.WreckPose(Mathf.SmoothStep(0,.88f,_blend));
            var origin=Auto.Marks["Base"];
            float scale=(float)Auto.EngineScale;
            var focus=origin+V(0,-.016,-.045)*scale;
            var offset=V(.436,1.004,-1.312)*scale;
            float fov=49;
            if(work is {Done:false}) {
                var part=Auto.Target(work);
                focus=part.Lerp(origin,.23f);
                offset=V(Math.Sign(part.X)*.355,.856,-.664)*scale;
                fov=41;
            }
            var at=Auto.Root.ToGlobal(focus);
            var eye=Auto.Root.ToGlobal(focus+offset);
            // Shift the engine left of the inventory card without distorting the projection.
            var basis=Basis.LookingAt(at-eye,Up);
            basis*=new Basis(Up,-Pan(fov));
            var pose=new Transform3D(basis,eye);
            float smooth=1-Mathf.Exp(-14*dt);
            if(work is {Done:false}) {
                // Keep the next fastener in reach even when moving straight from
                // the distributor to the battery or between banks of headers.
                var point=Project(Auto.Target(work));
                if(!new Rect2(62,130,947,625).HasPoint(point))smooth=Math.Max(.53f,smooth);
            }
            if(_blend<1) {
                Camera.Transform=_from.InterpolateWith(pose,t);
                Camera.Fov=Mathf.Lerp(WalkFov,fov,t);
            } else {
                Camera.Transform=Camera.Transform.InterpolateWith(pose,smooth);
                Camera.Fov=Mathf.Lerp(Camera.Fov,fov,smooth);
            }
            _workLight.Position=Auto.Root.ToGlobal(origin+V(-.16,.76,-.28)*scale);
            _workLight.LightEnergy=t*(_period==DayPeriod.Night?1.23f:.65f);
            if(_blend==0 && _closing) {
                Selected=-1;_closing=false;
                Move(0,default,false);
            }
        }
        Neon.Tick(dt);
        _air.Update(Camera,dt);
    }
}
