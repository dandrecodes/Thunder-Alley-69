namespace Bellflower;

// One start and one upshift on the real strip. The drill never enters the
// career's race, settlement or time-slip paths.
public sealed class ClutchLesson
{
    public enum Outcome { Running, RedLight, Missed, Early, Late, Clean, Stopped }
    public Race Race { get; }
    public bool Guided { get; }
    public bool Loaner { get; }
    public Outcome Result { get; private set; }
    public bool AtMark { get; private set; }
    public bool ClutchDown { get; private set; }
    public bool WaitingForInput { get; private set; }
    public bool WrongGear { get; private set; }

    public ClutchLesson(Career game, bool guided)
    {
        Guided=guided;
        var car=game.Active!;
        Loaner=car.Auto || !car.Running;
        if(Loaner)car=Car.Create(Catalogue.Models["mustang"]);
        var entry=game.Solo(Route.Harbor,true);
        entry.StartPeriod=game.Period;
        Race=new Race(car,entry,null,game.Day);
    }

    public void Tick(InputState input)
    {
        if(Result!=Outcome.Running)return;
        ClutchDown=input.Clutch;
        WaitingForInput=false;
        var d=Race.Player;
        if(!Race.IsStaged) {
            if(!ClutchDown || input.Gas<=.091)return;
            Race.Stage();
        }
        if(d.Started && d.Gear==1) {
            if(input.Shift<0)WrongGear=true;
            // Keep the engine and road at the shift point while the learner
            // finds the keys. The second attempt can run at normal speed.
            AtMark=Guided && d.Rpm>=d.BestShift-75;
            if(Guided && (AtMark || ClutchDown) && input.Shift<=0) {
                WaitingForInput=true;
                return;
            }
        }
        if(Guided && d.Gear>1 && ClutchDown) {
            WaitingForInput=true;
            return;
        }
        // Once second is selected, finish that change before accepting another.
        if(d.Gear>1)input=input with { Shift=0 };
        Race.Tick(input,ShiftMode.Clutch,false,false,launchAssist:false);
        if(d.Red)Result=Outcome.RedLight;
        else if(d.MissTimer>0)Result=Outcome.Missed;
        else if(d.Gear>=2) {
            AtMark=false;
            if(!ClutchDown && d.ShiftTime<=0)
                Result=Math.Abs(d.LastChange-d.BestShift)<245?Outcome.Clean:
                    d.LastChange<d.BestShift?Outcome.Early:Outcome.Late;
        } else if(d.RevTime>.65)Result=Outcome.Late;
        if(Race.PlayerDone)Result=Outcome.Stopped;
    }
}
