"""The 1965 Corvette Sting Ray body, modeled from measured sections.

The other cars share one parametric body. This car has its own. Each table
gives a line of the real coupe against its distance from the middle of the
car, scaled from side and front elevations on the 98-inch wheelbase. The
published overhangs are 31.9 inches in front and 45.2 behind.

The names below replace the shared surface functions for this car only, so
the doors, lids, frame and fit checks all read from the same new surface.
"""
def _curve(points):
    # Monotone cubic through every measured point, with no overshoot.
    xs,ys=zip(*points)
    d=[(b-a)/(q-p) for p,q,a,b in zip(xs,xs[1:],ys,ys[1:])]
    m=[d[0]]+[0 if a*b<=0 else 2*a*b/(a+b) for a,b in zip(d,d[1:])]+[d[-1]]
    def at(x):
        if x<=xs[0]:return ys[0]
        if x>=xs[-1]:return ys[-1]
        i=next(i for i in range(len(d)) if x<=xs[i+1])
        h=xs[i+1]-xs[i];t=(x-xs[i])/h;s=1-t
        return (ys[i]*(1+2*t)+m[i]*h*t)*s*s+(ys[i+1]*(1+2*s)-m[i+1]*h*s)*t*t
    return at

# Crest of the front fender, the level door and the rear haunch.
_ST_CREST=_curve([(-2.224,.632),(-2.105,.708),(-2.015,.757),(-1.925,.798),(-1.835,.824),
    (-1.745,.844),(-1.655,.861),(-1.565,.873),(-1.414,.884),(-1.22,.885),(-1.0,.878),
    (-.72,.863),(-.488,.846),(-.288,.836),(.10,.831),(.45,.833),(.61,.846),(.694,.861),
    (.777,.877),(.944,.895),(1.11,.895),(1.293,.884),(1.473,.860),(1.653,.828),(1.833,.786),
    (1.95,.746),(2.08,.690),(2.175,.655),(2.224,.645)])
# The crease that runs around the whole car at the widest point.
_ST_CREASE=_curve([(-2.224,.634),(-1.93,.662),(-1.565,.684),(-1.1,.693),(-.4,.691),(.1,.683),
    (.6,.672),(1.075,.664),(1.6,.654),(2.224,.645)])
_ST_HALF=_curve([(-2.224,.735),(-2.055,.806),(-1.85,.852),(-1.6,.876),(-1.414,.882),(-1.1,.875),
    (-.6,.863),(0,.858),(.5,.863),(.9,.880),(1.1,.884),(1.4,.874),(1.7,.843),(1.95,.798),
    (2.097,.757),(2.224,.710)])
# Distance of the crest from the centerline, as a fraction of the half width.
_ST_LEAN=_curve([(-2.224,.76),(-2.0,.77),(-1.414,.785),(-.8,.795),(-.3,.83),(.45,.83),(.8,.80),
    (1.2,.785),(1.8,.79),(2.224,.82)])
_ST_HEM=_curve([(-2.224,.392),(-2.055,.386),(-1.85,.326),(-1.72,.282),(-1.0,.226),(-.6,.222),(.5,.222),(.74,.223),
    (1.40,.268),(1.52,.287),(1.85,.318),(2.097,.339),(2.224,.345)])
_ST_HOOD=_curve([(-2.224,.632),(-2.055,.722),(-1.95,.763),(-1.806,.806),(-1.60,.846),(-1.40,.872),
    (-1.22,.890),(-1.0,.905),(-.78,.917),(-.571,.921),(-.40,.921)])

def sting_layout():
    # Cut the door ahead of the cowl line, as on the fiberglass body.
    global DA
    DA=SW+.055

def _st_drop(z):
    # From the crest down to the seam at the hood, the sill or the deck.
    return .027-.015*smooth((z+.50)/.30)*smooth((.62-z)/.25)-.012*smooth((z-1.95)/.13)-.010*smooth((-1.95-z)/.10)

def _st_top(z):return _ST_CREST(z)-_st_drop(z)

def _st_outer(z,y):
    crease=_ST_CREASE(z);x=_ST_HALF(z)
    if y>=crease:
        # Upper body leans in from the crease in one full curve.
        u=clamp((y-crease)/max(.004,_ST_CREST(z)-crease))
        return x-x*(1-_ST_LEAN(z))*(.24*u+.76*u**1.6)
    # A sharp undercut, then a nearly flat side that tucks under.
    d=crease-y
    f=clamp(d/max(.01,crease-_ST_HEM(z)))
    ends=smooth((-1.80-z)/.25)+smooth((z-1.60)/.45)
    return x-.015*smooth(d/.018)-.011*smooth(d/.13)-(.042+.034*ends)*f**1.7

def _st_corner(sign,z,t):
    # Over the crest, then down into the valley beside the hood or deck.
    y0=_st_top(z);x0=_st_outer(z,y0)
    x1=hoodwidth(z) if z<=hoodend else crown(z)
    crest,crease=_ST_CREST(z),_ST_CREASE(z)
    u=clamp((y0-crease)/max(.004,crest-crease))
    slope=_ST_HALF(z)*(1-_ST_LEAN(z))*(.24+1.216*u**.6)/max(.004,crest-crease)
    lift=(crest-y0)*1.62
    run=min(lift*slope,(x0-x1)*.45)
    a,b,c,d=(1-t)**3,3*t*(1-t)**2,3*t*t*(1-t),t**3
    x=a*x0+b*(x0-run)+c*lerp(x1,x0,.42)+d*x1
    y=a*y0+b*(y0+lift)+c*(y0+.34*(crest-y0))+d*y0
    if DA<z<DB:
        nose=1-smooth((z-(screen_base+cab.bow+.016))/.108)
        y-=nose*smooth(t/.26)*(max(0,y-y0)+.020*t)
        inset=max(0,door_pin()-x)
        z-=smooth((z-DB+.105)/.10)*max(0,inset**2/(2*(DB-DA))-.001)
    return V((sign*x,y,z))

def _st_side(sign,z,y,extra=0):
    # The rear edge of the door runs forward on its way down to the sill.
    q=z-.100*clamp((_st_top(DB)-y)/.56)*smooth((.33-abs(z-DB))/.31)
    return V((sign*(_st_outer(z,y)+extra),y,q))

def _st_hood(x,z):
    edge=_st_top(z);mid=_ST_HOOD(z)
    run=clamp((z-hf)/(hoodend-hf))
    h=lerp(mid-.021,edge,.40*x*x+.60*abs(x)**5)
    # A raised spear widens from a point behind the badge to the cowl.
    span=.05+.40*smooth((run-.10)/.90)
    h+=.021*smooth(run/.22)*max(0,1-(abs(x)/span)**2.6)**.8
    return V((x*(hoodwidth(z)-.004),h,z))

def _st_crown(z):
    return lerp(.692,lerp(.700,.640,smooth((z-1.45)/.64)),smooth((z-.60)/.60))

def _st_hoodwidth(z):
    return lerp(.565,.495,clamp((z-hf)/(hoodend-hf)))

for _name,_own in (('top',_st_top),('outer',_st_outer),('corner',_st_corner),('sidepos',_st_side),
        ('hood_skin',_st_hood),('crown',_st_crown),('hoodwidth',_st_hoodwidth),('width',_ST_HALF),
        ('shoulder_y',_ST_CREASE),('rocker',_ST_HEM),('lower_edge',_ST_HEM),('hoodcenter',_ST_HOOD),
        ('side_pressing',lambda z,y,t:0.)):
    def _bind(shared,own):
        def pick(*a,**k):return (own if model=='corvette' else shared)(*a,**k)
        return pick
    globals()[_name]=_bind(globals()[_name],_own)
