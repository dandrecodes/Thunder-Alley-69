shader_type spatial;
render_mode cull_disabled, diffuse_burley;
uniform sampler2D cloth : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D stains : filter_linear_mipmap, repeat_enable;
varying vec3 local;
varying vec3 dye;
void vertex() {
    local=VERTEX;
    dye=pow(COLOR.rgb,vec3(2.2));
}

void fragment() {
    vec2 p=vec2(local.x,local.z-local.y+2.965);
    vec4 threads=texture(cloth,p*3.29);
    vec3 sun=texture(stains,p*vec2(.69,.34)).rgb;
    vec3 mildew=texture(stains,p*2.62).rgb;
    float panel=(local.x+.17)/.34;
    float hem=abs(fract(panel+.5)-.5);
    float seam=1.-smoothstep(.003,.024+fwidth(panel)*.5,hem);
    float stripe=1.-smoothstep(.001,.008+fwidth(panel)*.6,abs(hem-.036));
    float foot=1.-smoothstep(2.356,2.574,local.y+.128*(sun.r-.5));
    float stain=smoothstep(.41,.81,sun.b*.79+mildew.r*.21+.208*foot);
    vec3 albedo=mix(dye,vec3(.69,.49,.32),.092+.14*sun.r);
    albedo=mix(albedo,vec3(.81,.67,.42),stripe*.57);
    albedo*=.926+.39*(sun.r-.5)+.37*(threads.a-.5)+.305*(mildew.g-.5);
    albedo*=1.-.195*seam-.19*foot;
    ALBEDO=mix(albedo,vec3(.097,.058,.029),stain*.52);
    if(!FRONT_FACING)NORMAL=-NORMAL;
    ROUGHNESS=.88;
    SPECULAR=.138;
    BACKLIGHT=albedo*.25;
}
