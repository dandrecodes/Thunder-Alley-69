shader_type spatial;
render_mode cull_disabled, depth_draw_never, shadows_disabled, diffuse_lambert;
uniform sampler2D eddies : repeat_enable, filter_linear_mipmap;
uniform sampler2D depth_tex : hint_depth_texture, repeat_disable, filter_nearest;
uniform bool evening;
varying vec4 puff;

void vertex(){
    puff=INSTANCE_CUSTOM;
    float size=length(MODEL_MATRIX[0].xyz);
    MODELVIEW_MATRIX=VIEW_MATRIX*mat4(INV_VIEW_MATRIX[0]*size,INV_VIEW_MATRIX[1]*size,INV_VIEW_MATRIX[2],MODEL_MATRIX[3]);
}

void fragment(){
    vec2 p=UV*2.-1.;
    // Each parcel rolls at its own rate. Advect the finer eddies across
    // the coarse ones to keep the silhouette moving as the cloud expands.
    float a=puff.y+puff.x*puff.z;
    vec2 flow=mat2(vec2(cos(a),sin(a)),vec2(-sin(a),cos(a)))*p;
    vec2 uv=flow*.29+puff.y+vec2(.03,-.08)*puff.x;
    float n=texture(eddies,uv).r;
    float fold=texture(eddies,uv*2.7+vec2(.12*n,.08*puff.x)).r;
    float grain=texture(eddies,uv*6.6+.24*fold).r;
    float turbulence=n*.61+fold*.27+grain*.12;
    float body=1.-dot(p,p)+1.55*(turbulence-.54);
    float density=smoothstep(.03,.84,body)*(1.-smoothstep(.54,1.,length(p)));
    float z=textureLod(depth_tex,SCREEN_UV,0.).r;
    vec4 scene=INV_PROJECTION_MATRIX*vec4(SCREEN_UV*2.-1.,z,1.);
    float soft=smoothstep(0.,.32,-scene.z/scene.w+VERTEX.z);
    // A cooler shadow at the contact patch, warmer light on the curls.
    float light=smoothstep(.22,.82,turbulence-.24*p.y);
    vec3 tint=mix(vec3(.14,.19,.29),vec3(.99,.98,.97),light);
    float rim=smoothstep(.47,.83,n+.15*fold-.2*p.y);
    ALBEDO=tint*.52;
    EMISSION=tint*(evening?vec3(.18,.25,.37):vec3(.27,.23,.19))
        +rim*(evening?vec3(.36,.31,.23):vec3(.47,.35,.24));
    ALPHA=puff.w*density*soft*smoothstep(.2,1.4,-VERTEX.z);
}
