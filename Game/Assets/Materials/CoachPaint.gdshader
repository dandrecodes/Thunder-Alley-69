shader_type spatial;
render_mode cull_disabled, diffuse_burley, specular_schlick_ggx;
uniform vec4 enamel : source_color = vec4(0.21,0.48,0.49,1);
uniform vec4 stripe : source_color = vec4(0.94,0.85,0.66,1);
#include "res://Assets/Materials/Wear.gdshaderinc"
#include "res://Assets/Materials/Rinse.gdshaderinc"
uniform sampler2D edges : filter_linear_mipmap, repeat_disable;
uniform int panel_index;
uniform vec2 axles;
uniform float half_length;
uniform bool fiberglass;
uniform bool vinyl;
uniform float wear = 0.;
uniform float yard_loss = 0.;
uniform float exposure = 0.;
uniform int scheme = 0;
uniform vec3 side_band;
uniform vec3 offset;
uniform float gloss = 1.0;
uniform float flakes = 0.;
varying vec3 p;
varying vec3 n;
void vertex(){
    p = VERTEX + offset;
    n = NORMAL;
}
float panel_edge(vec3 w) {
    if (panel_index < 0) return 0.;
    vec2 cell=vec2(float(panel_index%8),float(panel_index/8)*2.);
    vec2 scale=vec2(512.,192.)/vec2(textureSize(edges,0));
    vec2 side=vec2(.5+p.z/6.,p.y/2.25);
    vec2 deck=vec2(side.x,1.5+p.x/2.25);
    float lip=texture(edges,(cell+side)*scale).r*smoothstep(.48,.74,abs(p.x));
    float seam=texture(edges,(cell+deck)*scale).r*smoothstep(.56,.8,p.y);
    return lip*w.x + seam*w.y;
}

void fragment(){
    vec3 w=face_weights(n);
    vec3 color = enamel.rgb;
    float x=abs(p.x);
    float stripe_mask=0.0;
    if(scheme==1) stripe_mask = 1.0-smoothstep(0.079,0.083,abs(x-.13));
    if(scheme==2) {
        // Bodies without separate stripe meshes use a painted rocker band.
        // Keep it on the sides, clear of the wheel wells and front valance.
        float span=min(p.z-side_band.x,side_band.y-p.z);
        stripe_mask=(1.-smoothstep(.038,.041,abs(p.y-side_band.z)))*smoothstep(0.,.005,span)*smoothstep(.52,.63,x);
    }
    if(scheme==3) {
        // Locate the band on the rear quarter by overhang, keeping its
        // pinstripes ahead of the return at the rear edge of the deck.
        float width=abs(p.z-(half_length-.368));
        stripe_mask=1.-smoothstep(.096,.100,width)+
            (1.-smoothstep(.004,.006,abs(width-.115)));
    }
    if(scheme==4) {
        // Applied only to the painted faces on the two hinged door nodes.
        stripe_mask=smoothstep(.32,.69,abs(n.x));
    }
    if(scheme==5) {
        // 1955 Chevy. Follow the stainless spear up into the rear quarter.
        float trim_y=.6547+.02164*(p.z-.313);
        float trim_z=.440+.382*clamp(p.y-.6547,0.,.345);
        float over=smoothstep(trim_y-.005,trim_y+.005,p.y);
        stripe_mask=over*smoothstep(trim_z-.004,trim_z+.004,p.z)*smoothstep(.738,.764,x);
    }
    color=mix(color,stripe.rgb,stripe_mask);
    vec4 patchy=surface_wear(p*.347+vec3(0.,p.z*.012,0.),w);
    vec4 fine=surface_wear(p*2.18+vec3(.22,.57,.31),w);
    float edge=panel_edge(w);
    vec2 distance_z=abs(p.z-axles);
    float low=1.-smoothstep(.22,.72,p.y);
    float wheel=(1.-smoothstep(.31,.73,min(distance_z.x,distance_z.y)))
                *(1.-smoothstep(.6,.86,p.y))*smoothstep(.51,.73,x);
    float leading=1.-smoothstep(.05,.27,p.z+half_length);
    float sun=smoothstep(.37,.96,n.y)*smoothstep(.68,1.08,p.y);
    float tired=smoothstep(.11,.82,wear);
    float rust_age=fiberglass?0.:exposure;
    float recent=1.-exposure;

    // Sun-bleached, cloudy lacquer and vertical deposits. Hold some gloss on
    // the surviving paint, especially where it has been protected from spray.
    float chalk=tired*(.23+.77*exposure)*clamp(.16+sun*.58+.78*(patchy.b-.4)+.31*(fine.b-.5),0.,1.);
    color=mix(color,color*.71+vec3(.135,.129,.111),chalk*.78);
    color*=1.+tired*(.32*(patchy.b-.5)+.17*(fine.b-.5));
    // Fans of spray trail each wheel. Deposit a lighter veil up high.
    vec2 trail=p.z-axles;
    vec2 plume=smoothstep(vec2(.14),vec2(.42),trail)*(1.-smoothstep(vec2(.47),vec2(1.42),trail));
    float spray_zone=clamp(low+.66*wheel+.24*leading+max(plume.x,plume.y)*w.x*
        (1.-smoothstep(.41,.94,p.y+.21*(patchy.b-.5))),0.,1.);
    float grit=smoothstep(.52,.85,fine.g+.31*(patchy.b-.5));
    float dust=road_film.x*clamp(.22+.53*spray_zone+.58*(patchy.b-.43)+.23*(fine.b-.5),.06,.94);
    float splash=road_film.x*spray_zone*clamp(.18+grit*.92+.83*(fine.b-.5),0.,1.);

    // Chips spread out from seams, the leading edge and lower wheel openings.
    // Lower the threshold with age so damage grows in place.
    float spray=.117*low+.099*wheel*(.39+.61*edge)+.155*edge+.066*leading;
    float score=.5+.74*(patchy.r-.5)+.31*(fine.r-.5)+.18*(fine.g-.5)+spray;
    score+=.13*max(0.,patchy.g-.69)+.094*patchy.a;
    float loss=score-(1.277-.62*wear)-.178*(1.-rust_age);
    // Exposed steel on wrecks is brightest at a fresh crease. Only older
    // donors develop deep oxidation, and fiberglass never picks up steel rust.
    if(yard_loss>0.) {
        loss+=yard_loss*(.38+.58*UV2.x+.42*edge+.22*sun);
        rust_age=fiberglass?0.:min(1.,rust_age+.36*UV2.x);
    }
    float flake=smoothstep(-.051,.006,loss)*smoothstep(.23,.54,wear)*(.39+.61*rust_age);
    float exposed=smoothstep(-.005,.041,loss)*smoothstep(.32,.58,wear);
    float contact=smoothstep(.41,.71,.52*patchy.r+.48*fine.b+.09*low);
    float scratch=clamp(patchy.a*(.23+1.69*contact)+fine.a*.32,0.,1.)
                 *smoothstep(.18,.71,wear)*(1.-.79*sun)*(1.+.47*recent);
    float rub=clamp(scratch+smoothstep(.58,.84,patchy.g)*tired*(low+wheel)*.16,0.,1.);
    vec3 primer=vec3(.268,.236,.184)*(.59+.79*fine.g);
    color=mix(color,primer,rub*.71);
    // Rust stains the surviving paint at the margins before the chip opens.
    float bleed=smoothstep(-.135,.008,loss)*tired*rust_age;
    color=mix(color,vec3(.169,.074,.029),.38*bleed);
    color=mix(color,primer,flake);
    float depth=smoothstep(.008,.154,loss+.18*(fine.b-.5));
    vec3 rust=mix(vec3(.187,.063,.019),vec3(.059,.022,.009),depth);
    vec3 substrate=fiberglass?vec3(.49,.418,.294):mix(vec3(.196,.196,.18),rust,rust_age);
    color=mix(color,substrate*(.51+1.05*fine.g),exposed*(.33+.67*rust_age));
    float broken=max(rub,flake);
    float rough=.154+.153*wear+.31*chalk+.09*tired*(fine.g-.5);
    float height=(patchy.g-.5)*.000053 + (fine.g-.5)*(.000032+.00066*flake)
                 -.00015*scratch-.00034*flake-.00026*exposed*rust_age+.00015*splash;
    NORMAL=relief(VERTEX,FRONT_FACING?NORMAL:-NORMAL,height);
    ALBEDO=color;
    // Mip-filtered aluminium particles below the lacquer. Fade their contrast
    // before they become smaller than the pixel footprint.
    float coverage=flakes*(1.-broken)*(1.-chalk)*(1.-stripe_mask)*gloss;
    vec3 layer=texture(micro,p.xy*1.46+p.z*vec2(.91,.74)).rgb;
    float fleck=smoothstep(.49,.67,layer.r)*coverage;
    float edge_light=pow(1.-abs(clamp(dot(NORMAL,VIEW),-1.,1.)),3.);
    ALBEDO=color*(1.+coverage*.15*edge_light)+vec3(.028,.026,.022)*fleck;
    METALLIC=mix(.065+.23*coverage+.22*fleck,.018,broken);
    AO=1.-.48*edge*(1.-.38*flake);
    ROUGHNESS=mix(rough+.28*(1.-gloss),.71+.18*fine.g,broken);
    CLEARCOAT=.89*(1.-(.51+.28*exposure)*tired)*(1.-broken)*gloss;
    CLEARCOAT_ROUGHNESS=.106+.19*tired+.2*chalk+.12*dust;
    if(vinyl) {
        // The factory black top has pebbled grain and fades to charcoal.
        float grain=surface_wear(p*6.1,w).g-.5;
        float fade=tired*(.41+.59*exposure)*(.19+.66*patchy.b+.25*sun);
        ALBEDO=mix(enamel.rgb,stripe.rgb,stripe_mask)*(1.+grain*.24)+vec3(.049,.046,.041)*fade;
        ROUGHNESS=.49+.22*fade+.13*grain;
        METALLIC=0.;
        CLEARCOAT=0.;
        NORMAL=relief(VERTEX,FRONT_FACING?NORMAL:-NORMAL,.00015*grain);
    }
    vec4 microfacet=micro_finish(p*2.65,w);
    vec3 slope=mat3(VIEW_MATRIX)*MODEL_NORMAL_MATRIX*microfacet.xyz;
    NORMAL=normalize(NORMAL+slope*(FRONT_FACING?1.:-1.)*(vinyl?.33:.049+.16*broken+.062*tired));
    ROUGHNESS=clamp(ROUGHNESS+.48*microfacet.w-.048*fleck,.105,.97);
    CLEARCOAT_ROUGHNESS=clamp(CLEARCOAT_ROUGHNESS+.36*microfacet.w,.092,.81);
    if(UV2.x>0.) {
        vec2 scuff=collision_wear(p,n,UV2);
        vec3 primer=mix(vec3(.057,.047,.041),vec3(.28,.238,.192),fine.b);
        vec3 bare=fiberglass?vec3(.57,.50,.38):vec3(.32,.315,.296);
        ALBEDO=mix(ALBEDO,mix(primer,bare*(.51+fine.g),scuff.y),scuff.x);
        METALLIC=mix(METALLIC,fiberglass?0.:.68*scuff.y,scuff.x);
        ROUGHNESS=mix(ROUGHNESS,.79-.36*scuff.y,scuff.x);
        CLEARCOAT*=1.-scuff.x;
    }
    // Keep loose film above the livery, scratches and oxidised metal.
    ALBEDO=mix(ALBEDO,vec3(.193,.155,.109)*(.53+.84*patchy.b),dust*.79);
    ALBEDO=mix(ALBEDO,vec3(.109,.075,.046)*(.61+.8*fine.g),splash);
    float film=clamp(dust+.6*splash,0.,1.);
    ROUGHNESS=mix(ROUGHNESS,.8,film);
    CLEARCOAT*=1.-film;
    METALLIC*=1.-film;
    if(road_film.y>0.) {
        float wet=smoothstep(0.,1.,road_film.y+.58*(patchy.b-.52))*smoothstep(0.,.24,road_film.y);
        float drops=dot(w,vec3(rinse_beads(p.zy),rinse_beads(p.xz),rinse_beads(p.xy)));
        NORMAL=relief(VERTEX,NORMAL,.0012*drops);
        ALBEDO=ALBEDO*(1.-wet*.14)+vec3(.14,.16,.17)*drops;
        CLEARCOAT=mix(CLEARCOAT,1.,wet);
        CLEARCOAT_ROUGHNESS=mix(CLEARCOAT_ROUGHNESS,.048,wet);
        ROUGHNESS=mix(ROUGHNESS,.076,wet*.72);
    }
}
