using Godot;
using System.IO;
using System.Text.Json;

namespace Bellflower;

internal sealed partial class RadioPlayer : AudioStreamPlayer
{
    internal sealed class Settings
    {
        public bool Music {get;set;}=true;
        public bool Racing {get;set;}
        public int Station {get;set;}
        public int Volume {get;set;}=45;
    }
    internal record Track(string File,string Artist,string Title);
    internal static readonly (string Call,int Frequency,string Folder,string Genre)[] Stations=[
        ("K-SURF",690,"Surf","Surf rock"),("K-BLUES",1040,"Blues","West Coast blues"),("K-ROCK",1360,"Rock","Garage rock")
    ];
    internal Settings Choices {get;private set;}=new();
    internal (string Call,int Frequency,string Folder,string Genre) Station=>Stations[Choices.Station];
    internal string Label=>$"{Station.Call}   {Station.Frequency} AM";
    internal Track? Current {get;private set;}
    internal event Action? Started;
    internal readonly List<Track>[] Library=Stations.Select(_=>new List<Track>()).ToArray();
    readonly Queue<Track>[] _queues=Stations.Select(_=>new Queue<Track>()).ToArray();
    string _file="";
    bool _advance=true;
    float _level;
    readonly AudioEffectLowPassFilter _speaker=new(){CutoffHz=9500};
    readonly AudioEffectReverb _outdoors=new(){Wet=0,Dry=1,RoomSize=.65f};
    internal void Setup(bool test,bool reload)
    {
        _file=ProjectSettings.GlobalizePath(test?"user://test/radio.json":"user://radio.json");
        if(reload)Choices=Read();
        var root=OS.HasFeature("editor")?ProjectSettings.GlobalizePath("res://../Radio"):
            Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath())!,"Radio");
        for(int i=0;i<Stations.Length;i++) {
            Scan(Path.Combine(root,Stations[i].Folder),Library[i]);
            if(!test)Scan(ProjectSettings.GlobalizePath("user://Radio/"+Stations[i].Folder),Library[i]);
        }
        // Keep speaker effects off the engine and tool audio.
        int bus=AudioServer.BusCount;
        AudioServer.AddBus();
        AudioServer.SetBusName(bus,"Radio");
        AudioServer.AddBusEffect(bus,new AudioEffectHighPassFilter{CutoffHz=84});
        AudioServer.AddBusEffect(bus,_speaker);
        AudioServer.AddBusEffect(bus,_outdoors);
        Bus="Radio";
        VolumeDb=-80;
        Finished+=()=>_advance=true;
    }
    internal Settings Read()
    {
        try {
            if(File.Exists(_file)&&JsonSerializer.Deserialize<Settings>(File.ReadAllText(_file)) is {} saved) {
                saved.Station=Math.Clamp(saved.Station,0,Stations.Length-1);
                saved.Volume=Math.Clamp(saved.Volume,0,100);
                return saved;
            }
        } catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException) {
            GD.PushWarning("Couldn’t read radio settings. "+e.Message);
        }
        return new();
    }
    internal bool SaveChoices()
    {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(_file)!);
            File.WriteAllText(_file+".tmp",JsonSerializer.Serialize(Choices));
            File.Move(_file+".tmp",_file,true);
            return true;
        } catch(Exception e) when(e is IOException or UnauthorizedAccessException) {
            GD.PushWarning(e.Message);
            return false;
        }
    }
    static void Scan(string dir,List<Track> tracks)
    {
        try {
            if(!Directory.Exists(dir))return;
            foreach(var file in Directory.EnumerateFiles(dir)) {
                if(Path.GetExtension(file).ToLowerInvariant() is not (".mp3" or ".ogg"))continue;
                var name=Path.GetFileNameWithoutExtension(file).Split(" - ",2,StringSplitOptions.TrimEntries);
                tracks.Add(new(file,name.Length==2?name[0]:"Local music",name[^1]));
            }
        } catch(Exception e) when(e is IOException or UnauthorizedAccessException) {GD.PushWarning(e.Message);}
    }
    internal static AudioStream? Decode(Track track)
    {
        if(!File.Exists(track.File))return null;
        if(Path.GetExtension(track.File).Equals(".ogg",StringComparison.OrdinalIgnoreCase)) {
            var ogg=AudioStreamOggVorbis.LoadFromFile(track.File);
            if(ogg!=null)ogg.Loop=false;
            return ogg;
        }
        return AudioStreamMP3.LoadFromFile(track.File);
    }
    internal void Skip()
    {
        Stop();
        Stream=null;
        _advance=true;
    }
    void Next()
    {
        _advance=false;
        var tracks=Library[Choices.Station];
        var queue=_queues[Choices.Station];
        while(tracks.Count>0) {
            if(queue.Count==0) {
                var order=tracks.ToArray();
                Random.Shared.Shuffle(order);
                if(order.Length>1&&order[0]==Current)(order[0],order[^1])=(order[^1],order[0]);
                foreach(var item in order)queue.Enqueue(item);
            }
            var track=queue.Dequeue();
            var stream=Decode(track);
            if(stream==null||stream.GetLength()<=0) {tracks.Remove(track);continue;}
            Current=track;
            Stream=stream;
            Play();
            Started?.Invoke();
            return;
        }
        Current=null;
    }
    internal bool Enabled(bool race)=>race?Choices.Racing:Choices.Music;
    internal void Tick(double delta,bool race,bool tuning,bool outside,bool passing=false)
    {
        bool enabled=Enabled(race)&&Choices.Volume>0;
        if(enabled) {
            if(StreamPaused)StreamPaused=false;
            if(_advance)Next();
        }
        float target=enabled?Choices.Volume*.01f*(tuning?.14f:race?.65f:1):0;
        if(passing)target*=.25119f;
        float step=(float)Math.Min(.08,delta);
        _level=Mathf.MoveToward(_level,target,step*1.3f);
        VolumeDb=_level>0?Mathf.LinearToDb(_level):-80;
        if(!enabled&&_level==0&&Playing&&!StreamPaused)StreamPaused=true;
        _speaker.CutoffHz=Mathf.MoveToward(_speaker.CutoffHz,outside?5200:race?7100:9500,step*7000);
        _outdoors.Wet=Mathf.MoveToward(_outdoors.Wet,outside?.14f:0,step*.3f);
    }
}
