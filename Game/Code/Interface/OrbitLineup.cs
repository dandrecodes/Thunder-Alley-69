using Godot;
using static Bellflower.Shop;

namespace Bellflower;

public partial class Main
{
    // The club rows stay in standings order. Only the featured row changes.
    int[]? _lineup;
    void OpenLineup()
    {
        var drivers=new DriveIn(_game).Lineup();
        _lineup=drivers.Where(i=>DriveIn.IsGuest(i)||i==12).ToArray();
        foreach(int id in drivers) {
            string key="Autos/"+_game.Driver(id).Car.ModelId;
            if(!_pictures.ContainsKey(key)&&OptionalTexture("Illustrations/"+key+".png") is {} portrait)
                _pictures.Add(key,portrait);
        }
        _focus=_game.Driver(_rival).Name;
        _keyboard=true;
        ResetBindings();
    }
    void CloseLineup()
    {
        _lineup=null;
        _focus="See lineup";
        ResetBindings();
    }
    void DrawLineup(int[] featured)
    {
        Fill(Full,Opacity(Dark,.94));
        Text("Orbit Drive-In",52,15,57,Cream,Script);
        Bar(403,30,48,Amber,3);
        Text("DRIVER LINEUP",428,21,32,Gold,Bold);
        Text("Pick a driver to hear their offer.",429,59,21,Faint,Medium);
        Right(_game.ShortDate+"    /    "+_game.Time,852,37,428,25,Cream,Medium);
        RuleAt(54,104,1492,Amber,2);
        RuleAt(54,111,1492,Opacity(Amber,.42));

        void Card(int id,int x,int y,int width,bool large)
        {
            var driver=_game.Driver(id);
            var car=driver.Car;
            bool current=id==_rival;
            var area=R(x,y,width,large?268:82);
            bool hot=Hit(area,driver.Name,()=>{if(current)CloseLineup();else PassTo(id);},primary:current);
            Fill(area,hot?Over:current?Active:ButtonColor,6,3);
            if(hot||current)DrawRect(area.Grow(1),hot?Gold:Teal,false,2);
            if(_pictures.TryGetValue("Autos/"+car.ModelId,out var pic)) {
                int w=large?width-12:143;
                int h=large?188:70;
                double cropHeight=h*(double)pic.GetWidth()/w;
                var frame=R(x+6,y+6,w,h);
                var source=R(0,(pic.GetHeight()-cropHeight)/2+5,pic.GetWidth(),cropHeight);
                DrawTextureRectRegion(pic,frame,source,hot?White:Cream);
            }
            if(large) {
                string label=id==12?"INVITATIONAL":"GUEST";
                int size=id==12?134:80;
                Fill(R(x+6,y+6,size,32),id==12?Amber:Dark);
                Centered(label,x+6,y+10,size,18,id==12?Dark:Gold,Bold);
                Text(driver.Name,x+17,y+198,27,Cream,Bold,width-165);
                Right(driver.Home,x+width-145,y+203,128,20,Faint,Medium);
                Text(car.Model.Title,x+17,y+231,23,Gold,Medium,width-34);
            } else {
                string tag=driver.WaitingForRace?"REMATCH":_game.Standings[driver.Club]==driver.Rank?"NEXT":"";
                Text(driver.Name,x+165,y+8,26,Cream,Bold,width-275);
                Right(tag,x+width-105,y+14,90,18,Teal,Bold);
                Text(car.Model.Title,x+165,y+43,22,Gold,Medium,width-181);
            }
        }
        int span=(1492+20)/featured.Length;
        for(int i=0;i<featured.Length;i++)Card(featured[i],54+span*i,135,span-20,true);
        for(int club=0;club<3;club++) {
            int x=54+504*club;
            Text(Cap(Career.Clubs[club]),x,429,28,Cream,Bold);
            Right(_game.Standings[club]+" / 4",x+375,431,109,24,Gold,Bold);
            RuleAt(x,470,484,Hairline,2);
            for(int j=0;j<4;j++)Card(4*club+j,x,485+94*j,484,false);
        }
        BackButton(CloseLineup,"Back to offer",1319,31,227);
        Shortcut(Key.L,CloseLineup);
    }
}
