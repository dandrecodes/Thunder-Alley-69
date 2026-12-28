"""Open Fords and prewar coupes with separate fenders and moving panel skins."""

def classic_body():
    # Keep the service datums independent of the upper body. CarModel derives
    # engine scale from the hood hinge and wire placement from Bulkhead.
    global hw,DA,DB,SW,SWt,RearT,Rear,hoodend,Belt,roofheight
    pickup=model=='pickup'
    hw*=.787 if rod else .902
    Belt=H*(.715 if pickup else .691 if rod else .671)
    if rod:
        SW=F+L*.391
        SWt=SW+(.047 if pickup else .101)
        DA=SW+(.118 if pickup else .062)
        DB=F+L*(.622 if pickup else .618)
        Rear=DB+.109
    else:
        SW=F+L*.371
        # The windshield foot sits ahead of the dashboard on both coupes.
        DA=SW-(.059 if model=='willys' else .022)
        SWt=DA+(.196 if model=='willys' else .195)
        DB=F+L*(.561 if model=='willys' else .554)
        RearT=F+L*.636
        Rear=F+L*.768
    hoodend=SW-.038
    roofheight=H-(.108 if not rod else .078)
    floor=.285 if rod else .337
    node("Bulkhead",(0,.74,hoodend))
    with group("Frame"):
        early_frame()
        pan(floor)
        early_toeboard(floor)
        # The cutout at the foot of the firewall clears the transmission bell.
        for s in (-1,1):
            w=hw*(.901 if rod else .769)-.255
            box("Paint",(s*(.255+w*.5),(Belt+.377)/2,SW+.008),(w+.003,Belt-.372,.091),.017)
        box("Paint",(0,(Belt+.68)/2,SW+.008),(.537,Belt-.672,.091),.017)
    if rod:
        # The stock roadster has a 13 1/2-inch windshield frame. Raise
        # only the sheet metal, keeping the powertrain and controls in place.
        datum=Belt
        if not pickup:Belt+=.041
        open_ford(floor,pickup,datum)
        Belt=datum
    else:
        prewar_coupe(floor,model=='willys')
    dash()
    seats()

def early_toeboard(floor):
    # The prewar engines sit well forward of the floor. Carry the toe board
    # over the exposed bellhousing. Keep the underside open for service.
    scale=min(.985,W*.5/.863,(Belt-.008)/1.02)*(.785 if rod else .909)
    engine=max(Zf+.16,F+.657*scale+.344)
    a=engine+.354*scale
    b=SW-.138
    tunnel,_,invert=floor_profile(floor)
    top=tunnel(b)
    low=invert(b)+.024
    mouth=[(0,.701),(.072,.692),(.137,.66),(.19,.612),(.223,.558),
           (.241,.497),(.247,.461),(.248,.43)]
    seat=[(0,top),(.104,top),(.201,top),(.228,top-.005),(.245,top-.022),
          (.250,top-.042),(.25,lerp(top,low,.5)),(.25,low)]
    def ring(t):
        return [V((lerp(scale*x,w,smooth(t)),lerp(scale*y,h,smooth(t)),lerp(a,b,t)))
                for (x,y),(w,h) in zip(mouth,seat)]
    ts=rng(0,1,24)
    for s in (-1,1):
        def section(t):
            return [V((p.x*s,p.y,p.z)) for p in ring(t)]
        shell=[section(t) for t in ts]
        inner=[[p-V((.006*s*sin(i*pi/14),.006*cos(i*pi/14),0))
                for i,p in enumerate(row)] for row in shell]
        grid('Paint',shell,Y+X*s)
        grid('Iron',inner,-Y-X*s)
        grid('Paint',[shell[0],inner[0]],-Z)
        grid('Paint',[shell[-1],inner[-1]],Z)
        grid('Paint',[[u[-1],v[-1]] for u,v in zip(shell,inner)],-Y)
        pipe('Black',shell[0],.005,7)
        # A return over the pan meets the lower firewall.
        grid('Paint',[[p,p+Z*.008+Y*.006,
                       p+Z*.093+Y*.006,p+Z*.108] for p in shell[-1]],Y+X*s)
        for j in (1,3):
            stripe=[]
            for t in rng(.086,.94,22):
                row=section(t)
                h=.017*smooth(min(t-.086,.94-t)*14)
                n=(row[j+1]-row[j-1]).cross(Z).normalized()*-s
                stripe.append([row[j].lerp(row[j+int(copysign(1,u))],abs(u))+n*(v*h-.001)
                               for u,v in ((-.36,0),(-.261,.31),(-.174,.91),
                                           (0,1),(.174,.91),(.261,.31),(.36,0))])
            grid('Paint',stripe,Y+X*s)
        for j in (1,3,5):
            p=section(.045)[j]
            direction=V((s*sin(j*pi/14),cos(j*pi/14),-.286)).normalized()
            screw('Nickel',p,direction,.006,.005)


def early_seam():
    # Sheet metal turns into the cowl ahead of the engine's service datum.
    return hoodend if rod else DA-.143

def vintage_door(s):
    return 'DoorLeft' if s<0 else 'DoorRight'

def vintage_light(s,p):
    node("TailLeft" if s<0 else "TailRight",p)

def splash_height(z):
    # Front axle and sway bar clearance beneath the forward valances.
    minimum=.416 if rod else .368
    return minimum+(.483-minimum)*smooth((z-Zf+.369)/.236)*smooth((Zf+.294-z)/.202)

def early_sides(floor):
    # Side, belt rail and cowl. All three sections use the same boundary
    # function, including the short ends of the moldings beside the door.
    def side(s,z,y):
        h=clamp((y-floor)/(Belt+.026-floor))
        w=.966-.054*(2*h-1)**2-.046*smooth((DA+.062-z)/.228)
        if not rod:
            w-=.035*smooth((z-DB)/.814)
            # Recess the inner tub behind the separate rear fender.
            r=T*.5+.067
            d=abs(z-Zr)
            lip=T*.493+sqrt(max(0,r*r-d*d))
            w-=.313*smooth((r+.061-d)/.054)*smooth((lip+.041-y)/.039)
            w=max(w,.511/hw)
        return V((s*w*hw,y,z))
    for s in (-1,1):
        n=X*s
        for groupid,a,b in [('Cab',early_seam(),DA-.003), (vintage_door(s),DA+.003,DB-.003),
                            ('Cab',DB+.003,Rear)]:
            moving=groupid!='Cab'
            pivot=(s*hw*.966,Belt-.33,DA-.006) if moving else (0,0,0)
            with group(groupid,pivot):
                zs=rng(a,b,max(7,ceil((b-a)*31)))
                ys=rng(floor,Belt+.026,23)
                def lower(z):
                    limit=DB if rod else Zr-.657
                    return lerp(floor,.518,smooth((z-limit)/(.035 if rod else .124)))
                skin=[[side(s,z,y) for y in rng(lower(z),Belt+.026,23)] for z in zs]
                grid("Paint",skin,n)
                for i in [0,-1]:
                    edge=skin[i]
                    grid("Paint",[[p,p-n*.065] for p in edge],Z if i else -Z)
                    if moving:
                        pipe("Seal",[p-n*.006 for p in edge],.0043,6)
                for i,up in [(0,-1),(-1,1)]:
                    grid("Paint",[[row[i],row[i]-n*.067-Y*.003] for row in skin],Y*up)
                rail=[side(s,z,Belt-.036) for z in zs]
                pipe('Paint',rail,.014,8)
                pipe('Paint' if rod else 'Chrome',[p+n*.010 for p in rail],.0078,8)
                if rod and a<DB:pipe('Paint',[side(s,z,floor+.141) for z in zs],.007,7)
                if not moving:continue
                # Rolled steel jamb and the separate trim panel inside the door.
                def card(z,h):return side(s,z,h)-n*.061
                grid("Cabin",[[card(z,h) for h in ys] for z in zs],-n)
                for y in [floor+.162,Belt-.162]:
                    pipe("Piping",[card(z,y)-n*.003 for z in zs],.004,6)
                for z in [DA+(.185 if rod else .291),DB-.231]:
                    c=card(z,Belt-.227)
                    cyl("Nickel",c-n*.009,X,.029,.023,22,.006)
                    knob=card(z+.098,Belt-.199)-n*.037
                    hose("Chrome",[c-n*.02,c-n*.036,knob],.009)
                    cyl('Bakelite',knob-n*.013,n,.019,.038,18,.005)
                if not rod:
                    arm=card((DA+DB)/2,Belt-.344)
                    box('Cabin',arm-n*.043,(.092,.061,.395),.019,radius=.026,steps=4)
                # The outside handle lies between its cast feet and opens with the door.
                p=side(s,DB-.057,Belt-.087 if model=='willys' else Belt-.107)
                cyl("Polish",p+n*.009,X,.024,.026,20,.005)
                hose("Chrome",[p+n*.021,p+n*.036-Z*.023,p+n*.032-Z*.12,p+n*.029-Z*.138],.0113,9)
                cyl("Nickel",p-Y*.042+n*.006,X,.012,.014,15)
                line("Seal",p-Y*.048+n*.014,p-Y*.038+n*.014,.0021,5)
                # External hinges on the cut line.
                for y in (floor+.128,Belt-.138):
                    p=side(s,DA+.011,y)
                    cyl("Paint",p+n*.008,Y,.012,.057,12,.004)
                    cyl("Polish",p+n*.008+Y*.029,Y,.008,.006,12)
                mount=side(s,DA+.048,Belt-.006)
                if s<0 or model=='deuce':
                    center=mount+V((s*.119,.091,.031))
                    ball("Chrome",mount,(.022,.027,.043),16,8)
                    hose("Chrome",[mount,mount+n*.054,center-Y*.039,center],.008,9)
                    axis=V((-s*.186,0,.983))
                    lathe("Chrome",center,axis,[(-.028,.012),(-.024,.038),(-.014,.055),(.004,.059),(.013,.054)],28)
                    cyl("Mirror",center+axis*.014,axis,.051,.003,28)
        with group("Sills"):
            line('Paint',side(s,DA,floor)-n*.047-Y*.03,side(s,DB,floor)-n*.047-Y*.03,.023,10)
            box("Black",(s*hw*(.853 if rod else .793),floor-.026,(DA+DB)/2),
                (.078 if rod else .141,.037,DB-DA+.011),.011)
    return side

def vintage_glazing(surface,aperture,normal,sash,glass=None,bright=False):
    """Cut a rounded window into a curved panel using matching perimeter samples."""
    xs=rng(0,1,26)
    ys=rng(0,1,14)
    def glass_point(u,v):
        return surface(*aperture(u,v))-normal*.006
    def edge(point):
        return ([point(u,0) for u in xs[:-1]]+[point(1,v) for v in ys[:-1]]+
                [point(u,1) for u in xs[:0:-1]]+[point(0,v) for v in ys[:0:-1]])
    pane=edge(glass_point)
    with group(glass or sash):
        grid('Glass',[[glass_point(u,v) for u in xs] for v in ys],normal)
    with group(sash):
        # Keep the flange on the same compound surface as the surrounding skin.
        uv=edge(lambda u,v:V((u,v,0)))
        cut=edge(lambda u,v:V((*aperture(u,v),0)))
        def lip(a,b,t):
            p=a.lerp(b,t)
            return surface(p.x,p.y)+normal*(.006*sin(pi*t))
        rows=[[lip(a,b,t) for a,b in zip(cut,uv)] for t in [0,.105,.288,.51,.758,1]]
        grid('Paint' if sash!='Top' else 'Roof',rows,normal,loop=True)
        grid('Cabin',[pane,[p-normal*.022 for p in pane]],-normal,loop=True)
        pipe('Seal',[p+normal*.004 for p in pane],.0105,8,True)
        if bright:pipe('Chrome',[p+normal*.012 for p in pane],.0042,6,True)
    return glass_point

def coupe_roof(side,willys):
    # These cars have a short, domed roof with two small rear windows.
    # Ford has quarter windows. The Willys has uninterrupted steel behind the door.
    eave=H-(.147 if willys else .173)
    width=hw*(.754 if willys else .769)
    apex=H
    def windshield(u,v):
        x=2*u-1
        a=abs(x)
        bend=.103*(a*a if willys else a)
        z=lerp(DA,SWt,v)-.103+bend
        y=lerp(Belt+.076-.05*a*a,H-.115-(H-.115-eave)*a**4,v)
        return V((x*lerp(abs(side(1,DA,Belt+.026).x),width,v),y,z))
    def front_cut(u,v):
        k=abs(u*2-1)
        # Radius the outer corners in both directions, including the lower
        # corner where the gasket turns onto the cowl.
        rounding=(.012*(1-v)**3+.014*v**3)*(2*u-1)**7
        return .045+.91*u-rounding, .065+.834*v+(.102*(1-v)**4-.147*v**4)*k**10
    glass=vintage_glazing(windshield,front_cut,-Z,"Cowl","Windshield",not willys)
    with group('Cowl'):
        if not willys:
            pipe('Chrome',[glass(.5,v)-Z*.006 for v in rng(0,1,16)],.012,8)
        for s in (-1,1):
            def wind(a,b):return glass(.5+s*a*.5,b)
            a=wind(.635,.01)-Y*.026-Z*.017
            cyl("Polish",a,-Z,.015,.024,18)
            ps=[wind(u,.074+.127*u)-Z*.005 for u in rng(.063,.732,14)]
            pipe("Seal",ps,.0057,7)
            pipe("Nickel",[p-Z*.004+Y*.005 for p in ps],.0037,6)
            hose("Chrome",[a,a-Z*.023,ps[5]-Z*.017,ps[6]],.0047,7)
    def roof(u,t):
        p=windshield((u+1)*.5,1)
        a=abs(u)
        end=V((u*(width+.016),apex-(.091 if willys else .112)*a**4,DB-(.09 if willys else .012)))
        # Round the header into the roof and crown the steel above the glass.
        # Match the tangent at the door jamb. The pressed steel carries
        # one continuous crown from the windshield to the rear panes.
        q=p.lerp(end,t)
        q.x+=u*.023*sin(pi*t)
        if willys:
            # Put the crest ahead of the pillar. Carry its slope through
            # the joint with the rear pressing without changing overall height.
            q.y=end.y-((end.y-p.y)*(1-t/.71)**2 if t<.71 else .022*((t-.71)/.29)**2)
        else:
            q.y=lerp(p.y,end.y,1-(1-t)**3.6)-.012*t**4
        return q
    def rear(u,t):
        p=roof(u,1)
        end=V((u*abs(side(1,Rear,Belt+.026).x),Belt+.098-.072*u**4,Rear))
        a=abs(u)
        # The crown turns down behind the door before blending into the deck.
        f=clamp((t-.036)/.724 if willys else (t-.110)/.806)
        b=(.301*t+.699*smooth(f)) if willys else (.147*t+.213*t*t+.640*smooth(f))
        q=p.lerp(end,t)
        q.y=lerp(p.y,end.y,b)
        q.x+=.011*u*sin(pi*t)
        return q
    with group("Top"):
        xs=rng(-1,1,38);ts=rng(0,1,28)
        grid("Roof",[[roof(x,t) for x in xs] for t in ts],Y)
        grid("Cabin",[[roof(x,t)-Y*.023 for x in xs[::2]] for t in ts[::2]],-Y)
        for t in [.048,.376,.704]:
            pipe("Cabin",[roof(x,t)-Y*.024 for x in xs],.006,7)
    def curved_corner(u,v,bottom,top):
        # Project each corner onto a rounded power curve. The rolled steel
        # around the glass has a larger radius at the top than at the sill.
        x,y=u*2-1,v*2-1
        k=lerp(bottom,top,smooth(v))
        r=(1+abs(x*y)**k)**(-1/k)
        return .5+.5*x*r,.5+.5*y*r
    for s in (-1,1):
        n=X*s
        # Deck glass follows the tumblehome and leaves a steel center post.
        def upper_back(x,t):return rear(s*x,t)
        def back_cut(x,t):
            k=x*2-1
            lo=.217+.021*(1-x)**4+.092*x**2
            hi=.597-.026*x**4
            return .024+x*(.611 if willys else .677),lerp(lo,hi,t)+(.056*(1-t)**3-.029*t**5)*abs(k)**8
        vintage_glazing(upper_back,back_cut,V((0,.625,.781)),"Top","Windshield",not willys)
        def door(u,v):
            u=.006+u*(.982 if willys else .988)
            v*=.938 if willys else .947
            a=side(s,lerp(DA,DB,u),Belt+.026)
            p=a.lerp(roof(s,u),v)
            p.x+=s*.009*sin(pi*v)
            return p
        def door_cut(u,v):
            k=u*2-1
            u,v=curved_corner(u,v,7,3.17 if willys else 5.9)
            inset=.079+.026*v**2
            aft=.067+(.094*v**3 if willys else .012*v)
            if willys:return inset+u*(1-inset-aft),.076+.844*v
            return inset+u*(1-inset-aft),.105+.762*v
        name=vintage_door(s)
        pane=vintage_glazing(door,door_cut,n,name,bright=False)
        with group(name):
            if not willys:
                zbar=pane(.314,0).z
                path=[]
                for v in rng(0,1,14):
                    # The rounded corner distorts the glass parameter. Hold
                    # the divider at one station from sill to upper channel.
                    lo,hi=0,1
                    for _ in range(12):
                        u=(lo+hi)*.5
                        if pane(u,v).z<zbar:lo=u
                        else:hi=u
                    path.append(pane(u,v))
                pipe('Seal',path,.009,8)
                path=[p+n*.005 for p in path]
                pipe('Nickel',path,.0072,7)
                line("Chrome",path[2],path[2]-Z*.043,.0052,7)
            for u in [0,1]:
                edge=[door(u,v) for v in rng(0,1,16)]
                pipe('Seal',edge,.0034,6)
                grid("Paint",[[p,p-n*.024] for p in edge],Z if u else -Z)
        def quarter(u,v):
            p=rear(s,u)
            return side(s,lerp(DB,Rear,u),Belt+.026).lerp(p,v)+n*.009*sin(pi*v)*(1-u)
        if willys:
            with group('Top'):
                grid("Roof",[[quarter(u,v) for v in rng(0,1,16)] for u in ts],n)
        else:
            # Finish the window surround before the rear panel tapers to a
            # point at the deck. This keeps the rolled corners from folding.
            split=.55
            def quarter_cut(u,v):
                u,v=curved_corner(u,v,6.2,5.3-1.8*u)
                x=.045+.419*u-.059*v**2*u**2
                return x/split,.105+(.748-.047*u*u)*v
            vintage_glazing(lambda u,v:quarter(u*split,v),quarter_cut,n,'Top')
            with group('Top'):
                grid('Roof',[[quarter(u,v) for v in rng(0,1,14)] for u in rng(split,1,14)],n)
        with group('Top'):
            # Seat the leading sash against a recessed rubber return at the
            # windshield post. The door carries its own outer bead.
            post=[windshield((s+1)*.5,v) for v in rng(0,1,14)]
            grid('Seal',[[p,p-n*.034,p-n*.034+Z*.016] for p in post],n+Z)
            # Return the fixed pillar behind the moving sash. Keep the seal
            # inboard of the 24 mm door flange through the full rear rake.
            jamb=[quarter(0,v) for v in rng(0,1,16)]
            grid('Roof',[[p,p-n*.035] for p in jamb],-Z)
            grid('Seal',[[p-n*.035,p-n*.035-Z*.025] for p in jamb],n)
            ps=[roof(s,t) for t in ts]+[rear(s,t) for t in ts[1:-1]]
            pipe("Roof",[p+n*.003 for p in ps],.012,8)
            pipe("Seal",[p+n*.007-Y*.011 for p in ps],.0034,6)
            pipe("Cabin",[p-n*.019-Y*.017 for p in ps],.016,7)
    return windshield


def early_frame(pickup56=False):
    # Bend the rails around the engine mounts, the spring eyes and the two
    # exhaust paths. Keep the outside edges inside the forward shackles.
    begin,end=(Zf-.752,Zf+3.731) if pickup56 else (F+.18,Rr-.18) if rod else (F+.318,Rr-.287)
    # Front spindle offsets, rail spacing and section center heights. The
    # narrow sections clear the exhaust manifolds, spring cups and steering.
    if pickup56:
        stations=[(-.752,.371,.494),(-.621,.418,.537),(-.545,.449,.537),
                  (-.45,.45,.496),(-.284,.447,.489),(-.239,.463,.495),
                  (-.139,.505,.578),(-.048,.495,.579),(.052,.495,.559),(.166,.487,.529),
                  (.315,.487,.516),(.356,.484,.514),(.445,.409,.498),
                  (.607,.344,.468),(.759,.309,.463)]
    elif rod:
        stations=[(-.39,.359,.468),(-.077,.359,.481),(.14,.398,.481),
                  (.247,.398,.457),(.445,.398,.449),(.574,.417,.424),
                  (.709,.466,.381),(.774,.504,.348)]
    elif model=='deluxe':
        stations=[(-.46,.395,.448),(-.221,.397,.446),(-.139,.41,.448),(-.084,.424,.488),
                  (.013,.445,.524),(.128,.439,.502),(.273,.431,.473),
                  (.492,.43,.43),(.615,.475,.414),(.764,.528,.352)]
    else:
        stations=[(-.463,.392,.445),(-.224,.395,.437),(-.126,.409,.447),(-.079,.408,.535),
                  (-.043,.385,.569),(.012,.388,.599),(.118,.444,.534),
                  (.171,.439,.516),(.267,.431,.479),(.492,.43,.434),
                  (.615,.45,.408),(.764,.528,.352)]
    def rail(z):
        arch=smooth((z-Zr+.935)/.612)
        cross=smooth((z-Zf-.238)/.507)*(1-arch)
        nose=1-smooth((z-Zf-.075)/.247)
        rise=smooth((z-Zr+.478)/.36)
        tail=smooth((z-Zr-.105)/.277)
        if pickup56:
            x=.309+.038*nose
            h=.402+.013*arch+.082*rise+.036*tail
        else:
            x=lerp(.342,.273,arch)+(.163 if rod else .191)*cross
            h=.408+.036*nose-.109*smooth((cross-.833)/.167)
            h+=.092*rise-.066*tail
        d=z-Zf
        for (a,l1,h1),(b,l2,h2) in zip(stations,stations[1:]):
            if d>b:continue
            f=clamp((d-a)/(b-a))
            return lerp(l1,l2,f),lerp(h1,h2,f)-profile(z)[1]*.5
        return x,h
    def profile(z):
        width,height=(.044,.069) if pickup56 else (.039,.08) if rod else (.028,.062)
        if pickup56:width-=.020*smooth((.102-abs(z-Zf))/.057)
        t=smooth((z-Zf-.49)/.253)
        return lerp(width,.073 if pickup56 else .066,t),lerp(height,.122 if pickup56 else .098,t)
    zs=sorted(set(rng(begin,end,96)+[Zf+d for d,_,_ in stations if begin<Zf+d<end]))
    for s in (-1,1):
        def ring(z):
            w,h=rail(z)
            width,height=profile(z)
            return [V((s*w+dx,h+height*.5+dy,z)) for dx,dy in rect(width,height,.008,3)]
        grid("Iron",[ring(z) for z in zs],loop=True)
        for z in (begin,end):
            plate("Iron",ring(z),Z*copysign(1,z))
        if pickup56:
            for top in (False,True):
                def lip(z):
                    width,height=profile(z)
                    w,h=rail(z)
                    h+=height-.007 if top else .007
                    return [V((s*w+dx,h+dy,z)) for dx,dy in rect(width+.006,.014,.004,2)]
                grid("Iron",[lip(z) for z in zs],loop=True)
        suspension_mounts(s,rail)
    # The F-100's middle crossmembers arch over the drive shaft and yoke.
    for z in ([Zf+d for d in (-.707,1.671,2.218,3.463)] if pickup56 else [F+(.235 if rod else .342)]):
        w,h=rail(z)
        def brace(x):
            y=h+profile(z)[1]*.484
            if z<Zf and not rod and not pickup56:
                y=lerp(.277,y,smooth((abs(x)-w+.036)/.036))
            if pickup56 and z>Zf and z<Zr:
                y=lerp(.581,y,smooth((abs(x)-.122)/.132))
            return [V((x,y+dy,z+dz)) for dy,dz in rect(.063,.077,.006,3)]
        grid("Iron",[brace(x) for x in rng(-w,w,26)],loop=True)

def vintage_scoop(roof,half=.192,depth=.109,bars=4):
    # The optional intake seats on the actual hood crown. On earlier cars
    # there is ample headroom even with a blower, so the liner stays intact.
    with group('Scoop',coachwork.pivots['Hood'],'Hood'):
        def foot(u,t):
            z=lerp(.322,.754,t)
            x=u*half*(1-.171*t)
            return roof(asin(x/abs(roof(1,z).x))*2/pi,z)
        def surface(u,t):
            crown=sqrt(max(0,1-abs(u)**7))
            rise=depth*(1-smooth((t-.073)/.927))
            return foot(u,t)+Y*((rise+.002)*crown-.002)
        us=[-cos(a) for a in rng(0,pi,36)]
        ts=rng(0,1,28)
        grid('Paint',[[surface(u,t) for u in us] for t in ts],Y)
        for side in (-1,1):
            pipe('Paint',[surface(side,t)+Y*.003 for t in ts[:-1]],.004,6)

        # Roll the mouth around a recessed grille. The blades terminate in
        # the side returns and follow the curve of the leading edge.
        def face(u,v,d=0):
            p=surface(u,0)
            p.y=lerp(foot(u,0).y-.001,p.y,v)
            return p+Z*d
        lo,hi=.152,.868
        vs=rng(lo,hi,8)
        for a,b in ((0,lo),(hi,1)):
            grid('Paint',[[face(u,v) for u in us] for v in (a,b)],-Z)
        for s in (-1,1):
            grid('Paint',[[face(s*u,v) for u in rng(.866,1,7)] for v in vs],-Z)
        pipe('Paint',[surface(u,0) for u in us],.0063,8)
        us=rng(-.866,.866,32)
        for v in (lo,hi):
            grid('Paint',[[face(u,v,d) for u in us] for d in (0,.017)],Y if v==lo else -Y)
        for s in (-1,1):
            grid('Paint',[[face(s*.866,v,d) for v in vs] for d in (0,.017)],-X*s)
        grid('Shadow',[[face(u,v,.017) for u in us] for v in vs],-Z)
        for i in range(bars):
            v=lerp(lo,hi,(i+1)/(bars+1))
            grid('Nickel',[[face(u,v+a,d) for u in us] for a,d in (
                (-.031,.017),(-.019,.005),(.014,.004),(.034,.006),(.04,.017))],-Z)


def vintage_liner(roof,xs,ts,depth):
    # A hem around all four sides joins the panel to its inner sheet. The
    # two shallow folded ribs follow the hood and leave the hinge line clear.
    def inner(u,t):
        p=roof(u,t)-Y*depth
        p.x*=.964
        p.z+=.022*(1-t)**7-.012*t**8
        return p
    rows=[[inner(u,t) for u in xs] for t in ts]
    grid('Black',rows,-Y)
    for j in (0,-1):
        s=xs[j]
        grid('Paint',[[roof(s,t),r[j]] for t,r in zip(ts,rows)],s*X)
        grid('Paint',[[roof(u,ts[j]),p] for u,p in zip(xs,rows[j])],s*Z)
    # Rolled reinforcing channels on the underside of the cover.
    for t in (.125,.844):
        grid('Paint',[[inner(u,t+v)-Y*h for v,h in (
            (-.021,-.002),(-.016,.004),(-.011,.013),(.011,.013),(.016,.004),(.021,-.002))]
            for u in rng(-.831,.831,42)],-Y)
        for side in (-1,1):
            screw('Nickel',inner(.772*side,t)-Y*.013,-Y,.006,.005)


def early_bumper(sign):
    # A pressed steel blade rolls away around each fender and sits on two irons.
    # The Model A uses two narrow bars with bolt-on center and end clamps.
    pickup=model=='pickup'
    deluxe=model=='deluxe'
    width=W*(.465 if not rod else .473 if sign<0 else .406)
    base=.339 if not rod else .431 if pickup else .368
    if sign>0:base=.441
    depth=.156 if not rod else .097
    n=Z*sign
    def face(u):
        return V((width*u,base+.016*u**4,sign*(Rr-.064-depth*(.52*u*u+.48*u**12))))
    split=pickup and sign>0
    segments=[rng(-1,-.439,18),rng(.439,1,18)] if split else [rng(-1,1,64)]
    for off in ([-.045,.045] if pickup else [0]):
        def blade(u,t):
            p=face(u)
            r=(.028 if pickup else .053)*(1-.27*u**10)
            return p+Y*(off+r*sin(t))+n*(.022*cos(t)+.003)
        for us in segments:
            grid('Chrome',[[blade(u,t) for t in rng(0,tau,16)[:-1]] for u in us],n,loop=True)
            for u,normal in [(us[0],-X),(us[-1],X)]:
                plate('Polish',[blade(u,t) for t in rng(0,tau,16)[:-1]],normal)
    for s in [-1,1]:
        center=face(s*(.683 if split else .397))
        end=V((s*(.342 if sign<0 else .273),.487,sign*(Rr-(.309 if rod else .377))))
        pad=center-n*.069
        if sign<0 and not rod:
            pad=V((s*.416,.327,F+.263))
            end=V((s*.393,.449,F+.377))
        hose("Iron",[center-n*.008,pad,end+Z*sign*.041,end],.021,8)
        for u in ([.683] if split or pickup else [.397,.844]):
            p=face(s*u)+n*.026
            if pickup:
                ball("Chrome",p,(.027,.081,.022),16,9)
                ball("Blue",p+n*.008,(.022,.072,.019),16,9)
                box("Nickel",p+n*.024,(.054,.027,.009),.004)
                screw("Nickel",p+n*.028,n,.006)
            else:
                ball("Polish",p,(.011,.011,.005),12,6)
        if deluxe:
            ball("Chrome",center+n*.022,(.032,.129,.038),20,12)
            # Slotted caps above each bumper end.
            p=face(s*.947)+Y*.067
            box("Polish",p,(.126,.081,.061),.023,radius=.031,steps=5)
            for j in [-1,0,1]:
                line("Nickel",p+V((-.048,.016*j,sign*.031)),p+V((.048,.016*j,sign*.031)),.0042,6)
    if deluxe:
        bridge=[face(u)+Y*dy+n*.022 for u,dy in [(0,.167),(.227,.163),(.361,.151),(.394,.123),(.397,.057)]]
        pipe("Chrome",spline([V((-p.x,p.y,p.z)) for p in bridge[:0:-1]]+bridge,5),.014,8)
    if not (deluxe and sign==1):
        p=face(0)+n*.049+Y*(.023 if not rod else .036)
        if rod and sign<0:
            p=V((0,.766 if pickup else .529,F+.103))
        if split:
            p=V((-.505,.454,Rr-.015))
        license_panel(p,sign)
        box("Iron",p-n*.037,(.161,.082,.066),.009)

def running_board(s,floor,z1,z2):
    x1=.602 if rod else hw*.84
    x2=W*.492
    y=floor-.046
    mid=(z1+z2)*.5
    box("Black",(s*(x1+x2)/2,y,mid),(x2-x1,.059,z2-z1),.019)
    for i,x in enumerate(rng(x1+.048,x2-.038,12)):
        line("Satin" if i%4==0 else "Tyre",(s*x,y+.029,z1+.016),(s*x,y+.029,z2-.016),.0038,6)
    if rod:
        line("Nickel",(s*x2,y+.013,z1+.011),(s*x2,y+.013,z2-.011),.008,7)
    for z in [z1+.193,z2-.193]:
        brace=.601 if rod else .579
        box("Iron",(s*(brace+x2-.032)*.5,y-.029,z),(x2-.032-brace,.033,.061),.007)

def coupe_hood(side,windshield,willys):
    # A high, broad crown turns through a quarter round into the nose face.
    # Keep the cowl full width where the dash meets the upper firewall.
    half=.398 if willys else .387
    setback=.122 if willys else .144
    junction=early_seam()
    def plan(u):
        return F+(.126 if willys else .153)+setback*abs(u)**(1.6 if willys else 1.12)
    def leading(u):
        y=Belt-(.397 if willys else .292)+(.209*abs(u)**1.34 if willys else .039*u*u+.073*abs(u)**5)
        return V((half*u,y,plan(u)))
    def width(t):
        return lerp(half,abs(side(1,junction,Belt+.026).x),t+.106*sin(pi*t))
    def crown(t,u):
        x=sin(u*pi*.5)
        z=lerp(plan(x)+.108,junction-.004,t)
        drop=.123-.071*smooth((t-.601)/.269)
        y=Belt+.078+.018*sin(t*pi)-.052*(1-t)**6-drop*(1-cos(pi*.5*u))
        return V((x*width(t),y,z))
    def face(t,u):
        p=leading(sin(u*pi*.5))
        a=crown(0,u)
        return V((p.x,lerp(p.y,a.y,sin(t*pi*.5)),lerp(p.z,a.z,1-cos(t*pi*.5))))
    def hip(s,t):
        p=crown(t,s)
        return V((p.x,lerp(leading(s).y,Belt-.054,t**6),p.z))
    def wall(s,t,v):
        p=hip(s,t).lerp(crown(t,s),v)
        return p+X*s*(.009*sin(pi*v)*sin(pi*t))
    xs=rng(-1,1,42)
    ts=rng(0,1,35)
    vs=rng(0,1,10)
    with group("Hood",(0,Belt-.021,hoodend)):
        grid("Paint",[[crown(t,x) for x in xs] for t in ts],Y)
        vintage_liner(lambda u,t:crown(t,u),xs,ts,.018)
        grid("Paint",[[face(t,x) for x in xs] for t in vs],-Z)
        pipe("Shadow",[leading(sin(x*pi*.5)) for x in xs],.0037,6)
        for s in (-1,1):
            grid("Paint",[[wall(s,t,v) for v in vs] for t in ts],X*s)
            grid("Paint",[[face(t,s),V((s*half,leading(s).y,face(t,s).z))] for t in vs],X*s)
            edge=[leading(s),hip(s,0)]+[hip(s,t) for t in ts[1:]]
            pipe("Seal",edge,.0041,6)
            grid("Paint",[[p,p-X*s*.017+Y*.009] for p in edge],-Y)
            # A tapered flash ends just short of the cowl molding.
            def flash(t):
                h=Belt-.036-.039*(1-t)**2
                v=(h-hip(s,t).y)/(crown(t,s).y-hip(s,t).y)
                if v>1:
                    f=(h-crown(t,s).y)/(crown(t,0).y-crown(t,s).y)
                    return crown(t,s*acos(clamp(f))*2/pi)+X*s*.003
                return wall(s,t,v)+X*s*.003
            path=[flash(t) for t in rng(.023,1,46)]
            rows=[]
            for j,p in enumerate(path):
                r=(.011 if not willys else .008)*min(1,(j+1)/6)
                rows.append([p+X*s*(.006*cos(a))+Y*r*sin(a) for a in rng(0,tau,9)[:-1]])
            grid("Chrome",rows,X*s,loop=True)
    with group("HoodDetails",coachwork.pivots["Hood"],"Hood"):
        line("Chrome",leading(0)+Y*.004,face(.056,0)-Z*.004,.0073)
        pipe("Chrome",[face(t,0)-Z*.003+Y*(.004 if not t else 0) for t in vs]+[crown(t,0)+Y*.003 for t in ts[1:]],.0065,8)
        if not willys:
            p=crown(.053,0)
            ball("Chrome",p+Y*.021,(.012,.017,.144),24,10)
            ball("Polish",p+Y*.028-Z*.088,(.016,.019,.039),18,9)
            ball("Red",leading(0)+Y*.019-Z*.007,(.013,.017,.008),12,8)
    node("HoodAxis",crown(1,0)+Y*.007)
    vintage_scoop(lambda u,t:crown(t,u))
    with group("Cowl"):
        row=[]
        for u in xs:
            x=sin(u*pi*.5)
            row.append(windshield((x+1)*.5,0))
        rim=[crown(1,u)+Z*.005 for u in xs]
        grid("Paint",[rim,row],Y)
        grid("Paint",[rim,[p-Y*.019 for p in rim]],-Z)
        pipe("Seal",[p-Z*.002-Y*.002 for p in rim],.003,6)
    with group("Fenders"):
        # The hood sides stop at the reveal. The panels underneath remain fixed.
        for s in (-1,1):
            lip=[p-Y*.004 for p in [leading(s)]+[hip(s,t) for t in rng(0,1,116)]]
            def skirt(p,v):
                q=side(s,junction,lerp(splash_height(p.z),p.y,v))
                w=abs(p.x)+(abs(q.x)-abs(hip(s,1).x))*smooth((p.z-junction+.565)/.565)
                # The inner fender tucks above and behind the turned tire.
                clear=W*.5-.445
                inner=clamp((.879-q.y)/.153)
                w=lerp(w,min(w,clear),inner*smooth((.458-abs(p.z-Zf))/.096))
                d=p.z-Zf
                w=max(w,.398+.044*smooth((d+.24)/.117))
                room=smooth((d-.338)/.147)*smooth((q.y-.444)/.148)
                w=lerp(w,max(w,.586),room)
                w=lerp(w,min(w,.441),smooth((.209-abs(d+.025))/.085))
                if s>0:
                    shelf=smooth((d+.404)/.057)*smooth((-.106-d)/.021)
                    tray=.443+.024*smooth((q.y-.449)/.023)+.006*smooth((d+(.191 if willys else .223))/.018)
                    tray=max(tray,.443+.042*smooth((q.y-.516)/.115))
                    w=lerp(w,tray,shelf)
                # Turn back out into the lip above the engine accessories.
                w=lerp(w,abs(p.x),smooth((q.y-.793)/max(.044,p.y-.793)))
                return V((s*w,q.y,p.z))
            grid("Paint",[[skirt(p,v) for v in rng(0,1,24)] for p in lip],s*X)
            pipe("Paint",[p-Y*.007 for p in lip],.006,7)
    with group("Nose"):
        def apron(u,v):
            p=leading(u)
            p.y=lerp(.255+.132*smooth((abs(u)-.66)/.207),p.y-.0045,v)
            p.z+=.056*(1-v)**4
            return p
        grid("Paint",[[apron(u,v) for u in xs] for v in vs],-Z)
        grid("Black",[[apron(u,1),apron(u,1)+Z*.011] for u in xs],Y)
        if willys:
            def grille(u,v):
                w=.377-.039*abs(2*v-1)**6
                h=.123-.012*u*u-.026*u**14
                x=u*w
                return V((x,.54+(2*v-1)*h,plan(x/half)-.011-.014*sin(v*pi)))
            grid("Shadow",[[grille(u,v) for u in xs] for v in vs],-Z)
            path=([grille(u,0) for u in xs[:-1]]+[grille(1,v) for v in vs[:-1]]+
                  [grille(u,1) for u in xs[:0:-1]]+[grille(-1,v) for v in vs[:0:-1]])
            pipe("Chrome",path,.0104,8,True)
            # The 1941 grille has one bank of fine vertical teeth. The
            # wider center band arrived on the following model year.
            for u in rng(-.973,.973,45):
                edge=[grille(u,v)-Z*.006 for v in vs]
                pipe("Nickel",edge,.0048,6)
                pipe("Polish",[p-Z*.004 for p in edge],.0023,5)
        else:
            # The De Luxe grille has a projecting center overhanging two
            # recessed side banks. Each slat follows the fold of the nose.
            for s in [-1,1]:
                def grille(u,t,center):
                    join=.434+.221*t**1.8
                    x=lerp(0,join,u) if center else lerp(join,1,u)
                    x*=.814+.186*t**1.75
                    y=lerp(.264+.048*x,leading(s*x).y-.017,t)
                    z=plan(s*x)-.021-.042*(1-x)**4+.037*(1-t)**5
                    if center:z-=.032
                    return V((s*half*x,y,z))
                for center in [False,True]:
                    us=rng(0,1,10)
                    def bank(u,t):return grille(u,t,center)
                    grid("Shadow",[[bank(u,v) for u in us] for v in vs],-Z)
                    for t in rng(0,1,39 if center else 28):
                        pipe("Polish" if center else "Iron",[bank(u,t)-Z*.006 for u in us],.0044,6)
                    for v in [0,1]:
                        pipe("Chrome",[bank(u,v)-Z*.009 for u in us],.008,7)
                    pipe("Chrome",[bank(1,t)-Z*.009 for t in vs],.0093,7)
                    if center:
                        if s<0:pipe("Chrome",[bank(0,t)-Z*.009 for t in vs],.013,8)
                    else:
                        grid("Nickel",[[bank(0,t),grille(1,t,True)] for t in vs],X*s)
                        pipe("Chrome",[bank(u,.517)-Z*.011 for u in us],.0113,8)
        early_bumper(-1)

def coupe_wings(side,willys,floor):
    for s in (-1,1):
        out=X*s
        for frontax in [True,False]:
            center=Zf if frontax else Zr
            peak=center-(.064 if frontax else .017)
            first=F+(.209 if willys else .228) if frontax else max(DB+.037,Zr-.631)
            end=min(DA-.021,Zf+.869) if frontax else Rr-.164
            inside=.405 if frontax else .526
            def opening(z):
                if not frontax:return .497+.037*smooth((z-Zr-.283)/.137)
                d=z-Zf
                # The tray sits behind the radiator. The master cylinder
                # and loom occupy the rear return on the opposite side.
                tray=.076*smooth((d+.407)/.055)*smooth((-.103-d)/.022) if s>0 else 0
                return inside+tray+.162*smooth((d-.334)/.177)
            def section(z):
                a=clamp(abs(z-peak)/((peak-first) if z<peak else (end-peak)))
                # Different end radii keep the two wings distinct in profile.
                if frontax:
                    base=.639 if z<peak else floor-.011
                    highest=T*(1.359 if willys else 1.356)
                    fall=sqrt(max(0,1-a*a)) if z<peak else max(0,1-a**2.59)**.611
                else:
                    base=floor-.015 if z<peak else .323
                    highest=T*(1.374 if willys else 1.338)
                    fall=sqrt(max(0,1-a**2.363)) if z<peak else (1-a**1.84)**.816
                h=lerp(base,highest,fall)
                outer=W*.497-(.124 if frontax else .094)*a**4-.041*a**12
                bottom=floor-.017 if z<Zr else .303
                gap=.051 if frontax else .044
                d=abs(z-center)
                r=T*.5+gap
                if d<=r:
                    hole=T*.5+.009+sqrt(max(0,r*r-d*d))
                else:
                    hole=lerp(T*.5+.009,bottom,smooth((d-r)/.033))
                return max(h,hole+.044),outer,hole
            def wing(z,u):
                h,outer,hole=section(z)
                # Roll over the tire and continue almost vertically to its lip.
                r=min(.21 if frontax else .165,(h-hole)*.733)
                if u<=1:
                    a=sin(u*pi*.5)
                    x=lerp(opening(z),outer,a)
                    y=h-r*(1-cos(u*pi*.5))-.064*(1-a)**2
                else:
                    a=u-1
                    x=outer-.017*a*a
                    y=lerp(h-r,hole,a)
                if frontax:
                    # The inboard return clears the hot pipe behind the axle.
                    y=max(y,.394-.109*smooth((x-.471)/.151))
                    # Roll the inner shoulder down beneath the opening hood.
                    y-=(.068 if willys else .047)*smooth((y-.768)/.132)*(1-smooth((x-.554)/.158))
                elif z<Zr:
                    y=max(y,.489-.186*smooth((x-.649)/.089))
                return V((s*x,y,z))
            def outer_skin(x,z):
                _,width,_=section(z)
                x0=opening(z)
                return wing(z,2*asin(clamp((x-x0)/(width-x0)))/pi)
            with group("Fenders"):
                zs=sorted(set([peak+(peak-first)*sin(a) for a in rng(-pi/2,0,44)]+
                              [peak+(end-peak)*sin(a) for a in rng(0,pi/2,55)]+
                              [center+d*(T*.5+k) for d in [-1,1] for k in [.037,.043,.044,.048,.051,.055,.061,.074,.084]]))
                us=rng(0,1,15)+rng(1,2,7)[1:]
                grid("Paint",[[wing(z,u) for u in us] for z in zs],Y+out)
                grid("Black",[[wing(z,2),wing(z,2)-out*(.047 if frontax else .041)+Y*.017] for z in zs],-Y)
                if not frontax:
                    grid("Shadow",[[V((s*opening(z),y,z)) for y in [.491,wing(z,0).y]] for z in zs],out)
                pipe("Paint",[wing(z,2) for z in zs],.0117,8)
                for z,normal in [(first,-Z),(end,Z)]:
                    border=[wing(z,u) for u in us]
                    def bottom(x):
                        if frontax:return max(floor-.017,.392-.109*smooth((abs(x)-.471)/.151))
                        return (.489-.167*smooth((abs(x)-.649)/.089)) if z<Zr else floor-.017
                    grid("Paint",[[p,V((p.x,bottom(p.x),z))] for p in border],normal)
                # Long inboard seams mark the bolt-on fenders.
                if frontax:
                    ps=[]
                    for z in zs:
                        a=smooth((z-(F+.257))/(early_seam()-F-.257))
                        p=outer_skin(lerp(.407,hw*.865,a),z)
                        if p.y>Belt-.221:ps.append(p)
                    if len(ps)>1:pipe("Seal",ps,.0031,6)
                if not frontax and not willys:
                    # Twin chevrons follow the fender at the point it turns down.
                    z=lerp(peak,end,.757)
                    x=W*.406
                    def lens(u,v):
                        q=z+.044*v-.017*abs(u)
                        p=outer_skin(x+u*.054,q)
                        return p+Y*.012
                    xs=rng(-1,1,12)
                    with group('Tail'):
                        for mat,low,high,offset in [('Chrome',-1,1,0),('Brake',-.83,.84,.005),
                                                    ('Ruby',-.718,-.117,.008),('Ruby',.118,.722,.008)]:
                            grid(mat,[[lens(u if not offset else u*.894,v)+Y*offset for u in xs] for v in rng(low,high,3)],Y+Z)
                        for v in [-1,0,1]:
                            pipe("Polish",[lens(u,v)+Y*.009 for u in xs],.0051,6)
                        for u in [-1,1]:
                            pipe("Chrome",[lens(u,v)+Y*.006 for v in rng(-1,1,8)],.0055,6)
                        vintage_light(s,lens(0,0)+Y*.018)
                if not frontax and s<0:
                    p=outer_skin(W*.421,lerp(peak,end,.574))
                    n=V((-.471,.621,.381)).normalized()
                    cyl("Seal",p,n,.053,.017,24,.004)
                    cyl("Chrome",p+n*.016,n,.045,.023,24,.009)
            if frontax:
                # Blended nacelles, asymmetric chrome surround and separate parking glass.
                with group("Fenders"):
                    c=V((s*W*(.392 if willys else .371),.745 if willys else .734,F+(.214 if willys else .215)))
                    def ring(t,x,y,z,rise=0):
                        return c+V((x*cos(t)*(1+.089*sin(t)),rise+y*sin(t),z))
                    angles=rng(0,tau,36)[:-1]
                    profiles=[(.106,.108,-.011,0),(.116,.126,.009,0),(.127,.142,.038,-.006),
                              (.143,.154,.099,.002),(.149,.141,.157,.032),(.153,.111,.225,.044)]
                    grid("Paint",[[ring(t,*row) for t in angles] for row in profiles],-Z,loop=True)
                    if not willys:
                        profiles=[(.107,.114,-.022,0),(.121,.15,-.018,.011),(.126,.156,.022,.014),
                                  (.135,.169,.066,.016),(.129,.161,.122,.022)]
                        grid("Chrome",[[ring(t,*a) for t in angles] for a in profiles],-Z,loop=True)
                        pipe("Polish",[ring(t,.12,.148,-.021,.011) for t in angles],.0054,7,True)
                        # The parking lens sits in a ribbed cap above the headlight.
                        cap=c-Z*.025+Y*.132
                        box("Polish",cap+Z*.009,(.087,.054,.026),.006,radius=.012,steps=4)
                        box("Lens",cap-Z*.006,(.074,.043,.009),.003,radius=.009,steps=4)
                        rim("Chrome",cap-Z*.01,-Z,.076,.044,.009,.0025,5)
                        for dy in [-.012,-.006,0,.006,.012]:
                            line("Chrome",cap+V((-.037,dy,-.011)),cap+V((.037,dy,-.011)),.001,5)
                    headlight(c-Z*.013,.096)
                    if willys:
                        ball("Polish",c-Y*.105,(.021,.028,.016),14,8)
        if not willys:
            with group("Sills"):
                running_board(s,floor,Zf+.524,Zr-.542)

def early_deck(side,willys=False):
    # Sample the lid and its cut from one continuous deck, including the
    # quarter panels beyond the jamb. The inner stamping stays with the lid.
    z1=Rear
    z2=Rr-(.179 if rod else .144)
    w1=abs(side(1,Rear,Belt+.026).x)
    def deck(u,t):
        w=w1-(.107 if not rod else .047)*t*t
        y=lerp(Belt+(.053 if rod else .098),.541 if rod else .389,t**2.27)
        y-=(.027 if rod else .072)*u**4+.009*t*u*u
        return V((w*u,y,lerp(z1,z2,t)-.087*u*u*t**4))
    def cut(x,v):
        w=.891-.054*v-.068*v**7
        start=(.211 if rod else .044)+.024*x**8
        end=.907-.069*x*x-.046*x**8
        return w*x,lerp(start,end,v)
    def lid(x,v):return deck(*cut(x*.993,.005+.99*v))
    xs=rng(-1,1,34)
    vs=rng(0,1,32)
    def perimeter(fn):
        return ([fn(x,0) for x in xs[:-1]]+[fn(1,t) for t in vs[:-1]]+
                [fn(x,1) for x in xs[:0:-1]]+[fn(-1,t) for t in vs[:0:-1]])
    edge=perimeter(lid)
    axis=lid(0,0)+Y*.006-Z*.003
    with group('Trunk',axis):
        grid('Paint',[[lid(x,v) for x in xs] for v in vs],Y+Z)
        def inside(p):
            return p-X*(p.x*.013)-Y*.016-Z*(.015*smooth((p.z-axis.z)/.214))
        grid('Black',[[inside(lid(x,v)) for x in xs[::2]] for v in vs[::2]],-Y-Z)
        grid("Paint",[edge,[inside(p) for p in edge]],Z,loop=True)
        for q in [-1,1]:
            p=lid(q*.553,.12)
            hinge=axis+V((p.x,-.027,.028))
            hose("Satin",[hinge,hinge+Z*.043-Y*.014,p-Z*.019-Y*.042,p-Y*.016],.0101,8)
            cyl("Nickel",hinge,X,.014,.036,14,.004)
            pipe("Paint",[inside(lid(q*.736,v)) for v in vs[1:-2]],.014,7)
            for v in [.154,.823]:
                pipe("Paint",[inside(lid(x*.736,v)) for x in xs],.013,7)
        if model=='deluxe':
            p=lid(0,.799)
            q=p+Z*.067+Y*.029
            box("Iron",p+Z*.022,(.211,.078,.085),.012)
            license_panel(q,1)
            ball("Chrome",lid(0,.924)+Z*.022,(.021,.074,.037),18,10,R('X',-.516))
        else:
            p=lid(0,.819)
            ball("Paint",p+Z*.019,(.047,.032,.039),18,9)
            cyl("Chrome",p+Y*.022+Z*.036,Z,.013,.051,18,.004)
            hose("Chrome",[p+Y*.021+Z*.063+X*i+Y*(.011*(1-(i/.106)**2)) for i in [-.106,0,.106]],.011)
    with group('Tail'):
        outer=perimeter(lambda x,t:V((x,t,0)))
        inner=perimeter(lambda x,t:V((*cut(x,t),0)))
        def surround(a,b,t):
            p=a.lerp(b,t)
            return deck(p.x,p.y)
        grid("Paint",[[surround(a,b,t) for a,b in zip(inner,outer)] for t in rng(0,1,10)],Y+Z,loop=True)
        pipe("Shadow",edge,.0043,7,True)
        pipe("Seal",[p-Y*.018-Z*.011 for p in edge],.0113,8,True)
        def lower_edge(x):
            p=deck(x,1)
            p.y=.302+.089*exp(-((abs(p.x)-.461)/.095)**4)
            return p-Z*.022
        grid("Paint",[[deck(x,1),lower_edge(x)] for x in xs],Z)
        for s in [-1,1]:
            def quarter(t,v):
                p=deck(s,t)
                span=.551 if rod else .522
                sill=.308+.211*smooth((span-abs(p.z-Zr))/.249)
                p.y=lerp(sill,p.y,v)
                q=side(s,p.z,p.y)
                p.x+=(q.x-side(s,p.z,Belt+.026).x)*(1-t**5)
                if rod:
                    # The inner quarter tucks up inside the rear wheel arch.
                    rise=T*.5+.089+sqrt(max(0,(T*.5+.051)**2-(p.z-Zr)**2))
                    well=smooth((rise-p.y)/.045)*smooth((.476-abs(p.z-Zr))/.047)
                    p.x=s*lerp(abs(p.x),min(.487,abs(p.x)),well)
                else:
                    # The tub turns outboard above the axle pipes.
                    gap=.552 if willys else .578
                    p.x=s*lerp(max(abs(p.x),gap),abs(p.x),smooth((p.y-.438)/.122))
                p.z-=.022*(1-v)*t**4
                return p
            grid('Paint',[[quarter(t,v) for v in rng(0,1,19)] for t in vs],X*s)
            path=[]
            for t in vs:
                height=quarter(t,1).y-quarter(t,0).y
                path.append(quarter(t,1-.062/max(.085,height)))
            pipe('Paint',path,.012,8)
            pipe("Chrome" if not rod else "Paint",[p+X*s*.008 for p in path],.0062,7)
            if willys:
                # The Americar lamp sits between the deck opening and the rear fender.
                p=deck(s*.862,.819)
                n=V((s*.365,.491,.801)).normalized()
                p+=n*.005
                lathe("Chrome",p,n,[(-.023,.052),(.012,.051),(.022,.047),(.023,.042)],28)
                lathe("Brake",p,n,[(.019,.041),(.031,.038),(.038,.028),(.041,.012)],28)
                cyl("Ruby",p+n*.042,n,.023,.006,22,.002)
                vintage_light(s,p+n*.045)
        early_bumper(1)
    with group('Boot'):
        # The boot floor arches over the differential and drops behind the cover.
        def liner(p,t):
            q=p-Y*.027-Z*.014
            base=.632-.084*smooth((p.z-(Zr+.162))/.249)
            # The pressing dips below the latch, between the frame rails.
            if not rod:
                base-=.025*smooth((.226-abs(p.x))/.094)*smooth((p.z-z2+.328)/.137)
            q.y=lerp(q.y,base,t)
            d=abs(p.z-Zr)
            r=T*.5+.079
            lip=T*.5+sqrt(max(0,r*r-d*d))
            q.x*=.986-.396*smooth((lip+.201-q.y)/.152)*smooth((r+.122-d)/.063)
            return q
        def lower(p):return liner(p,1)
        grid("Cabin",[[liner(p,t) for t in rng(0,1,12)] for p in edge],-Y,cycle=True)
        grid("Black",[[lower(lid(x,v)) for x in xs] for v in vs],Y)
        box("Cabin",(0,(Belt+.555)/2,Rear-.014),(.966,Belt-.725,.037),.009)
        if not rod:
            ledge=max(DB,SW+1.204)
            box("Cabin",(0,Belt-.086,(Rear+ledge)*.5),(hw*1.531,.054,Rear-ledge),.023)
        for j in [-1,0,1]:
            pipe("Weave",[lower(lid(j*.613,v)) for v in vs],.0075,6)

def prewar_coupe(floor,willys):
    side=early_sides(floor)
    windshield=coupe_roof(side,willys)
    coupe_hood(side,windshield,willys)
    coupe_wings(side,willys,floor)
    early_deck(side,willys)

def ford_open_cowl(side,pickup):
    # A thin two-post windshield, curved lower rail, and hardware visible
    # from both sides. The framing follows the actual glass, including rake.
    def screen(u,v):
        y=lerp(Belt+.043+.029*(1-u*u),H-.029,v)
        return V((u*hw*lerp(.853,.839,v),y,lerp(SW,SWt,v)+.022))
    xs=rng(-1,1,28)
    with group('Windshield'):
        rows=[[screen(u,v) for u in xs] for v in [0,1]]
        grid("Glass",rows,-Z)
        border=rows[0]+rows[1][::-1]
        pipe("Seal",[p+Z*.004 for p in border],.016,8,True)
        pipe("Paint" if pickup else "Chrome",[p-Z*.005 for p in border],.014,9,True)
        pipe("Chrome",[p-Z*.012 for p in rows[1]],.0032,6)
        for s in (-1,1):
            lo=screen(s,0)
            hi=screen(s,1)
            line("Paint" if pickup else "Chrome",screen(s,-.17),hi,.022,10)
            for p in [screen(s,.117),screen(s,.946)]:
                cyl("Alloy",p+X*s*.021,X,.016,.017,16,.004)
                screw("Polish",p+X*s*.031,X*s,.008,.012)
            ball("Black" if pickup else "Chrome",lo-Y*.051,(.027,.052,.027),14,8)
            for u in [.18,.599,.908]:
                screw("Nickel",screen(s*u,1)-Z*.014,-Z,.005,.008)
        a=screen(-.631,1)-Y*.016-Z*.024
        # A vertical blade seen head-on follows the rake in profile.
        blade=[screen(-.497,v)-Z*.005 for v in rng(.161,.645,10)]
        b=blade[5]-Z*.009
        cyl('Chrome',a,-Z,.014,.039,16)
        line("Polish",a,b,.0044,7)
        pipe("Seal",blade,.0061,7)
        pipe("Nickel",[p-Z*.007 for p in blade[1:-1]],.0038,7)
        node_top=V((0,roofheight-.012,SWt+.028))
        line("Nickel",screen(0,1),node_top,.008,8)
    with group("Cab"):
        box("Paint",(0,(Belt+.577)/2,Rear-.012),(hw*1.806,Belt-.538,.068),.028,radius=.034,steps=4)
        # Return into the floor over the yoke and ahead of the spring eyes.
        for s in (-1,1):
            box("Paint",(s*.285,.491,Rear-.012),(.295,.172,.067),.018)
        box("Cabin",(0,Belt+.023,Rear-.005),(hw*1.723,.056,.122),.022,radius=.026,steps=4)
        # Folded fabric, the top bows and the two leather retaining straps.
        for j in range(3):
            pts=[]
            for u in xs:
                pts.append(V((hw*.864*u,Belt+.053+j*.03-.036*u**6,Rear+.034-j*.021-.104*u**6)))
            pipe("Bakelite" if j!=1 else "Cabin",pts,.038,10)
            if j==1:pipe("Nickel",[p+Z*.032 for p in pts],.006,7)
        for s in [-1,1]:
            p=V((s*hw*.697,Belt+.082,Rear+.009))
            hose("Cabin",[p-Y*.056+Z*.042,p+Z*.068,p+Y*.061,p+Y*.036-Z*.064,p-Y*.036-Z*.074],.014,7)
            hose("Brass",[p+X*s*.043,p+X*s*.089-Y*.018-Z*.057,p+X*s*.087-Y*.043-Z*.091],.008,7)
    return screen

def ford_open_hood(side,screen,pickup,datum):
    small=.311 if pickup else .296
    z0=F+.276
    def roof(u,t):
        # The radiator stays narrow through the steering sweep, then
        # the hood flares into the broad cowl behind the front axle.
        roll=.277*(1-exp(-t/.129))+.723*t**3.72
        if pickup:roll-=.041*exp(-((t-.446)/.135)**4)
        w=lerp(small,abs(side(1,hoodend,Belt+.026).x),roll)
        h=Belt+.06-(.117 if pickup else .061)*(1-t)
        y=h-(.102-.068*smooth((t-.644)/.31))*(1-cos(pi*u*.5))
        return V((w*sin(pi*u*.5),y,lerp(z0,hoodend-.004,t)))
    def door(s,t,v):
        p=roof(s,t)
        p.y=lerp(max(.445-.039*t,splash_height(p.z)+.022),p.y-.006,v)
        p.x+=s*(.011*sin(v*pi)+(.012+.012*(1-t))*(1-v))
        return p
    xs=rng(-1,1,36)
    ts=rng(0,1,32)
    vs=rng(0,1,12)
    with group("Hood",(0,datum-.021,hoodend)):
        grid("Paint",[[roof(u,t) for u in xs] for t in ts],Y)
        vintage_liner(roof,xs,ts,.013)
    with group("HoodDetails",coachwork.pivots["Hood"],"Hood"):
        pipe("Polish",[roof(0,t)+Y*.004 for t in ts[:-1]],.0062,8)
    node("HoodAxis",roof(0,1)+Y*.007)
    vintage_scoop(roof)
    # The louvered curtains bolt to the lower rail. They stay clear
    # of the headlamps and the pickup's side mount as the cover opens.
    with group("Apron"):
        for s in (-1,1):
            n=X*s
            grid("Paint",[[door(s,t,v) for v in vs] for t in ts],n)
            for v in [.042,.951]:
                pipe("Paint",[door(s,t,v) for t in ts],.009,8)
            pipe("Seal",[door(s,t,.947)+n*.008 for t in ts],.0029,6)
            # A shallow rolled lip on each louver catches light above its opening.
            for t in rng(.253 if pickup else .089,.806 if pickup else .902,22 if pickup else 24):
                profile=[]
                for v in rng(0,1,9):
                    q=door(s,t,.205+.647*v)
                    r=min(1,(1-abs(v*2-1))*4)
                    profile.append([q+V((dx*r*s,0,dz*r)) for dx,dz in
                                    [(0,-.017),(.011,-.007),(.016,.002),(.015,.006)]])
                grid('Paint',profile,n)
                grid('Shadow',[[row[-1],row[-1]-n*.016+Z*.009] for row in profile],Z)
            for t in [.055,.936]:
                p=door(s,t,.117)
                ball("Bakelite",p,(.012,.022,.016),14,7)
                line("Chrome",p+n*.01,p+n*.013-Y*.074,.006,6)
                cyl("Black",p+n*.013-Y*.072,Z,.011,.045,12,.003)
    with group('Cowl'):
        a=[roof(u,1)+Z*.005 for u in xs]
        b=[screen(sin(u*pi*.5),0) for u in xs]
        grid('Paint',[[p.lerp(q,t)+Y*.008*sin(t*pi) for p,q in zip(a,b)] for t in vs],Y)
        grid("Paint",[a,[p-Y*.016 for p in a]],-Z)
        pipe("Seal",[p-Z*.002-Y*.002 for p in a],.003,6)
        pipe("Paint",[p-Y*.009 for p in b],.013,8)
        if pickup:
            # The Model A carries its fuel above the footwell. Tuck the tank
            # behind the dash and turn up the bottom over the column.
            neck=screen(0,0)-Z*.039
            cyl("Nickel",neck+Y*.002,Y,.018,.018,20,.003)
            cyl("Chrome",neck+Y*.016,Y,.024,.015,24,.004)
            with group("Tank"):
                def pressing(x):
                    end=smooth((abs(x)-.364)/.094)
                    rise=.068*smooth((.106-abs(x+hw*.418))/.064)
                    h=Belt-.245+.062*end+rise
                    return [V((x,y,SW+z)) for y,z in [
                        (Belt-.039,.061),(Belt-.019,.082),(Belt-.019,.166),
                        (Belt-.05,.183),(h+.027,.183),(h,.151),(h,.091),(h+.026,.061)]]
                rows=[pressing(x) for x in rng(-.461,.461,35)]
                grid("Iron",rows,loop=True)
                for sign in (-1,1):
                    plate("Iron",pressing(.461*sign),X*sign)
                hose("Iron",[neck,neck-Y*.031,neck-Y*.039+Z*.039,
                             neck-Y*.039+Z*.091,neck-Y*.108+Z*.124],.012,12)
        for s in (-1,1):
            a=roof(s,1)+Z*.005
            b=screen(s,0)
            c=side(s,DA,Belt+.026)
            plate("Paint",[a,b,c],X*s)
            # Cowl lamps stand just ahead of the windshield posts on the roadster.
            if not pickup:
                q=V((s*hw*.96,Belt+.068,SW-.002))
                line("Nickel",side(s,SW,Belt),q,.008,7)
                lathe("Chrome",q,-Z,[(-.064,.012),(-.054,.026),(-.026,.042),(.003,.043),(.011,.038)],22)
                ball("Lens",q-Z*.012,(.035,.035,.011),18,8)
    with group("Nose"):
        # Rolled radiator shell. Both inserts follow the opening, from the
        # wavy header on the Model A to the gently peaked 1932 grille.
        low=.362 if pickup else .307
        high=roof(0,0).y
        def shell(u,v):
            k=abs(u)
            x=u*(small+.017-.013*(1-v)**4)
            ylo=low+.024*k**10
            yhi=high+.004-.036*k*k-.067*k**8
            z=z0-.092-.018*(1-k*k)-.018*sin(pi*v)
            return V((x,lerp(ylo,yhi,v),z))
        def cut(u,v):
            k=abs(u)
            lo=.06+.043*k**8
            hi=.871-.021*cos(u*2*pi) if pickup else .911-.008*k*k
            y=lerp(.06,.872 if pickup else .911,v)+(lo-.06)*(1-v)**7
            y+=(hi-(.872 if pickup else .911)-.037*k**8)*v**7
            return .926*u,y
        def inside(u,v):return shell(*cut(u,v))
        def edge(fn):
            return ([fn(u,0) for u in xs[:-1]]+[fn(1,v) for v in vs[:-1]]+
                    [fn(u,1) for u in xs[:0:-1]]+[fn(-1,v) for v in vs[:0:-1]])
        mat="Black" if pickup else "Paint"
        lin=edge(lambda u,v:V((*cut(u,v),0)))
        lout=edge(lambda u,v:V((u,v,0)))
        def raised(a,b,t):
            p=a.lerp(b,t)
            return shell(p.x,p.y)-Z*.016*sin(pi*t)
        grid(mat,[[raised(a,b,t) for a,b in zip(lin,lout)] for t in rng(0,1,7)],-Z,loop=True)
        grid("Shadow",[[inside(u,v) for u in xs] for v in vs],-Z)
        pipe("Nickel" if pickup else "Chrome",[p-Z*.009 for p in edge(inside)],.0062,7,True)
        if pickup:
            for v in rng(.017,.983,53):
                pipe("Nickel",[inside(u,v)-Z*.002 for u in xs[::3]],.0027,5)
            for u in rng(-.97,.97,19):
                pipe("Black",[inside(u,v)-Z*.006 for v in vs[::2]],.0031,5)
        else:
            for u in rng(-.976,.976,38):
                pipe('Nickel',[inside(u,v)-Z*.005 for v in vs],.0031,6)
            for v in [.326,.684]:
                pipe("Black",[inside(u,v)-Z*.006 for u in xs[::2]],.0038,6)
        top=[shell(sin(u*pi*.5),1) for u in xs]
        seat=[roof(u,0)-Z*.005 for u in xs]
        grid(mat,[top,seat],Y)
        grid(mat,[seat,[p-Y*.013 for p in seat]],Z)
        pipe("Polish",[p-Z*.003 for p in seat],.0038,6)
        pipe("Seal",[p+Z*.002-Y*.003 for p in seat],.0034,6)
        for s in (-1,1):
            grid(mat,[[shell(s,v),door(s,0,v)] for v in vs],X*s)
            pipe("Nickel",[door(s,0,v) for v in vs],.0041,6)
            pipe("Paint",[door(s,t,0)-Y*.013 for t in ts],.017,7)
            grid("Paint",[[door(s,t,0)-Y*.001,door(s,t,0)-Y*.029] for t in ts],X*s)
        cap=shell(0,1)+Z*.043
        cyl("Chrome",cap+Y*.009,Y,.034,.027,22,.007)
        cyl("Polish",cap+Y*.023,Y,.027,.009,22,.003)
        p=shell(0,.935 if pickup else .955)-Z*.021
        ball("Chrome",p,(.038,.016,.007),18,8)
        ball("Blue",p-Z*.004,(.031,.013,.005),18,8)
        if not pickup:
            p=inside(0,.737)-Z*.017
            cyl("Nickel",p+Z*.008-Y*.016,Z,.006,.019,12)
            for s in (-1,1):line("Chrome",p+V((s*.031,.023,0)),p-Y*.019,.005,7)
            for y in [-.021,-.039]:torus("Polish",p+Y*y,Z,.01,.0038,16,6)
        # Headlight mounts, crossbar and the horn below the left lamp.
        y=.915 if pickup else .868
        for s in [-1,1]:
            p=V((s*.409,y,F+.139))
            lathe("Chrome",p,-Z,[(-.179,.011),(-.161,.047),(-.105,.091),(-.052,.107),(-.019,.109)],32)
            headlight(p,.096)
            a=V((s*.493,T-.009,F+.318))
            hose("Nickel",[p-Y*.071,p-Y*.097+Z*.013,a-Y*.013],.013,8)
            line("Nickel",p-Y*.093+Z*.009,p-Y*.126-Z*.019,.0121,8)
            cyl("Black",a,Y,.026,.051,16,.008)
        pipe("Nickel",[V((x,y-.088-.041*(x/.419)**2,F+.12)) for x in rng(-.432,.432,28)],.0123,8)
        p=V((-.385,y-.216,F+.076))
        lathe("Black",p,-Z,[(-.163,.049),(-.132,.063),(-.073,.062),(-.062,.029),(.016,.027),(.049,.047),(.064,.065)],28,caps=False)
        cyl("Shadow",p-Z*.021,Z,.031,.013,24)
        torus("Nickel",p-Z*.064,Z,.065,.0032,24,6)
        line("Nickel",p+Z*.128,p+Z*.143+X*.109,.011,7)
        early_bumper(-1)

def open_fenders(floor,pickup):
    mat="Black" if pickup else "Paint"
    spare=V((-.708,.716,Zf+.767))
    for s in (-1,1):
        for fore in [True,False]:
            axle=Zf if fore else Zr
            start=F+.127 if fore else max(DB+.015,Zr-.616)
            end=Zf+.931 if fore else Rr-.226
            def cap(z):
                d=z-axle
                if fore:
                    if d<0:
                        h=T+.123-.217*(1-sqrt(max(0,1-(d/(axle-start))**2)))
                    else:
                        h=lerp(T+.123,.283,smooth((d-.039)/(end-axle-.039)))
                else:
                    q=abs(d/((axle-start) if d<0 else (end-axle)))
                    if d<0:
                        h=.277+(T-.141)*sqrt(max(0,1-q*q))
                    else:
                        h=lerp(T+.136,.444 if pickup else .398,smooth(q*.924))
                # Maintain tire clearance along the full arc, front and rear.
                if abs(d)<T*.5+.036:
                    arc=T*.5+sqrt(max(0,(T*.5+.036)**2-d*d))+.062
                    h=max(h,arc)
                return h
            def surface(z,t):
                h=cap(z)
                q=clamp((h-.273)/.513)
                if fore:
                    inside=.397+.119*smooth((z-axle-.299)/.246)
                else:
                    inside=.454+.158*smooth((axle-z-.392)/.139)+.074*smooth((z-axle-.345)/.155)
                outside=W*.496-.018*smooth((z-end+.092)/.092)
                x=lerp(inside,outside,t)
                y=h-(.023+.042*q)*(abs(t*2-1)**2.37)
                if fore:y-=(.025+.137*smooth((abs(z-axle)-.153)/.284))*(1-t)**3*q
                if pickup and fore and s<0:
                    # Form a shallow well in the left wing below the spare.
                    d=abs(z-spare.z)
                    if d<.402:
                        well=spare.y-sqrt(.402*.402-d*d)
                        y=lerp(y,min(y,well),smooth((.123-abs(x+spare.x))/.046))
                return V((s*x,y,z))
            zs=sorted(set(rng(start,end,85)+[lerp(start,end,.0005),lerp(start,end,.002)]))
            ts=rng(0,1,18)
            with group("Fenders"):
                grid(mat,[[surface(z,t) for t in ts] for z in zs],Y)
                grid("Black",[[surface(z,t)-Y*.009 for t in ts[::2]] for z in zs],-Y)
                edge=[surface(z,1) for z in zs]
                lip=[p-Y*.017-X*s*.003 for p in edge]
                grid(mat,[edge,lip],X*s)
                pipe(mat,[p+X*s*.002 for p in lip],.009,7)
                grid("Black",[[p,p-X*s*.051+Y*.001] for p in lip],-Y)
                for z in [start,end]:
                    pipe(mat,[surface(z,t) for t in ts],.009,7)
                edge=[surface(z,0) for z in zs]
                def bottom(p):
                    h=splash_height(p.z) if fore else .517-.129*smooth((abs(p.z-axle)-.391)/.213)
                    return V((p.x,min(h,p.y-.014),p.z))
                grid("Black",[[p,bottom(p)] for p in edge],X*s)
                if fore:
                    grid(mat,[[surface(z,0),V((s*(.393+.112*smooth((z-axle-.252)/.257)),splash_height(z),z))] for z in zs],Y)
                elif not pickup:
                    # Splash apron behind the rear tire.
                    a=max(Zr+.407,end-.264)
                    grid(mat,[[surface(z,1),surface(z,1)-Y*(.054*(z-a)/(end-a))] for z in rng(a,end,16)],X*s)
            if fore:continue
            with group('Tail'):
                # A teacup housing on a short stalk. The retaining band separates
                # the brake lens from the smaller red running light.
                p=V((s*(.621 if pickup else .688),.621 if pickup else .631,Rr-(.178 if pickup else .341)))
                if pickup:
                    mount=p+V((-s*.086,-.012,-.111))
                else:
                    mount=surface(p.z-.148,.527)
                    mount.y-=.007
                hose("Black",[mount,p-Z*.114-X*s*.019,p-Z*.069],.014,8)
                lathe("Bakelite",p,Z,[(-.089,.013),(-.073,.033),(-.042,.052),(.004,.055)],24)
                lathe("Chrome",p,Z,[(-.011,.054),(.012,.055),(.017,.046)],28)
                ball("Brake",p+Z*.016,(.045,.045,.017),22,10)
                cyl("Ruby",p+Z*.032+Y*.009,Z,.029,.005,22,.002)
                line("Chrome",p+V((-.042,-.009,.035)),p+V((.042,-.009,.035)),.0041,6)
                for j in (-1,1):
                    screw("Nickel",p+V((j*.049,0,.016)),Z,.003,.005)
                vintage_light(s,p+Z*.038)
        with group('Sills'):
            a=Zf+.795
            b=Zr-.485
            running_board(s,floor,a,b)
            box(mat,(s*.614,.236,(a+b)*.5),(.046,.079,b-a),.014)
    if pickup:
        with group('Fenders'):
            # The side mount clears the front of the opening door.
            p=spare
            n=-X
            rubber=[(-.07,.261),(-.079,.294),(-.076,.335),(-.054,.372),(-.023,.383),
                    (.023,.383),(.054,.372),(.076,.335),(.079,.294),(.07,.261)]
            lathe("Tyre",p,n,rubber,52,caps=False)
            lathe("Black",p,n,[(-.041,.389),(.026,.389),(.062,.381),(.084,.341),(.087,.279),(.071,.258)],52,caps=False)
            lathe("Alloy",p,n,[(-.062,.265),(.065,.267),(.074,.257),(.059,.247),(.008,.249),(-.048,.237)],42,caps=False)
            lathe("Nickel",p,n,[(-.08,.104),(-.052,.123),(.026,.086),(.071,.079),(.101,.061)],26)
            for a in rng(0,tau,20)[:-1]:
                v=Y*cos(a)+Z*sin(a)
                for d in [-1,1]:
                    v1=Y*cos(a+.359*d)+Z*sin(a+.359*d)
                    line("Nickel",p+n*(.019+.043*d)+v*.079,p+v1*.255+n*.009,.004,5)
            lathe("Chrome",p,n,[(.095,.057),(.117,.055),(.132,.042),(.136,.008)],24)
            hose("Cabin",[p+V((-.063,.248,0)),p+V((-.093,.303,0)),p+V((-.077,.364,0)),p+V((-.017,.394,0)),p+V((.068,.381,0))],.011,8)
            line("Black",p-X*.027,p+X*.313,.031,12)
            line("Black",p+X*.154,p+V((.217,-.338,.157)),.022,10)

def roadster_bed():
    z1=Rear+.077
    z2=Rr-.117
    w=.523
    finish=z2-.047
    y1=.609
    y2=.988
    PALETTE["Ash"]=("bb8244",.014,.471)
    with group("Bed"):
        for j in range(11):
            x=(j-5)*.091
            box("Weave",(x,y1+.023,(z1+finish)/2),(.09,.02,finish-z1),.005)
            if j<10:
                line("Nickel",(x+.045,y1+.032,z1),(x+.045,y1+.032,finish),.004,6)
                for z in [z1+.052,z2-.067]:
                    screw("Polish",(x+.045,y1+.035,z),Y,.004,.003)
        box("Paint",(0,(y1+y2)*.5,z1),(w*2,y2-y1,.043),.011)
        for s in [-1,1]:
            z=(z1+z2)/2
            # Turn the lower panel inward around the tire and shock absorber.
            def steel(d,y):
                arc=T*.5+.083+sqrt(max(0,(T*.5+.018)**2-(d-Zr)**2))
                tire=smooth((.467-abs(d-Zr))/.127)*smooth((arc-y)/.071)
                shock=smooth((.177-abs(d-Zr-.112))/.088)*smooth((.85-y)/.091)
                relief=max(tire,.714*shock)
                return V((s*(w-.019-.069*relief),y,d))
            ds=rng(z1,z2,57)
            def wall(d):
                path=[steel(d,y) for y in rng(.507,.989,19)]
                ring=path+[p+X*s*.033 for p in path[::-1]]
                return ring[::-1] if s>0 else ring
            grid("Paint",[wall(d) for d in ds],loop=True)
            for y in [.541,.722,.924]:
                pipe("Paint",[steel(d,y)+X*s*.033 for d in ds],.012,7)
            box("Paint",(w*s,y2-.013,z-.031),(.107,.028,z2-z1-.04),.01)
            line("Paint",(s*(w+.049),y2,z1),(s*(w+.049),y2,z2),.016,9)
            # Two varnished timber rails above rolled steel bed sides.
            for y in [y2+.064,y2+.168]:
                box("Ash",(s*w,y,z),(.031,.061,z2-z1-.017),.006)
            for q in [z1+.039,z2-.058]:
                # Stop the forward stake pocket on top of the wheel housing.
                toe=.731 if q<Zr else .468
                box("Paint",(s*(w+.017),(.978+toe)/2,q),(.074,.978-toe,.069),.007)
                box("Ash",(s*(w-.018),y2+.099,q),(.028,.196,.044),.004)
                for y in [y2+.064,y2+.168]:
                    screw("Nickel",(s*(w+.016),y,q),X*s,.006,.005)
            for q in [z1+.095,z2-.137]:
                box("Iron",(s*.389,.549,q),(.156,.083,.083),.012)
                box("Iron",(s*.268,.522,q),(.106,.053,.078),.009)
            pipe("Black",[V((s*(w+.047),.927,z2-.019)),V((s*(w+.047),.764,z2+.002)),
                          V((s*(w+.031),.743,z2+.011)),V((s*(w+.043),.852,z2+.025))],.009,7)
    with group("Trunk",(0,y1+.034,z2-.014)):
        p=V((0,.804,z2))
        box("Paint",p,(.986,.354,.051),.014)
        rim("Paint",p+Z*.026,Z,w*1.656,.265,.048,.012,6)
        rim("Paint",p+Y*.037+Z*.026,Z,.493,.175,.008,.0032,3)
        line("Paint",(-.493,.964,z2+.018),(.493,.964,z2+.018),.016,9)
        for s in [-1,1]:
            screw("Nickel",(w*.871*s,.912,z2+.029),Z,.012)
            # The two stamped hinge straps run from the rail to the knuckles.
            x=s*.313
            box("Paint",p+V((x,-.002,.023)),(.031,.33,.021),.006,radius=.009)
            for y in (-.102,.018,.144):
                cyl("Paint",p+V((x,y,.034)),Z,.006,.005,12,.002)
            cyl("Paint",(x,y1+.034,z2-.014),X,.024,.141,14,.005)
            cyl("Paint",(x,y1+.034,z2+.006),X,.029,.045,14,.005)
        # Small painted script in the recessed rectangle of the original gate.
        lettering=[
            [(13,21),(13,25),(18,29),(30,30),(46,28),(56,27),(63,29)],
            [(28,24),(24,20),(19,10),(13,4),(7,2),(1,4)],
            [(5,14),(14,16),(28,16),(37,20),(39,23),(36,23),(29,18)],
            [(26,4),(34,12),(38,11),(37,6),(33,2),(30,3),(32,9),(37,12),(43,10),(47,11)],
            [(43,2),(48,11),(50,12),(51,8),(56,12),(59,12),(58,9),(63,9)],
            [(72,8),(68,12),(64,10),(62,5),(64,2),(69,4),(74,14),(79,23)],
            [(79,23),(73,12),(70,5),(71,2),(74,2)]]
        for path in lettering:
            hose("Black",[p+V(((x-40)*.0023,.004+y*.00225,.027)) for x,y in path],.0036,6,4)

def open_ford(floor,pickup,datum):
    side=early_sides(floor)
    screen=ford_open_cowl(side,pickup)
    ford_open_hood(side,screen,pickup,datum)
    open_fenders(floor,pickup)
    if pickup:
        roadster_bed()
        with group("Tail"):early_bumper(1)
    else:
        early_deck(side)
