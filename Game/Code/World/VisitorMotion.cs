using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

// Local +Z is the direction of travel. Footprints stay in this frame as the
// body passes over them, including during the turn to face the player.
internal sealed class VisitorMotion
{
    public readonly Node3D Root;
    public readonly double StepTime;
    public double Arrival=>4*StepTime;
    public float Height {get;}
    readonly int _id;
    readonly double _size,_stride;
    readonly int _lead;
    readonly Stance _stance;
    enum Stance { Belt, Hip, BothHips, Fold }
    readonly Joint _hips,_waist,_chest,_neck,_head,_jaw;
    readonly Side _left,_right;
    double _reply=double.PositiveInfinity;
    bool _accept;

    // Rest-space rotations about anatomical pivots. Preserve the imported
    // bone axes, so the same motion works on all three sets of proportions.
    sealed class Joint(Skeleton3D rig,int index)
    {
        readonly Transform3D _bind=rig.GetBoneGlobalRest(index);
        public Vector3 Rest=>_bind.Origin;
        public Vector3 Position {get;private set;}
        public Basis Rotation {get;private set;}
        public void Set(Vector3 at,Basis rotation) {
            Position=at;
            Rotation=rotation;
            rig.SetBoneGlobalPose(index,new Transform3D(rotation*_bind.Basis,at));
        }
        public Vector3 Attach(Joint child)=>Position+Rotation*(child.Rest-Rest);
        public void Follow(Joint parent,Basis rotation)=>Set(parent.Attach(this),rotation);
        public void Aim(Vector3 from,Vector3 to,Joint child,Basis twist) {
            var start=twist*(child.Rest-Rest);
            Set(from,new Basis(new Quaternion(start.Normalized(),(to-from).Normalized()))*twist);
        }
    }

    sealed class Side
    {
        public readonly int Sign;
        public readonly Joint Hip,Knee,Foot,Toe,Collar,Arm,Elbow,Hand,Lid;
        public readonly float Thigh,Shin;
        public Side(Func<string,Joint> joint,string suffix,int sign)
        {
            Sign=sign;
            Hip=joint("Hip"+suffix);Knee=joint("Knee"+suffix);
            Foot=joint("Foot"+suffix);Toe=joint("Toe"+suffix);
            Collar=joint("Collar"+suffix);Arm=joint("Arm"+suffix);
            Elbow=joint("Elbow"+suffix);Hand=joint("Hand"+suffix);
            Lid=joint("Lid"+suffix);
            Thigh=Hip.Rest.DistanceTo(Knee.Rest);
            Shin=Knee.Rest.DistanceTo(Foot.Rest);
        }
    }

    public static int Look(int id)=>DriveIn.Style(id) switch {1 or 3 or 5 or 7 or 9 or 11=>1,4 or 6 or 10=>2,_=>0};
    public VisitorMotion(Node parent,int id,Color shirt)
    {
        _id=DriveIn.Style(id);
        int look=Look(id);
        Root=Scene(parent,$"World/Visitor{look}.glb");
        var body=Walk(Root).OfType<MeshInstance3D>().Single();
        body.MaterialOverride=Wardrobe.Visitor(look,shirt,id);
        body.Layers=2;
        body.ExtraCullMargin=.64f;
        Height=body.Mesh.GetAabb().Size.Y;
        var rig=Walk(Root).OfType<Skeleton3D>().Single();
        Joint Get(string name) {
            int index=rig.FindBone(name);
            if(index<0)throw new InvalidOperationException($"Missing visitor joint {name}");
            return new Joint(rig,index);
        }
        _hips=Get("Hips");_waist=Get("Waist");_chest=Get("Chest");
        _neck=Get("Neck");_head=Get("Head");_jaw=Get("Jaw");
        _left=new(Get,"L",1);_right=new(Get,"R",-1);
        _size=(_left.Thigh+_left.Shin)/.868;
        _stride=.607*_size*(1+.031*Sin(2.7*id));
        StepTime=.486+.023*Sin(id*2.64)+.014*(_size-1);
        _lead=_id is 2 or 3 or 6 or 9 or 10?1:-1;
        _stance=_id switch {
            1 or 5 or 8 or 11=>Stance.Hip,
            3 or 6 or 9=>Stance.BothHips,
            2 or 4 or 7 or 12=>Stance.Fold,
            _=>Stance.Belt
        };
    }

    static Basis Pitch(double degrees)=>new(X,Rad(degrees));
    static Basis Yaw(double degrees)=>new(Up,Rad(degrees));
    static Basis Roll(double degrees)=>new(Z,Rad(degrees));
    static double Ease(double x,double a,double b) {
        double t=Clamp((x-a)/(b-a),0,1);
        return t*t*(3-2*t);
    }
    static double Pulse(double t,double start,double peak,double hold,double end)=>
        Ease(t,start,peak)*(1-Ease(t,hold,end));

    // The last two contacts are a short leading step and a trailing foot
    // drawing level. A cubic eases the hips to rest over the planted shoes.
    double Travel(double p) {
        double t=Clamp((p-2)*.5,0,1);
        return _stride*(p<2?p-3.35:-1.35+2*t+.05*t*t-.7*t*t*t);
    }
    readonly record struct Shoe(Vector3 Ankle,Basis Rotation,Basis Toes,double Yaw);
    Shoe Footstep(Side leg,double p,double travel)
    {
        int s=leg.Sign;
        int last=s>0?4:3;
        int contact=Min(last,last+2*(int)Floor((p-last)/2));
        double phase=p-contact;
        bool stopped=contact==last;
        double swing=stopped?0:Ease(phase,1.13,2);
        Vector3 Print(int n)=>n==last
            ? V(.137*s*_size,0,-s*.15*_stride)
            : V(.082*s*_size,0,(n-2.85)*_stride);
        double heading=4*s;
        double finalHeading=s>0?57:26;
        if(stopped)heading=finalHeading;
        else if(contact+2==last)heading+=(finalHeading-heading)*Ease(phase,1.23,1.93);
        var floor=Print(contact).Lerp(Print(contact+2),(float)swing)-Z*(float)travel;
        // Contact rolls from heel to ball to toe. During recovery the heel
        // rises first, then the toes clear the pavement and lift for landing.
        double push=stopped?0:Pulse(phase,.73,1.27,1.30,1.79);
        double strike=(1-Ease(phase,0,.19))+(stopped?0:Ease(phase,1.72,2));
        double heel=contact==4||contact==2&&phase>1?3:11;
        double tip=24*push-heel*strike;
        double lift=stopped?0:Pulse(phase,1.13,1.5,1.55,2)*.064*_size;
        double pivot=(tip>0?.144:-.055)*_size;
        var yaw=Yaw(heading);
        var roll=Pitch(tip);
        var ankle=floor+Up*(float)lift+yaw*(Z*(float)pivot+roll*V(0,leg.Foot.Rest.Y,-pivot));
        return new(ankle,yaw*roll,yaw*Pitch(5*push-heel*strike),heading);
    }

    static float HipLimit(Side side,Vector3 hip,Shoe shoe)
    {
        var to=hip-shoe.Ankle;
        float reach=side.Thigh+side.Shin-.003f;
        return shoe.Ankle.Y+Mathf.Sqrt(Max(0,reach*reach-to.X*to.X-to.Z*to.Z));
    }
    void Leg(Side side,Shoe shoe)
    {
        var hip=_hips.Attach(side.Hip);
        var reach=shoe.Ankle-hip;
        float d=reach.Length();
        var axis=reach/d;
        var twist=Yaw(shoe.Yaw*.82);
        var pole=(twist*Z).Slide(axis).Normalized();
        float a=side.Thigh,b=side.Shin;
        float along=(d*d+a*a-b*b)/(2*d);
        var knee=hip+axis*along+pole*Mathf.Sqrt(Max(0,a*a-along*along));
        side.Hip.Aim(hip,knee,side.Knee,twist);
        side.Knee.Aim(knee,shoe.Ankle,side.Foot,twist);
        side.Foot.Set(shoe.Ankle,shoe.Rotation);
        side.Toe.Follow(side.Foot,shoe.Toes);
    }

    // Cue a new beat for a counteroffer without restarting the walk.
    public void Reply(double time,bool accept) {
        // An immediate answer still gets a reaction as the driver turns.
        _reply=Max(time,Arrival-.1);
        _accept=accept;
    }

    // Seat the same cast in the rival car. Visitor rigs face +Z. The
    // steering wheel, seat and eye markers in the car face -Z.
    public void Drive(CarModel car,double time,double attention,double speaking)
    {
        // Move forward of the rear door post and duck under low headers.
        var lean=car.Model.Id switch {
            "deluxe" or "willys"=>V(-.018,-.047,-.106),
            "tbird"=>V(-.018,-.071,-.062),
            "f100"=>V(-.018,-.034,-.044),
            _=>V(0,-.014,0)
        };
        var eye=car.Driver+lean;
        Root.Rotation=V(0,PI,0);
        var eyes=(_left.Lid.Rest+_right.Lid.Rest)*.5f;
        Root.Position=eye-Root.Basis*eyes;
        var hub=Root.Basis.Inverse()*(car.At("Steering")-Root.Position);
        double seed=_id*1.73;
        double since=time-_reply;
        double beat=Pulse(since,0,.21,.44,.94);
        double nod=Pulse(since,.02,.23,.28,.62)*(_accept?9:-3);
        double shake=_accept?0:10*(Pulse(since,.02,.17,.18,.37)-Pulse(since,.32,.5,.51,.84));
        double talk=Max(speaking,beat);
        double glance=Pulse((time+seed)%9.8,5.2,5.8,6.2,6.9)*(1-talk);
        double turn=attention*(1-.38*glance);
        double forward=car.Model.Id is "deluxe" or "willys"?16:car.Model.Id is "tbird" or "f100"?7:2;
        var torso=Yaw(17*turn)*Roll(-4*turn)*Pitch(forward+1.1*Sin(time*1.82+seed)+2*talk);
        _hips.Set(_hips.Rest+V(0,.015,-.015),Pitch(-5));
        _waist.Follow(_hips,Pitch(-4).Slerp(torso,.5f));
        _chest.Follow(_waist,torso);
        var face=Yaw((77+shake+2*Sin(1.57*time+seed))*turn)*Pitch(2+nod+5*glance)*Roll(-3*turn);
        _neck.Follow(_chest,torso.Slerp(face,.5f));
        _head.Follow(_neck,face);
        _jaw.Follow(_head,face*Pitch((2+1.9*Sin(22*time))*talk));
        double blink=Pulse((time+.38*seed)%4.17,1.69,1.76,1.79,1.90);
        Seat(_left);Seat(_right);

        void Seat(Side side)
        {
            int s=side.Sign;
            side.Lid.Follow(_head,face*Pitch(blink*21));
            // The floor height varies, especially between a pickup and a
            // sports car. Fold the knees toward the dash above the pedals.
            var hip=_hips.Attach(side.Hip);
            var ankle=V(hip.X+s*.024,Math.Max(.38,eye.Y-.82)-Root.Position.Y,hub.Z+.18);
            var leg=ankle-hip;
            float length=leg.Length();
            float along=(length*length+side.Thigh*side.Thigh-side.Shin*side.Shin)/(2*length);
            var knee=hip+leg.Normalized()*along+V(s*.17,1,.18).Slide(leg.Normalized()).Normalized()
                *Mathf.Sqrt(Max(0,side.Thigh*side.Thigh-along*along));
            side.Hip.Aim(hip,knee,side.Knee,Basis.Identity);
            side.Knee.Aim(knee,ankle,side.Foot,Basis.Identity);
            side.Foot.Set(ankle,Pitch(-25));
            side.Toe.Follow(side.Foot,Pitch(-25));
            side.Collar.Follow(_chest,torso);
            var wrist=hub+V(s*.185,-.044,-.073);
            var arm=torso;var elbow=torso;var hand=torso;
            Reach(side,wrist,V(s*.41,-1,-.18),Pitch(-102)*Roll(-s*12),1,ref arm,ref elbow,ref hand);
            side.Arm.Follow(side.Collar,arm);
            side.Elbow.Follow(side.Arm,elbow);
            side.Hand.Follow(side.Elbow,hand);
        }
    }

    public void Pose(Vector3 destination,double pathYaw,double time)
    {
        double p=time/StepTime,travel=Travel(p);
        Root.Rotation=V(0,pathYaw,0);
        Root.Position=destination+Root.Basis*Z*(float)travel;
        double walk=1-Ease(p,2.67,4.13);
        double turn=Ease(p,2.53,4.21);
        double t=time-Arrival,seed=_id*1.73;
        double stride=Cos(PI*p)*walk,weight=Sin(PI*p)*walk;
        double breath=Sin(time*1.84+seed);
        double shift=Sin(time*1.01+seed);
        double lean=_lead*(.72+.24*shift)*(1-walk);
        double hipYaw=40*turn-5.4*stride;
        var pelvis=Yaw(hipYaw)*Roll(3.3*weight+3.1*lean)*Pitch(2.1*walk);
        var left=Footstep(_left,p,travel);
        var right=Footstep(_right,p,travel);
        var hips=V(.033*weight+.047*lean,0,.024*lean)* (float)_size;
        var l=pelvis*(_left.Hip.Rest-_hips.Rest);
        var r=pelvis*(_right.Hip.Rest-_hips.Rest);
        float ceiling=Min(HipLimit(_left,hips+l,left)-l.Y,HipLimit(_right,hips+r,right)-r.Y);
        double dip=.01+walk*(.005+.038*Pow(Cos(PI*p-.25),2))+.012*Pulse(p,3.74,4.04,4.08,4.52);
        hips.Y=Min(ceiling,_hips.Rest.Y-(float)(_size*dip));
        _hips.Set(hips,pelvis);
        Leg(_left,left);Leg(_right,right);

        double since=time-_reply;
        double beat=Pulse(since,.06,.31,.55,1.18);
        double intro=Pulse(t,-.42+.18*Sin(seed),.19+.17*Sin(seed),.55+.14*Cos(seed),1.26)*(1-Ease(since,0,.26));
        double speech=Min(1,intro+beat);
        double glance=Pulse((t+seed*.38)%8.7,4.21,4.95,5.74,6.55)*Ease(t,1,2)*(1-speech);
        double chestYaw=(46+6*Sin(seed))*Ease(p,2.1,4.24)+7.6*stride+(shift*3.6-11*glance)*turn;
        var torso=Yaw(chestYaw)*Roll(-2.9*weight-4.6*lean)*Pitch(4*walk+1.1*breath+3*speech);
        _waist.Follow(_hips,pelvis.Slerp(torso,.55f));
        _chest.Follow(_waist,torso);
        // Look the car over before meeting the player's eye. Nod for a deal
        // or give a short shake of the head when holding out for a better bet.
        double inspect=Pulse(p,-.5,.75,1.4,2.68)*(.65+.32*Cos(seed));
        double bob=Pulse(t,-.04,.18,.21,.51)*(_stance==Stance.Fold?-.78:1)
            +Pulse(since,.02,.24,.27,.62)*(_accept?1.42:-.48);
        double no=_accept?0:Pulse(since,.02,.17,.18,.37)-Pulse(since,.32,.5,.51,.84);
        double gaze=5-18*inspect+66*Ease(p,1.66+.36*Sin(seed),3.86)-36*glance+10*no+3*Sin(1.63*time+seed);
        var face=Yaw(gaze)*Pitch(3+6.6*bob+9*inspect+8*glance+1.6*shift)*Roll(-2.6*lean+1.4*Sin(2*time));
        _neck.Follow(_chest,torso.Slerp(face,.48f));
        _head.Follow(_neck,face);
        _jaw.Follow(_head,face*Pitch((2+1.8*Sin(23*time))*speech));
        double blink=Pulse((time+.38*seed)%4.17,1.69,1.76,1.79,1.90);
        _left.Lid.Follow(_head,face*Pitch(blink*21));
        _right.Lid.Follow(_head,face*Pitch(blink*21));
        Arm(_left); Arm(_right);

        void Arm(Side side)
        {
            int s=side.Sign;
            bool lead=s==_lead;
            double swing=s*Cos(PI*(p-.065))*walk;
            double wave=s*Cos(PI*(p-.13))*walk;
            double offer=lead?speech*turn*(.96+.06*Cos(1.6*seed)):0;
            double rest=lead?(1-walk)*(1-.6*speech):0;
            double bend=walk*(15+6*Sin(seed));
            // Swing from the shoulder, with a bent elbow and a delayed wrist.
            // A single palm comes up for the invitation, then settles back.
            var collar=torso*Roll(s*(1.6*breath+4*offer-3*rest))*Yaw(3.5*stride);
            var arm=torso*Roll(s*(1.5*walk+(11+7*Sin(seed))*offer+3*rest))*Pitch(18*swing+.30*bend+4*rest-10*offer);
            var forearm=arm*Yaw(-s*12*rest+s*21*offer*Sin(seed+.64))*Pitch(8*wave-bend-(12+4*shift)*rest-(71+6*Sin(seed))*offer);
            var hand=forearm*Pitch(3*Sin(PI*p)*walk+6*rest+12*offer)*Yaw(s*(49+25*Cos(seed))*offer);
            side.Collar.Follow(_chest,collar);
            if(_stance==Stance.Fold) {
                // Tuck the lower forearm first so the answering hand can pass above it.
                double fold=lead?Ease(t,.72,1.36):Ease(t,.18,.85);
                float gather=(float)(lead?Ease(t,.34,.71):Ease(t,-.15,.29));
                arm=arm.Slerp(torso*Roll(s*8)*Pitch(-19),gather);
                forearm=forearm.Slerp(torso*Pitch(lead?-105:-53),gather);
                hand=hand.Slerp(torso*Pitch(lead?-96:-62),gather);
                var shoulder=side.Collar.Attach(side.Arm);
                float length=side.Arm.Rest.DistanceTo(side.Elbow.Rest)+side.Elbow.Rest.DistanceTo(side.Hand.Rest);
                var wrist=shoulder+torso*V(-s*(lead?.57:.46),lead?-.261:-.46,lead?.44:.38)*length;
                var palm=torso*Yaw(-s*(lead?99:106))*Pitch(lead?-84:-109);
                Reach(side,wrist,torso*V(s*.30,-1,lead?1.18:.79),palm,fold,ref arm,ref forearm,ref hand);
            } else {
                // Settle the free hand first. If the player takes their time,
                // change the weight-bearing arm without repeating the greeting.
                double fidget=Pulse((t+_id*.37)%17.4,6.2,7.3,11.4,12.6);
                double settle=lead?Ease(t,.77,1.53)*(1-speech)
                    *(_stance==Stance.BothHips?1-fidget:fidget):Ease(t,-.31,.52);
                bool belt=!lead&&_stance==Stance.Belt;
                var wrist=_waist.Position+_waist.Rotation*V(s*(belt?.18:.211),belt?.018:.106,belt?.171:.092)*(float)_size;
                var palm=_waist.Rotation*Roll(-s*(belt?10:16))*Pitch(belt?3:-8)*Yaw(-s*(belt?27:12));
                Reach(side,wrist,torso*V(s*(belt?.54:.89),-.1,-1),palm,settle,ref arm,ref forearm,ref hand);
            }
            side.Arm.Follow(side.Collar,arm);
            side.Elbow.Follow(side.Arm,forearm);
            side.Hand.Follow(side.Elbow,hand);
        }
    }

    // Find the elbow that reaches the body without stretching the arm.
    // Blend rotations so the limb lengths are also fixed between poses.
    static void Reach(Side side,Vector3 target,Vector3 pole,Basis palm,double weight,
        ref Basis arm,ref Basis forearm,ref Basis hand)
    {
        if(weight<=0)return;
        var shoulder=side.Collar.Attach(side.Arm);
        var reach=target-shoulder;
        var upper=side.Elbow.Rest-side.Arm.Rest;
        var lower=side.Hand.Rest-side.Elbow.Rest;
        float a=upper.Length(),b=lower.Length();
        var axis=reach.Normalized();
        float d=Math.Clamp(reach.Length(),Abs(a-b)+.001f,a+b-.003f);
        float span=(d*d+a*a-b*b)/(2*d);
        var elbow=axis*span+pole.Slide(axis).Normalized()*Mathf.Sqrt(Max(0,a*a-span*span));
        Basis Aim(Basis basis,Vector3 bind,Vector3 direction)=>
            new Basis(new Quaternion((basis*bind).Normalized(),direction.Normalized()))*basis;
        float w=(float)weight;
        arm=arm.Slerp(Aim(side.Collar.Rotation,upper,elbow),w);
        forearm=forearm.Slerp(Aim(side.Collar.Rotation,lower,axis*d-elbow),w);
        hand=hand.Slerp(palm,w);
    }
}
