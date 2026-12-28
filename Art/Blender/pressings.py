"""Model-specific metalwork. Executed inside automobiles.py with its dimension table in scope."""
def charger_filler():
    # The flip cap lies on the rolled shoulder, behind the left sail panel.
    # Seat the escutcheon in the sheet and pitch it with the quarter panel.
    z=Rr-.733
    # Leave a strip of painted metal between the ring and the deck lid.
    u=.397
    q=corner(-1,z,u)
    along=(corner(-1,z+.044,u)-corner(-1,z-.044,u)).normalized()
    across=(corner(-1,z,u+.21)-corner(-1,z,u-.21)).normalized()
    n=along.cross(across).normalized()
    across=n.cross(along).normalized()
    q-=n*.004
    lathe("Nickel",q,n,[(-.014,.053),(.001,.055),(.003,.052),(.004,.047)],48)
    torus("Polish",q+n*.003,n,.049,.0027,48)
    cyl("Seal",q+n*.004,n,.045,.002,48)
    lathe("Chrome",q,n,[(.005,.042),(.008,.043),(.012,.039),(.015,.030)],48)
    cyl("Black",q+n*.015,n,.029,.0018,40)
    torus("Polish",q+n*.016,n,.026,.0013,40)
    hinge=q+along*.043+n*.008
    line("Polish",hinge-across*.016,hinge+across*.016,.0047,12)
    line("Nickel",q-along*.036+n*.011,q-along*.053+n*.008,.005,8)

def chevy_bird():
    """1955 eagle casting. Each fin sits just inboard of a swept wing tip."""
    # The original casting is about 374 by 236 mm, with a long tail that
    # tapers into the hood spear. Seat its center on the original mount.
    nose=hf+.086
    y=hood_skin(0,hf+.286).y
    def point(x,h,z):
        return V((x,y+h+.054*(z-.197),nose+z))
    profile=[]
    for z,w,b,t in ((0,.005,.016,.029),(.008,.009,.019,.036),
                    (.056,.016,.022,.048),(.108,.018,.019,.052),
                    (.168,.014,.014,.046),(.238,.008,.009,.036),
                    (.329,.005,.005,.020),(.374,.003,.003,.011)):
        profile.append([point(w*x,lerp(b,t,r),z) for x,r in (
            (-.78,0),(-1,.15),(-.96,.57),(-.71,.817),(-.23,.966),
            (0,1),(.23,.966),(.71,.817),(.96,.57),(1,.15),(.78,0))])
    grid('Chrome',profile[::-1],loop=True)
    plate('Polish',profile[0],-Z)
    plate('Chrome',profile[-1],Z)
    for z,r in ((.129,.021),(.242,.013)):
        p=hood_skin(0,nose+z)
        lathe('Chrome',p,Y,[(-.004,r),(.001,r*1.19),(.005,r),(.01,r*.61),
                           (.019,r*.57),(.024,r*.75)],20)
    for s in (-1,1):
        def wing(t,u,v):
            z=lerp(.071+.139*t,.182+.053*t,u)
            h=.037+.003*t+.0035*sin(pi*u)+v*(1-.37*t)
            return point(s*(.008+.11*t),h,z)
        rows=[]
        for t in rng(0,1,14):
            rows.append([wing(t,u,h) for u,h in (
                (0,-.003),(0,.001),(.021,.004),(.16,.005),(.66,.004),
                (.96,.002),(1,0),(.99,-.004),(.39,-.005),(.028,-.004))])
        grid('Chrome',rows if s>0 else rows[::-1],loop=True)
        plate('Chrome',rows[-1],X*s)
        # The swept vertical fins are narrow triangular sections with a
        # rolled leading edge, separate from the long central spear.
        fins=[]
        for t in rng(0,1,7):
            x=s*(.084+.003*t)
            front=.171+.042*t
            width=.049-.033*t
            y0=.038+.037*t
            fins.append([point(x+s*dx*(1-.71*t),y0,front+u*width)
                         for dx,u in ((0,0),(-.003,.08),(-.004,.35),
                                      (-.002,1),(.002,1),(.004,.35),(.003,.08))])
        grid('Chrome',fins if s>0 else fins[::-1],loop=True)
        plate('Polish',fins[-1],Y)


def chevy_shield(center):
    """Seat the quartered hood badge on the curved lip of the 210."""
    def point(x,dy,d):
        y=center.y+dy
        u=x/(hoodwidth(hf)-.004)
        for _ in range(2):
            high=hood_skin(u,hf).y
            t=acos(clamp((y-.765+.018*u*u)/(high-.765+.018*u*u)))*2/pi
            u=x/((hoodwidth(hf)-.004)*(1-.059*t*t))
        return V((x,y,hood_roll(u,t).z-d))
    _chevy_medallion(point,-Z)


def _chevy_medallion(point,normal):
    # The same quartered shield sits on the hood and the wider trunk handle.
    left=[(-.142,.026),(-.041,.026),(-.037,.022),(0,.022)]
    edge=left+[(-x,y) for x,y in left[-2::-1]]
    right=[(.127,.014),(.124,.01),(.129,.002),(.13,-.004),(.127,-.01),
           (.12,-.013),(.061,-.02),(0,-.026)]
    edge+=right+[(-x,y) for x,y in right[-2::-1]]
    rows=[[point(k*x,h*y,d) for x,y in edge] for k,h,d in (
        (.993,.99,-.005),(1,1,.004),(.975,.92,.008),(.924,.81,.009),
        (.905,.76,.007),(.88,.714,.003))]
    grid('Chrome',rows,normal,loop=True)
    for s in (-1,1):
        for h in (-1,1):
            mat='Red' if s*h>0 else 'Polish'
            def field(x,t):
                y=.0165-.0017*(1-smooth((x-.026)/.018)) if h>0 else -.018+.009*(x/.113)
                return point(s*x,t*y,.006)
            grid(mat,[[field(x,t) for x in rng(0,.113,12)] for t in rng(0,1,5)],normal)
            if mat=='Polish':
                for x in rng(.041,.103,7):
                    pipe('Nickel',[field(x,t)+normal*.0005 for t in (0,.5,1)],.00072,5)
            else:
                for x in (.06,.088):
                    p=field(x,.51)+normal*.001
                    pipe('Gold',[p+V((a,b,0)) for a,b in
                                 ((-.004,.001),(-.003,.0025),(0,-.001),(.003,.0025),(.004,.001))],.0008,5)
                    line('Gold',p-Y*.003,p+Y*.004,.00079,5)
    pipe('Polish',[point(x,0,.0068) for x in rng(-.119,.119,16)],.001,6)
    bow=[(-.039,-.006),(-.012,-.006),(-.012,-.011),(.012,-.011),(.012,-.006),
         (.032,-.006),(.039,.006),(.012,.006),(.012,.011),(-.012,.011),
         (-.012,.006),(-.032,.006)]
    for k,mat,d in ((1.1,'Chrome',.008),(1,'Blue',.0092)):
        loop=[point(k*x,k*v,d) for x,v in bow]
        grid(mat,[loop,[p-normal*.004 for p in loop]],normal,loop=True)
        plate(mat,loop,normal)


def chevy_blade():
    """Recessed center and full rolled corners of the 1955 front bumper."""
    end=arch_limits(Zf)[0]-F-.016
    def section(x,angle=0,t=0):
        s=copysign(1,x)
        k=smooth((abs(x)-.563)/.146)
        # The center follows the grille. The higher, fuller ends project
        # forward and curl back up toward each front wheel opening.
        z=F+.027+.018*(x/.731)**2-.037*k
        z+=.193*(1-cos(angle))
        x+=s*.210*sin(angle)
        rows=[]
        for d,v in ((.118,-.052),(.095,-.069),(.069,-.076),(.036,-.075),
                    (.011,-.071),(.003,-.065),(.001,-.053),(0,-.04),
                    (.004,-.021),(.013,.006),(.025,.031),(.043,.051),
                    (.059,.065),(.074,.073),(.084,.076),(.113,.077),
                    (.128,.073),(.138,.065),(.142,.052)):
            a=(v+.076)/.153
            top=clamp(a)
            profile=v*(1+.067*k)+.027*k
            roll=.017*(1-top)**1.2
            # Fold the terminal edge back into the fender, rounding both
            # the upper heel and the trailing corner of the lip.
            length=end-.011-.045*(1-sqrt(4*top*(1-top)))-.009*(1-top)
            station=lerp(z,F+length,t)
            tuck=.022*(1-top)**2+.019*smooth((t-.769)/.231)
            xx=x-s*(d+tuck)*sin(angle)
            yy=.372+profile*(1-.214*t*t)+.017*top*sin(angle)**2+.014*t
            rows.append(V((xx,yy,station+(d+roll)*cos(angle))))
        return rows
    rows=[section(x) for x in rng(-.731,.731,68)]
    for s in (-1,1):
        turn=[section(s*.731,a) for a in rng(0,pi*.5,18)[1:]]
        turn.extend(section(s*.731,pi*.5,t) for t in rng(0,1,15)[1:])
        plate('Chrome',turn[-1],Z)
        rows=turn[::-1]+rows if s<0 else rows+turn
        for a,t in ((.911,0),(pi*.5,.581)):
            q=section(s*.731,a,t)[7]
            screw('Chrome',q,V((s*sin(a),0,-cos(a))),.01,.005)
        # Domed guards turn out at the foot, then narrow under the crest.
        sections=[]
        for y,z,w,d in ((.281,.003,.019,.043),(.284,-.004,.032,.069),
                        (.292,-.013,.038,.094),(.311,-.017,.038,.099),
                        (.333,-.018,.033,.104),(.375,-.018,.028,.117),
                        (.413,-.014,.028,.116),(.438,-.019,.033,.107),
                        (.475,-.028,.036,.096),(.485,-.030,.035,.086),
                        (.491,-.033,.039,.082),(.499,-.032,.04,.078),
                        (.512,-.024,.036,.064),(.523,-.011,.028,.045),
                        (.529,.001,.014,.026)):
            sections.append([V((s*.411+u*w,y,F+z+r*d)) for u,r in (
                (-.79,1),(-1,.71),(-1,.211),(-.94,.11),(-.81,.044),
                (-.49,.008),(0,0),(.49,.008),(.81,.044),(.94,.11),
                (1,.211),(1,.71),(.79,1))])
        grid('Chrome',sections,-Z,loop=True)
        plate('Chrome',sections[0],-Y)
        plate('Chrome',sections[-1],Y)
    grid('Chrome',rows,-Z,loop=True)
    # Retain the existing plate position and fit the bracket to the recess.
    box('Iron',(0,.363,F+.023),(.294,.13,.061),.009)
    license_panel(V((0,.363,F-.017)),-1)


def chevy_grille():
    # The upper corners roll into the hood seam. The sides spread out
    # toward the bumper. One outline locates the return and every bar.
    def half(t):
        upper=clamp((t-.69)/.31)
        lower=clamp((.18-t)/.18)
        return .604-.041*t-.079*(1-sqrt(1-upper**2))-.047*(1-sqrt(1-lower**2))
    def point(x,t,d=0):
        bow=(x/.597)**2
        y=lerp(.478+.008*bow,.742-.024*bow,t)
        return V((x,y,F+.013+.025*t+.036*bow+d))
    ts=[.5-.5*cos(a) for a in rng(0,pi,44)]
    edge=([point(x,1) for x in rng(-half(1),half(1),48)[:-1]]+
          [point(half(t),t) for t in ts[:0:-1]]+
          [point(x,0) for x in rng(half(0),-half(0),48)[:-1]]+
          [point(-half(t),t) for t in ts[:-1]])
    # Rolled stainless surround with a narrow polished inside edge.
    band=[]
    for i,p in enumerate(edge):
        out=Z.cross(edge[(i+1)%len(edge)]-edge[i-1]).normalized()
        band.append([p+out*w+Z*d for w,d in ((-.002,.036),(-.003,.003),(.001,-.005),
            (.008,-.011),(.016,-.010),(.022,-.004),(.023,.005),(.021,.038))])
    grid('Chrome',band,-Z,cycle=True)
    pipe('Polish',[line[2] for line in band],.0026,7,True)
    grid('Shadow',[[point(u*half(t),t,.029) for u in rng(-1,1,42)] for t in ts],-Z)
    for t in rng(1/8,7/8,6):
        span=half(t)
        pipe('Nickel',[point(x,t,.014) for x in rng(-span,span,30)],.0028,6)
    # The outer uprights end at the curved corners. Each blade has a
    # bright rounded leading edge and a darker return to the radiator.
    for x in rng(-.526,.526,14):
        def blade(t):
            p=point(x,t,.004)
            return [p+X*w+Z*d for w,d in ((-.004,.019),(-.004,.001),(-.002,-.003),
                (.002,-.003),(.004,.001),(.004,.019))]
        top_t=next(t for t in reversed(ts) if half(t)>=abs(x))
        grid('Polish',[blade(t) for t in rng(0,top_t,9)],-Z)

def chevy_nose(z0,h):
    with group("Nose"):
        chevy_blade()
        # The radiator panel stays behind both fenders.
        def panel(u,t):
            x=u*hw*.833
            z=F+.081+.061*u*u+.036*(1-t)**4
            return V((x,lerp(.322+.043*u*u,.779,t),z))
        grid("Paint",[[panel(u,t) for u in rng(-1,1,50)] for t in rng(0,1,12)],-Z)
        grid("Paint",[[panel(u,0),panel(u,0)-Y*.014+Z*.103] for u in rng(-1,1,40)],-Y)
        for s in (-1,1):
            # Press the lamp opening into the wing. Only the ring and
            # sealed beam sit in front of the rolled edge of the sheet.
            c=V((s*hw*.795,.815,F+.102))
            headlight(c,.096)
            torus('Shadow',c-Z*.009,Z,.108,.004,56,7)
            torus('Polish',c-Z*.013,Z,.107,.0028,56,8)
            def shut(t):
                return hood_roll(s,1-t)+X*s*lerp(.006,.004,t)
            def lip(u,upper=True):
                a=pi*u
                y=sin(a) if upper else -sin(a)
                # A slight forward sweep at the brow shelters the lens.
                p=c+V((s*.125*cos(a),y*(.136 if upper else .123),
                      -.016-.041*max(y,0)+.013*(1-u)**5))
                return p.lerp(shut(0),smooth((u-.77)/.23))
            def bead(u,upper,t):
                a=pi*u
                direction=V((s*cos(a),sin(a)*(1 if upper else -1),0))
                p=c+direction*.108-Z*.005
                q=lip(u,upper)
                return p.lerp(q,t)-Z*(.010*sin(pi*t))
            us=rng(0,1,48)
            for above in (True,False):
                grid('Paint',[[bead(u,above,t) for u in us] for t in rng(0,1,7)],-Z)
                def rim_at(u,t,d):
                    return bead(u,above,t*(1-.61*smooth((u-.64)/.32)))-Z*d
                # The raised eyebrow is part of the polished bezel. Its
                # trailing edge returns under the lip of the fender.
                grid('Chrome',[[rim_at(u,t,d) for u in us] for t,d in (
                     (.006,-.003),(.012,.004),(.151,.006),(.56,.006),
                     (.829,.004),(.879,-.002))],-Z)
            # The upper surface shares the hood seam on one edge. At the
            # rear, carry through the tangent of the long fender pressing.
            def loft(u,t):
                p=lip(u)
                q=corner(s,z0,u)
                tangent=(corner(s,z0+.006,u)-q)/.006
                a=p+V((s*.005*cos(pi*u),.53*(q.y-p.y),.024))
                b=q-tangent*.044
                return p*(1-t)**3+a*(3*t*(1-t)**2)+b*(3*t*t*(1-t))+q*t**3
            def wing(u,t):
                return loft(u,t)+(shut(t)-loft(1,t))*smooth((u-.71)/.29)
            def face(u,t):
                p=V((s*lerp(.860,.603,u),.435,F+.083+.045*(1-u)**6))
                # Fold the lower edge behind the leading roll of the bumper.
                return p.lerp(lip(u,False),t)+Z*(.046*(1-t)**8-.008*sin(pi*t))
            grid('Paint',[[face(u,t) for u in us] for t in rng(0,1,18)],-Z)
            def cheek(t,v):
                p=face(0,v)
                d=sidepos(s,z0,lerp(.406,top(z0),v))
                turn=wing(0,t)-lip(0).lerp(wing(0,1),t)
                return p.lerp(d,t)+turn*v+X*s*(.006*sin(pi*t)*(1-v))
            # Use one surface across the corner so the highlight runs all
            # the way from the side of the car over the lamp.
            def section(t):
                return [cheek(t,v) for v in rng(0,1,18)[:-1]]+[wing(u,t) for u in us]
            grid('Paint',[section(t) for t in rng(0,1,18)],Y+X*s)
            pipe('Seal',[shut(t)-X*s*.002-Y*.003+Z*.002 for t in rng(0,1,24)],.0044,6)
            grid('Paint',[[shut(t),shut(t)+X*s*.024+Z*.018-Y*.029,shut(t)+Z*.092-Y*.023] for t in rng(0,1,16)],Y)
            grid('Paint',[[face(1,t),face(1,t)+V((s*.044,0,.065))] for t in rng(0,1,16)],X*s)
            # Shallow parking lamp with a tapered outer end and a fluted lens.
            p=V((s*hw*.790,.551,F+.078))
            def signal(x,y,d):
                k=x/.086
                return p+V((s*(x+.006*k**4),y*(1-.16*k)+.007*(1-k*k)-.009*k,d+.012*k*k))
            def outline(w,h,d):
                def rounded(v):return copysign(abs(v)**.79,v)
                return [signal(w*rounded(cos(a)),h*rounded(sin(a)),d) for a in rng(0,2*pi,40)[:-1]]
            bezel=[outline(w,h,d) for w,h,d in ((.091,.042,.034),
                (.091,.042,-.006),(.084,.038,-.014),(.067,.0275,-.016))]
            grid('Chrome',bezel,-Z,loop=True)
            pipe('Nickel',bezel[-1],.0026,7,True)
            def lens(x,y):
                k=x/.066
                h=.027*max(0,1-abs(k)**2.53)**.395
                return signal(x,y*h,-.018-.004*(1-y*y)*(1-k*k))
            grid('Lens',[[lens(x,y) for x in rng(-.066,.066,36)] for y in rng(-1,1,9)],-Z)
            for dx in rng(-.063,.063,20):
                pipe('Nickel',[lens(dx,y)-Z*.0004 for y in rng(-1,1,6)],.00085,5)
            pipe("Shadow",[sidepos(s,z,.485,.002) for z in rng(F+.175,Zf-.417,13)],.0013)
        chevy_grille()
    with group("Hood"):
        chevy_shield(V((0,.858,F+.042)))

def chevy_spear(z):
    return .6547+.02164*(z-.313)

def chevy_divider(s,sill):
    # Match the two-tone boundary in CoachPaint.gdshader. Continue the
    # entire pressing around the shoulder and tuck it under the waist rail.
    def divider(y):return .440+.382*clamp(y-.6547,0.,.345)
    y0=chevy_spear(.44)+.007
    z=divider(top(.56))
    y1=top(z)-.018
    def edge(d,rise):
        pts=[sidepos(s,divider(y)+d,y,rise) for y in rng(y0,y1,25)]
        stop=sill(divider(top(z)+.013)+d)
        bend=spline([pts[-2],pts[-1],
            sidepos(s,z+d,top(z+d),rise-.001)+Y*.003,
            stop+X*s*.020+Y*(rise-.007),
            stop+X*s*.010+Y*.001],5)
        return pts+bend[6:]
    grid('Polish',[edge(d,.011-.004*abs(d/.021)) for d in (-.021,-.016,.002,.016,.021)],s*X+Y)
    for k in (-1,1):pipe('Chrome',edge(.018*k,.010),.0038,8)
    pipe('Iron',edge(.007,.012)[1:-2],.0019,6)

def flutes(s):
    side='Left' if s<0 else 'Right'
    def trace(z,y,d=.005):return sidepos(s,z,y,d)
    if model=='210':
        split_line(s,DB-.236,Rr-.158,chevy_spear,.034,depth=.009,pin=True,ends=True)
        with group("Fenders"):
            zs=rng(F+.279,DA-.081,48)
            def ridge(z,t):
                y=top(z)-.171+t*.024
                d=.008*max(0,cos(t*pi/2))*(1-smooth((z-Zf-.221)/.265))-.002
                return trace(z,y,d)
            grid('Paint',[[ridge(z,t) for t in rng(-1,1,6)] for z in zs],s*X)
            origin=F+.526
            node("Script"+side,trace(origin,top(origin)-.121,.011))
            p=trace(DB+.303,chevy_spear(DB+.303)+.070,.009)
            ball('Gold',p,(.010,.012,.032),12,6)
            for i in (-1,0,1):
                line('Polish',p+V((s*.005,-.006,i*.013)),p+V((s*.005,.006,i*.013)),.002,5)
            if s<0:
                z=Rr-.441
                ps=[trace(z+a,.835+b,.003) for a,b in rect(.179,.162,.017)]
                pipe("Seal",ps,.0024,5,True)
                pipe("Polish",[trace(z+.062,y,.005) for y in rng(.789,.876,9)],.004,6)
                pipe('Nickel',[trace(z+d,.736,.006) for d in rng(-.114,.116,14)],.007,6)
    if model in ('falcon','ranchero'):
        # The parallel rails flare toward the tail. Their datum is independent
        # of door glass height and the slightly dipped waist below the mirror.
        nose=F+.335
        end=Rr-.185
        def mid(z):return Belt-.134-.023*(z-F)/L
        def spread(z):return .039+.052*smooth((z-F)/L)
        def point(z,t,d=.008):return trace(z,mid(z)+spread(z)*t,d)
        for k in (-1,1):
            split_line(s,nose,end,lambda z:mid(z)+spread(z)*k,.018,depth=.010,pin=True)
        with group('Fenders'):
            pipe('Chrome',[point(nose-.151*cos(t),sin(t),.010) for t in rng(-pi/2,pi/2,32)],.0084,8)
            if model=='falcon':
                # Five bright castings follow the high center crease. Body
                # color shows through the spaces between the dark inserts.
                for j in range(5):
                    z=end-.025-.036*j
                    def mini(t,u,d):
                        lean=.014*(1-abs(t))+.006*t
                        return point(z+lean+u*.011,t*.742,d)
                    ts=rng(-1,1,12)
                    section=((-1,-.003),(-1,.006),(-.85,.011),
                             (-.56,.012),(-.49,.009),(.49,.009),
                             (.56,.012),(.85,.011),(1,.006),(1,-.003))
                    rows=[[mini(t,u,d) for u,d in section] for t in ts]
                    grid('Chrome',rows,s*X)
                    grid('Iron',[[mini(t,u,.0096) for u in (-.49,.49)] for t in ts],s*X)
                    for sign,row in ((-1,rows[0]),(1,rows[-1])):
                        plate('Chrome',row,Y*sign)
                for t in (-1,1):
                    edge=[point(z,.744*t,.008) for z in rng(end-.187+.006*t,end-.014+.006*t,12)]
                    grid('Chrome',[[p-X*s*.012,p+Y*.005,p+X*s*.003,p-Y*.005]
                                   for p in edge],s*X,loop=True)
            else:
                for j in range(7):
                    z=end-.033-.025*j
                    def mini(v,d):return point(z+.014*(1-abs(v)),.78*v,d)
                    grid('Shadow',[[mini(t,.005),mini(t,.005)+Z*.012] for t in rng(-1,1,10)],s*X)
                    pipe("Chrome",[mini(t,.012) for t in rng(-1,1,10)],.0047,6)
                for t in (-.806,.806):
                    edge=[point(z,t,.007) for z in rng(end-.187,end-.008,12)]
                    pipe('Chrome',edge,.004,6)
                    grid('Nickel',[[p,p-X*s*.011] for p in edge],Y*t)
            # Small fender badge between the arch and the front door.
            z=(arch_limits(Zf)[1]+DA)/2
            p=trace(z,mid(z)-.163,.006)
            for d in (-1,1):
                line('Chrome',p+Z*d*.044+Y*.016,p-Y*.023,.004,6)
                cyl('Nickel',p+Z*d*.033+Y*.006-X*s*.004,X,.005,.014,10)
            cyl('Nickel',p-Y*.010-X*s*.003,X,.013,.014,16)
            ball('Red',p,(.008,.012,.016),12,5)
    if model=='mustang':
        with group("Fenders"):
            # The 1965 coupe has one slim blade at the end of the cove. It
            # leans back with the pressing, hooks forward at the shoulder and
            # ends in a pointed foot along the lower crease.
            def casting(t,u,rise=.0):
                width=.0105+.0030*sin(pi*t)
                y=.466+.252*t
                z=.752+.086*t+width*u
                return trace(z,y,.007+rise+.007*(1-u*u))
            us=(-1,-.86,-.58,-.2,.2,.58,.86,1)
            stem=[[casting(t,u) for u in us] for t in rng(0,1,34)]
            grid('Chrome',stem,s*X)
            for k in (-1,1):
                grid('Chrome',[[casting(t,k,0),casting(t,k,-.016)] for t in rng(0,1,34)],Z*k)
            def spur(z0,y0,reach,rise):
                rows=[]
                for t in rng(0,1,16):
                    h=.0105*(1-t)**.62+.0012
                    rows.append([trace(z0-reach*t,y0+rise*t+h*u,d) for u,d in
                                 ((-1,-.006),(-1,.006),(-.55,.0115),(0,.0135),(.55,.0115),(1,.006),(1,-.006))])
                grid('Chrome',rows,s*X)
                plate('Chrome',rows[0],Z)
            spur(.762,.468,.083,-.004)
            spur(.847,.713,.034,.004)
            # Four small louvers step down the leading edge of the blade.
            for t in (.20,.38,.56,.74):
                grid('Shadow',[[casting(t+a+.020*(u+.8),u,.0012) for u in (-.86,-.55,-.2,.15)]
                               for a in (0,.018,.036)],s*X)
                line('Polish',casting(t+.040,-.84,.003),casting(t+.056,.12,.002),.0019,6)
            # Tri-colour shield and fender script sit above the rocker. The
            # enamel bars are let into a taller plated casting.
            p=trace(DA-.318,.527,.006)
            box('Chrome',p-X*s*.004,(.014,.108,.041),.004,radius=.004)
            for k,m in [(-1,'Red'),(0,'Ivory'),(1,'Blue')]:
                box(m,p+Z*k*.0108-X*s*.001,(.012,.088,.0088),.0012)
            q=p+X*s*.009
            body=[(-.056,.008),(-.045,.021),(-.033,.019),(-.028,.024),(-.015,.014),
                  (.011,.012),(.023,.016),(.041,.012),(.066,.019),(.045,.007),
                  (.034,-.003),(.014,-.009),(-.011,-.007),(-.037,.011),(-.050,.005)]
            path=[q+V((0,y,z)) for z,y in body]
            plate("Polish",path,X*s)
            pipe("Chrome",path,.002,5,True)
            for k in (-1,1):
                for n in (0,1):
                    hose("Polish",[q+Z*(.011+.010*n)*k,q+Z*(.019+.012*n)*k-Y*(.013+.004*n),
                          q+Z*(.047+.014*n)*k-Y*(.018-.006*n)],.0028,6)
            node('Mustang'+side,trace(DA-.186,.522,.010),coachwork.current)
        # The V-shaped 289 badge belongs to the stock V8, ahead of the
        # wheel. Keep it separate from the trim that survives a swap.
        with group('FenderBadges',parent='Fenders'):
            z,y=Zf-.421,.668
            for d in (-1,1):
                points=[trace(z+d*t*.054,y-.008+.016*t,.003) for t in rng(0,1,8)]
                grid('Polish',[[p-X*s*.006,p+X*s*.005,p+Y*.007+X*s*.005,
                                p+Y*.007-X*s*.006] for p in points],X*s)
            p=trace(z,y+.016,.006)
            box('Nickel',p,(.014,.026,.058),.004,radius=.005)
            box('Black',p+X*s*.007,(.003,.022,.054),.001)
            node('Vee'+side,p+X*s*.010,coachwork.current)
    if model=='charger' and s<0:
        with group("Fenders"):charger_filler()

def chevy_return(p,u,t):
    # The deck rolls down at the shoulders. At the bottom, a shorter
    # quarter circle rounds both corners of the lid into the sill.
    a=clamp(t/.42)*pi/2
    b=clamp((t-.92)/.08)*pi/2
    length=(.099-.031*u*u-.008*abs(u)**8)*sin(a)-.035*smooth((t-.44)/.56)
    fall=.32*(1-cos(a))+.60*clamp((t-.42)/.50)+.08*sin(b)
    return V((p.x*(1-.01*t)-u*.079*(1-cos(b)),
              lerp(p.y,.501+.006*abs(u)**8,fall),p.z+length))


def _chevy_stations():
    return rng(0,.42,16)[:-1]+rng(.42,.92,16)[:-1]+rng(.92,1,10)


def chevy_lid(trunk,xs,limit):
    def curve(u,t):return chevy_return(trunk(u,limit),u,t)
    ts=_chevy_stations()
    grid('Paint',[[curve(u,t) for u in xs] for t in ts],Z+Y)
    for s in (-1,1):
        edge=[curve(s,t) for t in ts]
        pipe('Shadow',[p-X*s*.0005-Y*.001 for p in edge],.0017,6)
        grid('Paint',[[p,p-Z*.013-X*s*.002-Y*.003] for p in edge],X*s)
    pipe('Shadow',[curve(u,1)+Y*.0005 for u in xs],.0018,6)
    # Cast handle with an enamel insert. Both follow the shallow bow of
    # the painted lid. The keyhole and the license plate also lift with it.
    def handle(x,dy,d):
        t=.512-dy/.593
        return curve(-x*1.67,t)+Z*(d+.009*(1-(x/.142)**2))
    _chevy_medallion(handle,Z)
    for s in (-1,1):
        line('Polish',handle(s*.119,.004,-.017),handle(s*.119,.004,.003),.007,10)
    p=curve(0,.606)
    cyl('Chrome',p+Z*.003,Z,.016,.023,24,.003)
    cyl('Nickel',p+Z*.014,Z,.010,.003,20)
    box('Black',p+Z*.016,(.002,.009,.002))
    p=curve(0,.785)
    box('Satin',p+Z*.009,(.239,.111,.033),.006,R('X',.131))
    license_panel(p+Z*.026,1,.131)


def chevy_cap_start(s,u):
    end=Rr-.127
    p=corner(s,end,1)
    inner=V((s*(crown(Rr-.144)+.0025),top(Rr-.144),Rr-.144))
    return corner(s,end,u)+(inner-p)*u


def chevy_bumper():
    """Recess the blade between the guards and curl the ends around the fins."""
    lift=.058
    def section(x,a=0,t=0):
        delta=smooth((abs(x)-.495)/.214)
        s=copysign(1,x)
        z=Rr-.029+.031*delta
        x+=s*(.190*sin(a)+.003*t)
        z-=.169*(1-cos(a))+.115*t
        h=.326+lift+.004*delta-.004*sin(a)+.011*t
        # The inner radius stays positive as the blade wraps around the
        # quarter. The bottom edge is rolled under and the top is a shelf.
        profile=((.141,-.051),(.118,-.066),(.098,-.074),(.060,-.080),
                 (.031,-.079),(.018,-.074),(.009,-.064),(.004,-.048),
                 (.001,-.027),(0,-.003),(.003,.021),(.009,.039),
                 (.021,.054),(.037,.066),(.060,.076),(.087,.081),
                 (.107,.082),(.127,.079),(.142,.069))
        return [V((x-s*d*sin(a),h+y*(1-.044*t),z-d*cos(a))) for d,y in profile]
    def wing(s):
        return [section(s*.735,a) for a in rng(0,pi/2,18)[1:]]+[
               section(s*.735,pi/2,t) for t in rng(0,1,6)[1:]]
    rows=wing(-1)[::-1]+[section(x) for x in rng(-.735,.735,58)]+wing(1)
    grid('Chrome',rows,Z,loop=True)
    for end in (rows[0],rows[-1]):
        plate('Chrome',end,-Z)
    for s in (-1,1):
        box('Iron',(s*.487,.338+lift,Rr-.167),(.042,.036,.171),.006)
        # Broad feet and tapered, rolled crowns with a dark inset near
        # the upper tip. Both guards are clear of the opening deck.
        profile=((.201,.041,.053,.003),(.207,.068,.082,.006),
                 (.219,.081,.105,.006),(.239,.084,.112,.007),
                 (.301,.078,.125,.011),(.358,.072,.121,.011),
                 (.427,.064,.085,.019),(.461,.060,.061,.026),
                 (.482,.052,.043,.024),(.493,.033,.029,.022),
                 (.496,.014,.012,.020))
        guard=[[V((s*.509+x,y+lift,Rr+d+z)) for x,z in rect(w,l,w*.411,5)]
               for y,w,l,d in profile]
        grid('Chrome',guard[::-1],loop=True)
        plate('Chrome',guard[0],-Y)
        plate('Chrome',guard[-1],Y)
        box('Iron',(s*.509,.432+lift,Rr+.063),(.035,.040,.006),.002,
            R('X',-.254),radius=.012,steps=4)
        for x,d in ((.23,.029),(.687,0)):
            ball('Chrome',(s*x,.315+lift,Rr-d-.001),(.011,.011,.005),12,6)


def _chevy_tail_lamp(s,cap,stop):
    # Canted, shield-shaped housing. A bright divider separates the
    # reflex button in the red lens from the clear reversing lens below it.
    y0=.877
    def aperture(u,y,d=0):
        # A round crown, a straight outboard edge and a squared bottom.
        t=clamp((y+.019)/.108)
        r=sqrt(max(.001,1-t*t))
        b=clamp((-.062-y)/.027)
        w=.060*r-.020*(1-sqrt(max(0,1-b*b)))
        x=.839+.020*t*t+w*u
        z=Rr-.050+.041*t-.009*u*u*r*r-.039*(x-.838)-.007*b
        return V((s*x,y0+y+.005*b*b*u*u,z+d))
    origin=aperture(0,0)
    # Attach one continuous painted surface to the four edges of the
    # opening. The side crease finishes in the high point of the bezel.
    ys=rng(-.089,-.069,4)[:-1]+rng(-.069,-.019,6)[:-1]+[
       -.019+.108*sin(a) for a in rng(0,pi/2,16)]
    path=[aperture(1,y) for y in ys]+[aperture(-1,y) for y in reversed(ys)]
    path.extend(aperture(u,-.089) for u in rng(-1,1,22)[1:-1])
    def border(k,d):
        return [origin.lerp(p,k)+Z*d-Y*(.010*smooth((origin.y-p.y-.069)/.020)*smooth((k-.97)/.17))
                for p in path]
    frame=[(0,t) for t in rng(stop,0,16)]+[(u,0) for u in rng(0,1,22)[1:-1]]
    frame+=[(1,t) for t in rng(0,stop,15)]+[(u,stop) for u in rng(1,0,22)[1:-1]]
    def shoulder(uv,q,f):
        u,t=uv
        p=cap(u,t)
        bottom=smooth((t-stop+.152)/.152)
        inner=smooth((u-.76)/.24)
        high=smooth((.16-t)/.16)
        a=p+V((s*.029*inner,.027*bottom,.031*(1-inner)*(1-smooth(u/.35)*bottom)+.017*high))
        b=q+V(((q.x-origin.x)*.094,(q.y-origin.y)*.07,-.013-.028*high))
        return p*(1-f)**3+a*(3*f*(1-f)**2)+b*(3*f*f*(1-f))+q*f**3
    grid('Paint',[[shoulder(uv,q,f) for uv,q in zip(frame,border(1.116,-.014))]
                  for f in rng(0,1,15)],Z+X*s,loop=True)
    grid('Chrome',[border(k,d) for k,d in ((1.13,-.025),(1.155,-.013),
         (1.151,-.004),(1.119,.005),(1.069,.008),(1,.006),(.976,.002))],Z,loop=True)
    pipe('Nickel',border(.985,.005),.0023,6,True)
    us=rng(-1,1,20)
    def glass(u,y):
        t=clamp((y+.019)/.108)
        return aperture(u,y,.005+.010*(1-u*u)*(1-t*t))
    for a,b,mat,rib,n in ((-.089,-.040,'Lens','Headlamp',7),(-.031,.089,'Brake','Ruby',14)):
        grid(mat,[[glass(u,y) for u in us] for y in rng(a,b,22)],Z)
        for y in rng(a+.005,b-.006,n):
            pipe(rib,[glass(u,y) for u in us],.00116,5)
    for u in (-.78,-.55,-.32,0,.32,.55,.78):
        pipe('Headlamp',[glass(u,y) for y in rng(-.084,-.041,6)],.00068,5)
    # Keep the divider within the 9 mm gap between the two glass cells.
    pipe('Chrome',[glass(u,-.0355)+Z*.001 for u in us],.0042,8)
    p=glass(0,.007)
    node('TailLeft' if s<0 else 'TailRight',p+Y*.017+Z*.005)
    cyl('Red',p,Z,.019,.007,26,.002)
    torus('Ruby',p+Z*.005,Z,.016,.0035,28,6)
    ball('Ruby',p+Z*.004,(.014,.014,.006),22,8)
    for u in (-.872,.872):
        screw('Polish',glass(u,-.0355)+Z*.006,Z,.0038,.003)


def chevy_tail():
    end=Rr-.127
    zlid=Rr-.144
    def start(u):
        return V((u*(crown(zlid)-.003),top(zlid)+.024*(1-u*u)-.035*(1-abs(u)**8),zlid))
    def lip(u):return chevy_return(start(u),u,1)-Y*.0055
    xs=rng(-1,1,48)
    def sill(u,t):
        return lip(u)-V((0,.078*t,.003*t+.014*t*t))
    grid('Paint',[[sill(u,t) for u in xs] for t in rng(0,1,7)],Z)
    grid('Shadow',[[lip(u)-Z*.006,lip(u)-Z*.007+Y*.014] for u in xs],Z)
    grid('Paint',[[lip(u),lip(u)-Z*.038] for u in xs],Y)
    for s in (-1,1):
        def cap(u,t):
            if t==0:return chevy_cap_start(s,u)
            k=clamp((t-.92)/.08)*pi/2
            inner=chevy_return(start(s),s,t)+V((s*.0055*cos(k),-.0055*sin(k),0))
            # Keep the fin full above the lamp and round its lower leg
            # back into the ledge behind the bumper.
            y=inner.y-(inner.y-rocker(end))*smooth((t-.73)/.27)
            side=sidepos(s,end,y)
            a=u*pi/2
            p=side.lerp(inner,sin(a))
            p.x=lerp(side.x,inner.x,1-cos(a))
            step=smooth((.608-p.y)/.127)
            p.z+=sin(pi*u)*(.029*(1-.31*t)+.023*step)
            p.x+=sin(pi*u)*s*.026*step
            p.y+=.010*sin(pi*u)*(1-t)
            return p
        us=rng(0,1,22)
        stop=.713
        ts=rng(stop,.92,18)+rng(.92,1,10)[1:]
        grid('Paint',[[cap(u,t) for u in us] for t in ts],Z+X*s)
        ts=rng(0,stop,15)[:-1]+ts
        grid('Paint',[[cap(1,t),cap(1,t)-Z*.026] for t in ts],-X*s)
        grid('Shadow',[[cap(1,t)-Z*.007,chevy_return(start(s),s,t)-Z*.007-X*s*.008+Y*.009]
                      for t in ts],Z)
        grid('Paint',[[cap(u,1),sill(s,1-u)] for u in us],Z)
        _chevy_tail_lamp(s,cap,stop)
        # Each quarter on the V8 car carries a small bright V.
        def badge(d,h=0,depth=.005):
            return cap(.434+d*.189,.774-.034*abs(d)-h)+Z*depth
        for sign in (-1,1):
            ds=rng(0,sign,10)
            grid('Chrome',[[badge(d,h,z) for h,z in ((0,-.004),(0,.004),
                 (.005,.009),(.011,.006),(.011,-.004))] for d in ds],Z)
        ball('Polish',badge(0,.013),(.012,.010,.006),12,6)


exec((Path(__file__).parent/'noses.py').read_text(encoding='utf8'))
