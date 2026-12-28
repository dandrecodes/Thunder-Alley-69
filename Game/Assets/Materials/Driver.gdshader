shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;
#define DRIVER
uniform vec3 dye : source_color;
uniform float style;
#include "res://Assets/Materials/Person.gdshaderinc"
void vertex(){
    width_pos=VERTEX.x;
    shirt=dye;
    pattern=style;
}
