shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;
#include "res://Assets/Materials/GlassFilm.gdshaderinc"

uniform vec2 strike;
uniform float seed;
uniform bool missing;
uniform int front_damage = 1;

// Laminated front glass holds the white fractures in place. Tempered side
// glass breaks away in clusters and leaves a jagged edge along the sill.
void fragment() {
    vec2 uv=pane_uv;
    vec2 delta=(uv-strike)*frame.zw;
    vec4 grime=texture(residue,pane*1.91+seed*.013);
    vec3 fine=texture(film,pane*2.71).rgb;
    float dust=clamp(.19+.81*grime.b+.19*grime.g,0.,1.);
    float line=0.;
    float chip=0.;
    if(front_pane>.5 && front_damage==2)discard;
    if(front_pane<.5) {
        float splinters=fract(sin(floor(pane.x*87.)*12.9898+seed)*43758.5453);
        float clusters=fract(sin(floor(pane.x*18.)*31.721+seed)*27183.128);
        float chips=1.12*splinters+.88*clusters-1.;
        float edge=min(uv.x,1.-uv.x);
        float cut=.048+.29*pow(abs(uv.x-.52)*1.9,3.)+.128*chips+.13*(grime.g-.44);
        float remnant=min(uv.y-cut,edge*.81-.047+.043*chips);
        if(missing && remnant>0.)discard;
        if(missing) {
            line=smoothstep(-.074,.001,remnant)*(.52+.48*fine.r);
            chip=.35;
        }
    }
    if(front_pane>.5 ? front_damage==1 : !missing) {
        float radius=length(delta);
        float angle=atan(delta.y,delta.x+.00001);
        float r=radius+.013*sin(angle*5.+seed)+.007*sin(angle*19.+seed);
        float a=angle*2.22817+.15*sin(angle*7.+seed)+.063*sin(46.*radius+angle*11.)+.043*sin(114.*radius);
        float width=clamp(fwidth(radius),.001,.012);
        float ray=abs(fract(a)-.5)*radius*.33;
        float branch=1.-smoothstep(.00046,.0019+.55*width,ray);
        branch*=1.-smoothstep(.182,.522+.23*cos(floor(a)*56.9),radius);
        float hoop=abs(fract(sqrt(max(0.,r))*10.67+.047*sin(27.*angle))-.5)*.073;
        float web=1.-smoothstep(.0003,.0014+.48*width,hoop);
        web*=1.-smoothstep(.05,.211+.056*sin(angle*9.),radius);
        chip=(1.-smoothstep(.009,.056,radius))*(.61+.57*grime.b);
        line=max(web,branch)*.82;
        if(front_pane<.5)line*=.56;
    }
    if(dot(NORMAL,VIEW)<0.)NORMAL=-NORMAL;
    float broken=clamp(line*.77+chip,0.,1.);
    float film_level=pane_finish().y;
    float reflectance=pow(1.-abs(dot(NORMAL,VIEW)),3.);
    ALBEDO=mix(vec3(.017,.044,.049)+vec3(.16,.145,.12)*dust*(.56+film_level),
        vec3(.53,.69,.68),broken);
    ALPHA=clamp(.38+.21*dust+.19*reflectance+.17*film_level+.46*broken,0.,.99);
    SPECULAR=.63;
    ROUGHNESS=.161+.29*dust+.21*broken;
    EMISSION=vec3(.13,.165,.168)*broken;
}
