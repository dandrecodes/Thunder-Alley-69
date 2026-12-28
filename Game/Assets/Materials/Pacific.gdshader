shader_type sky;
uniform sampler2D clouds : filter_linear_mipmap, repeat_enable;
uniform vec3 direction=vec3(-.70,.114,-.704);
uniform bool night=true;
uniform bool evening=false;

void sky(){
    vec3 env=max(texture(clouds,SKY_COORDS).rgb,vec3(0.));
    float altitude=max(0.,EYEDIR.y);
    float facing=clamp(dot(EYEDIR,normalize(direction)),0.,1.);
    float radius=length(EYEDIR-normalize(direction));
    // Sky radiance stays in the same units as the source HDR panoramas.
    if(night) {
        float horizon=exp(-altitude*7.43);
        vec3 deep=mix(vec3(.077,.173,.365),vec3(.398,.534,.826),horizon);
        float haze=pow(facing,9.);
        vec3 reflected=mix(deep,env,.412)+vec3(.51,.615,.796)*(haze*.49+pow(facing,361.)*1.097);
        float disk=1.-smoothstep(.0103,.0126,radius);
        float ring=exp(-radius*37.);
        COLOR=reflected+vec3(.821,.895,1.)*(31.*disk+5.*ring);
    } else if(evening) {
        float haze=pow(facing,4.3);
        vec3 tone=mix(vec3(1.13,.657,.403),vec3(.161,.278,.513),smoothstep(0.,.328,altitude));
        float band=exp(-altitude*8.);
        vec3 sky=mix(tone,clamp(env,vec3(.042),vec3(1.54)),.212+.292*smoothstep(.034,.45,altitude));
        float disk=1.-smoothstep(.0146,.0168,radius);
        sky+=vec3(1.,.527,.146)*(haze*band*.55+pow(facing,56.)*.662+exp(-radius*28.)*1.82);
        COLOR=sky+vec3(1.,.667,.208)*disk*16.;
    } else {
        COLOR=env;
    }
}
