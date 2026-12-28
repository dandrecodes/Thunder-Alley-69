"""Factory hood stampings and hardware, loaded into automobiles.py.

u is a signed fraction of the hood half-width. t runs from the nose to the
cowl. The cover, skirt and reinforcement all use the same stamped surface.
Bolt-on pieces lie on that surface and move with their HoodDetails parent.
"""


# Center peak in mm, its half-width and the position of each outboard fold.
# The deeper stampings below replace these shallow crease profiles.
_HOOD_FOLDS = {
    'mustang': (3,.091,.79),
    'falcon': (5,.083,.16), 'ranchero': (5,.083,.16),
    'impala': (4,.082,.73), 'elcamino': (6,.116,.68),
    'rambler': (3,.081,.84), 'signet': (7,.083,.72),
    'comet': (5,.083,.85), 'f85': (8,.101,.84),
    'nova': (5,.073,.735), 'biscayne': (3,.13,.286),
    'galaxie': (4,.076,.84), 'buick': (8,.083,.746),
    'savoy': (7,.165,.84), 'd330': (5,.172,.81),
    'tempest': (6,.108,.752), 'catalina': (7,.191,.764),
    '442': (3,.116,.319), 'riviera': (8,.079,.66),
    'starliner': (8,.231,.684), 'gp': (14,.119,.318),
    'gto': (7,.102,.826), 'coronet': (6,.073,.774),
    'gtx': (6,.082,.758), 'firebird': (8,.072,.742),
    'fairlane': (6,.069,.752), 'cyclone': (3,.124,.791),
    'dart': (7,.126,.734), 'barracuda': (6,.107,.793),
}


def factory_hood_shape(u,z):
    """Height change in meters. Preserve the shut lines and hinge axis."""
    t = clamp((z-hf)/(hoodend-.005-hf))
    x = abs(u)
    blend = smooth(t/.103)*smooth((1-t)/.117)*smooth((1-x)/.12)
    if blend<=0:
        return 0
    if model=='charger':
        # The paired recesses end in nearly vertical cheeks at the nose.
        # Towards the glass the bottoms of both channels rise into the hood.
        q = (x-.542)/.337
        front_t = .302+.027*abs(q)**8
        wall = smooth((1-abs(q))/.154)*smooth((t-front_t)/.03)
        peak = .021*exp(-(x/.038)**2)*(1-smooth((t-.23)/.47))
        bank = .009*smooth((x-.176)/.118)*(1-smooth((x-.831)/.132))
        return blend*(peak+bank-.026*wall*(1-smooth((t-.389)/.393)))
    if model in ('amx','javelin'):
        # The AMX has two deep cutbacks. The SST uses a smaller stamping.
        k = 1 if model=='amx' else .39
        q = abs(x-.588)/.239
        ramp = smooth((t-.281-.084*(.6-x))/.11)*(1-smooth((t-.618)/.319))
        return blend*(.005*exp(-(x/.106)**2)+k*ramp*(.016-.023*smooth((1-q)/.287))*
                      smooth((x-.231)/.115)*(1-smooth((x-.823)/.119)))
    if model in ('cougar','torino'):
        # A flat, tapered center section leads into the grille divider.
        shoulder = lerp(.162,.26,t) if model=='cougar' else lerp(.217,.34,t)
        return blend*.014*(1-smooth((x-shoulder)/.076))
    if model=='gs':
        return blend*(.008*smooth((.65-x)/.093)+.006*exp(-((x-.629)/.057)**2))
    if model=='runner':
        return blend*(.009*(1-smooth((x-.624)/.117))+.006*exp(-(x/.074)**2))
    if model in ('camaro','chevelle'):
        fold = .444 if model=='camaro' else .394
        height = .021 if model=='camaro' else .015
        return blend*(.008*exp(-(x/.055)**2)+height*smooth((fold-x)/.091)*
                      smooth((t-.017)/.368)*(1-smooth((t-.87)/.12)))
    if model not in _HOOD_FOLDS:
        return 0
    peak,width,q = _HOOD_FOLDS[model]
    ridge = exp(-((x-q)/.061)**2)
    fold = 3.7*ridge
    if model in ('falcon','ranchero','biscayne'):
        fold = 7.5*smooth((q+.057-x)/.072)+1.8*ridge
    elif model=='gp':
        fold = 11*smooth((q+.041-x)/.101)
    elif model=='buick':
        fold = 10*smooth((q+.10-x)/.252)
    return blend*.001*(peak*exp(-(x/width)**2)+fold)


def _hood_point(x,t,lift=0):
    """Place an attachment on the pressed skin at lateral distance x."""
    z = lerp(hf,hoodend-.005,t)
    return hood_skin(x/(hoodwidth(z)-.004),z)+Y*lift


def _hood_frame(point,width,length,r=.008,mat='Chrome',edge=.004):
    """Inset a rounded trim ring into a curved panel. u spans -1 to 1."""
    outline = []
    corners = rect(width,length,r,5)
    for a,b in zip(corners,corners[1:]+corners[:1]):
        count = ceil(hypot(b[0]-a[0],b[1]-a[1])/.031)
        outline.extend((lerp(a[0],b[0],i/count),lerp(a[1],b[1],i/count)) for i in range(count))
    def step(d,h):
        return [point(2*x/width*(1-2*d/width),.5+z/length*(1-2*d/length),h)
                for x,z in outline]
    grid(mat,[step(-.001,-.006),step(0,.001),step(.001,.003),
              step(edge,.003),step(edge+.001,0),step(edge+.002,-.004)],Y,loop=True)


def _hood_pin(x,t):
    p = _hood_point(x,t,.005)
    lathe('Chrome',p,Y,[(-.012,.023),(-.001,.026),(.002,.026),(.004,.023)],24)
    cyl('Iron',p+Y*.008,Y,.006,.014,12)
    torus('Polish',p+V((.012,.014,0)),Y,.016,.0019,20,5)
    for s in (-1,1):
        screw('Nickel',p+V((0,.004,s*.019)),Y,.0024,.0017)


_HOOD_DIGITS = {
    '0': ('197988817010010819',), '3': ('0979888574347483817000',),
    '8': ('197988817010010819','0484'), '-': ('1474',)
}


def _hood_callout(point,word,size):
    """Keep displacement badges removable separately from the castings."""
    with group('HoodBadges',coachwork.pivots['Hood'],'HoodDetails'):
        for i,ch in enumerate(word):
            x = (i-(len(word)-1)*.5)*size*1.27
            for path in _HOOD_DIGITS.get(ch) or _LETTER_PATHS[ch]:
                path_pts = [point(x+(int(path[j])-4)*size*.109,
                                  (int(path[j+1])-4.5)*size/9,.0008)
                            for j in range(0,len(path),2)]
                pipe('Polish',path_pts,size*(.137 if model=='firebird' else .09),6)
                if model=='firebird':
                    s = copysign(1,path_pts[0].x)
                    pipe('Red',[p+V((s*.0027,.001,0)) for p in path_pts],size*.078,6)


def _hood_spear(end,sign=None):
    """Tapered hood spear with an optional round sight."""
    center = _hood_point(0,.075)
    pts = [_hood_point(0,t,.002) for t in rng(.017,end,23)]
    radii = [.0015+.008*max(0,sin(pi*t))**.53*(1-t)**.7 for t in rng(0,1,23)]
    pipe('Chrome',pts,radii,9)
    if not sign:
        return
    top_pt = center+Y*.047
    pipe('Chrome',[center-Y*.006,center+Y*.018,top_pt],[.013,.008,.005],9)
    if sign=='blade':
        p = _hood_point(0,min(.24,end),.004)
        for s in (-1,1):
            plate('Polish',[center+X*s*.009,top_pt,p],X*s)
        pipe('Chrome',[top_pt,p],.0028,6)
        return
    torus('Chrome',top_pt,Z,.028,.0038,26,7)
    if sign=='V':
        for s,m in [(-1,'Red'),(1,'Blue')]:
            points = [top_pt+V((x*s,y,-.002)) for x,y in ((0,-.024),(0,.014),(.022,.014))]
            plate(m,points,-Z)
            pipe('Chrome',points,.0023,6,True)
    else:
        cyl('Black',top_pt,Z,.026,.008,26)
        for path in _LETTER_PATHS[sign]:
            pipe('Chrome',[top_pt+V(((4-int(path[j]))*.0034,(int(path[j+1])-4.5)*.0034,-.004))
                           for j in range(0,len(path),2)],.0026,6)


def _hood_arrow():
    # Pontiac's arrowhead sits flat on the leading crown.
    for mat,w,t,h in [('Chrome',.031,.093,.004),('Red',.022,.080,.006)]:
        ring = [_hood_point(x,.004+q*t,h) for x,q in ((w,1),(0,.87),(-w,1),(0,0))]
        plate(mat,ring,Y)
        if mat=='Chrome':
            grid('Chrome',[ring,[p-Y*.010 for p in ring]],Y,loop=True)
        pipe(mat,ring,.0026,6,True)
    line('Chrome',_hood_point(0,.027),_hood_point(0,.079,.008),.0028)

def _hood_scoop(x,w,start,end,height):
    """A formed cover with a rolled leading edge and a recessed mouth."""
    gto = model=='gto'
    black = model=='cyclone'
    bird = model=='tbird'
    mat = 'Black' if black else 'Paint'
    def point(u,v,h=0):
        t = lerp(start,end,v)
        if gto:
            t += .032*abs(u)*(1-v)
        elif black:
            t -= .017*abs(u)**8*(1-v)
        else:
            t += .012*u*u*(1-v)
        shoulder = .672 if model=='firebird' else .793
        side = smooth((abs(u)-shoulder)/(1-shoulder))
        taper = 1-smooth((v-.234)/.766)
        if black:
            taper = 1-.393*v
        crown = 1-(.203 if gto else .231 if model=='firebird' else .077)*u*u
        lift = (1-side)*height*taper*crown-.004
        if bird:
            lift = height*sqrt(max(0,1-u**4))*(1-smooth(v))-.004
        if model in ('gtx','firebird'):
            lift += .004*(1-u*u)*(1-v)
        spread = .174 if gto else .068 if model=='firebird' else -.077
        if bird:
            spread = -.558
        width = w*.5*(1+spread*v)
        return _hood_point(x+u*width,t,lift+h)

    us = rng(-1,1,44 if gto else 32)
    vs = rng(0,1,23)
    grid(mat,[[point(u,v) for u in us] for v in vs],Y)
    if black:
        grid(mat,[[point(u,1) for u in us],[_hood_point(x+u*w*.4615,end,-.003)
                                           for u in us]],Z)
    rim = [point(u,0) for u in us]
    # Turn the skin into rounded, dark apertures. Preserve a painted
    # bridge over the GTO's pointed center and a rolled lower ledge.
    foot = [_hood_point(p.x,(p.z-hf)/(hoodend-.005-hf),-.003) for p in rim]
    bottom,top_row = [],[]
    for u,a,b in zip(us,foot,rim):
        r = clamp((.932-abs(u))/.184)
        if gto:
            r *= clamp((abs(u)-.026)/.132)
        opening = sqrt(1-(1-r)**2)
        lower = .143 if black or bird else .211
        upper = .911 if black or bird else .838
        bottom.append(a.lerp(b,lerp(.534,lower,opening)))
        top_row.append(a.lerp(b,lerp(.534,upper,opening)))
    grid(mat,[rim,top_row,[p+Z*.009 for p in top_row]],-Y-Z)
    grid(mat,[foot,bottom,[p+Z*.009 for p in bottom]],Y-Z)
    grid('Shadow',[[p+Z*.009 for p in row] for row in (bottom,top_row)],-Z)
    pipe('Chrome' if bird else mat,rim,.0033,6)
    if bird:
        # A divided, arched mouth with thin horizontal blades.
        for row in bottom,top_row:
            pipe('Polish',row,.0022,7)
        for level in (.24,.49,.74):
            pipe('Nickel',[a.lerp(b,level)+Z*.008 for a,b in zip(bottom,top_row)],.0014,6)
        line('Chrome',bottom[len(us)//2],top_row[len(us)//2],.0031,8)
    if model in ('firebird','gtx'):
        pipe('Chrome',[p+Z*.002 for p in top_row],.0018,6)
    if model=='firebird':
        s = copysign(1,x)
        length = (end-start)*(hoodend-.005-hf)
        def badge(a,b,d):
            u = s*(.834-b/.192)
            return point(u,.263-s*a/length)+V((d*s,.26*d,0))
        _hood_callout(badge,'400',.021)
    if model=='gs':
        for i in range(-25,26):
            u = i*.031
            q = point(u,0)
            a = _hood_point(q.x,(q.z-hf)/(hoodend-.005-hf),.002)
            line('Nickel',q+Z*.006,a+Z*.008,.0017,5)
        pipe('Polish',rim,.0044,6)


def _hood_camaro():
    # The 1967 SS uses two slightly bowed 19-fin inserts. Their long
    # edges are parallel to the hood's raised center section.
    for side in (-1,1):
        def pt(u,v,h=0):
            return _hood_point(side*.184+.064*u,lerp(.539,.914,v),.002+h)
        _hood_frame(pt,.128,.482,.008,'Polish')
        grid('Shadow',[[pt(x,t,.001) for x in rng(-1,1,6)] for t in rng(0,1,20)],Y)
        for u in rng(-.884,.884,18):
            d = .037 if abs(u)>.8 else .014
            pts = [pt(u,t,.0026) for t in rng(d,1-d,18)]
            grid('Iron',[[p-X*.0015-Y*.003,p+X*.0015-Y*.003,p+X*.0012+Y*.002,
                          p-X*.0012+Y*.002] for p in pts],Y,loop=True)
            pipe('Nickel',[p+Y*.0018 for p in pts],.00084,4)


def _hood_chevelle():
    # The '66 inserts open sideways. The outer edge of each painted cover
    # rests on a slotted casting with four individual bright frames.
    for side in (-1,1):
        def pt(u,v,h=0):
            x = side*(.202+.086*u)
            t = lerp(.488,.906,v)+.018*u*u*(1-v)
            rise = .029*(1-(1-smooth((u+1)/1.46))**1.6)*(1-.091*v)
            rise *= 1-smooth((u-.646)/.354)
            return _hood_point(x,t,rise-.003+h)
        us = rng(-1,1,22)
        grid('Paint',[[pt(u,v) for u in us] for v in rng(0,1,21)],Y)
        for j in (0,1):
            edge = [pt(u,j) for u in us]
            base = [_hood_point(p.x,(p.z-hf)/(hoodend-.005-hf),-.006) for p in edge]
            grid('Paint',[edge,base],Z*(2*j-1))
        def wall(v,h,d=0):
            a = pt(.627,v)
            b = pt(1,v)
            return b.lerp(a,h)+X*side*(.005+d)
        grid('Black',[[wall(v,h) for v in rng(0,1,24)] for h in (0,.99)],X*side)
        for i in range(4):
            v0 = i*.25+.009
            outline = [wall(v0+.232*v,h,.001) for v,h in
                       ((0,.1),(.99,.1),(1,.784),(.012,.784))]
            pipe('Polish',outline,.0023,6,True)
            for v in rng(v0+.018,v0+.21,9):
                line('Nickel',wall(v,.118,.002),wall(v,.797,.002),.0017,5)
        pipe('Chrome',[wall(t,.919) for t in rng(0,1,19)],.0028,6)
    _hood_spear(.205)


def _hood_cyclone():
    for s in (-1,1):
        def stripe(u,t):
            return _hood_point(s*lerp(.012,.212,u),lerp(.0,.587,t),.0016)
        grid('Black',[[stripe(u,t) for u in rng(0,1,9)] for t in rng(0,1,30)],Y)
        grid('Black',[[hood_roll(s*lerp(.012,.212,u)/(hoodwidth(hf)-.004),t)+Y*.0016
                       for u in rng(0,1,9)] for t in rng(0,.39,6)],Y-Z)
        _hood_pin(s*.417,.171)
    _hood_scoop(0,.462,.369,.807,.073)


def _hood_gs():
    # The transverse vent sits by the cowl, where the bright strips meet.
    for s in (-1,1):
        edge = [hood_roll(.63*s,t)+V((0,.001,-.001))
                for t in rng(.739,0,14)]
        edge += [hood_skin(.63*s,lerp(hf,hoodend-.005,t))+Y*.001
                 for t in rng(0,.841,41)[1:]]
        pipe('Polish',edge,.0045,6)
    _hood_scoop(0,2*.63*(hoodwidth(lerp(hf,hoodend,.84))-.004),.808,.965,.048)


def _hood_coronet():
    # The R/T uses one low insert across the center with four transverse
    # painted steps, each with a narrow stainless leading edge.
    for k in range(4):
        rows = []
        for v,d in [(0,-.003),(.011,.006),(.068,.020),(.075,.016),(.084,-.004)]:
            t = .578+.078*k+v
            rows.append([_hood_point(x*.211,t,d*max(0,1-abs(x)**6)-.005*abs(x)**10)
                         for x in rng(-1,1,32)])
        grid('Paint',rows,Y-Z)
        pipe('Chrome',rows[2],.0035,6)
    for s in (-1,1):
        pipe('Chrome',[_hood_point(s*.209,t,.001) for t in rng(.583,.891,18)],.004,6)

def _hood_side_inserts():
    # Both cars have a dark nameplate on the outboard wall. The Dart
    # carries it on a narrow die casting. On the Plymouth the painted
    # hood turns up and forms the entire inner ramp.
    dart = model=='dart'
    x,rise,start,end = (.468,.029,.243,.832) if dart else (.481,.037,.298,.868)
    length = (end-start)*(hoodend-.005-hf)
    for s in (-1,1):
        def wall(v,h,d=0):
            roll = smooth(v/.14)*smooth((1-v)/.125)
            y = rise*h*roll-.004
            return _hood_point(s*(x-.013*h+d),lerp(start,end,v),y)
        vs = rng(0,1,39)
        grid('Black',[[wall(v,h) for v in vs] for h in (0,.97)],s*X+Y)
        pipe('Polish' if dart else 'Paint',[wall(v,1) for v in vs],.0046,7)
        if dart:
            pipe('Chrome',[wall(v,.157,.003) for v in vs],.0032,6)
        def ramp(v,q):
            p = wall(v,1)
            width = .055 if dart else .186
            e = _hood_point(s*(x-width),lerp(start,end,v),-.004)
            return e.lerp(p,1-(1-q)**2)+Y*.002*sin(pi*q)
        grid('Polish' if dart else 'Paint',[[ramp(v,q) for q in rng(0,1,9)] for v in vs],Y)
        if dart:
            for i in range(4):
                grid('Iron',[[ramp(v,q)+Y*.0014 for q in (.185+i*.174,.26+i*.174)]
                             for v in rng(.338,.873,22)],Y)
        def badge(a,b,d):
            t = (.251 if dart else .457)-s*a/length
            return wall(t,.614+b/rise,d)
        _hood_callout(badge,'340' if dart else '383',.015 if dart else .019)


def _hood_barracuda():
    for s in (-1,1):
        def point(u,v,h=0):
            taper = max(0,1-v*5)**2
            x = s*(.185+.042*u)
            return _hood_point(x,lerp(.376,.849,v)+.022*u*taper,.024+h)
        # A stamped ridge runs forward of the chromed medallion.
        rows = []
        for v in rng(0,1,36):
            lift = .028*smooth(v/.267)*(1-smooth((v-.88)/.12))
            rows.append([_hood_point(s*(.185+u*.112),lerp(.118,.929,v),
                                     lift*max(0,1-u*u)**2-.004) for u in rng(-1,1,21)])
        grid('Paint',rows,Y)
        _hood_frame(point,.084,.605,.012)
        for u in (-1,1):
            path = [point(u,v) for v in rng(0,1,18)]
            grid('Nickel',[path,[p-Y*.017 for p in path]],X*s*u)
        grid('Polish',[[point(u,v,.004) for u in rng(-1,1,8)] for v in rng(0,1,26)],Y)
        grid('Iron',[[point(u,v,.005) for u in (-.467,.467)]
                     for v in rng(.246,.729,12)],Y)
        for t in (.122,.842):
            screw('Nickel',point(0,t,.004),Y,.007,.003)
        length = .473*(hoodend-.005-hf)
        def badge(a,b,d):
            return point(-s*b/.042,.491-s*a/length,.005+d)
        _hood_callout(badge,'340-S',.021)


def _hood_fairlane():
    for s in (-1,1):
        # The long ribs come to a point at the front. Their painted spines
        # are offset toward the inner ends of the polished side castings.
        def section(t,q):
            reach = .061*smooth(t/.179)*(1-.27*smooth((t-.75)/.25))
            h = .023*smooth(t/.165)*(1-smooth((t-.797)/.203))
            x = s*(.358+q*reach+.024*t)
            return _hood_point(x,lerp(.283,.907,t),h*(1-q**4)-.0035)
        grid('Paint',[[section(t,q) for q in rng(-1,1,16)] for t in rng(.01,1,28)],Y)
        grid('Black',[[section(t,q)+X*s*.0023 for q in (.69,.89)]
                      for t in rng(.152,.834,21)],X*s+Y)
        for q in (.686,.91):
            pipe('Polish',[section(t,q)+X*s*.001 for t in rng(.132,.842,22)],.0026,5)



def avanti_clearance(u,z):
    """Carry the existing raised driver's side over the air cleaner center."""
    x = abs(u*(hoodwidth(z)-.004))
    dz = z-Zf
    # Leave the front header and both shut lines in their original locations.
    return .022*exp(-((dz+.064)/.349)**4)*(1-smooth((x-.104)/.302))*smooth((z-hood_start())/.112)


def _inner_hood(p):
    # Both fiberglass hoods have a shallow liner under the center with
    # the full 21 mm bonded flange at the perimeter and hinge.
    depth = .021
    if model=='corvette':
        # Keep full depth around the spear. Thin the return only where the
        # radiator's top tank passes just inside the leading shut line.
        front = p.z-hood_start()
        depth -= .015*smooth(front/.027)*(1-smooth((front-.040)/.030))*smooth((.5-abs(p.x))/.132)
    elif model=='avanti':
        blend = (smooth((p.z-hood_start())/.042)*smooth((hoodend-.005-p.z)/.094)*
                 smooth((.548-abs(p.x))/.151))
        center = smooth((.159-abs(p.x))/.081)*smooth((.17-abs(p.z-Zf))/.102)
        depth -= blend*(.010+.003*center)
    return p-Y*depth


def _induction_space():
    """Same fixed V8 datum as CarModel. Neither hood option moves the mill."""
    scale = min(.985, hw/.863, (top(hoodend)-.018)/1.02)
    z = max(Zf, F+.795*scale)
    # mill.py: the two studs rise 207 mm above the raised dual quad bases.
    # Allow for the idle motion and for the edge moving as the hood opens.
    crown = (.799+.127+.207)*scale+.024
    fore = .211*scale+.020
    return z, crown, z-fore, z+fore


def _hood_braces(front, rear, gap=0):
    """Pressed channels hug the liner and pass outside the distributor."""
    first = hood_start()+(.239 if model=='avanti' else .085)
    last = hood_start()+.004+.92*(hoodend-hood_start())
    center = (front+rear)*.5
    # The sides of the shallow channel turn up to meet the bonding flange.
    section = [(-.021,.002),(-.016,-.002),(-.013,-.009),(-.009,-.012),
               (.009,-.012),(.013,-.009),(.016,-.002),(.021,.002)]
    for sign in (-1,1):
        for direction in (-1,1):
            rows = []
            for t in rng(0,1,34):
                z = lerp(first,last,.5+direction*(t-.5))
                width = hoodwidth(z)-.004
                offset = max(.185,gap*width+.043)
                if model in ('avanti','corvette','rambler'):
                    offset = .253
                fore = .475 if model=='rambler' else .408
                clearance = smooth((z-center+fore)/.146)*smooth((center+.431-z)/.096)
                x = max(lerp(.024,.81*width,t),offset*clearance)
                rows.append([_inner_hood(hood_skin((sign*x+d)/width,z))+Y*h
                             for d,h in section])
            grid('Iron',rows,-Y)
            plate('Iron',rows[0],-Z*direction)
            plate('Iron',rows[-1],Z*direction)


def _blower_panel(xs,zs,center,front,rear):
    """A continuous pressing with a cutout edged by a 21 mm return."""
    q = .171/(hoodwidth(center)-.004)
    xs = sorted([u for u in xs if abs(abs(u)-q)>.012]+[-q,q])
    zs = sorted([z for z in zs if min(abs(z-front),abs(z-rear))>.009]+[front,rear])
    a,b = xs.index(-q),xs.index(q)
    c,d = zs.index(front),zs.index(rear)
    points,faces,indices = [],[],{}
    for j,z in enumerate(zs):
        for i,u in enumerate(xs):
            if a<i<b and c<j<d:
                continue
            indices[i,j] = len(points)
            points.append(hood_skin(u,z))
            if i and j and not (a<i<=b and c<j<=d):
                faces.append((indices[i-1,j-1],indices[i-1,j],indices[i,j],indices[i,j-1]))
    coachwork.primitive('Paint',points,faces)
    coachwork.primitive('Black',[_inner_hood(p) for p in points],[f[::-1] for f in faces])
    rim = ([(i,c) for i in range(a,b)]+[(b,j) for j in range(c,d)]+
           [(i,d) for i in range(b,a,-1)]+[(a,j) for j in range(d,c,-1)])
    border = [points[indices[i,j]] for i,j in rim]
    grid('Black',[[_inner_hood(p) for p in border],border],loop=True)
    _hood_braces(front,rear,q)


def _blower_cowl(center,crown,front,rear):
    """A shallow power blister covers the stack without a forward intake."""
    def surface(u,t):
        x = .213*u*(1-.056*cos(pi*t))
        z = lerp(front-.105, rear+.084, t)
        seat = hood_skin(x/(hoodwidth(z)-.004),z)-Y*.004
        width = sin(pi*.5*clamp((1-abs(u))/.387))**.74
        length = sin(pi*.5*clamp(min(t/.241,(1-t)/.186)))**.81
        high = max(crown,hood_skin(0,center).y+.037)+.011*t-.009*u*u
        return V((x,lerp(seat.y,high,width*length),z))
    ts = [0,.003,.01,.02,*rng(.036,.964,28),.98,.99,.997,1]
    us = [-1,-.995,-.98,*rng(-.956,.956,26),.98,.995,1]
    skin = [[surface(u,t) for u in us] for t in ts]
    grid('Paint',skin,Y)
    grid('Black',[[p-Y*.004 for p in row] for row in skin],-Y)


def hood_panels(xs,zs):
    """Keep the common rim and pivot. Swap only the panel and its braces."""
    center,crown,front,rear = _induction_space()
    pivot = coachwork.pivots['Hood']
    with group('HoodSkin',pivot,'Hood'):
        skin = [[hood_skin(u,z) for u in xs] for z in zs]
        grid('Paint',skin,Y)
        # The raised Corvette spear and the inset Charger channels need
        # matching inner contours around the scoop's mounting flange.
        if model not in ('corvette','charger','avanti'):
            skin = [row[::3] for row in skin[::2]]
        grid('Black',[[_inner_hood(p) for p in row] for row in skin],-Y)
        _hood_braces(front,rear)
    with group('BlowerHood',pivot,'Hood'):
        _blower_panel(xs,zs,center,front,rear)
    with group('BlowerCowl',pivot,'Hood'):
        _blower_cowl(center,crown,front,rear)

def aftermarket_scoop():
    """Fit the removable intake over the hood without cutting the underside.

    Keep the original throat, three blades and center 610 mm aft of hf.
    The perimeter follows the local metal, including the Corvette valleys
    and the offset rise on the Avanti. The rear edge rolls into the hood.
    """
    center = hood_skin(0,hf+.61)
    _,crown,_,cutout_end = _induction_space()
    end = max(.285,cutout_end-center.z+.102)
    leading = max(center.y+.124,crown+.009)
    trailing = max(center.y+.064,crown)
    def seat(x,dz):
        z = center.z+dz
        return hood_skin(x/(hoodwidth(z)-.004),z)-Y*(.003 if model in ('corvette','avanti') else .006)

    def stations(x):
        front = seat(x,-.247)
        fall = min(.072,max(0,center.y-front.y-.018)*.81)
        for t in rng(0,1,27):
            foot = seat(x,lerp(-.247,end,t)+fall*(1-t)**5)
            dz = lerp(-.258,end,t)
            a = min(1,abs(x)/.219)
            slope = .009*a*a+.042*(1-sqrt(1-a**9))
            turn = smooth((dz-end+.094)/.094)
            dx = x*(1-.138*smooth(t/.38)*(1-turn))
            edge = max(lerp(leading,trailing,t)-slope,foot.y+.027)
            yield foot,V((dx,lerp(edge,foot.y,turn),center.z+dz))

    # More stations at the shoulders round both ends of the opening.
    xs = rng(-.166,.166,22)
    ts = [.171,.177,.183,.188,.192,.195,.1965,.197,.201,.205,.210,.214,.217,.2186,.219]
    xs = [-x for x in reversed(ts)]+xs+ts
    sections = [list(stations(x)) for x in xs]
    roof = [[top for foot,top in row] for row in sections]
    grid('Paint',roof,Y)
    # Recess the liner slightly at the shoulder. The painted wall curves
    # inboard here and would otherwise expose the black edge at a low angle.
    grid('Black',[[V((p.x*.969,p.y-.003,p.z)) for p in row] for row in roof],-Y)
    outline = []
    for x,row in zip(xs,sections):
        foot,roof = row[0]
        r = clamp((abs(x)-.171)/.026)
        half = .032*sqrt(1-r*r)
        low = center+V((x,.060-half,-.277))
        high = center+V((x,.060+half,-.277))
        outline.append((foot,low,high,roof))
    def join(a,b,d):
        return a.lerp(b,.5)-Z*d
    for s,i in ((-1,0),(1,-1)):
        # Turn the return into the side wall, using the same five rim
        # points on the outside edge so the lip closes at both ends.
        foot,lo,hi,roof = outline[i]
        side = [[foot,join(foot,lo,.006),lo,join(roof,hi,.007),roof]]
        for j,(a,b) in enumerate(sections[i][1:-1],1):
            crown = .003*sin(pi*j/(len(sections[i])-1))**.5
            side.append([a.lerp(b,t)+s*X*crown*sin(t*pi) for t in rng(0,1,4)])
        grid('Paint',side,X*s)
        plate('Paint',side[-1]+[sections[i][-1][0]],X*s)
    grid('Paint',[[foot,join(foot,lo,.006),lo] for foot,lo,hi,roof in outline],-Y-Z)
    grid('Paint',[[roof,join(roof,hi,.007),hi] for foot,lo,hi,roof in outline],Y-Z)
    throat = [(lo,hi) for foot,lo,hi,roof in outline if abs(lo.x)<.1971]
    grid('Paint',[[lo,lo+Z*.017] for lo,hi in throat],Y)
    grid('Paint',[[hi,hi+Z*.017] for lo,hi in throat],-Y)
    grid('Shadow',[[lo+Z*.017,hi+Z*.017] for lo,hi in throat],-Z)
    # Seat all three blades in the dark screen behind the leading lip.
    for j in (-1,0,1):
        p = center+V((0,.060+j*.014,-.280))
        box('Nickel',p,(.37,.004,.008),.0018)
        for s in (-1,1):
            box('Iron',p+V((s*.173,0,.012)),(.006,.004,.023),.0014)


def factory_hood():
    """Build removable hardware inside HoodDetails."""
    if model in ('merc','old88','210'):
        zs = rng(hood_start(),hoodend-.005,34)
        # On the 210, the bright molding extends aft from the eagle's tail.
        trim = [z for z in zs[:27] if model!='210' or z>=hf+.381]
        pipe('Polish',[hood_skin(0,z)+Y*.002 for z in trim],.0065,7)
    elif model=='tbird':
        _hood_scoop(0,.282,.902/(hoodend-.005-hf),.978,.061)
    elif model=='camaro':
        _hood_camaro()
    elif model=='chevelle':
        _hood_chevelle()
    elif model=='coronet':
        _hood_coronet()
    elif model=='gto':
        _hood_scoop(0,.335,.404,.915,.059)
        _hood_arrow()
    elif model in ('firebird','gtx'):
        for s in (-1,1):
            if model=='firebird':
                _hood_scoop(.256*s,.207,.399,.842,.049)
            else:
                _hood_scoop(.404*s,.188,.331,.817,.039)
        if model=='gtx':
            _hood_spear(.148,'blade')
    elif model=='gs':
        _hood_gs()
    elif model=='cyclone':
        _hood_cyclone()
    elif model in ('dart','runner'):
        _hood_side_inserts()
    elif model=='barracuda':
        _hood_barracuda()
    elif model=='fairlane':
        _hood_fairlane()
    elif model=='rambler':
        _hood_spear(.414,'R')
    elif model=='riviera':
        _hood_spear(.91,'R')
    elif model in ('falcon','ranchero','signet'):
        _hood_spear(.184,'V' if model=='signet' else 'F')
    elif model=='savoy':
        _hood_spear(.334,'blade')
    elif model in ('impala','f85'):
        _hood_spear(.933)
    elif model=='buick':
        _hood_spear(.336)

