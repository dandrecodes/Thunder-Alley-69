using Godot;
using static Bellflower.Shop;

namespace Bellflower;

internal sealed partial class YardScenery
{
    static ShaderMaterial Enamel(string tint,float decay=1,bool vertexPaint=false)
    {
        ShaderMaterial mat=new(){Shader=Load<Shader>("Materials/YardEnamel.gdshader")};
        mat.SetShaderParameter("corrosion",Load<Texture2D>("Materials/rusty_metal_02_Diffuse.jpg"));
        mat.SetShaderParameter("enamel",SurfaceMap("BakedEnamel"));
        mat.SetShaderParameter("age",SurfaceMap("Wear"));
        mat.SetShaderParameter("color",ColorOf(tint));
        mat.SetShaderParameter("decay",decay);
        mat.SetShaderParameter("painted_faces",vertexPaint);
        return mat;
    }

    readonly Material _facing=Enamel("ffffff",1.1f,true);
    public AlamedaNeon Neon {get;private set;}=null!;
    readonly ShaderMaterial _cabinet=Enamel("ffffff",1.1f,true);
    readonly ShaderMaterial _neon=new(){Shader=Load<Shader>("Materials/YardNeon.gdshader")};
    readonly Material _letter=Enamel("ffe8b3",.73f);
    readonly Material _jade=Enamel("1d6259");
    readonly Material _carmine=Enamel("b63f26",1.14f);
    readonly Material _bronze=ColorMat("b88147",.43f,.71f);

    // Give the letters the same worn finish as the enamel behind them. The
    // shallow relief also catches the light at the edges of the sign.
    MeshInstance3D Letter(Node3D parent,string words,Vector3 at,double height,Material? material=null,string font="BarlowCondensed-Bold")
    {
        var raised=new TextMesh {
            Font=Typeface(font),FontSize=96,PixelSize=(float)height/96,
            Text=words,Depth=(float)height*.012f,CurveStep=2.4f,
            HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center
        };
        return Render(parent,raised,material??_letter,at,false);
    }

    void StockShelves(Node3D hut)
    {
        var stock=new Scenery();
        var iron=ColorOf("57453c");
        var cap=ColorOf("b5a48a");
        var paper=ColorOf("dbc395");
        var body=new[]{"163e3f","a3361d","ac804f","244460","723731","8b6539","40533a"}.Select(ColorOf).ToArray();
        string[] labels=["POINTS","BELTS","GASKETS","PLUGS","FILTERS","SEALS","FUSES"];
        for(int row=0;row<3;row++) {
            double y=1.173+row*.405;
            stock.Solid(V(-.39,y,-1.581),V(3.24,.046,.456),iron);
            stock.Solid(V(-.39,y,-1.35),V(3.25,.025,.012),cap);
            for(int j=0;j<12;j++) {
                int type=(j/2+row*4)%7;
                var p=V(-1.864+j*.264,y+.024,-1.545+.041*Math.Sin(j*3.7+row*.75));
                var paint=body[type];
                if(type is 0 or 4 || (type==3&&row==0)) {
                    float height=type==3?.216f:.272f;
                    stock.Rod(p,p+Up*height,.098,paint,20);
                    foreach(float end in new[]{.004f,height-.007f})
                        stock.Rod(p+Up*end,p+Up*(end+.006f),.101,cap,20);
                    stock.Rod(p+Up*(height*.323f),p+Up*(height*.753f),.1,paper,20);
                    stock.Rod(p+Up*(height*.27f),p+Up*(height*.298f),.1,paper,20);
                    stock.Rod(p+Up*height,p+Up*(height+.019f),.031,iron,10);
                    Sign(hut,type==3?"ATF":"OIL",p+V(0,height*.524,.103),.067,"4f2718",Face);
                } else if(type==6) {
                    for(int k=0;k<(j==8?2:3);k++) {
                        var box=p+Up*(k*.077f);
                        stock.Solid(box+Up*.037f,V(.216,.073,.24),k==1?paper:paint);
                        stock.Solid(box+V(-.042,.036,.121),V(.099,.036,.006),k==1?paint:paper);
                    }
                } else {
                    float h=type==2?.315f:type==1?.247f:.278f;
                    stock.Solid(p+Up*(h*.5f),V(.224,h,.239),paint);
                    stock.Solid(p+V(0,h-.026,0),V(.234,.053,.248),paint*1.14f);
                    stock.Solid(p+V(0,h-.054,.124),V(.23,.006,.004),iron);
                    stock.Solid(p+V(0,h*.556,.122),V(.181,.079,.005),paper);
                    stock.Solid(p+V(-.046,h*.254,.122),V(.091,.013,.005),cap);
                    Sign(hut,labels[type],p+V(0,h*.56,.126),.042,"4d2b22");
                }
            }
        }
        foreach(double x in new[]{-1.975,-.423,1.178}) {
            stock.Solid(V(x,1.775,-1.342),V(.045,1.28,.046),iron);
            for(int i=0;i<12;i++)
                stock.Rod(V(x,1.217+i*.104,-1.319),V(x,1.217+i*.104,-1.313),.009,cap,7);
        }
        stock.Build(hut,Scenery.Finish());
    }

    void DrainDrum(Node3D parent,Vector3 position)
    {
        // Rolled seams, two bungs and a sun-bleached band on a waste-oil drum.
        var drum=Group(parent,"Waste oil",position);
        drum.Rotation=V(0,.222,0);
        var red=Enamel("943b23",1.46f);
        var band=Enamel("e2c984",1.43f);
        Tube(drum,red,default,Up*.862f,.296,36);
        Tube(drum,band,Up*.328f,Up*.549f,.299,36);
        foreach(float y in new[]{.016f,.289f,.594f,.864f}) {
            Tube(drum,_iron,Up*(y-.014f),Up*y,.307,36);
            Tube(drum,red,Up*y,Up*(y+.016f),.309,36,true,.982);
        }
        Tube(drum,_rust,Up*.878f,Up*.881f,.282,36);
        foreach(int s in new[]{-1,1}) {
            var p=V(s*.212,.881,.025);
            Tube(drum,_iron,p,p+Up*.013f,s<0?.041:.026,14);
            Tube(drum,_black,p+Up*.013f,p+Up*.016f,s<0?.033:.019,8);
        }
        // Set each stencil on the curved wall so it stays on the steel.
        string label="USED OIL";
        for(int i=0;i<label.Length;i++) {
            if(label[i]==' ')continue;
            double yaw=(i-3.5)*.147;
            var glyph=Letter(drum,label[i].ToString(),V(.302*Math.Sin(yaw),.437,.302*Math.Cos(yaw)),.084,_iron);
            glyph.Rotation=V(0,yaw,0);
        }
    }

    void ServiceBell(Node3D hut)
    {
        var bell=Group(hut,"Service bell",V(.905,1.168,.688));
        Tube(bell,_black,default,Up*.025f,.086,24,true,.91);
        Tube(bell,_bronze,Up*.025f,Up*.035f,.072,24);
        Ball(bell,_bronze,Up*.049f,V(.068,.051,.068),22);
        Tube(bell,_iron,Up*.095f,Up*.12f,.011,10);
        Tube(bell,_bronze,Up*.118f,Up*.129f,.026,14);
    }

    void Marquee(Node3D hut)
    {
        var sign=Group(hut,"Roof sign",V(0,4.29,.51));
        var metal=new Scenery();
        var rim=ColorOf("e3cd9c");
        var green=ColorOf("114e48");
        var rust=ColorOf("703521");
        var steel=ColorOf("573d30");
        metal.Solid(V(0,0,-.09),V(7.965,1.96,.172),steel);
        metal.Solid(V(0,.354,0),V(7.846,1.117,.049),green);
        metal.Solid(V(0,-.555,0),V(7.846,.723,.049),ColorOf("ad361e"));
        foreach(int s in new[]{-1,1}) {
            metal.Solid(V(0,s*.936,.025),V(7.98,.078,.104),rim);
            metal.Solid(V(s*3.948,0,.024),V(.077,1.828,.102),rim);
            metal.Solid(V(0,s*.977,-.04),V(8.015,.025,.289),rust);
            Box(hut,_rust,V(s*2.35,3.96,.286),V(.132,1.56,.14));
            Tube(hut,_iron,V(s*2.35,4.71,.286),V(s*2.35,3.277,-1.89),.049,8);
        }
        for(int i=-6;i<=6;i++) {
            foreach(int s in new[]{-1,1}) {
                var p=V(i*.642,s*.862,.024);
                metal.Rod(p,p+Z*.014f,.021,steel,8);
                metal.Rod(p+Z*.013f,p+Z*.025f,.013,rim,6);
            }
        }
        metal.Build(sign,_cabinet);
        Neon=new AlamedaNeon(sign,_cabinet,_neon,Ground);
        Letter(sign,"A U T O   W R E C K I N G",V(0,-.544,.04),.473);

        // Three curved arms hold the old sheet-steel sign lights.
        foreach(double x in new[]{-2.74,0,2.74}) {
            var last=V(x,.973,-.052);
            Tube(sign,_iron,last,last+Up*.066f,.075,12);
            for(int k=1;k<=10;k++) {
                double a=k*Math.PI/10;
                var p=V(x,.981+.337*Math.Sin(a),.323-.375*Math.Cos(a));
                Tube(sign,_iron,last,p,.024,8);
                last=p;
            }
            var shade=Group(sign,"Enamel shade",last);
            shade.Rotation=V(.414,0,0);
            Tube(shade,_jade,V(0,-.058,0),V(0,.034,0),.064,18);
            Tube(shade,_jade,V(0,-.16,0),V(0,-.055,0),.209,24,true,.36);
            Tube(shade,_letter,V(0,-.167,0),V(0,-.16,0),.21,24);
            Ball(shade,_bulb,V(0,-.17,0),V(.057,.06,.057),12,false);
        }
    }

    readonly ShaderMaterial _concrete=new(){Shader=Load<Shader>("Materials/YardConcrete.gdshader")};
    void Apron(Node3D hut)
    {
        _concrete.SetShaderParameter("concrete",Load<Texture2D>("Materials/concrete_floor_worn_02_Diffuse.jpg"));
        _concrete.SetShaderParameter("normal",Load<Texture2D>("Materials/concrete_floor_worn_02_nor_gl.jpg"));
        _concrete.SetShaderParameter("grime",SurfaceMap("Wear"));
        _concrete.SetShaderParameter("road",Load<Texture2D>("Materials/RoadWear.png"));
        var slab=new Scenery();
        var chips=new Scenery();
        var rng=new Random(1951);
        // Each pour has a joint and a slightly different, broken leading edge.
        for(int section=0;section<6;section++) {
            double left=(section-3)*1.092+.005;
            double width=1.082;
            double h=.034+.012*rng.NextDouble();
            double edge=1.857-.105*Math.Cos(section*1.3);
            var tint=Colors.White*(float)(.894+.097*rng.NextDouble());
            Vector3 Point(int i) {
                double dip=i is 0 or 23?.055:.01;
                double broken=section is 1 or 5?1:.185;
                if(rng.Next(10)==0)dip+=.11*broken;
                return V(left+width*i/23,h,edge+.064*rng.NextDouble()*broken-dip);
            }
            var prev=Point(0);
            slab.Face(prev,prev-Z*prev.Z,prev-Z*prev.Z-Up*(float)h,prev-Up*(float)h,tint);
            for(int j=1;j<=23;j++) {
                var next=Point(j);
                slab.Face(prev,next,next-Z*next.Z,prev-Z*prev.Z,tint);
                slab.Face(prev-Up*(float)h,next-Up*(float)h,next,prev,tint*.59f);
                if(rng.Next(3)==0) {
                    double r=.017+.039*rng.NextDouble();
                    var at=prev+V(0,-h-.011,.052+rng.NextDouble()*.23);
                    chips.Rod(at,at+Up*(float)(r*.728),r,ColorOf(j%2==1?"9d8972":"847260"),5,.61);
                }
                prev=next;
            }
            slab.Face(prev,prev-Up*(float)h,prev-Z*prev.Z-Up*(float)h,prev-Z*prev.Z,tint);
        }
        slab.Build(hut,_concrete);
        chips.Build(hut);
    }

    static ShaderMaterial Window(bool office)
    {
        ShaderMaterial glass=new() {Shader=Load<Shader>("Materials/YardWindow.gdshader")};
        glass.SetShaderParameter("residue",SurfaceMap("Wear"));
        glass.SetShaderParameter("office",office);
        return glass;
    }

    void Facade(Node3D hut)
    {
        var ribs=new Scenery();
        var tin=ColorOf("257169");
        var rub=ColorOf("e0c59b");
        var trim=ColorOf("21584c");
        var nail=ColorOf("a38161");
        var red=ColorOf("a9422e");
        var steel=ColorOf("473d31");
        var cream=ColorOf("e3d2a5");
        Apron(hut);
        var cement=Map("concrete_floor_worn_02",1.71,"c9b79e");
        Box(hut,cement,V(-.832,.063,.063),V(4.652,.126,.19));
        Box(hut,cement,V(2.958,.063,.063),V(.393,.126,.19));
        // Roll-formed galvanized sheet over the toe board. Press the ridges
        // into the geometry so they shade each other in the afternoon sun.
        void Skirt(double a,double b,int count) {
            double pitch=(b-a)/count;
            for(int j=0;j<count;j++) {
                var coat=tin*(float)(.912+Math.Sin(j*.437)*.067);
                double x=a+j*pitch;
                var last=V(x,.11,.08);
                for(int i=1;i<=8;i++) {
                    var next=V(x+pitch*i/8,.11,.099-.019*Math.Cos(i*Math.Tau/8));
                    ribs.Face(last,next,next+Up*.967f,last+Up*.967f,coat);
                    last=next;
                }
                if(j%3!=0)continue;
                foreach(double y in new[]{.173,.975})
                    ribs.Rod(V(x+pitch*.5,y,.117),V(x+pitch*.5,y,.131),.012,nail,7);
            }
            ribs.Solid(V((a+b)*.5,1.069,.081),V(b-a,.075,.168),trim);
            ribs.Solid(V((a+b)*.5,1.117,.079),V(b-a,.026,.177),rub);
            ribs.Solid(V((a+b)*.5,.113,.081),V(b-a,.026,.146),steel);
        }
        Skirt(-3.126,1.422,41);
        Skirt(2.746,3.126,4);
        // Frame the service slot with a drip cap and paired sliding sashes.
        foreach(double x in new[]{-2.037,1.244})
            ribs.Solid(V(x,1.795,.037),V(.088,1.452,.136),cream);
        ribs.Solid(V(-.392,2.481,.078),V(3.427,.103,.182),cream);
        ribs.Solid(V(-.392,2.542,.128),V(3.509,.043,.254),trim);
        for(int s=-1;s<=1;s+=2) {
            ribs.Solid(V(s*3.115,1.583,.072),V(.111,3.048,.131),trim);
            ribs.Solid(V(s*3.115,1.583,.145),V(.044,3.044,.019),cream);
            double x=-.392+s*.83;
            ribs.Rod(V(x,1.256,.115),V(x,1.563,.115),.011,nail,8);
            foreach(double y in new[]{1.256,1.563})ribs.Rod(V(x,y,.079),V(x,y,.121),.013,nail,8);
        }
        // A worn steel edge protects the end grain of the counter.
        ribs.Solid(V(-.39,1.118,1.073),V(3.302,.091,.019),steel);
        ribs.Solid(V(-.39,1.152,1.085),V(3.303,.015,.009),nail);
        for(int k=0;k<=10;k++) {
            double x=-1.989+k*.32;
            ribs.Rod(V(x,1.11,1.081),V(x,1.11,1.095),.011,nail,8);
        }
        foreach(double x in new[]{-1.826,1.062}) {
            ribs.Solid(V(x,.064,.931),V(.182,.128,.153),steel);
            ribs.Solid(V(x,.891,.957),V(.119,.358,.033),trim);
            ribs.Rod(V(x,.81,.97),V(x,.81,.997),.021,nail,6);
        }
        // Sun-bleached paint on the lintel and the edges of the roof.
        ribs.Solid(V(0,3.16,.781),V(6.795,.169,.07),trim);
        ribs.Solid(V(0,3.23,.822),V(6.824,.046,.047),rub);
        ribs.Solid(V(0,3.079,.803),V(6.826,.029,.049),red);
        ribs.Build(hut,_facing);
        OfficeDoor(hut);
    }

    void OfficeDoor(Node3D hut)
    {
        var door=Group(hut,"Office door",V(2.09,0,.035));
        var frame=new Scenery();
        var white=ColorOf("ecd3a3");
        var green=ColorOf("13554b");
        var rail=ColorOf("2b7163");
        var recess=ColorOf("172c26");
        var worn=ColorOf("826340");
        frame.Solid(V(0,1.256,.014),V(1.271,2.512,.08),recess);
        frame.Solid(V(0,1.234,.068),V(1.128,2.347,.071),green);
        foreach(int s in new[]{-1,1}) {
            frame.Solid(V(s*.621,1.225,.084),V(.109,2.45,.135),white);
            frame.Solid(V(s*.682,1.215,.056),V(.022,2.43,.133),green);
            frame.Solid(V(s*.491,1.216,.105),V(.126,2.325,.05),rail);
            frame.Solid(V(s*.457,1.782,.138),V(.039,1.082,.044),white);
            frame.Solid(V(s*.24,.675,.126),V(.045,.589,.042),green);
        }
        frame.Solid(V(0,2.465,.084),V(1.43,.138,.155),white);
        frame.Solid(V(0,2.549,.101),V(1.508,.056,.204),green);
        foreach(double y in new[]{.224,1.119,2.33})
            frame.Solid(V(0,y,.109),V(.906,.167,.049),rail);
        frame.Solid(V(0,.677,.108),V(.877,.732,.023),recess);
        frame.Solid(V(0,.677,.122),V(.815,.667,.018),green);
        frame.Solid(V(0,.672,.137),V(.056,.68,.047),rail);
        frame.Solid(V(0,.165,.149),V(1.048,.16,.014),worn);
        foreach(double y in new[]{1.256,2.294})frame.Solid(V(0,y,.137),V(.924,.049,.056),white);
        foreach(double y in new[]{.282,1.14,2.175})
            frame.Rod(V(.558,y-.064,.162),V(.558,y+.064,.162),.017,worn,9);
        frame.Build(door,_facing);
        // Wire-reinforced frosted glass catches strip light from inside.
        Quad(door,_window,V(0,1.78,.128),.878,1.006);
        var wire=new Scenery();
        for(int j=-8;j<=8;j++) {
            float x=j*.052f;
            wire.Rod(V(x,1.276,.135),V(x,2.273,.135),.0018,recess,4);
        }
        for(int j=0;j<19;j++) {
            float y=1.313f+j*.052f;
            wire.Rod(V(-.44,y,.135),V(.44,y,.135),.0018,recess,4);
        }
        wire.Build(door,Scenery.Finish(),false);
        Box(door,_letter,V(0,1.804,.168),V(.738,.283,.029));
        Letter(door,"O F F I C E",V(0,1.801,.189),.16,_carmine);
        foreach(int s in new[]{-1,1}) {
            Tube(door,_iron,V(s*.337,1.804,.181),V(s*.337,1.804,.19),.012,8);
            Tube(door,_iron,V(s*.184,1.465,.178),V(0,1.575,.159),.004,6);
        }
        var tag=Group(door,"Open sign",V(0,1.423,.18));
        tag.Rotation=V(0,0,-.066);
        Box(tag,_carmine,default,V(.422,.133,.018));
        Letter(tag,"OPEN",V(0,0,.014),.121);
        Box(door,_bronze,V(-.484,1.089,.142),V(.091,.233,.023));
        Tube(door,_bronze,V(-.484,1.139,.152),V(-.484,1.139,.196),.027,16);
        Ball(door,_bronze,V(-.484,1.139,.231),V(.054,.054,.044));
        Tube(door,_black,V(-.484,1.024,.153),V(-.484,1.024,.158),.012,11);
        Box(door,_iron,V(0,.052,.168),V(1.231,.104,.328));
    }

    void Canopy(Node3D hut)
    {
        var awning=new Scenery();
        var hem=new Scenery();
        var edge=ColorOf("d8b785");
        const int sections=12;
        for(int stripe=-9;stripe<=9;stripe++) {
            var tint=ColorOf(stripe%2==0?"ba3e25":"f6e4ba");
            Vector3 Fold(double across,double depth) {
                double x=(stripe+across-.5)*.34;
                double drop=.019*Math.Sin(across*Math.PI)+.027*Math.Sin(x*2.85+.7);
                return V(x,3.023-.38*depth-.048*Math.Sin(depth*Math.PI)-drop*depth,.022+1.181*depth);
            }
            Vector3 Fringe(double t)=>Fold(t,1)+V(.006*Math.Sin(t*5),
                -.117-.076*Math.Sin(t*Math.PI),.015*Math.Sin(t*Math.Tau)+.011);
            for(int k=0;k<sections;k++) {
                double a=k/(double)sections,b=(k+1)/(double)sections;
                for(int j=0;j<6;j++) {
                    double l=j/6.0,h=(j+1)/6.0;
                    awning.Face(Fold(a,h),Fold(b,h),Fold(b,l),Fold(a,l),tint);
                }
                awning.Face(Fringe(a),Fringe(b),Fold(b,1),Fold(a,1),tint);
                hem.Rod(Fringe(a),Fringe(b),.006,edge,5);
            }
        }
        ShaderMaterial fabric=new(){Shader=Load<Shader>("Materials/YardCanvas.gdshader")};
        fabric.SetShaderParameter("cloth",SurfaceMap("Twill"));
        fabric.SetShaderParameter("stains",SurfaceMap("Wear"));
        awning.Build(hut,fabric);
        hem.Build(hut,Scenery.Finish(doubleSided:true));
        Tube(hut,_iron,V(-3.24,2.562,1.165),V(3.24,2.562,1.165),.024,9);
        foreach(int s in new[]{-1,1})
            Tube(hut,_iron,V(s*3.056,1.914,.125),V(s*3.056,2.562,1.165),.033,8);
    }
}
