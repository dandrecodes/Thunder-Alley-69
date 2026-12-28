shader_type spatial;
render_mode diffuse_burley;

uniform sampler2D daylight : repeat_enable, filter_linear_mipmap;
uniform float lamps = 0.;

void fragment() {
    // Drapes behind the existing blinds. Angle the reflected panorama up
    // slightly to catch sky and foliage instead of the workshop panorama.
    vec3 reflected = mat3(INV_VIEW_MATRIX) * reflect(-VIEW,NORMAL);
    vec2 sky=vec2(atan(reflected.x,reflected.z) / TAU + .33,
                  acos(clamp(reflected.y+.14*(.5-UV.y)+.08,-1.,1.)) / PI);
    vec3 light=min(textureLod(daylight,sky,3.).rgb,vec3(1.7));
    float inset = min(UV.x,1.-UV.x);
    float gather = inset + .053*sin(UV.y*3.5);
    float curtain = 1.-smoothstep(COLOR.r-.012,COLOR.r+.009,gather);
    float pleat = .68+.20*cos(gather*COLOR.b*185.)+.11*cos(gather*COLOR.b*97.);
    vec3 linen=mix(vec3(.51,.402,.267),vec3(.36,.436,.425),COLOR.g);
    float edge=smoothstep(0.,.086,min(min(UV.y,1.-UV.y),inset));
    ALBEDO=mix(vec3(.015,.023,.024),linen*pleat,curtain)*(.41+.59*edge);
    vec3 room=mix(vec3(.81,.402,.14),vec3(.33,.208,.116),COLOR.g);
    float bulb=step(.21,fract(COLOR.g*2.4+COLOR.b*3.7));
    EMISSION=light*(.046+.054*pow(1.-abs(dot(NORMAL,VIEW)),2.))*(1.-lamps*.93)
        +room*lamps*edge*mix(1.,pleat*.57,curtain)*bulb;
    ROUGHNESS=.21;
    SPECULAR=.29;
}
