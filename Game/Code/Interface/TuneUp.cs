using Godot;
using static Bellflower.Shop;

namespace Bellflower;
public partial class Main
{
    float _freeRpm;
    double _testRev;
    int _setting;
    Car _trial=null!;

    static readonly string[] Controls=["Idle mixture","Ignition timing","Idle speed","Tire pressure","Launch rpm","Shift point"];
    static readonly string[] Descriptions=[
        "Adjust both idle screws together. Look for strong, steady vacuum and light tan plugs.",
        "Advance in small steps. Back off if you hear knock under load.",
        "Set a steady idle. A long-duration cam likes a little more speed.",
        "Lower rear pressure can help off the line. Too little hurts cornering.",
        "Raise the launch speed if the car bogs. Lower it if the tires spin.",
        "Aim for the amber mark. Assisted shifts come early. Automatics use the set point."
    ];
    bool _ranTest;
    void TuneUp()
    {
        if(!Owned.Running){Tell(Owned.Issue);return;}
        _trial=Owned.Preview();
        _setup=new(_trial);_freeRpm=(float)_setup.Idle;_testRev=0;_setting=0;_ranTest=false;
        SetPage(Page.Tune);
        var bay=Workshop(Owned);
        bay.Select(Viewpoint.Carburetor,null,true);bay.Offset=.135f;bay.Distance=1.126f;bay.Update(0,true);
    }
    void ReadSetting(int i)
    {
        _setting=Wrap(i,Controls.Length);
        var view=_setting switch{1=>Viewpoint.Ignition,2 or 0=>Viewpoint.Carburetor,3=>Viewpoint.RearWheel,_=>Viewpoint.Engine};
        var bay=_garage!;
        if(view!=bay.View) {bay.Select(view,null,view!=Viewpoint.Engine);bay.Distance=1.135f;}
    }
    string Value(int i)
    {
        var a=_trial.Tune;
        return i switch {
            0=>(1.5+a.Mixture*.125).ToString("0.###")+" turns",
            1=>$"{a.Timing}° BTDC", 2=>$"{a.Idle} rpm",3=>$"{a.Pressure} psi",4=>$"{a.Launch:N0}",
            _=>$"{a.Shift:N0}"
        };
    }
    void ChangeSetting(int n)
    {
        Tune a=_trial.Tune;
        switch(_setting) {
            case 0:a.Mixture=Math.Clamp(a.Mixture+n,-8,10);break;
            case 1:a.Timing=Math.Clamp(a.Timing+n,0,24);break;
            case 2:a.Idle=Math.Clamp(a.Idle+n*25,450,1250);break;
            case 3:a.Pressure=Math.Clamp(a.Pressure+n,15,42);break;
            case 4:a.Launch=Math.Clamp(a.Launch+n*100,950,(int)(_setup.Redline*.84));break;
            case 5:a.Shift=Math.Clamp(a.Shift+n*100,2100,(int)_setup.Redline);break;
        }
        _setup=new(_trial);
        _sounds.Play(Cue.TuningKnobClick);
    }
    (Dyno? Setup,float Rpm,float Gas,int Misfires) UpdateWorkbench(double delta)
    {
        if(_screen!=Page.Tune)return default;
        float gas=(float)Math.Clamp(Math.Max(Held(Key.W)||_time<_testRev?1:0,ControlAxis(JoyAxis.TriggerRight)),0,1);
        float target=(float)(_setup.Idle+gas*(_setup.Redline*.878-_setup.Idle));
        _freeRpm=Mathf.Lerp(_freeRpm,target,(float)(1-Math.Exp(-delta*(gas>.1?3.7:1.93))));
        float flutter=(float)(_setup.Stumble*122*Math.Sin(_time*14)+_setup.Misfire*78*Math.Sin(_time*27));
        float rpm=_freeRpm+flutter;
        if(_dialog!=null)_engine.Silence();
        else _engine.Rev(_setup,rpm,gas,EngineMic.EngineBay);
        return (_setup,rpm,gas,_engine.TakeMisfires());
    }
    void VacuumDial(Vector2 at,double reading)
    {
        Color rim=ColorOf("67503d"),paper=ColorOf("f2dfb9"),black=ColorOf("211e1a");
        float r=156;
        DrawCircle(at+P(7,11),r+5,new Color(0,0,0,.34f));
        DrawCircle(at,r+4,Dark);
        DrawCircle(at,r,rim);
        DrawArc(at,r-2,3.1f,5.93f,58,ColorOf("ceab82"),4,true);
        DrawCircle(at,r-10,black);
        DrawCircle(at,r-18,paper);
        DrawArc(at,r-17,0,Mathf.Tau,96,ColorOf("ab8964"),3,true);
        for(int i=0;i<=60;i++) {
            bool major=i%10==0;
            var u=Vector2.FromAngle(Rad(135+i*4.5));
            DrawLine(at+u*130,at+u*(major?110:i%2==0?118:122),black,major?3:1.5f,true);
            if(major){
                var q=at+u*92;
                Centered((i/2).ToString(),q.X-23,q.Y-17,46,27,black,Bold);
            }
        }
        Centered("VACUUM",at.X-64,at.Y+42,128,23,black,Bold);
        Centered("IN. HG",at.X-56,at.Y+71,112,16,Ink,Bold);
        var needle=Vector2.FromAngle(Rad(135+Math.Clamp(reading,0,30)*9));var side=needle.Orthogonal();
        DrawColoredPolygon([at+side*6-needle*26,at+needle*126,at-side*6-needle*26],Pencil);
        DrawCircle(at,12,black);DrawCircle(at,7,rim);DrawCircle(at+P(-2,-2),3,Cream);
    }
    void DrawTune()
    {
        var setup=_setup;
        var a=_trial.Tune;
        double throttle=Math.Clamp((_freeRpm-setup.Idle)/(setup.Redline*.75),0,1);
        double vacuum=Math.Clamp(setup.Vacuum*(1-throttle*.76)+Math.Sin(_time*18)*(.066+setup.Stumble*4.42)+Math.Sin(_time*8)*setup.Stumble*1.932,0,30);
        Plaque(Controls[_setting],setup.Diagnosis,26,25,568);
        Fill(R(1136,22,438,778),Coal,7,9);
        Text("Tune-up",1160,45,38,Cream,Bold);
        Right($"{setup.Horsepower} hp",1345,47,202,35,Gold,Bold);
        Text(Owned.Model.Title,1161,100,21,Faint,Medium,275);
        Right(_game.Time,1440,99,105,21,Gold,Medium);
        RuleAt(1160,143,387);
        for(int i=0;i<Controls.Length;i++) {
            int n=i;float y=160+i*62;
            var r=R(1151,y,406,54);
            bool hover=Hit(r,Controls[i],()=>ReadSetting(n),GroupKeys.ElementAtOrDefault(i)==Key.None?Key.Key6:GroupKeys[i]);
            if(hover||i==_setting)Fill(r,i==_setting?Active:Over,4);
            else RuleAt(1160,y+55,387);
            Text(Controls[i],1166,y+11,23,i==_setting?White:Cream,Medium,211);
            Right(Value(i),1375,y+11,161,24,i==_setting?Gold:Cream,Bold);
        }
        Button(R(1159,554,188,52),_setting==0?"Leaner":_setting==1?"Retard":"Lower",()=>ChangeSetting(-1),Key.A);
        Button(R(1356,554,192,52),_setting==0?"Richer":_setting==1?"Advance":"Raise",()=>ChangeSetting(1),Key.D);
        Paragraph(Descriptions[_setting],1161,630,381,21,Faint,Body,3);
        Text("Plugs",1161,742,23,Faint,Medium);Right(setup.Plug,1267,741,277,24,setup.Plug=="Light tan"?Teal:Gold,Bold);
        VacuumDial(P(204,571),vacuum);
        Fill(R(26,743,396,57),Panel,5,7);
        Centered($"{vacuum:0.0} in. Hg     /     {_freeRpm:N0} rpm",27,755,394,26,Cream,Bold);
        BackButton(Home,"Discard",26,825,184);
        Cmd(221,825,186,"Factory",Key.R,()=>{_trial.Tune=Tune.Factory(Owned.Engine);_setup=new(_trial);});
        Cmd(418,825,212,"Rev engine",Key.W,()=>{_testRev=_time+.74;_ranTest=true;});
        Cmd(1136,825,169,"Tools",Key.B,()=>{_game.ApplyTune(a);Save();Bench();});
        Cmd(1317,825,257,_game.TuneChanged(a)?"Save tune   /   "+Career.Duration(Career.TuneMinutes):"Save tune",Key.Enter,()=>{_game.ApplyTune(a);Save();Home();Tell("Tune saved.");},true,21);
        Shortcut(Key.Up,()=>ReadSetting(_setting-1));Shortcut(Key.Down,()=>ReadSetting(_setting+1));
        Shortcut(Key.Left,()=>ChangeSetting(-1));Shortcut(Key.Right,()=>ChangeSetting(1));
        Shortcut(Key.A,()=>ChangeSetting(-1));Shortcut(Key.D,()=>ChangeSetting(1));
        _turn=n=>ReadSetting(_setting+n);
        if(!_ranTest)Text("Hold W or RT to listen.",661,835,22,Cream,Medium,396,0,true);
    }
}
