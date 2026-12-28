using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    RadioPlayer _radio=null!;
    bool _radioOpen;
    double _radioUntil;
    bool InCar=>_race!=null;
    bool Listening=>_radio.Enabled(InCar)&&_radio.Choices.Volume>0;
    void InitRadio()
    {
        _radio=this.Add(new RadioPlayer{Name="Radio"});
        _radio.Setup(_qa,!_qa||_args.Contains("--radio-reload"));
        _radio.Started+=()=>{_radioUntil=_time+4.5;QueueRedraw();};
        if(_qa&&!_args.Contains("--radio")&&!_args.Contains("--radio-reload"))_radio.Choices.Music=false;
    }
    void UpdateRadio(double delta)
    {
        _radio.Tick(delta,InCar,_screen==Page.Tune,_lot!=null,_trip!=null);
        if(!Listening)_radioUntil=0;
        if(_radioUntil>0) {
            if(_time>=_radioUntil)_radioUntil=0;
            QueueRedraw();
        }
    }
    void ToggleRadio()
    {
        if(_screen==Page.Run)PauseRun();
        if(_screen==Page.Run)return;
        _radioOpen=!_radioOpen;
        _dragging=false;
        _focus="";
        ResetBindings();
    }
    void SaveRadio()
    {
        if(!_radio.SaveChoices())Tell("Couldn’t save your radio settings.");
        QueueRedraw();
    }
    void Power(bool race)
    {
        var prefs=_radio.Choices;
        if(race)prefs.Racing=!prefs.Racing;
        else prefs.Music=!prefs.Music;
        if(_radio.Enabled(race)&&prefs.Volume==0)prefs.Volume=45;
        if(race==InCar)_radioUntil=_radio.Enabled(race)?_time+4.5:0;
        SaveRadio();
    }
    void Preset(int station)
    {
        if(station==_radio.Choices.Station)return;
        _sounds.Play(Cue.TuningKnobClick);
        _radio.Choices.Station=station;
        _radio.Skip();
        SaveRadio();
        if(!Listening&&!_radioOpen)Tell(_radio.Label+"    /    Radio off");
    }
    void RadioKey(Key key)
    {
        switch(key) {
            case Key.F2:ToggleRadio();break;
            case Key.F3:Power(InCar);break;
            case Key.F4:Preset(Wrap(_radio.Choices.Station+1,RadioPlayer.Stations.Length));break;
            case Key.F5:
                if(Listening)_radio.Skip();
                else Tell("Turn on the radio to skip tracks.");
                break;
        }
    }
    void DrawRadioToast()
    {
        if(_radioUntil<=_time||!Listening||_radio.Current is not {} song)return;
        double slide=Math.Clamp(Math.Min(_radioUntil-_time,_time+4.5-_radioUntil)*4,0,1);
        // Anchor to the scene edge when a control panel occupies the right side.
        int edge=_radioOpen?1575:_screen switch {
            Page.Tune=>1120,
            Page.Yard when _yard?.Walking==false=>1050,
            Page.Garage when _garage?.View==Viewpoint.Clock=>912,
            Page.Orbit or Page.Entry or Page.RivalCar or Page.Board=>985,
            Page.Bench or Page.Store or Page.Work or Page.Paint or Page.City or Page.Seller=>1015,
            _=>1575
        };
        int width=_screen==Page.Ledger&&!_radioOpen?234:380;
        int x=edge-width;
        double y=(_radioOpen?22:_screen switch {
            Page.Run=>138,
            Page.Garage when _garage?.View==Viewpoint.Clock=>751,
            Page.Title or Page.Pause or Page.Tune or Page.Options or Page.Orbit or Page.Board or Page.Entry or Page.RivalCar=>22,
            _=>86
        })-260*Math.Pow(1-slide,3);
        if(_screen!=Page.Run&&R(x,y,width,110).HasPoint(_pointer))return;
        Fill(R(x,y,width,110),Coal,6,6);
        Bar(x+6,y+10,90,Amber,4);
        Text(_radio.Label,x+22,y+9,17,Amber,Bold,width-85);
        Text(song.Title,x+22,y+32,26,Cream,Bold,width-36);
        Text(song.Artist,x+22,y+69,20,Faint,Medium,width-36);
        for(int i=0;i<6;i++) {
            int h=4+(int)(12*Math.Abs(Math.Sin(_time*5+i*1.7)));
            Bar(edge-58+i*6,y+29-h,h,Teal,3);
        }
    }
    void DrawRadio()
    {
        ResetBindings(false);
        _escape=ToggleRadio;
        var prefs=_radio.Choices;
        var station=_radio.Station;
        var channel=_radio.Library[prefs.Station];
        Fill(Full,Opacity(Dark,.72));
        Fill(R(375,147,850,606),ColorOf("6f4932"),15,22);
        Fill(R(383,155,834,590),Coal,10);
        Text("Bellflower",420,171,46,Cream,Script);
        Right("S O U T H E R N    C A L I F O R N I A     /     A M",676,190,501,17,Amber,Bold);
        Fill(R(417,243,766,94),Dark,6,3);
        RuleAt(444,300,712,Gold,1);
        for(int i=0;i<=50;i++) {
            double x=445+14.2*i;
            int h=i%5==0?25:i%2==0?14:8;
            Bar(x,301,h,Gold,i%5==0?2:1);
            if(i%5==0)Centered((550+i*20).ToString(),x-30,258,60,19,Cream,Type);
        }
        double needle=445+(station.Frequency-550)*.71;
        Bar(needle-3,285,47,Opacity(Alert,.35),8);
        Bar(needle,285,47,Alert,3);
        for(int i=0;i<RadioPlayer.Stations.Length;i++) {
            int index=i;
            var preset=RadioPlayer.Stations[i];
            int x=418+260*i;
            Button(R(x,353,244,53),$"{preset.Call}    {preset.Frequency}",()=>Preset(index),GroupKeys[i],active:i==prefs.Station,id:preset.Call,size:22);
            Centered(preset.Genre,x,414,244,18,i==prefs.Station?Teal:Faint,Medium);
        }
        RuleAt(420,451,760);
        var song=Listening?_radio.Current:null;
        Text(channel.Count==0?"No tracks found":song?.Title??(prefs.Volume==0?"Volume muted":"Radio off"),422,463,30,Cream,Bold,533);
        Text(song?.Artist??_radio.Label,423,505,22,Gold,Medium,530);
        Button(R(973,477,208,50),"Next track",song==null?null:()=>RadioKey(Key.F5),Key.F5);
        RuleAt(420,550,760);
        string State(bool on)=>on?"On":"Off";
        Button(R(418,569,367,51),"Outside races     "+State(prefs.Music),()=>Power(false),InCar?Key.None:Key.F3,active:prefs.Music,id:"Outside races");
        Button(R(814,569,367,51),"During races     "+State(prefs.Racing),()=>Power(true),InCar?Key.F3:Key.None,active:prefs.Racing,id:"During races");
        void Volume(int n) {prefs.Volume=Math.Clamp(prefs.Volume+5*n,0,100);SaveRadio();}
        Text("Volume",420,648,22,Cream,Medium);
        Button(R(503,642,49,45),"−",()=>Volume(-1),id:"Radio quieter",size:29);
        Meter(570,660,214,prefs.Volume*.01,Amber,9);
        Button(R(801,642,49,45),"+",()=>Volume(1),id:"Radio louder",size:29);
        Text(prefs.Volume+"%",867,648,22,Cream,Bold);
        Button(R(974,641,207,48),"Done",ToggleRadio,Key.Escape,true);
        Shortcut(Key.Minus,()=>Volume(-1));
        Shortcut(Key.Equal,()=>Volume(1));
        Text(_pad?"Use the D-pad to choose a control. Press A to select.":"F3   Power         F4   Next station         F5   Next track         − / +   Volume",422,703,18,Faint,Medium,760);
    }
}
