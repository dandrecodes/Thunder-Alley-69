// Original UVs for the diffuse maps. UV2.x stores the surface number with
// curvature or distance to the hem. UV2.y is height before the figure posed.
uniform sampler2D skin_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D garment_tex : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform sampler2D shoe_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D skin_detail : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D twill : filter_linear_mipmap_anisotropic, repeat_enable;
#ifndef DRIVER
uniform sampler2D hair_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D eyes_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D brow_tex : source_color, filter_linear_mipmap, repeat_disable;
uniform sampler2D lash_tex : source_color, filter_linear_mipmap, repeat_disable;
#endif
uniform vec3 complexion : source_color;
uniform int look;
varying vec3 shirt;
varying float width_pos;
varying float pattern;

float stripe(float x,float half_width,float footprint){
    return 1.-smoothstep(half_width-footprint,half_width+footprint,abs(x));
}

void fragment(){
    int part=int(round(UV2.x));
    float detail=UV2.x-float(part);
    float h=UV2.y;
    float px=max(.00045,fwidth(h)*.56);
    vec3 color=vec3(.1);
    float rough=.61;
    float spec=.35;
    float cavity=1.;
    vec2 slope=vec2(0.);
    vec3 scatter=vec3(0.);
    if(part==0){
        vec3 skin=texture(skin_tex,UV).rgb;
        vec4 micro=texture(skin_detail,UV*23.);
        float pigment=texture(skin_detail,UV*7.63+vec2(.13,.61)).a-.5;
        // Preserve the original variation around the lips, veins and nails.
        float l=dot(skin,vec3(.299,.587,.114));
        skin*=clamp(.82+.42*l,.85,1.13);
        float hollow=smoothstep(.15,.36,detail);
        float raised=1.-smoothstep(.015,.16,detail);
        color=skin*complexion*(1.-.27*hollow+.068*raised);
        color*=1.+vec3(.19,.29,.39)*pigment+.39*(micro.a-.5)+.27*(micro.b-.5);
        color*=mix(vec3(1.),vec3(1.06,.95,.91),raised);
        cavity=1.-.38*hollow;
        rough=clamp(.526-.072*raised+.14*hollow-.27*(micro.b-.5)+.1*pigment,.37,.74);
        slope=(micro.rg-.5)*.49;
        spec=.335;
        scatter=color*vec3(.245,.078,.045);
    } else if(part==1 || part==2){
        bool denim=part==2;
        vec3 garment=texture(garment_tex,UV).rgb;
        vec4 cloth=texture(twill,UV*(denim?14.:10.));
        float thread=cloth.b-.5;
        if(denim){
            color=garment*vec3(.72,.79,.89);
            color*=.86+.25*pattern/5.;
            rough=.764;
        } else {
            // Use the cloth folds, replacing vendor marks with period colors.
            float folds=look==0?garment.b/.624:look==1?garment.b/.271:garment.b/.128;
            if(look==0)folds=mix(1.,folds,smoothstep(.064,.103,abs(UV.y-.166)));
            if(look==1)folds=mix(1.,folds,smoothstep(.093,.137,length((UV-vec2(.79,.23))*vec2(1.,.84))));
            folds=clamp(1.+(folds-1.)*1.46,.36,1.43);
            vec3 base_dye=shirt;
            vec3 piping=vec3(.83,.688,.406);
            float front=look==1?.412:look==0?.518:.578;
            float row=h-front;
            float broad=stripe(row,.031,px);
            float pin=stripe(abs(row)-.048,.004,px);
            float check=abs(fract(h*11.)-.5);
            float crossline=abs(fract(width_pos*11.)-.5);
            float dx=max(.0004,fwidth(width_pos)*.55);
            float plaid=stripe(check,.132,px*11.);
            float warp=stripe(crossline,.134,dx*11.);
            if(pattern<.5){
                base_dye=mix(base_dye,piping,.84*broad);
                base_dye=mix(base_dye,vec3(.46,.082,.032),pin);
                base_dye*=1.-.55*stripe(row+.003,.004,px);
            } else if(pattern<1.5){
                base_dye*=1.-.32*plaid;
                base_dye=mix(base_dye,piping,.46*stripe(check-.23,.036,px*11.));
            } else if(pattern<2.5){
                base_dye*=1.-.39*(plaid+warp);
                float fine=max(stripe(check-.23,.022,px*11.),stripe(crossline-.23,.022,dx*11.));
                base_dye=mix(base_dye,piping,.34*fine);
            } else if(pattern<3.5){
                // Contrast raglan sleeves.
                base_dye*=1.-.69*smoothstep(.148,.165,abs(width_pos)+.34*max(0.,row));
            } else if(pattern<4.5){
                base_dye=mix(base_dye,piping,.83*stripe(width_pos-.088,.016,dx));
                base_dye*=1.-.67*stripe(width_pos-.114,.004,dx);
            } else {
                base_dye*=.86+cloth.a*.24;
            }
            // Ribbed openings, a recessed stitch line and a narrow contrast welt.
            float hem=1.-smoothstep(.012-px,.015+px,detail);
            base_dye=mix(base_dye,base_dye*.24,hem);
            base_dye=mix(base_dye,piping,.57*stripe(detail-.008,.0017,px));
            base_dye*=1.-.32*stripe(detail-.019,.0016,px);
            color=base_dye*folds;
            cavity=.84+.16*min(1.,folds);
            rough=.806;
        }
        color*=1.+.47*thread+.34*(cloth.a-.5);
        slope=(cloth.rg-.5)*(denim?.91:.62);
        rough-=.27*thread;
        spec=.248;
    } else if(part==3) {
        color=texture(shoe_tex,UV).rgb*vec3(.53,.41,.33);
        rough=.485;
        slope=(texture(twill,UV*4.).rg-.5)*.37;
#ifndef DRIVER
    } else if(part==4) {
        vec4 strand=texture(hair_tex,UV);
        if(strand.a<.32)discard;
        color=strand.rgb*(look==1?vec3(.98,.81,.68):vec3(.64,.55,.48));
        rough=.672;
        spec=.23;
    } else if(part==5){
        // The outer cornea shell is a transparent region of the eye map.
        vec4 eye=texture(eyes_tex,UV);
        if(eye.a<.51)discard;
        color=eye.rgb*.62;
        rough=.285;
        spec=.42;
    } else {
        vec4 brow=part==6?texture(brow_tex,UV):texture(lash_tex,UV);
        if(brow.a<.35)discard;
        color=brow.rgb*.59;
#endif
    }
    ALBEDO=max(color,vec3(.001));
    NORMAL_MAP=vec3(.5+slope,1.);
    ROUGHNESS=rough;
    SPECULAR=spec;
    BACKLIGHT=scatter;
    AO=cavity;
}
