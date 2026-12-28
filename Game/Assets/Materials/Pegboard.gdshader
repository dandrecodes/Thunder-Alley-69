shader_type spatial;
render_mode cull_disabled;
uniform sampler2D wood : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D grain : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D finish : filter_linear_mipmap_anisotropic, repeat_enable;
void fragment() {
    vec2 uv=UV*vec2(1.52,.94);
    vec3 board=texture(wood,uv).rgb;
    float holes=distance(fract(UV*vec2(72.0,38.0)),vec2(.5));
    ALBEDO=board*vec3(.51,.38,.29)*mix(.08,1.,smoothstep(.089,.164,holes));
    NORMAL_MAP=texture(grain,uv).rgb;
    NORMAL_MAP_DEPTH=.53;
    ROUGHNESS=.55+.39*texture(finish,uv).r;
    AO=mix(.24,1.,smoothstep(.089,.19,holes));
}
