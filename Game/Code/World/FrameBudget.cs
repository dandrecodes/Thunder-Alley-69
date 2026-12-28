using Godot;
namespace Bellflower;

// Keep the interface at native resolution. Only resize 3D buffers after
// sustained pressure, then leave time for temporal histories to settle.
internal sealed class FrameBudget
{
    Viewport _viewport=null!;
    Rid _rid;
    bool _active;
    double _over,_under,_settle;
    int _level,_limit;
    public void Configure(Viewport viewport,bool enabled,int quality)
    {
        _viewport=viewport;
        _rid=viewport.GetViewportRid();
        _active=enabled;
        _limit=quality switch {0=>6,1=>5,_=>4};
        RenderingServer.ViewportSetMeasureRenderTime(_rid,enabled);
        Set(0);
    }
    void Set(int level)
    {
        _level=level;
        _viewport.Scaling3DScale=1-.05f*level;
        _over=_under=0;
        _settle=.39;
    }
    public void Tick(double dt)
    {
        if(!_active)return;
        double ms=RenderingServer.ViewportGetMeasuredRenderTimeGpu(_rid);
        Sample(ms>0?ms:dt*1000,dt);
    }
    internal void Sample(double ms,double dt)
    {
        if(dt<=0 || dt>.12 || ms>120)return;
        if(_settle>0){_settle-=dt;return;}
        _over=ms>16.1?_over+dt:Math.Max(0,_over-dt*2);
        _under=ms<11.8?_under+dt:Math.Max(0,_under-dt*3);
        if(_over>.42 && _level<_limit)Set(Math.Min(_limit,_level+(ms>22?2:1)));
        else if(_under>1.45 && _level>0)Set(_level-1);
    }
}
