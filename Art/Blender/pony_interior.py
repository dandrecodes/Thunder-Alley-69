"""1965 Mustang hardtop with standard trim and the optional column gauges.

Loaded by automobiles.py. Dimensions are in metres, with +Z toward the seats.
Use the existing steering axis, hand radius, pedal box and floor-shift linkage.
"""

def _pony_outline(center,w,h,r,depth=0):
    # A shallow crown and tapered ends tie the two dash openings together.
    return [center+V((x*(1+.061*y/h),y-.005*(2*x/w)**2,depth))
            for x,y in rect(w,h,r,7)]

def _pony_frame(center,w,h):
    def ring(inset,d):
        return _pony_outline(center,w-2*inset,h-2*inset,.044-inset,d)
    grid('Bezel',[ring(i,d) for i,d in ((0,-.027),(0,.001),(.002,.004),
                                         (.006,.004),(.008,0),(.008,-.014))],loop=True)
    plate('Dials',ring(.006,-.008),Z)
    pipe('Cluster',ring(.005,.004),.0014,6,True)

def _pony_gauge(p,temp):
    # Each end gauge has a deeply turned cup and a central spun cap.
    lathe('Bezel',p,Z,[(-.023,.048),(.002,.048),(.006,.046),(.006,.044),
                        (.002,.043),(-.006,.042)],36,caps=False)
    cyl('Dials',p-Z*.006,Z,.043,.004,36)
    cyl('Black',p,Z,.005,.011,14)
    tick=p-Z*.002
    for j in range(-2,3):
        a=.509*j
        ray=V((sin(a),-cos(a),0))
        line('Letter',tick+ray*.036,tick+ray*(.028 if abs(j)==2 else .032),.0009,5)
    for j,label in enumerate('CH' if temp else 'EF'):
        instruments.mark(tick+V(((2*j-1)*.022,-.013,.001)),label,.0082)
    instruments.mark(tick+Y*.027,'TEMP' if temp else 'FUEL',.009)
    if temp:
        # A negative travel rotates the downward pointer from C to H.
        instruments.arrow(p,-.033,.0017,'Temp',-1.018,84)
    else:
        line('Pointer',p,p+V((.015,-.029,0)),.0017,6)
    lathe('Bezel',p,Z,[(.002,.019),(.004,.021),(.006,.019),(.009,.009)],24)
    cyl('Dials',p+Z*.009,Z,.007,.002,16)
    cyl('Horn',p+Z*.011,Z,.004,.004,16)

def _pony_speedometer(p):
    # InstrumentPanel.cs translates the horizontal pointer by 124 mm
    # either way. Each speed mark follows the same 109 mm virtual pivot.
    face=p+Y*.004-Z*.005
    box('Dials',face-Z*.003,(.306,.078,.005),.001)
    for i in range(13):
        x=.124*(i/6-1)
        a=face+X*x
        instruments.mark(a+Y*.020,str(10*i),.016 if i>=10 else .018)
        line('Letter',a,a-X*(x*.021/.109)-Y*.021,.0009,5)
        if i<12:
            cyl('Letter',face+X*((x+.124/12)*.905)-Y*.010,Z,.0013,.001,7)
    for level in (0,-.023):
        line('Cluster',face-X*.150+Y*level,face+X*.150+Y*level,.0014,6)
    for sign in (-1,1):
        turn=face+V((.143*sign,.018,0))
        plate('Satin',[turn+V((sign*u,v,0)) for u,v in
                      [(-.006,-.003),(.002,-.003),(.002,-.006),(.010,0),
                       (.002,.006),(.002,.003),(-.006,.003)]],Z)
        _pony_gauge(p+X*(.192*sign),sign>0)
    for i in (-1,0,1):
        q=face+V((.074*i,-.037,0))
        rim('Bezel',q,Z,.041,.019,.002,.0015)
        box('Ruby' if i else 'Dials',q,(.040,.018,.004),.001)
        instruments.mark(q+Z*.003,('OIL','ODO','GEN')[i+1],.0098 if not i else .0067)
    a=face+Z*.003
    with group('SpeedNeedle',a):
        line('Pointer',a-Y*.021,a+Y*.003,.0022,7)
    node('Sweep_Speed_0_120',a)

def _pony_rally_pac(p):
    # The hooded 1965 accessory sits below the warning lights. Its
    # two pods straddle the column jacket and do not rotate with the rim.
    bridge=p+V((0,-.123,.065))
    box('Dials',bridge,(.209,.057,.051),.008,radius=.017)
    box('Dials',bridge+V((0,.018,.013)),(.088,.042,.044),.008)
    instruments.mark(bridge+V((0,.019,.036)),'RALLY-PAC',.0082)
    for s in (-1,1):
        c=bridge+V((.094*s,.014,.028))
        lathe('Dials',c,Z,[(-.081,.040),(-.072,.047),(.006,.048),(.010,.046)],32)
        grid('Black',[[c+V((r*cos(a),r*sin(a),d+.014*max(0,sin(a)))) for a in rng(0,tau,32)[:-1]]
                      for d,r in ((-.006,.048),(.014,.048),(.016,.046),(.016,.042),(.009,.041))],loop=True)
        if s<0:
            instruments.dial(c+Z*.004,.039,'Tach',6,1,2.18,False)
        else:
            face=c+Z*.014
            cyl('Dials',c+Z*.010,Z,.041,.006,32)
            for j in range(12):
                a=j*pi/6
                instruments.tick(face,a,.036,.006,.0008)
                if j%3==0:
                    instruments.mark(face+V((.024*sin(a),.024*cos(a),.001)),str(j or 12),.009)
            for a,r in ((-.96,.020),(.61,.029)):
                line('Letter',face,face+V((sin(a)*r,cos(a)*r,.001)),.0014,6)
            cyl('Horn',face+Z*.002,Z,.003,.004,16)

def _pony_emblem(p,size,rot=None):
    for j,material in enumerate(('Red','Ivory','Blue')):
        box(material,p+X*((j-1)*.004*size),V((.004,.046,.002))*size,.0003,rot)
    normal=Z if rot is None else rot@Z
    _galloping_horse(p+normal*.001*size,1,.272*size,rot)

def _pony_glove(p):
    _pony_frame(p,.502,.123)
    hinge=p-Y*.061
    with group('GloveBox',hinge):
        edge=_pony_outline(p,.480,.101,.034)
        grid('Cabin',[[q-Z*.014 for q in edge],edge],loop=True)
        plate('Cabin',edge,Z)
        lock=p+Y*.028
        cyl('Black',lock,Z,.008,.004,18)
        cyl('Polish',lock+Z*.004,Z,.006,.006,20,.001)
        line('Dials',lock+Z*.007-Y*.003,lock+Z*.007+Y*.003,.0009,5)
        for s in (-1,1):
            pin=hinge+X*(.139*s)
            cyl('Bezel',pin,X,.003,.032,12)
            node('GloveLeft' if s<0 else 'GloveRight',hinge+X*(s*.242),'GloveBox')
        node('GloveLatch',lock+Z*.008,'GloveBox')
        _pony_emblem(p+V((.147,-.009,.001)),1.05)

def _pony_radio(p):
    body=p+Z*.008
    box('Bezel',body,(.111,.062,.026),.005,radius=.008)
    box('Dials',body+Z*.013,(.101,.052,.005),.002,radius=.005)
    for j,label in enumerate(('55','7','9','11','14','16')):
        q=body+V((.015*(j-2.5),.010,.017))
        instruments.mark(q,label,.008)
    line('Pointer',body+V((.034,0,.017)),body+V((.034,.019,.017)),.0009,6)
    for j in range(-2,3):
        box('Horn',body+V((.019*j,-.010,.019)),(.017,.010,.012),.001)
    instruments.mark(body+V((0,-.021,.017)),'MUSTANG',.0065)
    for s in (-1,1):
        q=body+X*(.078*s)+Y*.002
        lathe('Bezel',q,Z,[(-.017,.012),(.006,.014),(.009,.009),(.022,.012),(.024,.011)],19)
        cyl('Bakelite',q+Z*.024,Z,.009,.004,16,.001)
    # Heater levers in their own recess, just below and left of the radio.
    base=p+V((-.065,-.096,-.011))
    box('Bezel',base,(.081,.053,.032),.004)
    for j in (-1,0,1):
        slot=base+X*(j*.022)+Z*.016
        box('Dials',slot,(.013,.047,.003),.001)
        box('Bezel',slot+Y*(j*.008)+Z*.008,(.013,.006,.020),.002)

def pony_fascia(panel):
    """Twin padded brows, instrument cluster, radio and passenger lid."""
    instruments.number=0
    y,z=Belt,SW
    end=hw*.777
    def section(x):
        u=abs(x)/end
        high=smooth((abs(x)-.081)/.095)*(1-smooth((u-.794)/.167))
        edge=u**8
        a=z-.043+.063*edge
        b=z+.241+.035*high-.044*edge
        h=y+.006+.025*high-.048*edge
        return [V((x,i,j)) for j,i in [
            (a,y-.093),(a,y-.051),(a+.042,y-.029),(b-.116,h-.003),
            (b-.046,h),(b-.016,h-.003),(b-.004,h-.010),(b,h-.023),
            (b-.004,h-.038),(b-.016,h-.046),(b-.054,h-.047),(a+.019,y-.086)]]
    grid('Cabin',[section(x) for x in rng(-end,end,70)],loop=True)
    for s in (-1,1):plate('Cabin',section(s*end),X*s)
    # Tuck the lower edge under the radio, raising it on the passenger
    # side. Retain a recessed support for the suspended pedal brackets.
    def steel(x):
        end_roll=abs(x/end)**9
        lower=y-.247+.046*smooth((x+.005)/.151)+.009*end_roll
        rear=z+.216-.012*end_roll
        return [V((x,h,d)) for d,h in [
            (z-.012,y-.085),(rear-.036,y-.032),(rear-.008,y-.034),
            (rear,y-.045),(rear,lower+.026),(rear-.007,lower+.010),
            (rear-.023,lower),(rear-.044,lower-.001),
            (rear-.072,lower+.003),(z-.012,lower+.016)]]
    grid('Cabin',[steel(x) for x in rng(-end,end,54)],loop=True)
    for s in (-1,1):plate('Cabin',steel(s*end),X*s)
    box('Black',(-.383,y-.247,z+.093),(.289,.096,.108),.012)
    # Roll the lower dash into the footwell beneath the two openings.
    for s in (-1,1):
        ridge=[V((x*s,y-.168-.004*(x/.625)**4,z+.216)) for x in rng(0,.611,24)]
        pipe('Cabin',ridge,.005,7)
    p=panel+Z*.037
    _pony_frame(p,.505,.123)
    _pony_speedometer(p)
    _pony_rally_pac(p)
    _pony_glove(p-X*(2*p.x))
    _pony_radio(V((0,p.y-.002,p.z-.017)))
    for i,x in enumerate((-.218,-.142,.140,.217)):
        q=p+V((x,-.091,-.011))
        lathe('Bezel',q,Z,[(-.015,.015),(.002,.018),(.006,.012),(.006,.006),
                            (.023,.006),(.028,.013),(.042,.013),(.044,.010)],18)
        cyl('Dials',q+Z*.043,Z,.009,.004,18,.001)
        if i==2:line('Bezel',q+Z*.045-X*.005,q+Z*.045+X*.005,.001,5)
    for s in (-1,1):_pony_footwell(s)

def _pony_horn_lettering(p,u,v):
    # The stamped legend turns with the horn button.
    for name,s in (('FORD',1),('MUSTANG',-1)):
        for i,c in enumerate(name):
            a=(i-(len(name)-1)/2)*.298
            e=u*cos(a)-v*(s*sin(a))
            f=v*cos(a)+u*(s*sin(a))
            for path in _DIE_MARKS[c].split():
                points=[p+e*((int(x)-2)*.00083)+f*(s*.029+(int(y)-3)*.00083)
                        for x,y in zip(path[::2],path[1::2])]
                pipe('Black' if s>0 else 'Red',points,.00049,4)

def pony_wheel(hub,axis):
    """Thin black rim and three pierced horn bars on the original pivot."""
    u,v,_=basis(axis)
    torus('Bakelite',hub,axis,.198,.012,72,10)
    torus('Bezel',hub+axis*.007,axis,.2075,.0015,72,6)
    for t in (.254,pi-.254,1.5*pi):
        a=cos(t)*u+sin(t)*v
        b=-sin(t)*u+cos(t)*v
        def point(d,x=0,h=0):
            return hub+d*a+x*b+axis*(.032-.161*d+h)
        def edge(d):
            return .0205-.065*d
        # Form both halves of the casting around each real opening.
        for s in (-1,1):
            path=[(.030,0)]
            for j in range(3):
                r=.0102-.0014*j
                path.extend((.058+.021*j-r*cos(k),s*r*sin(k)) for k in rng(0,pi,10))
            path.extend([(.120,0),(.150,0)])
            strip=[[point(d,x),point(d,s*edge(d))] for d,x in path]
            grid('Horn',strip,axis)
            grid('Bezel',[[p-axis*.005 for p in pair] for pair in strip],-axis)
            for i in (0,1):
                pts=[row[i] for row in strip]
                grid('Bezel',[[q,q-axis*.005] for q in pts])
                pipe('Bezel',pts,.0011,5)
        for d in (.114,.148):
            line('Bezel',point(d,-edge(d)),point(d,edge(d)),.0019,6)
        grid('Black',[[point(d,-.006),point(d,.006),point(d,.006,-.007),point(d,-.006,-.007)]
                      for d in (.142,.198)],loop=True)
        for s in (-1,1):
            line('Bezel',point(.143,.006*s),point(.198,.006*s),.0018,6)
        plate('Ivory',[point(d,x,.0007) for d,x in
                       ((.117,-.007),(.117,.007),(.145,.006),(.145,-.006))],axis)
    lathe('Bakelite',hub,axis,[(-.059,.033),(-.033,.036),(.023,.039),(.034,.033)],34)
    lathe('Bezel',hub,axis,[(.017,.038),(.026,.040),(.033,.036),(.036,.022)],36)
    cyl('Horn',hub+axis*.035,axis,.034,.003,36,.001)
    cyl('Dials',hub+axis*.037,axis,.021,.002,30)
    torus('Bezel',hub+axis*.038,axis,.021,.0013,30,5)
    _pony_horn_lettering(hub+axis*.0368,u,v)
    _pony_emblem(hub+axis*.039,.68,R('X',-atan2(axis.y,axis.z)))

def pony_knob(p):
    """Black four-speed knob with the shift gate set into the crown."""
    ball('Bakelite',p,.031,22,10)
    n=V((0,.657,.754)).normalized()
    u,v,_=basis(n)
    def cap(x,y):
        return p+u*x+v*y+n*sqrt(.031**2-x*x-y*y)
    for s in (-1,1):
        pipe('Ivory',[cap(s*.006,y) for y in rng(-.010,.010,7)],.00085,6)
    pipe('Ivory',[cap(x,0) for x in rng(-.006,.006,4)],.00085,6)

def pony_door_card(s,p,height,length):
    """Standard pleated insert, ribbed control plate and short padded pull."""
    n=-s*X
    def point(u,v,d):
        return p+V((0,height*v,length*u))+n*d
    # Wrap the steel shell up behind the window ledge.
    rot=R('Y',-s*pi/2)
    box('Cabin',p-X*s*.002,(length,height,.045),.012,rot,.038,5)
    # A rolled return closes the recessed door skin behind the insert.
    def edge(w,h,depth):
        return [p+V((0,y,z+.008))+n*depth for z,y in rect(w,h,.033,6)]
    flange=edge(length+.018,height+.018,-.015)
    inner=edge(length+.024,height+.024,-.024)
    grid('Bakelite',[edge(length-.014,height-.014,-.013),flange,inner],loop=True)
    plate('Bakelite',inner,n)
    pipe('Seal',flange,.0034,6,True)
    # Return the inner steel panel across the lower edge of the door.
    def ledge(z):
        floor=door_floor(z)
        edge=sidepos(s,z,floor+.004,-.008)
        inside=V((p.x+s*.018,floor+.017,z))
        return [inside,inside-Y*.009,edge-Y*.002,edge+Y*.019]
    grid('Bakelite',[ledge(z) for z in rng(DA+.016,DB-.111,20)],-X*s-Y)
    def border(w,h,r,d,setback):
        return [point(u-(setback-.133*v)*((u+w/2)/w)**1.44,v+.064,d)
                for u,v in rect(w,h,r,8)]
    outer=border(.962,.711,.099,.024,.115)
    lip=border(.944,.598,.079,.031,.206)
    inset=border(.925,.574,.076,.031,.206)
    grid('Cabin',[outer,lip,inset],loop=True)
    pipe('Black',outer,.0022,6,True)
    pipe('Bezel',lip,.0034,7,True)
    plate('Cabin',inset,n)
    # The seams remain vertical as the rear edge turns toward the sill.
    for u in rng(-.428,.267,20):
        low=-.217+.369*smooth((u-.192)/.09)
        high=.344-.02*smooth((u-.211)/.055)
        path=[point(u,lerp(low,high,t),.031) for t in rng(0,1,5)]
        pipe('Black',path,.0018,5)
        pipe('Cabin',[q+Z*.003 for q in path],.0025,5)
    def escutcheon(w,h,r,d):
        return [point(-.242+u+.145*v*smooth((u-.078)/.091),.15+v,d)
                for u,v in rect(w,h,r,6)]
    ring=escutcheon(.32,.196,.041,.035)
    grid('Dials',[escutcheon(.326,.211,.043,.024),ring],loop=True)
    plate('Dials',ring,n)
    pipe('Black',ring,.0026,6,True)
    for u in rng(-.382,-.106,48):
        line('Black',point(u,.072,.035),point(u,.228,.035),.001,5)
    for j,u in enumerate((-.319,-.153)):
        q=point(u,.15,.039)
        lathe('Bezel',q,n,[(-.010,.019),(-.003,.023),(.002,.023),(.007,.017),
                            (.018,.016),(.022,.013)],20)
        a=q+n*.021
        cyl('Dials',a,n,.011,.005,16)
        if j==0:
            b=a+Z*.043-Y*.079+n*.013
            line('Bezel',a,b,.007)
            cyl('Bakelite',b+n*.008,n,.013,.031,16,.003)
            cyl('Chrome',b+n*.023,n,.010,.004,16,.001)
        else:
            b=a-Z*.094+Y*.036+n*.024
            hose('Bezel',[a,a-Z*.027+n*.012,a-Z*.077+Y*.022+n*.022,b],.007,9)
    pad=point(.044,-.09,.067)
    box('Bezel',pad-Y*.012,(.274,.031,.081),.009,rot,.016,4)
    box('Cabin',pad+Y*.010,(.284,.031,.085),.013,rot,.015,4)
    line('Nickel',pad-Z*.123+n*.039,pad+Z*.123+n*.039,.0022,6)

def pony_indicator(hub,axis):
    # Keep the stalk low across the jacket, below the fuel gauge.
    tip=hub+V((-.174,-.044,-.086))
    start=hub-axis*.081
    line('Bezel',start,tip,.0055,8)
    lathe('Bezel',tip,(tip-start).normalized(),[(-.029,.006),(-.003,.008),(.006,.009),(.007,.007)],15)

def pony_backrest(s,back,cover):
    """Horizontal welded pleats inside the bucket's smooth shoulder roll."""
    us=[0,.017,.047,*rng(.083,.917,18),.953,.983,1]
    for i in range(9):
        lo=.084+i*.086
        ts=(0,.097,.32,.68,.903,1)
        def seam(u,t):
            x=lerp(.116,.884,u)
            h=lo+t*.082
            d=.002+.012*sin(pi*t)**.64*smooth(10*u)*smooth(10*(1-u))
            return back(x,h)-Z*d
        grid('Cabin',[[seam(u,t) for u in us] for t in ts],-Z)
    for t in (.081,.857):
        pipe('Black',[back(lerp(.116,.884,u),t)-Z*.002 for u in us],.0029,6)
    # A polished folding arm follows the outside cheek. The lower pivot
    # remains the stock part in seatbase.py.
    def bracket(t):
        front=back(1,t)
        rear=cover(1,t)
        p=front.lerp(rear,.25+.27*t)+X*(s*.009)
        return [p-X*s*.014-Z*.019,p-Z*.019,p+Z*.019,p-X*s*.014+Z*.019]
    arm=[bracket(t) for t in rng(.098,.599,17)]
    grid('Bezel',arm,loop=True)
    for edge in (arm[0],arm[-1]):
        p=(edge[1]+edge[2])*.5
        cyl('Bezel',p,X,.020,.012,20,.002)
        screw('Cluster',p+X*s*.006,X*s,.007,.006)

def _pony_footwell(s):
    """Line the toe board and cover the sill flange beside each footwell."""
    _,outer_level,invert=floor_profile(.293)
    # Follow the same central ridge and drop as the pressed floor.
    def section(z):
        h,l=invert(z),outer_level(z)
        lip=W*.2755
        return [(.247,h+.030),(.263,h+.023),(lip,h+.022),
                (lip+.018,h+.016),(lip+.038,l+.019),(lip+.052,l+.006),
                (.627,l+.005),(.641,l+.009),(.646,.332),(.661,.334)]
    front=SW+.029
    # The vertical mat turns up in front of the pedals and under the dash.
    rows=[]
    for z,t in ((SW+.011,1),(front,.82),(front,.37),(SW+.073,.093),
                (SW+.094,.023),*[(u,0) for u in rng(SW+.117,SW+.545,9)]):
        rows.append([V((s*x,lerp(y,.674,t),z)) for x,y in section(z)])
    grid('Seal',rows,Y+Z)
    # Keep the kick trim inboard of the forward crank as the door closes.
    def panel(v):
        z=SW+.322-.158*v
        return [V((s*x,lerp(.315,.673,v),d)) for x,d in
                ((.674,SW+.009),(.647,front),(.640,front+.012),
                 (.640,z-.017),(.646,z),(.664,z+.007),(.670,z+.007))]
    grid('Cabin',[panel(v) for v in rng(0,1,7)],-X*s)
    vent=V((s*.641,.464,SW+.099))
    cyl('Dials',vent,X,.053,.009,28,.002)
    for i in range(-3,4):
        center=vent+Y*(i*.011)-X*s*.005
        radius=sqrt(.046**2-(.011*i)**2)
        line('Black',center-Z*radius,center+Z*radius,.002,6)
