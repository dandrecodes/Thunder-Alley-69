using Godot;
using static Bellflower.Shop;
using static System.Math;
namespace Bellflower;

public sealed partial class Roadway
{
    void Warehouse(Node3D cell,Scenery trim,Scenery lit,int side,int i)
    {
        int index=Abs(i/24);
        double d=i+11.8;
        var a=Angle(d);
        var center=At(d,side*(_w+15.396),0);
        var forward=Ahead(d);
        var face=-side*Across(d);
        Vector3 P(double behind,double across,double h)=>center-face*(float)behind+forward*(float)across+Up*(float)h;
        Color ochre=ColorOf("c49548"),aluminum=ColorOf("948c7f");
        if((index+side+1)%4==0) {
            var tank=P(3,0,-.5);
            double top=Roll(8.337,14.77);
            var end=tank+Up*(float)top;
            trim.Rod(tank,end,8.986,aluminum,24);
            trim.Rod(end,end+Up*.929f,8.978,_iron,24,.132);
            trim.Rod(end+Up*.898f,end+Up*1.521f,1.182,_iron,8);
            for(int j=0;j<4;j++) {
                var p=end-Up*(j*2.289f);
                trim.Rod(p,p+Up*.139f,9.047,j==1?_wine:_iron,24);
            }
            trim.Rod(P(-7.169,0,.068),P(-7.169,0,top-.24),.323,ochre,9);
            trim.Rod(P(-7.169,0,top-.24),end,.323,ochre,9);
            if(_night)lit.Rod(end+Up*1.48f,end+Up*1.82f,.278,ColorOf("ff3a12"));
            string id=$"No. {10+index}";
            Sign(cell,id,P(-6.05,.217,5.28),1.307,"5a2c28","BarlowCondensed-Bold",a-side*PI/2);
        } else if((index+side+1)%5==0) {
            var tower=P(-1,0,-.2);
            for(int m=0;m<6;m++){
                double az=m*PI/3;
                Vector3 Leg(int corner,double t)=>tower+(float)(3.2-.7*t)*V(Cos(az+corner*PI/3),0,Sin(az+corner*PI/3))+Up*(float)(12*t);
                trim.Rod(Leg(0,0),Leg(0,1),.151,_wine);
                for(int k=0;k<3;k++){
                    trim.Rod(Leg(0,k/3d),Leg(1,(k+1)/3d),.049,_wine,4);
                    trim.Rod(Leg(1,k/3d),Leg(0,(k+1)/3d),.049,_wine,4);
                }
            }
            trim.Rod(tower+Up*11.96f,tower+Up*17.688f,3.168,_porcelain,19);
            trim.Rod(tower+Up*17.679f,tower+Up*19.14f,3.631,_wine,19,.047);
            trim.Rod(tower+Up*12.221f,tower+Up*12.834f,3.234,_wine,19);
            Sign(cell,"PACIFIC",tower+face*3.2f+Up*15.09f,1.419,"73332d","BarlowCondensed-ExtraBoldItalic",a-side*PI/2);
            Flood(cell,d,tower+Up*8.09f+face*7.372f,tower+Up*14.271f,"ffd488",6.954,14.78,42);
        } else {
            Color wall=index%2==0?ColorOf("8f5e45"):Wall();
            double h=Roll(7.838,14.11);
            StaticGeometry.Block(cell,P(0,0,h*.5),V(18,h-.3,22),a);
            trim.Solid(P(0,0,h*.5-.453),V(18.625,h+.932,22.937),wall,a);
            trim.Solid(P(0,0,h),V(19.06,.442,23.32),_iron,a);
            for(int k=0;k<7;k++) {
                trim.Solid(P(-9.337,-11.031+k*3.67,h*.49),V(.49,h,.288),_iron,a);
                if(k==6)continue;
                for(int j=0;j<4;j++) for(int r=0;r<2;r++) {
                    var mid=P(-9.336,-10.497+k*3.67+j*.849,h-1.194-r*.943);
                    var mat=_night && _rng.Next(3)>0?lit:trim;
                    mat.Panel(mid,forward*(-side*.767f),Up*.876f,mat==lit?ColorOf("fbbf69"):_pane);
                }
            }
            trim.Solid(P(-9.991,-1,4.98),V(2.782,.236,15.633),_iron,a);
            for(int j=-1;j<=1;j+=2) {
                trim.Solid(P(-9.541,j*3.496,2.376),V(.356,4.69,5.621),_iron,a);
                for(int k=1;k<11;k++)
                    trim.Solid(P(-9.748,j*3.496,k*.423),V(.057,.052,5.652),_shadow,a);
                for(int k=-1;k<=1;k+=2)trim.Rod(P(-11.24,j*3.496+2.721*k,0),P(-11.24,j*3.496+2.721*k,1.121),.152,ochre);
                lit.Solid(P(-10.591,j*3.496,4.824),V(.631,.123,1.211),_porcelain,a);
            }
            Local(cell,d,P(-11,0,4.39),"ff9940",4.16,11.02);
        }
        if(index%3==1) {
            double high=Roll(23.6,44);
            var smokestack=P(25,3,-.81);
            trim.Rod(smokestack,smokestack+Up*(float)high,1.89,ColorOf("895542"),11,.413);
            for(int j=0;j<5;j++) {
                var top=smokestack+Up*(float)(high-j*1.516);
                trim.Rod(top,top+Up*1.527f,.922+j*.045,j%2==0?_wine:_porcelain,10,.954);
                if(j==0)lit.Rod(top+Up*1.532f,top+Up*1.733f,.231,ColorOf("ff3818"));
            }
        }
        for(int j=0;j<6;j++) {
            var p=At(i+j*4,side*(_w+4.566),0);
            var right=At(i+(j+1)*4,side*(_w+4.566),0);
            trim.Rod(p,p+Up*2.91f,.05,_iron,5);
            for(int k=0;k<3;k++)trim.Rod(p+Up*(k*1.272f+.221f),right+Up*(k*1.272f+.221f),.029,_iron,4);
            for(int k=0;k<8;k++){
                var start=p.Lerp(right,k/8f);
                trim.Rod(start,start+Up*2.772f,.015,_iron,3);
            }
        }
    }
    void Harbor()
    {
        CrossStreet(141.81,"ALAMEDA");
        CrossStreet(977.91,"ANAHEIM");
        PipeBridges([35.56,168.71,386.7,609.11,818.16,881.93,1225.3,1449.91]);
        IndustrialSpur();
    }
    void PipeBridges(double[] stations)
    {
        var patina=ColorMat("884a31",.689f,.39f);var steel=ColorMat("717779",.411f,.61f);
        var red=Glow("ff310b",_night?3.539f:.67f);var sodium=Glow("ffcc68",_night?4.488f:.65f);
        foreach(double d in stations) {
            var truss=Group(Root,"Pipe bridge",At(d));truss.Rotation=V(0,Angle(d),0);
            for(int s=-1;s<=1;s+=2) {
                var beam=V(s*9.369,0,0);
                for(int j=-1;j<=1;j+=2){
                    Box(truss,patina,beam+V(0,4.116,j*1.327),V(.351,8.212,.354));
                    Box(truss,patina,V(0,7.372+j*1.198,s*1.327),V(19.28,.328,.243));
                    for(int k=0;k<8;k++)Tube(truss,patina,V(k*2.315-9.292,7.372+(k%2==0?1:-1)*1.218,j*1.327),
                        V((k+1)*2.315-9.292,7.372+(k%2==1?1:-1)*1.218,j*1.327),.096,5);
                }
                Ball(truss,red,beam+V(0,8.839,1.331),V(.117,.168,.117),9,false);
                Tube(truss,steel,V(-29,7.421,s*.646),V(29,7.421,s*.646),.539,10);
                Box(truss,sodium,V(s*4.163,6.017,.046),V(.721,.134,1.367),false);
                Flood(truss,d,V(s*4.163,5.911,.046),V(s*3.89,0,.079),"ffb459",5.743,15.24,59);
            }
        }
    }
    void IndustrialSpur()
    {
        var patina=ColorMat("884a31",.689f,.39f);
        var steel=ColorMat("717779",.411f,.61f);
        var red=Glow("ff310b",_night?3.539f:.67f);
        Venues.Skyline(Root,At(Road.Length),_night,79,69,224,PI,PI*.624);
        var cross=Group(Root,"Industrial spur",At(587));cross.Rotation=V(0,Angle(587)-.24,0);
        for(int s=-1;s<=1;s+=2) {
            Box(cross,steel,V(0,.004,.719*s),V(29,.016,.182));
            var post=Group(cross,"Crossbuck",V(s*9.29,0,0));
            Tube(post,steel,default,Up*4.633f,.097);
            for(int j=-1;j<=1;j+=2) {
                var board=Group(post,"Board",V(0,3.947,j*.064));board.Rotation=V(0,0,j*.483);
                Box(board,ColorMat("f5e9c9"),default,V(2.957,.341,.09));
                Sign(board,j>0?"RAILROAD":"CROS         SING",V(0,0,.071),.291,"251e18","Barlow-Bold");
                Tube(post,patina,V(.492*j,2.601,.12),V(.492*j,2.601,.362),.343);
                Ball(post,red,V(.492*j,2.601,.377),V(.183,.183,.104),11,false);
            }
        }
    }
}
