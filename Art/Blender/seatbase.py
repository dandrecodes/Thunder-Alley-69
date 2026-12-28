"""Upholstery, seat shells and sliders for the open and closed cabins."""

def foot_controls():
    """Fit the suspended pedals between the transmission tunnel and the sill."""
    floor=.427 if model=='f100' else .285 if rod else .337 if early else .293
    _,_,invert=floor_profile(floor)
    level=max(invert(SW+.176),invert(SW+.338))+.026
    # The clutch and brake have horizontally ribbed pads. The longer
    # accelerator pad follows the side of the transmission tunnel.
    truck_pedals=model=='f100'
    spacing=(-.554,-.428,-.302) if truck_pedals else (-.479,-.382,-.292)
    for i,x in enumerate(spacing):
        gas=i==2
        a=R("X",-.4 if gas else -.74)
        p=V((x,level+(.089 if gas else .11),SW+(.269 if gas else .256)))
        if truck_pedals:p=V((x,.63,SW+.3))
        w,h=(.049,.151) if gas else (.078,.062)
        box("Iron",p-a@Z*.008,(w-.005,h-.005,.013),.004,a,.008)
        box("Bakelite",p,(w,h,.017),.005,a,.009)
        for y in rng(-h*.37,h*.37,9 if gas else 4):
            q=p+a@V((0,y,.009))
            line("Seal",q-X*w*.37,q+X*w*.37,.0017,5)
        bracket=V((x,Belt-.275,SW+.139))
        if truck_pedals:bracket=V((x,1.063,SW+.203))
        line("Iron",p-a@Z*.011,bracket,.009,8)

def floor_shifter():
    """Seat the shift boot on the pressed tunnel and keep the stick above it."""
    floor=.285 if rod else .337 if early else .293
    tunnel,_,_=floor_profile(floor)
    base=SW+.642
    height=tunnel(base)
    # The rubber flange follows the falling crown over the slip yoke.
    def collar(t,r,dy):
        x,z=r*cos(t),base+r*sin(t)
        h=lerp(tunnel(z),height,smooth(dy/.077))
        return V((x,h+dy,z))
    pleats=[(.073,-.005),(.076,.002),(.073,.008),(.064,.01)]
    for j in range(4):
        r=.062-.011*j
        h=.014+.0125*j
        pleats.extend([(r,h),(r+.001,h+.004),(r-.008,h+.009)])
    pleats.extend([(.023,.068),(.013,.071)])
    grid("Bakelite",[[collar(t,r,h) for t in rng(0,tau,28)[:-1]] for r,h in pleats],Y,loop=True)
    for t in [pi*.25+i*pi*.5 for i in range(4)]:
        screw("Nickel",collar(t,.068,.009),Y,.004,.003)
    p=V((0,height+.063,base))
    tip=V((0,max(.693,height+(.209 if early else .167)),SW+.709))
    line("Polish",p,tip,.012)
    if model=='mustang':pony_knob(tip)
    else:ball("Ivory",tip,.037,22,9)

def seats(front_group='Seats',rear_group='Seats',shelf_group='Seats'):
    """Build a single assembly, or separate the rows and shelf for fit checks."""
    from functools import cache
    # Keep the driver's hip location and backrest angle aligned with the
    # controls. Follow the actual floor and tunnel under the upholstery.
    floor=.427 if model=='f100' else .285 if rod else .337 if early else .293
    tunnel,outer_level,invert=floor_profile(floor)
    # Sample the same pressed floor sections as pan(). The posts must
    # touch the straight edges between sections, including at the kick-up.
    stations=rng(SW-.138,min(Rear-.047 if truck else Rear+.138,Zr-.228),39)
    def runner_base(z):
        if model=='f100':return .4445
        f=clamp((z-stations[0])/(stations[-1]-stations[0]))*(len(stations)-1)
        j=min(int(f),len(stations)-2)
        return .019+lerp(invert(stations[j]),invert(stations[j+1]),f-j)
    front=SW+.839
    if truck:front=min(front,Rear-.247)
    if open_top:front=DB-.241
    if model=="f100":front=Zf+1.264
    backrow=min(Rear-.605,Zr-.436)
    column=column_shift()
    second=not (truck or open_top or shape in ('bird','vette','stub','fat','panel'))
    bench=classic or model in ('falcon','dart','d330','biscayne','tempest','savoy','f85','rambler')
    buckets=not bench or shape in ('bird','rod')
    def under(x,z):
        # The frame rises above the rear axle. The cushion rests on a thin
        # pressed shell above the rails, mufflers and drive shaft.
        kick=smooth(((z-Zr)*2.80/B+1.12)/.392)
        level=max(outer_level(z)+.015,invert(z)+.03,.356+.186*kick)
        if early:
            level=max(level,.542+.067*smooth((z-Zr+.591)/.332))
        center=max(level,tunnel(z)+.018)
        return lerp(level,center,smooth((.316-x)/.058))
    def width(rear):
        if rear:
            return min(hw*.681,.553 if wagon else .624)
        if early:
            return hw*(.708 if rod else .718)
        # Allow the inside armrest and crank to pass the outer bolster.
        end=DB-(.089 if model=='mustang' else 0)
        middle=(end+DA)*.5
        card=min(hw-.146,outer(middle,door_floor(middle)+.016)-.055)
        return min(hw*(.648 if model in ('tbird','starliner') else .719),card-.141)
    def seat(s,rear):
        z=backrow if rear else front
        nominal=min(.497,Belt-.494) if rear else .554 if classic else .479
        if model=="f100":nominal=.723
        bucket=buckets and not rear
        inside=max(.092,hw*.158) if bucket else .004
        outside=width(rear)
        nose=max(z-.268,front+.362) if rear else z-.281
        shoulder=z+.224
        if not rear and (truck or open_top):
            shoulder=min(shoulder,Rear-.17)
        if model=='f100':shoulder=z+.298
        if open_top:shoulder=z+.154
        aft=shoulder-.021
        if rear:
            # Keep the rear seat ahead of the wheel tubs, even with the front
            # bench pushed well back in the shorter two-door bodies.
            nose=min(nose,aft-.111)
        trim='Weave' if classic else 'Cabin'
        welt='Piping' if classic else 'Black'
        def limits(t):
            curve=max(0,1-abs(t)*6.3)**2+max(0,1-abs(1-t)*6.3)**2
            a=inside+(.021 if bucket else .004)*curve
            if bucket:a+=.106*(1-t)**3
            b=outside-.038*curve
            if rear:b-=(.079 if wagon else .061)*smooth((lerp(nose,aft,t)-Zr+.521)/.223)
            return a,b
        def pan_point(u,t):
            a,b=limits(t)
            x=lerp(a,b,u)
            # The shifter boot and lever pass through the floor ahead of the
            # center notch. The notch closes toward the rear of the cushion.
            first=nose
            if not rear and not column:
                first=lerp(nose,max(nose,SW+.763),smooth((.192-x)/.137))
            if model=='deuce':
                # The bottom of the rim passes close to the tall tunnel.
                # Draw back just the inner corner of each roadster bucket.
                first=lerp(first,max(first,SW+.641),smooth((.362-x)/.087))
            return x,lerp(first,aft,t)
        @cache
        def contour(u,t):
            x,k=pan_point(u,t)
            low=max(under(x,k)+(.004 if rear else .017),nominal-.115)
            high=max(low+.049,nominal+.092)
            high+=.005*cos(pi*t)+(.028 if bucket else .011)*abs(2*u-1)**5
            return x,k,low,high
        def bottom(u,t):
            x,k,h,_=contour(u,t)
            return V((s*x,h,k))
        def pad(u,t):
            x,k,_,h=contour(u,t)
            turn=abs(2*u-1)**14
            h-=.026*(1-t)**13+.018*turn
            return V((s*x,h,k))
        def back(u,t):
            p=pad(u,1)
            a=inside+(.019 if bucket else .002)*t**11
            b=outside-.052*t**9
            if rear:b-=.079 if wagon else .052
            x=lerp(a,b,u)
            y=lerp(p.y-.021,max(p.y+.148,nominal+(.514 if model=='f100' else .477)-.036*abs(u*2-1)**7),t)
            k=shoulder-.072+.082*t
            if bucket:k-=.042*abs(u*2-1)**4*sin(pi*t)
            k+=.02*t**10
            return V((s*x,y,k))
        levels=[0,.022,.048,.093,*rng(.14,.86,9),.906,.948,.978,1]
        ribs=[0,.017,.039,.069,*rng(.095,.905,19),.931,.962,.984,1]
        grid('Cabin',[[pad(u,t) for u in ribs] for t in levels],Y)
        grid('Black',[[bottom(u,t) for u in ribs] for t in levels],-Y)
        def outline(point):
            return ([point(u,0) for u in ribs[:-1]]+[point(1,t) for t in levels[:-1]]+
                    [point(u,1) for u in ribs[:0:-1]]+[point(0,t) for t in levels[:0:-1]])
        rim=outline(pad)
        shell=outline(bottom)
        center=V(((inside+outside)*s*.5,0,z))
        def middle(a,b):
            p=a.lerp(b,.56)
            return p+V((p.x-center.x,0,p.z-center.z))*.039
        walls=[[p,middle(p,q),q] for p,q in zip(rim,shell)]
        grid('Cabin',walls[::-s],cycle=True)
        pipe(welt,rim,.0038,5,True)
        grid('Cabin',[[back(u,t) for u in ribs] for t in levels],-Z)
        def cover(u,t):
            p=back(u,t)
            p.z+=.122-.045*(abs(u*2-1)**8+t**11)
            return p
        grid('Cabin',[[cover(u,t) for u in ribs] for t in levels],Z)
        edge=outline(back)
        return_edge=outline(cover)
        grid('Cabin',[[p,middle(p,q),q] for p,q in zip(edge,return_edge)][::-s],cycle=True)
        pipe(welt,edge,.0043,5,True)
        # Pleats follow the padding into the front roll and up the back.
        transverse=model=='mustang' and not rear
        if transverse:pony_backrest(s,back,cover)
        for j in range(9):
            lo=.109+j*.0875
            hi=lo+.081
            us=[lo,lo+.009,(lo+hi)*.5,hi-.009,hi]
            def pleat(curve,t):
                path=[]
                for u in us:
                    lift=(.0007 if transverse else .0018)+.009*sin((u-lo)*pi/(hi-lo))*smooth(t*14)*smooth((1-t)*14)
                    if curve:
                        path.append(back(u,.058+.85*t)-Z*lift)
                    else:
                        path.append(pad(u,.048+.836*t)+Y*lift)
                return path
            for curve in ((False,) if transverse else (True,False)):
                steps=[0,.04,.085,*rng(.15,.87,8),.941,1]
                grid(trim,[pleat(curve,t) for t in steps],-Z if curve else Y)
        for u in [.089,.911]:
            pipe(welt,[pad(u,t)+Y*.003 for t in levels],.0046,6)
            pipe(welt,[back(u,t)-Z*.003 for t in levels],.0046,6)
        if rear:
            # A low apron below the leading roll ties the rear cushion into
            # the raised floor and sweeps over the transmission tunnel.
            def apron(u):
                p=bottom(u,.08)
                x=abs(p.x)
                h=runner_base(p.z+.001)
                h=lerp(h,max(h,tunnel(p.z)+.003),smooth((.293-x)/.037))
                if x>hw*.533-.071:h=max(h,under(x,p.z)-.003)
                h=min(h,p.y-.003)
                return [V((p.x,lerp(h,p.y+.001,v),p.z+dz))
                        for v,dz in [(0,0),(.23,-.011),(.84,-.013),(1,-.008)]]
            grid('Cabin',[apron(u) for u in ribs],-Z)
            return
        if year>=1969 and bucket:
            p=back(.5,1)+Z*.039
            for dx in [-.081,.081]:
                line("Chrome",p+X*dx-Y*.018,p+X*dx+Y*.101,.009,9)
            box("Cabin",p+Y*.083,(.321,.161,.091),.04,radius=.067,steps=4)
        # Form a pair of pressed runners under the cushion, clear of the
        # tunnel. The pivot and the bright release lever face the door.
        xs=(.371,.449) if model=='f100' else (.322,min(.407,outside-.047))
        for x in xs:
            rows=[]
            t0=.249 if model=='f100' else .187
            t1=.677 if early and model!='f100' else .854
            ts=[(k-nose)/(aft-nose) for k in stations]
            for t in sorted([*rng(t0,t1,12),*[q for q in ts if t0<q<t1]]):
                a,b=limits(t)
                p=bottom((x-a)/(b-a),t)
                h=runner_base(p.z)
                rows.append([V((p.x+dx,lerp(h,p.y+.002,v),p.z))
                             for dx,v in [(.014,0),(.014,.10),(.008,.20),(.008,.80),
                                          (.014,.90),(.014,1),(-.014,1),(-.014,0)]])
            grid('Iron',rows,loop=True,soft=False)
            plate('Iron',rows[0],-Z)
            plate('Iron',rows[-1],Z)
        foot=pad(1,.799)
        latch=back(1,.107)+Z*.029
        hose('Black',[foot-X*s*.003-Y*.012,latch-Z*.017,latch],.008,7)
        cyl('Nickel',latch,X,.018,.015,14,.004)
        screw('Satin',latch+X*s*.008,X*s,.007,.004)
        handle=bottom(.86,.145)
        line('Nickel',handle+Z*.021,handle-Z*.048,.0054,7)
        ball('Bakelite',handle-Z*.049,(.014,.011,.014),12,7)
    with group(front_group):
        for side in (-1,1):
            seat(side,False)
    if second:
        with group(rear_group):
            for side in (-1,1):
                seat(side,True)
    if not wagon and not truck and not early:
        with group(shelf_group):
            h=min(Belt-.093,top(Rear)-.083)
            # End the shelf behind the backrest, including short hardtops.
            start=backrow+.351 if second else max(Rear-.419,front+.351)
            stop=Rear-.066
            if stop-start>.047:
                box("Cabin",(0,h,(start+stop)*.5),(hw*1.362,.052,stop-start),.018)

def cargo_rise(z):
    return .581+.042*smooth((z-Zr+.639)/.394)*smooth((Zr+.583-z)/.38)

def cargo_cap(z):
    return cargo_rise(z)+.21*sqrt(max(0,1-((z-Zr)/.454)**2))

def load_deck():
    """Join the wagon load floor to the sill and press it over the rear wheels."""
    delivery=model=='delivery'
    # The panel van has no rear seat. Continue the floor to the seat riser.
    start=SW+1.214 if delivery else Zr-.088
    stop=Rr-.186
    width=.753 if delivery else hw*.742
    inner=.493
    length=.454
    rise,cap=cargo_rise,cargo_cap
    zs=sorted(set([start,stop,*rng(start,stop,39),
                   *[Zr+length*sin(a) for a in rng(-pi/2,pi/2,37)
                     if start<Zr+length*sin(a)<stop]]))
    def form(z):
        # The wheel houses are part of the pressing. Both shock mounts
        # remain below their rounded inner edge at the lower ride height.
        y=rise(z)
        q=cap(z)
        curve=min(.027,(q-y)*.45)
        side=[(inner-.025,y),(inner-.012,y+.097*curve),(inner,y+.41*curve),
              (inner+.004,y+curve),(inner+.005,q-curve),(inner+.008,q-.39*curve),
              (inner+.02,q-.12*curve),(inner+.037,q),(width,q)]
        return [V((s*x,h,z)) for s in (-1,1) for x,h in side[::s]]
    rows=[form(z) for z in zs]
    grid("Weave",rows,Y)
    def underside(p):
        return p-Y*.01+X*copysign(.006,p.x)
    grid("Iron",[[underside(p) for p in row] for row in rows],-Y)
    for row,n in [(rows[0],-Z),(rows[-1],Z)]:
        grid("Cabin",[[underside(p),p] for p in row],n)
    for i in range(-4,5):
        x=i*hw*.154
        for a,b in [(start+.014,stop-.046)] if abs(x)<inner else [
                (start+.014,Zr-length-.015),(Zr+length+.015,stop-.046)]:
            if b-a<.04:continue
            grid('Bezel',[[V((x+dx,rise(z)+dy,z)) for dx,dy in [
                (-.008,0),(-.006,.004),(.006,.004),(.008,0)]] for z in rng(a,b,27)],Y)
    if delivery:
        # Follow the tunnel over the driveshaft under the step, including
        # the extra rise at the lower suspension setting.
        def riser(x):
            low=.447+.049*smooth((.118-abs(x))/.073)
            edges=[(-.0025,.5755),(-.0025,low+.0055),(-.001,low+.0015),
                   (.003,low),(.009,low+.0015),(.0105,low+.0055),(.0105,.5755)]
            return [V((x,y,start+dz)) for dz,y in edges]
        rows=[riser(x) for x in [-.685,*rng(-.125,.125,32),.685]]
        grid("Cabin",rows[::-1],loop=True)
        plate("Cabin",rows[0],-X)
        plate("Cabin",rows[-1],X)
