from coachwork import *
from loose_parts import clutch_disc,converter

def wheel():
    clear()
    # Reference diameter 700 mm. Positive x is the visible face.
    PALETTE['Stainless']=('d8d6ca',.58,.225)
    PALETTE['InlayTruck']=('292b34',.3,.36)
    PALETTE['Spun']=('b2b1aa',.56,.334)
    PALETTE['SideStripe']=('cf2920',.049,.72)
    PALETTE['Whitewall']=('eee5cf',.02,.665)
    PALETTE['Argent']=('aeb0ad',.38,.36)
    PALETTE['WheelEnamel']=('3e4146',.42,.275)
    with group("Rubber"):
        lathe('Tyre',O,X,[(-.073,.181),(-.093,.196),(-.105,.221),(-.109,.258),(-.106,.288),
            (-.098,.309),(-.087,.332),(-.078,.341),(-.065,.345),(-.01,.347),(.04,.346),
            (.065,.344),(.08,.34),(.091,.328),(.101,.304),(.108,.278),(.11,.255),(.108,.227),(.103,.211),(.091,.192),(.076,.181)],64,caps=False)
        for r in [.204,.213,.217,.226,.291,.298,.309]:
            off=.11-max(0,.237-r)*.16-max(0,r-.262)*.22
            torus('Tread',X*off,X,r,.0018,56,5)
        for i in range(62):
            a=i*tau/62;roll=R('X',a)
            for j in range(-2,3):
                off=j*.032
                p=V((off,.347-abs(j)**1.4*.00145,0))
                box("Tread",roll@p,(.027,.006,.029),0,roll@R('Y',(.22 if (i+j)%2==0 else -.22)))
            for sign in (-1,1):
                if i%2==0:
                    line('Tyre',roll@V((sign*.070,.344,0)),roll@V((sign*.095,.321,.007)),.004,4)
            if i%3==0:
                box('Tread',roll@V((.105,.294,0)),(.0025,.008,.005),0,roll)
        for j in (-1.5,-.5,.5,1.5):
            torus('Tyre',X*(j*.032),X,.3455,.0017,64,4)
    with group("WhiteRing"):
        lathe('Whitewall',O,X,[(.110,.282),(.112,.269),(.1125,.252),(.111,.232),(.109,.220)],64,caps=False)
    with group("NarrowWhite"):
        lathe('Whitewall',O,X,[(.110,.277),(.112,.27),(.1125,.26)],64,caps=False)
    with group("Redline"):
        lathe('SideStripe',O,X,[(.112,.268),(.1126,.262),(.112,.257)],64,caps=False)
    with group("Slick"):
        lathe('Tyre',O,X,[(-.08,.181),(-.104,.22),(-.113,.271),(-.104,.309),(-.096,.34),
            (-.085,.349),(-.062,.35),(.071,.35),(.086,.347),(.094,.339),(.102,.312),
            (.113,.28),(.114,.249),(.109,.225),(.079,.181)],64,caps=False)
        for r in (.225,.229,.293,.30):torus('Tread',X*(.11 if r<.28 else .108),X,r,.0026,56,5)
        # Shallow, uninterrupted shoulders on the rear drag tire.
        for x in (-.079,.079):torus('Tread',X*x,X,.3481,.0021,64,5)
    with group("Steel"):
        lathe('Black',O,X,[(-.077,.2),(-.064,.187),(.082,.187),(.091,.198),(.098,.2),(.101,.196),
           (.094,.189),(.073,.179),(.052,.17),(.049,.156),(.052,.147),(.068,.136),(.077,.126),(.075,.084),(.061,.073),(.039,.035)],48)
        torus('Nickel',X*.099,X,.199,.0033,48,6)
        for i in range(10):
            a=i*tau/10
            ball("Shadow",(.052,.156*cos(a),.156*sin(a)),(.004,.008,.024),10,5,R('X',a))
        for a in rng(0,tau,5)[:-1]:
            screw('Alloy',(.078,.068*cos(a),.068*sin(a)),X,.010,.012)
    with group("Hubcap"):
        lathe('Stainless',O,X,[(.077,.089),(.082,.099),(.093,.1),(.099,.097),(.105,.086),(.112,.08),(.12,.062),(.127,.042),(.128,.027),(.13,.008)],40)
        torus('Nickel',X*.125,X,.043,.0015,32)
        cyl('Polish',X*.130,X,.026,.003,24)
        box('Nickel',(.132,0,0),(.002,.013,.04))
        box('Nickel',(.133,0,0),(.002,.021,.016))
        cyl('Seal',(.098,.175,0),X,.004,.024,10)
        torus('Spun',X*.101,X,.192,.006,56,6)
        torus('Stainless',X*.101,X,.184,.004,56,6)
    with group("TruckCap"):
        # Large, dished truck caps and a pair of narrow rings over painted steel.
        lathe("Stainless",O,X,[(.074,.114),(.081,.123),(.094,.127),(.102,.125),
              (.108,.116),(.109,.102),(.118,.097),(.127,.073),(.135,.046),(.137,.005)],48)
        torus("Polish",X*.11,X,.109,.0035,46,7)
        torus("Nickel",X*.134,X,.048,.0018,40,6)
        torus("Spun",X*.101,X,.196,.0051,58,7)
        torus("Stainless",X*.101,X,.183,.003,54,6)
        cyl("Seal",(.096,.173,0),X,.004,.034,9)
        for a in (0,pi):
            q=R("X",a)
            line("Nickel",X*.137,X*.137+q@Z*.039,.0016,6)
        for side in [-1,1]:
            line("InlayTruck",X*.137-Y*.023,X*.137+Y*.017+Z*.022*side,.002,7)
    # Ribbed full covers fit over the standard pressed steel rim. The separate
    # center comes off with the cover before the player reaches the lug nuts.
    with group("FullCover"):
        lathe('Stainless',O,X,[(.085,.186),(.094,.198),(.102,.196),(.107,.188),(.106,.176),
            (.095,.173),(.101,.153),(.108,.147),(.112,.127),(.111,.111),(.107,.105),(.115,.101),
            (.122,.094),(.129,.077),(.139,.046),(.141,.033),(.143,.024)],64)
        for r,offset in [(.182,.106),(.159,.104),(.146,.108),(.096,.12),(.064,.137),(.046,.14)]:
            torus('Chrome',X*offset,X,r,.0025,64,6)
        for j in range(36):
            a=R("X",j*tau/36)
            ball('Iron',a@V((.099,.165,0)),(.004,.009,.011),6,4,a)
            line("Spun",a@V((.107,.15,.012)),a@V((.098,.174,.014)),.0032,5)
        cyl('Ruby',X*.143,X,.036,.006,28)
        torus('Stainless',X*.146,X,.032,.0031,36,6)
        for s in [-1,1]:
            line("Stainless",(.148,-.012,0),(.148,.009,s*.022),.0028,5)
    with group("Spinner"):
        for j in range(3):
            a=R('X',j*tau/3)
            q=a@V((.163,.064,-.021))
            ball("Stainless",q,(.014,.059,.017),12,6,a@R('X',-.48)@R("Z",.112))
            line("Polish",a@V((.177,.023,-.002)),a@V((.166,.113,-.047)),.0026,6)
        cyl("Spun",X*.159,X,.045,.03,36,.004)
        cyl("Black",X*.176,X,.033,.008,32,.002)
        torus("Stainless",X*.18,X,.028,.003,24,6)
        cyl("Ruby",X*.18,X,.015,.004,20)
    with group("SportCover"):
        lathe("Stainless",O,X,[(.093,.181),(.094,.197),(.106,.203),(.111,.196),
           (.108,.188),(.099,.18),(.087,.169),(.099,.147),(.114,.112),(.118,.067),(.119,.04)],60)
        for r,d in ((.19,.111),(.165,.092),(.105,.116),(.087,.119)):
            torus('Chrome',X*d,X,r,.0026,60,5)
        for j in range(5):
            a=R("X",j*tau/5)
            # Dark scallops between the pressed ribs of the styled steel cover.
            def scallop(t,extra=0):
                rad=.134+.029*cos(t)
                return a@V((.109-.015*cos(t)+extra,rad,.046*sin(t)*(1+.21*cos(t))))
            ps=[scallop(k*tau/16,.004) for k in range(16)]
            plate("Black",ps,X)
            pipe("Spun",ps,.0035,6,True)
            m=R("X",tau/10)@a
            ball("Spun",m@V((.106,.133,0)),(.009,.039,.01),9,5,m@R('Z',.346))
            cyl("Iron",m@V((.12,.061,0)),X,.015,.008,12)
            screw("Stainless",m@V((.121,.061,0)),X,.011,.012)
        cyl('Stainless',X*.122,X,.043,.024,28,.005)
        cyl('Black',X*.136,X,.033,.005,24)
        cyl('Ruby',X*.139,X,.02,.003,24)
        torus('Stainless',X*.141,X,.024,.0021,24,5)
    # Ford's 14-inch styled steel wheel. Five plated spokes stand clear of a
    # dark charcoal center and run out into the bright, deeply dished rim.
    with group("StyledFord"):
        lathe('Black',O,X,[(-.077,.2),(-.064,.187),(.060,.186),(.092,.198)],56,caps=False)
        lathe('Chrome',O,X,[(.090,.197),(.098,.202),(.106,.203),(.110,.199),(.109,.192),
            (.101,.186),(.088,.181),(.076,.174),(.070,.166),(.069,.158),(.062,.154)],72,caps=False)
        lathe('WheelEnamel',O,X,[(.062,.156),(.052,.146),(.048,.128),(.050,.100),(.060,.086),(.063,.040)],60,caps=False)
        for j in range(5):
            a=R("X",(j+.5)*tau/5)
            rows=[]
            for t in rng(0,1,22):
                r=lerp(.030,.166,t)
                w=.0145+.0045*(1-smooth(t/.35))+.020*smooth((t-.60)/.40)**1.4
                h=lerp(.106,.074,smooth(t)**1.15)
                rows.append([a@V((h+d,r,w*k)) for k,d in
                    ((-1.18,-.040),(-1.10,-.010),(-.98,-.002),(-.74,.001),(-.30,-.0025),(0,-.0035),
                     (.30,-.0025),(.74,.001),(.98,-.002),(1.10,-.010),(1.18,-.040))])
            grid('Chrome',rows,X)
            # Each window has a narrow bright return around a slotted vent.
            b=R("X",j*tau/5)
            def window(t,k=1.,d=.0):
                c,s=cos(t),sin(t)
                return b@V((.0535+d,.124+.021*c*k,(.030+.009*c)*s*k))
            plate('Shadow',[window(i*tau/24,.80,.001) for i in range(24)],X)
            pipe('Satin',[window(i*tau/24,1.) for i in range(24)],.0028,6,True)
            q=b@V((.066,.068,0))
            lathe('Chrome',q,X,[(-.008,.0125),(.006,.0120),(.013,.0100),(.021,.0065),(.024,.002)],12)
    with group("StyledCap"):
        lathe('Chrome',O,X,[(.066,.046),(.098,.045),(.108,.042),(.117,.038),(.121,.034),(.121,.029)],44)
        cyl('Ruby',X*.1215,X,.028,.004,32)
        torus('Polish',X*.1235,X,.0285,.0018,36,6)
        for i,m in enumerate(('Ivory','Polish','Ivory')):
            box(m,(.1245,0,(i-1)*.0055),(.002,.026,.0028),.0004)
    # Chevrolet's Rally wheel. Five slots are pressed into a silver painted
    # center, inside a deep bright trim ring. The tall cap comes off alone.
    with group("Rally"):
        lathe('Black',O,X,[(-.077,.2),(-.064,.187),(.060,.186),(.092,.198)],56,caps=False)
        lathe('Chrome',O,X,[(.090,.197),(.099,.202),(.107,.203),(.111,.198),(.109,.190),
            (.098,.182),(.084,.176),(.072,.171),(.064,.165),(.060,.158)],72,caps=False)
        disc=[(.058,.163),(.057,.157),(.062,.151),(.071,.146),(.080,.138),(.086,.128),(.089,.116),
              (.090,.105),(.088,.096),(.082,.089),(.078,.082),(.077,.056),(.079,.040)]
        lathe('Argent',O,X,disc,72,caps=False)
        def face(r):
            for (x0,r0),(x1,r1) in zip(disc,disc[1:]):
                if r1<=r<=r0:return lerp(x0,x1,(r0-r)/(r0-r1))
            return disc[-1][0]
        for j in range(5):
            def slot(u,v,d):
                r=.1255+v
                return R('X',(j+.5)*tau/5+u/.1255)@V((face(r)+d,r,0))
            edge=rect(.082,.032,.0145,6)
            # Follow the curve of the disc with the dark opening.
            grid('Shadow',[[slot(u*k,v*k,.0016) for u,v in edge] for k in (.02,.35,.7,1)],X,loop=True)
            pipe('Argent',[slot(u,v,.0006) for u,v in edge],.0021,6,True)
            q=R('X',j*tau/5)@V((.077,.068,0))
            lathe('Chrome',q,X,[(-.004,.0125),(.007,.0120),(.013,.0100),(.021,.0065),(.024,.002)],12)
    with group("RallyCap"):
        lathe('Chrome',O,X,[(.072,.051),(.094,.050),(.108,.049),(.117,.046),(.121,.041),(.122,.034)],48)
        cyl('Seal',X*.1205,X,.0345,.004,36)
        torus('Polish',X*.1225,X,.0345,.0016,40,6)
        box('Polish',(.1235,0,0),(.002,.0085,.034),.0004)
        box('Polish',(.1240,0,0),(.002,.0165,.0125),.0004)
    with group("WireWheel"):
        lathe('WheelEnamel',O,X,[(-.077,.196),(.09,.2),(.101,.203),(.105,.19),(.092,.178),(.078,.169),(-.073,.17)],60,caps=False)
        torus('Stainless',X*.099,X,.193,.006,60,6)
        lathe('Spun',O,X,[(.011,.053),(.026,.086),(.068,.092),(.076,.082),(.078,.077),(.074,.032)],40)
        for j in range(32):
            q=R("X",j*tau/32)
            for s in (-1,1):
                base=q@V((.047+.019*s,.081,0))
                tip=R("X",s*.38)@q@V((.044-.024*s,.176,0))
                line('Stainless' if s>0 else 'Spun',base,tip,.0028,5)
        for a in rng(0,tau,5)[:-1]:screw('Alloy',(.078,.068*cos(a),.068*sin(a)),X,.010,.012)
    with group("WireCap"):
        lathe('Stainless',O,X,[(.086,.071),(.095,.083),(.113,.079),(.123,.061),(.13,.034),(.131,.017)],36)
        torus('Chrome',X*.125,X,.05,.004,32,5)
        cyl("Blue",X*.132,X,.033,.004,24)
    with group("Mag"):
        lathe('Polish',O,X,[(-.085,.196),(.089,.197),(.103,.203),(.105,.194),(.091,.19),
              (.086,.182),(.028,.168),(.02,.157)],48,caps=False)
        cyl("Iron",(.009,0,0),X,.167,.024,48)
        for i in range(5):
            a=i*tau/5
            rot=R("X",a)
            box('Alloy',rot@V((.066,.116,0)),(.048,.144,.056),.009,rot@R('Z',.19))
            screw('Chrome',rot@V((.102,.058,0)),X,.01,.022)
        cyl("Nickel",X*.077,X,.084,.047,36,.007)
        cyl("Chrome",X*.109,X,.047,.028,28,.005)
        cyl("Black",X*.124,X,.033,.006,22)
        torus("Chrome",X*.128,X,.028,.0021)
    with group("Drum"):
        cyl('Iron',(-.044,0,0),X,.159,.095,36,.007)
        for d in [-.09,-.071,-.052]:torus("Satin",X*d,X,.158,.005,32,6)
        cyl("Nickel",X*.009,X,.082,.016,32,.004)
        cyl("Iron",X*.021,X,.034,.031,26,.003)
        torus("Alloy",X*.038,X,.029,.0031,26,6)
        cyl("Shadow",X*.038,X,.022,.002,24)
        for j in range(5):
            p=R("X",j*tau/5)@(Y*.068)
            cyl("Alloy",p+X*.023,X,.006,.047,11)
            cyl("Iron",p+X*.021,X,.009,.003,12)
    with group("Disc"):
        cyl('Nickel',(-.044,0,0),X,.151,.021,40,.003)
        for r in [.102,.111,.119,.127,.135,.142]:torus("Alloy",X*-.032,X,r,.0013,36,4)
        lathe("Satin",O,X,[(-.034,.096),(-.027,.086),(-.026,.07),(-.011,.069),(-.009,.044),(.018,.033)],32)
        cyl("Iron",(.017,0,0),X,.025,.005,22,.001)
        for j in range(5):
            p=R("X",j*tau/5)@(Y*.057)
            cyl("Nickel",p,X,.007,.045,11)
            torus("Iron",p-X*.011,X,.009,.002,14,5)
        for j in range(34):
            q=R("X",j*tau/34)
            box("Iron",q@V((-.044,.151,0)),(.008,.002,.018),.001,q)
        box('Red',(-.038,.121,0),(.076,.064,.14),.013)
        for z in [-.036,.036]:
            cyl("Red",(-.01,.115,z),X,.032,.036,22,.004)
            screw("Nickel",(.007,.115,z),X,.011,.009)
        box("Satin",(-.039,.153,0),(.036,.003,.087),.001)
    finish('Wheel')

def rear_leaves(s,truck=False):
    # The main leaf wraps up to its eyes. The shorter, lower leaves share
    # its arc and stop short of the eyes. Both spring seats clear the rim.
    x=.545 if truck else .516
    eye=.398 if truck else .364
    reach=.634
    n=6 if truck else 4
    thickness=.043/n
    half=.028 if truck else .020
    def axis(u):
        t=abs(u)/reach
        h=.286+(.086 if truck else .056)*t*t
        h=lerp(h,eye,smooth((t-.885)/.115))
        lateral=lerp(x,.546,smooth((t-.535)/.31))
        return V((s*lateral,h,1.4+u))
    for j in range(n):
        span=reach-j*(.078 if truck else .101)
        rows=[[axis(u)+V((dx,dy-j*thickness,0))
               for dx,dy in rect(2*half,thickness-.0004,.0015,1)]
              for u in rng(-span,span,24)]
        grid("Iron" if j%2==0 else "Satin",rows,loop=True,soft=False)
        plate("Iron",rows[0],-Z)
        plate("Iron",rows[-1],Z)
    for k in (-1,1):
        p=axis(k*reach)
        r,w=(.025,.081) if truck else (.023,.064)
        cyl("Iron",p,X,r,w,18,.002)
        cyl("Seal",p,X,r-.007,w+.003,16)
        # Face the rear pin inward, clear of the short roadster fender.
        face=X*s if truck or k<0 else -X*s
        screw("Nickel",p+face*(w*.5+.002),face,.011,.014)
        # Folded clips keep the leaves aligned.
        u=k*.302
        p=axis(u)-Y*.016
        twist=R("X",-k*(.124 if truck else .082))
        for side in (-1,1):
            box("Satin",p+X*side*(half+.0015),(.004,.049,.020),.001,twist)
            box("Satin",p+twist@(Y*side*.023),(2*half+.006,.004,.020),.001,twist)
    # The welded steel saddle bears on the underside of the axle. A
    # bolted plate below the pack also carries the optional slapper bar.
    p=V((s*x,.299,1.4))
    box("Iron",p,(2*half+.013,.025,.076),.004)
    dx=.041 if truck else .029
    w=2*dx+.022
    box("Satin",(s*(x-.011 if truck else x),.240,1.4),(w+(.022 if truck else 0),.018,.146),.003)
    for k in (-1,1):
        edge=V((s*x,.351,1.4+k*.058))
        box("Iron",edge,(w,.016,.029),.003)
        for i in (-1,1):
            q=edge+X*(i*dx)
            line("Nickel",q-Y*.141,q+Y*.024,.005,10)
            screw("Nickel",q+Y*.008,Y,.009,.012)
            screw("Iron",q-Y*.120,-Y,.009,.013)


def axle_lug(s,x,y,z,side):
    # Angle the bracket from the axle tube to the lower pivot boss.
    tip=V((x*s,y,z))
    root=V((x*s,.339,1.4+.031*side))
    d=tip-root
    box("Iron",(root+tip)*.5,(.012,d.length,.047),.004,
        R("X",atan2(d.z,d.y)))
    cyl("Iron",tip,X,.025,.014,18,.003)


def rear_link(s):
    # Carry the front joint on the inner cheek of the spring hanger.
    a=V((s*.458,.264,1.309))
    b=V((s*.483,.274,.766))
    axle_lug(s,.435,a.y,a.z,-1)
    line("Iron",a,b,.014,12)
    box("Iron",(s*.493,.307,b.z),(.026,.062,.056),.005)
    for i,p in enumerate((a,b)):
        cyl("Satin",p,X,.024,.041,18,.002)
        cyl("Seal",p,X,.016,.044,16)
        screw("Alloy",p+X*.022*s,X*s,.010,.012)
        screw("Nickel",p-Y*.023,-Y,.011,.013)
        node("W_StockLink"+str((2 if s>0 else 0)+i),p-Y*.038,parent="StockLinks")


def traction_bar(s):
    # Mount the traction bar below the spring seat. Leave the rubber stop
    # just under the forward eye so it can engage as the axle winds up.
    a=V((s*.508,.176,1.533))
    b=V((s*.532,.176,.682))
    d=a-b
    box("Gold",(a+b)*.5,(.034,.056,d.length),.005,R("Y",atan2(d.x,d.z)))
    box("Gold",(s*.512,.217,1.4),(.080,.029,.078),.003)
    for k in (-1,1):
        for i in (-1,1):
            p=V((s*(.512+i*.029),.203,1.4+k*.019))
            cyl("Nickel",p+Y*.013,Y,.005,.046,12)
            screw("Iron",p,-Y,.009,.013)
            if k<0 and i>0:
                node("W_TractionLink"+str(2 if s>0 else 0),p-Y*.016,parent="Traction")
    p=V((s*.530,.204,.755))
    cyl("Iron",p+Y*.032,Y,.014,.067,14)
    lathe("Seal",p+Y*.064,Y,[(0,.031),(.015,.031),(.048,.020),(.058,.014)],20)
    screw("Nickel",p-Y*.056,-Y,.014,.013)
    node("W_TractionLink"+str(3 if s>0 else 1),p-Y*.072,parent="Traction")



def running():
    clear()
    with group("Transmission"):
        lathe('Alloy',(0,.44,.04),Z,[(-.25,.195),(-.216,.197),(-.19,.181),(-.09,.149),(-.054,.11),(-.01,.106),
             (.025,.134),(.245,.128),(.254,.117),(.265,.117),(.28,.071),(.49,.041),(.51,.048)],24)
        cyl("Iron",(0,.44,-.252),Z,.173,.008,38)
        cyl("Nickel",(0,.44,-.268),Z,.067,.026,22,.006)
        cyl("Alloy",(0,.44,-.324),Z,.027,.145,19,.004)
        cyl("Nickel",(0,.44,-.393),Z,.015,.051,14,.002)
        for j in range(16):
            q=R("Z",tau*j/16)
            p=V((0,.44,-.344))+q@(X*.027)
            box("Iron",p,(.004,.004,.079),0,q)
        for j in range(10):
            p=V((0,.44,-.252))+R("Z",tau*j/10)@(X*.184)
            cyl("Shadow",p,Z,.006,.004,8)
        for z in (-.16,-.025,.07,.22,.29):
            torus("Nickel",(0,.44,z),Z,.179 if z<-.1 else .134,.007,24)
        for j in range(10):
            a=j*2*pi/10
            line("Alloy",(.132*cos(a),.44+.132*sin(a),.035),(.132*cos(a),.44+.132*sin(a),.293),.008,5)
        box("Alloy",(0,.321,.176),(.175,.062,.25),.012)
        box("Black",(0,.294,.173),(.179,.024,.255),.005)
        cyl('Alloy',(0,.44,-.218),Z,.21,.021,38,.003)
        for j in range(6):
            a=j*tau/6+pi/6
            p=V((.202*cos(a),.44+.202*sin(a),-.207))
            screw('Iron',p,Z,.013,.015)
            node('W_Bell'+str(j),p+Z*.017,parent="Transmission")
    # The clutch and converter use exactly the same geometry in the car and on the bench.
    clutch_disc('StreetPlate');clutch_disc('RacePlate',True);converter()
    with group("DriveTabs"):
        for j in range(6):
            q=R("Z",j*tau/6)
            p=V((0,.44,-.178))+q@(X*.155)
            box("Satin",p,(.038,.037,.062),.008,q)
            screw("Alloy",p+Z*.031,Z,.011,.014)
            node("W_Converter"+str(j),p+Z*.046,parent="DriveTabs")
    with group("Flywheel"):
        p=V((0,.44,-.23))
        cyl("Machined",p,Z,.176,.041,48,.004)
        for n in range(87):
            q=R("Z",n*tau/87)
            box("Satin",p+q@(X*.176),(.011,.008,.021),0,q)
        for j in range(6):
            a=j*tau/6
            pt=p+V((.15*cos(a),.15*sin(a),.025))
            cyl("Shadow",pt,Z,.009,.002,14)
            node("W_Pressure"+str(j),pt+Z*.039,parent="Flywheel")
        for r in (.066,.077,.124,.131,.161):
            torus("Nickel",p+Z*.02,Z,r,.0013,42,5)
    with group("PressurePlate"):
        p=V((0,.44,-.174))
        lathe("Satin",p,Z,[(-.031,.125),(-.031,.163),(-.02,.163),(-.014,.143),(.019,.138),(.032,.114),(.032,.094),(.021,.091),(.014,.131),(-.031,.125)],52,caps=False)
        for j in range(6):
            q=R("Z",j*tau/6)
            screw("Nickel",p+q@V((.15,0,-.019)),Z,.012,.013)
            line("Alloy",p+q@V((.141,0,.003)),p+q@V((.119,0,.034)),.006)
        for j in range(24):
            q=R("Z",j*tau/24)
            box("Iron",p+q@V((0,.069,.027)),(.009,.064,.007),.001,q@R("X",-.171))
    with group("Driveline"):
        cyl("Iron",(0,.402,.945),Z,.043,.92,22)
        for z in (.567,1.29):
            cyl("Nickel",(0,.403,z),Z,.064,.055,14,.004)
            cyl("Iron",(0,.403,z),X,.027,.152,14)
    with group("RearEnd"):
        cyl('Iron',(0,.354,1.40),X,.052,1.4,20)
        ball('Black',(0,.351,1.40),(.185,.174,.184))
        for s in [-1,1]:
            axle_lug(s,.435,.253,1.513,1)
            # Seat the widest stock track in its bearing shoulder without
            # extending through the shallow hub behind Thunderbird slicks.
            lathe("Iron",(0,.354,1.4),X*s,
                  [(.657,.051),(.664,.056),(.687,.059),(.693,.068),
                   (.701,.068),(.703,.064)],24)
            # Blend the pressed center into the axle tubes with cast ribs.
            for side in (-1,1):
                rows=[]
                for x,h in ((.099,.148),(.147,.112),(.198,.089),(.289,.061),(.325,.049)):
                    rows.append([V((s*x,.354+side*((.036+h)*.5+dy),1.408+dz))
                                 for dy,dz in rect(h-.036,.028,.005,2)])
                    if side*s<0:rows[-1].reverse()
                grid("Iron",rows,loop=True)
                plate("Iron",rows[0],-X*s)
                plate("Iron",rows[-1],X*s)
        # Cast lip behind the removable differential cover.
        lathe("Iron",(0,.355,0),Z,
              [(1.514,.128),(1.521,.139),(1.531,.140),
               (1.536,.136),(1.553,.136),(1.556,.129)],36)
    with group("RearCover"):
        # Keep the ten bolt seats flat. Crown the stamping over the
        # center section so its fill plug stays proud of the casting.
        lathe("Nickel",(0,.355,0),Z,
              [(1.552,.131),(1.554,.138),(1.559,.139),(1.567,.136),
               (1.570,.133),(1.570,.103),(1.572,.100),(1.578,.095),
               (1.583,.082),(1.590,.062),(1.595,.041),(1.596,.022)],36)
        for j in range(10):
            a=j*tau/10
            p=V((.115*cos(a),.355+.115*sin(a),1.57))
            screw('Iron',p,Z,.009,.012)
            if j in (0,5,2,7):node('W_Rear'+str([0,5,2,7].index(j)),p+Z*.015,parent="RearCover")
        screw('Alloy',(0,.367,1.595),Z,.021,.013)
    for sign in (-1,1):
        with group("Suspension"):
            for z in (-1.4,1.40):
                if z<0:
                    # Two pivots on the engine cradle carry the lower arm.
                    # Sweep under the headers, leaving the sump unobstructed.
                    for offset in (-.172,-.034):
                        pivot=V((.233*sign,.206,z+offset))
                        cyl('Iron',pivot,Z,.025,.068,14,.003)
                        cyl('Nickel',pivot,Z,.013,.078,14,.002)
                        hose('Iron',[pivot,(.310*sign,.177,z+offset),(.408*sign,.166,z+offset*.78),
                             (.486*sign,.191,z+offset*.51),(.541*sign,.260,z),(.677*sign,.307,z)],.017,12)
                    cyl('Iron',(.532*sign,.266,z),Y,.023,.062,16,.003)
                    cyl('Iron',(.676*sign,.326,z),Y,.037,.092,18,.006)
                # Put the front damper through the center of its coil.
                # The rear pair straddle the axle, inside the wide tires.
                front=z<0
                x=.532*sign
                with group("Dampers"):
                    a=V((x,.659,z)) if front else V((.489*sign,.360,z+.222))
                    b=V((x,.303,z)) if front else V((.459*sign,.253,z+.113))
                    w=(b-a).normalized()
                    line('Chrome',a,b,.009)
                    cyl('Red',a.lerp(b,.618),w,.021,.202 if front else .084,20,.004)
                    for i,p in enumerate([a,b]):
                        cyl("Iron",p,X,.022,.045,18,.002)
                        cyl("Seal",p,X,.016,.048,16)
                        screw("Nickel",p+X*.024*sign,X*sign,.009,.012)
                        if front and sign<0:node('W_Damper'+str(i),p-X*.037,parent="Dampers")
                with group("Springs"):
                    if front:
                        # The damper can pass through both annular seats.
                        pipe("Satin",[(x+cos(t)*.034,.345+t*.0072,z+.034*sin(t)) for t in rng(0,tau*6,144)],.0063,10)
                        for i,y in enumerate((.338,.624)):
                            p=V((x,y,z))
                            lathe('Iron',p,Y,[(-.009,.023),(-.009,.039),(-.006,.041),(.009,.041),
                                  (.009,.023),(-.009,.023)],24,caps=False)
                            torus("Nickel",p,Y,.039,.002,24)
                            if sign<0:node("W_Coil"+str(i),p-X*.041,parent="Springs")
                    else:
                        rear_leaves(sign)
                if not front:
                    with group("StockLinks"):
                        rear_link(sign)
        with group("Traction"):
            traction_bar(sign)
        with group('AntiRoll'):
            # Run below the front sump. The outer links come back up
            # beside the inner arm, short of the tire at steering lock.
            hose('Red',[(0,.143,-1.67),(.194*sign,.144,-1.67),(.321*sign,.158,-1.67),
                        (.373*sign,.157,-1.613),(.412*sign,.164,-1.521)],.013)
            p=V((.412*sign,.164,-1.521))
            cyl("Red",p,Y,.022,.019,22,.004)
            cyl("Seal",p,Y,.018,.040,16,.003)
            screw("Alloy",p-Y*.019,-Y,.011,.012)
            node("W_AntiRollLink"+str(3 if sign>0 else 1),p-Y*.029,parent="AntiRoll")
            p=V((.310*sign,.158,-1.67))
            cyl("Seal",p,X,.022,.055,16,.003)
            cyl("Nickel",p,X,.025,.030,16,.002)
            box("Satin",p+Y*.023,(.049,.009,.114),.003)
            for z in (-.044,.044):screw("Alloy",p+V((0,.019,z)),-Y,.009,.013)
            # The service mark sits on the exposed keeper under the collar.
            screw("Alloy",p-Y*.024,-Y,.009,.011)
            node("W_AntiRollLink"+str(2 if sign>0 else 0),p-Y*.036,parent="AntiRoll")
        with group("LeftPipe" if sign<0 else "RightPipe"):
            # The front pair of tubes is formed between the collector and
            # second clamp in ExhaustFit. The rear section stays on the frame.
            side='Left' if sign<0 else 'Right'
            with group(side+'Run',parent=side+'Pipe'):
                hose("Nickel",[(sign*.42,.248,-.322),(sign*.41,.24,-.15),(sign*.376,.25,.87),
                            (sign*.4,.46,1.38),(sign*.434,.31,1.74),(sign*.443,.292,1.838)],.031,14)
                box("Alloy",(sign*.386,.257,.384),(.209,.114,.59),.032,radius=.049)
            with group(side+'RunLow',parent=side+'Pipe'):
                # Mustang. Tuck a flat oval muffler inboard of the frame rail
                # and up against the floor. Both hangers stay where they are.
                hose("Iron",[(sign*.42,.248,-.322),(sign*.411,.246,-.20),(sign*.350,.268,.06),
                            (sign*.350,.268,.56),(sign*.383,.250,.735),(sign*.378,.254,.87),
                            (sign*.4,.46,1.38),(sign*.434,.31,1.74),(sign*.443,.292,1.838)],.028,14)
                shell=[]
                for z,k in ((.085,.30),(.092,.34),(.120,.80),(.132,.93),(.146,1),(.160,.985),
                            (.485,.985),(.500,1),(.514,.93),(.526,.80),(.553,.34),(.560,.30)):
                    shell.append([V((sign*.350+.094*k*copysign(abs(cos(a))**.80,cos(a)),
                                     .268+.034*max(k,.86)*sin(a),z)) for a in rng(0,tau,28)[:-1]])
                grid("Iron",shell,loop=True)
                plate("Iron",shell[0],-Z);plate("Iron",shell[-1],Z)
            def hanger(j,z,owner):
                p=V((sign*(.42 if j<2 else .383 if j==2 else .443),.271 if j==0 else .248 if j<3 else .292,z))
                cyl("Satin",p,Z,.039,.022,14)
                box("Alloy",p-Y*.037,(.128,.012,.029),.003)
                for s in (-1,1):
                    q=p+X*.05*s
                    cyl("Iron",q,Y,.005,.121,10)
                    screw("Nickel",q-Y*.047,-Y,.008,.012)
                node(("W_Pipe" if sign<0 else "W_Twin")+str(j),p-Y*.059-X*.05,parent=owner)
            with group(side+'Hanger',parent=side+'Pipe'):
                hanger(0,-.61,side+'Hanger')
            for j,z in enumerate([-.32,.75,1.83],1):
                hanger(j,z,side+'Pipe')
            # The final bend starts inside the stock rear hanger. Both
            # tails remain children of the serviceable pipe and use the
            # same four clamp and wrench locations.
            with group(side+'Ports',parent=side+'Pipe'):
                # '57 Thunderbird. The two tubes turn outward into the
                # oval slots in the bumper. Center them between both ride
                # heights and reduce the tips to a two-inch sleeve.
                tip=V((sign*.76456,.33270,2.4619))
                path=[(sign*.443,.292,1.823),(sign*.456,.292,1.917),
                      (sign*.563,.291,2.032),(sign*.719,.301,2.168),
                      (sign*.76456,.329,2.288),(sign*.76456,.33270,2.364),tip+Z*.038]
                hose('Satin',path,.024,14)
                lathe('Nickel',tip,Z,[(-.086,.023),(-.081,.026),(.078,.026),
                    (.082,.025),(.083,.024),(.080,.022)],26,caps=False)
                lathe('Shadow',tip,Z,[(.080,.022),(.035,.022)],26,caps=False)
                cyl('Shadow',tip+Z*.041,Z,.022,.003,26)
            for bend,y in (('Outlet',.299),('Shallow',.252),('Offset',.215),
                           ('Turn',.188),('Drop',.155),('High',.343),('Down',.321)):
                with group(side+bend,parent=side+'Pipe'):
                    # Roll the tube below the apron without flattening the
                    # round mouths or moving the joint inside the last clamp.
                    path=[(sign*.443,.292,1.823)]
                    for f in (.2,.4,.6,.8,1.):
                        path.append((sign*(.443+.016*f),lerp(.292,y,smooth(f)),1.823+.246*f))
                    path.append((sign*.473,y,2.278))
                    axis=Z
                    finish_metal='Nickel'
                    if bend=='Down':
                        # The tips curve toward the pavement on these cars.
                        finish_metal='Satin'
                        axis=V((0,-.493,.87)).normalized()
                        path.extend([(sign*.48,y-.007,2.34),(sign*.48,y-.021,2.38)])
                        p=V((sign*.48,y-.044,2.421))
                    else:
                        p=V((sign*.48,y,2.410))
                    path.append(p+axis*.038)
                    hose('Satin',path,.030,14)
                    # A rolled sleeve with an open lip, a dark internal wall
                    # and a recessed bore avoids a flat black disc on chrome.
                    lathe(finish_metal,p,axis,[(-.082,.029),(-.078,.032),(-.070,.033),
                         (.078,.033),(.082,.032),(.083,.030),(.079,.028)],26,caps=False)
                    lathe('Shadow',p,axis,[(.080,.028),(.035,.028)],26,caps=False)
                    cyl('Shadow',p+axis*.041,axis,.028,.003,26)
    # Straight front beam and parallel spring packs for the 1956 pickup.
    with group("TruckBeam"):
        xs=rng(-.685,.685,48)
        def bow(x):return .145+.047*smooth((abs(x)-.158)/.114)+.139*smooth((abs(x)-.483)/.183)
        for y in (-.037,.037):
            grid("Iron",[[V((x,bow(x)+y,-1.4+z)) for z in [-.03,.03]] for x in xs],Y*copysign(1,y))
            for s in (-1,1):
                pipe("Iron",[V((x,bow(x)+y,-1.4+.023*s)) for x in xs],.0075,7)
        for s in (-1,1):
            grid("Iron",[[V((x,bow(x)+y,-1.4+s*.007)) for y in [-.037,.037]] for x in xs],Z*s)
            # Eyes for the separate dampers and the optional sway bar
            # attach to this beam instead of the passenger-car lower arms.
            box("Iron",(.532*s,.272,-1.4),(.055,.053,.042),.006)
            line("Iron",(.412*s,.164,-1.521),(.412*s,.19,-1.4),.013,10)
            end=V((s*.657,.337,-1.4))
            cyl("Iron",end,Y,.037,.153,19,.004)
            line("Iron",end,end+X*.065*s,.044)
            cyl("Nickel",end+Y*.077,Y,.023,.013,16,.004)
        hose("Iron",[(-.659,.314,-1.310),(-.522,.204,-1.310),(-.342,.155,-1.310),
                     (0,.151,-1.310),(.342,.155,-1.310),(.522,.204,-1.310),(.659,.314,-1.310)],.013,10)
    with group("TruckLeaves"):
        for s in (-1,1):
            rear_leaves(s,truck=True)
            # The pickup has a separate front pack under its straight beam.
            x=.285*s
            z0=-1.4
            eye=.298
            reach=.695
            h=.236
            for j in range(7):
                span=reach-j*.059
                def station(u):
                    # The master leaf curls upward into the spring eye.
                    arch=h+.0084*j+.032*(u/reach)**2
                    if j==0:
                        roll=.117
                        arch=lerp(arch,eye,smooth(1-(1-abs(u)/reach)/roll))
                    return V((x,arch,z0+u))
                rows=[[station(u)+V((dx,dy,0)) for dx,dy in [(-.029,-.004),(.029,-.004),(.029,.004),(-.029,.004)]] for u in rng(-span,span,22)]
                grid("Iron" if j%2==0 else "Satin",rows,soft=False,loop=True)
                plate("Iron",rows[0],-Z);plate("Iron",rows[-1],Z)
            for k in (-1,1):
                p=V((x,eye,z0+reach*k))
                cyl("Iron",p,X,.025,.081,17)
                cyl("Seal",p,X,.017,.084,15)
                screw("Nickel",p+X*s*.043,X*s,.012,.02)
                box("Iron",V((x,h+.028,z0+.312*k)),(.065,.058,.029),.005)
                pin=V((x,h+.075,z0+.069*k))
                box("Iron",pin-Y*.013,(.113,.018,.045),.005)
                for side in (-1,1):
                    p=pin+X*.042*side
                    line("Nickel",p-Y*.128,p+Y*.009,.0061,8)
                    screw("Nickel",p,Y,.0104,.016)
                    if s<0 and side<0:
                        node("W_Leaf"+str(0 if k<0 else 1),p-X*.009+Y*.014,parent="TruckLeaves")
                box("Satin",pin-Y*.128,(.113,.018,.031),.004)
    finish('RunningGear')
if __name__=="__main__":wheel();running()
