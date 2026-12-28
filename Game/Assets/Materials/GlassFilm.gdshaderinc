// Local metres keep the film registered to moving doors and curved glass.
#include "res://Assets/Materials/Rinse.gdshaderinc"
uniform sampler2D film : filter_linear_mipmap, repeat_enable;
uniform sampler2D residue : filter_linear_mipmap, repeat_enable;
uniform vec4 frame;
uniform vec4 back_frame;
uniform bool windshield=false;
uniform bool side_pane=false;
uniform bool sun_band=false;
varying vec2 pane;
varying vec2 pane_uv;
varying float front_pane;

void vertex() {
    vec3 p=VERTEX;
    bool rear=windshield && p.z>=0.;
    vec4 bounds=rear ? back_frame : frame;
    pane=side_pane ? p.zy : p.xy;
    pane_uv=(pane-bounds.xy)/bounds.zw;
    front_pane=float(windshield && !rear);
}

// Return the sun strip, contact with the seal and fine deposits. The two
// overlapping wiper sweeps leave most of the windshield very clean.
vec3 pane_finish() {
    vec2 uv=clamp(pane_uv,vec2(0.),vec2(1.));
    vec2 edge=min(uv,1.-uv);
    float rim=1.-smoothstep(.0,.145,min(edge.x*2.7,edge.y));
    float band=front_pane*float(sun_band)*smoothstep(.644,.985,uv.y+.09*pow(abs(uv.x-.5)*2.,2.));
    vec4 wear=texture(residue,pane*vec2(1.34,1.08)).rgba;
    float sweep=length(vec2((abs(uv.x-.485)-.235)*2.56,uv.y+.19));
    float unwiped=front_pane*smoothstep(1.01,1.07,sweep);
    float line=front_pane*(1.-smoothstep(.003,.016,abs(sweep-1.05)));
    float specks=smoothstep(.74,.98,wear.g);
    float dirt=(.075+.50*rim+.36*unwiped)*(.18+.64*wear.b+.56*specks)
        +(.12+.28*rim)*wear.a+.20*line*wear.r;
    return vec3(band,rim,clamp(dirt*(.15+1.85*road_film.x),0.,1.));
}
