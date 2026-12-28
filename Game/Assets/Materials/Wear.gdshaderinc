// Linear masks from Tools/FinishMaps.py. The cuts in alpha are data, not opacity.
uniform sampler2D wear_map : filter_linear_mipmap_anisotropic, repeat_enable;
uniform vec2 variation;
uniform sampler2D micro : filter_linear_mipmap, repeat_enable;

// The second UV set carries local crush depth and the original height
// relative to the contact patch. Frontal hits chip the high spots. A side
// impact drags narrower streaks of bare material along the panel.
vec2 collision_wear(vec3 p, vec3 normal, vec2 scar) {
    float side=smoothstep(.27,.84,abs(normal.x));
    float run=p.z+(.82+.35*side)*p.x;
    float h=scar.y+.018*sin(run*3.1+variation.x*6.)+.016*run;
    vec4 rub=texture(wear_map,variation+vec2(run*.43,h*4.7));
    vec4 chips=texture(wear_map,variation+vec2(run*2.04,h*3.13));
    vec4 flake=texture(wear_map,variation+vec2(run*.89,h*1.57));
    float band=1.-smoothstep(.006,.058+.114*scar.x,abs(h+.032*(flake.b-.49)));
    float streak=1.-smoothstep(.001,.009,abs(h-.042+.008*sin(run*1.52)));
    streak+=1.-smoothstep(.002,.014,abs(h+.029+.015*sin(run*2.38)));
    streak+=1.-smoothstep(.002,.007,abs(h+.079+.012*sin(run*1.17)));
    float scuff=.49*band+.47*streak+.72*(rub.b-.5)+.63*(rub.r-.5)+.38*(chips.g-.5);
    float bruise=.31*band+.88*(flake.r-.46)+.71*(chips.b-.48)+.25*(chips.g-.5);
    float score=mix(bruise,scuff,side)+.375*scar.x+.24*(flake.b-.48);
    float coverage=smoothstep(.013,.147,scar.x);
    return vec2(smoothstep(.485,.64,score),smoothstep(.71,.91,score))*coverage;
}

// Rotate projected tangent slopes into object space before blending.
// Blue stores roughness separately from the age-dependent wear masks.
vec4 sample_finish(vec3 p, vec3 w, out float tone) {
    vec4 x=texture(micro,p.zy);
    vec4 y=texture(micro,p.xz);
    vec4 z=texture(micro,p.xy);
    tone=dot(vec3(x.a,y.a,z.a),w)-.5;
    vec3 slope=vec3(0.,x.g-.5,x.r-.5)*w.x+
               vec3(y.r-.5,0.,y.g-.5)*w.y+
               vec3(z.r-.5,z.g-.5,0.)*w.z;
    return vec4(2.*slope,dot(vec3(x.b,y.b,z.b),w));
}

vec4 micro_finish(vec3 p, vec3 w) {
    float unused;
    vec4 data=sample_finish(p,w,unused);
    data.w-=.915;
    return data;
}

vec3 face_weights(vec3 n) {
    vec3 w = n*n;
    w *= w;
    return w / max(.001, w.x+w.y+w.z);
}

// Object-space projections keep the texture attached to moving parts. The
// shallow skew varies opposite faces and keeps rain tracks nearly vertical.
vec4 surface_wear(vec3 q, vec3 w) {
    return texture(wear_map, variation + q.zy + q.x*vec2(.39,.052))*w.x
         + texture(wear_map, variation + q.zx + q.y*vec2(.13,.31))*w.y
         + texture(wear_map, variation + q.xy + q.z*vec2(.27,-.04))*w.z;
}

// Perturb the shading normal from a height in metres, without requiring UVs
// or a tangent frame on the assembled meshes.
vec3 relief(vec3 position, vec3 normal, float height) {
    vec3 dx = dFdx(position), dy = dFdy(position);
    vec3 a = cross(dy,normal), b = cross(normal,dx);
    float det = dot(dx,a);
    vec3 slope = (a*dFdx(height) + b*dFdy(height)) * sign(det) / max(abs(det),1.e-10);
    return normalize(normal - slope * min(1., .44/max(.001,length(slope))));
}
