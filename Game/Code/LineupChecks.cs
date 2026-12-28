using Godot;

namespace Bellflower;

public partial class Main
{
    void LineupChecks()
    {
        _game.Opened=true;
        _game.Buy(_game.Ads[0]);
        Home();
        int[] Visitors()=>new DriveIn(_game).Lineup().Where(DriveIn.IsGuest).ToArray();
        var first=Visitors();
        int guest=first[0];
        string name=_game.Driver(guest).Name;
        int cash=_game.Cash;
        Entry? negotiated=null;
        Step("",Orbit,20);
        Step("FirstOffer",()=>{
            Expect(_screen==Page.Orbit&&_rival==0&&_lot?.Featured==_game.Driver(0).Car,"Frank brings his Ford");
            _lot!.Update(2.7);
        });
        KeyShot(Key.L,"Lineup");
        Step("",()=>{
            Expect(_lineup!=null&&first.SequenceEqual(_lineup)&&_buttons.Count==16,"All club and guest offers");
            Expect(new DriveIn(_game).Lineup().All(id=>_pictures.ContainsKey("Autos/"+_game.Driver(id).Car.ModelId)),
                "Every driver has a portrait");
        });
        KeyShot(Key.Up);
        Step("",()=>Expect(_focus==name&&_rival==0,"Keyboard focus reaches a visitor without passing"));
        PadPress(JoyButton.DpadDown);
        PadPress(JoyButton.A);
        Step("",()=>Expect(_lineup==null&&_rival==0&&!_lot!.Passing,"Picking the current driver keeps their deal"));
        PadPress(JoyButton.A);
        Step("",()=>Expect(_lineup!=null,"The controller returns to the lineup"));
        KeyShot(Key.Escape);
        KeyShot(Key.N);
        KeyShot(Key.Space);
        Step("",()=>Expect(_rival==4&&_lot?.Featured==_game.Driver(4).Car,"Pass to Denny"));
        PointerClick("See lineup","");
        PointerClick(name,"Passing");
        Step("",()=>{
            Expect(_lot!.Next==guest&&_lineup==null,"Selecting a driver queues the right car");
            _lot.Update(7);
        });
        Until("selected guest",()=>_rival==guest);
        Step("Guest",()=>{
            _lot!.Update(2.8);
            Expect(_lot.Featured==_game.Driver(guest).Car&&!_terms.Ladder&&_terms.Opponent==guest,"Guest brings the advertised car");
        });
        KeyShot(Key.B);
        KeyShot(Key.Key1);
        KeyShot(Key.D);
        KeyShot(Key.E);
        Step("",()=>negotiated=_terms);
        KeyShot(Key.L);
        KeyShot(Key.L);
        KeyShot(Key.F);
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Orbit&&_rival==guest&&_terms==negotiated,"Parts detour keeps the same offer"));
        KeyShot(Key.I);
        Step("Inspection",()=>{_lot!.Update(.8);Expect(_lot.Inspecting&&_lot.Featured==_game.Driver(guest).Car,"Guest inspection");});
        KeyShot(Key.Escape);
        KeyShot(Key.E,"GuestEntry");
        KeyShot(Key.Escape);
        Step("",()=>Expect(_screen==Page.Orbit&&_rival==guest&&_terms==negotiated&&_answer!=""&&
            _game.OrbitVisits==1&&_game.Cash==cash&&_game.Guests.Count==0,"Looking around preserves the counteroffer"));
        KeyShot(Key.E);
        KeyShot(Key.Enter,"GuestRace",22);
        Step("",()=>{
            Expect(_race?.Other?.Car==_game.Driver(guest).Car,"The selected guest actually races");
            AdvanceTo(170);
        },1);
        Until("guest race result",()=>_screen==Page.Finish);
        Step("Result",()=>{
            var loaded=_store.Load()!;
            Expect(loaded.Guests.Count==1&&loaded.Driver(guest).Meetings==1&&loaded.Standings.Sum()==0,
                "A guest race saves without changing the club ladder");
        });
        KeyShot(Key.E,"Rematch",20);
        Step("",()=>Expect(_rival==guest&&_game.OrbitVisits==1&&_screen==Page.Orbit,"A rematch keeps the guest"));
        KeyShot(Key.G,"",15);
        KeyShot(Key.M);
        KeyShot(Key.O,"",24);
        KeyShot(Key.L,"NextVisit");
        Step("",()=>Expect(_game.OrbitVisits==2&&_lineup?.Length==3&&!_lineup.Intersect(first).Any()&&
            DriveIn.IsGuest(_rival),"Return to the Orbit for a new lineup"));
        KeyShot(Key.Escape);
        KeyShot(Key.G,"",15);
        Step("",()=>{_game.Standings[0]=4;_game.Standings[1]=4;Orbit();},20);
        KeyShot(Key.L,"Invitational");
        Step("",()=>Expect(_rival==12&&_lineup?.Length==4&&_buttons.Count==17,"Vince and all three visitors"));
        KeyShot(Key.Escape);
        if(_args.Contains("--all")) {
            for(int i=0;i<OrbitGuest.All.Length;i++) {
                int id=OrbitGuest.First+i;
                Step("",()=>{Approach(id);_lot!.Update(2.8);},3);
                Step("Visitor-"+OrbitGuest.At(id).Model,()=>Expect(_lot!.Featured==_game.Driver(id).Car&&
                    _terms.Opponent==id&&_buttons.Any(b=>b.Key==Key.L),"Guest car and controls"),2);
            }
        }
        Step("",()=>GD.Print("ORBIT lineup passed, race and rematch with ",name,", three fresh guests on return."));
    }
}
