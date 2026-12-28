"""Model-specific fender sections, rocker panels and side mouldings.

All side pressings use the same panel boundaries as the moving doors.
Coordinates are in the car's closed position. Executed by automobiles.py.
"""

# Raise the visible sill between wheel openings to follow the reference
# profile. Leave the mechanical floor, running gear and door pivots fixed.
# Offsets are millimeters at the sill. Both ends die out under the arches.
SILL_LIFT={
    '210':51,'falcon':40,'mustang':14,'charger':56,'impala':46,
    'nova':44,'chevelle':63,'gto':54,'camaro':62,'runner':67,'dart':53,
    'merc':23,'old88':25,'starliner':35,'belair':28,'delivery':34,
    'rambler':40,'ranchero':57,'elcamino':60,'f85':46,'comet':62,
    'signet':54,'tempest':49,'custom':18,'buick':22,'biscayne':45,
    'catalina':60,'galaxie':55,'d330':53,'savoy':57,'riviera':67,
    'tbird':16,'avanti':47,'corvette':43,'cougar':59,'barracuda':59,
    'firebird':56,'amx':66,'javelin':58,'442':67,'fairlane':58,
    'gtx':62,'coronet':64,'torino':43,'gs':58,'gp':54,'cyclone':49
}

# Each opening is two cubic curves meeting at the crown. The entries are
# millimeters ahead of the axle, behind it and above the ground, followed by
# the leading and trailing curve. A long trailing edge is prominent on the
# Tri-Fives, the 1960s Fords and the Plymouths. Rims, tires and axle markers
# are unchanged. The photographic basis for these profiles is in QA/Realism.
ROUND=(.561,.998,.449)   # round upper corner, vertical lower return
OVAL=(.582,.923,.417)
SQUARE=(.801,.975,.052)
BROAD=(.664,.971,.219)
LEAN=(.611,.788,.362)
SWEPT=(.567,.603,.525)
LIP=(.793,.792,.165)
SKIRT=(.760,.992,.108)
# Pale engine-turned insert for the Impala Super Sport side molding.
PALETTE['TurnedSilver']=('c4c5bf',.30,.36)
WHEEL_OPENINGS={
    #             Front opening                  Rear opening
    '210':       ((405,638,756,BROAD,SWEPT), (449,486,460,SKIRT,SKIRT)),
    'falcon':    ((387,467,685,ROUND,LEAN),  (408,497,587,BROAD,LEAN)),
    'mustang':   ((380,405,696,ROUND,OVAL),  (383,397,691,ROUND,OVAL)),
    'charger':   ((401,468,743,BROAD,LEAN),  (431,473,650,OVAL,LEAN)),
    'impala':    ((431,526,736,BROAD,LEAN),  (416,506,515,OVAL,SWEPT)),
    'nova':      ((391,474,694,BROAD,LEAN),  (373,391,544,SQUARE,LIP)),
    'chevelle':  ((402,462,745,ROUND,OVAL), (414,453,656,OVAL,OVAL)),
    'gto':       ((412,491,714,ROUND,LEAN),  (424,461,651,OVAL,LEAN)),
    'camaro':    ((392,440,703,ROUND,OVAL),  (395,422,709,OVAL,OVAL)),
    'runner':    ((409,518,742,BROAD,SWEPT), (421,521,618,BROAD,SWEPT)),
    'dart':      ((396,513,707,OVAL,SWEPT),  (367,471,554,LIP,SWEPT)),
    'merc':      ((441,472,779,ROUND,OVAL),  (434,446,399,SKIRT,SKIRT)),
    'old88':     ((435,476,767,BROAD,LEAN),  (447,490,514,BROAD,LEAN)),
    'starliner': ((428,467,743,OVAL,LEAN),   (422,493,533,LEAN,SWEPT)),
    'belair':    ((414,588,755,BROAD,SWEPT), (434,568,562,BROAD,SWEPT)),
    'delivery':  ((414,562,751,BROAD,SWEPT), (431,539,629,OVAL,SWEPT)),
    'rambler':   ((387,456,699,BROAD,SWEPT), (413,529,626,OVAL,SWEPT)),
    'ranchero':  ((399,515,695,ROUND,LEAN),  (421,507,581,BROAD,LEAN)),
    'elcamino':  ((405,506,717,BROAD,SWEPT), (399,495,584,LIP,SWEPT)),
    'f85':       ((416,534,739,BROAD,SWEPT), (421,507,604,BROAD,SWEPT)),
    'comet':     ((390,494,715,BROAD,SWEPT), (406,515,592,BROAD,SWEPT)),
    'signet':    ((395,472,703,ROUND,LEAN),  (384,424,575,BROAD,OVAL)),
    'tempest':   ((410,458,749,OVAL,LEAN),   (423,478,656,OVAL,LEAN)),
    'custom':    ((428,546,746,BROAD,SWEPT), (425,497,532,OVAL,SWEPT)),
    'buick':     ((432,577,784,BROAD,SWEPT), (432,533,510,OVAL,SWEPT)),
    'biscayne':  ((419,535,740,BROAD,SWEPT), (354,392,541,SQUARE,LIP)),
    'catalina':  ((437,554,757,BROAD,SWEPT), (421,448,594,SQUARE,LIP)),
    'galaxie':   ((422,553,738,OVAL,SWEPT),  (413,549,551,LEAN,SWEPT)),
    'd330':      ((411,525,739,ROUND,SWEPT), (412,548,589,OVAL,SWEPT)),
    'savoy':     ((411,478,722,BROAD,LEAN),  (393,411,564,BROAD,OVAL)),
    'riviera':   ((412,551,729,BROAD,SWEPT), (417,491,630,BROAD,LEAN)),
    'tbird':     ((421,488,720,ROUND,LEAN),  (411,421,397,SKIRT,SKIRT)),
    'avanti':    ((411,469,727,ROUND,LEAN),  (418,455,691,OVAL,LEAN)),
    'corvette':  ((425,432,662,(.88,.97,.36),(.80,.86,.30)),  (390,408,643,(.80,.90,.32),(.88,.97,.36))),
    'cougar':    ((402,491,703,ROUND,LEAN),  (396,423,659,ROUND,OVAL)),
    'barracuda': ((391,486,698,BROAD,LEAN),  (398,416,646,BROAD,BROAD)),
    'firebird':  ((403,443,715,ROUND,OVAL),  (398,427,713,ROUND,OVAL)),
    'amx':       ((391,445,715,ROUND,OVAL),  (398,418,719,ROUND,OVAL)),
    'javelin':   ((403,459,718,OVAL,LEAN),   (417,447,716,OVAL,LEAN)),
    '442':       ((421,502,744,ROUND,LEAN),  (432,462,682,OVAL,LEAN)),
    'fairlane':  ((414,525,724,BROAD,SWEPT), (438,471,609,LIP,LEAN)),
    'gtx':       ((412,552,734,OVAL,SWEPT),  (434,540,557,BROAD,SWEPT)),
    'coronet':   ((403,521,735,BROAD,SWEPT), (408,463,560,LIP,LEAN)),
    'torino':    ((401,465,730,BROAD,LEAN),  (436,469,654,BROAD,LEAN)),
    'gs':        ((427,531,721,BROAD,SWEPT), (417,537,571,BROAD,SWEPT)),
    'gp':        ((435,516,751,BROAD,LEAN),  (421,476,690,ROUND,LEAN)),
    'cyclone':   ((410,501,725,BROAD,SWEPT), (427,514,641,OVAL,SWEPT)),
}
LIP_MOULDING={'210','belair','custom','nova','charger','gto','chevelle',
              'firebird','impala','cougar','camaro','fairlane','442','gs','catalina',
              'comet','riviera','galaxie','torino','cyclone','javelin','gp','amx'}
SPORTS={'avanti','corvette'}
SWELL={'camaro','firebird','mustang','cougar','corvette','chevelle','442','gto',
       'gs','charger','gp','amx','javelin','torino','cyclone','barracuda','avanti'}

def arch_limits(axle):
    ahead,behind,*_=WHEEL_OPENINGS[model][int(axle==Zr)]
    return axle-ahead*.001,axle+behind*.001

def arc(z):
    # Solve the cubic's horizontal coordinate. The control points keep both
    # halves monotone and tangent at the crown. A nearly vertical end can
    # still turn sharply without a polygonal step or a separate trim curve.
    axle=Zf if z<(Zf+Zr)*.5 else Zr
    ahead,behind,crown_mm,leading,trailing=WHEEL_OPENINGS[model][int(axle==Zr)]
    left=z<axle
    d=(-ahead if left else behind)*.001
    x=(z-axle)/d
    if x>=1:return rocker(z)
    k,j,q=leading if left else trailing
    a,b=0.,1.
    for _ in range(16):
        t=(a+b)*.5
        if t*(3*(1-t)*((1-t)*k+t*j)+t*t)<x:a=t
        else:b=t
    t=(a+b)*.5
    return lerp(crown_mm*.001,rocker(axle+d),t*t*(3*q*(1-t)+t))

def shoulder_y(z):
    if model in ('old88','merc'):return fifties_shoulder(z)
    # Long creases do not follow the contour of the wheel opening.
    t=(z-F)/L
    if model=='corvette':
        return .690+.049*exp(-((z-Zf)/.65)**2)+.042*exp(-((z-Zr)/.73)**2)-(.136 if t<.5 else .059)*(abs(t-.5)*2)**4
    if model in ('torino','cyclone'):
        return Belt-.133+.085*smooth((z-DB+.028)/.50)-.053*smooth((z-Zr)/1.27)
    if model=='charger':
        return top(z)-.084+.023*smooth((z-DB+.235)/.529)
    if model=='mustang':return .734-.033*smooth((z-.50)/.87)-.068*smooth((Zf-z)/.75)
    if model=='cougar':return top(z)-.144
    if model in ('gs','gto','chevelle','442'):
        return top(z)-.106-.035*exp(-((z+.68)/.67)**2)
    if model in ('camaro','firebird','amx','javelin','barracuda'):
        return top(z)-.071-.019*smooth((z-DA+.188)/.49)
    if model=='avanti':return top(z)-.102+.061*smooth((z-DB+.14)/.57)
    return top(z)-.147

def side_pressing(z,y,t):
    if model in ('old88','merc'):return fifties_pressing(z,y)
    if early or classic and model!='starliner':return 0.
    # The Corvette crease carries on around the tail.
    factor=smooth((z-hf)/.25)*(1 if model=='corvette' else smooth((Rr-.127-z)/.19))
    h=y-shoulder_y(z)
    # A change of curvature catches light on both the bright and dark sides.
    strength=.014 if model in SWELL else .009
    offset=strength*(exp(-(h/.035)**2)-.68*exp(-((h+.069)/.104)**2))
    if model=='corvette':
        offset+=.033*exp(-(h/.049)**2)-.061*smooth((-h-.018)/.266)
        offset+=.020*swell(z)*exp(-((h-.077)/.091)**2)
    if model=='avanti':
        offset+=.018*exp(-((h+.11)/.206)**2)-.021*t**2
    if model=='mustang':
        # Roll the upper crease into the slanted quarter-panel casting.
        base=.459+.008*clamp((z-DA)/(DB-DA))
        cut=.745+.105*clamp((y-base)/.252)
        band=smooth((z-Zf+.066)/.866)*smooth((cut+.014-z)/.059)
        # The upper fold is crisp with an undercut directly below it. The
        # floor of the cove then runs down to a tighter lower crease.
        offset=.012*exp(-(h/.019)**2)+.008*exp(-((y-base)/.015)**2)*band
        offset-=band*(.019*smooth((-h+.006)/.046)+.012*smooth((-h+.009)/.130))*smooth((y-base)/.036)
        offset+=.021*exp(-((y-.820)/.10)**2)*smooth((z-DB+.078)/.381)
    if model in ('cougar','camaro','firebird','charger'):
        band=smooth((z-Zf-.284)/.36)*smooth((DB+.37-z)/.216)
        offset-=band*.019*smooth((-h+.018)/.12)*smooth((y-.355)/.085)
    if model=='charger':
        # A pair of indentations in the doors, not applied chrome bars.
        u=(z-DA-.063)/.637
        if 0<u<1:
            for y0 in (.494,.638):
                v=(y-y0)/(.069-.041*u)
                offset-=.024*smooth(u*8)*smooth(1-u)*exp(-v*v)
    if model=='starliner':
        # A second, broad rear haunch dies into the front door.
        shoulder=.645+.128*smooth((z-DB+.169)/.958)-.069*smooth((z-Zr)/.984)
        offset+=.028*smooth((z-DB+.332)/.43)*exp(-((y-shoulder)/.062)**2)
    if model in ('nova','elcamino','dart','cougar','chevelle','gs','camaro','442','impala','firebird','coronet','gp'):
        # Lower character line. Stop the rolled crease short of the wheel lips.
        lower=.412 if model=='dart' else .548 if model in ('nova','impala') else .357
        lower+=(.043 if model in ('cougar','gs','camaro') else .014)*smooth((z-DA)/(DB-DA))
        # The lower fold turns up into the rear valance with the hem.
        if z>Zr:
            lower+=max(0,rocker(z)+.074-lower)*smooth((z-Zr)/.385)
        offset+=(.011*exp(-((y-lower)/.024)**2)-.006*exp(-((y-lower-.055)/.068)**2))
    if model in ('riviera','comet','falcon','galaxie','nova','impala','biscayne','d330','savoy'):
        offset-=.010*exp(-((h+.233)/.138)**2)
    return offset*factor

def outline_y(z,low):
    high=top(z)
    # Give the crease its own rows. Compress them as an arch approaches
    # the waist. Every section has the same topology and vertex order.
    mid=clamp(shoulder_y(z),low+.12*(high-low),high-.12*(high-low))
    lower=(0,.022,.055,.112,.175,.237,.310,.387,.454,.520,.60,.692,.779,.852,.904,.944,.978,1)
    upper=(.060,.151,.267,.396,.56,.728,.866,.944,1)
    if model=='mustang':
        lower=sorted(lower+(.924,.962,.989))
        upper=(.03,*upper)
    ys=[lerp(low,mid,t) for t in lower]+[lerp(mid,high,t) for t in upper]
    if model=='mustang' and DA<z<DB:
        ys=sorted(ys+[.451,.459,.470,.481,.508,.531,.652,.683,.698,.719])
    if model=='charger' and DA<z<DB:
        ys=sorted(ys+[.433,.475,.494,.513,.561,.588,.616,.638,.660,.691])
    return ys

def wheel_track(front):
    # Wheel centers in CarModel.cs. Early bodies narrow between the fenders.
    half=W*.5
    return {'210':.737 if front else .745,'mustang':.711,'falcon':.708,
        'ranchero':.708,'charger':.758,'f100':.762 if front else .757,
        'tbird':.746 if front else .688,'merc':half-(.181 if front else .238),
        'old88':half-(.181 if front else .238)}.get(model,half-(.174 if year<1965 else .158))

def tub_limit(front,z):
    # Section envelope at full lock on the front and with slicks in back.
    # Include the offset of the wider wheel, liner thickness and a running gap.
    if not front:return wheel_track(False)-.029-.144*T/.7
    return wheel_track(True)-.014-min(.232*T/.7,.132*T/.7+.435*abs(z-Zf))

def bright_arch(sign,axle):
    a,b=arch_limits(axle)
    a=max(a,DB+.007) if axle==Zr else a
    b=min(b,DA-.007) if axle==Zf else b
    zz=rolled_z(a,b)
    def loop(z,depth,inset):
        return sidepos(sign,z,arc(z)+depth,inset)
    if (model=='210' and axle==Zf) or model=='mustang':
        # Roll the painted edge perpendicular to the opening. A vertical
        # offset would collapse the lip along the leading edge of this arch.
        def fold(z):
            tilt=atan2(arc(min(b,z+.00025))-arc(max(a,z-.00025)),min(b,z+.00025)-max(a,z-.00025))
            return [sidepos(sign,z-u*sin(tilt),arc(z)+u*cos(tilt),depth)
                    for u,depth in ((0,.0001),(.004,.004),(.011,.0055),(.023,.002),(.031,-.0007))]
        grid('Paint',[fold(z) for z in zz],X*sign)
    else:
        grid('Paint',[[loop(z,.001,.001),loop(z,.009,.007),loop(z,.021,.005),loop(z,.041,-.002)] for z in zz],X*sign)
        show=model in LIP_MOULDING and not (axle==Zr and model in ('210','belair','custom'))
        if show:
            edge=[loop(z,.011,.008) for z in zz]
            pipe('Chrome',edge,.0068,7)
        else:
            pipe('Paint',[loop(z,.009,.006) for z in zz],.006,6)
    # Wheel wells rise over the rubber, even under the deeply skirted
    # quarters. Do not span the tire with a flat plane at the skirt height.
    # The engine-bay braces reach beyond the inner apron. The liner has
    # to cover them without passing through the inboard tyre sidewall.
    def inside_x(z):
        return min(hw*(.647 if model in ('210','charger') else .561),tub_limit(axle==Zf,z))
    def liner(z):
        inside=loop(z,.002,-.012)
        depth=abs(z-axle)
        y=T*.5+sqrt(max(0,(T*.5+.070)**2-depth**2))
        ceiling=max(y,inside.y-.012)
        width=apron_x(z,ceiling) if axle==Zf else inside_x(z)
        end=max(ceiling,.365*T/.7+.0381) if axle==Zr else ceiling
        reach=abs(inside.x)-.008
        # The Sting Ray leans in above its crease. Keep the liner under it.
        if model=='corvette':reach=min(reach,outer(z,min(ceiling,top(z)))-.024)
        return [inside,V((sign*reach,ceiling,z)),V((sign*width,end,z))]
    grid('Shadow',[liner(z) for z in zz],-Y)
    if axle==Zr:
        def return_wall(z):
            # Relieve the inner skirt above the axle, leaf clips and links.
            # Keep the rolled outer lip on the original wheel opening.
            p=liner(z)[2]
            d=abs(z-Zr)*2.8/B
            h=.358+.062*smooth((.142-d)/.061)
            y=min(p.y-.003,h*T/.7+.0381)
            return [p,V((sign*inside_x(z),y,z))]
        grid('Shadow',[return_wall(z) for z in zz],X*sign)

def door_floor(z):
    # Continuous sill is below the door, never across a hinged face.
    return rocker(z)+(.075 if classic else .066)

def lower_sill(s):
    with group('Sills'):
        zs=rng(DA-.0038,DB+.0038,42)
        def profile(z):
            low,high=rocker(z),door_floor(z)-.005
            inside=hw-.209
            a=sidepos(s,z,high)
            b=sidepos(s,z,low)
            return [V((s*inside,high-.005,z)),a-Y*.001,a.lerp(b,.49)+X*s*.006,b,V((s*inside,low,z))]
        grid('Paint',[profile(z) for z in zs],X*s)
        for z,d in ((zs[0],-1),(zs[-1],1)):plate('Paint',profile(z),Z*d)
        pipe('Seal',[sidepos(s,z,door_floor(z)-.002,-.008) for z in zs],.004,6)
        threshold=min(hw-(.178 if model=='corvette' else .164),min(outer(z,door_floor(z)-.011) for z in zs)-(.074 if model=='corvette' else .057))
        box('Nickel',(s*threshold,door_floor(DA)-.008,(DA+DB)/2),(.071,.008,DB-DA-.099),.003)
        for i in (-1,1):
            line("Iron",(s*(threshold+i*.022),door_floor(DA)-.007,DA+.071),(s*(threshold+i*.022),door_floor(DB)-.007,DB-.071),.0027,5)

def split_line(s,z0,z1,y,h=.014,metal='Chrome',depth=.007,pin=False,ends=False,inlay=None):
    # Use small rolled edges instead of bright, circular rods stuck to the door.
    # Split at the hinges and the shut line before sampling or doing any loft.
    door='DoorLeft' if s<0 else 'DoorRight'
    cuts=[(hf,DA-.005,'Fenders'),(DA+.005,DB-.005,door),(DB+.005,Rr-.127,'Fenders')]
    if model in ('tempest','f85'):
        end=Zr-.25
        cuts[-1]=(DB+.005,end-.006,'Fenders')
        cuts.append((end+.006,Rr-.127,'Fenders'))
    for lo,hi,where in cuts:
        a,b=max(lo,z0),min(hi,z1)
        if b<a+.004:continue
        with group(where):
            def section(z):
                mid=y(z)
                f=h(z) if callable(h) else h
                if ends:f*=.19+.81*smooth(min(z-z0,z1-z)/.146)
                if mid-f/2<arc(z)+.021:return None
                # Fold both rolled edges back into their own panel. Inset
                # them enough to follow a change of body curvature at the lip.
                return [sidepos(s,z,mid+k*f,d) for k,d in [
                    (-.50,-.002),(-.50,depth-.003),(-.40,depth+.001),
                    (-.14,depth+.003),(.32,depth+.002),(.50,depth-.003),(.50,-.002)]]
            run=[]
            def flush():
                if len(run)<2:return
                if inlay:
                    # A brushed or painted center band sits down between
                    # two bright lips, including at each separate end cap.
                    grid(metal,[r[:3] for r in run],X*s)
                    grid(metal,[r[4:] for r in run],X*s)
                    grid(inlay,[[r[2],r[3]-X*s*.002,r[4]] for r in run],X*s)
                else:grid(metal,run,X*s)
                if pin:pipe('Polish',[q[3]+X*s*.001 for q in run],.0024,5)
                for i,d in [(0,-1),(-1,1)]:plate(metal,run[i],Z*d)
            for z in rng(a,b,max(8,ceil((b-a)*36))):
                row=section(z)
                if row is None:
                    flush()
                    run=[]
                else:run.append(row)
            flush()

def rocker_chrome(s):
    if model in ('210','rambler','charger','d330','savoy','signet','dart','runner','delivery','biscayne','avanti','merc','old88'):return
    # Trim that runs between the arches is fixed below the opening.
    start=arch_limits(Zf)[1]+.016
    stop=arch_limits(Zr)[0]-.016
    if stop-start<.3:return
    with group("Sills"):
        zs=rng(start,stop,58)
        deep=model in ('mustang','corvette','442','gs','camaro','chevelle','gto','firebird','riviera','gp','javelin','cougar')
        width=.046 if deep else .022
        def point(z,t):return sidepos(s,z,rocker(z)+.034+width*.5*t,.006+.006*(1-t*t))
        mat='Nickel' if deep else 'Chrome'
        profiles=[]
        for z in zs:
            rail=[point(z,t) for t in (-1,-.76,-.19,.46,.78,1)]
            profiles.append([rail[0]-X*s*.011,*rail,rail[-1]-X*s*.011])
        grid(mat,profiles,X*s)
        for i,d in ((0,-1),(-1,1)):plate(mat,profiles[i],Z*d)
        for j in (-.78,.78):
            pipe('Chrome',[point(z,j) for z in zs],.0036,6)
        if deep:
            for t in ((-.48,-.15,.18,.51) if model=='corvette' else (0,)):
                pipe('Shadow',[point(z,t) for z in zs],.0027,5)

def rear_door(s):
    # Wagon rear doors are closed in play. Give the seam a return around the
    # wheel opening and keep the handle and trim behind the front door cut.
    z=Zr-.25
    with group('Fenders'):
        pts=[sidepos(s,z,y,.003) for y in rng(top(z),arc(z)+.024,17)]
        pipe('Shadow',pts,.0039,6)
        z0=arch_limits(Zr)[0]
        pts=[sidepos(s,d,door_floor(d),.001) for d in rng(DB+.004,z0,25)]
        pipe('Shadow',pts,.0035,5)
        q=sidepos(s,z-.145,top(z-.145)-(.121 if model=='f85' else .085),.007)
        for m in (-1,1):
            cyl('Nickel',q+Z*m*.059,X,.014,.019,14,.003)
        hose('Chrome',[q-Z*.058,q+X*s*.015-Z*.047,q+X*s*.015+Z*.048,q+Z*.06],.0095,8)

def side_livery(s):
    if model not in ('mustang','cougar','camaro','chevelle','charger','coronet','gtx','gto','firebird','cyclone','torino'):return
    side='Left' if s<0 else 'Right'
    if model=='torino':
        # The GT's C-stripe runs back along the upper crease, turns down
        # at the nose and dies out just ahead of the rear wheel.
        front=hf+.104
        rear=Rr-.235
        def high(z):return .819+.036*smooth((z-DB+.128)/.389)-.046*smooth((z-Zr)/1.094)
        def low(z):return .543-.013*smooth((z-Zf)/B)
        def band(a,b,mid,width,leaf=False):
            if a>=b:return
            with group("Stripe"+side+("Door" if leaf else "Body"),parent="Door"+side if leaf else None):
                def cut(z):
                    h=width*max(.039,smooth((b-z)/.248)) if b in (rear,stop) else width
                    return [sidepos(s,z,mid(z)+v*h,.0022) for v in (-.5,0,.5)]
                grid('Decal',[cut(z) for z in rng(a,b,max(8,ceil((b-a)*68)))],X*s)
        stop=arch_limits(Zr)[0]-.036
        for start,end,leaf in ((front,DA-.005,False),(DA+.005,DB-.005,True),(DB+.005,rear,False)):
            band(start,end,high,.032,leaf)
            band(max(start,arch_limits(Zf)[1]+.011),min(end,stop),low,.029,leaf)
        edge=arch_limits(Zf)[0]-.018
        band(front,edge,low,.029)
        with group('Stripe'+side+'Body'):
            def curve(t,sign,w):
                radius=.063+w
                h=high(front)-.063 if sign>0 else low(front)+.063
                return sidepos(s,front-radius*sin(t),h+sign*radius*cos(t),.0022)
            upper=[[curve(t,1,w) for w in (-.016,0,.016)] for t in rng(0,pi/2,18)]
            lower=[[curve(t,-1,w) for w in (-.0145,0,.0145)] for t in rng(pi/2,0,18)]
            bridge=[[sidepos(s,front-.063-w,y,.0022) for w in (-.015,0,.015)]
                    for y in rng(high(front)-.063,low(front)+.063,20)[1:-1]]
            grid('Decal',upper+bridge+lower,X*s)
        return
    # Each painted stripe must stop both at the door seams and at the arch.
    # Connecting the first and last visible samples would bridge the wheel.
    for a,b,on_door in ((arch_limits(Zf)[1]+.022,DA-.005,False),(DA+.005,DB-.005,True),(DB+.005,arch_limits(Zr)[0]-.022,False)):
        if b<=a+.004:continue
        with group("Stripe"+side+("Door" if on_door else "Body"),(0,0,0),parent=('Door'+side) if on_door else None):
            for dy,deep in [(.125,.032),(.154,.006)]:
                pts=[[sidepos(s,z,rocker(z)+dy+j,.0027) for j in (-deep/2,0,deep/2)] for z in rng(a,b,max(6,ceil((b-a)*59)))]
                grid('Decal',pts,X*s)


def sting_gills(s):
    # Three individual fluted outlets behind the front wheel. Each return
    # follows the undercut on the door, not the much wider shoulder above.
    for i in range(3):
        z=DA-.113-i*.110
        def vent(u,v,d=0):
            height=.492+v*.136
            at=z+.018*v+u*(.023-.0015*v)
            return sidepos(s,at,height,d)
        vs=rng(-1,1,17)
        def spread(v):return max(.018,1-v**14)**.38
        grid('Satin',[[vent(u*spread(v),v,.003) for u in rng(-1,1,5)] for v in vs],s*X)
        grid('Shadow',[[vent(u*spread(v),v,.004) for u in rng(-1,.23,5)] for v in vs],s*X)
        grid('Paint',[[vent(u*spread(v),v,.004) for u in rng(-1,.727,6)] for v in (.693,.82,.92,.98)],s*X)
        # A beveled front flange casts a narrow shadow inside each opening.
        section=[(-1.61,-.004),(-1.32,.002),(-1.08,.011),(-.92,.012),(-.71,.009),(-.60,.004)]
        grid('Paint',[[vent(a*spread(v),v,b*spread(v)) for a,b in section] for v in vs],s*X)
        grid('Paint',[[vent(a*spread(v),v,b) for a,b in [(1,.003),(1.1,.006),(1.21,.003),(1.42,-.002)]] for v in vs],s*X)
        for t in (-1,1):pipe('Iron',[vent(a,t*.965,.004) for a in rng(-.78,.78,6)],.0028,6)
    z=DA-.228
    # Crossed flags are on the front fender, just above the crease.
    crossed_flags(sidepos(s,z,shoulder_y(z)+.05,.008),V((s,.135,-.02)).normalized(),.748)


def outside_handle(s):
    station=DB-{'mustang':.111,'amx':.198,'javelin':.193,'impala':.130}.get(model,.161)
    y=top(station)-{'mustang':.050,'amx':.126,'javelin':.126,'impala':.067,
                    'falcon':.114,'ranchero':.113,'rambler':.134,'f85':.105,
                    'comet':.126,'galaxie':.061,'d330':.067,'catalina':.067,'biscayne':.069}.get(model,.084)
    def point(z,d=0,h=0):return sidepos(s,station+z,y+h,d)
    if model in ('amx','javelin'):
        # AMC's recessed paddle and lock share one flush bezel. Follow
        # the curvature of the crease across the door and return the lip.
        def bezel(w,h,d):
            return [point(z,d,v) for z,v in rect(w,h,.008,4)]
        edge=bezel(.157,.069,.006)
        grid('Chrome',[bezel(.159,.071,-.004),edge,bezel(.145,.059,.009)],X*s,loop=True)
        grid('Black',[[point(z,.007,h) for z in rng(-.073,.073,12)] for h in rng(-.030,.030,6)],X*s)
        grid('Polish',[[point(z,d,h) for h,d in [(-.015,.008),(-.014,.014),(.009,.014),
                        (.024,.011),(.027,.006)]] for z in rng(-.071,.035,12)],X*s)
        lock=point(.054,.009)
    else:
        # Mount the escutcheons individually on a curved door skin.
        length=.068 if classic else .059
        for end in (-1,1):
            p=point(length*end)
            r=.020 if end>0 else .014
            cyl("Seal",p,X,r+.002,.009,16,.002)
            cyl("Nickel",p+X*s*.006,X,r,.016,16,.003)
        a,b=point(-length,.009),point(length,.009)
        bow=.032 if classic else .026
        hose("Chrome",[a,a+X*s*.009+Z*.004,point(-.038,bow),point(.033,bow+.002),
                       b+X*s*.016-Z*.002,b],.010,10)
        cyl("Polish",b+X*s*.023,X,.012,.019,16,.003)
        lock=point(.052,.002,-{'impala':.113,'galaxie':.103,'d330':.102,'biscayne':.036,
                                  'falcon':.049,'ranchero':.049,'catalina':.041}.get(model,.055))
    cyl("Seal",lock-X*s*.003,X,.014,.011,18,.002)
    cyl("Polish",lock+X*s*.003,X,.012,.008,18,.002)
    box("Black",lock+X*s*.008,(.003,.013,.003))

def side_name(s,z,y):
    # Orient the script along the local tangent of the sheet metal. It is
    # attached to a fixed quarter or fender, clear of the door seam.
    angle=atan2(outer(z+.061,y)-outer(z-.061,y),.122)
    stand=max(outer(z+q,y)-tan(angle)*q for q in (-.078,0,.078))-outer(z,y)
    marker=node('SideName'+('Left' if s<0 else 'Right'),sidepos(s,z,y,stand+.006),'Fenders')
    marker.rotation_euler.z=s*angle

def side_shield(s,z,y):
    def p(x,h,d):return sidepos(s,z+x,y+h,d)
    for metal,scale,depth in [('Nickel',1.,.004),('Black',.86,.006),('Red',.65,.008)]:
        rim=[p(x*scale,h*scale,depth) for x,h in ((-.023,.03),(0,.034),(.023,.03),
                                                   (.022,.0),(.018,-.016),(0,-.037),(-.018,-.016),(-.022,.0))]
        plate(metal,rim,s*X)
        pipe('Chrome',rim,.0022,6,True)
    cyl('Nickel',p(0,0,.001),X,.016,.014,14)
    for d in (-1,1):
        line('Polish',p(d*.013,.018,.010),p(0,-.022,.010),.0023,6)

def side_flags(s,z,y):
    # Crossed enameled flags. The pins are set into the wing, never the tire.
    for d in (-1,1):
        def at(a,b,rise=.006):
            return sidepos(s,z+d*(.013+a+.41*b),y+b-.21*a,rise)
        line('Chrome',at(0,-.026),at(0,.031),.0028,6)
        cyl('Nickel',at(0,-.018,.001),X,.004,.015,10)
        for j in range(2):
            for k in range(3):
                mat=('Black' if (j+k)%2 else 'Ivory') if d<0 else 'Red'
                plate(mat,[at((k+i)*.012,(j+l)*.013) for i,l in ((0,0),(1,0),(1,1),(0,1))],s*X)
        pipe('Polish',[at(0,0),at(.036,0),at(.036,.026),at(0,.026)],.0017,5)

def side_hatch(s,z,y,w,h):
    edge=[sidepos(s,z+a,y+b,.002) for a,b in rect(w,h,.015,6)]
    pipe('Seal',edge,.0028,6,True)
    pipe('Paint',[sidepos(s,z+a,y+b,.002) for a,b in rect(w-.007,h-.007,.012,6)],.002,5,True)
    pipe('Chrome',[sidepos(s,z+w*.408,y+b,.003) for b in rng(-.025,.025,7)],.003,6)

def side_filler(s,z,y):
    # The cap follows the convex quarter and turns under the recess.
    def ring(r,d):
        return [sidepos(s,z+r*cos(t),y+r*sin(t),d) for t in rng(0,tau,28)[:-1]]
    grid('Nickel',[ring(.048,-.004),ring(.048,.006),ring(.044,.012),ring(.038,.013)],X*s,loop=True)
    grid('Black',[ring(.039,.012),ring(.037,.009),ring(.021,.009),ring(.001,.010)],X*s,loop=True)
    grid('Polish',[ring(.024,.009),ring(.023,.011),ring(.020,.011)],X*s,loop=True)
    cyl('Chrome',sidepos(s,z,y,.012),X,.008,.006,14)
    box('Shadow',sidepos(s,z,y,.016),(.001,.008,.002))

def quarter_gills(s):
    # The first Firebird carries two sets of three short vertical
    # indentations just ahead of the rear wheel, on the fixed quarter.
    for row in (0,1):
        for j in range(3):
            def p(u,v,d):
                z=DB+.102+j*.051+.014*v+.014*row+.012*u
                return sidepos(s,z,.460+.143*row+.051*v+.005*u,d)
            grid('Satin',[[p(-1,v,-.002),p(-.76,v,.005),p(.9,v,.007),
                           p(1,v,-.001)] for v in rng(-1,1,9)],X*s)
            grid('Chrome',[[p(-1,v,.004),p(-.73,v,.011),p(-.43,v,.009)]
                           for v in rng(-1,1,9)],X*s)
            for k in (-1,1):
                grid('Chrome',[[p(t,k,.008),p(t,k,-.001)] for t in rng(-1,1,6)],Y*k)

def side_identity(s):
    # Nominal endpoints are measured along the body, with the moving pieces
    # cut from the same master curves. An arch interrupts a line at its lip.
    nose,tail=hf+.057,Rr-.177
    after=arch_limits(Zf)[1]+.024
    before=arch_limits(Zr)[0]-.024
    midway=(after+DA)*.5
    def rising(a,b):
        return lambda z:lerp(a,b,(z-nose)/(tail-nose))
    def lower(z):return rocker(z)+.128
    if model=='impala':
        split_line(s,nose,tail,rising(.830,.752),.049,inlay='TurnedSilver')
        split_line(s,after,tail,rising(.584,.529),.010,'Nickel',.004,ends=True)
    elif model=='rambler':
        split_line(s,nose,tail,lambda z:.905-.040*smooth((z-Zf+.64)/1.07)+.016*smooth((z-DB)/.648),
                   .036,inlay='Black',ends=True)
    elif model=='f85':
        split_line(s,nose,tail,rising(.901,.859),.021,inlay='Black')
    elif model=='comet':
        split_line(s,nose,tail,rising(.844,.798),.017,pin=True)
        split_line(s,after,before,lower,.055,inlay='Nickel')
    elif model=='galaxie':
        split_line(s,nose,tail,rising(.834,.794),.017)
        split_line(s,after,tail,rising(.638,.575),.038,inlay='Nickel',ends=True)
    elif model=='biscayne':
        # The plain sedan only has a bright strip along the sill.
        split_line(s,after,before,lambda z:rocker(z)+.084,.015)
    elif model in ('catalina','d330'):
        level={'catalina':(.808,.73),'d330':(.833,.802)}[model]
        split_line(s,nose,tail,rising(*level),.018 if model!='d330' else .012,ends=True)
    elif model=='signet':
        split_line(s,after,before,rising(.505,.427),.009,'Nickel',.004,ends=True)
        split_line(s,after,before,lambda z:rocker(z)+.015,.011)
    elif model in ('tempest','elcamino'):
        split_line(s,after,before,lambda z:rocker(z)+.084,.015)
    elif model=='riviera':
        split_line(s,after,before,lambda z:rocker(z)+.124,.072,inlay='Satin')
    elif model=='barracuda':
        split_line(s,after,before,lower,.039,inlay='Red')
        split_line(s,after,before,lambda z:lower(z)+.036,.007,'Red',.003)
    elif model=='442':
        split_line(s,after,before,lambda z:rocker(z)+.111,.066,inlay='Nickel')
        for d in (-.012,0,.012):
            split_line(s,after+.014,before-.014,lambda z:rocker(z)+.111+d,.006,'Shadow',.010)
    elif model=='fairlane':
        split_line(s,after,before,lower,.052,'Black',.004)
        split_line(s,after,before,lambda z:lower(z)+.040,.008,'Black',.003)
    elif model in ('coronet','chevelle','gtx','cougar','javelin'):
        split_line(s,after,before,lambda z:rocker(z)+.079,.012 if model!='javelin' else .022)
    elif model=='starliner':
        split_line(s,DB+.043,tail,lambda z:.647+.128*smooth((z-DB+.169)/.958)-.069*smooth((z-Zr)/.984),
                   .011,'Nickel',.003,ends=True)

    with group('Fenders'):
        if model in ('impala','elcamino','biscayne','nova','chevelle','camaro'):
            if model in ('chevelle','biscayne'):side_flags(s,Zf-.548,.637)
            else:side_flags(s,midway,.429 if model=='nova' else .592)
        if model=='nova' and s<0:side_filler(s,Zr+.246,.753)
        if model=='barracuda' and s<0:side_filler(s,Zr+.131,.771)
        if model=='f85' and s<0:side_hatch(s,Zr+.184,.731,.249,.171)
        if model=='starliner':side_hatch(s,midway,.549,.116,.225)
        if model=='firebird':quarter_gills(s)
        if model=='cyclone' and s<0:side_hatch(s,Zr+.316,.749,.156,.129)
        if model in ('comet','riviera','gto','catalina','d330','signet'):
            side_shield(s,midway,.461 if model in ('comet','riviera','gto') else .608)
        # Nameplates are small and legible up close. Displacement is omitted
        # here because engine swaps are independent of the body trim.
        if model in ('impala','nova','chevelle','gto','comet','coronet','gtx','fairlane','dart','runner'):
            z=Rr-(.437 if model!='dart' else .551)
            side_name(s,z,{'impala':.649,'chevelle':.684,'comet':.758,'fairlane':.719,
                           'gtx':.705,'runner':.719,'coronet':.663,'dart':.749}.get(model,.670))
        if model=='camaro':side_name(s,midway,.686)
        if model in ('elcamino','catalina','biscayne'):side_name(s,Zf-.52,.788 if model=='catalina' else .705)
        if model in ('firebird','barracuda','javelin','cougar','savoy','signet','d330'):
            side_name(s,midway,.671)
        if model=='rambler':side_name(s,Zf+.236,.758)
        if model in ('tempest','f85','gs','gp','442','riviera','galaxie','torino','cyclone'):
            side_name(s,midway,.401 if model in ('gp','gs','442') else .533 if model!='galaxie' else .694)
        if model=='amx':side_name(s,DB+.181,.771)

