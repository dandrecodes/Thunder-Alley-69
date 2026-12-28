using System.Globalization;
using Godot;
using static Bellflower.Shop;
using System.IO;

namespace Bellflower;

public partial class Main : Control
{
    enum Page { Title, Showroom, CarIndex, Ledger, Seller, PreviewPart, Market, Garage, Fleet, Bench, Work, Tune, Paint, Store, City,
        Orbit, Offer, RivalCar, Board, Entry, Run, Pause, Finish, Book, Help, Options, MyAds, Yard }
    Page _screen=Page.Title,_returnPage=Page.Title;
    Career _game=null!;
    internal int CalendarYear=>_game?.Date.Year??Career.FirstDay.Year;
    GarageStore _store=null!;
    Garage? _garage;
    // The standalone workshop review opens the garage without a career.
    internal int Weather=>_game?.Options.Weather??(_args.Contains("--rain")?2:0);
    Preferences Options=>_game.Options;
    EngineAudio _engine=null!,_foe=null!;
    SoundEffects _sounds=null!;
    bool _review,_qa,_loadFailed;
    FileStream? _assetPack;
    string[] _args=[];
    double _time;
    float _volume;
    readonly FrameBudget _budget=new();
    int _busy;
    string _loading="";
    Action? _deferred;
    bool CanOrbit=>_tip==null&&!_radioOpen&&_dialog==null&&(_table!=null||(_garage?.AtWall!=true&&_screen is Page.Garage or Page.Showroom or Page.Fleet or Page.Seller or Page.Paint or Page.Bench));
    Car Owned=>_game.Active!;
    Car ShowCar=>_game.Active??_game.Ads.First(a=>a.Car!=null).Car!;
    static int Wrap(int i,int n)=>n<=0?0:(i%n+n)%n;
    public override void _Ready()
    {
        // Godot looks up assets using offsets it read at launch. Keep the
        // Windows pack readable but prevent in-place writes and replacement.
        if(OperatingSystem.IsWindows()&&!OS.HasFeature("editor")) {
            string file=Path.ChangeExtension(OS.GetExecutablePath(),".pck");
            if(File.Exists(file)) {
                try { _assetPack=File.OpenRead(file); }
                catch(Exception e) when(e is IOException or UnauthorizedAccessException) {
                    GD.PushWarning("Could not protect the open game files. "+e.Message);
                }
            }
        }
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentCulture=CultureInfo.InvariantCulture;
        Catalogue.Load(Godot.FileAccess.GetFileAsString("res://Data/engines.txt"),Godot.FileAccess.GetFileAsString("res://Data/vehicles.txt"));
        _args=OS.GetCmdlineUserArgs();
        _review=_args.Contains("--models")||_args.Contains("--workshop")||_args.Contains("--drivers");
        if(_review) {
            if(_args.Contains("--workshop"))AddChild(new WorkshopReview());
            else if(_args.Contains("--drivers")) AddChild(new DriverReview());
            else AddChild(new ArtReview());
            return;
        }
        _qa=_args.Contains("--tour");
        _store=new(ProjectSettings.GlobalizePath(_qa
            ? _args.Contains("--wash")?"user://test/wash.json":
                _args.Contains("--tutorials")?"user://test/tutorial-career.json":_args.Contains("--clock")?"user://test/clock.json":
                _args.Contains("--lineup")?"user://test/orbit-lineup.json":"user://test/preview.json"
            : "user://career.json"));
        _game=_qa?Career.New(14):_store.Load()??Career.New();
        if(_qa&&_args.Contains("--rain"))Options.Weather=2;
        _loadFailed=!_qa&&_store.Exists&&!_game.Opened;
        _engine=this.Add(new EngineAudio{Name="PlayerMotor"});
        _foe=this.Add(new EngineAudio{Name="OpponentMotor"});
        _sounds=new(this);
        InitRadio();
        InitTutorials();
        GetWindow().MinSize=new(800,450);
        ApplyOptions();
        Title();
        if(_store.Notice!="")Tell(_store.Notice,8);
        if(_qa)StartTour();
        else if(_args.Contains("--showroom")) OpenShowroom(_args.FirstOrDefault(Catalogue.Models.ContainsKey)??"f100");
        QueueRedraw();
    }
    public override void _ExitTree()
    {
        _trip?.Cancel();
        if(_yard!=null)YardCursor(false);
        ReleaseAssets();
        _assetPack?.Dispose();
        // Finish releasing managed references from previous showroom cars while
        // the renderer can still process queued frees. Only do this at shutdown.
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
    public override void _Notification(int what)
    {
        if(_review || _game==null)return;
        if(what==NotificationApplicationFocusIn && !_qa)_yardFocused=true;
        if(what==NotificationApplicationFocusOut) {
            if(!_qa && _yard!=null) {_yardFocused=false;_yard.Stop();_sounds.StopBuzz();YardCursor(false);}
            if(!_qa)_trip?.Skip();
            _dragging=false;_pressed="";
            if(!_qa && _screen==Page.Run && _tip==null)PauseRun();
        }
        if(what==NotificationWMCloseRequest && _screen==Page.Run)Silence();
        if(what==NotificationWMCloseRequest && _screen==Page.Garage)Save();
    }
    void ApplyOptions()
    {
        _volume=Options.Volume==0?-80:Mathf.LinearToDb(Options.Volume*.01f);
        _engine.VolumeDb=_volume;_foe.VolumeDb=_volume-8;
        _sounds.SetVolume(Options.Volume);
        Atmosphere.Configure(GetViewport(),Options.Quality);
        _budget.Configure(GetViewport(),Options.AdaptiveResolution,Options.Quality);
        if(!_qa) {
            var mode=Options.Fullscreen?Window.ModeEnum.Fullscreen:Window.ModeEnum.Windowed;
            if(GetWindow().Mode!=mode)GetWindow().Mode=mode;
        }
    }
    void Fullscreen() {Options.Fullscreen=!Options.Fullscreen;ApplyOptions();Save();QueueRedraw();}
    void Silence() { _engine.Silence(); _foe.Silence(); }
    bool Save()
    {
        if(_garage!=null&&_garage.DisplaySeconds!=_game.ClockSeconds)_garage.SyncTime(_game);
        if(!_game.Opened || _loadFailed)return false;
        if(_race is {PayoutApplied:false})return true;
        try { _game.RefreshAds();_store.Write(_game);return true; }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException) {
            Tell("Couldn’t save. Keep the game open and check the save folder.",10);
            GD.PushError("Save failed. "+e.Message);return false;
        }
    }
    bool Commit(string result,string text="")
    {
        if(result!="") {Tell(result);return false;}
        if(Save()&&text!="")Tell(text);
        return true;
    }
    void SetPage(Page page)
    {
        CloseTable();
        if(_yard!=null&&page!=Page.Yard)CloseYard();
        if(_lot!=null && page is not (Page.Orbit or Page.Offer or Page.RivalCar or Page.Board or Page.Entry)
            && !(page==Page.Market&&_source==Source.Trunk)) {
            _lot.Root.Free();_lot=null;
        }
        _screen=page;
        _lineup=null;
        _tip=null;
        _radioOpen=false;
        _dragging=false;_focus="";_dialog=null;
        if(page is not (Page.Tune or Page.Run))Silence();
        if(_garage!=null)_garage.Root.Visible=page is not (Page.Run or Page.Pause or Page.Finish or Page.Book or Page.Ledger or Page.Offer);
        ResetBindings();
    }
    void Transition(string note,Action task)
    {
        _loading=note;
        _busy=3;_deferred=task;ResetBindings();
    }
    Garage Workshop(Car car,bool reset=true,bool rebuild=false)
    {
        CloseTable();
        if(_lot!=null){_lot.Root.Free();_lot=null;}
        if(_garage==null)_garage=new Garage(this,car,Options.Quality);
        else if(rebuild||_garage.Car!=car||_garage.Auto.DisplayYear!=CalendarYear)_garage.Put(car,reset);
        else if(reset)_garage.Reset();
        _garage.ShopHistory(_game);
        _garage.Root.Visible=true;
        return _garage;
    }
    void CloseShop()
    {
        if(_garage==null)return;
        _garage.Root.Free();
        _garage=null;
    }
    void Title()
    {
        _location=Place.Home;
        SetPage(Page.Title);
        var bay=Workshop(ShowCar);
        bay.Offset=-.291f;bay.Framing=1.419f;bay.Yaw=.803f;bay.Elevation=.084f;
        bay.Update(0,true);
    }
    void Begin()
    {
        if(_loadFailed) {NewCareer();return;}
        if(!_game.Opened) {_game.Opened=true;Save();}
        Home();
    }
    void NewCareer()
    {
        Confirm("Start a new summer?","You’ll keep a copy of the current career in the History folder. The new garage starts with $725 and no car.","Start over",()=>{
            if(!_qa) {
                try {_store.Archive();}
                catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){Tell("Couldn’t archive the save. Your career is unchanged.");return;}
            }
            var preferences=Options;
            _game=Career.New();_loadFailed=false;_game.Options=preferences;_game.Opened=true;
            Save();Home();
        },true);
    }
    void Home()
    {
        if(_game.Active==null){Ledger();return;}
        if(Depart(Place.Home,Home))return;
        SetPage(Page.Garage);
        Workshop(Owned).Update(0,true);
    }
    void OpenSettings(bool guide=false)
    {
        _returnPage=_screen;
        SetPage(guide?Page.Help:Page.Options);
    }
    void CloseSettings()
    {
        Save();
        if(_returnPage==Page.Title)Title();
        else if(_returnPage==Page.Pause)SetPage(Page.Pause);
        else if(_returnPage==Page.City)City();
        else Home();
    }
    public override void _Process(double delta)
    {
        if(_review || _game==null)return;
        if(_tip==null&&_trip==null)_time+=delta;
        UpdateRadio(delta);
        if(_wash!=null) {
            AdvanceWash(Math.Min(.1,delta));
            if(_qa)TickTour();
            QueueRedraw();return;
        }
        if(_trip!=null) {
            AdvanceTrip(delta);
            QueueRedraw();return;
        }
        if(_busy>0) {
            // Draw one frame of the new scene behind the loading card so its
            // actual materials and pipeline variants are warm before input resumes.
            if(--_busy==1) {var action=_deferred;_deferred=null;action?.Invoke();DrainStream();}
            if(_busy==0) {
                if(_arrival){_arrival=false;_reveal=.17;}
                CheckTutorial();
            }
            QueueRedraw();return;
        }
        if(_reveal>0){_reveal=Math.Max(0,_reveal-delta);QueueRedraw();}
        if(_tip!=null) {
            if(_qa)TickTour();
            return;
        }
        if(_screen is not (Page.Pause or Page.Options or Page.Help))_budget.Tick(delta);
        if(_time>=_until && _toast!=""){_toast="";QueueRedraw();}
        if(_garage!=null&&_garage.Root.Visible) {
            if(_screen==Page.Garage&&_dialog==null&&!_radioOpen)TickGarageClock(delta);
            if(_screen==Page.Title) _garage.Yaw=.833f+(float)Math.Sin(_time*.19)*.074f;
            if(CanOrbit&&_table==null) {
                var pad=PadId;
                var stick=Input.GetJoyAxis(pad,JoyAxis.RightX);
                var vertical=Input.GetJoyAxis(pad,JoyAxis.RightY);
                if(Math.Abs(stick)>.16f||Math.Abs(vertical)>.16f)
                    _garage.Orbit(stick*(float)delta*1.6f,vertical*(float)delta*.83f);
            }
            _garage.Update(Math.Min(.1,delta),engine:UpdateWorkbench(delta));
        }
        if(_yard!=null)TickYard((float)Math.Min(.1,delta));
        UpdateTable(delta);
        _lot?.Update(delta);
        TickMeet();
        UpdateRun(delta);
        UpdateAmbience();
        if(_qa)TickTour();
        if(_screen is Page.Title or Page.Showroom or Page.Garage or Page.Tune or Page.Run or Page.Work or Page.Paint)QueueRedraw();
    }
    public override void _Draw()
    {
        if(_review||_game==null)return;
        ResetBindings(false);
        if(_wash!=null) {DrawWash(_wash);return;}
        if(_trip!=null) {
            Fill(Full,Opacity(Colors.Black,_trip.Black));
            return;
        }
        if(_busy>0) {
            if(_arrival) {Fill(Full,Colors.Black);return;}
            Fill(Full,Dark);
            Centered("Thunder Alley ’69",0,343,1600,92,Amber,Script);
            Centered(_loading,0,500,1600,27,Cream,Medium);
            return;
        }
        CheckTutorial();
        switch(_screen) {
            case Page.Title:DrawTitle();break;
            case Page.Showroom:DrawShowroom();break;
            case Page.CarIndex:DrawCarIndex();break;
            case Page.Options:DrawOptions();break;
            case Page.Help:DrawHandbook();break;
            case Page.Ledger:DrawLedger();break;
            case Page.MyAds:DrawMyAds();break;
            case Page.Seller:DrawSeller();break;
            case Page.PreviewPart:DrawPart();break;
            case Page.Garage:DrawGarage();break;
            case Page.Fleet:DrawFleet();break;
            case Page.City:DrawCity();break;
            case Page.Market:DrawMarket();break;
            case Page.Yard:DrawYard();break;
            case Page.Store:DrawStore();break;
            case Page.Bench:DrawBench();break;
            case Page.Work:DrawWork();break;
            case Page.Tune:DrawTune();break;
            case Page.Paint:DrawPaint();break;
            case Page.Orbit:case Page.RivalCar:case Page.Offer:case Page.Entry:case Page.Board:DrawMeet();break;
            case Page.Run:case Page.Pause:DrawDriving();break;
            case Page.Book:case Page.Finish:DrawResults();break;
        }
        if(_radioOpen)DrawRadio();
        DrawRadioToast();
        if(_dialog!=null)OverlayDialog(_dialog);
        if(_tip is {} tip)DrawTutorial(tip);
        if(_keyboard&&_focus!=""&&_buttons.FirstOrDefault(b=>b.Label==_focus) is {Action:not null} current)
            DrawRect(current.Bounds.Grow(2),Amber,false,2);
        if(_tip==null)DrawMessage();
        if(_reveal>0)Fill(Full,Opacity(Colors.Black,_reveal/.17));
        if(_tip==null&&_pad&&_screen is not (Page.Run or Page.Tune or Page.Work or Page.Yard)) {
            Fill(R(614,872,372,28),Panel);
            Centered("D-PAD   Move      A   Select      B   Back      LB / RB   Turn",618,875,364,16,Cream,Medium);
        }
        Input.SetDefaultCursorShape(_hover!=""?Input.CursorShape.PointingHand:_dragging?Input.CursorShape.Drag:Input.CursorShape.Arrow);
    }
}
