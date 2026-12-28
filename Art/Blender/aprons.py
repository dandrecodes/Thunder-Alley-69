"""Pressed inner wings, radiator frame and engine cradle. Loaded by automobiles.py."""

def engine_station(scale):
    # Match EngineMount.For in Downpipes.cs. The Thunderbird carries its
    # engine well behind the axle, clear of a very short front overhang.
    return max(Zf,F+(.995 if model=='tbird' else .795)*scale)

def engine_datum():
    # Match CarModel's non-vintage motor placement, independent of the skin.
    scale=min(.985,hw/.863,(top(hoodend)-.018)/1.02)
    return scale,engine_station(scale)

def cradle(z,x0,y0,height):
    # Fold up the horns behind the bumper. The narrow waist carries the
    # mounts below the exhaust ports. Turn back out over the collectors.
    scale,engine_z=engine_datum()
    d=z-engine_z
    horn=smooth((-d-.214)/.268)
    rise=smooth((d-.311)/.148)
    out=smooth((d-.425)/.222)
    lower=smooth((d-.621)/.154)
    x=lerp(.223,hw*.477,horn)
    x=lerp(x,x0,out)
    # Drop below the tank on bodies with a shorter forward overhang.
    clear=smooth((-d/scale-.682)/.153)
    y=lerp(.217,lerp(.366*scale-.046,.355,clear),horn)
    y=lerp(y,.442,rise)
    y=lerp(y,y0,lower)
    h=lerp(.082,height,lower)
    return x,y,h

def tucked_frame():
    # Raise the visible horns and cross channel behind these valances.
    return make=='Chevrolet'

def frame_kick():
    # Rise of the horns and height of the channel below the lower tank.
    # Some radiators hang lower between the rails than the others.
    return {'210':(.042,.312),'delivery':(.036,.312),'nova':(.042,.304),
            'impala':(.042,.304),'elcamino':(.042,.304),'biscayne':(.042,.304),'belair':(.042,.304),'corvette':(.095,.338)}.get(model,(.087,.322))

def under_rad():
    # Rolled channel. The center drops away under the lower hose and tank.
    scale,engine_z=engine_datum()
    pony=model=='mustang' or tucked_frame()
    z=F+(.243 if model=='camaro' else .258 if pony else .344)
    end,high,h=cradle(z,0,0,0)
    center=min(high,.37*scale-(.056 if model=='tempest' else .048)) if z>engine_z-.74*scale else high
    if pony:
        # On the shorter front clip the channel turns up just ahead
        # of the lower tank, in line with the two frame horns.
        kick,center=frame_kick()
        high+=kick
    outline=rect(.043,.055,.011,3) if pony else rect(.106,.066,.014,3)
    def section(x):
        y=lerp(center,high,smooth((abs(x)-.204)/max(.061,end-.207)))
        return [V((x,y+dy,z+dz)) for dz,dy in outline]
    zz=rng(-end,end,36)
    grid('Iron',[section(x) for x in zz],loop=True)
    for x in (zz[0],zz[-1]):plate('Iron',section(x),X*copysign(1,x))

def apron_x(z,y):
    # The lock-to-lock envelope is widest near the tire shoulders. Beyond
    # them the inner wing flares back out to meet the fender attachment rail.
    d=abs(z-Zf)
    dy=max(0,y-T*.5-.0381,T*.5-y)
    r=sqrt(d*d+dy*dy)
    width=tub_limit(True,z)
    width+=.03*smooth((r-.264*T/.7)/.072)*smooth((d-.074)/.103)
    width=lerp(width,hw*.721,smooth((r-.335*T/.7)/.080))
    return min(hw*.721,width)

def wing_height(z,upper):
    return max(upper-.109,T*.5+.056+sqrt(max(0,(T*.5+.011)**2-(z-Zf)**2)))

def inner_wing(s,upper,datum):
    start=F+.225
    end=SW-.089
    # Follow both edges of the spindle relief and stamp the three beads
    # into the steel. Separate strips can poke through the wheel liner.
    beads=(Zf-.212,Zf,Zf+.212)
    folds=[z+u for z in beads for u in (-.029,-.016,0,.016,.029)]
    edges=[Zf+d*B/2.8 for d in (-.081,-.043,.043,.081)]
    edges.extend(z for z in folds if min(abs(z-c) for c in edges)>.001)
    stations=sorted(edges+[z for z in rng(start,end,56)
                           if min(abs(z-c) for c in edges)>.001])
    def pressing(z,t):
        base=max(.285,rocker(z)+.018)
        # Raise the cut over the lower arm at both suspension heights.
        d=abs(z-Zf)*2.8/B
        base=lerp(base,max(base,.38*T/.7+.0381),smooth((.081-d)/.038))
        y=lerp(base,wing_height(z,upper),t)
        return V((s*apron_x(z,y),y,z))
    heights=rng(0,1,24)
    skin=[pressing(z,t) for z in stations for t in heights]
    # Use the same diagonal on both layers. Independently tessellated
    # quads can expose bright triangles through the dark wheel liner.
    stride=len(heights)
    faces=[]
    for i in range(len(stations)-1):
        for j in range(stride-1):
            a=i*stride+j
            b=a+stride
            faces.extend(((a,a+1,b+1),(a,b+1,b)))
    reverse=[f[::-1] for f in faces]
    liner=[p+X*(s*.0017) for p in skin]
    for i,z in enumerate(stations):
        u=min(abs(z-c) for c in beads)/.029
        if u>=1:continue
        for j,t in enumerate(heights):
            depth=.005*(1-u*u)*sin(pi*clamp((t-.136)/.772))
            skin[i*stride+j].x-=s*depth
    coachwork.primitive('Paint',skin,faces if s<0 else reverse)
    coachwork.primitive('Shadow',liner,faces if s>0 else reverse)
    # Fold the top flange over the inner wing and follow the undersurface
    # of the outer pressing. The bolts sit on this flange, clear of the tire.
    def flange(z,t):
        a=pressing(z,1)
        return V((lerp(a.x,s*hw*.813,t),lerp(a.y,top(z)-.029,smooth(t)),z))
    grid("Iron",[[flange(z,t) for t in rng(0,1,8)] for z in stations],Y-X*s)
    pipe("Iron",[pressing(z,1) for z in stations],.014,9)
    for z in rng(start+.078,end-.049,7):
        p=flange(z,.33)
        cyl("Nickel",p,Y,.013,.006,16)
        screw("Satin",p+Y*.003,Y,.008,.007)
    p=V((s*hw*.555,datum*.904,F+.231))
    cyl("Iron",p,Y,.022,.055,22,.005)
    cyl("Seal",p+Y*.016,Y,.028,.022,22,.003)
    p=V((s*hw*.674,datum*.684,SW-.096))
    box("Iron",p,(.053,.345,.023),.006)
    for i in (-1,1):screw("Nickel",p+Y*i*.137-Z*.012,-Z,.011,.013)

def radiator_cradle(datum):
    scale,engine_z=engine_datum()
    # Leave a real aperture behind the grille, including room for the
    # radiator tanks and mounting ears. Narrow noses need a shorter latch.
    gap=.439*scale
    end=hw*.801
    z=F+.233
    low,high=datum*.429,datum*.899
    if model in ('corvette','avanti'):
        # The lower openings turn inward beneath the lamp pockets.
        # Keep the top rail and tank clearance, then end above the grille lip.
        low,end=(.343,.659) if model=='corvette' else (.422,.649)
        z=F+.259
    for s in (-1,1):
        box("Paint",(s*(gap+end)*.5,(low+high)*.5,z),(end-gap,high-low,.044),.012)
    under_rad()
