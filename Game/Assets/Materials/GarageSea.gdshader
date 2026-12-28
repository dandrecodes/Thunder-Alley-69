shader_type spatial;
render_mode unshaded, fog_disabled, cull_disabled;

// Beyond the bluff the Pacific is effectively at infinity. Keep the viewing
// rays independent of the orbit position, including in the rearview mirror.
uniform bool water = true;
uniform bool wet = false;
uniform vec3 sky_tint = vec3(1.);
varying vec3 ray;

float hash(vec2 p) {
    vec3 q = fract(p.xyx * vec3(.1031,.1030,.0973));
    q += dot(q,q.yzx+33.33);
    return fract((q.x+q.y)*q.z);
}
float noise(vec2 p) {
    vec2 a=floor(p), b=smoothstep(vec2(0.), vec2(1.), fract(p));
    return mix(mix(hash(a),hash(a+vec2(1.,0.)),b.x),
               mix(hash(a+vec2(0.,1.)),hash(a+1.),b.x),b.y);
}

void vertex() {
    ray = VERTEX;
    if (!water && COLOR.a<.5) {
        // Use one phase per sailboat to keep the hull and sails together.
        float phase=floor(atan(ray.z,ray.x)*10.);
        ray.y+=.018*sin(TIME*1.49+phase);
        ray.z+=.26*sin(TIME*.047+phase);
    }
    POSITION = PROJECTION_MATRIX * vec4(mat3(VIEW_MATRIX) * mat3(MODEL_MATRIX) * ray, 1.);
}

void fragment() {
    if (!water) {
        vec3 pigment=pow(COLOR.rgb, vec3(2.2));
        if (COLOR.a>.5) {
            vec2 st=vec2(atan(ray.z,ray.x),ray.y/length(ray));
            float slope=noise(st*vec2(81.,38.)+st.y*43.);
            float scrub=noise(st*vec2(375.,721.));
            pigment*=.79+.23*slope+.136*scrub;
            float strand=smoothstep(.956,1.,UV.y+.027*scrub);
            pigment=mix(pigment,vec3(.69,.61,.47),strand*.38);
            pigment=mix(pigment,vec3(.53,.64,.68),.29*(1.-smoothstep(0.,.039,st.y)));
        }
        ALBEDO=wet?mix(pigment,vec3(.46,.51,.55),.42):pigment;
    } else {
        vec3 v = normalize(ray);
        float drop = max(-v.y, .001);
        // Compress wave spacing near the horizon. Fade fine sparkle before
        // it becomes subpixel at the wider garage camera settings.
        float angle=atan(v.z,v.x);
        vec2 sea=vec2(angle*186.,log(drop+.009)*38.);
        float swell=noise(sea*vec2(.42,.36)+TIME*vec2(.13,-.34));
        float wind=noise(sea+vec2(.29,-.94)*TIME+vec2(.2,.39)*swell);
        float chop=noise(sea*vec2(2.27,2.35)+wind*.46-vec2(.41,.97)*TIME);
        float resolved=1.-smoothstep(.38,1.53,fwidth(sea.y));
        float flicker=(wind-.5)*.8+(chop-.5)*resolved;
        float glint=exp(-pow(abs((v.z+.054+.031*(swell-.5))*25.),1.57));
        vec3 tint=mix(vec3(.043,.125,.211),vec3(.047,.226,.265),smoothstep(.012,.064,drop));
        tint *= .87+.26*swell+.38*flicker;
        if(wet) tint=mix(tint,vec3(.174,.194,.211),.64);
        else tint += vec3(1.,.94,.79)*(.023*glint + (.135+glint*.88)*smoothstep(.41,.711,flicker));
        ALBEDO=mix(vec3(.241,.374,.467),tint,smoothstep(.001,.021,drop));
    }
    ALBEDO*=sky_tint;
}
