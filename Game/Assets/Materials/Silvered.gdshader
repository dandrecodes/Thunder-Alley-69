shader_type spatial;
render_mode unshaded, fog_disabled, cull_back;

// The camera faces aft. Reverse its image horizontally to keep the left lane on the left.
uniform sampler2D rear : source_color, filter_linear, repeat_disable;
void fragment() {
    vec2 edge = abs(UV - vec2(.5)) * vec2(3.20,1.);
    vec2 corner = edge - vec2(1.39,.29);
    float d = length(max(corner,vec2(0.))) + min(max(corner.x,corner.y),0.) - .21;
    if(d > 0.) discard;
    vec3 light = texture(rear,vec2(1.-UV.x,UV.y)).rgb;
    float silver = 1. - .36*smoothstep(-.065,0.,d);
    float highlight = .016*pow(1. - UV.y,4.);
    ALBEDO = light * silver * vec3(.85,.912,.934) + vec3(.009,.013,.015) + highlight;
}
