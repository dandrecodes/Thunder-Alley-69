shader_type spatial;
render_mode cull_disabled, diffuse_burley;

uniform vec3 tint : source_color;
varying float exposure;

void vertex() {
    vec3 world=(MODEL_MATRIX*vec4(VERTEX,1.)).xyz;
    float breeze=sin(TIME*1.34+dot(world.xz,vec2(.218,.162)))+.38*sin(TIME*2.93+world.z*.79);
    float height=smoothstep(.58,3.7,VERTEX.y);
    VERTEX.xz+=vec2(1.,.37)*height*(breeze*.031+.008*sin(world.x*5.+world.y*4.+TIME*3.2));
    exposure=.78+.32*height;
}

void fragment() {
    // The long axis of an oak leaf lies on the diagonal of its quad.
    vec2 p=vec2(UV.x-UV.y,UV.x+UV.y-1.);
    float width=.729*(1.-p.x*p.x);
    if(abs(p.y)>width)discard;
    vec3 n=normalize(NORMAL+vec3(.24*p.y,.17*p.x,.05));
    NORMAL=faceforward(n,-VIEW,n);
    float rib=1.-smoothstep(.012,.09,abs(p.y));
    ALBEDO=tint*exposure*(.93+.19*p.x+.24*rib+.08*abs(p.y));
    SPECULAR=.17;
    BACKLIGHT=tint*.21;
    EMISSION=tint*.074;
    ROUGHNESS=.79;
}
