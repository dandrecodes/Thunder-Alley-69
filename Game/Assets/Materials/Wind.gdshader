shader_type spatial;
render_mode cull_disabled, diffuse_burley;
uniform bool low=false;
uniform sampler2D grain : filter_linear_mipmap, repeat_enable;
varying vec3 tint;
varying vec2 detail;
void vertex() {
    vec3 world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    float breeze=sin(TIME*1.34+dot(world.xz,vec2(.218,.162)))+.38*sin(TIME*2.93+world.z*.79);
    float swing=low?.041*(1.-UV.y):.17*smoothstep(.38,12.,VERTEX.y);
    VERTEX.xz+=vec2(1.,.37)*swing*breeze;
    tint=pow(max(COLOR.rgb,vec3(0.)),vec3(2.2));
    detail=world.xy*.61+world.z*.39;
}
void fragment() {
    vec3 sample_data=texture(grain,detail).rgb;
    NORMAL=normalize((FRONT_FACING?NORMAL:-NORMAL)+vec3(sample_data.xy-.5,0.)*.16);
    ALBEDO=tint*(.84+.19*sample_data.b);
    ROUGHNESS=.83*sample_data.b;
    BACKLIGHT=tint*.21;
}
