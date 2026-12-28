using Godot;
using static Bellflower.Shop;
using static System.Math;

namespace Bellflower;

public sealed partial class CarModel
{
    const float BeamAngle=25;
    const double AimDown=.042;
    static ImageTexture? _lowBeam;
    static StandardMaterial3D? _reflector,_prisms;

    // Directions are slopes relative to the lamp, positive right and down.
    // The cutoff rises on the shoulder side. The wider, lower lobe fills the
    // foreground without putting the full intensity on the pavement at our feet.
    static ImageTexture LowBeam()
    {
        const int size=256;
        byte[] pixels=new byte[size*size*4];
        double span=Tan(BeamAngle*PI/180);
        static double Lobe(double x,double y)=>Exp(-x*x-y*y);
        for(int row=0;row<size;row++) {
            double down=AimDown+span*((2*row+1.0)/size-1);
            for(int col=0;col<size;col++) {
                double x=span*((2*col+1.0)/size-1);
                double cutoff=.013-.024*Mathf.SmoothStep(.005f,.18f,(float)x);
                double shade=Mathf.SmoothStep((float)cutoff-.014f,(float)cutoff+.014f,(float)down);
                double reach=.78*Lobe((x-.008)/.127,(down-.024)/.036);
                double spread=.24*Lobe(x/.32,(down-.068)/.117);
                double near=.075*Lobe(x/.40,(down-.20)/.175);
                double shoulder=.13*Lobe((x-.175)/.14,(down-.041)/.051);
                double power=(reach+spread+shoulder+near)*shade+.018*Lobe(x/.29,down/.19);
                // Projector textures are sampled as sRGB.
                byte value=(byte)Round(255*Pow(Min(power,1),1/2.2));
                int i=(row*size+col)*4;
                pixels[i]=pixels[i+1]=pixels[i+2]=value;
                pixels[i+3]=255;
            }
        }
        using var image=Image.CreateFromData(size,size,false,Image.Format.Rgba8,pixels);
        image.GenerateMipmaps();
        return ImageTexture.CreateFromImage(image);
    }

    void AddHeadlight(Vector3 pos)
    {
        var beam=Spot(Chassis,pos,pos+V(Sign(pos.X)*.012,-AimDown,-1),"ffe6ba",70,78,BeamAngle,true);
        beam.LightProjector=_lowBeam??=LowBeam();
        beam.LightSpecular=.018f;
        beam.LightVolumetricFogEnergy=.088f;
        beam.SpotAttenuation=.57f;
        beam.SpotAngleAttenuation=.82f;
        beam.ShadowBias=.024f;
        beam.ShadowNormalBias=.43f;
        beam.LightSize=0;
        beam.ShadowBlur=1.26f;
        Beams.Add(beam);
    }
}
