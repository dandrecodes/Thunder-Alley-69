using Godot;
using static System.Math;
using System.Runtime.InteropServices;

namespace Bellflower;

// Render the outside mic ahead of playback. Only value snapshots go to the worker.
// Variable propagation delay gives Doppler without pitching the engine twice.
internal static class FlybyAudio
{
    const int Rate=FiringOrder.SampleRate, Block=256;
    public static Task<byte[]> Prepare(Dyno setup,PassMotion motion,FlybyShot shot,bool wet,CancellationToken token)
    {
        var profile=EngineProfile.From(setup);
        var frame=EngineFrame.Rev(setup,motion.Rpm,.7,EngineMic.Outside) with {Gear=motion.Gear};
        return Task.Run(()=>Render(profile,frame,motion,shot,wet,token),token);
    }
    public static AudioStreamWav Stream(byte[] pcm)=>new() {
        Format=AudioStreamWav.FormatEnum.Format16Bits,Stereo=true,MixRate=Rate,Data=pcm
    };
    static byte[] Render(EngineProfile profile,EngineFrame frame,PassMotion path,FlybyShot shot,bool wet,CancellationToken token)
    {
        using var voice=new FiringOrder(profile);
        int length=(int)(shot.Duration*Rate);
        float[] source=new float[length],block=new float[Block*2],mix=new float[length*2];
        for(int i=-Rate/4;i<length;) {
            token.ThrowIfCancellationRequested();
            double t=(double)i/Rate;
            var now=frame with {Rpm=(float)path.Revs(t),Gas=(float)PassMotion.Gas(t)};
            int n=Min(Block,i<0?-i:length-i);
            voice.Render(now,block.AsSpan(0,n*2));
            if(i>=0)for(int j=0;j<n;j++)source[i+j]=(block[2*j]+block[2*j+1])*.5f;
            i+=n;
        }
        var rng=new Random(387);
        double air=0,tire=0,wind=0,low=0,high=0;
        double gap=shot.Gap,lead=shot.Lead;
        double peak=.001;
        int echo=shot.Set switch {Backdrop.Port=>2160,Backdrop.Canyon=>6260,Backdrop.Neon=>3301,_=>0};
        for(int i=0;i<length;i++) {
            if(i%4096==0)token.ThrowIfCancellationRequested();
            double t=(double)i/Rate;
            double x=path.Distance(t),r=Sqrt(x*x+gap*gap);
            double read=Max(0,i-(r-gap)*Rate/343);
            int k=(int)read;
            double engine=source[k]+(source[Min(k+1,length-1)]-source[k])*(read-k);
            double near=gap/r;
            // The wide camera looks up the road. Centre the image at the point
            // it looks at, but keep peak loudness at the physical closest pass.
            double lateral=x+lead;
            double pan=.98*lateral/Sqrt(lateral*lateral+gap*gap*.53)*shot.Direction*shot.Bank;
            double fade=Clamp(t*6,0,1)*Clamp((shot.Duration-t)*3,0,1);
            double noise=rng.NextDouble()*2-1;
            air+=(noise-air)*.048;tire+=(noise-tire)*.47;wind+=(air-wind)*.008;
            low+=(engine-low)*(.17+.77*near);
            high+=(noise-high)*.13;
            double rush=(air-wind)*.32+(tire-high)*(wet?.128:.061);
            double sound=low*Pow(near,.92)+rush*near*near;
            if(shot.Pan)sound*=1-.65*Clamp((x-28)/17,0,1);
            // A quiet bed stays fixed at the roadside while the car crosses it.
            double ambient=shot.Set switch {
                Backdrop.Pacific=>wind*(.32+.12*Cos(3*t))+high*.014,
                Backdrop.Port=>wind*.15+.003*Sin(Tau*59*t),
                Backdrop.Home or Backdrop.Canyon when shot.Light==Light.Night=>
                    .003*Sin(Tau*3780*t)*Max(0,Sin(19*t))*Max(0,Sin(231*t)),
                _=>wind*.115
            };
            if(wet)ambient+=.005*noise;
            for(int c=0;c<2;c++) {
                int s=i*2+c;
                double sample=sound*Sqrt(.5*(1+(c==0?-pan:pan)))+ambient;
                if(echo>0&&i>echo+271)sample+=mix[s-2*(echo+c*271)+(c==0?1:-1)]*.19;
                mix[s]=(float)(sample*fade);
                peak=Max(peak,Abs(mix[s]));
            }
        }
        var pcm=new byte[mix.Length*2];
        var samples=MemoryMarshal.Cast<byte,short>(pcm.AsSpan());
        double gain=Min(3.1,.82/peak);
        for(int i=0;i<mix.Length;i++)samples[i]=(short)(mix[i]*gain*short.MaxValue);
        return pcm;
    }
}
