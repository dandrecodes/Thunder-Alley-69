shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;

uniform vec4 original : source_color;
uniform vec4 bulb : source_color;
uniform float power;
uniform float gloss_roughness;
uniform float metal;
varying vec3 local;

void vertex() {
    local=VERTEX;
}

// Spaced fracture lines on the glass surface. The distance between the
// two nearest sites approaches zero at each fracture.
float fracture(vec2 p) {
    vec2 cell=floor(p),rel=fract(p);
    float first=8.,second=8.;
    for(int x=-1;x<=1;x++) {
        for(int y=-1;y<=1;y++) {
            vec2 tile=vec2(float(x),float(y)),id=tile+cell;
            vec2 seed=fract(sin(vec2(dot(id,vec2(127.1,311.7)),dot(id,vec2(269.5,183.3))))*43758.5453);
            vec2 r=tile+seed-rel;
            float d=dot(r,r);
            second=min(second,max(first,d));
            first=min(first,d);
        }
    }
    return second-first;
}

void fragment() {
    float impact=smoothstep(.37,.83,UV2.x);
    vec2 point=(local.xy+local.z*vec2(.259,.021))*vec2(19.,26.);
    float gap=fracture(point);
    float hairline=(1.-smoothstep(.006,.066,gap))*impact;
    float shine=(1.-smoothstep(.003,.048,abs(gap-.07)))*impact;
    ALBEDO=mix(original.rgb,vec3(.015,.013,.012),.64*impact+.36*hairline);
    ALBEDO+=vec3(.35,.34,.31)*shine;
    ROUGHNESS=mix(gloss_roughness,.53,.64*impact+.35*hairline);
    METALLIC=metal*(1.-.72*impact);
    EMISSION=bulb.rgb*power*(1.-.964*impact)*(1.-hairline);
    if(!FRONT_FACING)NORMAL=-NORMAL;
}
