"""Pressed noses, bumpers, moldings and tail panels for the 1949–59 cars.

Loaded by automobiles.py. The hood, hatch and trunk use the common opening
datums. All dimensions are in meters in the car's closed position.
"""
PALETTE['SpunFin']=('c0bdb2',.69,.29)
PALETTE['Anodized']=('c8a76d',.62,.345)
PALETTE['Enamel']=('57899b',.284,.19)
FIFTIES={'merc','old88','delivery','belair','custom','tbird'}
JET={'custom','tbird','buick'}

def fifties_stamp(letters,point,direction,h=.019,pitch=.051,vertical=False):
    """Individual cast letters on the curved header or deck."""
    strokes={
        'B':('00084867564404','445363614000'),
        'C':('6758180701105061',),
        'D':('00084867614000',),
        'E':('68080060','0454'),
        'F':('000868','0454'),
        'G':('67581807011050616333',),
        'H':('0008','0464','6068'),
        'I':('3038',),
        'T':('0868','3830'),
        'L':('080060',),
        'M':('0008346860',),
        'O':('010718586761501001',),
        'R':('00085867645404','3360'),
        'S':('68180705145463615000',),
        'U':('080110506168',),
        'Y':('083468','3430'),
    }
    for i,char in enumerate(letters):
        x=(i-(len(letters)-1)/2)*pitch*(-1 if vertical else direction)
        p=point(x)+Z*(direction*.005)
        for path in strokes[char]:
            ps=[p+V(((int(a)-3)*direction,int(b)-4,0))*(h/8) for a,b in zip(path[::2],path[1::2])]
            pipe("Black" if vertical else "Polish",ps,h*(.103 if vertical else .092),6)
            # Cast the return of each stroke back into the curved panel.
            grid('Nickel',[[q,q-Z*(direction*.012)] for q in ps],soft=False)

def fifties_badge(p,d):
    n=Z*d
    if d<0:
        cyl('Chrome',p-n*.008,n,.009,.022,14)
    if model=='old88':
        # Wrap latitude and longitude bands around the globe under the rim.
        cyl("Chrome",p,n,.054,.018,32,.006)
        ball("Gold",p+n*.009,(.047,.047,.012),28,13)
        for j in range(-3,4):
            r=sqrt(.046**2-(j*.012)**2)
            path=[p+V((r*cos(a),j*.012,d*(.009+.012*r*sin(a)/.046))) for a in rng(0,pi,16)]
            pipe("Brass",path,.0014,5)
        for j in range(-2,3):
            path=[p+V((.018*j*sin(a),.046*cos(a),d*(.009+.012*sin(a)*cos(j*.396)))) for a in rng(0,pi,22)]
            pipe("Brass",path,.0013,5)
        ball("Chrome",p+n*.023,(.163,.014,.012),28,8)
        torus("Polish",p+n*.013,Z,.047,.0022,32,5)
    elif model=='merc':
        # Gold bezel with twin enamel fields and a notched top edge.
        def crest(scale,h):
            body=[(-.044,.038),(-.012,.045),(0,.041),(.012,.045),(.044,.038),
                  (.033,.026),(.022,.009),(.018,-.04),(0,-.046),(-.018,-.04),
                  (-.022,.009),(-.033,.026)]
            return [p+V((x*scale,y*scale,d*h)) for x,y in body]
        face=crest(1,.006)
        plate("Gold",face,n)
        grid('Gold',[face,crest(.963,-.011)],n,loop=True)
        pipe("Polish",face,.0035,7,True)
        for s in (-1,1):
            body=[p+V((x*s,y,d*.009)) for x,y in
                  [(.003,-.036),(.014,-.032),(.018,.013),(.004,.014)]]
            plate('Blue' if s>0 else 'Red',body,n)
            pipe('Brass',body,.0018,6,True)
            for j in range(3):
                q=p+V(((.008+.008*j)*s,.021,d*.009))
                line('Gold',q,q+Y*.012,.0023,5)
        line('Chrome',p+n*.01-Y*.041,p+n*.01+Y*.035,.0024,6)
    elif model=='custom':
        ford_crest(p,d,1.124)
    elif model=='tbird':
        for s in (-1,1):
            a=[p+V((s*x,y,0)) for x,y in [(0,-.022),(.079,-.013),(.111,.013),(0,.018)]]
            plate("Chrome",a,n)
            pipe("Polish",a,.0028,6,True)
            plate('Enamel',[p+(q-p)*.78+n*.003 for q in a],n)
            for x in [.041,.058,.075]:
                height=.0045
                line("Chrome",p+V((x*s,-.006,height*d)),p+V(((x+.009)*s,.009,height*d)),.0021,5)
        ball("Polish",p+n*.005,(.018,.026,.007),14,7)
        ball("Red",p+n*.009,(.011,.016,.005),12,6)
    else:
        # Cast shield at the center of the molding.
        def shield(scale,shift):
            return [p+V((x*scale,y*scale,d*shift)) for x,y in
                    [(-.046,.04),(-.018,.045),(0,.038),(.018,.045),(.046,.04),
                     (.031,.013),(.023,-.026),(0,-.047),(-.023,-.026),(-.031,.013)]]
        plate("Chrome",shield(1,0),n)
        pipe("Polish",shield(1,0),.0034,6,True)
        plate("Red" if model=='merc' else "Blue",shield(.814,.0035),n)
        pipe("Gold" if model=='merc' else "Nickel",shield(.814,.0035),.0029,6,True)
        for s in (-1,1):
            line("Gold" if model=='merc' else "Chrome",p+V((0,-.026,d*.008)),p+V((s*.019,.029,d*.008)),.0032,5)
        line("Chrome",p+n*.008-Y*.03,p+n*.008+Y*.036,.003,6)

def buick_fall(z):
    # The center deck slopes down while the blades continue out and up.
    return (.056*smooth((z-Rr+1.55)/.946)+
            .115*clamp((z-Rr+.978)/.826)**2.12)

def buick_emblem(trunk):
    # Fit the two wing castings and their dark reveal to the deck skin.
    def surface(x,d):
        z=Rr-d
        return trunk(x/(crown(z)-.003),z)
    for s in (-1,1):
        def blade(t,k):
            x=t*.173
            shift=(1-t**3)*.014
            return surface(s*x,.187+.082*t+shift*k)
        ts=rng(0,1,18)
        grid("Chrome",[[blade(t,k)+Y*y for k,y in [(-1,-.001),(-1,.006),(0,.014),(1,.007),(1,-.001)]]
                       for t in ts],Y+Z)
        lower=[surface(s*x,.157+x*.47) for x in rng(.004,.128,14)]
        pipe("Polish",[p+Y*.004 for p in lower],.005,7)
        p=surface(s*.109,.233)
        line("Nickel",p+Z*.027+Y*.001,p-Z*.014+Y*.014,.005,7)
    nose=surface(0,.158)
    top=surface(0,.246)
    rows=[]
    for t in rng(0,1,12):
        p=nose.lerp(top,t)
        w=.004+.017*sin(pi*t*.672)
        rows.append([p+V((w*k,h,0)) for k,h in [(-1,-.013),(-1,.012),(0,.028),(1,.012),(1,-.013)]])
    grid("Chrome",rows,Y+Z)
    for row,n in ((rows[0],Z),(rows[-1],-Z)):plate("Polish",row,n)

def fifties_crown(x,z):
    # A separate center pressing rises between the high front fenders.
    # End the rise at the cowl so the back edge and hinge do not move.
    t=clamp((z-hf)/(hoodend-hf))
    k=1-smooth((t-.468)/.532)
    a=abs(x)
    if model=='merc':
        crown=.047*(1-smooth((a-.396)/.423))-.023*exp(-((a-.803)/.134)**2)
        crown+=.006*exp(-(a/.031)**2)
    else:
        crown=.042*(1-a**3)-.013*exp(-((a-.881)/.131)**2)
    return crown*k*smooth((1-a)/.116)

def fifties_deck(x,z,t):
    # Continue the rear window's curve into the crown of the deck. Leave
    # both gutter edges at the quarter height, including the hinge corners.
    a=abs(x)
    h=(.036-.012*t)*(1-x*x)
    h+=(.079*(1-(1-t)**1.381)-.045*smooth((t-.58)/.42))*(1-a**3.5)
    return V((x*(crown(z)-.003),top(z)+h,z))

def fifties_shoulder(z):
    if model=='merc':
        # The chrome continues beneath a second step in the door stamping.
        run=clamp((z-hf)/(Rr-.127-hf))
        return .831-.033*run-.029*run**3-.024*smooth((run-.954)/.046)
    front=.813+.022*clamp((z-hf)/(DB-hf))
    return lerp(front,.616-.029*smooth((z-Zr+.412)/1.473),smooth((z-DB+.152)/.302))

def old_fender_edge(y):
    # The bright stone guard follows this same ellipse below the molding.
    h=y-.616
    run=.461 if h>0 else .134
    radius=.379 if h>0 else .371
    return DB+.245+run*(1-sqrt(max(0,1-(h/radius)**2)))

def fifties_pressing(z,y):
    waist=fifties_shoulder(z)
    h=y-waist
    fade=smooth((z-hf)/.266)*smooth((Rr-.127-z)/.245)
    if model=='merc':
        # Mercury's forward fender dissolves into a rolled step partway
        # along the door. The rear quarter carries the lower crown aft.
        crease=waist+.194-.066*clamp((z-Zf)/(DB-Zf))-.078*smooth((z-DA-.563)/.146)
        q=smooth((z-Zf+.84)/.558)*smooth((DB+.041-z)/.614)
        return fade*(.011*exp(-(h/.053)**2)-.013*exp(-((h+.079)/.193)**2)+
                     q*(.018*exp(-((y-crease+.044)/.095)**2)-.018*exp(-((y-crease-.017)/.043)**2)))
    front=.011*exp(-(h/.042)**2)*smooth((DB-.088-z)/.312)
    # The Oldsmobile's rear fender is a separate domed pressing. Draw in
    # the panel above it and round back to the same rocker and tail edges.
    if z<=DB:return front*fade
    rise=.379-.199*smooth((z-Zr+.121)/1.18)
    blend=smooth((z-old_fender_edge(y)+.039)/.142)
    upper=smooth((top(z)-y)/.122)
    full=smooth((z-DB)/.219)*fade*upper
    body=-.064*smooth((h+.255)/.288)
    fender=.089*sqrt(max(0,1-(max(0,h)/rise)**2))-.028*smooth(-h/.259)
    # Carry the upper corner out to the top of the lamp casting.
    tail=smooth((z-Rr+.387)/.236)*(.021+.053*smooth((y-.647)/.157))
    return full*(body+blend*fender)+tail

def fifties_guard(p,end):
    # Deep rolled tops on the Mercury and narrower, taller Oldsmobile
    # uprights. Keep the lit license recess between these two guards.
    n=Z*end
    front=end<0
    if model=='merc':
        profile=[(-.084,.025,.059,.019),(-.073,.036,.065,.037),
                 (-.039,.041,.067,.051),(.012,.046,.064,.053),
                 (.059,.053,.055,.055),(.092,.054,.053,.055),
                 (.115,.048,.048,.049),(.133,.037,.045,.039),
                 (.143,.022,.043,.023),(.146,.008,.044,.008)]
    else:
        profile=[(-.113,.023,.056,.014),(-.101,.033,.063,.035),
                 (-.072,.041,.067,.052),(-.019,.041,.067,.056),
                 (.041,.036,.062,.062),(.091,.032,.049,.077),
                 (.133,.032,.026,.074),(.151,.027,.022,.057),
                 (.161,.015,.018,.041),(.164,.008,.019,.027)]
    def section(h,w,offset,rad):
        if not front:
            if model=='merc':
                offset+=.066*smooth((h-.021)/.058)
                h*=.957
                w*=1.157
            else:
                offset+=.041*smooth((h-.028)/.091)
                w*=1.12
                h*=.838
        return [p+X*(w*sin(a))+Y*h+n*(offset+rad*cos(a)) for a in rng(0,tau,24)[:-1]]
    rows=[section(*row) for row in profile]
    grid("Chrome",rows[::-1] if front else rows,loop=True)
    plate("Polish",rows[0],-Y)
    plate("Polish",rows[-1],Y)
    if model=='merc':
        top=rows[5][0]
        torus("Nickel",top,n,.026,.0034,20,6)
        ball("Polish",top-n*.001,(.022,.022,.013),18,8)
    else:
        line("Nickel",rows[3][0]-n*.003,rows[4][0]-n*.003,.0046,6)

def fifties_tuck(z,y):
    # The lower quarter turns in under the overhanging tip. Use the
    # same return on the garnish so the moldings follow the stamped edge.
    tuck={'belair':.108,'delivery':.082,'tbird':.043,'custom':.065}[model]
    return tuck*smooth((top(z)-y)/.524)*smooth((z-Rr+.649)/.509)

def fifties_rocker(z):
    # Turn the lower quarter up as it runs into the bumper. On the two-seat
    # Ford the return has to pass over the exhaust outlets in the blade.
    front={'custom':.147,'delivery':.094,'belair':.079,'tbird':.11}[model]
    low=.248+front*smooth((Zf-.266-z)/.319)
    low+=.080*smooth((z-Zr+.13)/.751)
    lift={'custom':.054,'delivery':.063,'belair':.038,'tbird':.104}[model]
    return low+lift*smooth((z-Zr-.288)/.619)

def thunderbird_bumper():
    # A dropped end casting on each side of a raised center blade. Leave
    # both bores open all the way through for the flattened tailpipes.
    def section(x):
        t=smooth((abs(x)-.391)/.229)
        p=V((x,.449-.094*t,Rr-.076-.022*t))
        return [p+V((0,h,d)) for h,d in [
            (-.047,-.071),(-.059,-.017),(-.057,.019),(-.051,.043),(-.037,.055),
            (-.019,.059),(.017,.059),(.037,.054),(.049,.043),(.057,.019),(.058,-.011),(.044,-.061)]]
    rows=[section(x) for x in rng(-.615,.615,63)]
    grid('Chrome',rows[::-1],loop=True)
    for i,s in ((0,-1),(-1,1)):
        plate("Nickel",rows[i],X*s)
        p=V((s*.752,.345,Rr-.026))
        def ring(w,h,r,d):
            return [p+V((x,y,d)) for x,y in rect(w,h,r,8)]
        lip=ring(.227,.100,.044,0)
        body=[lip,ring(.238,.111,.046,.008),ring(.262,.122,.047,.011),
            ring(.291,.134,.049,.005),ring(.313,.148,.057,-.011),
            ring(.328,.155,.059,-.039),ring(.333,.155,.059,-.087),
            ring(.318,.152,.053,-.162)]
        grid('Chrome',body,Z,loop=True)
        inner=ring(.227,.100,.044,-.161)
        grid('Iron',[lip,inner],loop=True)
        grid('Nickel',[body[-1],inner],-Z,loop=True)
        # A dark outer sleeve behind the casting screens the underbody.
        # The tube moves vertically inside the opening on lowered springs.
        grid('Black',[inner,ring(.123,.099,.042,-.197)],Z,loop=True)
        pipe('Polish',body[1],.0036,6,True)
        # Wrap the corner toward the leading end of the bumper return.
        points=[(.872,.423,.094),(.894,.413,.121),(.9,.404,.177),
                (.897,.398,.251),(.886,.397,.285),(.841,.398,.308)]
        for h in (0,.019):
            hose("Chrome",[V((s*x,y-h,Rr-z)) for x,y,z in points],.017,9)
        box('Chrome',V((s*.854,.405,Rr-.249)),(.087,.058,.11),.019,radius=.027)
        box('Nickel',V((s*.824,.435,Rr-.223)),(.096,.031,.137),.009,radius=.015)
        screw("Nickel",V((s*.899,.399,Rr-.227)),X*s,.008,.012)
    q=V((0,.377,Rr+.003))
    box("Iron",q-Z*.037+Y*.024,(.298,.108,.074),.009,radius=.016)
    rim("Chrome",q-Z*.006,Z,.363,.184,.019,.012,6)
    for s in (-1,1):
        box("Chrome",q+V((s*.172,.003,-.028)),(.037,.171,.071),.011)
    license_panel(q,1)
    return .449

def fifties_bumper(end):
    """Shape the chrome blade in plan and in elevation, including its returns."""
    front=end<0
    bird=model=='tbird'
    old=model in ('old88','merc')
    custom=model=='custom'
    delivery=model=='delivery'
    chevy=model=='belair'
    n=Z*end
    if bird and not front:return thunderbird_bumper()
    y,deep,back,corner_r={
        'merc':(.361,.081,.067,.168),
        'old88':(.362,.088,.072,.187),
        'delivery':(.367,.084,.058,.148),
        'belair':(.36,.094,.067,.172),
        'custom':(.356,.091,.044,.143),
        'tbird':(.302,.056,.049,.132),
        'buick':(.366,.073,.058,.191)
    }[model]
    if not front and (old or custom):y+=.048
    if delivery:
        y=.366 if front else .386
        deep=.079 if front else .085
    if chevy:
        y=.362 if front else .383
        deep=.097 if front else .072
    w=hw-(.068 if old else .011 if model=='buick' else .039)
    turn=w-corner_r
    def point(t):
        a=clamp((abs(t)-.73)/.197)
        angle=pi*.5*a
        f=min(1,abs(t)/.73)
        x=f*turn+corner_r*sin(angle)
        z=.069+back*f*f+corner_r*(1-cos(angle))+max(0,abs(t)-.927)*1.683
        rise=0
        if model=='old88':
            # The front center sits lower than the shelves under the lamps.
            rise=.018*smooth((x-.306)/.263) if front else -.019*(1-smooth((x-.211)/.096))
            z+=.018*(1-smooth((x-.224)/.087)) if not front else .013*f*f
        if bird:
            rise=.123*smooth((x-.504)/.161)
        if custom:
            rise=.026*smooth((x-.162)/.203)*(1 if front else -1)
        if delivery:
            outside=smooth((x-.562)/.175)
            rise=(.021 if front else .024)*outside
            if not front:z+=.023*(1-smooth((x-.188)/.086))
        if chevy:
            rise=.011*(1-smooth((x-.456)/.239)) if front else -.008*smooth((x-.572)/.12)
        if not front and model=='buick':
            rise=.009*(1-f*f)-.017*(1-smooth((x-.173)/.068))
        return V((copysign(x,t),y+rise,end*(Rr-z))),V((copysign(sin(angle),t),0,end*cos(angle)))
    def shape(t):
        p,normal=point(t)
        height=deep
        if model=='buick' and not front:
            height-=.022*(1-smooth((abs(p.x)-.173)/.068))
        if model=='old88' and not front:height-=.023*(1-smooth((abs(p.x)-.215)/.108))
        if bird:height+=.021*smooth((abs(p.x)-.493)/.166)
        if delivery:
            height+=.023*smooth((abs(p.x)-.544)/.201)
            contour=[(-.074,-.821),(-.032,-.958),(.013,-1),(.043,-.957),(.058,-.863),
                     (.068,-.706),(.07,-.464),(.068,-.229),(.061,.054),(.052,.36),
                     (.043,.704),(.039,.85),(.031,.956),(.016,.994),(-.042,.973),(-.105,.926)]
        elif chevy:
            if front:height+=.029*smooth((abs(p.x)-.553)/.177)
            contour=[(-.077,-.851),(-.033,-.945),(.014,-.979),(.037,-.954),
                     (.055,-.872),(.065,-.696),(.068,-.411),(.063,.057),
                     (.049,.194),(.041,.688),(.032,.873),(.017,.961),(-.089,.982)]
        elif model=='buick':
            contour=[(-.043,-.73),(-.029,-.97),(-.009,-1),(.029,-.893),(.051,-.623),
                     (.059,-.314),(.063,.16),(.055,.567),(.043,.746),(.012,.917),(-.051,.966)]
        elif model=='old88':
            contour=[(-.059,-.844),(-.029,-.963),(.009,-.995),(.035,-.922),
                     (.052,-.752),(.062,-.457),(.066,-.193),(.067,.193),
                     (.063,.409),(.055,.667),(.041,.824),(.016,.932),(-.031,.969),(-.084,.973)]
        elif old:
            contour=[(-.053,-.75),(-.021,-.99),(.024,-1),(.047,-.94),(.057,-.78),(.051,-.66),(.039,-.59),
                     (.042,-.52),(.055,-.41),(.062,-.211),(.062,.374),(.058,.562),(.046,.731),(.025,.888),(-.012,.969),(-.059,.982)]
        else:
            contour=[(-.053,-.71),(-.023,-.971),(.024,-1),(.049,-.927),(.061,-.72),(.064,-.538),(.063,-.291),
                     (.054,.038),(.047,.164),(.051,.291),(.066,.478),(.068,.726),(.054,.918),(.034,1),(-.052,.987)]
        return [p+normal*dx+Y*(dy*height) for dx,dy in contour]
    us=rng(-1,1,104)
    rows=[shape(u) for u in us]
    grid("Chrome",rows if front else rows[::-1],loop=True)
    for s in [-1,1]:
        plate("Polish",shape(s),-n)
        p,normal=point(.971*s)
        seat=.057 if model=='merc' else .061 if model=='old88' else .039 if chevy else .05 if delivery else .052 if model=='buick' else .065
        screw("Polish",p+normal*seat+Y*.044,normal,.009,.012)
        if bird:
            q=V((s*.743,y+.084,F+.105))
            box("Chrome",q,(.264,.137,.139),.032,radius=.041,steps=6)
            p=q+n*.068-Y*.002
            box("Black",p,(.218,.082,.023),.008,radius=.019)
            box("Lens",p+n*.012,(.169,.049,.014),.006,radius=.013)
            rim('Nickel',p+n*.014,n,.186,.055,.012,.0054,5)
            for dx in rng(-.067,.067,8):
                line("Lens",p+V((dx,-.019,-.019)),p+V((dx,.019,-.019)),.0014,5)
        if old:
            x=.321 if model=='merc' and front else .356 if model=='merc' else .362 if front else .301
            p,_=point(s*.73*x/turn)
            fifties_guard(p,end)
        if delivery:
            # The polished center blade nests into the taller corner caps.
            path=shape(s*.73*.588/turn)
            pipe("Nickel",path[1:-1],.0032,6)
        if custom or ((chevy or delivery) and front):
            x=.462 if delivery else .421 if custom and not front else .341 if custom else .306
            p,_=point(s*.73*x/turn)
            h=.13 if chevy else .092 if custom else .114
            q=p+n*.057+Y*(.067 if chevy else .017 if delivery else .035)
            # Tapered guards folded over the bumper edge.
            def guard(a):
                q1=q+V((.046*sin(a),0,.057*cos(a)))
                return q1
            profile=[(-h,.59,0),(-h+.022,.916,.018),(-.051,1.117,.027),(-.006,1,.021),
                     (.035,.786,.011),(h-.025,.739,.013),(h,.482,.003)]
            rows=[]
            for dy,scale,dz in profile:
                rows.append([q+(guard(a)-q)*scale+n*dz+Y*dy for a in rng(0,tau,20)[:-1]])
            grid('Chrome',rows,n,loop=True)
            plate('Polish',rows[0],-Y)
            plate('Polish',rows[-1],Y)
            if custom:
                box("Seal",q+Y*.016+n*.062,(.013,.141,.019),.006)
        if chevy and front:
            # The black rubber tips sit above the rolled blade. Cast ribs
            # turn the chrome back into the sides below the fender.
            q=V((s*.711,.512,F+.064))
            lathe("Chrome",q,-Z,[(-.126,.083),(-.084,.096),(-.039,.094),
                                  (.017,.078),(.033,.072),(.041,.061)],36)
            lathe("Bakelite",q,-Z,[(.039,.061),(.052,.061),(.082,.052),
                                    (.101,.033),(.112,.013),(.114,.004)],36)
            torus("Polish",q-Z*.038,Z,.065,.0045,32,6)
            upper=[q+V((s*x,y,d)) for x,y,d in [(.046,-.009,.006),(.119,-.012,.038),
                   (.185,-.013,.077),(.209,-.02,.131),(.216,-.023,.206),(.212,-.02,.32)]]
            pipe("Chrome",spline(upper,5),.022,11)
            p=V((s*.954,.364,F+.226))
            pipe("Chrome",spline([p+V((-s*.011,-.006,-.076)),p,p+Z*.139],6),.0093,8)
            q,normal=point(s*.912)
            screw("Polish",q+normal*.045+Y*.043,normal,.007,.009)
    if not (chevy and not front):
        plate_y=.301 if bird else y+.016
        if not front and (custom or model=='buick'):plate_y+=.066 if custom else .104
        pos=V((0,plate_y,end*(Rr+(-.041 if model=='buick' else .019))))
        if delivery and not front:
            pos.y=.382
            pos.z=Rr-.002
            box("Iron",pos-Z*.057,(.323,.126,.039),.007,radius=.018)
        if model=='old88' and not front:
            pos.y=.478
            pos.z=Rr+.013
            box("Chrome",pos-Z*.069-Y*.084,(.373,.037,.126),.011,radius=.018)
            rim("Nickel",pos-Z*.01,Z,.344,.18,.022,.0071,6)
        box("Iron",pos-n*.029,(.196,.079,.062),.012)
        if model=='buick' and not front:
            box("Iron",pos-Y*.051-Z*.034,(.122,.061,.041),.008)
            box("Black",pos-Z*.072,(.369,.197,.071),.008,radius=.027,steps=5)
            rim("Chrome",pos-Z*.039,Z,.367,.196,.025,.0045,5)
        license_panel(pos,end)
    return y

def fifties_ornaments():
    """Castings that follow the curve of the moving hood in its closed position."""
    if model=='tbird':return  # The Thunderbird carries a functional scoop.
    def base(x,z):
        u=x/(hoodwidth(hf+max(0,z))-.004)
        if z>=0:return hood_skin(u,hf+z)
        # On the front radius, z is the distance ahead of the tangent line.
        reach=hf-hood_roll(u,1).z
        return hood_roll(u,asin(clamp(-z/reach))*2/pi)
    def molding(section):
        # z, half-width, center height and vertical radius of the casting.
        rows=[]
        for z,w,h,r in section:
            q=base(0,z)+Y*h
            rows.append([q+V((w*cos(a),r*sin(a),0)) for a in rng(0,tau,20)[:-1]])
        grid('Chrome',rows,loop=True)
        plate('Polish',rows[0],-Z)
        plate('Polish',rows[-1],Z)
    def blade(x,path):
        a=[base(x,z)+V((-.0029,h,0)) for z,h in path]
        b=[q+X*.0058 for q in a]
        plate("Chrome",a,-X)
        plate("Chrome",b,X)
        grid("Polish",[a,b],Y,loop=True)
        pipe("Polish",[(p+q)*.5 for p,q in zip(a,b)],.0032,6,True)
    if model=='merc':
        # 8M ornament. Swept horns bend back from a low pointed center spine.
        molding([(-.053,.003,.008,.004),(-.019,.019,.008,.011),(.016,.027,.007,.013),
                 (.052,.026,.009,.015),(.144,.02,.011,.013),(.28,.009,.007,.01),(.36,.003,.003,.006)])
        blade(0,[(-.031,.013),(.09,.033),(.32,.017),(.341,.011),(.12,.007)])
        for s in [-1,1]:
            def wing(t,v):
                x=s*(.074+.019*v)*sin(t*pi/2)
                z=.013+.041*v+(.172-.023*v)*(1-cos(t*pi/2))
                q=base(x,z)
                q.y+=.012+.014*sin(pi*v)+.003*sin(pi*t)
                return q
            ts=rng(0,1,22)
            grid("Chrome",[[wing(t,v) for v in rng(0,1,8)] for t in ts],Y)
            for v in [0,1]:
                path=[wing(t,v) for t in ts]
                grid("Chrome",[[p,p-Y*.015] for p in path],Z if v else -Z)
                pipe("Polish",path,.0027,6)
    elif model=='old88':
        # Oldsmobile's aircraft has a straight leading edge and twin booms.
        molding([(-.062,.003,.054,.004),(-.035,.009,.05,.008),(.011,.014,.045,.012),
                 (.066,.018,.041,.013),(.147,.014,.034,.01),(.213,.006,.021,.008),(.258,.003,.007,.006)])
        blade(0,[(.126,.042),(.218,.069),(.231,.063),(.187,.02),(.142,.022)])
        for s in [-1,1]:
            def wing(u,v):
                z=.012+.018*u+v*(.091-.036*u)
                q=base(s*u*.099,z)
                q.y+=.042-.017*u*u+.004*sin(pi*v)
                return q
            rows=[[wing(u,v) for v in rng(0,1,8)] for u in rng(0,1,12)]
            grid("Chrome",rows,Y)
            for k in [0,-1]:pipe("Polish",[p[k] for p in rows],.0032,6)
            for u in [.418,.644,.871]:line("Nickel",wing(u,1),wing(u,.66),.0022,5)
            a=base(s*.099,.024)
            path=[a-Y*.006,a+Y*.019]+[base(s*(.099-.007*u),.04+.237*u)+Y*(.026-.026*u) for u in rng(0,1,21)]
            pipe("Chrome",path,.0092,9)
        line('Chrome',base(0,.123),base(0,.123)+Y*.033,.014,10)
    elif model=='delivery':
        # The 1956 eagle has low delta wings and a fin on each outer edge.
        molding([(-.049,.004,.014,.004),(-.011,.012,.021,.012),(.021,.019,.012,.015),
                 (.066,.021,.011,.014),(.191,.013,.013,.016),(.292,.003,.015,.007)])
        for s in [-1,1]:
            def wing(u,v):
                z=.029+.168*u+v*(.181-.126*u)
                return base(s*u*.129,z)+Y*(.014-.008*u+.005*sin(pi*v))
            rows=[[wing(u,v) for v in rng(0,1,9)] for u in rng(0,1,18)]
            grid("Chrome",rows,Y)
            for k in [0,-1]:
                path=[p[k] for p in rows]
                grid("Chrome",[[p,p-Y*.017] for p in path],Z if k else -Z)
                pipe("Polish",path,.003,6)
            blade(s*.098,[(.145,.006),(.193,.041),(.239,.043),(.214,.009)])
    elif model=='custom':
        # The Custom uses the small circular crest on the long hood spear.
        molding([(-.023,.002,.004,.004),(.028,.015,.009,.011),(.082,.021,.011,.014),
                 (.132,.016,.011,.014),(.265,.009,.006,.009),(.393,.003,.004,.006)])
        p=base(0,.092)+Y*.047
        lathe("Chrome",p,-Z,[(-.025,.014),(-.013,.031),(.011,.033),(.016,.029)],24)
        cyl("Nickel",p-Z*.016,Z,.027,.003,22)
        torus("Polish",p-Z*.019,Z,.027,.0028,24,6)
        ford_crest(p-Z*.019,-1,.375)
    elif model=='belair':
        for s in [-1,1]:
            # A pair of long pressed flutes reach the cowl. Each front recess
            # carries a small rocket with a hollow mouth and swept vertical fin.
            center=.418*s
            def flute(t,u):
                z=lerp(-.041,hoodend-hf-.063,t)
                r=.094-.047*t
                q=base(center+r*u,z)
                spread=(1-smooth((t-.166)/.834))**.661
                h=.018+.023*exp(-((abs(u)-.58)/.229)**2)
                q.y+=spread*h*(1-u**4)*smooth(t/.13)-.002
                return q
            grid("Paint",[[flute(t,u) for u in rng(-1,1,26)] for t in rng(0,1,47)],Y)
            def channel(t,u):
                z=lerp(-.051,.216,t)
                a=.042*max(0,sin(pi*t))**.48
                q=base(center+u*a,z)
                q.y+=.004+.007*t+.019*(u*u)*sin(pi*t)+.008*t*t
                return q
            ts=rng(.01,.99,21)
            grid('Chrome',[[channel(t,u) for u in rng(-1,1,13)] for t in ts],Y)
            for u in [-1,1]:pipe("Polish",[channel(t,u) for t in ts],.0032,7)
            p=base(center,.12)+Y*.03
            lathe("Chrome",p,-Z,[(-.102,.021),(-.093,.036),(-.047,.038),(-.019,.036),(-.007,.025)],26)
            cyl("Shadow",p+Z*.006,Z,.024,.006,26)
            for dx in [-.015,-.008,0,.008,.015]:
                line("Nickel",p+V((dx,-.019,.002)),p+V((dx,.018,.002)),.0019,5)
            path=[channel(t,0)+Y*.014 for t in ts]
            pipe("Chrome",path,.009,9)
            blade(center,[(.019,.013),(.113,.103),(.16,.103),(.126,.021)])

def ford_crest(p,d,scale):
    n=Z*d
    def point(x,y,h=0):
        return p+V((x,y,0))*scale+n*h
    frame=[point(x,y) for x,y in [(-.044,.027),(.044,.027),(.036,-.023),(0,-.04),(-.036,-.023)]]
    plate("Chrome",frame,n)
    pipe("Polish",frame,.004*scale,6,True)
    for s in [-1,1]:
        inside=[point(s*x,y,.002) for x,y in [(.001,.009),(.039,.023),(.033,-.021),(.023,-.026)]]
        plate("Red" if s*d<0 else "Blue",inside,n)
        pipe("Polish",inside,.0025*scale,6,True)
        for i in [1,2]:ball("Polish",point(s*(.017+i*.006),.013-i*.005,.003),(.003*scale,)*3,8,4)
    line("Chrome",point(-.036,.036),point(.036,.036),.005*scale,7)
    for j in range(-3,4):
        line("Polish",point(.011*j,.037),point(.012*j,.046),.0027*scale,5)

def fifties_bowtie(p,scale):
    # The inset bowtie and its enamel sit on a common center boss.
    icon(p,-1,scale)
    cyl('Chrome',p+Z*.006,Z,.004,.038,12)


def fifties_header():
    # Deep front returns move with the hood. Keep the lower apron stationary
    # and sample both edges from this one joint.
    old=model in ('merc','old88')
    drop,half,center={
        'merc':(.719,.504,.006),'old88':(.672,.512,.003),
        'delivery':(.714,.603,.008),'belair':(.708,.584,.009),
        'custom':(.713,.605,.012),'tbird':(.758,.596,.012)
    }[model]
    def hood(u,t):
        a=hood_roll(u,1)
        y=drop+.019*u*u
        if model=='merc':y+=.019*(1-u*u)*sin(pi*abs(u))
        if model=='tbird':y-=.031*u*u
        z=F+(.047 if old else .068)+(.062 if old else .036)*u*u
        b=V((u*half,y,z))
        p=a.lerp(b,t)
        p.x=lerp(a.x,b.x,t+.157*sin(pi*t) if old else t**1.608)
        p.z-=center*sin(pi*t)*(1-u**4)
        return p
    us=rng(-1,1,44)
    vs=rng(0,1,14)
    with group("Hood"):
        if model=='belair':
            fifties_ornaments()
        elif model!='tbird':
            with group('HoodDetails',(0,top(hoodend)-.031,hoodend),'Hood'):
                fifties_ornaments()
        if model!='tbird':
            # Continue the clear coat over the roll, hiding the upper flange.
            grid("Paint",[[hood(u,t) for u in us] for t in vs],-Z)
            pipe("Shadow",[hood(u,1) for u in us],.0037,6)
            grid("Paint",[[hood(u,1),hood(u,1)+Z*.019+Y*.004] for u in us],-Y)
            for s in (-1,1):
                pipe("Shadow",[hood(s,t) for t in vs],.0037,6)
                grid("Paint",[[hood(s,t),hood(s,t)+Z*.024] for t in vs],X*s)
        if old:
            p=hood(0,.344)-Z*.012
            fifties_badge(p,-1)
            fifties_stamp("MERCURY" if model=='merc' else "OLDSMOBILE",
                          lambda x:hood(x/.533,.816),-1,.024 if model=='merc' else .021,.076 if model=='merc' else .049)
        if model in ('delivery','belair'):
            shade="Gold" if model=='belair' else "Chrome"
            for s in (-1,1):
                pts=[hood(s*x/.62,.903-.441*x/.244)-Z*.01 for x in rng(0,.244,16)]
                grid(shade,[[p-Y*.007,p-Z*.004,p+Y*.007] for p in pts],-Z)
                pipe(shade,pts,.0064,7)
                grid(shade,[[p-Y*.007,p-Y*.007+Z*.018,p+Y*.007+Z*.018,p+Y*.007] for p in pts],-Z)
            if model=='delivery':
                fifties_bowtie(hood(0,.409)-Z*.016,.987)
            else:
                node("ChevyNose",hood(0,.416)-Z*.008,"Hood")
        if model=='custom':
            fifties_stamp('FORD',lambda x:hood(x/.622,.651),-1,.028,.102)
    def edge(u):
        lip=hood_roll(u,1) if model=='tbird' else hood(u,1)
        return lip-Y*.0037
    def apron(u,t):
        top=edge(u)
        base=V((u*.631,.307,F+.127+.043*u*u))
        p=base.lerp(top,t)
        p.z+=.016*sin(pi*t)
        return p
    grid("Paint",[[apron(u,t) for u in us] for t in vs],-Z)
    if model=='tbird':
        fifties_badge(apron(0,.864)-Z*.009,-1)
    else:
        # The fixed ledge follows both edges of the deeper hood return.
        # Keep the mounting flange behind the wings even beside the grille.
        def ledge(u):
            return hood_roll(u,1)+Z*.065-Y*.032
        with group('Apron'):
            grid('Paint',[[edge(u),edge(u)+Z*.036-Y*.004,ledge(u),
                           ledge(u)+Z*.028] for u in us],-Z)
            pipe('Seal',[ledge(u)+Z*.021 for u in us],.006,7)
            for u in [-.894,-.529,.529,.894]:
                screw('Nickel',ledge(u)+Z*.009+Y*.003,Y,.006,.006)
    return apron,hood

def fifties_wing(s,apron,hood):
    # Sweep a full headlamp bucket back to the four sides of the fender
    # opening. Each car has its own brow, ring, cut line and parking lamp.
    old=model in ('merc','old88')
    custom=model=='custom'
    delivery=model=='delivery'
    bird=model=='tbird'
    belair=model=='belair'
    x,y,depth,visor={
        'merc':(.774,.746,.118,.019),
        'old88':(.765,.77,.111,.023),
        'delivery':(.784,.81,.096,.069),
        'belair':(.786,.79,.081,.098),
        'custom':(.813,.751,.085,.101),
        'tbird':(.763,.715,.083,.078)
    }[model]
    p=V((s*x,y,F+depth))
    rad=.103 if old else .099
    headlight(p,rad)
    def ring(a):
        over=max(0,sin(a))
        dx=(.133 if old else .143 if not bird else .134)*cos(a)
        dy=(.136 if old else .15 if sin(a)>0 or delivery else .118)*sin(a)
        dz=.011-visor*over**1.389+(.023 if old or delivery else .011)*max(0,-sin(a))
        return p+V((s*dx,dy,dz))
    def inner(a):
        return p+V((s*.111*cos(a),.111*sin(a),.004))
    def sleeve(a,t):
        q=inner(a).lerp(ring(a),t)
        return q+V((s*cos(a),sin(a),-.48))*.005*sin(pi*t)
    aa=rng(0,tau,48)[:-1]
    grid("Chrome" if delivery or old else "Shadow",[[sleeve(a,t) for a in aa] for t in rng(0,1,7)],-Z,loop=True)
    bright="Chrome" if delivery or belair or old else "Paint"
    pipe(bright,[ring(a) for a in aa],.009 if delivery or belair else .0055,8,True)
    for a in [pi*1.29,pi*1.71]:
        screw("Nickel",sleeve(a,.611)-Z*.006,-Z,.004,.004)
    # Trace a continuous border, starting at the outboard corner of the wing.
    targets=[]
    def arc_to(pt,a1,a2,steps):
        targets.extend((pt(t),lerp(a1,a2,t)) for t in rng(0,1,steps)[:-1])
    arc_to(lambda u:corner(s,hf,u),.689,2.273,16)
    arc_to(lambda t:hood_roll(s,t),2.273,2.624,12)
    if not bird:
        arc_to(lambda t:hood(s,t),2.624,3.366,12)
    start_angle=2.624 if bird else 3.366
    arc_to(lambda t:apron(s,1-t),start_angle,4.114,13)
    lower=sidepos(s,hf,rocker(hf))
    arc_to(lambda t:apron(s,0).lerp(lower,t),4.114,5.173,12)
    arc_to(lambda t:sidepos(s,hf,lerp(rocker(hf),top(hf),t)),5.173,tau+.689,23)
    def quarter(q,a,t):
        start=ring(a)
        v=V((s*cos(a),sin(a),.016))
        # Raised visor at the front, a broad radius at the outside return.
        factor=.012+.021*max(0,cos(a))+.011*max(0,sin(a))
        if old:factor+=.024*max(0,cos(a))
        b=start.lerp(q,t)
        b+=v*factor*sin(t*pi)
        # The hood lip rises past the lamp bucket before it swings away.
        shoulder=smooth((a-2.113)/.16)*smooth((start_angle+.15-a)/.15)
        b.x+=s*shoulder*(.006*t+(.026 if custom else .021)*sin(t*pi))
        if sin(a)<-.22:b.z+=.022*sin(t*pi)
        return b
    grid('Paint',[[quarter(q,a,t) for q,a in targets] for t in rng(0,1,16)],-Z+X*s,loop=True)
    if model=='merc':
        c=p-Y*.203-Z*.009
        # These lamps have a wide, rounded bezel below the sealed beam.
        box('Chrome',c+Z*.022,(.134,.111,.094),.018,radius=.048,steps=7)
        rim('Polish',c-Z*.025,-Z,.124,.098,.044,.0054,7)
        ball('Lens',c-Z*.024,(.053,.043,.019),26,12)
        for u in rng(-.042,.042,7):
            h=.042*sqrt(max(0,1-(u/.053)**2))
            def rib(v):
                depth=.019*sqrt(max(0,1-(u/.053)**2-(v/.043)**2))
                return c+V((u,v,-.024-depth))
            pipe('Lens',[rib(v) for v in rng(-h,h,14)],.0013,5)
        for j in (-1,1):
            screw('Chrome',c+V((j*.058,0,-.024)),-Z,.0034,.005)
    if model=='old88':
        # The bright side molding starts on the edge of the lamp bezel.
        h=fifties_shoulder(hf)
        a=lerp(5.173,tau+.689,(h-rocker(hf))/(top(hf)-rocker(hf)))
        path=[quarter(sidepos(s,hf,h),a,t)+X*s*.004 for t in rng(0,1,17)]
        pipe('Chrome',path,.0103,8)
        # The horizontal ribs stop below the sealed beam's lower bezel.
        c=p-Y*.199+Z*.004
        box('Chrome',c+Z*.03,(.171,.157,.106),.017,radius=.048,steps=6)
        box('Shadow',c-Z*.018,(.156,.145,.019),.006,radius=.042,steps=5)
        rim('Polish',c-Z*.031,-Z,.161,.151,.042,.0061,6)
        for j in range(3):
            line('Chrome',c+V((-.076,j*.031-.019,-.033)),c+V((.076,j*.031-.019,-.033)),.0049,6)
        ball("Lens",c-Y*.044-Z*.033,(.054,.021,.014),20,8)
        for dx in [-.031,0,.031]:
            line("Lens",c+V((dx,-.057,-.045)),c+V((dx,-.032,-.045)),.0016,5)
    if delivery:
        # The parking lamps are inset in the outer ends of the grille
        # casting. Its bottom rolls out into three ribs on the bumper return.
        c=V((s*.778,.554,F+.083))
        def lip(w,h,r,d):
            return [c+V((s*x,y,d+.173*x+.039*y)) for x,y in rect(w,h,r,7)]
        rows=[lip(*dims) for dims in [
            (.245,.197,.058,.108),(.25,.194,.06,.012),(.24,.185,.056,-.015),
            (.215,.157,.048,-.026),(.188,.138,.043,-.022),(.173,.126,.04,-.014)]]
        grid("Chrome",rows,-Z,loop=True)
        pipe("Polish",rows[2],.0058,7,True)
        plate("Shadow",rows[-1],-Z)
        pipe("Nickel",rows[-1],.0043,7,True)
        lens=[lip(*dims) for dims in [(.154,.105,.028,-.016),(.151,.103,.027,-.027),(.133,.088,.022,-.032)]]
        grid("Lens",lens,-Z,loop=True)
        plate("Lens",lens[-1],-Z)
        for i in range(-6,7):
            dx=i*.009
            line("Lens",c+V((s*dx,-.038,-.034+.173*dx)),c+V((s*dx,.038,-.031+.173*dx)),.0014,5)
        for i in (-1,1):
            screw("Chrome",c+V((s*i*.097,0,-.025+i*.017)),-Z,.004,.007)
        upper=[V((s*x,y,F+d)) for x,y,d in [(.568,.668,.086),(.66,.663,.072),
               (.788,.658,.078),(.863,.65,.096),(.899,.623,.131),
               (.908,.596,.172),(.918,.583,.243),(.925,.572,.368)]]
        pipe("Chrome",spline(upper,5),.023,10)
        stations=[(.809,.05),(.866,.056),(.893,.084),(.917,.123),(.924,.201),(.922,.326)]
        def corner_panel(x,d,t):
            return V((s*(x+.005*t),.429+t*(.094+.054*smooth((d-.051)/.126)),F+d+.023*t))
        grid("Chrome",[[corner_panel(x,d,t) for x,d in stations] for t in rng(0,1,7)],X*s-Z)
        for j in range(3):
            path=[corner_panel(x,d,.29+.207*j)+X*s*.002 for x,d in stations[2:]]
            pipe("Nickel",path,.0047,6)

def fifties_grille():
    # Grille channels and teeth sample the same compound curvature. The outer
    # radius belongs to the surround. Individual fins remain upright.
    span,lo,hi,dz,edge={
        'merc':(.639,.455,.674,.064,.067),
        'old88':(.654,.414,.63,.049,.081),
        'delivery':(.679,.435,.677,.052,.009),
        'belair':(.762,.418,.671,.051,.091),
        'custom':(.848,.442,.636,.052,.039),
        'tbird':(.659,.316,.632,.054,.069)
    }[model]
    def curve(u,v):
        a=abs(u)
        xx=span-edge*abs(v)**5
        low,high=lo,hi
        if model=='merc':
            low+=.037*u*u
            high+=.018*(1-exp(-(u/.293)**2))-.045*u**6
            xx-=.026*smooth((v+.058)/.615)
        elif model=='old88':
            high+=.013*(1-exp(-(u/.266)**2))-.061*u**8
            xx=span-edge*smooth((v+.104)/1.102)
        elif model=='custom':
            xx=span-.016*v-.021*abs(v)**8
            high+=.021*(1-a)-.029*(1-a)**15
            low-=.023*(1-smooth((a-.391)/.088))
        elif model=='tbird':
            low+=.023*u*u
            high-=.047*u**4
        elif model=='delivery':
            high-=.018*u*u
            low+=.011*u**4
        elif model=='belair':
            high-=.049*u**4
            low-=.037*(1-smooth((a-.566)/.29))
        z=F+.029+dz*u*u+(.035 if model=='merc' else .016)*v*v
        if model=='delivery':z+=.022*v
        return V((xx*u,lerp(low,high,(v+1)/2),z))
    us=rng(-1,1,48)
    vs=rng(-1,1,22)
    grid("Shadow",[[curve(u,v) for u in us] for v in vs],-Z)
    # Fold the dark inner edge into a shallow tunnel behind the bright rim.
    edgepts=([curve(u,-1) for u in us[:-1]]+[curve(1,v) for v in vs[:-1]]+
             [curve(u,1) for u in us[:0:-1]]+[curve(-1,v) for v in vs[:0:-1]])
    grid("Black",[edgepts,[p+Z*.052 for p in edgepts]],-Z,loop=True)
    if model=='merc':
        # Eight bays of six slim, curved teeth. The dark return between
        # each pair stays visible behind the polished leading edge.
        pipe('Paint',[p-Z*.002 for p in edgepts],.019,9,True)
        for side in (-1,1):
            for i in range(24):
                x=side*(.056+.0238*i+.0025*(i//6))
                row=[]
                for v in vs:
                    span_at=curve(1,v).x
                    if abs(x)>span_at:continue
                    p=curve(x/span_at,v)
                    p.z+=.023-.027*sqrt(max(0,1-v*v))
                    section=[p+V((dx,0,dz)) for dx,dz in (
                         (-.0056,.017),(-.0056,-.017),(-.0045,-.021),
                         (0,-.023),(.0045,-.021),(.0056,-.017),(.0056,.017))]
                    row.append(section)
                if len(row)>1:
                    grid("Chrome",[q[1:-1] for q in row],-Z)
                    grid("Iron",[q[:2] for q in row],-X)
                    grid("Iron",[q[-2:] for q in row],X)
                    plate('Nickel',row[0],-Y)
                    plate('Nickel',row[-1],Y)
            for i in (6,12,18):
                x=side*(.044+.0238*i+.0025*(i//6))
                path=[curve(x/curve(1,v).x,v)+Z*(.013-.017*sqrt(max(0,1-v*v))) for v in vs]
                pipe("Nickel",path,.0074,7)
        # A crossbar follows the bow at the tips of the vertical teeth.
        for s in (-1,1):
            bar=[curve(s*u,.081)-Z*.031 for u in rng(.067,.986,30)]
            pipe("Nickel",bar,.012,8)
            pipe("Polish",[q-Z*.009+Y*.005 for q in bar],.004,6)
        p=curve(0,0)-Z*.036
        box("Chrome",p+Z*.025,(.104,.222,.101),.024,radius=.043,steps=6)
        box("Polish",p-Z*.022,(.053,.181,.019),.006,radius=.022,steps=5)
        fifties_stamp('EIGHT',lambda y:p+Y*y-Z*.031,-1,.022,.033,vertical=True)
        for j in (-1,1):screw("Polish",p+V((0,.091*j,-.022)),-Z,.005,.007)
    elif model=='old88':
        for y,drop,r in [(.969,.008,.036),(-.092,.008,.016)]:
            # Two nested arches. Each end rolls down to the bumper blade.
            def point(t):
                high=curve(t,y)
                high.z-=.021
                high.y+=drop
                if y<0:high.x*=.831
                high.y-=(.057 if y>0 else .025)*abs(t)**11
                return high
            path=[point(t) for t in us]
            for s in [-1,1]:
                p=point(s)
                continuation=[p+V((s*.012*sin(pi*t/2),-.067*t,.027*t)) for t in rng(0,1,7)[1:]]
                if s<0:path=continuation[::-1]+path
                else:path+=continuation
            pipe("Chrome",path,r,12)
            if y>0:pipe("Polish",[p+Y*.017-Z*.026 for p in path],.0053,7)
        pipe("Polish",[curve(u,-.913)-Z*.021 for u in us],.009,7)
        # The upper arch lands on a rolled chrome ledge below each
        # parking lamp. The inner arch turns up from the lower grille.
        for s in (-1,1):
            path=[V((s*x,y,F+d)) for x,y,d in [(.576,.474,.089),(.614,.464,.081),
                (.692,.458,.076),(.779,.465,.101),(.836,.469,.132),
                (.878,.466,.184),(.898,.449,.246)]]
            hose('Chrome',path,.017,9)
            hose('Nickel',[q+Y*.014+Z*.004 for q in path],.0047,6)
    else:
        # Horizontal bars on the Ford sedan, broad rectangles on the 1956
        # Chevrolet, fine square cells on the Thunderbird and Bel Air.
        bird=model=='tbird'
        custom=model=='custom'
        belair=model=='belair'
        if bird:
            pipe("Chrome",[p-Z*.013 for p in edgepts],.016,9,True)
            upper=[curve(u,1)-Z*.021+Y*.006 for u in us]
            pipe('Polish',upper,.009,7)
        else:
            pipe("Chrome",[p-Z*.015 for p in edgepts],.011 if custom else .019,9,True)
            upper=[curve(u,1) for u in us]
            pipe('Polish',[p+Y*.009-Z*.021 for p in upper],.009 if custom else .019,9)
        count=6 if custom else 23 if bird else 22 if belair else 7
        for i in range(-count+1,count):
            x=i*span/count
            path=[]
            for v in vs:
                width=curve(1,v).x
                if abs(x)<width:
                    q=curve(x/width,v)-Z*.006
                    if model=='delivery':q.z-=.003
                    path.append(q)
            if len(path)>1:
                pipe('Gold' if belair else 'Nickel' if bird else 'Chrome',path,.0064 if custom else .0032 if bird or belair else .0047,6)
        for v in rng(-.796,.796,4 if custom else 5 if model=='delivery' else 8 if bird else 9):
            path=[curve(u,v)-Z*.012 for u in us]
            pipe('Gold' if belair else 'Nickel' if bird else 'Chrome',path,.0065 if custom else .0054 if model=='delivery' else .0037,6)
        if custom:
            for s in [-1,1]:
                p=curve(.833*s,.033)-Z*.021
                box("Chrome",p,(.206,.084,.048),.014,radius=.019,steps=5)
                q=p-Z*.025
                box("Lens",q,(.179,.056,.013),.006,radius=.012)
                for j in range(-8,9):
                    line("Lens",q+V((j*.01,-.026,-.007)),q+V((j*.01,.026,-.007)),.0012,5)
                pipe("Chrome",[curve(s,v)-Z*.014 for v in vs],.019,8)
            # The upper bright bar drops to a point beneath the hood.
            pipe("Chrome",[curve(u,1)-Z*.012+Y*.013 for u in us],.0087,7)
            p=curve(0,1)-Z*.028
            for s in [-1,1]:
                line("Polish",p-Y*.019,p+X*s*.066+Y*.027,.0073,6)
        if belair:
            path=[curve(u,.028)-Z*.047 for u in us]
            pipe("Chrome",path,.02,11)
            pipe("Polish",[p-Z*.017+Y*.011 for p in path],.0041,7)
            p=curve(0,.028)-Z*.066
            ball("Chrome",p,(.185,.044,.025),26,11)
            fifties_bowtie(p-Z*.026,1.264)
            for s in (-1,1):
                p=curve(.68*s,.028)-Z*.061
                lathe("Chrome",p,-Z,[(-.046,.026),(-.015,.042),(.011,.052),
                                      (.031,.055),(.039,.049)],26)
                ball("Lens",p-Z*.039,(.042,.042,.013),24,10)
                torus("Polish",p-Z*.04,Z,.045,.0038,24,6)

def fifties_nose(z0,h):
    with group('Nose'):
        apron,hood=fifties_header()
        for s in [-1,1]:
            fifties_wing(s,apron,hood)
        fifties_grille()
        fifties_bumper(-1)

def fifties_trunk():
    """Continue the common deck fold down to the individual latch line."""
    limit=Rr-.144
    delivery=model=='delivery'
    old=model in ('merc','old88')
    width,y0={
        'merc':(.632,.504),'old88':(.621,.563),'delivery':(.589,.541),
        'belair':(.656,.466),'tbird':(.548,.632),'custom':(.629,.59),
        'buick':(.514,.639)
    }[model]
    def fold(u,t):
        p=V((u*(crown(limit)-.003),top(limit)+.024*(1-u*u)-.035*(1-u**8),limit))
        if old:p=fifties_deck(u,limit,1)
        return p-Y*(.085*(1-cos(pi*t*.5)))+Z*(.097*sin(pi*t*.5)*(1-.28*abs(u)**4))
    def lid(u,t):
        a=abs(u)
        y=y0+(.046 if old else .004 if delivery else .023)*a**9
        z=Rr-.059-(.024 if model!='buick' else .008)*a**3
        if delivery:
            # One top-hinged hatch. Its forward edge is the lower glass frame.
            p=delivery_header(DELIVERY_HATCH*u)
            z=Rr-.086-.036*a**4
            return V((lerp(p.x,u*width,smooth((t-.31)/.69)),lerp(p.y,y,t**1.417),lerp(p.z,z,1-(1-t)**2.305)))
        p=fold(u,1)
        q=V((width*u,y,z))
        v=t**.67 if model in JET else t**2.333
        p.x=lerp(p.x,q.x,v)
        p.y=lerp(p.y,q.y,t)
        p.z=lerp(p.z,q.z,t)+.016*sin(t*pi)
        return p
    us=rng(-1,1,36)
    ts=rng(0,1,24)
    with group('Trunk'):
        grid('Paint',[[lid(u,t) for u in us] for t in ts],Z)
        grid('Black',[[lid(u,t)-Z*.019-Y*.007 for u in us[::2]] for t in ts[::2]],-Z)
        edge=([lid(-1,t) for t in ts[:-1]]+[lid(u,1) for u in us[:-1]]+
              [lid(1,t) for t in ts[::-1]])
        grid("Paint",[[p,p-Z*.023-Y*.003] for p in edge],-Y)
        pipe("Shadow",edge,.0038,7)
        if model=='merc':
            p=lid(0,.631)
            ball("Chrome",p+Z*.026,(.186,.028,.055),28,11)
            ball("Chrome",p+Y*.043+Z*.012,(.045,.042,.043),22,10)
            cyl("Nickel",p+Y*.046+Z*.051,Z,.03,.011,20,.003)
            cyl("Red",p+Y*.046+Z*.058,Z,.022,.006,20,.002)
            line("Seal",p+Y*.039+Z*.063,p+Y*.052+Z*.063,.0025,5)
            box("Lens",p-Y*.025+Z*.059,(.111,.014,.017),.006)
        elif model=='old88':
            # The rocket badge sits to the driver's side of the globe.
            p=lid(0,.418)+Z*.005
            fifties_badge(p,1)
            fifties_stamp("OLDSMOBILE",lambda x:lid(x/.644,.083),1,.021,.041)
            a=lid(-.632,.381)+Z*.009
            # The shaft reappears on the other side of the raised digits.
            for i in [-1,1]:
                q=a+X*(i*.014)
                box("Black",q-Z*.003,(.026,.058,.019),.009,radius=.011,steps=5)
                for j in [-1,1]:
                    torus("Chrome",q+Y*(j*.014)+Z*.008,Z,.012,.0033,16,6)
            for s in (-1,1):
                q=a+V((s*.019,s*.012,.001))
                b=a+V((s*.074,s*.048,-.002))
                line("Polish",q,b,.0044,7)
                line("Chrome",b,b-Z*.012,.0045,7)
                if s<0:
                    for j in [-1,1]:
                        line("Polish",b+Y*(.008*j),q-X*.018,.0028,6)
                else:
                    line("Chrome",b,b+V((.019,.011,-.001)),.0034,7)
            p=lid(0,.766)
            ball("Chrome",p+Z*.005,(.015,.021,.015),18,9)
            line("Black",p+Z*.02-Y*.007,p+Z*.02+Y*.006,.0018,5)
        elif model=='belair':
            for s in [-1,1]:
                path=[lid(s*t*.372,.318-.215*t)+Z*.008 for t in rng(0,1,18)]
                grid("Gold",[[p+Y*.008,p+Z*.004,p-Y*.008] for p in path],Z)
                pipe("Gold",path,.0076,7)
            p=lid(0,.474)
            cyl("Chrome",p+Z*.009,Z,.017,.021,18,.006)
            line("Seal",p+Z*.022-Y*.008,p+Z*.022+Y*.008,.0021,5)
            q=lid(0,.754)+Z*.029
            box("Black",q-Z*.017,(.244,.142,.032),.009,radius=.018)
            license_panel(q,1)
        elif delivery:
            # The key and T-handle sit above the enamel bowtie. The V and
            # the handle travel with the entire hatch, including its glass.
            a=lid(0,.218)
            lathe("Chrome",a,Z,[(-.015,.021),(.009,.026),(.018,.021),(.037,.009)],22)
            ball("Chrome",a+Z*.034+Y*.009,(.060,.009,.012),24,8)
            cyl("Polish",a+Z*.043+Y*.008,Z,.011,.007,16,.002)
            line("Black",a+Z*.048+Y*.002,a+Z*.048+Y*.014,.0017,5)
            p=lid(0,.383)+Z*.029
            box("Chrome",p-Z*.018,(.105,.021,.044),.006,radius=.008)
            cyl("Chrome",p+Z*.007,Z,.007,.014,12)
            icon(p,1,.865)
            node("ChevyRear",lid(0,.298)+Z*.024,'Trunk')
            for s in (-1,1):
                path=[lid(s*t*.322,.537-.113*t)+Z*.013 for t in rng(0,1,16)]
                grid("Chrome",[[q+Y*.009,q+Z*.007,q-Y*.011,q-Z*.013] for q in path],Z,loop=True)
                for t in (0,-1):plate("Chrome",[path[t]+Y*.009,path[t]+Z*.007,path[t]-Y*.011,path[t]-Z*.013],X*s)
            for u in [-.74,.74]:
                pipe("Paint",[lid(u,t)-Z*.026-Y*.008 for t in ts],.012,7)
        elif model=='buick':
            p=lid(0,.954)
            cyl("Nickel",p+Z*.015,Z,.014,.036,16,.003)
            line("Black",p+Z*.034-Y*.006,p+Z*.034+Y*.006,.0016,5)
        else:
            p=lid(0,.55)+Z*(.006 if model=='custom' else .009)
            fifties_badge(p,1)
            a=lid(0,.219 if model=='tbird' else .803)
            cyl("Chrome",a+Z*.009,Z,.014,.026,16,.005)
            line("Black",a+Z*.024-Y*.007,a+Z*.024+Y*.006,.0019,5)
    if not delivery:historic_well(lid,fold)
    def lower(u,v):
        p=lid(u,1)+V((u*.006,-.006,-.001))
        q=V((p.x,.423 if model=='tbird' else .311,Rr-.109-.009*u*u))
        return q.lerp(p,v)+Z*.009*sin(pi*v)
    grid("Paint",[[lower(u,t) for u in us] for t in rng(0,1,9)],Z)
    pipe("Seal",[lower(u,.997)-Z*.007 for u in us],.0074,7)
    for s in [-1,1]:
        pipe("Seal",[lid(s,t)-Z*.009 for t in ts],.008,7)
        if delivery:
            # A finished return into the cargo bay with an exposed sill.
            road=[lid(s,t)+X*s*.007 for t in ts]
            def jamb(p):
                return V((s*.575,p.y-.022,min(p.z-.097,Rr-.214)))
            grid("Cabin",[[p-Z*.033+X*s*.006,jamb(p)] for p in road],-X*s)
            grid("Paint",[[p,p-Z*.035+X*s*.006] for p in road],-X*s)
            # Carry the side panel forward inside the body and follow the
            # forward sweep of the upper edge of the hatch.
            def lining(p,t):
                q=jamb(p)
                z=lerp(q.z-.026,DB+.043,t)
                return V((s*.753,max(q.y,cargo_cap(z)-.003),z))
            grid("Cabin",[[lining(p,t) for t in rng(0,1,60)] for p in road],-X*s)
            grid("Cabin",[[jamb(p),lining(p,0)] for p in road],-X*s)
            base=road[-1]
            grid("Cabin",[[p,p-Y*.063] for p in (base-Z*.036,jamb(base),lining(base,0))],-X*s)
            grid("Seal",[[p,p-Z*.079-Y*.009] for p in [base-X*s*d for d in [0,.054]]],Y)
    if delivery:
        box("Weave",(0,.538,Rr-.214),(1.213,.071,.116),.01)
        box("Nickel",(0,.575,Rr-.191),(1.151,.016,.058),.005)
        for i in range(-5,6):
            screw("Alloy",(i*.107,.583,Rr-.191),Y,.005,.005)
    def joint(s,t):
        split=.412 if delivery else .297
        if t<split:return lower(s,t/split)
        if delivery:return lid(s,(1-t)/(1-split))+X*s*.007
        if t<.84:return lid(s,(.84-t)/(.84-split))+X*s*.006
        return fold(s,(1-t)/.16)+X*s*.006
    if not delivery:
        # Continue the boot lining over the deck roll and down the latch
        # return. The sill and jambs stay in the body as the lid rises.
        for s in [-1,1]:
            road=[joint(s,t) for t in sorted(rng(.297,1,26)+[.84])]
            def lining(p):
                return V((s*crown(limit)*.976,min(top(limit)-.057,p.y-.021),limit))
            def flange(p):
                roll=smooth((p.z-limit)/.063)
                return p-Z*(.028*roll)+X*s*.002-Y*lerp(.058,.012,roll)
            grid("Paint",[[p,flange(p)] for p in road],-X*s)
            grid("Cabin",[[flange(p),lining(p)] for p in road],-X*s)
            grid("Cabin",[[p,V((p.x,.445,p.z))] for p in (flange(road[0]),lining(road[0]))],-X*s)
            pipe("Seal",[p-Z*.013-X*s*.003 for p in road],.0061,7)
        grid("Cabin",[[lower(u,1)-Z*.011-Y*.013,V((u*crown(limit)*.976,.449,limit))] for u in us],Y)
    return lid,joint

def fifties_quarter(s,end,joint):
    # Join the exact waist and flank to the closing surface of the lid.
    def shoulder(u):
        p=joint(s,1)
        if model=='delivery':
            if u<.491:
                q=corner(s,end,1)
                return p.lerp(q,u/.491)
            return corner(s,end,(1-u)/.509)
        q=corner(s,end,1-u)
        return q+(p-corner(s,end,1))*(1-u)
    def base(t,u):
        p=joint(s,t)
        q=sidepos(s,end,lerp(rocker(end),top(end),t))
        x=lerp(p.x,q.x,sin(pi*u*.5))
        y=lerp(p.y,q.y,u)
        z=lerp(p.z,q.z,1-cos(pi*u*.5))
        return V((x,y,z))
    def quarter(t,u):
        return base(t,u)+(shoulder(u)-base(1,u))*smooth((t-.778)/.222)
    us=rng(0,1,24)
    ts=sorted(set(rng(0,1,29)+[.297,.412,.84]))
    if model!='buick':
        grid("Paint",[[quarter(t,u) for u in us] for t in ts],Z+X*s)
    if model=='delivery':
        p=joint(s,1)
        grid("Paint",[[p.lerp(corner(s,end,1),t),corner(s,lerp(p.z,end,t),1)] for t in ts],Y)
        grid("Paint",[[delivery_header(s*u),corner(s,delivery_header(s*u).z,1)] for u in rng(DELIVERY_JAMB,1,12)],Y)
    return quarter

def early_tail_lights(s,end,quarter):
    if model=='merc':
        # The lens wraps around the corner and ends in a round inboard jewel.
        def normal(u):
            a=.5*pi*clamp(.155+1.11*u)
            return X*s*sin(a)+Z*cos(a)
        def ribbon(u,v):
            h=.030-.004*u-.007*u**7
            y=.621+.013*u+h*v
            k=.155+1.11*u
            if k>1:
                q=sidepos(s,end-.116*(k-1),y)
            else:
                # Work back to the perimeter of the radiused fender.
                lo,hi=0,1
                for _ in range(12):
                    t=(lo+hi)*.5
                    if quarter(t,k).y>y:hi=t
                    else:lo=t
                q=quarter(t,k)
            return q+normal(u)*(.029-.009*v*v)
        us=rng(0,1,24)
        vs=rng(-1,1,12)
        rows=[[ribbon(u,v) for v in vs] for u in us]
        for i in [0,-1]:
            grid("Chrome",[[row[i],row[i]-normal(u)*.029] for row,u in zip(rows,us)],Y if i else -Y)
        grid("Chrome",[[p,p-X*s*.029] for p in rows[-1]],-Z)
        grid("Brake",rows,Z+X*s)
        for v in [-1,1]:
            pipe("Chrome",[ribbon(u,v)+Y*(v*.0053)+normal(u)*.003 for u in us],.0059,7)
        for v in [-.48,0,.48]:
            pipe("Ruby",[ribbon(u,v)+normal(u)*.001 for u in us],.0021,6)
        p=ribbon(0,0)
        cyl("Chrome",p,Z,.039,.035,24,.006)
        cyl("Brake",p+Z*.019,Z,.028,.009,22,.003)
        ball("Ruby",p+Z*.024,(.023,.023,.008),18,8)
        vintage_light(s,ribbon(.378,0)+Z*.009)
        if s<0:
            # The fuel door lies across the descending left shoulder.
            def door(v,u):
                z=end-.108+v
                k=(.087-u)/.183
                if k<.509:
                    p=corner(s,z,.91*(1-k/.509))
                else:
                    p=sidepos(s,z,top(z)-.088*(k-.509)/.491)
                return p+V((s*.001,.001,0))
            path=[]
            border=rect(.189,.183,.054,9)
            for i,(v,u) in enumerate(border):
                a,b=border[(i+1)%len(border)]
                path.extend(door(lerp(v,a,t),lerp(u,b,t)) for t in [0,.25,.5,.75])
            pipe("Shadow",path,.0034,6,True)
    else:
        # Seat the complete lamp casting against the curved quarter. The
        # upper end leans toward the fluted cap on the fender ridge.
        c=V((s*.763,.669,Rr-.066))
        def lens(a,b):
            x=a*(.029+.006*sin(pi*b)-.001*b)-.008*b**2
            y=lerp(-.077+.004*a*a,.077-.012*a*a,b)
            z=.022+.013*(1-a*a)-.039*b**2
            return c+V((s*x,y,z))
        us=rng(-1,1,14)
        vs=rng(0,1,16)
        path=([lens(u,0) for u in us[:-1]]+[lens(1,t) for t in vs[:-1]]+
              [lens(u,1) for u in us[:0:-1]]+[lens(-1,t) for t in vs[:0:-1]])
        rim1=[c+(p-c)*V((1.32,1.077,.782))-Z*.008 for p in path]
        rim2=[p-Z*.073-X*s*.013 for p in rim1]
        grid("Chrome",[path,rim1,rim2],Z,loop=True)
        pipe("Polish",rim1,.0036,7,True)
        grid("Brake",[[lens(u,v) for u in us] for v in vs],Z)
        for u in [-1,1]:
            pipe("Chrome",[lens(u,v) for v in vs],.0061,7)
        for v in [0,1]:pipe("Chrome",[lens(u,v) for u in us],.005,7)
        for u in rng(-.82,.82,9):
            pipe("Ruby",[lens(u,v)+Z*.001 for v in vs],.0018,6)
        p=lens(0,0)-Y*.048-Z*.006
        lathe("Chrome",p,Z,[(-.083,.023),(-.036,.044),(-.014,.043),
                             (.002,.037),(.007,.026),(.005,.022)],24)
        torus("Polish",p+Z*.008,Z,.022,.0024,24,6)
        ball("Ruby",p+Z*.006,(.019,.019,.007),18,9)
        for j in [-1,1]:
            screw("Polish",p+X*.029*j+Z*.004,Z,.0036,.005)
        vintage_light(s,lens(0,.486)+Z*.006)
        # The ribbed cap runs into a long, tapering spear on top of the
        # fender. It meets the shoulder even where the deck turns down.
        a=V((s*.754,.785,Rr-.112))
        box("Chrome",a,(.075,.084,.085),.021,radius=.026,steps=6)
        for y in rng(-.025,.025,6):
            depth=.042-.0028*(y/.025)**4
            path=[a+V((x,y,depth-.023*(abs(x)/.037)**3.6)) for x in rng(-.037,.037,14)]
            pipe("Nickel",path,.003,6)
        def rail(t):
            z=lerp(end-.983,end,t)
            p=corner(s,z,lerp(.527,.233,t))
            return p.lerp(a+Y*.033,smooth((t-.931)/.069))
        rows=[]
        for t in rng(0,1,46):
            p=rail(t)
            r=.002+.006*t+.009*t**5
            rows.append([p+V((r*cos(g),r*sin(g),0)) for g in rng(0,tau,10)[:-1]])
        grid("Chrome",rows,loop=True)
        plate("Polish",rows[0],-Z)
        plate("Polish",rows[-1],Z)

def flying_fin(s,end):
    # Front datum lies on the quarter. A returning fold gives the blade a
    # visible thickness, including the outward lean of the Buick's batwing.
    lean,reach,start={
        "belair":(.056,.097,.541),"buick":(.137,.114,.915),
        "custom":(.059,.111,.426),"tbird":(.103,.104,.487)
    }[model]
    def station(t):
        return lerp(Zr-start,end,t)
    def blade(t):
        p=corner(s,station(t),.107)
        lift=(.018 if model=='tbird' else .004)*smooth(t)
        if model=='buick':
            origin=corner(s,station(0),.107)
            x=lerp(abs(origin.x),1.038,t**1.5)
            return V((s*x,p.y+buick_fall(p.z)+.015*smooth(t),p.z+reach*t**8))
        return p+V((s*lean*smooth(t),lift,reach*t**8))
    ts=rng(0,1,49)
    for u,d in [(.0,1),(.734,-1)]:
        def face(t,v):
            z=station(t)
            target=lerp(u,1,smooth((t-.716)/.284)) if d<0 and model=='buick' else u
            p=corner(s,z,lerp(.107,target,v))
            lift=blade(t)-corner(s,z,.107)
            return p+lift*(1-v)+V((s*d*.007,.005,.005))*t*sin(pi*v)
        grid('Paint',[[face(t,v) for v in rng(0,1,9)] for t in ts],Y+X*s*d)
    if model not in ('tbird','custom'):
        pipe("Chrome",[blade(t) for t in ts],.009 if model=='belair' else .012,8)
    else:
        pipe("Paint",[blade(t) for t in ts],.0061,7)
    return blade(1)

def jet_lamp(s,end,lid,quarter,tip):
    buick=model=='buick'
    bird=model=='tbird'
    x,y,r={
        'tbird':(.759,.626,.114),
        'custom':(.811,.687,.123),
        'buick':(.878,.625,.099)
    }[model]
    p=V((s*x,y,Rr-.058))
    # Roll the rear pod out of the side panel. The bezel seats in the last lip.
    if buick:
        # The fairing widens gradually into the trailing shoulder panel.
        rows=[]
        for d,w,x in [(-.312,1.41,-.059),(-.221,1.37,-.031),(-.124,1.29,-.009),(-.062,1.196,.0),(-.026,1.124,.0),(-.008,1.092,.0)]:
            rows.append([p+V((r*w*cos(a)+s*x,r*w*sin(a),d)) for a in rng(0,tau,41)[:-1]])
        grid("Paint",rows,loop=True)
    else:
        # Blend the outer half of the pod into the long flank, shortening
        # the inboard half to leave the latch and trunk return free.
        rows=[]
        for d,w,tuck,reach in [(-.159,1.247,.075,.221),(-.126,1.279,.033,.112),
                      (-.093,1.282,.015,.042),(-.062,1.235,.005,.011),
                      (-.033,1.172,0,0),(-.009,1.11,0,0)]:
            def wrap(a):
                k=max(0,s*cos(a))
                return p+V((r*w*cos(a)-s*tuck*k*k,r*w*sin(a),d-reach*k*k))
            rows.append([wrap(a) for a in rng(0,tau,44)[:-1]])
        grid("Paint",rows,loop=True)
    lathe("Chrome",p,Z,[(-.053,r*1.081),(-.006,r*1.089),(.011,r*1.067),(.018,r*.981),(.014,r*.946)],44)
    torus("Shadow",p+Z*.014,Z,r*.929,.0051,36,7)
    if buick:
        lathe("Brake",p,Z,[(.006,r*.943),(.025,r*.906),(.033,r*.784),(.035,r*.642),
                            (.049,r*.575),(.064,r*.436),(.074,r*.261),(.078,r*.061)],44)
        torus("Ruby",p+Z*.026,Z,r*.892,.0019,40,7)
        torus("Ruby",p+Z*.036,Z,r*.641,.003,40,7)
        vintage_light(s,p+Z*.08)
    else:
        # A clear reversing light is set into the center of each red annulus.
        lathe("Brake",p,Z,[(.013,r*.935),(.024,r*.89),(.025,r*.816),(.029,r*.735),(.042,r*.672),(.052,r*.439)],44)
        for f in [.498,.577,.648,.764]:
            torus("Ruby",p+Z*(.086-.071*f),Z,r*f,.0025,40,6)
        torus('Chrome',p+Z*.029,Z,r*.799,.0048,42,6)
        for a in rng(0,tau,8)[:-1]:
            screw("Polish",p+V((r*.823*cos(a),r*.823*sin(a),.031)),Z,.004,.006)
        lathe("Chrome",p,Z,[(.043,r*.441),(.057,r*.427),(.061,r*.364)],32)
        lathe("Lens",p,Z,[(.057,r*.357),(.068,r*.327),(.076,r*.207),(.079,r*.057)],28)
        for j in [-.212,-.107,0,.107,.212]:
            line("Lens",p+V((j*r,-.026,.073)),p+V((j*r,.026,.073)),.0015,5)
        vintage_light(s,p+Z*.081)
    if buick:
        # The full-width crease tips up to meet the overhanging wing.
        # Fit the painted surfaces to both sides of the trunk opening.
        us=rng(0,1,32)
        def lip(u):
            p=quarter(.297,0).lerp(tip,u)
            return p+V((0,-.039,.011))*sin(pi*u)
        def lower(u,t):
            return quarter((.29699+.526*u)*t,u)
        def under(u,t):
            p=lower(u,1).lerp(lip(u),t)
            return p-Z*(.029*sin(pi*t)*u)
        grid("Paint",[[lower(u,t) for u in us] for t in rng(0,1,19)],Z+X*s)
        grid("Paint",[[under(u,t) for u in us] for t in rng(0,1,9)],Z-Y)
        def topedge(u):
            lift=tip-corner(s,end,.107)
            p=corner(s,end,lerp(1,.107,u))+lift*u+V((-s*.007,.005,.005))*sin(pi*u)
            return p+(quarter(1,0)-corner(s,end,1))*(1-u)
        def over(u,t):
            p=quarter(lerp(.297,1,t),0).lerp(tip,u)
            p+=(lip(u)-quarter(.297,0).lerp(tip,u))*(1-t)
            p+=(topedge(u)-quarter(1,0).lerp(tip,u))*t
            return p
        ts=sorted(rng(0,1,24)+[(.84-.297)/.703])
        grid("Paint",[[over(u,t) for u in us] for t in ts],Z+Y)
        def outside(t):
            p=corner(s,end,.107*t)+(tip-corner(s,end,.107))*t
            return p+V((s*.007,.005,.005))*sin(pi*t)
        def cheek(t,v):
            p=under(1,t).lerp(outside(t),v)
            q=quarter(lerp(.82299,1,v),1)
            return p+(q-under(1,0).lerp(outside(0),v))*(1-t)
        grid("Paint",[[cheek(t,v) for v in rng(0,1,5)] for t in rng(0,1,9)],X*s+Z)
        edge=[lip(u)+Z*.012 for u in rng(.009,1,32)]
        def crease(path,depth):
            grid("Chrome",[[q-Z*depth-Y*.022,q-Y*.023,q+Z*.009,q+Y*.023,q-Z*.018+Y*.022]
                           for q in path],Z)
        crease(edge,.018)
        pipe("Polish",[q-Y*.018+Z*.006 for q in edge],.0062,7)
        with group("Trunk"):
            path=[lid(s*u,1)+Z*.012 for u in rng(0,.993,26)]
            # The lower lip of the moving strip clears the fixed valance.
            crease(path,.005)
        q=V((s*.663,.259,Rr-.134))
        cyl("Chrome",q,Z,.044,.061,24,.009)
        cyl("Lens",q+Z*.032,Z,.036,.009,22,.003)
        for x in rng(-.03,.03,7):
            y=sqrt(.034**2-x*x)
            line("Polish",q+V((x,-y,.036)),q+V((x,y,.036)),.0011,5)
    else:
        # Join the rounded lens bucket to the full inner face of the fin.
        # Both edges meet the shoulder, including the outboard overhang.
        lift=tip-corner(s,end,.107)
        def lip(t):
            return p+V((s*r*1.157*cos(pi*t),r*1.154*sin(pi*t),-.038))
        def ridge(t):
            q=corner(s,end,lerp(.107,.734,t))
            return q+lift*(1-t)+V((-s*.007,.005,.005))*sin(pi*t)
        def press(t,v):
            q=lip(t).lerp(ridge(t),v)
            flare=.011*(1-t)+(.032*t*t if bird else 0)
            return q+V((s*flare,-.007,.006))*sin(pi*v)
        ts=rng(0,1,30)
        grid('Paint',[[press(t,v) for t in ts] for v in rng(0,1,14)],Z)
        def cheek(t,v):
            if t<.6:
                edge=quarter(lerp(.551,1,t/.6),1)
            else:
                u=(t-.6)/.4
                edge=corner(s,end,.107*u)+lift*u+V((s*.007,.005,.005))*sin(pi*u)
            return edge.lerp(press(0,t),v)+X*(s*.006*sin(pi*v)*(1-t))
        grid('Paint',[[cheek(t,v) for t in ts] for v in rng(0,1,7)],X*s)
        if not bird:
            pipe("Polish",[lip(t)-Z*.021 for t in ts],.0048,6)

def bel_air_tail(s,tip):
    # The two fin castings slope outwards from the lamp bucket. Both turn
    # into the quarter stamping, with a fine break between their edges.
    p=V((s*.817,.547,Rr-.066))
    def tower(u,t):
        a=V((s*(.796+.047*u),.654-.005*u,Rr-.059-.016*u))
        b=tip+V((s*.023*u,-.01-.006*u*u,.002))
        return a.lerp(b,t)+Z*(.016*(1-u*u)+.003*sin(pi*t))
    us=rng(-1,1,22)
    ts=rng(0,1,28)
    for start,stop in ((0,.512),(.52,1)):
        grid("SpunFin",[[tower(u,lerp(start,stop,t)) for u in us] for t in ts],Z)
    pipe("Seal",[tower(u,.516) for u in us],.0037,7)
    for u in (-1,1):
        path=[tower(u,t) for t in ts]
        pipe("Chrome",path,.0048,7)
        def fold(t):
            a=tower(u,t)
            b=a-Z*(.089+.031*t)+X*s*(.009-.033*t-.011*u)
            return [a,a.lerp(b,.16)+X*s*u*.005,b]
        grid("Chrome" if u<0 else "SpunFin",[fold(t) for t in ts],X*s*u)
    grid("Chrome",[[tower(u,1),tip+X*s*u*.018-Z*.059] for u in us],Y)
    pipe("Polish",[tower(-.121,t)+Z*.001 for t in ts],.0034,6)
    # Arched, curved glass. The narrow black lip rolls down toward the
    # bumper and stays separate from the oval reversing lamp below it.
    def lens(u,v):
        up=.061*sqrt(max(0,1-u*u))
        low=-.035-.014*u*u
        return p+V((s*.066*u,lerp(low,up,v),.029-.025*u*u-.011*(2*v-1)**2))
    border=([lens(u,0) for u in us[:-1]]+[lens(1,v) for v in ts[:-1]]+
            [lens(u,1) for u in us[:0:-1]]+[lens(-1,v) for v in ts[:0:-1]])
    body=[p+(q-p)*1.175-Z*.026+Y*.006 for q in border]
    grid("Chrome",[border,body,[q-Z*.088+Y*.012 for q in body]],Z,loop=True)
    def hood(u,t):
        q=lens(u,1)+Y*.007-Z*.014
        return q.lerp(tower(u,0),t)+Z*(.009*sin(pi*t))
    grid("Chrome",[[hood(u,t) for u in us] for t in ts],Z)
    for k in (-1,1):
        grid("Chrome",[[hood(k,t),hood(k,t)-Z*.095-X*s*.018] for t in ts],X*s*k)
    pipe("Nickel",[tower(u,.012) for u in us],.0042,7)
    grid("Brake",[[lens(u,v) for u in us] for v in ts],Z)
    pipe("Polish",border,.0041,7,True)
    grid("Shadow",[[lens(u,0)-Y*.003,lens(u,0)-Y*.018-Z*.001,lens(u,0)-Y*.027-Z*.026]
                   for u in us],Z)
    pipe("Chrome",[lens(u,0)-Y*.018 for u in us],.0037,6)
    for u in rng(-.829,.829,20):
        pipe("Ruby",[lens(u,t) for t in ts[::2]],.00065,5)
    cyl("Chrome",p+Y*.013+Z*.029,Z,.013,.009,18,.002)
    cyl("Black",p+Y*.013+Z*.034,Z,.008,.005,18,.001)
    for u,v in [(-.784,.133),(0,.893),(.784,.133)]:
        screw("Nickel",lens(u,v),Z,.003,.005)
    vintage_light(s,p+Z*.034)
    # The die-cast bumper cap has a full, rounded lower return and a
    # shallower upper shelf. The reverse light sits in a pressed oval.
    q=V((s*.839,.384,Rr-.025))
    def oval(dz,a,b,dy):
        return [q+V((a*cos(t),b*sin(t)+dy,dz)) for t in angles]
    angles=rng(0,tau,32)[:-1]
    sections=[(-.209,.086,.085,-.006),(-.158,.105,.105,-.013),
              (-.098,.116,.114,-.011),(-.052,.113,.124,-.014),
              (-.027,.106,.123,-.015),(-.012,.099,.094,-.009),
              (.003,.093,.068,-.002),(.016,.086,.052,0),(.022,.079,.047,0)]
    rows=[oval(*shape) for shape in sections]
    grid("Chrome",rows,loop=True)
    plate("Chrome",rows[0],-Z)
    plate("Nickel",rows[-1],Z)
    pipe("Polish",rows[-1],.004,7,True)
    face=oval(.025,.066,.034,0)
    plate("Lens",face,Z)
    pipe("Chrome",face,.0035,7,True)
    for a,b in [(.05,.025),(.033,.015)]:
        pipe("Lens",oval(.026,a,b,0),.0018,6,True)
    screw("Nickel",q+Z*.025,Z,.0045,.006)

def delivery_lamp(s):
    # A single die-cast housing holds the brake lens, clear reversing
    # lamp and reflector. The gasket follows the raised rear quarter.
    c=V((s*.818,.823,Rr-.108))
    def shape(u,t):
        w=.074+.004*(1-t)-.05*t**10-.009*(1-t)**12
        h=-.165+.33*t+.018*u*u*(1-2*t)
        d=.031*t-.004*(1-t)**2-.016*u*u
        return c+V((s*u*w,h,d))
    us=rng(-1,1,20)
    ts=rng(0,1,32)
    path=([shape(u,0) for u in us[:-1]]+[shape(1,t) for t in ts[:-1]]+
          [shape(u,1) for u in us[:0:-1]]+[shape(-1,t) for t in ts[:0:-1]])
    grid("Chrome",[[shape(u,t) for u in us] for t in ts],Z)
    rear=[p-Z*.013+X*s*(p.x*s-.818)*.061 for p in path]
    inner=[p-Z*(.065+.083*((p.y-c.y+.166)/.33)**2)-X*s*.019 for p in rear]
    grid("Chrome",[path,rear,inner],Z,loop=True)
    pipe("Seal",rear,.007,8,True)
    pipe("Polish",path,.0057,8,True)
    def panel(u,t):
        return shape(u*.84,.231+.718*t)+Z*.001
    grid("Shadow",[[panel(u,t) for u in us] for t in ts],Z)
    for k in (-1,1):
        pipe("Chrome",[panel(k,t)+Z*.001 for t in ts],.003,6)
        for t in rng(.02,.98,25):
            lens=abs(t-.562)<.234
            a=.895 if lens else .478 if t<.562 else .091
            pipe("Polish",[panel(k*u,t)+Z*.002 for u in rng(a,1,4)],.0019,6)
        for t in (.128,.282,.642):
            screw("Chrome",shape(k*.94,t),Z,.0044,.007)
    pipe("Chrome",[shape(0,t)+Z*.003 for t in rng(.835,.979,8)],.0048,6)
    p=shape(0,.656)
    lathe("Nickel",p,Z,[(-.023,.05),(-.009,.057),(.009,.056),(.013,.049)],32)
    torus("Chrome",p+Z*.011,Z,.05,.0031,32,6)
    lathe("Brake",p,Z,[(.009,.047),(.021,.046),(.037,.038),(.047,.024),(.051,.006)],36)
    for a,d in [(.022,.047),(.031,.043),(.04,.034)]:
        torus("Ruby",p+Z*d,Z,a,.0015,30,5)
    # Fluted clear glass and the smaller, flush red reflector below it.
    q=shape(0,.36)
    box("Iron",q,(.076,.065,.026),.008,radius=.015,steps=5)
    rim("Polish",q+Z*.013,Z,.074,.063,.014,.0032,5)
    box("Lens",q+Z*.012,(.066,.054,.014),.005,radius=.01,steps=4)
    for i in range(-4,5):
        line("Lens",q+V((.006*i,-.02,.019)),q+V((.006*i,.02,.019)),.0011,6)
    q=shape(0,.148)
    cyl("Chrome",q+Z*.006,Z,.031,.023,24,.004)
    cyl("Ruby",q+Z*.018,Z,.022,.007,22,.003)
    torus("Polish",q+Z*.019,Z,.025,.0024,26,6)
    vintage_light(s,p+Z*.051)

def fifties_tail():
    end=Rr-.127
    fifties_bumper(1)
    lid,joint=fifties_trunk()
    for s in [-1,1]:
        quarter=fifties_quarter(s,end,joint)
        if model in ('merc','old88'):
            early_tail_lights(s,end,quarter)
        elif model=='delivery':
            delivery_lamp(s)
        else:
            tip=flying_fin(s,end)
            if model=='belair':bel_air_tail(s,tip)
            else:jet_lamp(s,end,lid,quarter,tip)

def fifties_skirt(s):
    # The body already encloses the wheel. Trace the removable skirt on that
    # surface and terminate each end beside the lip of the actual opening.
    a,b=arch_limits(Zr)
    bird=model=='tbird'
    merc=model=='merc'
    width=(b-a)*.5+.039
    y=.639 if bird else .598 if merc else .619
    pts=[]
    for theta in rng(0,pi,64):
        u=-cos(theta)
        z=Zr+width*u
        cap=y-(.009 if bird else .017)*u*u
        h=lerp(rocker(z)+.033,cap,max(0,1-u**6)**.326)
        pts.append(sidepos(s,z,max(h,arc(z)+.015),.003))
    pipe('Seal',pts,.0037,6)
    if bird:
        strip=[sidepos(s,z,arc(z)+.016,.009) for z in rolled_z(a,b)]
        pipe('Chrome',strip,.009,7)
        pipe('Polish',[p+X*s*.004+Y*.007 for p in strip],.0025,5)

def ford_custom_trim(s,zend):
    # The gold insert is narrow over the front wheel, widens across the door
    # and kicks up behind it. Keep both bright edges on the same panel.
    z0=hf+.094
    point=DB+.263
    def band(z):
        if z<point:
            k=clamp((z-Zf-.019)/(point-Zf-.019))
            lower=.801-.192*k**2.135
            upper=.842-.147*k**1.99
            upper=lerp(lower,upper,smooth((z-z0)/.132))
        else:
            k=clamp((z-point)/.306)
            f=1-(1-k)**3
            lower=lerp(.609,.775,f)-.019*clamp((z-point-.306)/(zend-point-.306))
            upper=lower+lerp(.086,.018,f)
        return lower,upper
    for lo,hi,name in [(z0,DA-.004,'Fenders'),(DA+.004,DB-.004,"DoorLeft" if s<0 else "DoorRight"),(DB+.004,zend-.007,'Fenders')]:
        zs=sorted(set(rng(lo,hi,83)+([point] if lo<point<hi else [])))
        with group(name):
            rows=[]
            for z in zs:
                low,high=band(z)
                rows.append([sidepos(s,z,lerp(low,high,t),.003+.004*sin(t*pi)) for t in [0,.18,.56,.87,1]])
            grid('Anodized',rows,X*s)
            for j in [0,-1]:
                pipe("Chrome",[p[j]+X*s*.004 for p in rows],.0081,7)
            for j in [0,-1]:
                if rows[j][0].z>z0:pipe("Polish",rows[j],.0034,6)

def bel_air_trim(s,zend):
    # Separate the front hash marks, the long spear and the fluted rear insert.
    # The slight upsweep at the front of the insert begins behind the door.
    z0=hf+.061
    z1=DB+.211
    z2=zend-.028
    def lower(z):
        a=clamp((z-z0)/(z2-z0))
        return .813-.036*a-.199*smooth((z-z1)/(z2-z1+.173))
    def upper(z):
        a=clamp((z-z1)/.235)
        return lower(z)+(.097+.009*clamp((z-z1)/(z2-z1)))*(1-(1-a)**3)+.163*smooth((z-z1)/(z2-z1))
    def width(z):
        return (.033+.009*smooth((z-z1)/.368))*(.19+.81*smooth((z-z0)/.12))
    split_line(s,z0,z2,lower,width,depth=.007,pin=True)
    for j in range(3):
        z=z0+.127+.069*j
        p=sidepos(s,z,lower(z)+.037,.009)
        q=sidepos(s,z-.009,min(top(z)-.007,lower(z)+.089),.009)
        line("Gold",p,q,.0076,7)
        line('Anodized',p-Z*.005,q-Z*.005,.0044,6)
    zs=rng(z1,z2,86)
    def insert(z,t,extra=0):
        y=lerp(lower(z),upper(z),t)
        return sidepos(s,z,y,.004+extra)
    grid('SpunFin',[[insert(z,t) for t in rng(0,1,13)] for z in zs],X*s)
    split_line(s,z1,z2,upper,.022,depth=.009,pin=True)
    pipe('Chrome',[insert(z2,t,.003) for t in rng(0,1,14)],.0072,7)
    # Horizontal ribs end independently at the rising and falling borders.
    for y in rng(.616,.829,13):
        pts=[sidepos(s,z,y,.0056) for z in zs if lower(z)+.008<=y<=upper(z)-.006]
        if len(pts)>1:pipe("Nickel",pts,.0016,5)
    p=sidepos(s,z2-.323,upper(z2-.323)-.061,.014)
    node("BelAirLeft" if s<0 else "BelAirRight",p,'Fenders')
    # The two arms of the gold V follow the pressed panel below the fin.
    root=sidepos(s,p.z+.143,p.y-.015,.007)
    for k in [-1,1]:
        tip=sidepos(s,root.z+.03*k,p.y+.014,.007)
        line("Gold",root,tip,.0041,6)

def oldsmobile_trim(s,zend):
    # The guard wraps the leading edge of the fender, then turns inward
    # above the sill. It is stationary and stops well behind the door cut.
    z0=old_fender_edge(.616)
    def row(t,u):
        h=lerp(.292+.018*u,.608,t)
        z=old_fender_edge(h)-.022+(.158+.023*t)*u
        return sidepos(s,z,h,.005+.005*sin(pi*u))
    rows=[[row(t,u) for u in rng(0,1,13)] for t in rng(0,1,20)]
    grid('Chrome',rows,X*s)
    for i in (0,-1):pipe('Polish',[r[i] for r in rows],.0046,6)
    for t in rng(.192,.895,5):
        pipe("Polish",[row(t,u)+X*s*.002 for u in rng(0,1,16)],.0041,6)
    split_line(s,z0-.036,zend-.052,fifties_shoulder,.034,depth=.011,pin=True)
    for z in rng(z0+.114,z0+.512,17):
        h=fifties_shoulder(z)
        line('Nickel',sidepos(s,z,h-.012,.013),sidepos(s,z,h+.012,.014),.0018,5)
    def taper(z):
        return .022*(.173+.827*smooth((DB-.207-z)/.128))
    split_line(s,hf,DB-.207,fifties_shoulder,taper,pin=True)
    rocker=arch_limits(Zf)[1]+.036
    with group('Sills'):
        path=[sidepos(s,z,.279,.009) for z in rng(rocker,z0+.181,66)]
        pipe("Chrome",path,.012,8)
        pipe("Nickel",[p+Y*.016 for p in path],.0049,6)

def fifties_side(sign,zend):
    s=sign
    if model in ('merc','tbird'):fifties_skirt(s)
    if model=='belair':
        bel_air_trim(s,zend)
    elif model=='custom':
        ford_custom_trim(s,zend)
    elif model=='delivery':
        p=sidepos(s,zend-.411,.896,.013)
        node("DeliveryLeft" if s<0 else "DeliveryRight",p,"Fenders")
        split_line(s,hf+.169,DB+.354,lambda z:.82+.008*(z-hf)/(DB+.354-hf),.026,depth=.007,pin=True,ends=True)
    elif model=='buick':
        def lance(z):
            # This molding runs into the rear lamp, below the fin.
            return .837-.025*smooth((z-hf)/1.605)-.173*clamp((z-DA)/(zend-DA))**1.721
        split_line(s,hf+.024,zend-.005,lance,.022,pin=True)
    elif model=='old88':
        oldsmobile_trim(s,zend)
    elif model=='merc':
        split_line(s,hf+.078,zend-.017,fifties_shoulder,.046,depth=.009,pin=True,ends=True,inlay='Nickel')
    elif model=='tbird':
        for j in range(9):
            z=DA-.309-j*.029
            a=sidepos(s,z,.699,.006)
            b=sidepos(s,z-.046,.756,.006)
            line("Shadow",a,b,.0076,6)
            line("Chrome",a-Z*.01,b-Z*.01,.0063,7)
        path=[sidepos(s,DA-.164+j,.541+i,.003) for j,i in rect(.121,.198,.016,5)]
        pipe('Shadow',path,.003,6,True)
        pipe('Paint',[p+X*s*.003+Z*.003 for p in path],.0022,6,True)
        p=sidepos(s,Zf+.047,.791,.009)
        node('FordBirdLeft' if s<0 else 'FordBirdRight',p,'Fenders')
