shader_type spatial;
render_mode cull_disabled, depth_draw_never, shadows_disabled;
void vertex() {
    float scale=length(MODEL_MATRIX[0].xyz);
    MODELVIEW_MATRIX=VIEW_MATRIX*mat4(INV_VIEW_MATRIX[0]*scale,INV_VIEW_MATRIX[1]*scale,INV_VIEW_MATRIX[2],MODEL_MATRIX[3]);
}
void fragment(){
    vec2 p=UV*2.-1.;
    float turbulent=.13*sin(p.x*8.+3.*TIME)*sin(p.y*9.-TIME);
    float edge=1.-smoothstep(.04,1.,dot(p,p)+turbulent);
    ALBEDO=COLOR.rgb;
    EMISSION=COLOR.rgb*.113;
    ALPHA=edge*edge*COLOR.a;
}
