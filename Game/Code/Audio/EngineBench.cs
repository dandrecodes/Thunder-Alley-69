using Godot;
using static Bellflower.Shop;

namespace Bellflower;

// A standalone listening room. All cars and parts here are disposable copies.
public partial class EngineBench : Control
{
    readonly EngineAudio _sound = new() { Name = "EngineAudio" };
    readonly List<Button> _views = [];
    readonly Camera3D _camera = new() { Current = true, Near = .012f, Far = 160 };
    readonly Node3D _stage = new();
    readonly Color _ivory = ColorOf("ffeed4"), _gold = ColorOf("ffb556"), _subtle = ColorOf("a7b5bc");
    Font _title = null!, _display = null!, _body = null!;
    Button _rev = null!, _run = null!, _mute = null!, _build = null!;
    OptionButton _cars = null!, _engines = null!;
    Model[] _models = [];
    EngineSpec[] _motors = [];
    CarModel? _model;
    Drive _drive = null!;
    EngineMic _mic;
    int _upgrade;
    double _rpm, _gas, _clock, _stageTime;
    bool _running, _muted, _closing, _onePass, _autoQuit;
    float _peakDb = -100;

    public override void _Ready()
    {
        Catalogue.Load(Godot.FileAccess.GetFileAsString("res://Data/engines.txt"),
            Godot.FileAccess.GetFileAsString("res://Data/vehicles.txt"));
        GetWindow().Title = "Thunder Alley ’69  /  Engine test";
        _autoQuit = GetTree().AutoAcceptQuit;
        GetTree().AutoAcceptQuit = false;
        AddChild(_sound);
        AddChild(_stage);
        _stage.AddChild(_camera);
        var world = Atmosphere.Sky(_stage, Light.Day, true);
        world.BackgroundMode = Godot.Environment.BGMode.Color;
        world.BackgroundColor = ColorOf("283441");
        world.AmbientLightEnergy = .51f;
        world.BackgroundEnergyMultiplier = .63f;
        world.SsrEnabled = false;
        Box(_stage, Map("concrete_floor_worn_02", 3, "343f47"), V(0,-.06,0), V(70,.12,70));
        Spot(_stage, V(-3.7,5,3.1), V(0,.45,0), "fff1dc", 5.1, 14, 49).LightSpecular = .48f;
        Spot(_stage, V(4.5,4,-1.8), V(0,.75,0), "c4e6ff", 6.3, 15, 46).LightSpecular = .19f;
        Spot(_stage, V(-1,3,-3.4), V(0,.74,-1), "ffe0bd", 2.6, 9, 52).LightSpecular = .55f;
        _title = Typeface("Yellowtail-Regular");
        _display = Typeface("BarlowCondensed-Bold");
        _body = Typeface("BarlowSemiCondensed-SemiBold");
        Controls();
        _models = Catalogue.Models.Values.OrderBy(m => m.Year).ThenBy(m => m.Title).ToArray();
        foreach (var model in _models) _cars.AddItem(model.Title);
        var args = OS.GetCmdlineUserArgs();
        _onePass = args.Contains("--pass");
        var id = args.FirstOrDefault(Catalogue.Models.ContainsKey) ?? "charger";
        SelectCar(Array.FindIndex(_models, m => m.Id == id));
    }

    void SelectCar(int index)
    {
        _cars.Select(index);
        var model = _models[index];
        _motors = Catalogue.Engines.Values.Where(e => Catalogue.Accepts(model, e))
            .OrderBy(e => e.Id != model.EngineId).ThenBy(e => e.Cubes).ThenBy(e => e.HP).ToArray();
        _engines.Clear();
        foreach (var engine in _motors) _engines.AddItem(engine.Label);
        _engines.Select(0);
        _upgrade = 0;
        Rebuild();
    }

    void Rebuild()
    {
        var engine = _motors[_engines.Selected];
        _upgrade %= BenchBuild.Count(engine);
        var car = BenchBuild.Create(_models[_cars.Selected], engine, _upgrade);
        _model?.Root.QueueFree();
        _model = new(_stage, car);
        _drive = new(car, Course.Get(Route.Harbor), -3, false);
        _rpm = _drive.Setup.Idle;
        _gas = 0;
        _running = false;
        _rev.Disabled = false;
        _run.Text = "Run ¼ mile    Enter";
        _build.Text = _upgrade switch {
            0 => "Stock", 1 => "Long-tube headers",
            2 => engine.Cylinders == 8 ? "Race cam + cutouts" : "Race cam",
            _ => "6-71 blower"
        };
        View(_mic);
    }

    void View(EngineMic mic)
    {
        _mic = mic;
        var m = _model!;
        m.Pose(mic == EngineMic.EngineBay ? 1 : 0);
        Vector3 eye, target;
        float fov;
        if (mic == EngineMic.Cabin) {
            eye = m.Driver; target = eye + V(.04,-.36,-1); fov = 76;
        } else if (mic == EngineMic.EngineBay) {
            eye = V(-.38, m.Belt+1.05, m.EngineZ-1.25);
            target = V(0, m.Belt-.32, m.EngineZ); fov = 43;
        } else {
            eye = V(-4.12,1.55,6.22);
            target = V(.31,m.Model.Height*.0127-.28,.41);
            fov = (float)Math.Max(m.Model.Length * .0254 * 4.4 + 5.8, m.Model.Height * .49);
        }
        _camera.Position = eye;
        _camera.LookAt(target);
        _camera.Fov = fov;
        for (int i = 0; i < _views.Count; i++) _views[i].ButtonPressed = i == (int)mic;
    }

    void ToggleRun()
    {
        _running = !_running;
        _rev.Disabled = _running;
        _run.Text = _running ? "End run    Enter" : "Run ¼ mile    Enter";
        if (_running) {
            _drive = new(_model!.Car, Course.Get(Route.Harbor), -3, false) { Rpm = _rpm };
            _stageTime = .75;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        _clock += delta;
        if (_running) {
            if (_stageTime > 0) {
                _stageTime -= delta;
                _drive.Stage(new(1), delta);
            } else {
                if (!_drive.Started) _drive.Leave(0);
                _drive.Tick(new(1), delta);
            }
            _rpm = _drive.Rpm;
            _gas = _drive.Gas;
            if (_drive.Finished || _drive.Failed) ToggleRun();
        } else {
            bool rev = _rev.ButtonPressed || Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Space);
            _gas = Mathf.MoveToward(_gas, rev ? 1 : 0, delta * (rev ? 2.9 : 6));
            var d = _drive.Setup;
            double target = d.Idle + (d.Limit - d.Idle) * _gas;
            _rpm += (target - _rpm) * (1 - Math.Exp(-delta * (target > _rpm ? 3.2 : 1.65)));
        }
        if (_muted) _sound.Silence();
        else if (_running) _sound.Follow(_drive, _mic);
        else _sound.Rev(_drive.Setup, _rpm, _gas, _mic);
    }

    public override void _Process(double delta)
    {
        if (_onePass && !_closing) {
            _peakDb = Math.Max(_peakDb, AudioServer.GetBusPeakVolumeLeftDb(0, 0));
            if (_clock > 1 && !_running && !_drive.Started) ToggleRun();
            if (_drive.Finished || _drive.Failed || _sound.Failure != null || _clock > 60) {
                GD.Print($"{_drive.Car.Model.Title}   {_drive.Elapsed:F2} s   {_drive.Gear} gears   peak {_peakDb:F1} dB   {_sound.Underruns} skips");
                bool ok = _drive.Finished && _sound.Streaming && _sound.Underruns == 0 && _peakDb is > -40 and < 0;
                ClosePreview(ok ? 0 : 1);
            }
        }
        _model!.Animate(0,0,0,0,(float)_rpm, _running ? (float)_drive.Mph : 0,
            (float)_drive.Water, false, delta, _drive.Setup, _gas, _muted ? 0 : _sound.TakeMisfires());
        QueueRedraw();
    }

    void ClosePreview(int code)
    {
        if (_closing) return;
        _closing = true;
        SetPhysicsProcess(false);
        _sound.Silence();
        // Allow the last fade and the mixer's deferred playback cleanup to finish.
        var tree = GetTree();
        tree.CreateTimer(.35).Timeout += () => tree.Quit(code);
    }

    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest) ClosePreview(0);
    }

    public override void _ExitTree() => GetTree().AutoAcceptQuit = _autoQuit;

    void ToggleMute()
    {
        _muted = !_muted;
        _mute.Text = _muted ? "Unmute   M" : "Mute   M";
    }

    public override void _UnhandledKeyInput(InputEvent @event)
    {
        if (@event is not InputEventKey { Pressed: true, Echo: false } key) return;
        switch (key.Keycode) {
            case Key.Left: SelectCar((_cars.Selected + _models.Length - 1) % _models.Length); break;
            case Key.Right: SelectCar((_cars.Selected + 1) % _models.Length); break;
            case Key.E: _engines.Select((_engines.Selected + 1) % _motors.Length); Rebuild(); break;
            case Key.B: _upgrade++; Rebuild(); break;
            case Key.C: View((EngineMic)(((int)_mic + 1) % 3)); break;
            case Key.M: ToggleMute(); break;
            case Key.Enter: ToggleRun(); break;
            case Key.Escape: ClosePreview(0); break;
        }
    }

    T Place<T>(T button, int x, int y, int w, bool accent = false) where T : Button
    {
        AddChild(button);
        button.Position = new(x, y);
        button.Size = new(w, 56);
        button.FocusMode = FocusModeEnum.None;
        button.ClipText = true;
        button.MouseDefaultCursorShape = CursorShape.PointingHand;
        button.AddThemeFontOverride("font", _body);
        button.AddThemeFontSizeOverride("font_size", 23);
        foreach (var state in new[] { "normal", "hover", "pressed", "hover_pressed" }) {
            bool active = state.Contains("pressed") || accent;
            var color = active ? (state.Contains("hover") ? ColorOf("ffca7a") : _gold)
                : ColorOf(state == "hover" ? "344651" : "1e2b35");
            var box = new StyleBoxFlat { BgColor = color, ContentMarginLeft = 15, ContentMarginRight = 15 };
            box.SetCornerRadiusAll(5);
            button.AddThemeStyleboxOverride(state, box);
            button.AddThemeColorOverride(state == "normal" ? "font_color" : "font_" + state + "_color",
                active ? ColorOf("101a20") : _ivory);
        }
        return button;
    }

    void Controls()
    {
        string[] labels = ["Outside", "Engine bay", "Cabin"];
        for (int i = 0; i < labels.Length; i++) {
            var mic = (EngineMic)i;
            var toggle = Place(new Button { Text = labels[i], ToggleMode = true }, 930 + i*150, 38, 146);
            toggle.Pressed += () => View(mic);
            _views.Add(toggle);
        }
        _mute = Place(new Button { Text = "Mute   M" }, 1400, 38, 146);
        _mute.Pressed += ToggleMute;
        _cars = Place(new OptionButton { FitToLongestItem = false }, 54, 799, 363);
        _cars.ItemSelected += i => SelectCar((int)i);
        _engines = Place(new OptionButton { FitToLongestItem = false }, 429, 799, 390);
        _engines.ItemSelected += _ => Rebuild();
        _build = Place(new Button(), 831, 799, 230);
        _build.Pressed += () => { _upgrade++; Rebuild(); };
        _rev = Place(new Button { Text = "Hold to rev    W" }, 1097, 799, 212, true);
        _run = Place(new Button(), 1321, 799, 225);
        _run.Pressed += ToggleRun;
    }

    public override void _Draw()
    {
        void Text(Font font, int size, int x, int y, string value, Color color) =>
            DrawString(font, new(x,y), value, HorizontalAlignment.Left, -1, size, color);
        var dark = ColorOf("0b141c");
        var clear = new Color(dark, 0);
        DrawPolygon([new(0,0),new(1600,0),new(1600,188),new(0,188)], [dark,dark,clear,clear]);
        DrawPolygon([new(0,558),new(1600,558),new(1600,712),new(0,712)], [clear,clear,dark,dark]);
        DrawRect(new(0,712,1600,188), dark);
        Text(_title, 54, 52, 82, "Thunder Alley ’69", _ivory);
        Text(_display, 24, 405, 74, "ENGINE TEST", _gold);
        var setup = _drive.Setup;
        string name = _drive.Car.Model.Title;
        int fontSize = (int)(57 * Math.Min(1, 800 / _display.GetStringSize(name, fontSize: 57).X));
        Text(_display, fontSize, 54, 707, name, _ivory);
        string info = $"{setup.E.Short}    /    {setup.Horsepower} hp    /    {_drive.Car[Slot.Exhaust].Spec.Name}";
        Text(_body, 25, 56, 744, _sound.Failure ?? info, _subtle);
        string state = _muted ? "MUTED" : !_sound.Streaming ? "LOADING" : !_running ? "NEUTRAL"
            : !_drive.Started ? "STAGED" : $"GEAR {_drive.Gear}    /    {_drive.Mph:F0} MPH";
        Text(_display, 27, 900, 705, state, _ivory);
        DrawString(_display, new(1280,707), $"{_rpm:N0}", HorizontalAlignment.Right, 192, 55,
            _rpm > setup.Redline ? ColorOf("ff7459") : _gold);
        Text(_body, 22, 1486, 706, "RPM", _subtle);
        for (int i=0; i<72; i++) {
            double rpm = i / 72.0 * setup.Limit;
            var color = rpm >= setup.Redline ? ColorOf("ff654f") : _gold;
            DrawRect(new(900+9*i,725,7,16), rpm < _rpm ? color : color.Darkened(.73f));
        }
        Text(_display, 19, 55, 787, "CAR    /    LEFT OR RIGHT", _subtle);
        Text(_display, 19, 430, 787, "ENGINE    /    E", _subtle);
        Text(_display, 19, 832, 787, "BUILD    /    B", _subtle);
        Text(_display, 19, 1098, 787, "THROTTLE", _subtle);
        Text(_display, 19, 1322, 787, "AUTOMATIC RUN", _subtle);
    }
}
