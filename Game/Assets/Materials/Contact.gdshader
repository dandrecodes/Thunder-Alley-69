shader_type spatial;
render_mode cull_disabled, unshaded, shadows_disabled, depth_draw_never, fog_disabled;
uniform float density = 0.4;
uniform bool tire = false;
instance uniform float lift=0.;
void fragment() {
    // A dense tread patch surrounded by a soft penumbra. The chassis
    // blocks a wider region of skylight and loses contrast on the lift.
    vec2 p = UV * 2.0 - 1.0;
    float r2 = dot(p,p);
    vec2 corner=max(abs(p)-vec2(.31,.43),vec2(0.));
    float underbody=exp(-7.*dot(corner,corner))/(1.+1.97*lift);
    vec2 tread=max(abs(p)-vec2(.21,.115),vec2(0.));
    float footprint=.49*exp(-5.*r2)+.51*exp(-22.*dot(tread,tread));
    float ao=tire?footprint:underbody;
    ALBEDO = vec3(0.005,0.003,0.002);
    ALPHA = density*ao*(1.0-smoothstep(.55,.975,r2));
}
