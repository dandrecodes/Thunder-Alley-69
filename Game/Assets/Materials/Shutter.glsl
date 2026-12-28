#[compute]
#version 450
layout(local_size_x=8,local_size_y=8) in;
layout(set=0,binding=0) uniform sampler2D frame;
layout(set=0,binding=1) uniform sampler2D motion;
layout(set=0,binding=2) uniform sampler2D depth;
layout(rgba16f,set=0,binding=3) uniform writeonly image2D result;
layout(push_constant,std430) uniform Params {
    vec2 size;
    float shutter;
    float max_taps;
    vec4 timing;
} params;

// Grade in linear light. Keep the dust pattern fixed on the lens and vary
// the finer grain with each frame. Only bright sources create a streak.
float hash(vec2 p) {
    return fract(52.982*fract(dot(p,vec2(.06711056,.00583715))));
}
vec3 finish_frame(vec3 c,vec2 p) {
    vec2 uv=(p+.5)/params.size;
    vec2 r=uv-.5;
    float l=dot(c,vec3(.2126,.7152,.0722));
    c*=mix(vec3(.982,1.,1.027),vec3(1.021,1.,.973),smoothstep(.02,.72,l));
    c*=1.-.135*dot(r,r);
    vec2 dx=vec2(2.8/params.size.x,0.);
    vec3 glare=vec3(0.);
    for(int i=1;i<=3;i++){
        vec2 offset=dx*float(i*i);
        glare+=(max(textureLod(frame,uv+offset,0.).rgb-1.46,vec3(0.))+
                max(textureLod(frame,uv-offset,0.).rgb-1.46,vec3(0.)))/float(i);
    }
    vec2 cell=uv*vec2(145.,82.);
    float dust=step(.935,hash(floor(cell)))*(1.-smoothstep(.08,.47,length(fract(cell)-.5)));
    c+=min(glare,vec3(6.))*(.010+.023*dust);
    float grain=hash(p+params.timing.x)-.5;
    return max(vec3(0.),c+grain*.011*sqrt(clamp(l,0.,.64)));
}
void main() {
    ivec2 p=ivec2(gl_GlobalInvocationID.xy);
    if(any(greaterThanEqual(p,ivec2(params.size)))) return;
    vec4 center=texelFetch(frame,p,0);
    if(params.shutter==0.) {
        imageStore(result,p,center);
        return;
    }
    vec2 travel=texelFetch(motion,p,0).xy*params.size*params.shutter;
    float distance_px=length(travel);
    float z=texelFetch(depth,p,0).r;
    // Reject subpixel jitter, sky and invalid vectors on newly visible surfaces.
    if(params.shutter<0. || !(distance_px>1.2 && distance_px<params.size.x*.38 && z>0.)) {
        imageStore(result,p,vec4(finish_frame(center.rgb,vec2(p)),center.a));
        return;
    }
    float span=min(distance_px,clamp(params.size.y*.022,9.,32.));
    vec2 delta=travel*(span/distance_px)/params.size;
    vec2 uv=(vec2(p)+.5)/params.size;
    int pairs=int(min(params.max_taps,ceil(span*.34)));
    vec3 sum=center.rgb;
    float total=1.;
    for(int i=1;i<=pairs;i++) {
        float t=float(i)/(float(pairs)+.5);
        for(int side=-1;side<=1;side+=2) {
            vec2 tap=uv+delta*(.5*t*float(side));
            // Relative reverse-Z difference keeps the dashboard, wheels and
            // bodywork separate from the ground moving behind them.
            float sample_z=textureLod(depth,tap,0.).r;
            float separation=abs(sample_z-z)/max(z,sample_z);
            float weight=(1.-smoothstep(.026,.13,separation))*(1.-.36*t*t);
            sum+=textureLod(frame,tap,0.).rgb*weight;
            total+=weight;
        }
    }
    imageStore(result,p,vec4(finish_frame(sum/total,vec2(p)),center.a));
}
