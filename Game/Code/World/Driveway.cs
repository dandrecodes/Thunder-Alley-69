using Godot;
using static System.Math;
using static Bellflower.Shop;
namespace Bellflower;

public sealed partial class Garage
{
    readonly Dictionary<string,Node3D> _neighbors=[];
    void Yard()
    {
        var yard=Group(_shop,"Outside");
        var lawn=Map("dry_ground_01",3.31,"799147");
        var cement=Map("concrete_pavement",3.473,"d4cfc4");
        var edge=Map("white_plaster_02",2.313,"c8bcb0");
        var curb=Map("concrete_floor_worn_02",4.751,"decbb6");
        var asphalt=Map("worn_asphalt",5.35,"c6bfb9");
        // End the lots at the brow of the bluff so the water can be seen below.
        Box(yard,lawn,V(1.75,-.189,0),V(69.5,.25,117));
        _air.Dampen(asphalt);
        _air.Dampen(cement);
        Box(yard,asphalt,V(15.414,-.159,0),V(7.99,.207,115));
        // Separate paving slabs, rolled curbs and runoff channels.
        for(int j=-5;j<=5;j++) {
            double z=4.18*j-.29;
            Box(yard,cement,V(10.791,-.065,z),V(1.594,.13,4.16));
            Box(yard,cement,V(20.306,-.065,z),V(2.011,.13,4.16));
            Box(yard,curb,V(19.249,-.105,z),V(.196,.21,4.174));
            if(Abs(j)>0)Box(yard,curb,V(11.603,-.105,z),V(.195,.21,4.174));
        }
        Box(yard,curb,V(11.687,-.064,-.29),V(.312,.065,4.18)).Rotation=V(0,0,-.187);
        for(int i=-1;i<=1;i++) for(int j=0;j<2;j++) {
            var p=V(6.014+2.658*j,-.069,-.29+i*2.44);
            Box(yard,curb,p,V(2.648,.135,2.43));
        }
        Box(yard,curb,V(9.681,-.068,-.29),V(.653,.135,7.298));
        for(int s=-1;s<=1;s+=2) {
            Box(yard,edge,V(7.317,-.019,s*3.727-.29),V(5.337,.146,.139));
            Box(yard,edge,V(15.425+s*3.481,-.091,0),V(.488,.089,52));
        }
        Scenery detail=new();
        var poles=Map("brown_planks_04",2.615,"8a7056");
        var wood=ColorOf("976c48");
        var cream=ColorOf("e4d9ba");
        var iron=ColorOf("33312b");
        var gray=ColorOf("858882");
        var trees=new[]{Neighborhood.Palm(14,8.151f,1,true),Neighborhood.Palm(25,11.34f,1,true),Neighborhood.Palm(41,7.197f,1,true)};
        var leaves=Scenery.Foliage();
        var random=new Random(486);
        var shrubs=new[]{Shrub(632,0),Shrub(818,1),Shrub(101,0),Shrub(483,2),Shrub(127,0)};
        double Rand(double n)=>random.NextDouble()*n;
        void Hedge(double x,double z,double width,double height,int type,bool front=false) {
            var shrub=Render(yard,shrubs[type],leaves,V(x,-.067,z));
            shrub.Rotation=V(0,front?1.57+Rand(.28):Rand(.31),0);
            shrub.Scale=V(width*(.817+Rand(.21)),height,width);
        }
        Dictionary<Material,ShaderMaterial> canopy=[];
        void Tree(double x,double z,double width,double height) {
            var plant=Scene(yard,"World/Roadside.glb");
            plant.Position=V(x,-.083,z);plant.Scale=V(width,height,width);
            plant.Rotation=V(0,Rand(Tau),0);
            foreach(var m in Walk(plant).OfType<MeshInstance3D>()) {
                m.LodBias=.732f;
                for(int i=0;i<m.Mesh.GetSurfaceCount();i++) {
                    if(m.Mesh.SurfaceGetMaterial(i) is not StandardMaterial3D leaf ||
                        !leaf.ResourceName.StartsWith("Leaf",StringComparison.Ordinal))continue;
                    if(!canopy.TryGetValue(leaf,out var mat)) {
                        mat=new ShaderMaterial{Shader=Load<Shader>("Materials/GardenLeaves.gdshader")};
                        mat.SetShaderParameter("tint",leaf.AlbedoColor);
                        canopy.Add(leaf,mat);
                    }
                    m.SetSurfaceOverrideMaterial(i,mat);
                }
            }
        }
        // The back yard can be seen through the real sash window.
        for(int s=-1;s<=1;s+=2) {
            double z=s>0?6.591:-8.94;
            for(int k=-13;k<17;k++) {
                double x=k*.648;
                double y=1.687+Rand(.103);
                detail.Solid(V(x,y*.5,z),V(.645,y,.069),wood*(float)(.81+Rand(.26)));
                if(k%4==0)detail.Solid(V(x+.27,.898,z),V(.13,1.873,.112),wood*.73f);
                if(k<15&&k%2==0)Hedge(x,z-.714*s,1.233,.934+Rand(.61),random.Next(5),true);
            }
            detail.Solid(V(1,1.324,z-s*.065),V(19.31,.081,.057),wood*.73f);
            detail.Solid(V(1,.412,z-s*.065),V(19.31,.082,.056),wood*.73f);
        }
        Tree(.174,9.7,1.41,1.309);Tree(4.961,8.97,.919,.908);Tree(-5.2,7.95,1.46,1.572);
        Tree(9.317,-6.734,1.25,1.171);
        Neighborhood.Bungalow(yard,V(-2,-.054,16.196),PI,"d2c1a9");
        string[] colors=["edcbc1","a0b4b2","f1e0c0","c4b2a3","fff7ec"];
        for(int i=0;i<5;i++) {
            double z=LotCenter(i);
            double hx=i==3?25.81:26.137+(i%2)*1.45;
            Neighborhood.Bungalow(yard,V(hx,-.056,z),-PI/2,colors[i],i,_windows);
            var porch=V(hx-.24,1.67,z+.583);
            Tube(yard,_porchGlass,porch-Up*.13f,porch+Up*.13f,.074,8,false);
            _lamps.Add(Bulb(yard,porch-X*.16f,"ffbc73",1.88,4.14));
            Box(yard,cement,V((hx+21.3)*.5,-.06,z-.33),V(hx-21.3,.105,1.358));
            Box(yard,curb,V(26.476,-.068,z-7.103),V(10.423,.117,3.276));
            var post=V(21.905,-.061,z+1.173);
            detail.Solid(post+Up*.506f,V(.105,1.051,.105),wood);
            detail.Solid(post+Up*.936f-X*.156f,V(.48,.094,.098),wood);
            detail.Solid(post+Up*1.152f-X*.128f,V(.464,.286,.268),i%2==0?iron:cream);
            detail.Rod(post+V(-.363,1.291,0),post+V(.107,1.291,0),.135,i%2==0?iron:cream,12);
            detail.Solid(post+V(-.126,1.353,-.148),V(.172,.034,.022),ColorOf("ba2714"));
            var tree=Render(yard,trees[i%3],leaves,V(22.918,-.068,z-4.136));
            tree.Rotation=V(0,i*.721,0);
            Render(yard,trees[(i+2)%3],leaves,V(hx+4.78,-.068,z+6.45));
            Tree(hx-.63,z+5.117,1.154+Rand(.433),1.057+Rand(.494));
            Tree(hx+9.34,z-(i==3?2.13:4.22),i==3?1.61:2.31,1.89);
            if(i==2)Tree(22.931,z-3.141,.934,1.283);
            for(int j=-4;j<=4;j++) {
                if(j!=0)Hedge(hx-.635,z+j*1.066+.067,1.32,.749+Rand(.55),random.Next(5));
                if(j>=2||j<=-2)Hedge(21.979,z+j*1.116+.21,1.235,.44+Rand(.304),random.Next(5));
            }
            for(int j=0;j<=11;j++) {
                var p=V(21.43,-.06,z+1.314+j*.434);
                if(j%5==0)detail.Solid(p+Up*.483f,V(.108,.971,.109),cream);
                if(j==11)continue;
                for(int a=0;a<2;a++) {
                    var b=p+Z*(a*.217f);
                    detail.Solid(b+Up*.448f,V(.041,.838,.123),cream);
                    detail.Triangle(b+V(-.02,.865,.062),b+V(-.02,.953,0),b+V(-.02,.865,-.062),cream);
                }
                if(j==0)foreach(double y in new[]{.232,.663})
                    detail.Solid(p+V(.056,y,2.387),V(.061,.081,4.776),cream*.86f);
            }
            if(i%2==1)continue;
            Vector3 pole=V(20.69,0,(i-2)*15.6+11.31);
            Tube(yard,poles,pole,pole+Up*8.862f,.156,12,true,.584);
            detail.Solid(pole+Up*8.17f,V(2.18,.144,.135),wood);
            StreetLight(yard,pole);
            detail.Rod(pole+V(0,6.145,.187),pole+V(0,7.073,.187),.307,gray,14);
            detail.Rod(pole+V(0,7.049,.187),pole+V(0,7.1,.187),.338,iron,14);
            for(int k=-1;k<=1;k++) {
                var p=pole+V(.814*k,8.43,0);
                detail.Rod(p-Up*.212f,p,.084,iron,8);
                if(i<4)for(int m=0;m<10;m++) {
                    Vector3 At(int n)=>p+V(0,-.903*Math.Sin(n*Math.PI/10),n*3.12);
                    detail.Rod(At(m),At(m+1),.021,iron,5);
                }
            }
        }
        // Keep the line from the back bumper to the opposite curb clear.
        foreach(var (name,z,yaw) in new[]{("f100",11.513,.008),("rambler",-12.172,-.019)}) {
            var car=Car.Create(Catalogue.Models[name]);
            car.Patina=.39;
            if(name=="f100"){car.Finish="994136";car.Roof="cfc9ad";}
            var parked=new CarModel(yard,car,false,false,false);
            _neighbors[name]=parked.Root;
            parked.Root.Position=V(17.927,-.052,z);
            parked.Root.Rotation=V(0,yaw,0);
        }
        for(int s=-1;s<=1;s+=2)for(int i=0;i<4;i++)Hedge(5.593+i*1.215,s*4.277-.291,1.267,.53+Rand(.47),i%4,true);
        Shoreline(yard,detail,leaves,curb,_air.Wet);
        detail.Build(yard);
        var outside=Bulb(yard,V(7.44,2.21,0),"e0efff",2.853,6);
        outside.OmniAttenuation=.8f;
    }

    // Cluster leaf pairs around branching stems, with a few flowering tips.
    internal static ArrayMesh Shrub(int seed,int flowers,bool distant=false)
    {
        var r=new Random(seed);
        float Rand(double n)=>(float)(r.NextDouble()*n);
        Scenery leaves=new();
        var baseColor=ColorOf(seed%3==0?"617037":"47572b");
        var flower=ColorOf(flowers==1?"c84c3a":"ffe6a9");
        int stems=distant?15:38;
        int count=distant?8:13;
        for(int k=0;k<stems;k++) {
            var direction=Z.Rotated(Up,Rand(Tau));
            float lean=.122f+Rand(.487);
            var stem=direction*lean+Up*(.938f-lean*.66f+Rand(.167));
            leaves.Rod(Up*.052f,stem,.0146,ColorOf("655033"),4,.213);
            for(int j=0;j<count;j++) {
                var leaf=Z.Rotated(Up,Rand(Tau));
                float t=.33f+j*.66f/(count-1);
                Vector3 p=stem*t;
                var far=p+leaf*((distant?.206f:.118f)+Rand(.121))+Up*(Rand(.23)-.094f);
                var side=leaf.Cross(Up)*((distant?.097f:.039f)+Rand(.039));
                var mid=(far+p)*.5f;
                var color=baseColor*(.448f+t*.61f+Rand(.34));
                leaves.Triangle(p,mid-side,far,color);
                leaves.Triangle(p,far,mid+side+Up*.048f,color*.92f);
                if(flowers>0 && j>=count-4 && r.Next(8)==0) {
                    var normal=(direction+leaf*.52f+Up*.48f).Normalized();
                    var bud=p+normal*.049f+Up*.036f;
                    var radial=normal.Cross(Up).Normalized();
                    for(int n=0;n<5;n++) {
                        var axis=radial.Rotated(normal,n*Mathf.Tau/5);
                        var edge=axis.Cross(normal)*.017f;
                        var tip=bud+axis*.043f+normal*.011f;
                        var joint=bud+axis*.023f;
                        leaves.Face(bud,joint+edge,tip,joint-edge,flower*(1-.037f*n));
                    }
                    leaves.Panel(bud+normal*.008f,radial*.016f,normal.Cross(radial)*.016f,ColorOf("e6a33a"));
                }
            }
        }
        return leaves.Make();
    }
}
