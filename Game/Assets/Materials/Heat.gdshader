shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
uniform sampler2D scene : hint_screen_texture, filter_linear, repeat_disable;
void vertex(){
    MODELVIEW_MATRIX=VIEW_MATRIX*mat4(INV_VIEW_MATRIX[0],INV_VIEW_MATRIX[1],INV_VIEW_MATRIX[2],MODEL_MATRIX[3]);
}
void fragment(){
    vec2 p=UV*2.-1.;
    vec2 offset=vec2(sin(21.*p.y+TIME*23.+3.*sin(p.x*8.)),cos(17.*p.x+TIME*13.));
    ALBEDO=textureLod(scene,SCREEN_UV+offset*.0011,0.).rgb;
    ALPHA=.49*(1.-smoothstep(.01,.94,dot(p,p)))*smoothstep(.5,1.6,-VERTEX.z);
}
