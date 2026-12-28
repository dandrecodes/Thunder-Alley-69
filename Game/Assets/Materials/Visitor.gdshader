shader_type spatial;
render_mode cull_disabled;
uniform vec3 dye : source_color;
uniform float style;
#include "res://Assets/Materials/Person.gdshaderinc"
void vertex(){
    // The skeleton moves the mesh. Keep plaid and piping in bind space.
    width_pos=COLOR.r-.5;
    shirt=dye;
    pattern=style;
}
