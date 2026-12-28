shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never, fog_disabled;
#include "res://Assets/Materials/GlassFilm.gdshaderinc"
uniform sampler2D scene : hint_screen_texture, filter_linear, repeat_disable;
uniform bool rain=false;
uniform float daylight=1.;

void fragment(){
    vec2 uv=SCREEN_UV;
    vec3 streak=texture(film,pane*vec2(1.61,.31)).rgb;
    vec3 finish=pane_finish();
    // Fade added detail out of the road corridor, including at full speed.
    float margin=max(smoothstep(.19,.36,abs(uv.x-.5)),1.-smoothstep(.18,.31,uv.y));
    margin=max(margin,smoothstep(.46,.60,uv.y));
    float edge=pow(1.-abs(clamp(dot(VIEW,NORMAL),-1.,1.)),3.);
    vec2 reflected=vec2(uv.x,.925-.41*uv.y)+.012*(streak.rg-.5);
    vec3 dash=min(texture(scene,reflected).rgb,vec3(.85))*vec3(.75,.89,.93);
    float band=finish.x*margin;
    float dust=finish.z*margin;
    ALBEDO=mix(dash+vec3(.006,.009,.011),daylight*vec3(.008,.082,.09),band)
        +daylight*vec3(.24,.23,.20)*dust;
    ALPHA=.024+.052*edge+.023*(1.-streak.b)+(.13+.20*daylight)*band+.05*finish.y*margin+.12*dust;
    if(rain){
        // Leave the driver's sight line clear. Beads gather on the margins.
        vec2 grid=pane*vec2(53.,48.);
        vec2 cell=floor(grid);
        vec2 seed=fract(sin(vec2(dot(cell,vec2(21.1,73.2)),dot(cell,vec2(69.2,8.3))))*8732.);
        vec2 q=fract(grid)-.22-.56*seed;
        float life=fract(seed.x*14.+TIME*.43);
        q.y+=life*life*.19;
        float bead=(1.-smoothstep(.04,.176,length(q)))*smoothstep(.24,.47,abs(uv.x-.5));
        float mask=bead*step(.52,seed.y)*sin(life*3.14159);
        ALBEDO=mix(ALBEDO,texture(scene,uv+q*.049).rgb+vec3(.13),mask);
        ALPHA=min(1.,ALPHA+.52*mask);
    }
}
