shader_type spatial;
render_mode depth_draw_never, diffuse_burley, specular_schlick_ggx;

uniform sampler2D grain : repeat_enable, filter_linear_mipmap_anisotropic;
uniform bool pool=false;
uniform bool slicks=false;
uniform vec3 front;
uniform vec3 rear;
uniform float travel;
uniform float remaining;
instance uniform vec2 impact;
varying vec2 ground;
varying vec2 local;

void vertex() {
    ground=(MODEL_MATRIX*vec4(VERTEX,1.)).xz;
    local=VERTEX.xz;
}

// The two axles can have different tracks. Overlay the rear tread only
// after the second contact patch has rolled over the same concrete.
float print_mask(vec3 axle, bool smooth_tire, vec2 noise) {
    float z=ground.y-axle.y-travel;
    float x=(abs(ground.x)-axle.x)/axle.z;
    float edge=abs(x)+.39*(noise.y-.5)+.26*(noise.x-.5);
    float stamp=(1.-smoothstep(.78,1.08,edge))*smoothstep(-.07,.016,z);
    if(!smooth_tire) {
        float grooves=abs(fract(x*2.4+.5)-.5);
        float block=abs(fract(ground.y*14.+abs(x)*.45)-.5);
        float aa=min(.24,fwidth(x)*1.2);
        stamp*=mix(.31,1.,smoothstep(.018,.104+aa,grooves));
        stamp*=1.-.53*smoothstep(.41,.62,edge)*(1.-smoothstep(.02,.14+aa,block));
    }
    return stamp;
}

void fragment() {
    vec2 field=texture(grain,ground*.81).gb;
    vec2 speck=texture(grain,ground*4.27).gb;
    float water=0.;
    float ring=0.;
    if(pool) {
        float r=length(local);
        float edge=length(local*vec2(.93,1.08))+.046*(speck.x-.5)+.061*(field.y-.5);
        float radius=impact.x*smoothstep(0.,.72,remaining);
        water=1.-smoothstep(radius*.83,radius+.009,edge);
        // Some drops break up just outside the main stain.
        water=max(water,.68*smoothstep(.63,.74,speck.y)*(1.-smoothstep(radius,radius+.054,r)));
        ring=(1.-smoothstep(.002,.009,abs(r-impact.y*.31)))*(1.-smoothstep(.05,.33,impact.y));
    } else {
        float a=print_mask(front,false,speck);
        float b=print_mask(rear,slicks,speck);
        float film=max(.79*a,b)+.15*min(a,b);
        float moisture=remaining+1.11*(field.y-.5)+.65*(speck.x-.5);
        water=film*smoothstep(.055,.89,moisture)*smoothstep(-2.7,5.5,ground.y)*.58
             +film*.42*smoothstep(.15,.82,moisture);
        water*=(1.-smoothstep(4.85,7.12,ground.y))*(.68+.32*smoothstep(.19,.71,field.x));
    }
    float wet=water*smoothstep(0.,.32,remaining);
    ALBEDO=vec3(.037,.031,.025)*(.59+.79*field.y)+vec3(.15,.18,.2)*ring;
    ROUGHNESS=mix(.57,pool?.21:.34,wet)+.19*(speck.x-.5);
    SPECULAR=pool?.45:.32;
    ALPHA=clamp(wet*(pool?.73:.72)+ring*.44,0.,.88);
}
