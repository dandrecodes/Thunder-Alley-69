using Godot;
using static System.Math;
using static Bellflower.Shop;
namespace Bellflower;

public sealed partial class Garage
{
    static double LotCenter(int lot)=>(lot-2)*15.6+4.7+(lot>=3?2.55:0);

    // Coordinates follow the drive. The street runs along Z and +X looks west.
    void Shoreline(Node3D yard,Scenery detail,Material leaves,Material stone,bool wet)
    {
        var coast=Group(yard,"Pacific overlook");
        Horizon(coast,wet);
        var random=new Random(1969);
        double Rand(double max)=>random.NextDouble()*max;

        // Plant the ends of the lots with a break for the path down to the beach.
        // Fewer, broader leaves preserve the outlines at this distance.
        var shrubs=new[]{Shrub(632,0,true),Shrub(818,1,true),Shrub(101,0,true)};
        var beds=shrubs.Select(_=>new List<Transform3D>()).ToArray();
        void Bush(double x,double z,double w,double h,int type) {
            var pose=new Transform3D(new Basis(Up,(float)Rand(Tau)),V(x,-.092,z));
            beds[type].Add(pose.ScaledLocal(V(w,h,w*.93)));
        }
        for(int row=0;row<5;row++) {
            double lane=LotCenter(row)-7.103;
            for(int s=-1;s<=1;s+=2) {
                for(int i=0;i<5;i++) {
                    double x=27.6+i*1.97+Rand(.27);
                    double z=lane+s*(2.02+Rand(.5)+.083*i);
                    Bush(x,z,.84+Rand(.74),(.48+Rand(.94))*(row==3?.37:1),random.Next(shrubs.Length));
                }
            }
            if(row is not (2 or 3)) {
                for(int j=-3;j<=3;j++)
                    Bush(34.73+Rand(1.1),lane+j*.95,1.52+Rand(.49),1.02+Rand(1.37),random.Next(shrubs.Length));
            }
        }
        // The footpath narrows after the last driveway, then follows the bluff down.
        var rails=ColorOf("a18a68");
        for(int s=-1;s<=1;s+=2) {
            Vector3 Post(int i)=>V(29.56+i*1.97,-.056-Max(0,i-3)*.842,-2.403+s*(1.53-Min(i,3)*.152));
            for(int i=0;i<=5;i++) {
                var p=Post(i);
                detail.Solid(p+Up*.398f,V(.096,.947,.096),rails*.81f);
                if(i==5)continue;
                var step=Post(i+1)-p;
                foreach(float h in new[]{.32f,.803f})
                    detail.Solid(p+step*.5f+Up*h,step,Up*.069f,Z*.067f,rails);
            }
            for(int j=0;j<6;j++)Bush(31+j*.94,-2.38+s*(1.25+Rand(.27)),.58+Rand(.4),.31+Rand(.37),j%3);
        }
        for(int j=0;j<3;j++)Box(coast,stone,V(32.48+1.585*j,-.084,-2.403),V(1.574,.136,2.86-j*.32));
        for(int i=0;i<9;i++)detail.Solid(V(36.67+i*.349,-.148-i*.15,-2.403),V(.352,.275,2.21),ColorOf("b29e82"));
        for(int i=0;i<6;i++) {
            double width=.55+Rand(.55);
            Bush(36.06+Rand(.56),-4.31+Rand(.89),width,.39+Rand(.45),i%3);
            Bush(36.06+Rand(.56),-.95+Rand(.71),width,.47+Rand(.55),(i+1)%3);
        }
        for(int i=0;i<beds.Length;i++)
            StaticGeometry.Instances(coast,shrubs[i],leaves,beds[i],false);

        // The next block drops down the slope. The taller palms rise above
        // the roofs and the shorter clusters break up the edge of the bluff.
        var palms=new[]{Neighborhood.Palm(274,9.87f,0,true),Neighborhood.Palm(68,12.1f,0,true)};
        var groves=new[]{new List<Transform3D>(),new List<Transform3D>()};
        void Palm(double x,double z,double top,double size) {
            int n=random.Next(2);
            var pose=new Transform3D(new Basis(Up,(float)Rand(Tau)),V(x,-6.2,z));
            groves[n].Add(pose.ScaledLocal(V(size,(top+6.2)/(n==0?9.87:12.1),size)));
        }
        for(int i=-15;i<=15;i++) {
            double z=i*4.5+Rand(1.75);
            if(z is >-14 and <5)continue;
            Palm(44+Rand(25),z,1.62+Rand(6.52),.47+Rand(.43));
        }
        Palm(53,-10.34,4.62,.57);
        Palm(48,-7.47,3.38,.39);
        Palm(47,-1.87,4.32,.44);
        Palm(58,-1.27,2.87,.38);
        for(int i=0;i<groves.Length;i++)
            StaticGeometry.Instances(coast,palms[i],leaves,groves[i],false);
    }

    void Horizon(Node3D coast,bool wet)
    {
        var shader=Load<Shader>("Materials/GarageSea.gdshader");
        var sea=new ShaderMaterial{Shader=shader};
        sea.SetShaderParameter("wet",wet);
        var land=new ShaderMaterial{Shader=shader};
        land.SetShaderParameter("wet",wet);
        land.SetShaderParameter("water",false);
        _horizon.Add(sea);_horizon.Add(land);
        var ocean=new Scenery();
        var islands=new Scenery();
        Vector3 At(double a,double h,double distance)=>V(distance*Cos(a),distance*h,distance*Sin(a));
        for(int i=-16;i<16;i++) {
            double a=i*.099,b=(i+1)*.099;
            ocean.Face(At(a,-.15,115),At(b,-.15,115),At(b,-.0014,115),At(a,-.0014,115),Colors.White);
        }
        // A hazy island and nearer, sunlit headlands. Relief gets finer and
        // lower towards the two tips. The open channel is straight ahead.
        void Ridge(double start,double end,double height,double depth,double radius,string tint,int seed) {
            var rng=new Random(seed);
            var paint=ColorOf(tint);
            double wobble=0, previous=0;
            int count=(int)Ceiling((end-start)*440);
            for(int i=1;i<=count;i++) {
                double f=(double)i/count,a=start+(end-start)*(i-1)/count,b=start+(end-start)*f;
                wobble=wobble*.91+(rng.NextDouble()-.5)*.033;
                double y=height*Pow(Sin(PI*f),.85)*(.86+.14*Sin(19*f+seed)+.058*Cos(48*f)+wobble);
                var color=paint*(float)(1+.016*Sin(52*f)+wobble*.13);
                // The opaque shader reads vertex alpha as the strength of the
                // terrain detail. The sails share this surface and stay clear.
                color.A=1;
                islands.Face(At(a,depth,radius),At(b,depth,radius),
                    At(b,depth+y,radius),At(a,depth+previous,radius),color);
                previous=y;
            }
        }
        Ridge(-.307,-.059,.021,-.002,108,"a5b6c3",53);
        Ridge(-1.43,-.139,.084,-.007,102,"708d9e",13);
        Ridge(-.039,.442,.063,-.005,104,"859eae",7);
        Ridge(-.017,.308,.051,-.009,98,"627e86",5);
        Ridge(.508,1.47,.117,-.008,98,"738d99",17);
        Ridge(.579,1.24,.081,-.013,97,"708679",135);
        void Sail(double angle,double drop,double size) {
            Vector3 Point(double x,double y)=>At(angle+x*size,-drop+y*size,91);
            Color Flat(string code)=>new(ColorOf(code),0);
            islands.Triangle(Point(-.35,.17),Point(.06,1),Point(-.08,.16),Flat("fff4db"));
            islands.Triangle(Point(-.04,.14),Point(.364,.22),Point(.078,.86),Flat("cedfe1"));
            islands.Face(Point(-.3,0),Point(.316,0),Point(.47,.099),Point(-.34,.084),Flat("223943"));
            islands.Face(Point(-.19,.084),Point(.18,.093),Point(.085,.139),Point(-.15,.141),Flat("d8e0dc"));
            islands.Triangle(Point(-.38,.03),Point(-.29,-.017),Point(-1,-.022),Flat("c8dde4"));
        }
        Sail(-.068,.018,.011);
        Sail(-.142,.011,.0075);
        Sail(.531,.018,.013);
        Sail(-.55,.016,.014);
        ocean.Build(coast,sea,false)!.ExtraCullMargin=9;
        islands.Build(coast,land,false)!.ExtraCullMargin=9;
    }
}
