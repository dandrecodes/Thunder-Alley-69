shader_type spatial;
render_mode cull_disabled;
uniform sampler2D ripple : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform bool night=true;
uniform bool evening=false;
uniform vec3 direction=vec3(-.70,.114,-.704);
varying vec3 sea;

void vertex(){
    sea=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
}
float random_value(vec2 v) {
    vec3 t=fract(vec3(v.xyx)*vec3(.1031,.1030,.0973));
    t+=dot(t,t.yzx+33.33);
    return fract((t.x+t.y)*t.z);
}
float crest(vec2 p) {
    vec2 tile=floor(p);
    vec2 a=smoothstep(vec2(0.),vec2(1.),fract(p));
    return mix(mix(random_value(tile),random_value(tile+vec2(1.,0.)),a.x),
        mix(random_value(tile+vec2(0.,1.)),random_value(tile+1.),a.x),a.y);
}
void fragment(){
    vec3 line=sea-CAMERA_POSITION_WORLD;
    float range=length(line);
    vec2 a=texture(ripple,sea.xz*vec2(.014,.042)+vec2(TIME*.011,TIME*.0052)).rg;
    vec2 b=texture(ripple,sea.zx*vec2(.079,.068)-vec2(.014,.008)*TIME).rg;
    vec2 c=texture(ripple,sea.xz*vec2(.0042,.017)+TIME*.00162).rg;
    vec2 wind=(mix(a,b,.39)-.5)*2.;
    vec2 w=(c-.5)*2.;
    float sight=max(0.,dot(normalize(line.xz),normalize(direction.xz)));
    vec2 perpendicular=vec2(-direction.z,direction.x);
    float across=dot(normalize(line.xz),perpendicular);
    vec2 uv=vec2(dot(sea.xz,vec2(-direction.z,direction.x)),dot(sea.xz,direction.xz));
    vec2 drift=uv*vec2(.264,1.79)+vec2(TIME*.065,TIME*.666);
    float dist=length(fwidth(drift));
    float swell=crest(drift+w.x*.84)*.51+crest(drift*vec2(2.36,.683)+vec2(.028,-1.16)*TIME)*.28+crest(drift*vec2(.27,.176)+.019*TIME)*.21;
    swell=(swell-.5)*3.84;
    // The wavetrain widens the reflection toward shore.
    float strip=exp(-pow(abs(across+wind.x*.077+w.y*.089)/(.036+.104*abs(line.y)/range),1.67))*sight;
    float fleck=smoothstep(.128,.817,wind.x*.764+w.y*.338+swell*.685);
    fleck=mix(fleck,.143,smoothstep(5.,36.,dist));
    float low=1.-smoothstep(170.,741.,range);
    vec3 base=night?vec3(.012,.024,.047):vec3(.061,.111,.162);
    ALBEDO=base*(.976+wind.y*.192+.071*swell);
    NORMAL_MAP=vec3(.5+wind*.22,.98);
    NORMAL_MAP_DEPTH=.18+.28*low;
    ROUGHNESS=.163+.125*(1.-low)+.09*abs(swell);
    METALLIC=0.;
    SPECULAR=.255;
    vec3 sun=night?vec3(.443,.654,.997):evening?vec3(2.41,1.227,.47):vec3(.586,.684,.772);
    vec3 fill=night?vec3(.003,.008,.016):evening?vec3(.254,.137,.108):vec3(.113,.149,.177);
    EMISSION=sun*strip*(.032+.831*fleck)*(.52+low*.86)+fill*(.572+.059*swell+.39*(1.-low));
}
