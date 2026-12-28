using Godot;
using static Bellflower.Shop;
namespace Bellflower;
public partial class Main
{
    static readonly (string Label,Viewpoint View,string[] Places)[] Walls=[
        ("Workbench",Viewpoint.ToolWall,["Garage clock","Time slips","Tools","Classifieds","Call the drive-in","Radio"]),
        ("Service bay",Viewpoint.ServiceWall,["Drive-in","Speed shop","Tune up","Work a shift"]),
        ("Parts rack",Viewpoint.PartsWall,["Parts shelf","Racing clubs","Paint","Find a car"])
    ];
    int _wall;
    Action WorkroomAction(string target)=>target switch {
        "Radio"=>ToggleRadio,
        "Garage clock"=>OpenClock,
        "Time slips"=>()=>{
            var best=Garage.PersonalBest(_game);
            Book();
            if(best!=null)_bookIndex=_game.Slips.IndexOf(best);
        },
        "Classifieds" or "Find a car"=>Ledger,
        "Paint"=>BodyShop,
        "Speed shop"=>()=>Store(),
        "Racing clubs" or "Standings"=>Clubs,
        "Drive-in"=>Orbit,
        "Tune up"=>TuneUp,
        "Parts shelf"=>()=>Bench(_game.Shelf.LastOrDefault()?.Slot??_slot),
        "Work a shift"=>StartShift,
        "Call the drive-in"=>()=>{var offer=Listings(Source.Trunk).FirstOrDefault();if(offer==null)Orbit();else StartOffer(offer);},
        _=>()=>Bench()
    };
    void GoToWall(int index)
    {
        _wall=Wrap(index,Walls.Length);
        _garage!.Select(Walls[_wall].View);
        _garage.Update(0,true);
        _focus="";ResetBindings();
    }
    void DrawWorkroom(Garage bay)
    {
        var room=Walls[_wall];
        var camera=bay.Camera;
        CashTag();
        Cmd(306,23,256,SalesLabel,Key.G,()=>Sales(),CallCount>0,size:20);
        void StepAway(){bay.Reset();bay.Update(0,true);}
        for(int i=0;i<room.Places.Length;i++) {
            var name=room.Places[i];
            if(!bay.Objects.TryGetValue(name,out var target))continue;
            var point=camera.UnprojectPosition(target);
            var key=i==5?Key.Key6:GroupKeys[i];
            bool left=point.X>1220;
            var nameWidth=Width(name,21,Medium);
            var offset=P(left?-nameWidth-66:42,-48);
            if(name is "Time slips" or "Call the drive-in" or "Tune up" or "Parts shelf")offset.X=-nameWidth-97;
            if(name is "Classifieds" or "Drive-in" or "Work a shift" or "Paint")offset.Y=38;
            if(name=="Tools")offset.Y=-73;
            if(name=="Radio")offset=P(93,-51);
            if(name=="Call the drive-in")offset=P(-159,-81);
            if(name=="Classifieds")offset=P(41,49);
            if(name=="Time slips")offset=P(22,-47);
            if(name=="Garage clock")offset=P(-256,-85);
            if(name=="Work a shift")offset=P(-188,24);
            if(name=="Find a car")offset=P(66,-63);
            if(name=="Speed shop")offset=P(55,-74);
            if(name=="Racing clubs"){
                offset=P(56,-96);
                var scores=camera.UnprojectPosition(bay.Objects["Standings"]);
                Hit(R(scores.X-95,scores.Y-102,190,204),"Pennants",Clubs);
            }
            var tag=point+offset;
            tag.X=Math.Clamp(tag.X,21,1535-nameWidth);
            tag.Y=Math.Clamp(tag.Y,94,710);
            var rect=R(tag.X-4,tag.Y-8,nameWidth+56,42);
            Action go=WorkroomAction(name);
            if(name=="Call the drive-in" && CallCount>0)go=()=>Sales();
            bool over=Hit(rect,name,go,key);
            over=Hit(R(point.X-20,point.Y-20,40,40),name+" point",go)||over;
            if(name=="Garage clock") {
                over=Hit(R(point.X-82,point.Y-82,164,164),"Clock face",go)||over;
                point+=P(-65,-56);
            }
            var color=over?Amber:Cream;
            DrawLine(point,rect.GetCenter(),Dark,3.2f,true);
            DrawLine(point,rect.GetCenter(),color,1.43f,true);
            DrawCircle(point,11,Panel);
            DrawCircle(point,9,color,false,2,true);
            DrawCircle(point,3.6f,Gold);
            Fill(rect,over?Active:Panel,5,4);
            Text(_pad?"•":ShortKey(key),tag.X+8,tag.Y,19,Gold,Bold);
            Text(name=="Call the drive-in" && CallCount>0?"Buyer calls":name,tag.X+30,tag.Y-1,21,color,Medium);
        }
        Fade(R(0,713,1600,187),false,0,.791);
        BackButton(StepAway,"Back to car",27,821,227);
        _turn=n=>GoToWall(_wall+n);
        Shortcut(Key.A,()=>GoToWall(_wall-1));Shortcut(Key.D,()=>GoToWall(_wall+1));
        Shortcut(Key.V,StepAway);Shortcut(Key.R,StepAway);
        for(int i=0;i<Walls.Length;i++) {
            int index=i;
            Button(R(439+240*i,817,226,56),Walls[i].Label,()=>GoToWall(index),active:i==_wall,size:24,dark:true);
        }
        Right(_pad?"LB / RB   Change wall":"A / D   Change wall",1241,833,329,21,Cream,Medium);
    }
}
