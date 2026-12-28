using Godot;
namespace Bellflower;

public partial class Main
{
    // Run in a second process after --radio, using only the preview profile.
    void RadioReloadChecks()
    {
        Step("",()=>{
            Expect(_radio.Choices is {Music:false,Racing:true,Volume:50,Station:2}&&!_radio.Playing,"Restore radio after restart");
            _game.Opened=true;_game.Buy(_game.Ads[0]);
            _event=_game.Enter(0,true);StartRun();
        },44);
        Step("Restarted",()=>{
            Expect(_screen==Page.Run&&_radio.Playing&&!_radio.StreamPaused,"Play saved station while driving");
            GD.Print("TEST Saved station, volume and power switches restored after restart.");
        });
    }
    void RadioChecks()
    {
        RadioPlayer.Track? last=null;
        Step("OnAir",()=>{
            foreach(var station in _radio.Library) {
                Expect(station.Count>=5,"Missing tracks");
                foreach(var track in station) {
                    using var song=RadioPlayer.Decode(track);
                    Expect(song!=null&&song.GetLength()>0,"Unreadable track "+track.Title);
                }
            }
            Expect(_radio.Playing&&_radio.Choices.Music&&!_radio.Choices.Racing,"First launch defaults");
            last=_radio.Current;
        },26);
        Until("audible radio signal",()=>AudioServer.GetBusPeakVolumeLeftDb(AudioServer.GetBusIndex("Radio"),0)>-60);
        Step("",()=>_radio.Seek((float)_radio.Stream.GetLength()-.25f));
        Until("the next song",()=>_radio.Current!=last&&_radio.Playing);
        Step("",()=>{
            Expect(_radioUntil>_time,"Now playing");
            _game.Opened=true;_game.Buy(_game.Ads[0]);Home();
        });
        KeyShot(Key.V,"Workbench",24);
        Click("Radio","Tuner",20);
        KeyShot(Key.Key2);
        Step("",()=>Expect(_radio.Choices.Station==1&&_radio.Playing,"Station preset"));
        KeyShot(Key.F4);
        Click("Radio louder");
        Step("",()=>last=_radio.Current);
        KeyShot(Key.F5,"Rock",22);
        Step("",()=>{
            Expect(_radio.Current!=last&&_radio.Playing,"Skip");
            Expect(_radio.Read() is {Station:2,Volume:50,Music:true,Racing:false},"Stored settings");
        });
        KeyShot(Key.Escape);
        KeyShot(Key.Escape);
        KeyShot(Key.T,"Tune",36);
        Step("",()=>Expect(_screen==Page.Tune&&_radio.VolumeDb< -20,"Quiet tune-up"));
        KeyShot(Key.Enter);
        void Practice() {_event=_game.Enter(0,true);StartRun();}
        Step("RaceOff",Practice,52);
        Step("",()=>Expect(_screen==Page.Run&&_radio.StreamPaused,"Default silence"));
        KeyShot(Key.F3,"RaceOn",26);
        Step("",()=>Expect(_radio.Playing&&!_radio.StreamPaused&&_radio.Read().Racing,"Driving preference"));
        KeyShot(Key.F2,"PausedRadio",12);
        KeyShot(Key.Escape,"Pause");
        Step("",()=>Expect(_screen==Page.Pause,"Return to pause"));
        KeyShot(Key.Escape);
        Step("",()=>{LeaveRoad();Home();});
        KeyShot(Key.F3,"GarageOff",40);
        Step("",()=>Expect(_radio.StreamPaused&&_radio.Read() is {Music:false,Racing:true},"Separate switches"));
        Step("SecondRun",Practice,36);
        Step("",()=>Expect(_radio.Playing&&!_radio.StreamPaused,"Race music stayed on"));
        PadPress(JoyButton.DpadUp);
        Step("",wait:40);
        Step("",()=>{
            Expect(_radio.StreamPaused&&!_radio.Read().Racing,"Race music stayed off");
            Press(Key.F3);
            GD.Print("TEST Radio passed. Decoded all stations, advanced, skipped, saved and tested two runs.");
        });
    }
}
