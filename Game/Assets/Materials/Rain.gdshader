shader_type spatial;
render_mode unshaded, cull_disabled, depth_draw_never;
uniform bool yard=false;
varying float fade;
void vertex(){
    float id=float(INSTANCE_ID)+1.;
    vec3 extent=vec3(32.,14.,32.);
    vec3 seed=fract(sin(id*vec3(17.1,31.02,57.7))*15743.71);
    vec3 origin=MODEL_MATRIX[3].xyz;
    vec3 drop=mod(seed*extent+TIME*vec3(1.63,-13.-seed.x*5.,.74)-origin,extent)-.5*extent;
    float d=length(drop+origin-CAMERA_POSITION_WORLD);
    fade=smoothstep(2.3,4.,d)*(1.-smoothstep(10.,yard?29.:16.,d));
    if(yard && drop.z+origin.z<5.1)fade=0.;
    VERTEX=drop+INV_VIEW_MATRIX[0].xyz*VERTEX.x*.017+vec3(-.021,.215,-.012)*VERTEX.y;
}
void fragment(){
    ALBEDO=vec3(.53,.64,.75);
    ALPHA=fade*.27*(1.-abs(2.*UV.y-1.));
}
