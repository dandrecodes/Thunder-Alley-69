shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;
#include "res://Assets/Materials/Wear.gdshaderinc"

uniform vec4 base : source_color;
uniform float metallic = .45;
uniform float finish = .42;
uniform float brake_heat=0.;
uniform float decay = 0.;
uniform vec2 road_film;
uniform float exposure = 0.;
uniform int surface;
uniform int residue;
uniform bool wheel;
uniform bool exterior;
uniform bool brushed;
uniform bool turned;
uniform vec4 profile;
instance uniform float tire_load=0.;
instance uniform vec3 wheel_shift = vec3(0.);

// Material families in PartFinish.cs. Unclassified surfaces take dirt only.
const int ENAMEL=1;
const int IRON=2;
const int ALLOY=3;
const int PLATED=4;
const int BRASS=5;
const int RUBBER=6;
const int SIDEWALL=7;
const int PAN=1;
const int INLINE=2;
const int BANK=3;
const int TRANSMISSION=4;
const int HEAD_FACE=5;
const int PISTON=6;
const int PLUG=7;
const int MANIFOLD=8;
const int CROWN=9;
varying vec3 p;
varying vec3 n;
void vertex() {
    p=VERTEX;
    n=NORMAL;
    if(tire_load>0. && (surface==RUBBER || surface==SIDEWALL)) {
        // Resolve the tread's lowest point even as the wheel rotates.
        vec2 down=-normalize(vec2(MODEL_MATRIX[1].y,MODEL_MATRIX[2].y)+vec2(1.e-8));
        float depth=dot(down,VERTEX.yz);
        float zone=smoothstep(.222,.341,depth);
        VERTEX.x*=1.+.088*tire_load*zone;
        VERTEX.yz+=down*min(.014*tire_load*zone,max(0.,.35-depth));
    }
}
// Oil seeps out around the pan, valve cover gaskets and filler neck.
// Distances use the local casting coordinates of the fitted engine.
float seepage(float spread) {
    float dist=1.;
    if(residue==PAN) dist=abs(p.y-.377);
    if(residue==INLINE) dist=abs(p.y-.799);
    if(residue==BANK) {
        vec2 section=vec2(abs(p.x)-.185,p.y-.594);
        vec2 axis=vec2(.643,.766);
        float h=dot(section,axis);
        dist=min(abs(h-.107),abs(h-.202));
        if(p.x<0. && h>.25) {
            vec2 q=vec2(dot(section,vec2(.766,-.643)),p.z+.186);
            dist=min(dist,abs(length(q)-.042)*.78);
        }
    }
    if(residue==TRANSMISSION) {
        // The bellhousing, tail seal and ribs on the transmission case.
        dist=min(abs(p.z+.219),min(abs(p.z-.291),abs(p.z-.07)));
        dist=min(dist,min(abs(p.z+.025),abs(p.z-.22))+.004);
    }
    return (1.-smoothstep(.002,.009+.044*spread,dist))*(.38+.62*spread);
}

// The combustion faces in loose_parts.py have much darker deposits than
// the machined gasket faces, porcelain insulators or piston skirts.
float carbon() {
    if(residue==CROWN)return .91;
    if(residue==PISTON)return smoothstep(.065,.084,p.y);
    if(residue==PLUG)return smoothstep(.012,.026,-p.z);
    if(residue==HEAD_FACE) {
        float chamber=length(vec2(mod(p.x,.127)-.0635,p.z));
        return (1.-smoothstep(.054,.061,chamber))*smoothstep(.101,.108,p.y);
    }
    return 0.;
}
void fragment() {
    vec3 w=face_weights(n);
    vec3 q=p+wheel_shift;
    vec4 stains=surface_wear(q*(exterior?.71:1.34),w);
    vec4 detail=surface_wear(q*5.3+vec3(.32,.06,.79),w);
    float grit=detail.g-.5;
    float age=smoothstep(.025,.97,decay)*.46+.54*decay;
    float marks=clamp(stains.a*1.44+detail.a*.62,0.,1.)*age;
    float deposits=clamp(.54+.87*(stains.b-.5)+.49*(detail.b-.5),0.,1.);
    float pits=stains.r*.74+detail.r*.26+.21*grit;
    vec3 color=base.rgb;
    float rough=finish;
    float metal=metallic;
    // The same three triplanar samples supply finish colour, slope and gloss.
    float tone;
    vec4 grain_map=sample_finish(q*profile.x,w,tone);
    color*=1.+tone*profile.z;
    rough+=(grain_map.w-.70)*profile.w;
    float height=.000036*grit;
    if(turned) {
        // The wheel spindle runs along local X. Fade lathe marks before
        // they become smaller than a pixel on a moving wheel.
        float r=length(p.yz);
        float face=smoothstep(.64,.94,abs(n.x));
        float phase=r*510.;
        float lines=sin(6.283185*phase)*face*(1.-smoothstep(.17,.48,fwidth(phase)));
        height+=.000034*lines;
        rough+=.041*lines;
        color*=1.+.059*lines;
    }
    if(surface==RUBBER || surface==SIDEWALL) {
        // A sun-faded casing collects pale dirt. Curb marks concentrate on
        // the bulge of the sidewall and are independent of the wheel trim.
        float radius=length(p.yz);
        float bulge=1.-smoothstep(.018,.069,abs(radius-.282));
        // Shallow mould ribs around the bead and shoulder, below the tread.
        float bead=abs(radius-.222);
        float shoulder=abs(radius-.304);
        float rib=1.-smoothstep(.00045,.00165+fwidth(radius),min(bead,shoulder));
        rib*=abs(n.x)*(1.-smoothstep(.0016,.005,fwidth(radius)));
        height+=.00046*rib;
        color*=1.+.18*rib;
        rough-=.084*rib;
        float curb=bulge*age*smoothstep(.39,.77,stains.r+.17*detail.b);
        float chafe=clamp(marks*(.44+bulge)+curb*.29,0.,1.);
        float silt=(.3*age+.7*road_film.x)*deposits*(1.-smoothstep(.314,.35,radius)*.66);
        color*=1.+.17*grit+.27*age*(stains.b-.5);
        if(surface==SIDEWALL) {
            color=mix(color,vec3(.26,.186,.108),silt*.73+.14*age);
            color=mix(color,vec3(.062,.048,.037),chafe);
        } else {
            color+=vec3(.010,.010,.010)*age;
            color=mix(color,vec3(.101,.088,.071),silt*.36);
            color=mix(color,vec3(.139,.132,.118),chafe*.63);
        }
        rough+=age*.135+.082*grit;
        height+=.00016*grit-.00029*chafe;
    } else {
        // Tight bends in the mesh expose edges first. Use dimensioned
        // curvature so chips stay put as the camera moves in for a repair.
        float bend=(length(dFdx(n))+length(dFdy(n)))/max(.00002,length(dFdx(p))+length(dFdy(p)));
        float rim=smoothstep(15.,106.,bend);
        float low=wheel?.39:clamp(.54-.46*n.y,0.,1.);
        float film=age*clamp(.12+.25*low+.78*deposits,0.,1.);
        if(exterior||wheel)film*=.38;
        float oil=age*smoothstep(.42,.84,deposits+.18*low+.19*(pits-.5));
        if(!exterior&&!wheel) {
            // Early use knocks back the factory shine before paint fails.
            float handling=age*(1.-age);
            film+=handling*(.39+.59*deposits);
            oil+=handling*smoothstep(.28,.82,deposits);
        }
        float clean_rub=age*rim*(1.-deposits);
        if(exterior || wheel)oil*=.22;
        // Stained varnish and baked oil sit on the surviving finish.
        color*=1.-.43*film;
        color=mix(color,vec3(.034,.020,.010),.71*oil);
        color=mix(color,vec3(.172,.122,.074),film*(wheel?.19:.103));
        rough+=.28*film+.049*age-.17*oil+.062*grit;
        metal*=1.-film*.52;
        float attack=pits+.067*rim+.065*(deposits-.5)+.174*marks;
        float fault=attack-(.997-.45*age);
        if(!exterior&&!wheel)fault+=.163*age*(1.-age);
        float damage=0.;
        if(surface==ENAMEL || surface==IRON || surface==PLATED) {
            // Steel under broken enamel darkens at the centre of a chip.
            // Polished trim mostly dulls, with scattered pinholes and pits.
            if(surface==PLATED)fault-=.157;
            if(surface==IRON)fault+=.038;
            if(exterior&&surface!=PLATED)fault-=.038;
            // Untarnished scratches and nicks on newer hardware. A rusty
            // core takes both a worn finish and enough time in service.
            fault-=.119*(1.-exposure);
            float split=smoothstep(-.053,.008,fault)*smoothstep(.07,.37,age)*(.43+.57*exposure);
            float oxide=smoothstep(-.004,.059,fault)*smoothstep(.16,.63,age)*exposure;
            vec3 exposed=vec3(.208,.177,.136)*(.55+.81*detail.b);
            float center=smoothstep(.011,.187,fault+.21*(stains.b-.5));
            vec3 rust=mix(vec3(.172,.057,.017),vec3(.047,.018,.009),center);
            rust*=.57+.89*detail.g;
            color=mix(color,exposed,split);
            color=mix(color,rust,oxide);
            metal=mix(metal,.53,split)*(1.-.96*oxide);
            rough=mix(rough,.58+.25*oxide+.12*grit,split);
            damage=split;
            height+=split*(grit*.00056-.00016)-.00018*oxide;
        } else if(surface==ALLOY || surface==BRASS) {
            // Aluminium goes chalky. Brass and copper tarnish in patches.
            float bloom=smoothstep(-.124,.083,fault+.044)*smoothstep(.04,.68,age)*(.52+.48*exposure);
            vec3 scale=surface==ALLOY?vec3(.234,.211,.177):vec3(.104,.075,.036);
            color=mix(color,scale*(.61+.78*detail.g),bloom*.76);
            metal*=1.-.82*bloom;
            rough=mix(rough,.716+.16*grit,bloom);
            height+=bloom*.00037*grit;
            damage=bloom;
        }
        float scrape=clamp(marks+clean_rub*.19,0.,1.)*(1.-.73*damage);
        color=mix(color,vec3(.47,.407,.323),scrape*(surface==0?.116:.48));
        color*=1.+(.096+age*.36)*grit+.37*film*(detail.b-.5);
        height+=grit*(.000105*film+(surface==IRON?.00011:0.))-.000128*scrape;
        rough+=.08*scrape;
        if(residue>=PAN&&residue<=TRANSMISSION) {
            float leak=seepage(deposits)*smoothstep(.055,.59,age);
            color=mix(color,vec3(.018,.009,.003),leak*.94);
            rough=mix(rough,.213+.17*grit,leak);
            metal*=1.-leak;
        }
        if(residue==MANIFOLD) {
            float heat=smoothstep(.25,.6,p.y)*age;
            vec3 stain=mix(vec3(.13,.076,.035),vec3(.058,.049,.081),smoothstep(.37,.69,stains.b));
            color=mix(color,stain,heat*.56);
            rough+=heat*.094;
        } else if(residue>=HEAD_FACE) {
            float soot=carbon()*smoothstep(.024,.56,age)*clamp(.53+.34*age+.41*(stains.r-.4)+.18*grit,0.,1.);
            color=mix(color,vec3(.023,.017,.011)*(.52+.87*detail.g),soot);
            metal*=1.-.87*soot;
            rough=mix(rough,.73+.14*grit,soot);
        }
    }
    NORMAL=relief(VERTEX,FRONT_FACING?NORMAL:-NORMAL,height);
    ALBEDO=color;
    EMISSION=vec3(1.63,.118,.012)*brake_heat*brake_heat;
    vec3 slope=mat3(VIEW_MATRIX)*MODEL_NORMAL_MATRIX*grain_map.xyz;
    slope-=NORMAL*dot(NORMAL,slope);
    NORMAL=normalize(NORMAL+slope*(FRONT_FACING?profile.y:-profile.y));
    ROUGHNESS=clamp(rough,.109,.955);
    METALLIC=metal;
    SPECULAR=.447;
    if(brushed || turned) {
        // Construct a tangent in view space on imported parts without UVs.
        vec3 axis=abs(n.y)>.87?vec3(0.,0.,1.):vec3(0.,1.,0.);
        if(turned && abs(n.x)>.72 && length(p.yz)>.001) axis=vec3(0.,p.yz);
        vec3 grain=mat3(VIEW_MATRIX)*mat3(MODEL_MATRIX)*axis;
        TANGENT=normalize(cross(NORMAL,grain));
        BINORMAL=normalize(cross(NORMAL,TANGENT));
        ANISOTROPY=.43*(1.-.78*age);
        ANISOTROPY_FLOW=vec2(1.,0.);
    }
    if(surface==PLATED) {
        METALLIC=mix(max(.94,metal),metal,age);
        ROUGHNESS=mix(.097,ROUGHNESS,.21+.79*age);
    }
    if(UV2.x>0.) {
        vec2 scuff=collision_wear(p,n,UV2);
        ALBEDO=mix(ALBEDO,vec3(.23,.213,.187)*(.37+detail.g),scuff.x*.85);
        ROUGHNESS=mix(ROUGHNESS,.68-.23*scuff.y,scuff.x);
        METALLIC=mix(METALLIC,.67,scuff.x);
    }
    float dust=road_film.x*(wheel?.82:.54)*clamp(.13+deposits+.51*grit,0.,1.);
    ALBEDO=mix(ALBEDO,vec3(.165,.127,.085)*(.73+.52*detail.g),dust);
    METALLIC*=1.-dust;
    ROUGHNESS=mix(ROUGHNESS,.78,dust);
    float damp=road_film.y*(.65+.35*stains.b);
    ALBEDO*=1.-damp*(wheel?.34:.12);
    ROUGHNESS=mix(ROUGHNESS,.105,damp*.78);
}
