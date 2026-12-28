shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;
uniform sampler2D concrete : source_color, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D normal : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D grime : repeat_enable, filter_linear_mipmap;
uniform sampler2D road : repeat_enable, filter_linear_mipmap;
uniform bool wet;
varying vec3 p;
varying vec3 shade;
void vertex() {
    p=VERTEX;
    shade=COLOR.rgb;
}

void fragment(){
    vec2 uv=p.xz*.574;
    vec3 marks=texture(road,p.xz*vec2(.485,.241)+vec2(.147,.584)).rgb;
    vec4 age=texture(grime,p.xz*.539).rgba;
    vec4 pits=texture(grime,p.xz*1.77).rgba;
    vec3 base=texture(concrete,uv).rgb;
    float luma=dot(base,vec3(.25,.62,.13));
    vec3 slab=mix(vec3(luma)*1.3,base,.29)*vec3(1.21,1.19,1.079)*shade;
    float apron=smoothstep(.27,1.95,p.z);
    float feet=1.-smoothstep(.32,.91,min(abs(p.x+.36),abs(p.x-2.08)));
    float spills=smoothstep(.48,.78,.49*age.r+.17*pits.r+.24*age.b+.215*feet);
    float pores=clamp(.83+.61*(age.b-.5)+.54*(pits.r-.5),.48,1.2);
    slab*=pores*(1.-.33*feet-.46*spills);
    // The old painted safety line has worn through at the service window.
    float stripe=smoothstep(1.428,1.436,p.z)*(1.-smoothstep(1.521,1.529,p.z));
    float paint=smoothstep(.352,.565,.48*age.r+.27*pits.g+.25*age.b-.18*feet);
    slab=mix(slab,vec3(.73,.43,.071)*pores,.69*paint*stripe);
    slab*=1.-.75*marks.r-.34*marks.b;
    float grit=smoothstep(.42,.71,.33*age.g+.36*pits.r+.62*apron-.35);
    slab=mix(slab,vec3(.177,.097,.043),grit*.49);
    float damp=wet?smoothstep(.61,1.54,p.z+.31*age.b):0.;
    ALBEDO=slab*(1.-.46*damp);
    ROUGHNESS=.874-.31*spills-.41*damp;
    NORMAL_MAP=texture(normal,uv).rgb;
    NORMAL_MAP_DEPTH=.942-.55*damp;
}
