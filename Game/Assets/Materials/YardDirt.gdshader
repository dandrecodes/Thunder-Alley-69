shader_type spatial;
render_mode diffuse_burley, specular_schlick_ggx;

uniform sampler2D dirt : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D soil_normal : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D gravel : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D stones : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D dust : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D packed_normal : hint_normal, filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D distress : filter_linear_mipmap_anisotropic, repeat_enable;
uniform sampler2D variation : filter_linear_mipmap, repeat_enable;
uniform sampler2D sky_map : hint_default_black, repeat_enable, filter_linear_mipmap;
uniform sampler2D tube_light : hint_default_black, repeat_disable, filter_linear_mipmap;
uniform vec3 sign_center;
uniform float spill = 0.;
uniform float contact_power = 1.;
uniform bool wet = false;
uniform bool dark = false;
uniform vec4 bays[6]; // Sump XZ and the cosine and sine of the car's yaw.
varying vec2 ground;

void vertex() {
    ground=(MODEL_MATRIX*vec4(VERTEX,1.)).xz;
}

// A wheel packs the soil, leaves chevrons in the tread and pushes a
// narrow ridge of light gravel out on either side. Fade the fine detail
// toward the horizon so the tread does not shimmer when walking.
vec2 tracks(vec2 p,float half_track,float waviness) {
    float x=abs(p.x+waviness)-half_track;
    float edge=abs(x);
    float roll=1.-smoothstep(.078,.145,edge);
    float shoulder=smoothstep(.089,.127,edge)*(1.-smoothstep(.124,.205,edge));
    float along=p.y*10.8+edge*4.48+step(0.,p.x)*.37;
    float block=smoothstep(.06,.21,abs(fract(along)-.5));
    float groove=1.-smoothstep(.004,.011,abs(edge-.054));
    float detail=1.-smoothstep(.14,.68,fwidth(along));
    return vec2(roll*(.76+detail*(.39*block-.26-.38*groove)),shoulder);
}

// One expanding ring per cell. The radius never reaches the cell edge.
vec2 drop(vec2 cell,float phase) {
    vec2 tile=floor(cell);
    float seed=fract(sin(dot(tile,vec2(36.73,21.79)))*4139.54);
    vec2 center=.5+.31*(fract(seed*vec2(32.3,71.7))-.5);
    vec2 d=fract(cell)-center;
    float t=fract(phase+seed*28.);
    float r=length(d);
    float band=r-.32*t;
    float strength=(1.-smoothstep(.0,.053,abs(band)))*(1.-t);
    return d/(r+.001)*strength*sin(94.*band);
}

void fragment() {
    vec2 p=ground;
    vec3 wide=texture(variation,p*.062+vec2(.324,.537)).rgb;
    vec3 fleck=texture(variation,p*.53).rgb;
    vec3 blot=texture(variation,p*.177+vec2(.751,.033)).rgb;
    vec3 marks=texture(distress,p/vec2(5.31,10.62)).rgb;
    vec2 warp=.133*(wide.rb-.5)+.027*(blot.rb-.5);
    vec2 clay=(p+warp)/3.69;
    vec2 bed=(p+warp*.31)/2.69;
    vec2 silt=p*.298+vec2(.076,.848);
    vec3 fines=texture(dust,silt).rgb*vec3(1.03,.94,.83);
    vec3 earth=texture(dirt,clay).rgb*vec3(.81,.64,.502);
    vec3 rock=texture(gravel,bed).rgb*vec3(.69,.68,.66);
    float patch=.64*wide.r+.24*blot.b+.12*fleck.g;
    float grit=.53*wide.b+.24*blot.r+.17*fleck.r+.37*rock.r;
    // Gravel delivered at the gate and tracked up the middle. Islands of
    // baked clay remain between the rows and next to the walls.
    float drive=1.-smoothstep(.64,2.48,abs(p.x+.28*sin(p.y*.69))+.95*(patch-.5));
    float stony=smoothstep(.401,.632,grit+.12*drive-.08*(patch-.5));
    float dusting=smoothstep(.427,.622,patch+.048*drive);
    vec3 color=mix(earth,fines,dusting);
    color=mix(color,rock,stony);
    vec3 relief=mix(texture(soil_normal,clay).xyz,texture(packed_normal,silt).xyz,dusting);
    relief=mix(relief,texture(stones,bed).xyz,stony);
    float lateral=.395*sin(p.y*.482+.86)+.165+.015*(blot.b-.5);
    vec2 path=tracks(p,.805,lateral);
    vec2 bend=vec2(p.x+.078*p.y-.031*(p.y-2.9)*(p.y-2.9),p.y);
    vec2 rut=path*(.89-.27*blot.r)+.48*tracks(bend,.877,.54)*(1.-smoothstep(4.38,6.42,abs(p.y)));
    // Align the shorter tracks and leaked oil to the actual parked car.
    int slot=(p.x>0.?3:0)+(p.y>2.16?0:p.y< -2.16?2:1);
    vec4 parked=bays[slot];
    vec2 d=p-parked.xy;
    vec2 car=vec2(dot(d,vec2(parked.z,-parked.w)),dot(d,parked.wz));
    float approach=smoothstep(1.11,2.49,abs(p.x))*(1.-smoothstep(3.48,4.98,car.y));
    rut+=.52*tracks(car,.768,.04*sin(car.y*1.65))*approach;
    rut*=clamp((.96+1.64*(blot.b-.5)+.7*(fleck.r-.5))*(1.-smoothstep(5.,6.8,-p.y)),.0,1.45);
    float pressure=clamp(rut.x,0.,1.);
    color=mix(color,fines*.525,pressure*.55);
    color*=1.-.39*pressure+.21*rut.y;
    color*=clamp(.96+.97*(wide.r-.5)+.68*(blot.r-.5)+.38*(fleck.r-.5),.53,1.42);
    float reach=length(car*vec2(.913,1.14))+.87*(blot.r-.5)+.54*(fleck.r-.5)+.72*(rock.r-.17);
    float oil=(1.-smoothstep(.46,.695,reach))*.86+.83*marks.b;
    oil=clamp(oil,0.,.96);
    color=mix(color,color*vec3(.153,.139,.144),oil);
    color*=1.-.23*marks.r*(1.-stony);
    // Water first collects in tire channels and shallow depressions.
    float pool=0.;
    float moisture=0.;
    if(wet) {
        float depth=.711*wide.b+.182*blot.r+.094*fleck.g+.177*pressure+.043*rock.r;
        // A shallow dip across the approach holds a broad puddle. Gravel
        // and the raised edges of the ruts break up its shoreline.
        float basin=min(length((p-vec2(-.34,1.55))*vec2(.87,1.79)),
                        length((p-vec2(.61,1.72))*vec2(1.28,2.74)));
        float bank=.67*(blot.r-.5)+.47*(fleck.b-.5)+.35*(rock.r-.17)+.09*rut.y;
        pool=max(smoothstep(.586,.651,depth),1.-smoothstep(.775,.992,basin+bank));
        float sheltered=(1.-smoothstep(.73,1.29,abs(car.x)))*smoothstep(-1.18,-.38,car.y)*(1.-smoothstep(3.8,4.38,car.y));
        pool*=1.-.93*sheltered;
        moisture=.451+.478*pool;
        vec3 ray=mat3(INV_VIEW_MATRIX)*reflect(-VIEW,NORMAL);
        vec2 sky=vec2(atan(ray.x,ray.z)/TAU+.316,acos(clamp(ray.y,-1.,1.))/PI);
        vec2 ripples=drop(p*2.81,TIME*1.23)+drop(p*3.32+.51,TIME*1.51);
        ripples*=1.-smoothstep(3.,8.,length(VERTEX));
        vec3 reflection=min(textureLod(sky_map,sky+.012*(fleck.rb-.5)+.04*ripples,3.2).rgb,vec3(.69));
        relief.rg+=ripples*.59;
        float grazing=pow(1.-abs(dot(NORMAL,VIEW)),2.3);
        EMISSION=pool*(.067+.196*grazing)*(reflection+vec3(.034,.053,.082))*(dark?.36:.85);
        EMISSION+=pool*length(ripples)*vec3(.021,.034,.049);
        // Mirror the actual sign across the water plane, including when it
        // is off screen. Only gaps between the cars can see the tubing.
        if(pool>.001 && ray.z<-.13 && p.y>sign_center.z) {
            float distance_to_sign=(p.y-sign_center.z)/-ray.z;
            vec2 hit=vec2(p.x,0.)+ray.xy*distance_to_sign-sign_center.xy;
            vec2 disturbance=.019*(fleck.rb-.5)+.066*ripples+.011*(relief.rg-.5);
            hit+=distance_to_sign*disturbance*vec2(.82,1.96);
            vec2 uv=hit/vec2(8.,2.)+.5;
            vec3 field=textureLod(tube_light,uv,2.61).rgb;
            vec3 reflected=.57*smoothstep(vec3(.79),vec3(.97),field)+.23*field*field*field;
            reflected.r=max(reflected.r,reflected.b*contact_power);
            float clear=1.-smoothstep(1.19,2.16,abs(p.x));
            float strength=spill*pool*pool*clear*(.29+.71*grazing);
            // The lower red enamel panel is dimmer than the tubing.
            float backing=(1.-smoothstep(3.82,4.11,abs(hit.x)))*(1.-smoothstep(.251,.472,abs(hit.y+.54)));
            EMISSION+=strength*(reflected.r*vec3(1.45,.212,.048)+reflected.g*vec3(.045,.84,.722)
                                +backing*vec3(.145,.024,.009));
        }
    }
    ALBEDO=color*(1.-.62*moisture)*(1.-.535*pool);
    NORMAL_MAP=relief;
    NORMAL_MAP_DEPTH=(.54+.49*stony)*(1.-.34*pressure)*(1.-.897*pool);
    ROUGHNESS=mix(.91-.52*oil-.265*moisture,.156,pool);
    SPECULAR=.24+.19*oil+(dark?.028:.143)*pool;
}
