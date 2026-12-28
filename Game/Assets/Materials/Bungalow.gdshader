shader_type spatial;
render_mode diffuse_burley;

// Use the dimensions of the house rather than stretch one image per face.
// 0 plaster, 1 overlapping siding, 2 shingles, 3 masonry, 4 woodwork.
uniform int finish = 0;
uniform vec3 paint : source_color = vec3(1.);
uniform sampler2D surface_map : repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D grain : hint_normal, repeat_enable, filter_linear_mipmap_anisotropic;
uniform sampler2D patina : repeat_enable, filter_linear_mipmap;
varying vec3 local;
varying vec3 face;
varying vec3 stain;

void vertex() {
    local = VERTEX;
    face = NORMAL;
    stain = paint * pow(COLOR.rgb, vec3(2.2));
}

float vary_piece(vec2 tile) {
    vec3 q = fract(tile.xyx * vec3(.1031,.1030,.0973));
    q += dot(q,q.yzx+33.33);
    return fract((q.x+q.y)*q.z);
}

// Antialias the narrow mortar joints as the car camera pulls away.
float joint(float t,float width) {
    float px = max(.001, fwidth(t));
    float d = abs(fract(t+.5)-.5);
    return mix(1.-smoothstep(width-px*.54,width+px*.54,d),2.*width,smoothstep(.29,.8,px));
}

void fragment() {
    vec3 n=abs(face);
    vec2 p=n.y>.71 ? local.zx : n.x>.71 ? vec2(local.z,local.y) : local.xy;
    // Course tops align with the physical lap on the plank scan.
    vec2 uv = p / vec2(2.67,1.348);
    if (finish==0) uv=p/2.57;
    if (finish==2) uv=p.yx*vec2(.93,1.69);
    if (finish==3) uv=p/1.51;
    if (finish==4) uv=p*vec2(.67,1.75);
    uv.y = -uv.y;
    vec3 scan=texture(surface_map,uv).rgb;
    vec3 weather=texture(patina,p*.253+vec2(.612,.237)).rgb;
    float age = clamp((weather.r-.43)*3.5,.0,1.);
    float light = dot(scan,vec3(.24,.64,.12));
    vec3 color=stain;
    float relief=.48;
    ROUGHNESS=.77;
    if (finish==0) {
        color *= clamp(.89+(light-.56)*1.45,.52,1.08);
        color *= mix(.84,1.,age);
        relief=.84;
        ROUGHNESS=.91;
    } else if (finish==1) {
        float course=p.y/.22467;
        color *= clamp(.94+(light-.58)*2.16,.24,1.22);
        color *= .91+.13*vary_piece(vec2(floor(course),2.));
        color *= 1.-.16*joint(course,.055);
        relief=.78;
    } else if (finish==2 || finish==3) {
        bool brick=finish==3;
        vec2 unit=p/(brick?vec2(.247,.094):vec2(.159,.209));
        float course=floor(unit.y);
        if (brick) {
            unit.x+=mod(course,2.)*.5;
        } else {
            // Split cedar has irregular widths. Keep each seam vertical for
            // the full course and offset joints in the next row.
            unit.x+=.5*course+.183*sin(unit.x*1.73+course*1.36)+.14*sin(unit.x*.72+course*3.812);
        }
        float dye=vary_piece(floor(unit));
        float seam=max(joint(unit.x,brick?.026:.029),joint(unit.y,brick?.069:.041));
        float depth=fract(unit.y);
        if(brick) {
            color*=.86+.42*dye;
            color*=clamp(.93+(light-.56)*1.47,.57,1.13);
            color*=mix(vec3(.9,.72,.61),vec3(1.,1.19,1.24),dye);
            color=mix(color,vec3(.39,.339,.254),seam*.78);
        } else {
            color*=.81+.47*dye;
            color*=clamp(.975+(light-.427)*1.68,.64,1.23);
            color*=(1.-.58*seam)*(1.-.36*depth*depth);
            color*=mix(.90,1.,age);
        }
        relief=.68;
    } else {
        color*=clamp(.82+(light-.443)*1.47,.55,1.17);
        color*=.87+.17*age;
        relief=.28;
        ROUGHNESS=.59;
    }
    ALBEDO=color;
    NORMAL_MAP=texture(grain,uv).rgb;
    NORMAL_MAP_DEPTH=relief;
}
