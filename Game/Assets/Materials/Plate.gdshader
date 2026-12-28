shader_type spatial;
render_mode specular_schlick_ggx;

uniform sampler2D wear_map : filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec2 variation;
uniform float wear;
uniform vec2 road_film;
uniform float bend;
varying vec2 sheet;

void vertex() {
    sheet=VERTEX.xy/vec2(.3048,.1524);
    float corner=max(0.,abs(VERTEX.x)-VERTEX.y-.199);
    VERTEX.z+=bend*corner/.03;
    if(corner>.0001)NORMAL.xy+=bend*vec2(-sign(sheet.x),1.)/.03;
    NORMAL=normalize(NORMAL);
}

void fragment() {
    vec4 marks=texture(wear_map,sheet*vec2(.78,.39)+variation);
    vec4 grain=texture(wear_map,sheet*vec2(2.8,1.4)+variation.yx);
    float lower=smoothstep(.04,.5,-sheet.y);
    float edge=smoothstep(.43,.5,max(abs(sheet.x),abs(sheet.y)));
    float dirt=road_film.x*(.32+lower*.67+.28*edge)*smoothstep(.22,.77,marks.g);
    float rub=wear*clamp(marks.a*.76+grain.a*.38+edge*smoothstep(.53,.77,grain.r),0.,1.);
    int part=int(UV.x+.5);
    vec3 enamel=vec3(.006,.006,.006)+wear*vec3(.008,.008,.007);
    vec3 color=enamel;
    ROUGHNESS=.37+.2*wear+.12*grain.g;
    SPECULAR=.31;
    METALLIC=.12;
    if(part==1) {
        vec3 gold=mix(vec3(.93,.435,.011),vec3(.62,.362,.063),wear);
        color=mix(enamel,gold,smoothstep(.22,.96,UV.y));
        EMISSION=color*.085;
    } else if(part==2) {
        color=vec3(.49,.47,.41);
        METALLIC=.84;
        ROUGHNESS=.28+.29*wear;
    } else if(part==3) {
        color=vec3(.91,.9,.84);
        METALLIC=0.;
        ROUGHNESS=.53;
        rub*=.03;
        dirt*=.15;
    } else if(part==4) {
        color=vec3(.002);
        rub=0.;
        dirt=0.;
    }
    color=mix(color,vec3(.23,.19,.14),rub*.74);
    ALBEDO=mix(color,vec3(.085,.06,.038),dirt*.57);
    ROUGHNESS=clamp(ROUGHNESS+.22*dirt+.17*rub-.16*road_film.y,.1,1.);
}
