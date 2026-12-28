shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;
uniform sampler2D sky_map : hint_default_black, repeat_enable, filter_linear_mipmap;
uniform sampler2D residue : repeat_enable, filter_linear_mipmap;
uniform bool office;
uniform float lamp;
varying vec2 here;

void vertex() {
    here=(MODEL_MATRIX*vec4(VERTEX,1.)).xy;
}

void fragment() {
    vec4 streaks=texture(residue,here*vec2(1.59,.685));
    vec3 grain=texture(residue,here*4.427).rgb;
    vec2 rim=min(UV,1.-UV);
    float haze=clamp(.17+.56*streaks.b+.25*grain.r+.61*streaks.a,0.,1.);
    vec3 ray=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,NORMAL);
    vec2 angle=vec2(atan(ray.x,ray.z)/TAU+.316,acos(clamp(ray.y+.173,-1.,1.))/PI);
    vec3 bounce=min(textureLod(sky_map,angle+.004*(grain.rg-.5),3.24).rgb,vec3(1.28));
    float edge=1.-smoothstep(.013,.14,min(rim.x,rim.y));
    float fresnel=pow(1.-abs(dot(NORMAL,VIEW)),2.);
    ALBEDO=mix(vec3(.018,.059,.065),vec3(.271,.238,.179),haze*haze);
    ALPHA=.141+.17*haze+.25*edge+.21*fresnel;
    EMISSION=bounce*(.31+.43*fresnel);
    if(office) {
        float line=fract((here.y+.022*ray.y)*13.+.018*(grain.g-.5));
        float blind=smoothstep(.24,.925,line)*(1.-smoothstep(.926,1.,line));
        float room=(.74+.29*blind-.42*edge)*(.76+.44*streaks.b+.35*(grain.r-.5));
        ALBEDO=mix(vec3(.115,.081,.046),vec3(.42,.244,.097),blind)*room;
        ALPHA=1.;
        EMISSION=EMISSION*.31+room*vec3(.743,.327,.089)*lamp;
    }
    ROUGHNESS=.096+.245*haze;
    SPECULAR=.43;
}
