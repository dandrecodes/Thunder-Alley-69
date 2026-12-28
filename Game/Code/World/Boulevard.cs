using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

public sealed partial class Roadway
{
    static readonly (string Shop,string Color,string Sub)[] Stores=[
        ("Hi-Fi","ff5739","RECORDS"),("Capri","51ddd8","ITALIAN FOOD"),("All Coast","ffcc76","MOTOR PARTS"),
        ("Flowers","f07582","BY RITA"),("Rex","ffae56","HARDWARE"),("Alameda","ff4c2e","MARKET"),
        ("Pacific","62d8ce","TIRE SALES"),("Mel’s","ff5121","BARBER SHOP"),("The Corral","eba651","COFFEE SHOP"),
        ("Sunset","ffe39d","CLEANERS"),("Bella","fd7961","BEAUTY SALON"),("Bowling","ffc339","12 LANES"),
        ("Vista","60e7d9","DRUGS"),("Golden West","ff6543","CAMERAS"),("Hampton","ffb84c","FURNITURE")
    ];
    readonly Color _timber=ColorOf("735742"),_maroon=ColorOf("722b23"),_fern=ColorOf("2c605c"),_pane=ColorOf("263636");

    void Utilities(Scenery trim,int side,int a,int b,double x,bool industry=false)
    {
        for(int i=a;i<b;i+=32) {
            double d=i+6.476;
            var p=At(d,side*x);
            var top=p+Up*(industry?11.11f:9.316f);
            trim.Rod(p-Up*.81f,top,.145,_timber,8,.59);
            var beam=Across(d);
            trim.Solid(top-Up*.32f,beam*2.77f,Up*.126f,-Ahead(d)*.13f,_timber);
            if(i%96==0) {
                var u=top+beam*.293f-Up*2.194f;
                trim.Rod(u,u+Up*1.081f,.304,ColorOf("858785"),10);
                trim.Rod(u+Up*1.091f,u+Up*1.171f,.332,_iron,10);
            }
            for(int k=-1;k<=1;k++) {
                var wire=top+beam*(k*1.126f)-Up*.086f;
                trim.Rod(wire-Up*.21f,wire,.057,_pane,5);
                var next=At(d+32,side*x+k*1.126,industry?11.024:9.23);
                for(int j=1;j<=6;j++) {
                    float f=j/6f;
                    var low=(top+beam*(k*1.126f)-Up*.086f).Lerp(next,f)-Up*(.631f*Mathf.Sin(f*Mathf.Pi));
                    trim.Rod(wire,low,.0137,_shadow,3);wire=low;
                }
            }
        }
    }
    void UrbanBlock(Node3D cell,Scenery trim,Scenery lit,int side,int a,int b)
    {
        bool quay=Road.Route==Route.Foundry;
        if(side>0||quay)Utilities(trim,side,a,b,_w+3.88,quay);
        for(int i=a;i<b;i+=32) {
            double d=i+(side>0?1:14);
            Curb(cell,trim,lit,side,i);
            Lamp(cell,trim,lit,side,d,quay?"ffc577":side>0?"ffedce":"d9edff");
            if(!quay) {
                if(i!=0)Palm(cell,d+5.293,side*(_w+2.691));
                if(_rng.Next(3)!=0)Palm(cell,d+Roll(11,16),side*Roll(27,37),-.22);
            }
        }
        for(int i=a;i<b;i+=24) {
            if(quay){Warehouse(cell,trim,lit,side,i);continue;}
            if(i==0 || i==24)continue;
            if(i%216==96 && side>0 || i%288==192 && side<0) {
                Motel(cell,trim,lit,side,i+12);continue;
            }
            if(i%192==144) {
                if(i%384==144)Neighborhood.Bungalow(cell,At(i+12,side*18,.094),Angle(i+12)-side*1.57,"d4b88b");
                else AdBoard(cell,trim,lit,side,i+12,_rng.Next(Stores.Length));
                continue;
            }
            Storefront(cell,trim,lit,i+11.996,side);
        }
        if(!quay&&a>0) {
            var mid=a+61;float h=(float)Roll(5,24);
            var block=At(mid,side*Roll(34,54));
            trim.Solid(block+Up*(h*.5f-2.44f),V(23,h+3.952,16),Wall(),Angle(mid));
            if(_night)for(int j=0;j<8;j++)for(int l=0;l<h/3-1;l++) {
                if(_rng.Next(3)==0)continue;
                lit.Panel(block-Across(mid)*11.53f*side+V(0,1.3+l*2.759,0)+Ahead(mid)*(j*1.975f-6.88f),Ahead(mid)*1.193f,Up*.951f,ColorOf(_rng.Next(3)>0?"d9b581":"7394ad"));
            }
        }
    }
    readonly Material _displayGlass=WindowGlass(new(.21f,.32f,.355f,.23f),.138f);
    static StandardMaterial3D Stucco()
    {
        var mat=Map("white_plaster_02",3.54);
        mat.VertexColorUseAsAlbedo=mat.VertexColorIsSrgb=true;
        return mat;
    }
    readonly Material _stucco=Stucco();
    void Storefront(Node3D cell,Scenery trim,Scenery lit,double d,int side)
    {
        double w=Roll(15.62,21.997),h=Roll(4.59,6.72),depth=Roll(8.77,16.1);
        double front=_w+Roll(4.844,6.937);
        double yaw=Angle(d)-side*PI*.5;
        var r=X.Rotated(Up,(float)yaw);var face=Z.Rotated(Up,(float)yaw);
        var origin=At(d,front*side,.127);
        Vector3 LocalPoint(double x,double y,double z)=>origin+r*(float)x+Up*(float)y+face*(float)z;
        void BoxAt(double x,double y,double z,double sx,double sy,double sz,Color c)=>trim.Solid(LocalPoint(x,y,z),V(sx,sy,sz),c,yaw);
        int block=(int)(d/24)+14+(side<0?5:0);
        Color stucco=Wall(),stripe=(block%5) switch {0=>_fern,1=>_maroon,2=>ColorOf("355561"),3=>ColorOf("b66835"),_=>_iron};
        bool canvas=block%5==1||block%5==3;
        StaticGeometry.Block(cell,LocalPoint(0,h*.5,-depth*.5),V(w-.32,h-.3,depth-.35),yaw);
        BoxAt(0,h*.5-.183,-depth*.5,w,h+.366,depth,stucco);
        BoxAt(0,h-.186,.047,w+.16,.29,.194,stripe);
        BoxAt(0,.354,.122,w,.66,.28,stripe);
        if(canvas)Canopy(trim,lit,LocalPoint(0,3.667,.064),r,face,w,stripe,block);
        else {
            BoxAt(0,3.445,.621,w+.367,.291,1.989,stucco);
            BoxAt(0,3.582,1.599,w+.393,.127,.128,stripe);
        }
        if(block%3==1)Blade(cell,trim,lit,side,d-3.44,block);
        if(block%4==0) {
            // Apartments over the store.
            BoxAt(0,h+1.601,-depth*.482,w,3.475,depth*.913,stucco);
            BoxAt(0,h+3.482,-depth*.481,w+.07,.319,depth*.944,stripe);
            for(int i=-2;i<=2;i++) {
                var pt=LocalPoint(i*w*.185,h+1.731,-depth*.022);
                trim.Solid(pt,r*2.369f,Up*1.641f,face*.236f,_iron);
                lit.Panel(pt+face*.124f,r*2.18f,Up*1.476f,ColorOf(_night&&i%2==0?"cc884c":"33424b"));
                trim.Solid(pt+face*.138f,r*.077f,Up*1.54f,face*.067f,_iron);
                trim.Solid(pt+face*.136f-Up*.86f,r*2.47f,Up*.163f,face*.379f,stripe);
            }
        }
        // Paint the exposed side wall with a band and an inset service entrance.
        for(int sideWall=-1;sideWall<=1;sideWall+=2) {
            double xx=sideWall*w*.5;
            BoxAt(xx,.694,-depth*.5,.096,1.391,depth,stripe);
            BoxAt(xx,3.589,-depth*.5,.14,.14,depth,stripe);
            BoxAt(xx+sideWall*.059,1.389,-depth*.309,.155,2.81,1.374,_iron);
            BoxAt(xx+sideWall*.167,1.389,-depth*.309,.076,2.655,1.216,_pane);
            for(int k=0;k<4;k++)
                BoxAt(xx+sideWall*.214,1.738+.106*k,-depth*.309,.028,.049,.865,_iron);
            if(sideWall==side && block%3==0) {
                var q=LocalPoint(xx+sideWall*.142,2.428,-depth*.678);
                trim.Solid(q,face*3.81f,Up*1.782f,r*.419f,_maroon);
                Venues.Neon(cell,"OPEN  LATE",q+Z.Rotated(Up,Angle(d))*.247f,.783,"ffedc1","BarlowCondensed-Bold",1.066,Angle(d),_night);
            }
        }
        // Recess the displays behind the storefront mullions. A separate glass
        // batch lets the reflections sit in front of the interior silhouettes.
        var display=new Scenery();
        var shopGlass=new Scenery();
        var facade=new Scenery();
        facade.Panel(LocalPoint(0,h*.5,.012),r*(float)w,Up*(float)h,stucco);
        facade.Build(cell,_stucco,false);
        for(int k=-1;k<=1;k++) {
            BoxAt(k*w*.29,h+.28,-2.12,1.42,.69,1.18,_iron);
            BoxAt(k*w*.29,h+.636,-2.12,1.53,.076,1.26,_shadow);
            for(int j=0;j<4;j++)BoxAt(k*w*.29,h+.14+j*.108,-1.517,1.16,.047,.03,_shadow);
        }
        bool open=_night&&(block%5!=2||d<75);
        for(int j=0;j<9;j++) {
            double bay=w*.106,x=(j-4)*bay;
            BoxAt(x,1.953,.063,bay-.046,2.587,.133,_pane);
            if(j!=4) {
                var pane=LocalPoint(x,1.94,.408);
                shopGlass.Panel(pane,r*(float)(bay-.1),Up*2.46f,Colors.White);
                BoxAt(x-bay*.49,1.96,.272,.085,2.52,.31,_iron);
                BoxAt(x,.714,.298,bay,.12,.42,_porcelain);
                if(!open) {
                    for(int tier=0;tier<2;tier++) {
                        double shelf=.94+tier*.7;
                        display.Solid(LocalPoint(x,shelf,.232),r*(float)(bay-.14),Up*.054f,face*.149f,_timber);
                        for(int item=0;item<4;item++) {
                            int key=Abs(3*j+item*7+block*11+tier);
                            float size=.15f+.051f*(key%7);
                            display.Solid(LocalPoint(x+(item-1.52)*bay*.2,shelf+size*.5+.03,.21),
                                r*(float)(bay*.151),Up*size,face*.114f,_walls[key%_walls.Length]*.55f);
                        }
                    }
                    for(int l=0;l<6;l++)BoxAt(x,3.12-l*.083,.26,bay-.11,.049,.09,stripe);
                }
            }
            if(open) {
                lit.Panel(LocalPoint(x,1.964,.139),r*(float)(bay-.128),Up*2.337f,ColorOf(_rng.Next(5)==0?"996844":"b38452"));
                for(int m=0;m<4;m++) {
                    double ht=Roll(.102,.644);
                    BoxAt(x+Roll(-.33,.33)*bay,1.092+ht/2,.165,Roll(.188,.622),ht,.05,Wall());
                }
                BoxAt(x,1.171,.183,bay-.062,.062,.084,stripe);
            }
            if(open&&j%3==0) {
                BoxAt(x-.196,2.012,.197,.739,.986,.047,stripe);
                BoxAt(x-.196,2.265,.223,.62,.268,.014,_porcelain);
                for(int k=0;k<4;k++)BoxAt(x-.196,2.011-k*.101,.226,.543,.039,.019,_porcelain);
            }
            BoxAt(x-bay*.498,1.978,.157,.102,2.613,.13,_iron);
            BoxAt(x,2.716,.192,bay,.063,.08,_iron);
            if(j==4) {
                BoxAt(x,1.53,.251,bay*.82,3.06,.102,_iron);
                BoxAt(x,1.33,.316,bay*.717,2.56,.063,_pane);
                BoxAt(x,1.133,.393,bay*.733,.082,.123,_porcelain);
            }
        }
        var shelves=display.Build(cell,_color,false);
        if(shelves!=null)shelves.VisibilityRangeEnd=122;
        var glass=shopGlass.Build(cell,_displayGlass,false);
        if(glass!=null)glass.VisibilityRangeEnd=171;
        if(block%4!=3||d<78) {
            var ad=Stores[(block*7+(side>0?2:4))%Stores.Length];
            Venues.Neon(cell,ad.Shop,LocalPoint(-1.44,4.33,.319),1.594,ad.Color,"Yellowtail-Regular",1.82,yaw,_night);
            Venues.Neon(cell,ad.Sub,LocalPoint(4.211,4.271,.212),.557,"ffe1b5","BarlowCondensed-Bold",1.22,yaw,_night);
            lit.Panel(LocalPoint(0,3.401,1.646),r*(float)w,Up*.072f,ColorOf(ad.Color));
            Local(cell,d,LocalPoint(-1.131,4.15,1.5),ad.Color,2.477,7.72);
        }
        if(open)Local(cell,d,LocalPoint(1.01,2.338,2.06),"ffb260",3.833,9.133);
        if(_rng.Next(6)==1) {
            double x=side*(_w+3.112);
            trim.Rod(At(d-7,x,.075),At(d-7,x,.979),.104,_wine,7);
            trim.Rod(At(d-7,x,.783),At(d-7,x,.911),.132,_wine,7);
            trim.Rod(At(d-7,x,.531)-Z*.184f,At(d-7,x,.531)+Z*.184f,.079,_wine,6);
        }
    }
    void Motel(Node3D cell,Scenery trim,Scenery lit,int side,double d,bool roadside=false)
    {
        var hotel=Group(cell,"Motor Court",At(d,side*(_w+4.69),.132));
        hotel.Rotation=V(0,Angle(d)-side*(roadside?1.14:.426),0);
        var teal=ColorMat("205753",.39f,.318f);var post=ColorMat("665b4d");var light=Glow("ff581e",_night?3.48f:.63f);
        Tube(hotel,post,default,Up*9.72f,.178);
        Box(hotel,teal,V(0,5.89,0),V(2.581,6.393,.221));
        for(int j=0;j<5;j++)
            Venues.Neon(hotel,"MOTEL"[j].ToString(),V(0,8.176-j*1.109,.157),1.46,"7afaff","BarlowCondensed-Bold",1.78,0,_night);
        for(int j=-1;j<=1;j+=2)Box(hotel,light,V(1.211*j,5.923,.113),V(.066,6.381,.071));
        Box(hotel,teal,V(0,9.266,.077),V(5.991,1.442,.274)).Rotation=V(0,0,.162);
        Venues.Neon(hotel,"Palms",V(0,9.337,.238),1.875,"ff7240","Yellowtail-Regular",2.42,0,_night).Rotation=V(0,0,.169);
        Venues.Neon(hotel,"VACANCY",V(0,2.361,.221),.626,"ff9243","BarlowCondensed-SemiBold",1.8,0,_night);
        Venues.Burst(hotel,V(2.605,10.321,.185),light,teal,.929);
        Local(cell,d,hotel.Position+Up*4.96f,"ff451e",2.199,7.481);
        var row=At(d,side*24,0);
        var face=-Across(d)*side;
        trim.Solid(row+Up*2.893f,V(9.456,6.832,22.12),_porcelain,Angle(d));
        for(int k=0;k<2;k++) {
            trim.Solid(row+Up*(k*3.112f+3.011f)+face*1.067f,V(11.621,.326,22.461),_fern,Angle(d));
            for(int j=-2;j<=2;j++) {
                var p=row+Up*(k*3.112f+1.55f)+face*4.749f+Ahead(d)*(j*4.093f);
                trim.Solid(p,V(.16,2.979,.141),_iron,Angle(d));
                lit.Panel(p+Ahead(d)*1.23f,Ahead(d)*1.992f,Up*1.176f,ColorOf(_night&&_rng.Next(2)==0?"ffb95a":"364853"));
                trim.Solid(p-Ahead(d),V(.084,2.488,.973),_fern,Angle(d));
            }
        }
    }
    void AdBoard(Node3D cell,Scenery trim,Scenery lit,int side,double d,int index)
    {
        double yaw=Angle(d)-side*.477;
        var bg=At(d,side*17.97,5.981);var right=X.Rotated(Up,(float)yaw);var face=Z.Rotated(Up,(float)yaw);
        trim.Solid(bg,V(13,4.122,.27),index%2==0?_maroon:_fern,yaw);
        foreach(int s in new[]{-1,1}) {
            var basePt=bg+right*(s*4.029f);
            trim.Rod(basePt-Up*6.662f,basePt,.167,_timber);
            lit.Solid(basePt+Up*2.312f+face*.391f,V(.867,.176,.29),_porcelain,yaw);
        }
        var ad=Stores[index%Stores.Length];
        Sign(cell,ad.Shop,bg+Up*.396f+face*.164f,2.941,"fee5ae","Yellowtail-Regular",yaw,true);
        Sign(cell,ad.Sub,bg-Up*1.314f+face*.171f,.876,"f6b858","BarlowCondensed-Bold",yaw,true);
        Flood(cell,d,bg+Up*2.513f+face*2.312f,bg,"ffc573",4.31,9.17,62);
    }
    void Downtown()
    {
        var cell=_cells[1].Root;
        var pad=Map("asphalt_02",4.32,"b5ada5");
        foreach(int side in new[]{-1,1})
            Box(cell,pad,At(24,side*28.747,-.002),V(32.982,.246,47.563));
        Venues.Diner(cell,At(24.988,-24.375,.132),1.064,_night,false);
        GasStation(cell);
        foreach(var (id,d,x,yaw) in new[]{
            ("merc",16.59,-15.122,-2.27),("falcon",21.068,-17.131,-2.12),("ranchero",32.67,16.13,-.73)
        }){
            var parked=new CarModel(cell,Car.Create(Catalogue.Models[id]),false,false,false);
            parked.Root.Position=At(d,x,.132);parked.Root.Rotation=V(0,yaw,0);
        }
        for(int i=0;i<8;i++)Palm(cell,9+i*5.194,-Roll(31.7,39.1),.118);
        Plant(cell);
        for(int k=0;k<4;k++) {
            double d=148.81+k*295;
            string[] names=["SOMERSET","CLARK","ROSECRANS","ARTESIA"];
            CrossStreet(d,names[k]);
        }
        Venues.Skyline(Root,At(Road.Length),_night,233,85,221,PI,PI*.5-Angle(Road.Length));
    }
    void GasStation(Node3D cell,bool roadside=false)
    {
        var station=Group(cell,"Service station",At(22,21.821,.129));
        station.Rotation=V(0,-1.229,0);
        var paint=ColorMat("ded7bd");var red=ColorMat("b62317");var steel=ColorMat("7e8183",.33f,.753f);
        var hose=ColorMat("221d17");var pump=ColorMat("35616a");var sign=Glow("ff4c30",_night?4.189f:.31f);
        var lamps=Glow("ffe8c5",_night?3.88f:.414f);
        Box(station,paint,V(0,2.574,-7.885),V(20,5.148,8.991));
        Box(station,red,V(0,4.831,-3.342),V(20,.291,.212));
        Venues.Neon(station,"R O C K E T     •     S E R V I C E",V(0,4.289,-3.333),.773,"88311e","BarlowCondensed-Bold",1.391,0,_night);
        for(int i=-1;i<=1;i++) {
            Box(station,pump,V(i*6.374,1.918,-3.332),V(5.389,3.74,.177));
            for(int j=-2;j<=2;j++) Box(station,lamps,V(i*6.374+j*.974,2.253,-3.212),V(.851,.584,.12));
        }
        var c=Group(station,"Canopy",V(0,4.692,1.489));c.Rotation=V(.048,0,0);
        Box(c,paint,default,V(17.335,.407,7.843));
        Box(c,red,V(0,.081,0),V(17.53,.259,7.938));
        Box(c,sign,V(0,.071,3.996),V(17.53,.109,.066),false);
        for(int s=-1;s<=1;s+=2) {
            Box(c,sign,V(s*8.796,.071,0),V(.076,.106,7.991),false);
            Tube(station,red,V(s*4.8,0,2.132),V(s*4.8,4.847,2.132),.211);
            Box(station,paint,V(s*4.8,.118,2.132),V(5.528,.236,1.425));
            for(int i=-1;i<=1;i+=2) {
                var p=V(s*4.8+i*1.539,.237,2.13);
                Box(station,red,p+Up*.461f,V(.783,.922,.558));
                Box(station,paint,p+Up*1.36f,V(.861,.877,.647));
                Box(station,lamps,p+V(0,1.548,.334),V(.638,.309,.04));
                Box(station,hose,p+V(0,1.612,.368),V(.473,.087,.018));
                Tube(station,hose,p+V(.424,1.588,.073),p+V(.77,.314,.025),.034);
                Tube(station,hose,p+V(.77,.314,.025),p+V(.61,.167,.191),.034);
                Tube(station,hose,p+V(.61,.167,.191),p+V(.42,.911,.174),.034);
                Box(c,lamps,V(s*4.8+i*1.712,-.23,.749),V(1.376,.102,1.066),false);
            }
            Local(cell,23,station.ToGlobal(V(s*4.8,3.69,2.392)),"ffedcc",6.296,10.6);
        }
        var icon=Group(cell,"Rocket",At(16.27,10.982,.127));icon.Rotation=V(0,roadside?-1.34:-.396,0);
        Tube(icon,steel,Vector3.Zero,Up*7.11f,.154);
        Tube(icon,sign,V(0,6.301,-.196),V(0,6.301,.183),1.468,40);
        Tube(icon,red,V(0,6.301,.172),V(0,6.301,.235),1.385,40);
        Venues.Neon(icon,"ROCKET",V(0,6.355,.242),.896,"ffecc2","BarlowCondensed-ExtraBoldItalic",1.817,0,_night).Rotation=V(0,0,.117);
        Box(icon,paint,V(0,4.007,.01),V(2.498,1.343,.133));
        Sign(icon,"REG   31⁹",V(0,4.047,.105),.661,"38241d");
        Local(cell,16.27,At(16.27,10.799,5.557),"ff5421",2.067,7.344);
    }
    void CrossStreet(double d,string name)
    {
        var root=Group(Root,"Intersection",At(d));root.Rotation=V(0,Angle(d),0);
        var frame=ColorMat("595b58",.38f,.52f);var metal=ColorMat("bf8231");var dark=ColorMat("181919");
        var green=Glow("7aff8a",_night?3.8f:1.28f);
        Tube(root,frame,V(_w+.546,0,0),V(_w+.546,7.78,0),.126);
        Tube(root,frame,V(_w+.546,6.553,0),V(-_w*.673,6.553,0),.084);
        Tube(root,frame,V(_w+.546,7.781,0),V(-_w*.489,6.553,0),.029);
        for(int s=-1;s<=1;s+=2) {
            double x=s*(_w*.455);
            Box(root,metal,V(x,5.894,0),V(.536,1.318,.33));
            for(int j=0;j<3;j++) {
                Tube(root,dark,V(x,6.283-j*.4,.147),V(x,6.283-j*.4,.342),.179,10);
                if(j==2)Ball(root,green,V(x,5.483,.348),V(.137,.137,.053),10,false);
            }
        }
        Box(root,ColorMat("285746"),V(0,6.02,.09),V(3.493,.857,.146));
        Sign(root,name,V(0,5.997,.191),.641,"ffffde",lit:true);
    }
}
