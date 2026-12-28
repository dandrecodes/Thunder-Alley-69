shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;
#include "res://Assets/Materials/Person.gdshaderinc"
mat2 turn(float angle){
    float c=cos(angle),s=sin(angle);
    return mat2(vec2(c,s),vec2(-s,c));
}
void vertex(){
    width_pos=VERTEX.x;
    shirt=INSTANCE_CUSTOM.rgb;
    pattern=round(INSTANCE_CUSTOM.a*5.);
    // Local neck and waist pivots and weights come from the original rig.
    // Offset each person's timing without consuming game randomness.
    float seed=dot(MODEL_MATRIX[3].xz,vec2(.79,.37))+float(INSTANCE_ID)*2.31;
    float t=TIME*(.89+.22*fract(seed))+seed;
    float shift=sin(t*.84);
    float look_around=smoothstep(.31,.94,sin(t*1.13))-.52*smoothstep(.29,.96,cos(t*.74));
    mat2 glance=turn(COLOR.g*(.38*look_around+.06*shift));
    mat2 tilt=turn(COLOR.g*(.052*sin(t*1.89)));
    mat2 lean=turn(COLOR.r*(.039*shift+.016*look_around));
    VERTEX.xz=glance*VERTEX.xz;
    VERTEX.y-=2.*COLOR.a;
    VERTEX.yz=tilt*VERTEX.yz;
    VERTEX.y+=2.*(COLOR.a-COLOR.b);
    VERTEX.xy=lean*VERTEX.xy;
    VERTEX.y+=2.*COLOR.b;
    NORMAL.xz=glance*NORMAL.xz;
    NORMAL.yz=tilt*NORMAL.yz;
    NORMAL.xy=lean*NORMAL.xy;
    TANGENT.xz=glance*TANGENT.xz;
    TANGENT.yz=tilt*TANGENT.yz;
    TANGENT.xy=lean*TANGENT.xy;
    BINORMAL=cross(NORMAL,TANGENT)*sign(dot(BINORMAL,cross(NORMAL,TANGENT)));
}
