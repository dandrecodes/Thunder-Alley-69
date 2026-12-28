shader_type sky;
uniform sampler2D room : filter_linear_mipmap, repeat_enable;
uniform sampler2D daylight : filter_linear_mipmap, repeat_enable;
uniform bool showers=false;
uniform bool night=false;
uniform bool sunset=false;
uniform bool workshop=true;

void sky() {
    if (AT_CUBEMAP_PASS && workshop) {
        // Diffuse bounce and chrome reflections inside the shop.
        vec3 bounce = night ? vec3(.22,.28,.4) : sunset ? vec3(1.,.75,.58) : vec3(1.);
        COLOR = texture(room, SKY_COORDS).rgb * bounce;
    } else {
        // Keep the daylight above the distant tree line even on a low orbit.
        vec2 uv = vec2(SKY_COORDS.x, max(.012, SKY_COORDS.y-.085));
        vec3 clouds = texture(daylight,uv).rgb;
        float altitude = smoothstep(-.04,.274,EYEDIR.y);
        vec3 haze = mix(vec3(1.36,1.68,1.94),vec3(.116,.384,.857),altitude);
        COLOR = mix(haze,clamp(clouds,vec3(.16),vec3(3.08)),.186+.25*altitude);
        if (sunset) {
            float elevation = max(0.,EYEDIR.y);
            vec3 gold = mix(vec3(2.92,.76,.19),vec3(.56,.166,.22),smoothstep(0.,.162,elevation));
            gold = mix(gold,vec3(.056,.076,.21),smoothstep(.116,.43,elevation));
            vec3 light = min(clouds,vec3(2.5));
            COLOR = gold * (.62 + .25*light.r) + light * vec3(.19,.116,.121);
        } else if (night) {
            vec3 glow = mix(vec3(.045,.067,.144),vec3(.008,.017,.053),altitude);
            COLOR = glow + min(clouds*.07,vec3(.31));
        }
        if (showers) {
            float grey=dot(COLOR,vec3(.21,.72,.07));
            COLOR=mix(COLOR,grey*vec3(.75,.831,.89),.72)*.74;
        }
    }
}
