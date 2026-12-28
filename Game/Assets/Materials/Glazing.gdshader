shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;
#include "res://Assets/Materials/GlassFilm.gdshaderinc"

uniform bool lamp_cover=false;

void fragment() {
    if (dot(NORMAL,VIEW)<0.) NORMAL=-NORMAL;
    float angle=1.-clamp(dot(NORMAL,VIEW),0.,1.);
    vec3 grain=texture(film,pane*vec2(1.24,.56)).rgb;
    vec3 finish=lamp_cover ? vec3(0.) : pane_finish();
    float band=finish.x, rim=finish.y, dust=finish.z;
    float reflection=.04+.96*pow(angle,5.);
    vec3 slope=vec3(grain.r-.5,grain.g-.5,grain.r-.5);
    NORMAL=normalize(NORMAL+(.016+.035*dust)*mat3(VIEW_MATRIX)*MODEL_NORMAL_MATRIX*slope);
    float outside=smoothstep(.9,2.3,length(VERTEX));
    vec3 tint=mix(vec3(.016,.047,.054),vec3(.004,.036,.055),band);
    ALBEDO=tint*(1.-.42*rim)+vec3(.118,.112,.088)*dust;
    ALPHA=min(.89,mix(.16,.46,outside)+(.23*band+.32*reflection+.09*rim+.15*dust)*(.5+.5*outside));
    // The Avanti headlight covers share the glass material, but stay clear.
    if(lamp_cover) {
        ALBEDO=vec3(.013,.032,.035);
        ALPHA=mix(.16,.43,outside)+.25*reflection*(.55+.45*outside);
    }
    METALLIC=0.;
    SPECULAR=lamp_cover?.5:.59;
    ROUGHNESS=.085+.21*(1.-grain.b)+.20*dust;
    if(road_film.y>0. && !lamp_cover) {
        float drops=rinse_beads(pane*vec2(1.,.83));
        ALBEDO+=vec3(.38,.44,.48)*drops;
        ALPHA=min(.94,ALPHA+.44*drops);
        ROUGHNESS=mix(ROUGHNESS,.046,road_film.y);
    }
}
