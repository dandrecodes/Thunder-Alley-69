// x is accumulated road dust, y is remaining rinse water.
uniform vec2 road_film;

// Millimetre-scale beads shrink and disappear at different times. Suppress
// subpixel glints as the car pulls away or the camera looks along a panel.
float rinse_beads(vec2 metres) {
    vec2 grid=mat2(vec2(.91,.41),vec2(-.41,.91))*metres*59.;
    vec2 cell=floor(grid);
    vec3 h=fract(cell.xyx*vec3(.1031,.1030,.0973));
    h+=dot(h,h.yzx+33.33);
    h=fract((h.xxy+h.yzz)*h.zyx);
    vec2 q=fract(grid)-.19-.62*h.xy;
    float r=(.065+.105*h.x)*smoothstep(h.z*2.7,h.z*2.7+.21,road_film.y);
    float pixel=length(fwidth(grid));
    float bead=1.-smoothstep(0.,r+.32*pixel,length(q));
    return bead*clamp(r/max(.001,pixel),0.,1.)*(1.-smoothstep(.49,.98,pixel));
}
