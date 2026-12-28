shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform sampler2D corrosion : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D age : repeat_enable, filter_linear_mipmap;
uniform sampler2D enamel : repeat_enable, filter_linear_mipmap_anisotropic;
uniform vec4 color : source_color = vec4(1.);
uniform bool painted_faces;
uniform float decay = 1.;
uniform sampler2D tube_light : hint_default_black, repeat_disable, filter_linear_mipmap_anisotropic;
uniform float spill = 0.;
uniform float contact_power = 1.;
varying vec2 cabinet;
varying vec3 pos;
varying vec3 tint;
varying vec3 face;

void vertex() {
    pos=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    cabinet=VERTEX.xy/vec2(8.,2.)+.5;
    face=abs(MODEL_NORMAL_MATRIX*NORMAL);
    tint=color.rgb;
    if(painted_faces)tint*=pow(COLOR.rgb,vec3(2.2));
}

void fragment() {
    // The same sheet coordinates run through the paint and raised letters.
    // Bolts, rain and tire splash leave different marks at different heights.
    vec2 p=face.y>.76?pos.xz:vec2(face.x>.85?pos.z:pos.x,-pos.y);
    vec4 mask=texture(age,p*.48+vec2(.73,.214));
    vec4 grain=texture(enamel,p*1.186);
    vec4 small=texture(age,p*1.73);
    vec3 rust=texture(corrosion,p*vec2(.463,.391)+vec2(.12,.51)+.073*(mask.rb-.5)).rgb;
    float drip=texture(age,p*vec2(.74,.242)).b;
    float weather=clamp(.46+.86*(mask.b-.5)+.68*(drip-.5)+.24*(small.b-.5),0.,1.);
    float dirt=1.-smoothstep(.01,.58,pos.y+.47*(mask.r-.5));
    float sign_edge=smoothstep(3.22,3.28,pos.y)*(1.-smoothstep(.0,.105,min(5.252-pos.y,pos.y-3.333)));
    float score=.395*mask.r+.168*small.g+.227*small.r+.21*grain.a;
    score+=.139*dirt+.143*sign_edge+.34*mask.a+.127*(weather-.46)+.296*(rust.r-rust.b-.176);
    float chips=smoothstep(.724,.805,score+.12*(decay-1.));
    float clear=smoothstep(.665,.755,score+.12*(decay-1.));
    vec3 paint=tint*(.82+.46*(mask.r-.5)+.35*(small.b-.5)+.49*(grain.a-.5));
    paint=mix(paint,vec3(.55,.463,.313),(.093*weather+.061*small.r)*decay);
    paint*=1.04-.34*weather-.18*dirt;
    vec3 iron=mix(vec3(.077,.032,.014),rust*vec3(.93,.37,.18),.54+.36*small.r);
    paint=mix(paint,vec3(.409,.317,.208),.42*clear);
    // Keep the painted channel even when the E (blue mask) loses power.
    if(spill>0. && face.z>.9) {
        vec3 field=texture(tube_light,cabinet).rgb;
        float near_tube=max(max(field.r,field.g),field.b);
        float trim=smoothstep(.78,.815,near_tube);
        float channel=smoothstep(.826,.861,near_tube);
        paint=mix(paint,vec3(.39,.26,.15),trim*.72);
        paint=mix(paint,vec3(.027,.011,.009),channel*.94);
        vec3 halo=field*field;
        halo*=.19+.81*halo;
        halo.r=max(halo.r,halo.b*contact_power);
        EMISSION=spill*(halo.r*vec3(1.225,.047,.013)+halo.g*vec3(.012,.68,.595))
            *(.83+.32*mask.r-.22*chips);
    }
    ALBEDO=mix(paint,iron,chips)*(1.-.28*dirt);
    ROUGHNESS=clamp(.29+.38*grain.b+.25*chips+.146*weather,.32,.98);
    METALLIC=mix(.106,.255,chips);
    SPECULAR=.35;
    NORMAL_MAP=vec3(grain.rg,1.);
    NORMAL_MAP_DEPTH=.29+.34*chips;
}
