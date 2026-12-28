shader_type spatial;
render_mode specular_schlick_ggx;

// Three circuits share the same mesh. The center of each glass tube
// reads hotter than its saturated rim, even at oblique viewing angles.
uniform float power = 1.0;
uniform float contact_power = 1.0;

void fragment() {
    float head_on=clamp(dot(normalize(NORMAL),normalize(VIEW)),0.,1.);
    float core=pow(head_on,5.);
    vec3 red=mix(vec3(2.5,.026,.006),vec3(6.4,.676,.238),core);
    vec3 aqua=mix(vec3(.004,1.64,1.55),vec3(.48,4.25,3.29),core);
    EMISSION=power*(red*(COLOR.r+COLOR.b*contact_power)+aqua*COLOR.g);
    ALBEDO=vec3(.062,.043,.041);
    ROUGHNESS=.206;
    SPECULAR=.39;
}
