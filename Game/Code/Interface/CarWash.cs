using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    sealed class WashTrip
    {
        public const double Start=.55, Out=3.45, Return=4.95, Park=7.85, End=8.25;
        public const double Rinsed=(Out+Return)*.5;
        public double Elapsed;
        public bool Skip;
        public readonly Dyno Engine;
        public readonly Node3D Driver;
        public WashTrip(Garage bay,Light light)
        {
            Engine=new(bay.Car);
            Driver=new Wheelman(bay.Auto,true,light,exteriorOnly:true).DriverRoot;
        }
    }
    WashTrip? _wash;

    void OfferWash()
    {
        if(!Owned.Running) {Tell("Get the car running before driving to the wash.");return;}
        var state=Owned.RoadDirt switch {
            <.01=>"The car is already clean.", <.3=>"The car is dusty.",
            <.65=>"Road dirt covers the lower panels.", _=>"The car is caked in road grime."
        };
        Confirm("Wash the "+Owned.Model.Short+"?",
            $"{state} A free wash takes {Career.Duration(Career.WashMinutes)}. Scratches and rust will stay.",
            "Wash car",BeginWash);
    }

    void BeginWash()
    {
        var bay=_garage!;
        bay.Reset();
        _dragging=false;_toast="";ResetBindings();
        if(!Options.TravelCinematics) {Rinse();return;}
        // A fixed view across the bay lets the whole car clear the frame
        // before the clock advances. The open driveway follows world +Z.
        bay.Yaw=1.32f;
        bay.Elevation=.143f;
        _wash=new(bay,_game.CurrentLight);
    }

    void Rinse()
    {
        _clockTick=_garage!.ClockFraction=0;
        if(Commit(_game.Wash()))_garage!.ShopHistory(_game);
    }

    void AdvanceWash(double delta)
    {
        var trip=_wash!;
        var bay=_garage!;
        double previous=trip.Elapsed;
        double t=trip.Elapsed=trip.Skip?WashTrip.End:previous+delta;
        if(previous<WashTrip.Rinsed && t>=WashTrip.Rinsed)Rinse();
        if(t>=WashTrip.End) {
            _engine.Silence();_engine.VolumeDb=_volume;
            trip.Driver.Visible=false;trip.Driver.QueueFree();
            bay.DrivewayDistance=0;bay.Braking=false;
            _wash=null;
            bay.Reset();bay.Update(0);
            ResetBindings();
            return;
        }
        bool returning=t>=WashTrip.Return;
        double progress=returning?(WashTrip.Park-t)/(WashTrip.Park-WashTrip.Return)
                                  :(t-WashTrip.Start)/(WashTrip.Out-WashTrip.Start);
        // Roll away from rest, coast past the door, ease to a stop on return.
        double u=Math.Clamp(progress,0,1);
        bay.DrivewayDistance=(float)(9.2*u*u*(2-u));
        bay.Braking=t<WashTrip.Start || returning && u<.33;
        if(t>=WashTrip.Out && !returning) {
            _engine.Silence();
            bay.Update(delta);
        } else {
            float gas=(float)(.035+.19*Math.Sin(Math.PI*u));
            float rpm=(float)trip.Engine.Idle+gas*2940;
            _engine.VolumeDb=_volume-5-1.9f*bay.DrivewayDistance;
            _engine.Rev(trip.Engine,rpm,gas,EngineMic.Outside);
            bay.Update(delta,engine:(trip.Engine,rpm,gas,_engine.TakeMisfires()));
        }
    }

    void DrawWash(WashTrip trip)
    {
        double t=trip.Elapsed;
        float fade=(float)Math.Clamp(Math.Min(t-WashTrip.Out,WashTrip.Return-t)*2.6,0,1);
        if(fade>0)Fill(Full,Opacity(Colors.Black,fade*.72));
        Fade(R(0,720,1600,180),false,0,.84);
        string label=t<WashTrip.Out?"Heading to the car wash":t<WashTrip.Rinsed?"At the car wash":
            t<WashTrip.Return+.75?$"{Career.WashMinutes} minutes later":"Back in the garage";
        Text(label,53,797,39,Cream,Bold,830);
        Right(_game.Time,992,798,275,36,Gold,Bold);
        Right(_pad?"A   Skip":"Space   Skip",1290,810,244,22,Cream,Medium);
    }
}
