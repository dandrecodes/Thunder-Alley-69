using Godot;
using static Bellflower.Shop;
namespace Bellflower;

public partial class Main
{
    int _paintTarget;
    bool _respray;
    static readonly string[] PaintZones=["Body","Roof","Seats"];
    static readonly string[] Liveries=["Plain","Twin stripes","Side stripe","Tail band","Door panels","Two-tone quarters"];
    void BodyShop()
    {
        _repairMode=false;
        _trial=Owned.Preview();_respray=false;_paintTarget=0;
        var bay=Workshop(_trial);
        bay.Yaw=1.08f;bay.Offset=.32f;bay.Framing=1.41f;
        SetPage(Page.Paint);bay.Update(0,true);
    }
    void NewFinish()
    {
        var bay=_garage!;
        _trial.Patina=_respray?0:Owned.Patina;
        _trial.RoadDirt=_respray?0:Owned.RoadDirt;
        _trial.WetSeconds=_respray?0:Owned.WetSeconds;
        bay.Put(_trial,false);
        bay.Update(0,true);
    }
    int PricePaint()=> (_respray||_trial.Finish!=Owned.Finish?(_trial.Finish=="767477"?20:65):0)
        +(_trial.Roof!=Owned.Roof?19:0)+(_trial.Trim!=Owned.Trim?26:0)
        +(_trial.Livery!=Owned.Livery?14:0)+(_trial.Scoop!=Owned.Scoop?15:0)+(_trial.Blackout!=Owned.Blackout?9:0);
    void DrawPaint()
    {
        if(_repairMode){DrawRepairs();return;}
        ShopHeader("Paint and trim",Owned.Model.Title+"   /   Preview");
        for(int i=0;i<3;i++) {
            int zone=i;
            Button(R(1061+i*163,155,153,47),PaintZones[i],()=>{
                _paintTarget=zone;
                _garage!.Passenger=zone==2;
                if(zone==1)_garage.Elevation=.32f;
                else _garage.Elevation=.137f;
            },GroupKeys[i],active:zone==_paintTarget);
        }
        var shade=_paintTarget switch {0=>_trial.Finish,1=>_trial.Roof,_=>_trial.Trim};
        for(int i=0;i<Career.Paints.Length;i++) {
            var (name,hex)=Career.Paints[i]; int index=i;
            Rect2 b=R(1061+i%4*123,227+i/4*68,112,55);
            bool hot=Hit(b,name,()=>{
                var col=Career.Paints[index].Color;
                switch(_paintTarget) {
                    case 0:_trial.Finish=col;_respray=true;break;
                    case 1:_trial.Roof=col;break;
                    default:_trial.Trim=col;break;
                }
                NewFinish();
            });
            Color paint=ColorOf(hex);
            if(hot||shade==hex)Fill(b.Grow(3),hot?Cream:Amber,6);
            Fill(b,paint,4);
            RuleAt(b.Position.X+4,b.Position.Y+4,b.Size.X-8,new(1,1,1,.28f),2);
            var ink=paint.Luminance>.5f?Dark:Cream;
            Centered(name,b.Position.X+5,b.Position.Y+18,b.Size.X-10,18,ink,Medium);
        }
        Text("PATTERN",1062,528,22,Amber,Bold);
        void Change(int n){_trial.Livery=Wrap(_trial.Livery+n,_trial.ModelId=="210"?Liveries.Length:Liveries.Length-1);NewFinish();}
        Button(R(1212,517,51,50),"‹",()=>Change(-1),id:"Previous stripe",size:30);
        Centered(Liveries[_trial.Livery],1269,528,211,23,Cream,Medium);
        Button(R(1490,517,51,50),"›",()=>Change(1),id:"Next stripe",size:30);_turn=Change;
        Button(R(1061,592,235,51),_trial.Scoop?"Remove scoop":"Hood scoop",()=>{_trial.Scoop=!_trial.Scoop;NewFinish();},Key.H,active:_trial.Scoop);
        Button(R(1308,592,232,51),_trial.Blackout?"Restore chrome":"Black trim",()=>{_trial.Blackout=!_trial.Blackout;NewFinish();},Key.K,active:_trial.Blackout);
        Button(R(1061,658,479,51),_respray?"Fresh paint":"Respray in the same color",()=>{_respray=true;NewFinish();},Key.F,active:_respray);
        int price=PricePaint();
        int duration=price==0?0:_respray||_trial.Finish!=Owned.Finish||_trial.Roof!=Owned.Roof?180:45;
        Text(price>_game.Cash?"Short "+Money(price-_game.Cash):duration>0?"Total    /    "+Career.Duration(duration):"Total",1063,735,23,Faint,Medium,269);
        Right(Money(price),1320,728,219,30,Gold,Bold);
        void Pay()
        {
            if(price>_game.Cash)return;
            _game.Cash-=price;
            _game.Spend(duration);
            var c=Owned;c.Finish=_trial.Finish;c.Roof=_trial.Roof;c.Trim=_trial.Trim;
            c.Scoop=_trial.Scoop;c.Livery=_trial.Livery;c.Blackout=_trial.Blackout;c.Patina=_trial.Patina;
            if(_respray)c.RoadDirt=0;
            Save();Home();Tell(price>0?"Paint and trim updated.":"Back in the garage.");
        }
        Button(R(1061,789,481,59),"Apply changes",price>_game.Cash?null:Pay,Key.Enter,price<=_game.Cash);
        BackButton(Home,"Discard",26,825,180);
        Cmd(219,825,157,"Reset",Key.R,BodyShop);
        Cmd(390,825,223,_garage!.Spinning?"Stop turn":"Turn car",Key.Space,()=>_garage.Spinning=!_garage.Spinning);
        if(price==0)Cmd(626,825,232,"Body repairs",Key.X,BodyRepairs);
    }
}
