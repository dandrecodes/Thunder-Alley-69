shader_type spatial;
render_mode cull_disabled, depth_draw_never;
uniform sampler2D stain : filter_linear_mipmap, repeat_enable;
uniform float amount;
void fragment() {
    vec2 p=UV*2.-1.;
    float v=texture(stain,UV*.58).r;
    float n=texture(stain,UV*2.3).r;
    float alpha=smoothstep(.24,.47,1.-length(p)*.92+(v-.53)*.84+(n-.39)*.4);
    ALBEDO=vec3(.027,.019,.011);
    ROUGHNESS=mix(.75,.31,alpha*amount)+.084*(n-.5);
    SPECULAR=.38;
    METALLIC=0.;
    ALPHA=amount*alpha*(1.-smoothstep(.63,.99,length(p)));
}
