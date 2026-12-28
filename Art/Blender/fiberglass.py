"""Hand-shaped front clips for the Sting Ray and Avanti, plus the C2 tail.

The panel between the lamps and the hood is fixed on both cars. The edges
of this pressing meet the road-side fenders at hf. The engine still uses
the original cowl, radiator and hinge datums.
"""

def hood_start():
    if model=='corvette':return F+.418
    if model=='avanti':return F+.307
    return hf

def crossed_flags(center,n,size=1):
    u,v,n=basis(n)
    r=.048*size
    def pt(a,b,d=0):
        return center+(u*a+v*b)*r+n*d
    cyl('Polish',center,n,r,.006,36,.002)
    cyl('Black',center+n*.003,n,r*.89,.004,32)
    torus('Chrome',center+n*.007,n,r*.85,r*.047,32,6)
    for s in (-1,1):
        line('Polish',pt(-.39*s,-.66,.009),pt(.44*s,.71,.009),r*.043,6)
        def pos(x,y):
            return pt(s*(.098+x*.56+.289*y),.14+y*.44-x*.32,.009)
        for i in range(3):
            for j in range(3):
                metal='Red' if s==1 else 'Ivory' if (i+j)%2 else 'Black'
                plate(metal,[pos((i+a)/3,(j+b)/3) for a,b in [(0,0),(1,0),(1,1),(0,1)]],n)

def bumper_ribbon(pts,height,depth,front=True,taper=1.):
    # Oval blade with a folded lip and a narrow reflection on its upper edge.
    path=spline(pts,6)
    zsign=-1 if front else 1
    rows=[]
    for i,p in enumerate(path):
        axis=(path[min(i+1,len(path)-1)]-path[max(0,i-1)]).normalized()
        out=axis.cross(Y).normalized()
        if out.z*zsign<0:out=-out
        v=Y-axis*axis.dot(Y)
        v.normalize()
        k=lerp(1,taper,smooth((i/(len(path)-1)-.45)/.55))
        rows.append([p+out*(d*depth*k)+v*(h*height*k) for d,h in [
            (-.94,-.53),(-.61,-.86),(.55,-.98),(.91,-.77),(1,-.38),
            (1,.51),(.93,.84),(.65,.99),(-.48,1),(-.89,.71),(-1,.21)]])
    grid('Chrome',rows,loop=True)
    for i,j in [(0,1),(-1,-2)]:plate('Chrome',rows[i],path[i]-path[j])
    pipe('Nickel',[row[1] for row in rows],.0037,6)

def sports_nose():
    # Both bodies have a fixed panel between the front face and hood.
    with group('Nose'):
        zs=rng(hf,hood_start()-.005,18)
        grid('Paint',[[hood_skin(x,z) for x in rng(-1,1,36)] for z in zs],Y)
        edge=[hood_skin(u,zs[-1]) for u in rng(-1,1,36)]
        grid('Paint',[[p,p-Y*.039,p-Y*.032+Z*.046] for p in edge],Z)
        pipe('Seal',[p+Z*.002-Y*.002 for p in edge],.0035,6)
        for s in (-1,1):
            grid('Paint',[[corner(s,z,1),hood_skin(s,z)] for z in zs],Y)
        if model=='corvette':sting_front()
        else:avanti_front()


def sting_front():
    h=top(hf)
    split=(hoodwidth(hf)-.004)/outer(hf,h)
    xs=sorted({*rng(-1,1,72),*rng(-split,split,36),-(split+.0001),split+.0001})

    def rail(u):
        x=abs(u)
        return V((u*.841,.628+.004*x*x+.004*x**9,F+.049+.034*x**1.52+.039*x**10))

    def section(u):
        if abs(u)<=split:return hood_skin(u/split,hf)
        return corner(copysign(1,u),hf,(1-abs(u))/(1-split))

    def upper(u,t):
        a,b=rail(u),section(u)
        q=a.lerp(b,t)
        q.x+=.009*u**5*sin(pi*t)
        q.z=lerp(a.z,b.z,t*(.506+.494*t))
        q.y=lerp(a.y,b.y,t*(1.582-.582*t))+.004*sin(pi*t)*u*u
        return q

    def lower(u,t):
        # Roll under the lamps, then sweep back below the opening.
        p=rail(u)
        fac=1-t
        floor=.300+.012*u*u+.078*smooth((abs(u)-.867)/.122)
        p.y=lerp(floor,p.y,t)
        p.x*=1-.172*fac**1.39
        p.z+=(.026+.070*(1-u**6))*(1-t*t)
        p.z+=(.009+.074*(1-u**6))*fac**4
        return p

    grid('Paint',[[upper(u,t) for u in xs] for t in rng(0,1,18)],Y-Z)
    grid('Paint',[[lower(u,0),lower(u,0)+Z*.026+Y*.010] for u in xs],-Y)
    for s in (-1,1):
        def side(t,v):
            a=lower(s,t/.58) if t<.58 else upper(s,(t-.58)/.42)
            low=lower(s,0).y
            y=lerp(rocker(hf),h,clamp((a.y-low)/(h-low)))
            b=sidepos(s,hf,y)
            q=a.lerp(b,v)
            q.x+=s*.012*sin(pi*v)*sin(pi*t)
            q.z-=.014*sin(pi*v)*sin(pi*t)
            return q
        grid('Paint',[[side(t,v) for t in sorted({*rng(0,1,32),.58})] for v in rng(0,1,10)],X*s-Z*.2)
        grid('Paint',[[side(0,v),side(0,v)-X*s*.072] for v in rng(0,1,11)],-Y)
    _sting_trim(upper,lower)


def _sting_grille(lower):
    """Open the glass-fiber panel between the two returned edges."""
    span=.919
    us=rng(-1,1,86)

    def limit(u,v):
        # The bottom lip steps down at the center plate bracket.
        radius=max(0,1-abs(u)**10)**.54
        step=.028*(1-smooth((abs(u)-.286)/.058))*(1-v)*.5
        return .457+.247*v*radius-step

    def face(u,v,d=0):
        return lower(u*span,limit(u,v))+Z*d

    for s in (-1,1):
        grid('Paint',[[lower(s*lerp(span,1,x),t) for x in rng(0,1,10)]
                      for t in rng(0,1,20)],-Z+X*s)
        grid('Paint',[[lower(u*span,lerp(limit(u,s),1 if s>0 else 0,t))
                       for u in us] for t in rng(0,1,8)],-Z-Y*.28)
        grid('Paint',[[face(u,s,d) for u in us] for d in (0,.005,.013)],-s*Y-Z)
        grid('Black',[[face(u,s,d) for u in us] for d in (.013,.061)],-s*Y)
        pipe('Chrome',[face(u,s,.008) for u in us],.0056,7)
        # Narrow bright moulding around the lower return and the inset
        # beneath the plate. The crossbars behind it are satin black.
        if s<0:
            pipe('Nickel',[face(u,s,.002)-Y*.006 for u in us],.0023,6)
    grid('Shadow',[[face(u,v,.057) for u in us] for v in rng(-1,1,8)],-Z)
    for u in rng(-.971,.971,34):
        pipe('Iron',[face(u,v,.042) for v in rng(-1,1,8)],.0033,5)
    for v in (-.59,-.19,.21,.61):
        pipe('Iron',[face(u,v,.034) for u in us],.0053,6)
        pipe('Nickel',[face(u,v,.030)+Y*.003 for u in us],.0013,5)


def _sting_bumper(s):
    # Each blade turns down at the plate as a continuous chrome pressing.
    # Transport its section around two bends, first in elevation, then plan.
    path=spline([(.230,.222,.117),(.232,.226,.093),(.236,.241,.059),
                 (.244,.276,.032),(.250,.328,.023),(.257,.372,.027),
                 (.269,.389,.034),(.293,.395,.040),(.396,.397,.046),
                 (.591,.401,.059),(.726,.405,.073),(.793,.408,.086),
                 (.839,.411,.111),(.859,.412,.161),(.859,.413,.247),
                 (.851,.414,.331),(.847,.415,.362)],5)
    rows=[]
    for i,p in enumerate(path):
        axis=(path[min(len(path)-1,i+1)]-path[max(i-1,0)]).normalized()
        if p.x<.303:
            up=axis.cross(-Z).normalized()
            outward=up.cross(axis).normalized()
        else:
            outward=Y.cross(axis).normalized()
            up=axis.cross(outward).normalized()
        # The vertical guard is deeper and narrower than the blade.
        roll=smooth((p.y-.236)/.091)
        w=lerp(.015,.021,smooth((p.y-.24)/.173))
        d=lerp(.014+.026*roll,.045,smooth((p.x-.256)/.096))
        section=[(-.91,-.69),(-.53,-.94),(.38,-1),(.78,-.87),
                 (.95,-.59),(1,-.21),(.99,.33),(.91,.69),
                 (.71,.92),(.36,1),(-.52,.99),(-.89,.83),(-1,.35),(-1,-.3)]
        row=[]
        for a,b in section:
            q=p+outward*(a*d)+up*(b*w)
            row.append(V((s*q.x,q.y+.075,F+q.z)))
        rows.append(row)
    grid('Chrome',rows if s>0 else rows[::-1],loop=True)
    plate('Chrome',rows[0],Z-Y)
    plate('Chrome',rows[-1],Z)
    # Short brackets are hidden inside the opening and the side returns.
    box('Iron',(s*.483,.473,F+.123),(.039,.031,.141),.006)
    cheek=[]
    for x,y,a,b in [(.232,.227,.095,.124),(.235,.235,.068,.137),
                    (.241,.265,.047,.183),(.248,.286,.043,.202),
                    (.251,.313,.045,.187),(.254,.342,.049,.129),
                    (.258,.373,.055,.078)]:
        cheek.append([V((s*(x+dx),y+.075,F+d)) for dx,d in
                      [(-.012,a),(.012,a),(.012,b),(-.012,b)]])
    grid('Iron',cheek,loop=True)
    plate('Iron',cheek[0],-Y)
    plate('Iron',cheek[-1],Y)

    # The small amber lamp hangs below the outer tip of each blade.
    p=V((s*.725,.392,F+.153))
    axis=V((s*.116,0,-1)).normalized()
    lathe('Chrome',p,axis,[(-.118,.033),(-.087,.038),(-.016,.042),
                           (-.002,.043),(.004,.041),(.005,.035)],28)
    lathe('AmberGlass',p,axis,[(.003,.034),(.011,.034),(.018,.031),
                                (.023,.025),(.025,.008)],28)
    torus('AmberGlass',p+axis*.022,axis,.023,.0012,24,5)
    torus('Chrome',p+axis*.003,axis,.039,.002,26,5)
    box('Iron',p+V((0,.053,.008)),(.028,.068,.039),.004)


def _sting_lamps(s,upper,lower):
    def panel(x,z):
        c=hoodwidth(z)-.004
        if x<c:return hood_skin(s*x/c,z)
        d=outer(z,top(z))
        return corner(s,z,(d-x)/(d-c))

    with group('LampDoors'):
        # Sample the seam by distance along the panel. The lid crosses the
        # sharp crease, the crown, and finally the fixed strip ahead of the hood.
        def seam(u,v):
            x=.430+u-.013*clamp((v-.123)/.141)
            if v<0:
                r=1+v/.272
                q=lower(s*x/(.841*(1-.172*(1-r)**1.39)),r)
            elif v<.123:
                t=v/.123
                a,b=0,1
                for _ in range(12):
                    m=(a+b)*.5
                    if abs(upper(s*m,t).x)<x:a=m
                    else:b=m
                q=upper(s*(a+b)*.5,t)
            else:
                # Follow the swell over the wheel. The rear seam turns
                # forward at its outboard end as it climbs the fender.
                turn=.067*smooth((x-.632)/.064)*smooth((v-.127)/.123)
                q=panel(x,hf+v-.123-turn)
            return q+Y*(.002 if v>0 else 0)-Z*.0015

        path=[]
        boundary=rect(.371,.334,.013,5)
        for a,b in zip(boundary,boundary[1:]+boundary[:1]):
            steps=22 if abs(b[1]-a[1])>.05 else 12 if abs(b[0]-a[0])>.05 else 1
            for t in rng(0,1,steps)[:-1]:
                path.append(seam(lerp(a[0],b[0],t),lerp(a[1],b[1],t)+.096))
        pipe('Shadow',path,.0026,6,True)

    with group('NightLamps'):
        p=V((s*.430,.690,F+.110))
        def casing(t):
            row=[]
            for x,y in rect(.361,.177,.024,6):
                x0=.430+x-.013*t
                q=panel(x0,hf+.145)
                front=p+V((s*x,y-.006*(x/.18)**2,-.018+.014*x*x/.0324))
                back=q-Y*(.092-y)
                row.append(front.lerp(back,t)+Y*.007*sin(pi*t))
            return row
        grid('Paint',[casing(t) for t in rng(0,1,13)[::s]],loop=True)
        plate('Paint',casing(0),-Z)
        box('Shadow',p-Z*.014,(.344,.164,.027),.007,radius=.038,steps=6)
        for i in (-1,1):
            headlight(p+X*i*.077-Z*.024,.071)


def _sting_trim(upper,lower):
    _sting_grille(lower)
    for s in (-1,1):
        _sting_bumper(s)
        _sting_lamps(s,upper,lower)
    p=upper(0,.916)
    n=V((0,.883,-.47)).normalized()
    cyl('Nickel',p,n,.014,.022,18)
    crossed_flags(p+n*.006,n,1.026)
    for s in (-1,1):
        line('Iron',(s*.112,.392,F+.030),(s*.112,.392,F+.241),.008,7)
    license_panel(V((0,.385,F+.023)),-1,-.068)


def avanti_front():
    # The grille sits below the bumper. Above it, the central ridge,
    # faired lamps and projecting fender blades form one continuous skin.
    width=.698
    c=hoodwidth(hf)-.004
    w=outer(hf,top(hf))

    def lip(x):
        if abs(x)<=c:return hood_skin(x/c,hf)
        return corner(copysign(1,x),hf,clamp((w-abs(x))/(w-c)))

    def height(t):
        return 1-(1-t)**1.36

    def face(x,t):
        edge=lip(x)
        u=abs(x)/width
        y=lerp(.499+.004*u*u,edge.y,height(t))
        z=lerp(F+.055+.070*u,hf,t**2.76)
        z-=.019*sin(pi*t)*exp(-((x+.251)/.125)**4)
        z+=.023*(1-t*t)*smooth((abs(x)-.636)/.062)
        return V((x,y,z))

    def wing(s,q,t):
        # The marker sits on a raised blade ahead of the glass fairing.
        end=lerp(.804,w,t**2.43)
        x=lerp(width,end,q)
        start=face(s*width,t)
        y=lerp(lerp(.503,.479,smooth(q/.42)),lip(x).y,height(t))
        z=lerp(start.z,lerp(F+.063,hf,t**2.19),smooth(q))
        z-=.037*sin(pi*q)*(1-t**1.65)
        return V((s*x,y,z))

    def side(s,t,v):
        a=wing(s,1,t)
        b=sidepos(s,hf,lerp(rocker(hf),top(hf),height(t)))
        p=a.lerp(b,v)
        p.x+=s*.013*sin(pi*v)*(1-t)
        return p

    def lower(u,t):
        a=face(u*width,0)
        p=V((u*.632,.298+.026*u*u,F+.243-.062*u*u))
        q=p.lerp(a,t)
        q.x+=u*.009*sin(pi*t)
        q.z-=.017*sin(pi*t)
        return q

    ts=rng(0,1,24)
    qs=rng(0,1,22)
    for s in (-1,1):
        # Keep the two planes distinct along the center ridge.
        grid('Paint',[[face(s*u,t) for u in rng(0,.382,19)] for t in ts],-Z)
        _avanti_lamp(s,face,width,ts)
        grid('Paint',[[wing(s,q,t) for q in qs] for t in ts],-Z)
        grid('Paint',[[side(s,t,v) for v in qs] for t in ts],X*s)
        _avanti_marker(s,wing)

        def chin(q,t):
            inner,outer=lower(s,t),side(s,0,1-t)
            line=lower(s,1).lerp(side(s,0,0),q)
            p=inner.lerp(outer,q)+(wing(s,q,0)-line)*smooth(t)
            p+=V((s*.018,0,-.023))*sin(pi*q)*sin(pi*t)
            p.y-=.012*sin(pi*q)*(1-t)**2
            return p

        grid('Paint',[[chin(q,t) for q in qs] for t in rng(0,1,12)],-Z-Y)
        # Carry the lower fold to the rocker. A short, square return
        # here would end in midair ahead of the wheel opening.
        def fold(q,t):
            a=chin(q,0)
            z=hf+.186*t
            b=sidepos(s,z,rocker(z))
            inner=chin(0,0)+t*(Z*.081+Y*.009)
            return inner.lerp(b,q)+(a-chin(0,0).lerp(chin(1,0),q))*(1-t)
        grid('Paint',[[fold(q,t) for q in qs] for t in rng(0,1,12)],-Y)
    _avanti_grille(lower)
    _avanti_bumper()
    node('AvantiScript',face(.246,.372)-Z*.013)
    _avanti_crest(face)


def _avanti_lamp(s,face,width,ts):
    # Form the aperture from the headlight ring to the surrounding panel.
    # There is no sheet behind the glass through which a beam has to pass.
    p=V((s*.543,.642,F+.151))
    headlight(p,.090)
    xs=rng(.382,width,24)
    outer=[face(s*x,0) for x in xs[:-1]]
    outer.extend(face(s*width,t) for t in ts[:-1])
    outer.extend(face(s*x,1) for x in xs[:0:-1])
    outer.extend(face(s*.382,t) for t in ts[:0:-1])
    angles=[atan2(q.y-p.y,s*(q.x-p.x)) for q in outer]

    def point(a,r,d=0):
        x,y=r*cos(a),r*sin(a)
        return p+V((s*x,y,-.045+.052*x+.154*y+d))

    def ring(r,d=0):
        return [point(a,r,d) for a in angles]

    skirt=ring(.126)
    def shoulder(a,b,t):
        q=a.lerp(b,t)
        bottom=face(q.x,0).y
        frac=clamp((q.y-bottom)/(face(q.x,1).y-bottom))
        surface=face(q.x,1-(1-frac)**(1/1.36))
        q.z=lerp(a.z,surface.z,smooth(t))+.0016*sin(pi*t)**2
        return q
    grid('Paint',[[shoulder(a,b,t) for a,b in zip(skirt,outer)] for t in rng(0,1,9)],-Z,loop=True)
    grid('Paint',[skirt,ring(.124,.007),ring(.115,.040)],-Z,loop=True)
    grid('Shadow',[ring(.117,.004),ring(.113,.011),ring(.096,.046)],-Z,loop=True)
    grid('Chrome',[ring(.128,.003),ring(.127,-.003),ring(.124,-.006),
                   ring(.119,-.006),ring(.116,-.002),ring(.116,.011)],-Z,loop=True)
    grid('Nickel',[ring(.113,.005),ring(.11,.012),ring(.096,.037)],-Z,loop=True)
    pipe('Seal',ring(.115,.002),.0027,6,True)
    pipe('Polish',ring(.099,.032),.0038,6,True)
    lens=[ring(r,.002-.018*(1-(r/.115)**2)) for r in rng(.115,.004,9)]
    grid('Glass',lens,-Z,loop=True)
    plate('Glass',lens[-1],-Z)


def _avanti_marker(s,wing):
    def point(u,v,d):
        return wing(s,.674+.202*u,.383+.193*v)-Z*d
    def ring(r,d):
        return [point(x*r,y*r,d) for x,y in rect(2,2,.154,4)]
    grid('Chrome',[ring(1.10,-.003),ring(1.08,.004),ring(.952,.008),
                   ring(.816,.006),ring(.797,.001)],-Z,loop=True)
    grid('AmberGlass',[[point(x,y,.005+.005*(1-x*x)) for x in rng(-.84,.84,9)]
                       for y in rng(-.88,.88,12)],-Z)
    for x in (-.533,0,.533):
        pipe('Polish',[point(x,v,.0106-.005*x*x) for v in rng(-.869,.869,11)],.00072,5)
    for v in (-.864,-.057,.864):
        pipe('Polish',[point(u,v,.011-.0043*u*u) for u in rng(-.98,.98,8)],.0018,6)


def _avanti_grille(lower):
    # The opening narrows below the bumper, with a fine horizontal screen.
    span=.849
    us=rng(-1,1,72)
    def limit(u,v):
        r=max(0,1-abs(u)**9)**.50
        return .516+.381*r*v+.114*(1-v*r)*abs(u)**4
    def inlet(u,v,d=0):
        return lower(span*u,limit(u,v))+Z*d

    for s in (-1,1):
        grid('Paint',[[lower(s*x,t) for x in rng(span,1,9)] for t in rng(0,1,12)],-Z-Y)
        grid('Paint',[[lower(span*u,lerp(limit(u,s),1 if s>0 else 0,t))
                       for u in us] for t in rng(0,1,7)],-Z-Y)
        grid('Paint',[[inlet(u,s,d) for u in us] for d in (0,.008,.045)],-s*Y-Z)
        pipe('Nickel',[inlet(u,s,.008) for u in us],.0037,6)
    grid('Paint',[[lower(u,0),lower(u,0)+Z*.081+Y*.009] for u in us],-Y)
    grid('Shadow',[[inlet(u,v,.043) for u in us] for v in rng(-1,1,8)],-Z)
    for u in (-.71,-.379,0,.379,.71):
        pipe('Iron',[inlet(u,v,.021) for v in rng(-1,1,12)],.0047,6)
    for v in rng(-.911,.92,9):
        line=[inlet(u,v,.016) for u in us]
        pipe('Nickel',line,.0024,6)


def _avanti_bumper():
    def section(s,x,y,z,w,h,a=0):
        shape=[(.985,-.41),(.794,-.88),(.262,-1),(.099,-.85),
               (.011,-.52),(0,.133),(.032,.721),(.119,.93),
               (.254,1),(.822,.947),(.972,.712),(1,.45)]
        return [V((s*(x-sin(a)*w*d),y+b*h,F+z+cos(a)*w*d)) for d,b in shape]
    rows=[]
    for s in (-1,1):
        half=[]
        for x in sorted(set(rng(0,.798,34)+rng(.619,.731,11))):
            step=smooth((x-.645)/.052)
            half.append(section(s,x,.484-.010*step,.023+.038*x-.050*step,
                                .108-.050*step,.022+.004*step))
        for a in rng(0,pi*.5,14)[1:]:
            half.append(section(s,.798+.070*sin(a),.474,.003+.070*(1-cos(a)),.058,.026,a))
        for t in rng(0,1,17)[1:]:
            x=.868+.023*smooth(t/.865)
            half.append(section(s,x,.474+.028*t,.073+.356*t,.056+.017*t,.026+.017*t,pi*.5))
        plate('Chrome',half[-1],Z)
        rows=half[:0:-1]+rows if s<0 else rows+half
        box('Iron',(s*.595,.475,F+.111),(.026,.041,.115),.006)
        box('Iron',(s*.111,.393,F+.119),(.023,.101,.171),.005)
    grid('Chrome',rows,loop=True)
    # A slim black pad shields the blade above the license plate.
    pipe('Black',[V((x,.501,F+.035+.038*abs(x))) for x in rng(-.189,.189,18)],.009,9)
    license_panel(V((0,.371,F+.028)),-1,-.105)


def _avanti_crest(face):
    # Blue crest on the offset ridge above the driver-side headlamp.
    def badge(u,t,h=0):
        x=-.244+u*lerp(.034,.043,t)
        if t<.49:
            p=face(x,lerp(.824,1,t/.49))
        else:
            p=hood_skin(x/(hoodwidth(hf)-.004),hf+.067*(t-.49)/.51)
        return p+Y*(h+.003)-Z*.002
    grid('Chrome',[[badge(u,t) for u in rng(-1,1,8)] for t in rng(0,1,12)],Y-Z)
    grid('Blue',[[badge(u,t,.0014) for u in rng(-.873,.873,7)] for t in rng(.056,.937,9)],Y-Z)
    for s in (-1,1):
        pipe('Polish',[badge(s*lerp(.08,.76,t),.14+.699*t,.002) for t in rng(0,1,9)],.0017,5)
        pipe('Chrome',[badge(s,t) for t in rng(0,1,14)],.0026,6)

# Pen strokes of the Corvette script, on an x-height of one unit.
_SCRIPT=(
    ((2.02,1.82),(1.96,2.22),(1.50,2.42),(.82,2.12),(.24,1.36),(.10,.55),(.42,.03),(1.02,-.02),(1.62,.34),(2.02,.78),
     (2.42,1.00)),
    ((2.52,.98),(2.14,.76),(2.04,.30),(2.32,.00),(2.70,.22),(2.80,.68),(2.54,.98),(2.72,.84),(3.02,.86),(3.22,1.03),
     (3.24,.72),(3.18,.02)),
    ((3.20,.10),(3.34,.62),(3.62,.98),(3.86,.94),(4.04,.98),(4.12,.62),(4.20,.10),(4.34,.04),(4.62,.48),(4.76,.98),
     (4.92,.82),(5.10,.48),(5.46,.62),(5.60,.86),(5.42,1.02),(5.16,.78),(5.10,.30),(5.34,.00),(5.72,.20),(6.12,.90),
     (6.36,1.84)),
    ((6.36,1.84),(6.26,1.00),(6.24,.22),(6.44,.00),(6.76,.36),(7.00,1.04),(7.16,1.84)),
    ((7.16,1.84),(7.06,1.00),(7.04,.22),(7.24,.00),(7.52,.26),(7.70,.50),(8.02,.64),(8.14,.86),(7.98,1.02),(7.72,.78),
     (7.66,.30),(7.90,.00),(8.30,.12),(8.86,.52)),
    ((5.96,1.34),(6.70,1.38),(7.74,1.46)),
)

def sting_script(trunk,limit):
    # Chrome script on the right of the deck, above a lettered bar.
    span=crown(limit)-.003
    k=.0205
    def on(x,y,h):
        # x runs across the car and y runs up the deck from the crease.
        z=limit-y
        p=trunk(x/span,z)
        across=trunk(x/span+.004,z)-trunk(x/span-.004,z)
        along=trunk(x/span,z+.004)-trunk(x/span,z-.004)
        return p+along.cross(across).normalized()*h
    for stroke in _SCRIPT:
        path=spline([V((x,y,0)) for x,y in stroke],5)
        pts=[on(.335+(q.x+.42*q.y)*k,.074+q.y*k,.0008) for q in path]
        pipe('Chrome',pts,.0019,6)
    a,b,lo,hi=.394,.556,.042,.062
    n=16
    rows=[[on(lerp(a,b,i/n),y,h) for i in range(n+1)] for y,h in
          ((lo,-.001),(lo,.0022),(lo+.001,.0030),(hi-.001,.0030),(hi,.0022),(hi,-.001))]
    grid('Chrome',rows,Y)
    for i in (0,-1):plate('Chrome',[row[i] for row in rows],X*(-1 if i==0 else 1))
    label='STING RAY'
    step=(b-a-.012)/len(label)
    for i,c in enumerate(label):
        if c==' ':continue
        h=.0130 if i in (0,6) else .0100
        for path in _DIE_MARKS[c].split():
            pts=[on(a+.006+step*(i+.5+.70*(int(path[j])/4-.5)),lo+.0036+h*int(path[j+1])/6,.0033)
                 for j in range(0,len(path),2)]
            pipe('Black',pts,.0009,5)

def sting_guard(s,z):
    # The blade turns down beside the plate and narrows to a point. A crisp
    # ridge runs down the rear of the casting.
    rows=[]
    for t in [.12*(i/7)**2 for i in range(7)]+rng(.12,1,22):
        y=.487-.166*t
        swell_in=sqrt(max(0,1-(1-clamp(t/.24))**2))
        fall=max(0,(t-.30)/.70)
        w=lerp(.004,.041,swell_in)*(1-.90*fall**1.9)
        d=lerp(.010,.049,swell_in)*(1-.70*fall**2.2)
        c=V((s*(.216-.013*fall**1.4),y,z-.004-.012*fall**2))
        rows.append([c+V((w*a,0,d*b)) for a,b in ((-.62,-.75),(-.94,-.20),(-.96,.18),(-.72,.60),(-.34,.88),(0,1.02),
                    (.34,.88),(.72,.60),(.96,.18),(.94,-.20),(.62,-.75))])
    grid('Chrome',rows,loop=True)
    plate('Chrome',rows[0],Y)
    plate('Chrome',rows[-1],-Y)

def sting_lid(trunk,xs,limit):
    # Preserve the game's rear storage access. Keep the joints flush and
    # the fuel door attached to the deck through its full range of motion.
    edge=[trunk(x,limit) for x in xs]
    grid('Paint',[[p,p-Y*.031-Z*.004] for p in edge],Z)
    pipe('Shadow',[p-Y*.002 for p in edge],.0016,6)
    sting_script(trunk,limit)
    z=Rear+.258
    pt=trunk(0,z)
    along=(trunk(0,z+.01)-trunk(0,z-.01)).normalized()
    n=along.cross(X).normalized()
    cyl('Seal',pt,n,.097,.009,42,.003)
    lathe('Chrome',pt,n,[(.002,.095),(.008,.093),(.013,.087),(.014,.075)],44)
    torus('Nickel',pt+n*.015,n,.072,.003,36)
    crossed_flags(pt+n*.016,n,1.17)

def sting_tail():
    # One plan curve carries the side crease around both rounded corners.
    # The deck falls to this edge. The lamp panel is undercut below it.
    with group('Tail'):
        z0=Rr-.127
        limit=Rr-.144
        n,D=2.35,.104
        def crease_y(u):return lerp(.652,shoulder_y(z0),smooth(abs(u)))
        W=outer(z0,shoulder_y(z0))
        split=(crown(limit)-.003)/outer(z0,top(z0))
        def ux(f):return asin(clamp(f)**(n*.5))*2/pi
        def plan(u):
            a=abs(u)*pi*.5
            x=W*sin(a)**(2/n)
            return V((copysign(x,u),0,z0+D*max(0,cos(a))**(2/n)))
        def outward(u):
            if abs(u)>.9995:return X*copysign(1,u)
            if abs(u)<.002:return Z
            t=plan(min(1,u+.0008))-plan(max(-1,u-.0008))
            return V((-t.z,0,t.x)).normalized()
        def section(y):
            # The tail narrows with the quarters below the crease.
            return min(1,outer(z0,y)/W)
        def body(u,y,out=0):
            q=plan(u)
            n=outward(u)
            # Keep the pan square around the exhaust cutouts.
            # The power is limited so the corner never folds back.
            wide,narrow=section(max(y,.41)),section(y)
            power=min(5,.9*wide/max(.001,wide-narrow))
            k=wide-(wide-narrow)*(abs(q.x)/W)**(power-1)
            return V((q.x*k+n.x*out,y,q.z+n.z*out))
        px=hw*.48/.94+.009
        low=section(.41)
        def hem(u):
            # A shallow pan follows the bumper. Each pipe has its own cutout.
            x=abs(plan(u).x)*low
            y=lerp(.318,rocker(z0)-.004,smooth((x-.46)/(W*low-.46)))
            return y+.070*max(0,1-((x-px)/.081)**2)**.5
        # Distance below the crease, then the inset from the plan curve. The
        # panel always leans in as it drops, so it never catches the sky.
        inset=spline([V(p) for p in ((0,0,0),(.006,.002,0),(.014,.014,0),(.028,.024,0),
            (.070,.027,0),(.130,.031,0),(.180,.036,0),(.225,.043,0),(.270,.056,0),(.310,.077,0),(.360,.112,0))],14)
        def tuck(h):
            for a,b in zip(inset,inset[1:]):
                if h<=b.x:return lerp(a.y,b.y,clamp((h-a.x)/max(.0001,b.x-a.x)))
            return inset[-1].y
        def panel(u,v):
            y=lerp(hem(u),crease_y(u),v)
            # Ease the undercut at the corners so the panel still covers the
            # end of the quarter.
            base=plan(u);d=tuck(crease_y(u)-y)
            d=lerp(d,min(d,(base.z-z0)*.6),smooth((abs(u)-.50)/.30))
            return body(u,y,-d)
        def at(x,y):
            # Find panel coordinates for a point in the rear elevation.
            u=ux(abs(x)/(W*section(y)))
            for _ in range(9):
                v=clamp((y-hem(u))/(crease_y(u)-hem(u)))
                slope=(panel(u+.002,v).x-panel(u-.002,v).x)/.004
                u=min(.995,max(.01,u+(abs(x)-panel(u,v).x)/max(.05,slope)))
            return u,clamp((y-hem(u))/(crease_y(u)-hem(u)))
        def header(u):
            f=abs(plan(u).x)/W
            if f<=split:
                x=copysign(f/split,u)
                return V((x*(crown(limit)+.001),top(limit)+sting_spine(x,limit)+.0084*(1-x*x)-.001,limit+.0085))
            return corner(copysign(1,u),z0,(1-f)/(1-split))+Z*.003*(1-smooth((f-split)/(1-split)))
        def upper(u,v):
            q=header(u).lerp(panel(u,1),v)
            q.y+=.006*sin(pi*v)
            return q.lerp(sidepos(copysign(1,u),z0,q.y),smooth((abs(u)-.90)/.10)*sin(pi*v)**.5)
        half=sorted({*(ux(f) for f in rng(0,.88,34)),*rng(ux(.88),1,18),ux(split),
                     *(ux((px+.0809*sin(t))/(W*low)) for t in rng(-pi*.5,pi*.5,17))})
        us=[-u for u in half[:0:-1]]+half
        grid('Paint',[[panel(u,1-t*t) for u in us] for t in rng(1,0,44)],Z)
        grid('Paint',[[panel(u,0),panel(u,0)-outward(u)*.050+Y*.012] for u in us],-Y)
        grid('Paint',[[upper(u,v) for u in us] for v in rng(0,1,14)],Z+Y)
        for s in (-1,1):
            # The pipes move with the suspension. A rolled chrome lip arches
            # over each one, clear of the stock and lowered positions.
            arch=[panel(s*u,0) for u in half if abs(plan(u).x*low-px)<=.0811]
            pipe('Chrome',[p+Z*.003 for p in arch],.0052,8)
            # Twin lamps sit out at the corners, directly under the crease.
            centers=[]
            for x in (.486,.622):
                u,v=at(x,.578)
                p=panel(s*u,v)
                # Lie flush in the panel. Take the plane from its edges, so the
                # lamp follows both the undercut and the turn at the corner.
                def rim(dx,dy):
                    a,b=at(x+dx,.578+dy)
                    return panel(s*a,b)
                axis=(rim(.045,0)-rim(-.045,0)).cross(rim(0,.045)-rim(0,-.045)).normalized()
                if axis.z<0:axis=-axis
                p=(rim(.045,0)+rim(-.045,0)+rim(0,.045)+rim(0,-.045)+p*2)/6+axis*.007
                centers.append(p+axis*.018)
                lathe('Paint',p,axis,[(-.060,.061),(-.004,.061),(.003,.058)],36,caps=False)
                torus('Chrome',p+axis*.005,axis,.0555,.0047,40,7)
                lathe('Shadow',p,axis,[(.004,.053),(.000,.049),(-.006,.047)],36,caps=False)
                lathe('Brake',p,axis,[(-.004,.0475),(.007,.0455),(.014,.037),(.018,.022),(.019,.004)],36)
                for r in (.015,.026,.036):torus('Ruby',p+axis*(.0185-.0045*(r/.036)**2),axis,r,.0014,32,5)
            node('TailLeft' if s<0 else 'TailRight',centers[0].lerp(centers[1],.5))
            # The deep blade wraps the corner and rises toward the wheel.
            blade=[]
            first=ux(.211/(W*section(.45)))
            for t in rng(0,1,9):
                y=.450+.053*t**1.5
                blade.append(body(s*lerp(first,.97,t),y,lerp(-.004,.020,t)))
            for d,y in ((.165,.509),(.225,.518),(.300,.530),(.392,.543)):
                blade.append(sidepos(s,Rr-d,y,lerp(.022,.012,smooth((d-.165)/.12))))
            bumper_ribbon(blade,.033,.029,False,.30)
            # Heavy guards turn down beside the license plate.
            p=V((s*.214,.420,plan(0).z+.002))
            sting_guard(s,p.z)
            line('Iron',p-Z*.012,p-Z*.090,.014,8)
        back_z=panel(0,.55).z
        box('Iron',(0,.472,back_z+.002),(.257,.127,.040),.010)
        license_panel(V((0,.472,back_z+.026)),1)

