using Godot;
using System.Runtime.InteropServices;
using RD=Godot.RenderingDevice;
namespace Bellflower;

// Runs on linear HDR color, before glow, tone mapping and the 2D interface.
// Only main cameras get this compositor. The rear-view camera has its own viewport.
public partial class MotionBlur : CompositorEffect
{
    readonly StringName _scope=new("bellflower"), _source=new("shutter_input");
    Rid _shader,_pipeline,_linear,_nearest,_set,_copy;
    Rid _color,_depth,_velocity,_input;
    Transform3D _last;
    ulong _time;
    int _pairs;

    public static void Attach(Camera3D camera,int quality)
    {
        if(quality==0 || RenderingServer.GetCurrentRenderingMethod()!="forward_plus")return;
        var effect=new MotionBlur {
            EffectCallbackType=EffectCallbackTypeEnum.PostTransparent,
            NeedsMotionVectors=true,AccessResolvedColor=true,AccessResolvedDepth=true,
            _pairs=quality==2?6:3
        };
        var code=Shop.Load<RDShaderFile>("Materials/Shutter.glsl").GetSpirV();
        RenderingServer.CallOnRenderThread(Callable.From(()=>effect.Create(code)));
        camera.Compositor=new Compositor {CompositorEffects=[effect]};
        camera.TreeExiting+=()=>RenderingServer.CallOnRenderThread(Callable.From(effect.Release));
    }

    void Create(RDShaderSpirV code)
    {
        var rd=RenderingServer.GetRenderingDevice();
        _shader=rd.ShaderCreateFromSpirV(code,"Depth-aware shutter");
        _pipeline=rd.ComputePipelineCreate(_shader);
        using var sampler=new RDSamplerState {
            RepeatU=RD.SamplerRepeatMode.ClampToEdge,RepeatV=RD.SamplerRepeatMode.ClampToEdge
        };
        _nearest=rd.SamplerCreate(sampler);
        sampler.MinFilter=sampler.MagFilter=RD.SamplerFilter.Linear;
        _linear=rd.SamplerCreate(sampler);
    }

    void Release()
    {
        var rd=RenderingServer.GetRenderingDevice();
        // The shader owns the dependent pipeline and cached descriptor sets.
        foreach(var rid in new[]{_shader,_linear,_nearest})
            if(rid.IsValid)rd.FreeRid(rid);
        _pipeline=default;
    }

    static RDUniform Sample(int binding,Rid sampler,Rid texture)
    {
        var u=new RDUniform{UniformType=RD.UniformType.SamplerWithTexture,Binding=binding};
        u.AddId(sampler);
        u.AddId(texture);
        return u;
    }

    public override void _RenderCallback(int type,RenderData data)
    {
        if(!_pipeline.IsValid || data.GetRenderSceneBuffers() is not RenderSceneBuffersRD buffers)return;
        var size=buffers.GetInternalSize();
        var camera=data.GetRenderSceneData().GetCamTransform();
        ulong now=Time.GetTicksUsec(), delta=now-_time;
        bool cut=_time==0 || delta>90000 || camera.Origin.DistanceSquaredTo(_last.Origin)>16 ||
            camera.Basis.Z.Dot(_last.Basis.Z)<.94f;
        _time=now;
        _last=camera;
        if(size.X<=0 || size.Y<=0)return;

        var rd=RenderingServer.GetRenderingDevice();
        var color=buffers.GetColorLayer(0,false);
        var depth=buffers.GetDepthLayer(0,false);
        var velocity=buffers.GetVelocityLayer(0,false);
        if(!velocity.IsValid || !depth.IsValid || !color.IsValid)return;
        if(_color!=color || _depth!=depth || _velocity!=velocity || !rd.UniformSetIsValid(_set) || !rd.UniformSetIsValid(_copy)) {
            // Scene buffers own and invalidate this image when the viewport resizes.
            _input=buffers.CreateTexture(_scope,_source,RD.DataFormat.R16G16B16A16Sfloat,
                (uint)(RD.TextureUsageBits.StorageBit|RD.TextureUsageBits.SamplingBit),
                RD.TextureSamples.Samples1,size,1,1,true,false);
            using var scene=Sample(0,_linear,_input);
            using var speed=Sample(1,_nearest,velocity);
            using var z=Sample(2,_nearest,depth);
            using var target=new RDUniform {UniformType=RD.UniformType.Image,Binding=3};
            target.AddId(color);
            Godot.Collections.Array<RDUniform> bindings=[scene,speed,z,target];
            _set=UniformSetCacheRD.GetCache(_shader,0,bindings);
            using var source=Sample(0,_linear,color);
            using var scratch=new RDUniform {UniformType=RD.UniformType.Image,Binding=3};
            scratch.AddId(_input);
            _copy=UniformSetCacheRD.GetCache(_shader,0,[source,speed,z,scratch]);
            _color=color;_depth=depth;_velocity=velocity;
        }
        // Sample an immutable frame. In-place neighbourhood reads race other workgroups.
        // A 6 ms exposure at 60 Hz, capped for fast displays and slow frames.
        float exposure=Math.Clamp(6000f/Math.Max(1UL,delta),.14f,.85f);
        Span<float> parameters=stackalloc float[]{size.X,size.Y,0,_pairs,now%4096,0,0,0};
        long list=rd.ComputeListBegin();
        rd.ComputeListBindComputePipeline(list,_pipeline);
        rd.ComputeListBindUniformSet(list,_copy,0);
        rd.ComputeListSetPushConstant(list,MemoryMarshal.AsBytes(parameters),32);
        rd.ComputeListDispatch(list,(uint)(size.X+7)/8,(uint)(size.Y+7)/8,1);
        rd.ComputeListAddBarrier(list);
        parameters[2]=cut?-1:exposure;
        rd.ComputeListBindUniformSet(list,_set,0);
        rd.ComputeListSetPushConstant(list,MemoryMarshal.AsBytes(parameters),32);
        rd.ComputeListDispatch(list,(uint)(size.X+7)/8,(uint)(size.Y+7)/8,1);
        rd.ComputeListEnd();
    }
}
