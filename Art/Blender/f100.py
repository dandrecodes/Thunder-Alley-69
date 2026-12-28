"""1956 Ford F-100, short 110-inch chassis, small backlight, 272 V8.

Longitudinal stations are in metres aft of the front spindle. The windshield
returns all the way to the door cut. The painted header, gutter, knee in the
door stamping and rear cab corners are unique to this cab.
"""
def f100():
    global Belt,SW,SWt,Rear,RearT,DA,DB,hoodend,roofheight,hw
    Belt=1.354
    SW=Zf+.506
    SWt=Zf+.708
    DA=Zf+.665
    DB=Zf+1.584
    RearT=Zf+1.694
    Rear=Zf+1.758
    hoodend=Zf+.454
    roofheight=1.823
    hw=.857
    def P(x,y,d):return V((x,y,Zf+d))
    def curve(data,count=4):return spline([P(*q) for q in data],count)
    def points(rows,steps=4):
        # A common parameter through the stations keeps adjacent patches welded.
        curves=[spline([(row[i],0,0) for row in rows],steps) for i in range(len(rows[0]))]
        return list(zip(*[[p.x for p in curve] for curve in curves]))
    def rounded(mat,p,w,h,r,normal=Z):
        u,v,n=basis(normal)
        plate(mat,[p+u*x+v*y for x,y in rect(w,h,r,6)],n)
    def inside(mat,edge,inset,hint):
        grid(mat,[[q,q+inset] for q in edge],hint)
    def fillet(a,b,t):return a+(b-a)*t
    def housing(d,front):
        # Leave the lip clear at both steering locks and on lowered springs.
        z=d if front else d-B
        radius=T*.5+(.074 if front else .061)
        return T*.5+.059+sqrt(max(0,radius**2-z**2))
    node("Bulkhead",P(0,.74,.459))
    with group("Frame"):
        early_frame(pickup56=True)
        pan(.427)
        # Firewall above the transmission and rolled front floor.
        # Recess the center of the firewall around the distributor.
        def fire(x):
            back=.483+.116*smooth((.319-abs(x))/.066)
            return [P(x,h,back+d) for h,d in [(.676,-.022),(1.346,-.022),(1.346,.022),(.676,.022)]]
        grid("Paint",[fire(x) for x in rng(-.629,.629,50)],loop=True)
        for s in (-1,1):plate("Paint",fire(s*.629),X*s)
        for s in (-1,1):
            box("Paint",P(s*.456,.644,.493),(.396,.324,.053),.017)
            for j in range(3):
                box("Paint",P(s*(.326+.118*j),.926,.459),(.071,.549,.014),.006,radius=.029)
            # The front apron bridges the wheel opening inside the fender.
            apron=[]
            for d in rng(-.629,.506,45):
                base=max(.521,housing(d,True))
                apron.append([P(s*.596+x,(1.029+base)*.5+y,d) for x,y in rect(.033,1.029-base,.011)])
            grid("Paint",apron,loop=True)
            for row,n in [(apron[0],-Z),(apron[-1],Z)]:plate("Paint",row,n)
            box("Black",P(s*.508,.426,1.174),(.521,.035,1.131),.009)
            box("Iron",P(s*.488,.518,.317),(.051,.045,.103),.009)
    # A gently crowned door skin, turning under at the rocker. Below the wrap
    # the door's leading edge reaches further forward than the upright post.
    def thickness(y):
        return .827-.042*(1-smooth((y-.447)/.28))-.021*smooth((y-1.17)/.112)-.011*smooth((y-1.29)/.07)
    def side(s,d,y):
        width=thickness(y)-.153*smooth((.865-d)/.484)-.012*((d-1.106)/.928)**2
        return P(s*width,y,d)
    def corner(s,t,y):
        q=side(s,1.586,y)
        return q+V((-s*.165*(1-cos(t)),0,.169*sin(t)))
    with group("Cab"):
        # A rolled joint at the lower back of the cab. Leave room for the separate box.
        ys=[.449,.453,.463,.48,.525,.615,.73,.886,1.012,1.14,1.184,1.215,1.24,1.261,1.276,1.287,1.311,1.344,1.357]
        for s in (-1,1):
            grid("Paint",[[corner(s,t,y) for t in rng(0,pi/2,14)] for y in ys],X*s+Z)
            for y in [.465,1.258]:
                pipe("Paint",[corner(s,t,y) for t in rng(0,pi/2,16)],.004,6)
            lo=[y for y in ys if y<=1.276]
            hi=[1.282]+[y for y in ys if y>1.276]
            for a,b,levels in [(.436,.661,lo),(.436,.856,hi)]:
                grid("Paint",[[side(s,d,y) for d in rng(a,b,14)] for y in levels],s*X)
            for y in rng(1.059,1.237,11):
                a=side(s,.513,y)+X*s*.002
                b=side(s,.613,y)+X*s*.002
                line("Shadow",a,b,.0044,6)
                line("Paint",a+Y*.005,b+Y*.005,.005,7)
            box("Seal",P(s*.684,.864,.672),(.041,.817,.047),.017)
            box("Paint",P(s*.758,.426,1.108),(.076,.035,.898),.01)
            # Bottom of the door opening, and the steel turned rear jamb.
            box("Paint",P(s*.73,.42,1.111),(.16,.046,1.033),.011)
            box("Paint",P(s*.755,.875,1.614),(.105,.859,.051),.019)
        # The center of the rear cab wall rises over the propeller shaft.
        def backwall(x,h):
            p=corner(1,pi/2,h)
            return P(p.x*x,h+.063*smooth((.138-abs(x*p.x))/.068)*smooth((.594-h)/.092),1.755)
        grid("Paint",[[backwall(x,y) for x in rng(-1,1,42)] for y in ys],Z)
        box("Cabin",P(0,1.032,1.73),(1.318,.606,.031),.013)
    # The center is raked but the outer corners roll back into nearly vertical
    # pillars. A single gasket follows the complete compound curve.
    def wind(u,v):
        k=abs(u)
        theta=k*pi/2
        x=lerp(.776,.719,v)*sin(theta)
        # The center glass slopes by about 25 degrees from vertical, but both
        # ends turn back to the same door post. The dogleg stays in the door.
        d=lerp(.52,.708,v)+lerp(.319,.131,v)*(.138*k*k+.862*(1-cos(theta))**2.35)
        y=lerp(1.403-.023*k*k,1.799-.014*k*k,v)
        y+=.046*smooth((k-.84)/.16)*((1-v)**6-v**6)
        return P(x if u>=0 else -x,y,d)
    us=rng(-1,1,56); vs=rng(0,1,14)
    with group("Windshield"):
        outline=[wind(u,0) for u in us[:-1]]+[wind(1,v) for v in vs[:-1]]
        outline+=[wind(u,1) for u in us[:0:-1]]+[wind(-1,v) for v in vs[:0:-1]]
        grid("Glass",[[wind(u,v) for u in us] for v in vs],-Z)
    with group("Cowl"):
        pipe("Seal",outline,.013,10,True)
        # The pressing rolls off the cowl into the gasket and follows the hood seam.
        def cowl(u,t):
            q=wind(u,0)
            r=P(q.x,1.349-.042*abs(u)**1.4,.46+.37*abs(u)**4)
            r.x*=1-.077*(1-abs(u)**5)
            return r.lerp(q,t)+Y*(.008*sin(t*pi))
        grid("Paint",[[cowl(u,t) for u in us] for t in rng(0,1,8)],Y)
        # Turn the underside into the dogleg, leaving room for the moving jamb.
        grid("Paint",[[cowl(u,0),cowl(u,0)-Y*lerp(.151,.021,smooth((abs(u)-.674)/.182))]
                      for u in us],-Z)
        for s in [-1,1]:
            for i in range(2):
                q=P(s*(.27+.088*i),1.328,.468)
                cyl("Nickel",q,Y,.015,.036,16)
            # Both wipers park low. Their blades curve across the glass.
            path=[wind(s*u,.052)+V((s*.002,0,-.005)) for u in rng(.049,.489,16)]
            pipe("Seal",path,.0062,6)
            pipe("Nickel",[p+Y*.006-Z*.003 for p in path],.0039,6)
            q=wind(s*.46,0)-Z*.027-Y*.016
            cyl("Chrome",q,-Z,.017,.025,16,.004)
            hose("Polish",[q,q-Z*.014,path[9]-Z*.014,path[8]],.0052,8)
    # The roof, gutters and backlight all share the top edge of the door frame.
    def post(s,d,y):
        v=clamp((y-1.354)/.467)
        width=lerp(.794,.724,v)+.006*sin(pi*v)-.01*((d-1.2)/.41)**2
        return P(s*width,y,d)
    # Upper rear panel wraps onto the side. Keep a real opening for the cab glass.
    def back(s,t,v):
        q=post(s,1.586,lerp(1.357,1.819,v))
        return q+V((-s*(.165-.046*v)*(1-cos(t)),0,(.169-.048*v)*sin(t)))
    def window(u,v):
        return P(u*lerp(.593,.58,v),lerp(1.487,1.741,v)+.033*(abs(u)**16)*((1-v)**5-v**5),lerp(1.745,1.718,v)+.004*(1-u*u))
    with group("CabRoof"):
        vs=rng(0,1,14)
        us=rng(-1,1,36)
        grid("Glass",[[window(u,v) for u in us] for v in vs],Z)
        outline=[window(u,0) for u in us[:-1]]+[window(1,v) for v in vs[:-1]]
        outline+=[window(u,1) for u in us[:0:-1]]+[window(-1,v) for v in vs[:0:-1]]
        pipe("Seal",outline,.0127,9,True)
        def endwall(u,v):
            q=back(1,pi/2,v)
            return V((q.x*u,q.y,q.z+.006*(1-u*u)))
        for v in [0,1]:
            grid("Roof",[[window(u,v),endwall(u,v)] for u in us],Z)
        for s in (-1,1):
            grid("Roof",[[window(s,v),endwall(s,v)] for v in vs],Z)
            grid("Roof",[[back(s,t,v) for t in rng(0,pi/2,14)] for v in vs],s*X+Z)
            grid("Paint",[[wind(s,v),post(s,.86,lerp(1.357,1.819,v))] for v in vs],X*s)
            front=[post(s,.86,lerp(1.357,1.819,v)) for v in vs]
            grid("Seal",[[p,p-X*s*.047,p-X*s*.047+Z*.016] for p in front],X*s+Z)
            grid("Paint",[[wind(s,0),post(s,.86,1.36),side(s,.856,1.282)],
                        [wind(s*.817,0),side(s,.684,1.357),side(s,.636,1.282)]],X*s)
            pipe("Roof",[back(s,t,0) for t in rng(0,pi/2,16)],.0078,8)
        pipe("Roof",[endwall(u,0) for u in us],.0078,8)

        # Form the roof edge around the windshield, both doors and the back of the cab.
        # Sections contract about the crown, so the perimeter is a continuous roll.
        front_edge=[wind(u,1) for u in rng(-1,1,48)]
        base=[V((p.x,min(1.824,p.y+.025),p.z-.059+.03*(abs(p.x)/.719)**7)) for p in front_edge]
        grid("Roof",[[a,a.lerp(b,.66)-Y*.008,b] for a,b in zip(front_edge,base)],-Z)
        def flankedge(s):
            return [post(s,d,1.819) for d in rng(.858,1.586,12)]+[back(s,t,1) for t in rng(0,pi/2,12)[1:]]
        perimeter=base+flankedge(1)+[endwall(u,1) for u in rng(1,-1,18)[1:-1]]+flankedge(-1)[::-1]
        center=P(0,H,1.207)
        def crown(p,t):
            z=lerp(p.z,center.z,t)
            x=lerp(p.x,center.x,t)
            y=lerp(p.y,H,sqrt(max(0,1-(1-t)**8))*.493+.507*(1-(1-t)**2))
            return V((x,y,z))
        rings=[[crown(p,t) for p in perimeter] for t in [0,.002,.006,.016,.036,.063,.093,.135,.195,.265,.351,.46,.59,.75,.93]]
        grid("Roof",rings,Y,loop=True)
        plate("Roof",rings[-1],Y)
        pipe("Roof",perimeter,.009,9,True)
        lining=[[v-Y*.029 for v in row[::2]] for row in rings[::2]]
        grid("Weave",lining,-Y,loop=True)
        plate("Weave",lining[-1],-Y)
        for s in (-1,1):
            pipe("Roof",[q+X*.009*s for q in flankedge(s)],.008,8)
            # Continue the lower rear jamb behind the door window and into
            # the header, leaving the moving sash its full 40 mm depth.
            jamb=[back(s,0,v) for v in vs]
            header=[post(s,d,1.819) for d in rng(.86,1.586,12)]
            for path,normal,lip in [(jamb,-Z,-Z*.021),(header,-Y,-Y*.027)]:
                inner=[p-X*s*.047 for p in path]
                grid("Roof",[path,inner],normal)
                grid("Seal",[inner,[p+lip for p in inner]],s*X)
            q=front_edge[0 if s<0 else -1]
            plate("Paint",[q,base[0 if s<0 else -1],flankedge(s)[0],post(s,.857,1.754)],X*s)
    for s in (-1,1):
        outward=X*s
        hinge=P(s*.793,1.024,.66)
        with group("DoorLeft" if s<0 else "DoorRight",hinge):
            low=[y for y in ys if y<=1.276]
            high=[y for y in ys if y>=1.276]
            for a,levels in [(.665,low),(.861,high)]:
                grid("Paint",[[side(s,d,y) for d in rng(a,1.581,18)] for y in levels],outward)
            # The dogleg below the windshield is in the door seam, not in the glass.
            cut=[side(s,.665,y) for y in low]+[side(s,d,1.276) for d in rng(.667,.861,8)]+[side(s,.861,y) for y in high[1:]]
            aft=[side(s,1.581,y) for y in ys]
            for edge,n in [(cut,-Z),(aft,Z)]:
                inside("Paint",edge,-outward*.075,n)
                pipe("Seal",edge,.0027,6)
            sill=[side(s,d,.449) for d in rng(.665,1.581,19)]
            inside("Paint",sill,-outward*.073,-Y)
            pipe("Seal",sill,.0036,6)
            # Stamped side sash with radiused corners, vertical vent and rubber channels.
            def glass(u,v):
                k=abs(2*u-1)
                y=lerp(1.384,1.753,v)+k**14*(.034*(1-v)**6-.045*v**6)
                d=lerp(.918,1.513,u)
                return post(s,d,y)-outward*.009
            def edge(u,v):return post(s,lerp(.865,1.578,u),lerp(1.357,1.803,v))
            uu=rng(0,1,26);vv=rng(0,1,14)
            def loop(fn):return ([fn(u,0) for u in uu[:-1]]+[fn(1,v) for v in vv[:-1]]
                                  +[fn(u,1) for u in uu[:0:-1]]+[fn(0,v) for v in vv[:0:-1]])
            pane=loop(glass); surround=loop(edge)
            grid("Glass",[[glass(u,v) for u in uu] for v in vv],outward)
            bead=[(p.lerp(q,.224)+outward*.008) for p,q in zip(pane,surround)]
            grid("Paint",[pane,bead,surround],outward,loop=True)
            grid("Paint",[[p-outward*.04 for p in edge0] for edge0 in [pane,surround]],-outward,loop=True)
            for path in [pane,surround]:
                grid("Paint",[path,[q-outward*.04 for q in path]],outward,loop=True)
            pipe("Paint",bead,.005,7,True)
            pipe("Seal",pane,.0101,8,True)
            pipe("Seal",surround,.0032,6,True)
            grid("Paint",[[side(s,lerp(.861,1.581,u),1.357),edge(u,0)] for u in uu],Y)
            line("Seal",glass(.251,0),glass(.251,1),.014)
            line("Nickel",glass(.251,0)+outward*.009,glass(.251,1)+outward*.009,.007)
            line("Polish",glass(.257,0)+outward*.012,glass(.257,1)+outward*.012,.002)
            line("Bakelite",glass(.204,.149),glass(.274,.133)-outward*.017,.009)
            # Outer handle, keyed lock and the narrow waist crease.
            p=side(s,1.541,1.235)
            pipe("Paint",[side(s,d,1.254) for d in rng(.671,1.578,19)],.0046,7)
            # Short, tapered Custom Cab plaque under the wing window.
            plaque=[side(s,d,y)+outward*.006 for d,y in
                    [(.967,1.331),(1.15,1.333),(1.139,1.303),(.98,1.301)]]
            plate("Alloy",plaque,outward)
            grid("Nickel",[[p,p-outward*.008] for p in plaque],cycle=True,soft=False)
            pipe("Chrome",plaque,.003,6,True)
            for d in [1.004,1.075]:
                line("Nickel",side(s,d,1.316)+outward*.008,
                     side(s,d+.047,1.316)+outward*.008,.0031,6)
            handle=[p+outward*a+Z*b for a,b in [(0,0),(.017,.01),(.038,0),(.044,-.082),(.04,-.154),(.031,-.161)]]
            pipe("Chrome",spline(handle,5),.012,9)
            cyl("Chrome",p+outward*.019,outward,.024,.032,18,.006)
            cyl("Seal",p+outward*.036,outward,.015,.008,20)
            cyl("Nickel",p+outward*.041,outward,.011,.009,20)
            if s<0:
                cyl("Chrome",p-Y*.048+outward*.008,outward,.013,.018,16)
                line("Seal",p-Y*.043+outward*.018,p-Y*.053+outward*.018,.002)
            # Painted steel door card, inside latch, wind-up handle and oblong embossing.
            box("Paint",P(s*.725,.866,1.151),(.837,.793,.072),.017,R('Y',pi/2),.046,4)
            box("Paint",P(s*.736,1.332,1.222),(.711,.069,.048),.013,R('Y',pi/2),.021)
            for y in [.678,.744,.81,.876]:
                box("Paint",P(s*.691,y,1.146),(.689,.041,.029),.012,R('Y',pi/2),.02,4)
            rim("Paint",P(.69*s,.802,1.148),outward,.743,.438,.081,.008)
            for d,turn in [(.943,.89),(1.387,-.11)]:
                p=P(s*.685,1.129,d)
                n=-outward
                cyl("Chrome",p,n,.027,.022,21,.006)
                q=p+n*.039
                line("Chrome",p,q,.013)
                b=q+Z*(.116*cos(turn))+Y*(.116*sin(turn))
                line("Chrome",q,b,.0103)
                if turn>0:cyl("Bakelite",b+n*.01,n,.016,.042,18,.005)
            # Door-mounted stamped arm, ball joint and round four-inch mirror.
            q=post(s,.911,1.348)
            p=q+V((s*.175,.095,.047))
            cyl("Chrome",q,outward,.028,.029,24,.006)
            hose("Chrome",[q,q+outward*.071,p-Y*.033,p],.009)
            ball("Nickel",p,.018,12,7)
            n=V((-s*.19,0,.982))
            cyl("Chrome",p,n,.062,.027,30,.009)
            ball("Chrome",p-Z*.012,(.056,.056,.019),22,9)
            cyl("Mirror",p+n*.013,n,.054,.006,25)
            torus("Polish",p+n*.017,n,.056,.003,28,7)
        if s<0:
            # The gas tank filler sits in the cab corner on the driver's side.
            q=corner(s,.67,1.207)
            n=V((-.759,.525,.386)).normalized()
            cyl("Seal",q,n,.044,.041,22,.007)
            cyl("Iron",q+n*.034,n,.029,.064,18)
            cyl("Chrome",q+n*.061,n,.041,.024,24,.007)
            box("Nickel",q+n*.078,(.011,.009,.055),.003,R('Y',.473))

    # The horizontal seam follows the fender crown. Each section covers the
    # entire hood, including its rounded shoulders and the deep sides at the cowl.
    sections=points([
        # center station, center height, half width, lower side, leading edge setback
        (-.811,.95,.605,.932,.052),
        (-.813,.992,.609,.956,.051),
        (-.803,1.036,.618,.987,.046),
        (-.774,1.069,.621,1.013,.043),
        (-.731,1.098,.625,1.026,.037),
        (-.709,1.153,.627,1.033,.039),
        (-.684,1.213,.631,1.043,.045),
        (-.645,1.258,.635,1.05,.055),
        (-.58,1.288,.638,1.057,.057),
        (-.482,1.311,.641,1.062,.049),
        (-.326,1.325,.643,1.067,.035),
        (-.094,1.339,.646,1.071,.017),
        (.124,1.351,.649,1.069,.006),
        (.315,1.355,.654,1.054,0),
        (.42,1.354,.659,1.023,.002),
        (.452,1.35,.663,1.003,-.012)
    ],4)
    def hood(section,u):
        d,h,w,base,wrap=section
        a=abs(u)*pi/2
        r=sin(a)
        t=cos(a)
        y=base+(h-base)*(t**.735)*(.96+.04*t)
        # Squarer transition into near-vertical sides than an ellipse.
        y+=min(.118,(h-base)*.32)*r*r*sqrt(max(0,t))
        x=copysign(w*(r+.116*r*(1-r*r)),u)
        return P(x,y,d+wrap*r*r)
    node("HoodAxis",P(0,1.36,.452))
    with group("Hood",P(0,1.327,.451)):
        us=rng(-1,1,54)
        rows=[[hood(k,u) for u in us] for k in sections]
        grid("Paint",rows,Y)
        inner=[[q-Y*.013-X*q.x*.014+Z*(.026*(1-2*i/(len(rows)-1))**8) for q in row[::2]] for i,row in enumerate(rows[::2])]
        grid("Paint",inner,-Y)
        for i in [0,-1]:
            grid("Paint",[rows[i][::2],inner[i]],Z if i else -Z)
            grid("Paint",[[r[i] for r in rows[::2]],[r[i] for r in inner]],X if i else -X)
        for q in (rows[0],rows[-1],[r[0] for r in rows],[r[-1] for r in rows]):
            pipe("Seal",[p-Y*.004 for p in q],.004,6)
        # Crossmembers and braces are pressed to the inside of the hood.
        # Follow its sampled inner surface through both shoulder radii.
        def at(index,u):
            i=min(int(index),len(sections)-2)
            p=hood(sections[i],u)
            return p.lerp(hood(sections[i+1],u),index-i)
        def backing(i,u):
            q=at(i,u)
            return q-Y*.013-X*q.x*.014+Z*(.026*(1-i/60)**8)
        profile=[(-1,-.002),(-.829,.002),(-.631,.014),
                 (-.491,.018),(.491,.018),(.631,.014),(.829,.002),(1,-.002)]
        for i in (31,53):
            grid("Paint",[[backing(i+.86*v,u)-Y*h for v,h in profile]
                          for u in rng(-.748,.748,46)],-Y)
        for s in (-1,1):
            def brace(t):
                u=.314+.19*t-.275*sin(t*pi)
                return 31+22*t,s*u
            grid("Paint",[[backing(i,u+.032*v)-Y*h for v,h in profile]
                          for i,u in map(brace,rng(0,1,34))],-Y)
            for t in (0,1):
                i,u=brace(t)
                screw("Nickel",backing(i,u)-Y*.017,-Y,.009,.006)
        with group("HoodDetails",coachwork.pivots["Hood"],"Hood"):
            pipe("Paint",[p[27]+Y*.002 for p in rows[21:]],.006,8)

        # A die-cast Ford crest sits over the seam of the two hood halves.
        # The gear and lightning bolt identify the truck series. The V8
        # emblem belongs to the grille below, on the fixed nose.
        crest=P(0,1.149,-.735)
        up=Y*cos(.46)+Z*sin(.46)
        out=Y*sin(.46)-Z*cos(.46)
        def mark(u,v,d):
            return crest+X*u+up*v+out*d
        outline=[(-.05,.029),(-.047,.052),(-.041,.061),(-.028,.065),
                 (0,.066),(.028,.065),(.041,.061),(.047,.052),(.05,.029),
                 (.051,.023),(.043,-.044),(.038,-.054),(.029,-.06),
                 (0,-.07),(-.029,-.06),(-.038,-.054),(-.043,-.044),(-.051,.023)]
        def base(x,y):
            # Stop the casting at the curved skin, short of the inner panel.
            h=mark(x,y,0).y
            prev=None
            for row in rows[:31]:
                for a,b in zip(row[24:30],row[25:31]):
                    if a.x<=x<=b.x:
                        p=a.lerp(b,(x-a.x)/(b.x-a.x))
                        if prev is not None and prev.y<=h<=p.y:
                            return prev.lerp(p,(h-prev.y)/(p.y-prev.y))+Z*.0017
                        prev=p
                        break
            raise ValueError("Crest extends beyond the hood")
        bezel=[[base(x,y) for x,y in outline]]
        bezel+=[[mark(x*k,y*k,d) for x,y in outline] for k,d in (
            (1,-.002),(.985,.001),(.952,.002),(.87,.002),(.854,0))]
        grid("Chrome",bezel,out,loop=True)
        plate("Black",bezel[-1],out)
        grid("Red",[[mark(s*w,h,.001) for s in (-1,1)] for h,w in (
            (-.056,.001),(-.047,.031),(-.043,.034),(.019,.041))],out)
        for h in rng(-.044,.018,13):
            w=.034+.007*(h+.044)/.062
            line("Iron",mark(-w,h,.001),mark(w,h,.001),.001,5)
        line("Chrome",mark(-.045,.021,.002),mark(.045,.021,.002),.0023,6)
        hub=mark(0,-.014,.0036)
        cyl("Nickel",hub,out,.0195,.006,28,.0013)
        cyl("Black",hub+out*.003,out,.013,.002,28)
        for a in rng(0,tau,16)[:-1]:
            r=X*cos(a)+up*sin(a)
            side=X*sin(a)-up*cos(a)
            grid("Chrome",[[hub+r*d+side*w*k+out*h for k in (-1,1)]
                          for d,w,h in ((.017,.003,.002),(.019,.003,.004),
                                        (.024,.0024,.004),(.024,.0024,-.003))],out)
        edge=[mark(x,y,.009) for x,y in ((.034,-.046),(-.005,-.012),
              (.002,-.012),(-.038,.018),(.005,-.017),(-.002,-.017))]
        plate("Chrome",edge,out)
        pipe("Polish",edge,.0011,6,True)
        cyl("Polish",hub+out*.0036,out,.004,.007,14,.001)
        node("TruckCrest",mark(0,.039,.004),"Hood")

        # Fit the textured side spears to the curved skin at their actual
        # height. Flat plaques can float above the taper against the cowl.
        def hood_side(d,y):
            prev=None
            for row in rows[38:]:
                for a,b in zip(row[40:],row[41:]):
                    if a.y>=y>=b.y:
                        p=a.lerp(b,(a.y-y)/(a.y-b.y))
                        if p.z>=Zf+d and prev is not None:
                            return prev.lerp(p,(Zf+d-prev.z)/(p.z-prev.z))
                        prev=p
                        break
            raise ValueError("Side badge extends beyond the hood")
        for s in (-1,1):
            def badge(d,h,depth):
                p=hood_side(.115+d,1.17+h)
                p.x=s*(p.x+depth)
                return p
            def band(d,t,depth):
                w=smooth((d+.124)/.091)
                low=-.012*w-.047*max(0,1-abs(d)/.077)**2
                high=.005+.011*w
                return badge(d+.015*t*smooth((d-.193)/.055),lerp(low,high,t),depth)
            ds=sorted(set(rng(-.124,.251,35)+[0]))
            blade=[[band(d,t,k) for t,k in (
                (0,-.001),(0,.003),(.081,.005),(.936,.005),(1,.003),(1,-.001))]
                for d in ds]
            grid("Chrome",blade,s*X)
            for i in (0,-1):
                plate("Nickel",blade[i],Z if i else -Z)
            for h in (-.007,-.003,.001,.005,.009,.013):
                pipe("Nickel",[badge(d,h,.005) for d in rng(.041,.249,14)],.0009,5)
            n=V((s,.262,-.023)).normalized()
            a=badge(0,.026,.005)
            cyl("Black",a,n,.043,.012,32,.002)
            cyl("Nickel",a+n*.005,n,.042,.012,32,.004)
            cyl("Bezel",a+n*.011,n,.037,.002,28)
            torus("Chrome",a+n*.011,n,.039,.0026,32,6)
            node("TruckMedal"+("L" if s<0 else "R"),a+n*.017,"Hood")
            node("TruckSpear"+("L" if s<0 else "R"),badge(.152,.005,.011),"Hood")
    # Continuous fender pressings. The black return follows the actual arch, so
    # the tire has both an inner tub and daylight above the tread.
    def wing(s,front):
        if front:
            stations=[
                # distance, crown, wheel opening, outer half-width, bend depth
                (-.763,.991,.417,.892,.103),(-.744,1.018,.41,.918,.127),
                (-.685,1.04,.405,.941,.139),(-.567,1.053,.397,.953,.142),
                (-.486,1.062,.391,.957,.147),(-.452,1.065,.396,.956,.146),
                (-.44,1.066,.461,.955,.143),(-.411,1.067,.613,.955,.14),
                (-.371,1.068,.746,.954,.133),(-.31,1.069,.808,.955,.124),
                (-.208,1.071,.836,.956,.119),(-.07,1.073,.841,.956,.117),
                (.09,1.071,.838,.956,.123),(.21,1.065,.822,.956,.13),
                (.316,1.053,.776,.955,.136),(.371,1.039,.704,.955,.149),
                (.4,1.029,.59,.955,.166),(.432,1.013,.405,.954,.177),
                (.449,1.003,.337,.951,.18),(.479,.983,.328,.945,.196),
                (.532,.924,.329,.938,.216),(.571,.839,.332,.927,.209),
                (.595,.716,.333,.911,.173),(.614,.547,.334,.89,.112),
                (.623,.416,.334,.86,.056),(.624,.36,.335,.819,.017)]
        else:
            stations=[
                (2.131,.391,.324,.816,.042),(2.125,.501,.324,.873,.115),
                (2.126,.718,.33,.918,.218),(2.141,.847,.331,.937,.221),
                (2.185,.926,.33,.949,.193),(2.252,.969,.326,.955,.161),
                (2.317,.99,.327,.956,.147),(2.348,.995,.336,.956,.141),
                (2.358,.999,.445,.956,.14),(2.369,1.002,.625,.956,.139),
                (2.4,1.009,.756,.956,.134),(2.467,1.016,.794,.956,.124),
                (2.571,1.02,.806,.956,.116),(2.788,1.021,.812,.956,.111),
                (2.968,1.017,.81,.956,.116),(3.091,1.008,.797,.956,.119),
                (3.158,.996,.773,.956,.131),(3.199,.988,.709,.956,.138),
                (3.236,.98,.595,.956,.142),(3.277,.971,.44,.956,.149),
                (3.301,.968,.367,.956,.153),(3.322,.962,.357,.956,.154),
                (3.47,.908,.36,.949,.183),(3.525,.847,.361,.934,.191),
                (3.551,.763,.366,.918,.181),(3.561,.59,.371,.896,.142),
                (3.56,.45,.375,.861,.061),(3.553,.399,.378,.823,.013)]
        st=points(stations,4)
        def patch(row):
            d,top,bottom,w,rad=row
            inner=.577 if front else .64
            span=top-bottom
            roll=min(rad,span*.748)
            lip=min(.055,span*.12)
            path=[
                (inner,top-.016),(.662,top-.005),(.715,top),(.773,top-roll*.016),
                (lerp(.773,w,.369),top-roll*.101),(lerp(.773,w,.674),top-roll*.266),
                (lerp(.773,w,.883),top-roll*.528),(w-.004,top-roll*.785),
                (w,top-roll),(w-.002,lerp(top-roll,bottom,.316)),
                (w-.009,lerp(top-roll,bottom,.726)),(w-.014,bottom+lip),
                (w-.019,bottom+lip*.61),(w-.019,bottom+lip*.416),
                (w-.014,bottom+lip*.217),(w-.012,bottom+lip*.076),(w-.016,bottom)]
            if front:
                # A folded gutter below the hood's moving lower flange.
                clearance=1.357-sqrt(max(0,.367**2-(d-.452)**2))
                h=min(top-.013-.035*smooth((-d-.548)/.208),clearance)
                flare=smooth((d+.765)/.494)
                path[0]=(lerp(.619,inner,flare),h-.010-.014*flare)
                path[1]=(.645+.023*flare,h)
            return [P(s*x,h,d) for x,h in path]
        skin=[patch(k) for k in st]
        grid("Paint",skin,X*s+Y)
        edge=[r[-1] for r in skin]
        pipe("Paint",edge,.0065,7)
        grid("Paint",[[p,p-X*s*.026+Y*.002] for p in edge],-Y)
        # Stop the rear liner inboard of the fender return, clear of
        # the rubber snubber on the optional traction bar.
        def depth(p):return .283 if front else min(.283,abs(p.x)-.603)
        grid("Shadow",[[p-X*s*.026+Y*.002,p-X*s*depth(p)+Y*.004] for p in edge],-Y)
        # The apron rises over the steering knuckles and the spring clamps.
        # The rear tub shields the lower ledge of the box behind the tire.
        def skirt(d):
            base=.329+(.19*smooth((.513-abs(d))/.232) if front else 0)
            x=d if front else d-B
            return lerp(base,housing(d,front),smooth((.546-abs(x))/.084))
        grid("Shadow",[[P(.657*s,skirt(d),d),P(.657*s,up-.039,d)] for d,up,*_ in st],X*s)
        # Inner splash shields hide the harness and lower bed pressing
        # through the arch, leaving room for the tire at full steering lock.
        def splash(t):
            d=t if front else t+B
            high=skirt(d)+.037
            if not front:
                low=.439+.059*smooth((.145-abs(t))/.083)
                return [P(s*.581,low,d),P(s*.581,high,d),P(s*.66,high+.018,d)]
            # Leave the battery shelf in front and tuck the lower apron
            # inboard of the master cylinder as the tire swings inwards.
            low=.405+.265*smooth((.452-abs(t))/.165)
            low=lerp(low,.457,smooth((t+.055)/.139))
            low=lerp(low,max(low,.767),smooth((.077-abs(t))/.036))
            def width(y):
                top=.556+.029*smooth((t-.232)/.098)
                bottom=.505+.042*smooth((-t-.221)/.095)
                return lerp(bottom,top,smooth((y-.608)/.063))
            return [P(s*width(y),y,d) for y in rng(low,high,10)]+[P(s*.66,high+.018,d)]
        grid("Shadow",[splash(t) for t in rng(-.444,.436,54)],X*s)
        for i in ([-1] if front else [0,-1]):
            q=skin[i]
            grid("Paint",[[p,V((p.x,st[i][2],p.z))] for p in q[:9]],Z if i else -Z)
            grid("Paint",[[p,P(.644*s,p.y,st[i][0])] for p in q[8:]],Z if i else -Z)
        if not front:
            pipe("Seal",[P(.657*s,k[1]-.004,k[0]) for k in st],.0054,7)
            return
        # Return toward the headlight opening. A radiused brow joins the two
        # surfaces, instead of a separate block on the front of each fender.
        boundary=[(.602,.918),(.647,.919),(.716,.92),(.766,.914),(.811,.903),(.842,.885),
            (.864,.852),(.879,.816),(.882,.769),(.882,.718),(.882,.613),(.882,.529),
            (.882,.497),(.881,.476),(.878,.466),(.876,.458),(.871,.45)]
        sections=[]
        for i,(x,y) in enumerate(boundary):
            p=skin[0][i];q=P(x*s,y,-.753)
            sections.append([p,p-Z*.022,p.lerp(q,.289)-Z*.032,p.lerp(q,.7)-Z*.034,q-Z*.019,q,q+Z*.103])
        grid("Paint",sections,-Z)
    with group("Fenders"):
        for s in [-1,1]:
            wing(s,True);wing(s,False)
            # Ribbed running board and front bed apron.
            box("Black",P(.775*s,.337,1.406),(.342,.057,1.624),.023,radius=.027,steps=5)
            for i in range(8):
                x=(.668+.033*i)*s
                line("Black",P(x,.366,.617),P(x,.367,2.14),.006)
            box("Paint",P(.672*s,.448,1.971),(.059,.2,.398),.019,radius=.039,steps=4)
            for d in [.829,1.647]:
                # A stepped running-board bracket bridges the exhaust.
                box("Iron",P(.723*s,.31,d),(.369,.051,.068),.01)
                box("Iron",P(.559*s,.359,d),(.046,.111,.068),.01)
                box("Iron",P(.474*s,.401,d),(.212,.038,.068),.009)
            box("Black",P(.822*s,.374,1.227),(.188,.014,.319),.005,radius=.021)
            for i in range(6):
                line("Nickel",P(s*(.753+i*.025),.382,1.081),P(s*(.753+i*.025),.382,1.373),.0038,6)

    # The 1956 grille has a broad upper blade, an inset lower bar and round
    # lamp bezels. A V is pressed into its center, but the top stays nearly flat.
    with group("Nose"):
        box("Shadow",P(0,.696,-.632),(1.787,.528,.059),.019,radius=.151,steps=9)
        for j in range(23):
            y=.477+j*.019
            line("Iron",P(-.827,y,-.671),P(.827,y,-.671),.0034,6)
        # Bend the lower shelf and its rolled lip back into the fenders.
        # The ends stop inside the headlamp pockets.
        shelf=[[P(x*w,h+.031*x**12,z+.027*x*x+.018*x**12)
                for x in rng(-1,1,60)] for h,z,w in [
                    (.378,-.711,.868),(.386,-.774,.878),(.395,-.797,.885),
                    (.41,-.806,.889),(.45,-.805,.891),(.464,-.802,.891),
                    (.474,-.795,.89),(.479,-.781,.886),(.481,-.691,.883)]]
        grid("Paint",shelf,-Z+Y)
        for s in (-1,1):
            plate("Paint",[row[0 if s<0 else -1] for row in shelf],X*s)
            # Rolled flange and central opening in the upper blade.
            def front(x,y,n=0):
                return P(x*s,y+.011,-.796+.041*x*x+n)
            def blade(rows):
                section=points(rows,4)
                grid("Chrome",[[front(x,lerp(hi,lo,t),-.011*sin(pi*t)) for t in [0,.065,.15,.32,.62,.85,.95,1]]
                               for x,hi,lo in section],-Z)
                for i in [1,2]:
                    rail=[front(r[0],r[i]) for r in section]
                    pipe("Polish",rail,.0054,7)
                    inside("Nickel",rail,Z*.044,Y if i==1 else -Y)
            blade([(0,.833,.667),(.027,.831,.683),(.082,.829,.707),(.175,.827,.709),(.422,.822,.702),(.481,.822,.696),(.541,.822,.681),(.585,.823,.663),(.639,.832,.667),(.69,.836,.68)])
            blade([(0,.658,.602),(.035,.642,.604),(.092,.635,.607),(.29,.636,.609),(.407,.637,.61),(.462,.642,.609),(.491,.672,.609),(.539,.712,.608),(.581,.721,.61),(.665,.694,.597)])
            hose("Chrome",[front(x,y,-.014) for x,y in [(0,.643),(.028,.674),(.067,.698),(.132,.711),(.196,.71)]],.011,10)
            hose("Polish",[front(x,y,-.012) for x,y in [(.043,.61),(.026,.626),(.07,.649)]],.006,8)
            # The one-year V8 emblem sits on the broad center of the grille.
            edge=[front(x,y,-.023) for x,y in [(0,.685),(.052,.733),(.156,.803),(.061,.775),(0,.752)]]
            plate("Nickel",edge,-Z)
            grid("Nickel",[[p,p+Z*.024] for p in edge],cycle=True,soft=False)
            pipe("Polish",edge,.0041,7,True)
            line("Chrome",front(0,.696,-.028),front(.136,.795,-.028),.0073,8)
            if s<0:
                line("Chrome",front(0,.77,-.034),front(0,.77),.0054,9)
                for y,r in [(.793,.014),(.762,.017)]:
                    torus("Chrome",front(0,y,-.034),Z,r,.0042,24,7)
            # Two seven-inch sealed beams and the fluted parking lenses.
            q=P(s*.711,.71,-.77)
            lathe("Chrome",q,-Z,[(-.067,.121),(-.032,.136),(-.014,.138),(.003,.132),(.009,.12),(.009,.108)],42)
            torus("Seal",q-Z*.009,Z,.111,.0051,39,8)
            torus("Polish",q-Z*.01,Z,.124,.0063,40,8)
            headlight(q-Z*.011,.095)
            p=P(.71*s,.535,-.764)
            box("Chrome",p,(.153,.104,.065),.019,radius=.028,steps=6)
            box("Lens",p-Z*.031,(.13,.082,.024),.011,radius=.02,steps=6)
            ball("Ivory",p-Z*.041,(.026,.031,.01),16,8)
            for j in range(-6,7):
                line("Bezel",p+V((.009*j,-.032,-.043)),p+V((.009*j,.032,-.043)),.001,4)
            for a in (-1,1):screw("Polish",p+V((a*.057,0,-.043)),-Z,.004,.004)
        # Narrow pressed bumper, with a gentle bow across the center.
    def guard(sign,d,w,h):
        with group("Nose" if sign<0 else "Tail"):
            def face(x):
                return P(x,h,d-sign*(.016*(x/w)**2+.027*(x/w)**14))
            rows=[]
            for x in rng(-w,w,44):
                q=face(x)
                rows.append([q+Y*y+Z*sign*z for y,z in [(.052,-.042),(.058,-.017),(.054,-.005),(.042,0),(.014,.003),(-.044,0),(-.054,-.006),(-.056,-.019),(-.052,-.04)]])
            grid("Chrome",rows,Z*sign)
            for i in [0,-1]:
                plate("Chrome",rows[i],X if i else -X)
            for s in [-1,1]:
                for x in [.412,w-.14]:
                    p=face(s*x)
                    cyl("Polish",p,Z,.011,.015,16,.004)
                # The bumper irons turn inboard to the chassis rails. The
                # rear irons turn upward below the wood floor of the bed.
                path=[(.423,h+.013,.02),(.423,h+.025,.099),
                      (.381,h+.057,.168),(.323,.581 if sign>0 else .457,.247)]
                grid("Iron",[[P(s*x+dx,y+dy,d-sign*dz) for dx,dy in rect(.052,.079,.008,2)[::-sign]]
                             for x,y,dz in path],loop=True)
            box("Iron",face(0)+Z*sign*.006,(.215,.086,.03),.006)
            license_panel(face(0)+Z*sign*.024,sign)
    guard(-1,F-Zf+.047,.951,.346)
    guard(1,Rr-Zf-.048,.846,.425)
    # A 78-inch box on the short chassis. Eight varnished planks with wear
    # strips and carriage bolts sit inside folded sides and hollow rolled lips.
    start=1.792;end=start+78*inch
    floor=.732;top=1.192
    with group("Bed"):
        # The lower bed side turns in just above the rear tire. Cut the
        # outside floorboards and their steel support to follow that shape.
        def inset(d,y):
            return .081*smooth((.494-abs(d-B))/.137)*smooth((.889-y)/.083)
        def rail(mat,x,y,w,h,a,b,r):
            rows=[]
            for d in rng(a,b,66):
                row=[]
                for dx,dy in rect(w,h,r,2):
                    edge=x+dx
                    if abs(edge)>.585:edge-=copysign(inset(d,y+dy),edge)
                    row.append(P(edge,y+dy,d))
                rows.append(row)
            grid(mat,rows,loop=True)
            plate(mat,rows[0],-Z)
            plate(mat,rows[-1],Z)
        box("Paint",P(0,.953,start),(1.29,.478,.038),.011)
        box("Paint",P(0,.633,end), (1.351,.144,.07),.012)
        for d in [start+.07,2.355,3.144,end-.126]:
            relief=inset(d,.635)
            box("Iron",P(0,.635,d),(1.296-2*relief,.095,.092),.01)
        rail("Iron",0,.679,1.298,.032,start,end,.008)
        for j in range(8):
            x=.158*(j-3.5)
            if j in (0,7):
                rail("Wicker",x,floor-.018,.156,.042,start+.01,end-.01,.004)
            else:
                box("Wicker",P(x,floor-.018,(start+end)/2),(.156,.042,end-start-.02),.004)
            if j!=7:
                box("Polish",P(x+.079,floor+.007,(start+end)/2),(.024,.009,end-start-.048),.003)
                for d in [start+.07,2.355,3.144,end-.126]:
                    cyl("Chrome",P(x+.079,floor+.012,d),Y,.006,.004,10)
        for s in [-1,1]:
            fold=[(.609,.561),(.634,.561),(.65,.569),(.65,.705),(.645,.719),(.645,1.103),(.65,1.121),(.732,1.201)]
            fold[5:5]=[(.645,h) for h in rng(.788,.91,9)]
            for offset in [.0,-.012]:
                grid("Paint",[[P((x+offset-inset(d,y))*s,y,d) for x,y in fold]
                              for d in rng(start,end+.031,66)],X*s*copysign(1,.006+offset),soft=False)
            for d in [start,end+.031]:
                grid("Paint",[[P(x*s,y,d),P((x-.012)*s,y,d)] for x,y in fold],Z)
            q=P(.731*s,top,start-.011);p=P(.731*s,top,end+.051)
            line("Paint",q,p,.019,16)
            for endpt,k in [(p,1),(q,-1)]:
                cyl("Shadow",endpt+Z*.001*k,Z,.013,.003,15)
                torus("Paint",endpt,Z,.016,.003,18,6)
            for d in [start+.043,end-.018]:
                box("Paint",P(s*.692,.86,d),(.096,.56,.073),.008)
                box("Seal",P(s*.692,1.14,d),(.067,.003,.045),.001)
                for y in [.682,1.079]:screw("Paint",P(.741*s,y,d),s*X,.008,.004)
            # Cab-to-bed sill and flareside shield lamp. The upper reflector
            # is flat. The bulb sits behind a convex, fluted lower lens.
            box("Paint",P(.679*s,.663,end+.029),(.104,.142,.041),.009)
            cyl("Paint",P(.568*s,.738,end+.053),X,.019,.161,20)
            q=P(.803*s,.679,end+.009)
            center=q-Y*.033+Z*.038
            node("TailLeft" if s<0 else "TailRight",center+Z*.027)
            bracket=[P(s*x,.654,end+d) for x,d in
                     [(.648,-.152),(.65,-.111),(.68,-.111),(.722,-.111),(.772,-.064),(.803,-.064)]]
            grid("Iron",[[p-Y*.028,p+Y*.028] for p in bracket],-Z)
            for p in bracket[2::2]:screw("Nickel",p,-Z,.008,.006)
            screw("Nickel",P(.65*s,.654,end-.13),X*s,.007,.006)
            half=[(0,.087),(.047,.084),(.055,.074),(.055,.045),(.061,.038),
                  (.063,.029),(.06,-.033),(.053,-.063),(.038,-.076),(0,-.086)]
            shield=spline([(x,y,0) for x,y in half]+[(-x,y,0) for x,y in half[-2:0:-1]],3,True)
            def section(w,h,z,y=0):return [q+V((v.x*w,v.y*h+y,z)) for v in shield]
            shell=[section(*r) for r in [(.68,.41,-.073,-.021),(.77,.519,-.064,-.02),
                                        (.979,.946,.004),(.993,.979,.017)]]
            grid("Black",shell,Z,loop=True)
            plate("Black",shell[0],-Z)
            lens=[section(*r) for r in [(1,1,.017),(1,1,.03),(.978,.98,.034)]]
            grid("Brake",lens,Z,loop=True)
            plate("Brake",lens[-1],Z)
            for x in rng(-.044,.044,21):
                line("Ruby",q+V((x,.018,.034)),q+V((x,.075,.034)),.00094,4)
            lathe("Brake",center,Z,[(-.005,.049),(.004,.048),(.011,.044),(.018,.035),(.023,.018),(.024,.008)],36)
            for r in [.009,.014,.019,.024,.029,.034,.039,.044]:
                torus("Ruby",center+Z*(.024-r*r*6.8),Z,r,.0013,32,5)
            for x,y in [(0,.076),(0,-.077),(-.051,.027),(.051,.027)]:
                screw("Nickel",q+V((x,y,.034)),Z,.0036,.003)
    # The pivot sits at the hinge. An embossed script remains legible even
    # from the chase camera and moves with the gate when the bed is opened.
    gate=P(0,.738,end+.053)
    with group("Trunk",gate):
        box("Paint",gate+Y*.218,(1.244,.396,.039),.011,radius=.019,steps=4)
        box("Paint",gate+V((0,.215,.019)),(.836,.376,.021),.009,radius=.016)
        for s in (-1,1):
            box("Paint",gate+V((s*.431,.215,.025)),(.047,.371,.046),.017,radius=.014)
            cyl("Paint",gate+V((s*.421,0,0)),X,.019,.117,14)
            for y in [.046,.387]:
                screw("Polish",gate+V((s*.601,y,.02)),Z,.01,.006)
            p=gate+V((s*.59,.433,.031))
            q=p+V((s*.096,0,.007))
            torus("Nickel",p,X,.024,.006,16,6)
            line("Polish",p-X*s*.035,q,.008)
            # The release pins travel with the gate when unlatched.
            cord=[p,p+V((-.044*s,-.041,.024)),p+V((-.099*s,-.159,.046)),p+V((-.043*s,-.174,.05)),p+V((.033*s,-.126,.041)),q]
            hose("Tyre",cord,.0095,8)
            for i in range(5):
                torus("Nickel",q+V((s*.005,-.0194*i,.01)),X if i%2 else Z,.012,.0024,12,6)
        for y in [.033,.425]:
            line("Paint",gate+V((-.617,y,.029)),gate+V((.617,y,.029)),.019,14)
        # Raised block lettering in the original stamp, in the truck's own paint.
        letters=[
            [[(0,0),(0,1),(1,1)],[(0,.54),(.68,.54)]],
            [[(.17,0),(0,.15),(0,.85),(.17,1),(.83,1),(1,.85),(1,.15),(.83,0),(.17,0)]],
            [[(0,0),(0,1),(.83,1),(1,.87),(1,.64),(.78,.5),(0,.5)],[(.5,.5),(1,0)]],
            [[(0,0),(0,1),(.741,1),(1,.77),(1,.23),(.741,0),(0,0)]]]
        for j,letter in enumerate(letters):
            p=gate+V(((j-1.5)*.199-.037,.178,.032))
            for segment in letter:
                pipe("Paint",[p+V((.069*x,.069*y,0)) for x,y in segment],.007,8)

    # The truck dashboard is steel with a raised half-moon binnacle. It clears
    # the leading edge of the door and stays behind the firewall at all times.
    instruments.number=0
    with group("Dashboard"):
        # A single rolled pressing across the dash. The ends curve into
        # the jambs so neither return can stick through the hood corners.
        shell=points([(1.353,.526),(1.361,.574),(1.364,.66),(1.355,.715),(1.339,.744),
                      (1.304,.751),(1.285,.746),(1.274,.73),(1.237,.727),
                      (1.136,.727),(1.036,.726),(1.019,.708),(1.018,.686)],4)
        def dash_edge(k,y,d):
            a=abs(k)
            x=k*(.633+.068*smooth((y-1.299)/.052))
            return P(x,y-.017*a**10,lerp(d,.68,a**17))
        xs=rng(-1,1,54)
        grid("Paint",[[dash_edge(u,y,d) for u in xs] for y,d in shell],Y+Z)
        for s in (-1,1):
            path=[dash_edge(s,y,d) for y,d in shell]
            grid("Paint",[[q,q-Z*.052-Y*.016+X*s*.022] for q in path],X*s+Z)
            box("Paint",P(s*.633,.902,.586),(.059,.805,.131),.023,radius=.028)
            box("Seal",P(s*.645,.892,.646),(.026,.75,.026),.009)
            grid("Paint",[[P(s*.626,y,.645),P(s*.633,y,.671),P(s*.645,y,.744)] for y in [.844,1.219,1.322]],-X*s)
            grid("Paint",[[P(s*.637,y,.575),P(s*.724,y,.762),P(s*.738,y,.827)] for y in [1.298,1.348,1.381]],-X*s)
            box("Cabin",P(s*.46,.767,.713),(.451,.606,.033),.012)
            box("Cabin",P(s*.66,.76,.732),(.025,.552,.213),.01)
            # Ribbed rubber mat ends ahead of the two seat runners.
            box("Seal",P(s*.467,.4535,.923),(.41,.019,.389),.006,radius=.008)
            for j in range(7):
                line("Tyre",P(s*(.297+.054*j),.463,.76),P(s*(.297+.054*j),.463,1.094),.002)
        box("Cabin",P(0,.951,.71),(.5,.257,.05),.013)
        box("Seal",P(0,.833,.816),(.514,.024,.257),.009,radius=.011)
        # Heater grille under the passenger side and the foot-operated vents.
        heat=P(.416,.897,.77)
        box("Bakelite",heat,(.339,.197,.121),.021,radius=.029,steps=5)
        rim("Nickel",heat+Z*.06,Z,.307,.164,.019,.0036)
        for i in range(16):
            y=.009*(i-7.5)
            line("Iron",heat+V((-.145,y,.061)),heat+V((.145,y,.061)),.0026,6)
        for s in (-1,1):cyl("Nickel",heat+Z*.064+X*.101*s,Z,.017,.018,18,.003)
        c=P(-.367,1.202,.768)
        half=[V((sin(q),cos(q),0)) for q in rng(-pi/2,pi/2,48)]
        grid("Paint",[[c+t*r+Z*z for t in half] for r,z in [(.123,-.188),(.196,-.107),(.21,-.048),(.207,-.006),(.198,.002)]],Y)
        pipe("Chrome",[c+t*.195 for t in half],.006,8)
        plate("Dials",[c+t*.194 for t in half],Z)
        for r in [.109,.178]:
            pipe("Cluster",[c+Z*.003+V((sin(a),cos(a),0))*r for a in rng(-1.147,1.147,38)],.0017,6)
        span=1.079
        for j in range(51):
            a=span*(j/25-1)
            instruments.tick(c+Z*.003,a,.121,.013 if j%5==0 else .006,.0012)
            if j%5==0:
                instruments.mark(c+Z*.005+V((sin(a),cos(a),0))*.149,str(j*2),.025)
        instruments.mark(c+Y*.097+Z*.004,"MPH",.009)
        instruments.arrow(c+Z*.009,.174,.0031,"Speed",span,100)
        box("Bezel",c+Y*.021+Z*.015,(.38,.058,.008),.003,radius=.017)
        for j,label in enumerate(["FUEL","OIL","ODO","GEN","TEMP"]):
            p=c+V(((j-2)*.071,.022,.02))
            box("Dials",p,(.066,.035,.003),.001,radius=.003)
            if label=="ODO":instruments.mark(p+Z*.003,"ODO",.015)
            else:instruments.mark(p+Y*.003+Z*.003,label,.011)
            if label in ("FUEL","TEMP"):
                for k in range(7):instruments.tick(p-Y*.011+Z*.002,(k-3)*.27,.019,.004,.00075)
                if label=="TEMP":instruments.arrow(p-Y*.011+Z*.004,.017,.0013,"Temp",.89,84)
                else:instruments.tick(p-Y*.011+Z*.003,.152,.017,.018,.001,"Pointer")
        # A small aftermarket tach under the dash is separate from the stock scale.
        p=P(-.063,1.132,.817)
        box("Iron",p-Z*.066,(.028,.056,.103),.009)
        cyl("Black",p-Z*.016,Z,.057,.048,32,.007)
        instruments.dial(p,.051,"Tach",7,1,2.315)
        for j in range(5):
            q=P(-.563+j*.096,1.116,.739)
            cyl("Nickel",q,Z,.022,.027,22,.003)
            cyl("Bakelite",q+Z*.026,Z,.015,.038,18,.006)
            cyl("Bezel",q+Z*.046,Z,.009,.003,16)
        for j in range(2):
            q=P(.042+j*.077,1.083,.751)
            cyl("Chrome",q,Z,.015,.034,15,.004)
            cyl("Bakelite",q+Z*.022,Z,.013,.024,18,.003)
        instruments.glove_lid(P(.356,1.157,.728),.393,.193,"Paint")
        foot_controls()
        for s in [-1,1]:
            p=P(s*.348,1.799,.859)
            line("Nickel",p-X*.183,p+X*.183,.007)
            box("Weave",p+V((0,.018,.054)),(.397,.022,.137),.008,R('X',-.194),.01)
        p=P(-.034,1.666,.863)
        q=P(-.034,1.806,.804)
        line("Nickel",p,q,.008)
        ball("Black",q,.014,12)
        box("Nickel",p,(.211,.072,.035),.011,R('Y',-.09),.021,3)
        box("Mirror",p+Z*.02,(.198,.062,.008),.003,R('Y',-.09),.017)
        node("InsideMirror",p+Z*.0243)
    hub=P(-.367,1.177,.991)
    axis=V((0,.318,.948)).normalized()
    with group("Column"):
        line("Black",hub-V((0,.396,.45)),hub,.029)
        cyl("Bakelite",hub-axis*.073,axis,.052,.09,28,.014)
        for s in (-1,1):
            p=hub-axis*.096
            q=p+V((s*.207,.044,.025))
            line("Polish",p,q,.009)
            cyl("Bakelite",q,X,.018,.073,18,.008)
    with group("Steering",hub):
        u,v,n=basis(axis)
        torus("Bakelite",hub,n,.198,.014,64,11)
        for theta in [1.074,-1.074,pi]:
            r=sin(theta)*u+cos(theta)*v
            tangent=cos(theta)*u-sin(theta)*v
            vtx=[hub+r*t+tangent*width+n*(.032-t*.163) for t,width in
                [(.035,-.021),(.149,-.013),(.198,-.018),(.198,.018),(.149,.013),(.035,.021)]]
            plate("Bakelite",vtx,n)
            pipe("Bakelite",vtx,.0045,7,True)
            for j in range(4):
                t=.061+.024*j
                p=hub+r*t+n*(.037-t*.163)
                line("Nickel",p-tangent*.019,p+tangent*.019,.0031,6)
        cyl("Bakelite",hub,n,.056,.084,32,.009)
        cyl("Chrome",hub+n*.047,n,.05,.018,32,.006)
        cyl("Inlay",hub+n*.057,n,.042,.009,32,.003)
        torus("Nickel",hub+n*.062,n,.035,.002,28,6)
        for s in [-1,1]:
            line("Chrome",hub+n*.064-v*.018,hub+n*.064+v*.018+u*s*.019,.0024)
    node("DriverEye",P(-.367,1.652,1.374))
    seats()
    def scoop_seat(u,t):
        # The Ford shoulder uses a squarer section than the earlier cars.
        # Invert its side profile to keep the intake's footprint symmetric.
        x=sin(u*pi*.5)
        r=x
        for _ in range(3):
            r-=(r+.116*r*(1-r*r)-x)/(1.116-.348*r*r)
        return at(lerp(39,50,(t-.322)/.432),asin(r)*2/pi)
    vintage_scoop(scoop_seat,.205,.102,3)
