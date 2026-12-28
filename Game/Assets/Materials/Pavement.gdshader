shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;
uniform sampler2D asphalt : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D normal_tex : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D gloss : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D repairs : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D distress : filter_linear_mipmap_anisotropic, repeat_enable;
uniform int road;
uniform float width_m=6.0;
uniform float lane_m;
uniform float finish_m;
uniform float rubber;
uniform vec4 left_track;
uniform vec4 right_track;
uniform vec2 rubber_end;
uniform float wetness=0.;
uniform float polished=.53;
float band(float at,float halfw,float pixel){
    return 1.-smoothstep(halfw-pixel,halfw+pixel,abs(at));
}
void fragment(){
    float x=abs(UV.x);
    float d=UV.y;
    vec2 uv=UV*.184;
    vec3 road_tint=texture(asphalt,uv).rgb;
    vec3 marks=texture(repairs,UV*.062+vec2(.73,.22)).rgb;
    float noise=texture(gloss,uv).r;
    float variation=texture(asphalt,vec2(UV.x*.446,UV.y*.051)).r;
    float gap=max(.003,fwidth(x)*.65);
    float ygap=max(.002,fwidth(d)*.65);
    float scuff=smoothstep(.0,.18,marks.r+variation*.32);
    float grip=0.;
    if(road==0) {
        float path=abs(x-lane_m+.08*sin(d*.076)+.05*sin(d*.27));
        grip=band(path-.737,.228+.11*noise,.21)*.778;
        grip+=band(path-.745,.104,.191)*.37;
        grip+=band(path,.97,.48)*.22;
        grip*=1.-.87*smoothstep(18.,finish_m,d);
        grip*=smoothstep(-18.,-.6,d);
    } else {
        grip=band(abs(x-width_m*.453)-.777,.244,.559)*.281;
    }
    vec3 surface=mix(road_tint,marks*.784,.226)*(.742+variation*1.58);
    surface*=vec3(.765,.764,.803)*max(.321,1.-grip*rubber);
    // The patch and fracture projections have different periods down the road.
    vec2 repair_uv=UV/vec2(15.,32.)+vec2(.5,.13);
    vec3 wear=texture(distress,repair_uv).rgb;
    float fracture=texture(distress,UV/vec2(11.9,23.7)+vec2(.52,.07)).r;
    float joint=smoothstep(.17,.68,wear.g+.16*(noise-.5));
    float spill=wear.b*(.59+.41*noise);
    float crack=max(wear.r,fracture*.74)*(1.-joint*.8);
    surface=mix(surface,marks*.41,joint*.64);
    surface*=1.-.44*crack-.38*spill;
    surface*=1.-.18*smoothstep(width_m-.59,width_m,x);
    float edge=band(x-width_m+.42,.066,gap);
    float central=band(x-.122,.052,gap);
    float centerfade=1.-smoothstep(.051,.37,gap);
    float white=edge;
    float gold=central;
    if(road==0) {
        float launch=1.-smoothstep(12.,15.,d);
        float center=.12+.65*launch;
        float apron=max(1.-smoothstep(center-gap,center+gap,x),smoothstep(width_m-.42-gap,width_m-.42+gap,x));
        surface=mix(surface,vec3(.46,.051,.026),apron*(.54+.29*scuff));
        white=max(band(x-center,.072,gap),edge);
        white=max(white,band(d-2.41,.115,ygap));
        white=max(white,band(d-1.93,.036,ygap));
        float flag=mod(floor(UV.x*3.)+floor((d-finish_m)*3.),2.);
        float stripe=band(d-finish_m,.664,ygap)*(1.-smoothstep(.05,.36,ygap));
        surface=mix(surface,vec3(.026),stripe);
        white=max(white,stripe*flag);
        gold=0.;
    } else if(road==1 || road==4) {
        float dash=band(mod(d,11.36)-2.4,1.782,ygap);
        white=max(edge,dash*band(x-width_m*.511,.057,gap));
    }
    if(road!=0)white=max(white,band(d-finish_m,.135,ygap));
    white*=centerfade*(.73+.227*scuff);
    gold*=centerfade*(.686+.31*scuff);
    vec3 paint=vec3(.714,.683,.539);
    surface=mix(surface,paint,white);
    surface=mix(surface,vec3(.835,.511,.058),gold);
    ALBEDO=surface*(1.-.32*crack);
    float markings=clamp(max(white,gold),0.,1.);
    float aggregate=clamp(polished+(noise-.44)*.58+marks.r*.218-.127*grip,.298,.891);
    ROUGHNESS=mix(aggregate,.47+.14*noise,markings);
    ROUGHNESS=clamp(ROUGHNESS-.15*joint-.27*spill+.1*crack,.17,.94);
    // Pools collect along repairs and in the depressions between tire paths.
    float pool=wetness*smoothstep(.038,.18,marks.r+variation*.48+joint*.19+spill*.24-grip*.15);
    ROUGHNESS=mix(ROUGHNESS,.245-.162*pool,wetness*.86);
    ALBEDO*=1.-wetness*(.30+.16*pool)*(1.-.67*markings);
    CLEARCOAT=wetness*(.29+.53*pool);
    CLEARCOAT_ROUGHNESS=.26-.18*pool;
    // Wheel spacing, axle offset, contact width and starting station.
    if(road==0 && left_track.z>0. && d<0.){
        vec4 patch_data=UV.x<0.?left_track:right_track;
        float end=UV.x<0.?rubber_end.x:rubber_end.y;
        float travel=d+patch_data.y-patch_data.w;
        float lateral=abs(x-lane_m)-patch_data.x;
        float pool_edge=length(vec2(lateral*1.89,travel-.19));
        float liquid=1.-smoothstep(.72,1.,pool_edge+.18*noise+.45*variation);
        float tread=band(lateral,patch_data.z,(gap+.012)*1.3);
        float grooves=band(abs(lateral)-patch_data.z*.55,.008,gap+.004);
        float streak=tread*(1.-.36*grooves)*smoothstep(.0,.46,travel)
            *(1.-smoothstep(end-.76,end+.04,d+patch_data.y));
        ALBEDO*=1.-.42*liquid;
        ALBEDO*=1.-streak*(.87-.26*noise);
        ROUGHNESS=mix(ROUGHNESS,.11+.11*noise,max(liquid,streak*.57));
        CLEARCOAT=max(CLEARCOAT,liquid*.81);
        pool=max(pool,liquid);
    }
    AO=1.-.32*crack;
    SPECULAR=.492;
    NORMAL_MAP=texture(normal_tex,uv).rgb;
    NORMAL_MAP_DEPTH=(.528-.16*grip)*(1.-.46*markings)*(1.-.65*pool);
}
