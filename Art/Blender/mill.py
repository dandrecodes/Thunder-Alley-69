"""Original engine assemblies. Coordinates follow the front axle, at full-size Chevrolet scale."""
from coachwork import *

def anchor(name,p):node("W_"+name,p)
def stud(name,p,normal=Y,r=.008,metal='Nickel'):
    screw(metal,p,normal,r,.013)
    anchor(name,V(p)+V(normal)*.012)
# Counterclockwise shaft centers and groove radii. Each drive shares
# one axial plane, including both straight runs and the wrap on each rim.
CRANK=(0,.441)
PUMP=(0,.618)
GENERATOR=(-.29,.588)
ACCESSORIES=[(*CRANK,.081),(*PUMP,.060),(*GENERATOR,.040)]
SUPERCHARGER=[(*CRANK,.082),(0,.851,.082)]

def belt_path(wheels):
    # The outward normal of a common tangent projects the center spacing
    # onto the difference in radii. The same normal ends both contact arcs.
    tangents=[]
    for (x,y,r),(u,v,s) in zip(wheels,wheels[1:]+wheels[:1]):
        length=hypot(u-x,v-y)
        if length<=r+s:raise ValueError('Overlapping drive pulleys')
        tangents.append(atan2(v-y,u-x)-acos((r-s)/length))
    for i,(x,y,r) in enumerate(wheels):
        start=tangents[i-1]
        arc=(tangents[i]-start)%tau
        if not 0<arc<=pi+1e-6:raise ValueError('Check pulley order and belt wrap')
        for angle in rng(start,start+arc,ceil(arc/(pi/48))):
            yield x,y,r,cos(angle),sin(angle)

def belt_drive(wheels,z,wide=False):
    # (axial offset, radial offset) in metres. The V rides on its
    # tapered sides above the groove floor. The blower uses a flat belt.
    if wide:
        section=[(-.018,0),(.018,0),(.018,.006),(.017,.007),(-.017,.007),(-.018,.006)]
        rim=[(-.022,-.028),(-.022,.001),(-.021,.002),(-.019,.002),
             (-.019,0),(.019,0),(.019,.002),(.021,.002),(.022,.001),(.022,-.028)]
    else:
        section=[(-.008,-.007),(.008,-.007),(.0106,.001),(.010,.0018),
                 (-.010,.0018),(-.0106,.001)]
        rim=[(-.0225,-.018),(-.0165,-.005),(-.0155,0),(-.0105,0),
             (-.0075,-.009),(.0075,-.009),(.0105,0),(.0155,0),(.0165,-.014)]
    for x,y,r in wheels:
        pos=V((x,y,z))
        lathe('Iron',pos,Z,[(d,r+dr) for d,dr in rim],64)
        if wide:
            # A low-profile retainer leaves space for the fan blade tips.
            cyl('Nickel',pos-Z*.022,Z,r*.36,.006,32,.001)
            screw('Alloy',pos-Z*.026,-Z,r*.22,.010)
        elif (x,y)!=PUMP:
            cyl('Nickel',pos-Z*.022,Z,r*.36,.016,32,.002)
            screw('Alloy',pos-Z*.032,-Z,r*.23,.015)
    rows=[[(x+(r+dr)*nx,y+(r+dr)*ny,z+d) for d,dr in section]
          for x,y,r,nx,ny in belt_path(wheels)]
    # Close both dimensions directly. No end caps, duplicate seam or twist.
    grid('Belt',rows,loop=True,cycle=True,soft=False)

def carburetor(x,z,base,bores,label):
    with group(label):
        c=V((x,base,z));dims=.187 if bores==4 else .162
        box('Gasket',c,(.197,.009,.179),.002,radius=.025)
        box('Carb',c+Y*.01,(.191,.018,.177),.003,radius=.02)
        box('Carb',c+Y*.048,(.13,.077,.109),.008,radius=.02)
        box('Brass',c+Y*.089,(.144,.011,.114),.003,radius=.014)
        lathe('Carb',c,Y,[(.089,.067),(.098,.068),(.102,.077),(.109,.077)],28,caps=False)
        cyl("Shadow",c+Y*.090,Y,.069,.006,28)
        torus("Alloy",c+Y*.109,Y,.077,.002,36)
        for i in range(bores):
            a=i%2
            sx=(.027 if a else -.027) if bores>1 else 0
            sz=(.026 if i>1 else -.026) if bores>2 else 0
            p=c+V((sx,.101,sz));rad=.022 if bores==4 else .024
            cyl("Carb",p,Y,rad+.004,.025,20)
            cyl("Shadow",p+Y*.013,Y,rad,.0018,20)
            torus('Polish',p+Y*.015,Y,rad,.0026,20,6)
            # The throttle plate is below the throat. The narrower booster
            # sits inside the venturi, held by a short passage to the metering block.
            cyl("Brass",p+Y*.014, (0,cos(.27),sin(.27)),rad*.704,.0011,24,.0004)
            cyl("Shadow",p+Y*.018,Y,rad*.835,.0007,24)
            r=rad*.412
            lathe('Alloy',p,Y,[(.017,r),(.028,r*.92),(.031,r),(.031,r*.8),(.017,r*.716)],20,caps=False)
            line('Carb',p+Y*.026+Z*copysign(rad*1.166,sz or 1),p+Y*.026+Z*copysign(r,sz or 1),.0035,7)
            line('Gold',p-X*rad+Y*.02,p+X*rad+Y*.02,.0014,6)
            for dx in [-.011,.011]:screw('Iron',p+X*dx+Y*.022,Y,.0016,.0018)
        for sign in (-1,1):
            q=c+V((0,.055,sign*.069))
            box("Brass",q,(.115,.065,.042),.007,radius=.009)
            box("Carb",q+Z*sign*.021,(.104,.052,.006),.003)
            for dx in (-.042,.042):
                for dy in (-.02,.02):screw('Polish',q+V((dx,dy,sign*.025)),Z*sign,.0037,.005)
            for j in range(-2,3):box('Brass',q+V((j*.014,0,sign*.026)),(.004,.035,.004))
            cyl("Gold",q+V((sign*.06,.017,0)),X,.010,.026,6,soft=False)
            cyl('Nickel',q+Y*.042,Y,.005,.021,10)
        for side in (-1,1):
            rod=c+X*(side*.075)+Y*.054
            cyl('Carb',rod,X,.024,.019,16,.003)
            cyl('Brass',rod+X*(side*.013),X,.016,.011,14)
            screw('Alloy',rod+X*(side*.02),X*side,.007,.006)
        for j,(a,b) in enumerate([(-1,-1),(1,1),(-1,1),(1,-1)]):
            p=c+V((a*.087,.018,b*.074))
            cyl('Iron',p+Y*.009,Y,.005,.041,10)
            screw('Brass',p+Y*.003,Y,.009,.012)
            if label=='FourBarrel':anchor("CarbStud"+str(j),p+Y*.029)
        for s in [-1,1]:
            q=c+V((.064*s,.067,.034))
            cyl("Brass",q,X,.009,.03,8)
            screw("Polish",q+X*s*.014,X*s,.005,.005)
            for i in range(4):box('Carb',c+V((.067*s,.054,.019*i-.028)),(.009,.061,.003))
            for i in range(2):
                q=c+V((.066*s,.079,.082*(i*2-1)))
                cyl('Brass',q,X,.013,.042,6,.001,soft=False)
                torus('Iron',q+X*s*.018,X,.008,.001,12,4)
        # Linked throttle quadrant with fast-idle adjustment and a return spring.
        for i in (-1,1):
            p=c+V((-.09,.057,i*.011))
            line("Nickel",p+Z*.0035,p+V((-.009,.043,.018*i)),.0038,7)
            screw("Iron",p+V((-.009,.043,.018*i)),-X,.0038,.006)
        pipe('Polish',[c+V((-.092+.004*cos(t),.047+.004*sin(t),-.054+t*.00057)) for t in rng(0,12*pi,64)],.00091,5)
        if bores==4:
            p=c+V((.092,.079,.008))
            lathe("Carb",p,Y,[(-.026,.009),(-.016,.024),(-.011,.031),(.002,.031),(.014,.019),(.016,.009)],24)
            torus('Brass',p+Y*.0002,Y,.031,.0023,24)
            line("Nickel",p-Y*.028,p+V((-.016,-.042,.022)),.003,6)
        cyl("Nickel",c+Y*.154,Y,.0037,.106,10)
        for j in range(26):torus("Satin",c+Y*(.148+j*.0022),Y,.0037,.00046,10,4)
        for i in (-1,1):
            p=c+V((i*.037,.088,-.069))
            cyl("Nickel",p,Y,.011,.009,18,.002)
            screw("Iron",p+Y*.005,Y,.006,.003)
            line("Shadow",p+Y*.008-X*.004,p+Y*.008+X*.004,.00087,4)
        p=c+V((-.061,.056,-.068))
        cyl("Iron",p-X*.015,X,.009,.009,14)
        cyl("Brass",p-X*.021,X,.006,.009,14)
        screw("Alloy",p-X*.027,-X,.005,.005)
        p=c+V((0,.074,-.093))
        cyl("Gold",p,Z,.009,.009,18,.001)
        screw("Nickel",p-Z*.006,-Z,.005,.005)
        line("Shadow",p-Z*.011-X*.004,p-Z*.011+X*.004,.0008,4)
        for j in range(2):cyl('Brass',c+V(((1 if j else -1)*.06,.104,.006)),Y,.0038,.046,10)

def coolant_line(name,start,end,r):
    # The end stations are the lips of the rubber, not the ends of the
    # metal necks. Each neck continues inside the hose past its clamp.
    a,b=V(start),V(end)
    node(name+"Tank",a,"Radiator")
    node(name+"Port",b,"TimingLid")
    with group("Radiator"):
        cyl("Black",a-Z*.021,Z,r+.006,.012,32,.002)
        cyl("Alloy",a-Z*.004,Z,r-.004,.061,28,.002)
    with group("TimingLid"):
        cyl("Alloy",b+Z*.006,Z,r-.004,.067,28,.002)
        cyl("Alloy",b+Z*.007,Z,r+.002,.006,32,.001)
    with group(name,parent="Radiator"):
        # Straight seats, then a formed bend, tangent to both seats.
        p,q=a+Z*.023,b-Z*.023
        arc=[p.lerp(q,t*t*(3-2*t))+Z*(q.z-p.z)*t*(1-t)*(1-2*t)*1.42
             for t in rng(0,1,32)]
        pipe("Seal",[a,a+Z*.01,*arc,b-Z*.01,b],r,24)
        for lip,direction in ((a,1),(b,-1)):
            c=lip+Z*(direction*.013)
            cyl("Nickel",c,Z,r+.0018,.012,32,.0006)
            torus("Seal",lip+Z*(direction*.002),Z,r,.0008,24,6)
            cyl("Alloy",c+Y*(r+.002),X,.0046,.020,14,.001)
            screw("Nickel",c+Y*(r+.002)-X*.010,-X,.004,.005)
    if name=="UpperHose":anchor("Hose",a+Z*.013+Y*(r+.006))

def build(layout):
    clear()
    inline=layout in ('Six','Four')
    flat=layout=='Flathead'
    count=6 if layout=='Six' else 4
    base=.799
    # Sump, crankcase and timing cover
    with group("Crankcase"):
        box("Block",(0,.521,0),(.355 if not inline else .285,.294,.666),.034)
        box("Iron",(0,.325,.023),(.313,.135,.585),.027)
        box("Block",(0,.384,.019),(.363,.026,.64),.005)
        box("Iron",(0,.283,.15),(.294,.092,.324),.023)
        for s in (-1,1):
            for j in range(8):screw('Nickel',(.163*s,.374,-.27+.081*j),-Y,.008)
            for j in (-1,1):
                line('Iron',(.318*s,.386,.24*j),(.205*s,.545,.24*j),.042)
                stud('Mount'+str((1 if j>0 else 0)+(2 if s>0 else 0)),(.316*s,.451,.235*j),Y,.013)
    with group("TimingLid"):
        cyl('Block',(0,.514,-.35),Z,.129,.046,28,.012)
        for a in rng(0,tau,8)[:-1]:screw("Nickel",(.108*sin(a),.514+.108*cos(a),-.375),-Z,.006)
        cyl('Alloy',(0,.59,-.374),Z,.069,.05,20,.01)
        cyl('Iron',(*PUMP,-.431),Z,.032,.10,24)
        cyl('Iron',(*CRANK,-.387),Z,.032,.032,24)
    # The deck, crowns, timing gear and cam retainer become visible during teardown.
    with group("Deck"):
        for s in ([0] if inline else [-1,1]):
            turn=R("Z",-s*.698)
            axis=turn@Y
            p=V((0,.67,.012)) if inline else V((s*.185,.594,s*.012))+axis*.081
            depth=.184 if inline else .202
            box("Block",p-axis*(depth*.5),(.23,depth,.632),.019,turn)
            box("Nickel",p,(.206,.009,.627),.007,turn)
            for k in range(6):
                for b in (-1,1):
                    q=p+turn@V((b*.081,.005,-.26+.104*k))
                    cyl("Shadow",q,axis,.009,.003,12)
                    torus("Alloy",q+axis*.001,axis,.009,.0012,12,5)
            for j in range(count):
                q=p+Z*((j-(count-1)*.5)*.555/count)
                r=.166/count+.010
                cyl("Shadow",q+axis*.005,axis,r,.004,30)
                torus("Alloy",q+axis*.006,axis,r,.0025,30,6)
                index=j+(4 if s==1 else 0)
                anchor("Cylinder"+str(index),q+axis*.012)
                with group("PistonHeads"):
                    cyl("Alloy",q+axis*.008,axis,r*.921,.003,30)
                    torus("Nickel",q+axis*.009,axis,r*.823,.0009,26,5)
                    for b in (-1,1):
                        cyl("Satin",q+turn@V((0,.009,b*r*.61)),axis,r*.214,.003,14)
    with group("CamPlate"):
        c=V((0,.599,-.391))
        cyl("Satin",c,Z,.083,.019,27,.003)
        cyl("Shadow",c-Z*.011,Z,.032,.003,27)
        for j in range(3):
            p=c+R("Z",j*tau/3)@(Y*.064)
            screw("Alloy",p-Z*.013,-Z,.009,.013)
            anchor("Timing"+str(j),p-Z*.024)
    with group("CamDrive"):
        c=V((0,.599,-.407))
        cyl("Nickel",c,Z,.027,.044,26,.002)
        cyl("Satin",c-Z*.023,Z,.018,.008,20)
        screw("Alloy",c-Z*.028,-Z,.011,.013)
        anchor("Cam",c-Z*.038)
    with group("Chain"):
        for y,r in ((.599,.097),(.429,.052)):
            c=V((0,y,-.421))
            cyl("Iron",c,Z,r,.022,42,.003)
            torus("Alloy",c-Z*.012,Z,r*.83,.004,36)
            for n in range(8):
                p=c+R("Z",n*tau/8)@(X*(r*.575))
                cyl("Shadow",p-Z*.011,Z,r*.145,.005,14,.001)
            for j in range(34):
                q=R('Z',tau*j/34)
                box("Alloy",c+q@(X*r),(.009,.006,.026),.001,q)
        for sign in (-1,1):
            line("Iron",(sign*.097,.599,-.42),(sign*.052,.429,-.42),.007,9)
    with group("Banks"):
        if inline:
            box("Block",(0,.659,.012),(.245,.235,.636),.013)
            box("Block",(0,.759,.012),(.265,.084,.634),.012)
            with group("Rockers"):
                box("Cover",(0,.829,.012),(.175,.105,.583),.027)
            for j in range(8):
                pos=V((.105*(1 if j<4 else -1),.802,-.248+.16*(j%4)))
                stud("Head"+str(j),pos)
        else:
            for s in (-1,1):
                rot=R("Z",-s*.698)
                up=rot@Y
                ctr=V((s*.185,.594,s*.012))
                box("Block",ctr,(.255,.24,.612),.017,rot)
                box("Gasket",ctr+up*.107,(.255,.016,.618),.004,rot)
                box("Block",ctr+up*.155,(.258,.094,.624),.011,rot)
                cover=ctr+up*.239
                with group("Rockers"):
                    box("Iron",cover-up*.043,(.201,.014,.602),.003,rot)
                    box("Alloy" if flat else "Cover",cover,(.196,.103,.594),.027,rot,radius=.043,steps=4)
                    for j in range(3 if not flat else 11):
                        z=(j-1)*.062 if not flat else (j-5)*.014
                        if not flat and j==1:continue
                        q=cover+rot@V((z,.050,0))
                        line('Polish' if flat else 'Block',q-Z*.231,q+Z*.231,.004,7)
                    for j in range(4):
                        a=cover+rot@V((s*.084,.036,-.238+.158*j))
                        screw("Nickel",a,up,.009,.009)
                        screw("Nickel",cover+rot@V((-s*.084,.036,-.238+.158*j)),up,.008)
                    for z0 in (-.085,.085):
                        line("Nickel",cover+rot@V((z0,.027,-.251)),cover+rot@V((z0,.027,.251)),.0021,7)
                    if s<0:
                        p=cover+rot@V((0,.073,-.174))
                        cyl("Black",p,up,.042,.041,28,.005)
                        torus("Alloy",p+up*.019,up,.033,.0032)
                        cyl("Nickel",p+up*.02,up,.023,.009,20,.002)
                        for j in range(24):
                            q=rot@R("Y",j*tau/24)
                            line("Iron",p+q@V((0,.013,.042)),p+q@V((0,-.009,.042)),.002,5)
                    elif not flat:
                        p=cover+rot@V((0,.059,.193))
                        cyl("Bakelite",p,up,.024,.032,22,.004)
                        torus("Alloy",p+up*.013,up,.02,.002,18,6)
                        hose("Seal",[p+up*.012,p+up*.047,(.334,.964,.256),(.242,.926,.313),(.182,.856,.358),(.16,.721,.33)],.011,12)
                for j in range(4):
                    center=ctr+up*.202+Z*(-.222+j*.148)
                    a=center+rot@V((s*.095,.001,0))
                    stud("Head"+str(j+(4 if s>0 else 0)),a,up,.011)
                    screw("Nickel",center+rot@V((-s*.095,.001,0)),up,.011,.009)
                    if not flat:
                        with group("ValveGear"):
                            for k in (-1,1):
                                q=center+Z*.033*k+rot@X*(.033*s)
                                cyl("Iron",q+up*.018,up,.006,.038,9)
                                for i in range(5):torus("Satin",q+up*(.005*i+.003),up,.015,.0032,11,4)
                                cyl("Nickel",q+up*.029,up,.018,.005,12)
                                box("Iron",q+up*.037-rot@X*(.031*s),(.101,.016,.022),.004,rot)
                                screw("Alloy",q+up*.046-rot@X*(.032*s),up,.009,.01)
                for j in range(4):
                    box("Block",ctr+V((s*.028,-.052,-.22+j*.14)),(.145,.21,.015),.004,rot)
    with group("Manifold"):
        if inline:
            box("Alloy",(.235,.745,0),(.094,.084,.545),.025)
            for j in range(count):
                z=(j-(count-1)*.5)*.55/count
                hose("Alloy",[(.246,.747,z),(.179,.733,z),(.121,.693,z)],.033,13,5)
            for i,center in enumerate((0,.209,-.209)):
                for s in (-1,1):
                    p=V((.21+s*.057,.769,center))
                    stud("Runner"+str(i+(3 if s>0 else 0)),p,Y,.01)
            box("Alloy",(.224,.767,0),(.218,.059,.185),.011)
            box("Nickel",(.224,.791,0),(.221,.016,.198),.004)
        else:
            box("Alloy",(0,.674,.008),(.323,.076,.532),.021)
            for s in (-1,1):
                for i in range(4):
                    z=(i-1.5)*.124
                    hose('Alloy',[(s*.01,.751,z*.37),(s*.085,.735,z*.65),(s*.151,.701,z),(s*.22,.677,z)],.048,12,5)
                # The casting joins the banks with six paired bolt positions.
                box('Alloy',(.209*s,.668,0),(.067,.076,.558),.012,R('Z',-.386*s))
                for j in range(4):
                    p=V((s*.229,.67,(j-1.5)*.124))
                    axis=V((s*.961,-.292,0))
                    cyl("Shadow",p+axis*.02,axis,.026,.004,18)
                    torus("Nickel",p+axis*.023,axis,.028,.003,22,6)
                for i,center in enumerate((0,.239,-.239)):
                    p=V((s*.152,.764,center))
                    cyl("Alloy",p-Y*.022,Y,.022,.056,16,.003)
                    stud("Runner"+str(i+(3 if s>0 else 0)),p+Y*.007,Y,.01)
                for center in (-.123,.123,.188):
                    p=V((s*.194,.743,center))
                    cyl("Alloy",p-Y*.031,Y,.016,.058,16,.003)
                    screw("Nickel",p,Y,.009,.011)
                line('Nickel',(.144*s,.72,-.248),(.133*s,.721,.253),.006,7)
            for i in (-1,1):
                lathe('Alloy',V((0,.708,.211*i)),Y,[(0,.055),(.026,.049),(.033,.046)],24)
                torus("Nickel",(0,.742,.211*i),Y,.038,.004,22)
                cyl("Shadow",(0,.742,.211*i),Y,.033,.002,20)
            box("Alloy",(0,.754,0),(.219,.074,.198),.012)
            box("Nickel",(0,.791,0),(.221,.016,.198),.004)
    for i in (1,2,4,6,8):
        with group("Ports"+str(i)):
            places=[(0,i)] if i<6 else [(-.201,2),(0,2),(.201,2)] if i==6 else [(-.112,4),(.112,4)]
            for z0,n in places:
                if z0!=0:
                    box("Alloy",(0,.772,z0),(.209,.049,.184),.008)
                    box("Nickel",(0,.79,z0),(.214,.018,.189),.003)
                p=V((0,.7992,z0))
                for j in range(n):
                    a=V(((1 if j%2 else -1)*.037 if n>1 else 0,0,(-.032 if j<2 else .032) if n>2 else 0))
                    r=.026 if n>2 else .03 if n>1 else .042
                    cyl("Shadow",p+a,Y,r,.0027,28)
                    torus("Iron",p+a+Y*.001,Y,r*.94,.0024,28,6)
                    torus("Polish",p+a+Y*.0021,Y,r,.0009,24,4)
                for s in (-1,1):
                    for t in (-1,1):
                        b=p+V((s*.087,.004,t*.074))
                        cyl("Iron",b,Y,.006,.009,9)
                        cyl("Shadow",b+Y*.005,Y,.004,.002,8)
        if i<6:carburetor(0,0,base,i,{1:'SingleBarrel',2:'TwoBarrel',4:'FourBarrel'}[i])
    for label,units,step,bores in [('ThreeDeuces',3,.201,2),('DualQuads',2,.224,4)]:
        for i in range(units):
            q=(i-(units-1)*.5)*step
            carburetor(0,q,base,bores,label)
            with group(label):
                line("Brass",(-.09,.858,q),(-.123,.886,q),.004,6)
                cyl("Gold",(-.124,.886,q),X,.008,.024,10)
        with group(label):
            extent=(units-1)*step*.5+.012
            line("Nickel",(-.131,.886,-extent),(-.131,.886,extent),.004,7)
            line("Copper",(.142,.878,-extent),(.142,.878,extent),.008,7)
            box('Alloy',(0,.765,0),(.222,.066,extent*2+.171),.015)
            for i in range(units):
                q=(i-(units-1)*.5)*step
                line("Copper",(.142,.878,q+.039),(.069,.878,q+.047),.007,7)
                cyl("Brass",(.142,.878,q+.039),Z,.011,.027,6)
    with group("Blower"):
        box('Alloy',(0,.856,0),(.25,.13,.412),.032,radius=.055)
        for k in range(10):
            box("Nickel",(0,.861,(k-4.5)*.038),(.263,.136,.008),.002,radius=.049)
        cyl("Polish",(0,.851,-.325),Z,.052,.264,32)
        cyl("Iron",(*CRANK,-.449),Z,.033,.025,32)
        belt_drive(SUPERCHARGER,-.475,wide=True)
    with group("Air"):
        lathe("Black",(0,.931,0),Y,[(-.021,.075),(-.014,.167),(-.009,.179),(.011,.181),(.047,.18),(.055,.174),(.065,.119),(.068,.097),(.071,.033)],48)
        torus("Polish",(0,.935,0),Y,.18,.0036,44,6)
        torus("Nickel",(0,.994,0),Y,.105,.003,42,6)
        torus("Gold",(0,.991,0),Y,.145,.007,46,6)
        box('Black',(-.173,.953,-.105),(.212,.047,.077),.01,R('Y',-.58))
    with group("AirChrome"):
        cyl("Filter",(0,.96,0),Y,.171,.068,44)
        for i in range(96):
            a=i*pi/48
            line('Piping',(.171*cos(a),.925,.171*sin(a)),(.171*cos(a),.992,.171*sin(a)),.0033,5)
        for y in (.927,.993):cyl('Polish',(0,y,0),Y,.179,.015,48,.005)
        torus("Nickel",(0,1.002,0),Y,.141,.0045,48,6)
    with group("WingNut"):
        stud("Wing",(0,1.004,0))
        line("Chrome",(-.023,1.023,0),(0,1.009,0),.0045)
        line("Chrome",(.023,1.023,0),(0,1.009,0),.0045)
    with group("FuelLine"):
        # Feed the carburetor from the pump on the front of the block.
        # The inline engines move the carburetor and its linkage 224 mm
        # outboard. The pump stays put, away from the wheel and headers.
        shift=.224 if inline else 0
        pump=V((.235-shift,.489,-.353))
        hose("Copper",[(.06,.871,.07),(.12,.871,.067),(.135,.851,-.142),
            (.206-shift*.46,.785,-.331),(.235-shift,.627,-.36),pump+Y*.034],.007,9)
        cyl("Iron",pump-X*.054,X,.031,.136,20,.006)
        cyl("Alloy",pump,Y,.041,.058,20,.006)
        cyl("Nickel",pump+Y*.007,Y,.045,.008,20,.002)
        cyl("Brass",pump+Y*.033,Y,.012,.022,6,soft=False)
        cyl("Brass",(.102,.872,.067),X,.014,.04,6,soft=False)
        anchor("Fuel",(.108,.886,.067))
        hose('Nickel',[(-.086,.855,-.015),(-.118,.871,.044),(-.133,.885,.22),(-.27,.886,.361)],.004,7)
        anchor("Link",(-.1,.862,.023))
        pipe("Alloy",[(-.123+.008*sin(t),.839+.008*cos(t),-.12+t*.0022) for t in rng(0,18*pi,80)],.0014,5)
    with group("Ignition"):
        dz=.269 if not inline else -.306
        dist=V((0 if not inline else -.215,.809,dz))
        cyl("Nickel",dist-Y*.041,Y,.047,.156,24,.007)
        cyl("Bakelite",dist+Y*.07,Y,.069,.096,32,.008)
        cyl("Iron",dist+Y*.027,Y,.072,.012,28)
        box("Nickel",dist+V((.078,.017,0)),(.082,.018,.038),.004)
        stud("Distributor",dist+V((.103,.025,0)),Y,.009)
        for s in (-1,1):
            q=dist+X*s*.068
            box("Alloy",q+Y*.05,(.009,.052,.013),.002)
            line("Nickel",q+Y*.044- Z*.009,q+Y*.044+Z*.009,.004,7)
            screw("Iron",q+Y*.069,X*s,.004,.004)
        torus('Nickel',dist+Y*.023,Y,.07,.003,28,6)
        torus("Black",dist+Y*.108,Y,.065,.005,28,7)
        p=dist+X*.113+Y*.01
        lathe("Alloy",p,X,[(-.048,.011),(-.023,.017),(-.006,.044),(.004,.045),(.014,.032),(.023,.029)],24)
        torus("Nickel",p,X,.044,.003,22)
        cyl("Brass",p+X*.029,X,.005,.023,9)
        hose("Seal",[p+X*.036,p+X*.072-Y*.019,p+X*.072-Y*.088,(.206,.67,.169)],.006,9)
        for i in range(8 if not inline else count):
            a=tau*i/(8 if not inline else count)
            p=dist+V((.052*cos(a),.124,.052*sin(a)))
            cyl("Wire",p,Y,.013,.052,14,.002)
            for j in (0,1,2):torus("Seal",p+Y*(.003+j*.006),Y,.0135,.0011,12,4)
            cyl("Nickel",p+Y*.021,Y,.0139,.005,16)
            s=1 if i%2 else -1
            x=s*.389;z=((i//2)-1.5)*.129
            if inline:s=-1;x=-.144;z=(i-(count-1)/2)*.096
            terminal=V((x+s*.026,.597 if not inline else .724,z))
            axis=V((s,.27,0)).normalized()
            with group("Plugs"):
                cyl("Ceramic",terminal,axis,.012,.058,12,.002)
                cyl("Nickel",terminal-axis*.025,axis,.018,.027,6,soft=False)
                cyl("Wire",terminal+axis*.034,axis,.015,.038,10)
                for k in range(4):torus("Ceramic",terminal+axis*(k*.005-.009),axis,.012,.001,13,5)
            anchor("Plug"+str(i),terminal+axis*.025)
            route=[p+Y*.015,p+Y*.049,V((s*(.107+.003*i),.968,.294-i*.004)),V((s*.383,.863-i*.008,.307)),V((s*(.469-i*.006),.734,z+.038)),terminal+axis*.052]
            if inline: route=[p,p+Y*.08,V((-.29,.948-i*.013,z)),terminal+axis*.12,terminal+axis*.046]
            with group("Leads"):
                hose("Wire",route,.0078,11,9)
        coil=V((-.163,.827,.309))
        # Two screw ears and a folded strap secure the coil to the manifold.
        box("Nickel",coil+V((.029,-.027,-.044)),(.083,.034,.058),.004)
        box("Iron",coil+V((.042,-.084,-.066)),(.039,.109,.025),.003)
        screw("Nickel",coil+V((.042,-.124,-.059)),Z,.009,.011)
        cyl("Black",coil,Y,.042,.126,24,.007)
        cyl("Alloy",coil,Y,.043,.038,24)
        cyl("Bakelite",coil+Y*.08,Y,.024,.046,18)
        hose("Wire",[dist+Y*.117,dist+Y*.18,coil+Y*.182,coil+Y*.101],.009,10,8)
        for s in (-1,1):
            p=coil+V((s*.029,.076,0))
            cyl('Brass',p,Y,.006,.023,10)
            screw("Nickel",p+Y*.011,Y,.009,.011)
            hose("Wire" if s==1 else "Red",[p,p+Y*.025,coil+V((s*.074,.039,.001)),coil+V((s*.081,-.049,0)),(-.241,.784,.341)],.0038,7)
    for s in ([1] if inline else [-1,1]):
        for tubular in (False,True):
            metal='Polish' if tubular else 'Iron'
            with group(('Headers' if tubular else 'Manifolds')+('R' if s>0 and not inline else '')):
                if inline:
                    box(metal,(.137,.601,0),(.027,.084,.587),.009)
                    for j in range(count):
                        z=(j-(count-1)*.5)*.538/count
                        a=V((.151,.626,z+.039))
                        screw("Nickel",a,X,.008,.015)
                        screw("Nickel",a-Y*.052-Z*.077,X,.008,.015)
                        if not tubular:anchor("Header"+str(j),a+X*.016)
                        if tubular:
                            hose(metal,[(.149,.597,z),(.23,.592,z),(.29+.047*(j%2),.448,z+.042),(.36,.327+j*.009,.238),(.405,.297,.367)],.02,10,5)
                        else:
                            hose(metal,[(.145,.595,z),(.221,.568,z),(.238,.478,z)],.033,10,4)
                    if not tubular:hose(metal,[(.238,.48,-.244),(.244,.48,.126),(.289,.413,.253),(.407,.301,.38)],.043,12)
                    end=V((.408,.288,.415))
                    cyl(metal,(.405,.293,.371),Z,.048,.086,24,.008)
                else:
                    # Separate banks so the player can see both faces on the bench.
                    box("Nickel" if tubular else "Iron",(s*.366,.55,0),(.015,.076,.554),.005)
                    for j in range(4):
                        z=(j-1.5)*.139
                        p=V((s*.367,.55,z))
                        if not tubular:anchor("Header"+str(j+(4 if s>0 else 0)),p+V((s*.027,.025,.04)))
                        box(metal,p,(.026,.088,.108),.008)
                        cyl("Shadow",p-X*(s*.014),X,.024,.003,22)
                        torus("Nickel",p-X*(s*.015),X,.024,.0023,22,5)
                        for t in (-1,1):
                            a=p+V((0,.025*t,.04*t))
                            cyl("Shadow",a-X*(s*.014),X,.006,.003,12)
                            screw("Alloy",a+X*(s*.013),X*s,.007,.012)
                        if tubular:
                            # The primary tubes curve under the car into a four-way collector.
                            xx=.414+.047*(j%2)
                            y=.248+.046*(j//2)
                            hose("Polish",[(s*.377,.55,z),(s*(.446-j*.022),.542,z+.026),
                                (s*(.489-j*.026),.414,z+.075),(s*xx,y+.023,.277+j*.033),
                                (s*xx,y,.421),(s*.437,.271,.516)],.022,13,6)
                        else:
                            hose("Iron",[(s*.377,.55,z),(s*.421,.531,z),(s*.402,.453,z+.049)],.037,13,5)
                            torus("Iron",p+X*s*.02,X,.038,.005,16,5)
                    if tubular:
                        end=V((s*.437,.271,.618))
                        lathe('Nickel',end,Z,[(-.209,.059),(-.178,.064),(-.093,.061),(-.057,.043),(0,.043)],22)
                        for z in (-.168,-.043):torus('Alloy',end+Z*z,Z,.063 if z<-.05 else .044,.0026,24)
                    else:
                        end=V((s*.408,.288,.415))
                        hose('Iron',[(s*.397,.45,-.182),(s*.411,.451,.132),(s*.412,.445,.248),(s*.408,.297,.375),end],.046,13,5)
                        for j in range(3):
                            box("Iron",(s*.387,.493,(j-1)*.139+.057),(.047,.065,.013),.004)
                cyl(metal,end,Z,.082,.013,3,.001,False)
                cyl(metal,end,Z,.047,.026,27,.003)
                cyl("Shadow",end+Z*.013,Z,.037,.003,22)
                for j in range(3):
                    p=end+R("Z",tau*j/3)@(X*.062)
                    cyl("Iron",p,Z,.01,.017,12)
                    screw("Alloy",p+Z*.008,Z,.008,.011)
    with group("DriveBelt"):
        belt_drive(ACCESSORIES,-.4145)
        cyl('Iron',(*GENERATOR,-.386),Z,.016,.037,24)
        cyl('Black',(*GENERATOR,-.27),Z,.074,.208,26,.014)
        for z in (-.179,-.351):
            cyl('Alloy',(-.29,.588,z),Z,.077,.022,22,.004)
        # Both ends of the generator stay sit on the front faces of the
        # castings. Keep the bolt heads behind the belt plane.
        a=V((-.245,.615,-.378))
        b=V((-.105,.538,-.378))
        box('Iron',(a+b)*.5,((b-a).length,.023,.009),.002,R('Z',atan2(b.y-a.y,b.x-a.x)))
        for p in (a,b):
            cyl('Iron',p,Z,.015,.011,24,.001)
            screw('Alloy',p-Z*.006,-Z,.008,.01)
    with group("Fan"):
        # Extend the pump hub so the swept blades clear the optional
        # forward drive while staying behind the radiator.
        cyl("Iron",(*PUMP,-.499),Z,.025,.054,24)
        for j in range(5):
            rot=R("Z",tau*j/5)
            box("Black",V((*PUMP,-.529))+rot@V((0,.104,0)),(.079,.157,.009),.003,rot@R('Y',.19),.031)
        cyl("Alloy",(*PUMP,-.53),Z,.043,.028,24,.003)
    with group("Radiator"):
        box('Shadow',(0,.664,-.603),(.754,.432,.075),.007)
        for j in range(41):
            box('Iron',(-.353+j*.01765,.668,-.565),(.004,.401,.008))
        for y in (.425,.88):box("Black",(0,y,-.603),(.792,.075,.119),.021)
        for i in range(4):
            p=(.39*(1 if i%2 else -1),.818 if i<2 else .502,-.585)
            box("Iron",p,(.059,.048,.042),.006)
            stud("Rad"+str(i),V(p)+Z*.021,Z,.009)
        cyl('Nickel',(-.181,.922,-.601),Y,.038,.022,18,.004)
        box('Alloy',(-.181,.934,-.601),(.084,.008,.021),.003)
    # The thermostat and return castings bolt to the motor, clear of
    # the belts even with a blower or the forward carburetor fitted.
    with group("TimingLid"):
        neck=.089 if inline else .123
        box("Block",(neck,.649,-.318),(.074,.110,.077),.011)
        cyl("Gasket",(neck,.704,-.329),Y,.045,.003,28)
        cyl("Alloy",(neck,.711,-.329),Y,.046,.014,28,.002)
        for s in (-1,1):
            screw("Nickel",(neck+s*.036,.718,-.329),Y,.006,.009)
        cyl("Alloy",(neck,.729,-.329),Y,.031,.034,28,.003)
        ball("Alloy",(neck,.742,-.329),(.031,.028,.031),24,14)
        cyl("Alloy",(neck,.743,-.351),Z,.026,.037,28,.003)
        hose("Alloy",[(-.137,.377,-.358),(-.137,.377,-.332),(-.114,.411,-.329),
                      (-.092,.462,-.337)],.027,20,8)
        cyl("Alloy",(-.137,.377,-.357),Z,.028,.034,28,.003)
    coolant_line("UpperHose",(.154,.878,-.531),(neck,.743,-.381),.024)
    coolant_line("LowerHose",(-.209,.426,-.531),(-.137,.377,-.383),.025)
    with group("Utilities"):
        # Hold the six-cell case across the space behind the radiator.
        # Keep the ground post (and its wrench anchor) at the same point.
        center=V((.387,.666,-.452))
        box("Iron",center-Y*.114,(.26,.016,.168),.006)
        box("Black",center,(.246,.204,.156),.013)
        box("Bakelite",center+Y*.105,(.255,.029,.165),.006)
        for i in range(6):
            c=V((.287+.04*i,.79,-.495))
            cyl("Iron",c,Y,.016,.014,12)
            cyl("Red",c+Y*.008,Y,.013,.006,16,.001)
            line("Black",c+Y*.011-X*.007,c+Y*.011+X*.007,.001,5)
        box("Nickel",(.387,.793,-.406),(.278,.016,.019),.004)
        for i in (-1,1):
            c=V((.387+.132*i,.797,-.406))
            cyl("Iron",c-Y*.121,Y,.004,.277,10)
            screw("Alloy",c+Y*.014,Y,.009,.013)
        for s in (-1,1):
            p=V((.387-s*.102,.804,-.450))
            cyl("Nickel",p,Y,.017,.035,12)
            if s<0:
                hose("Wire",[p,p+Y*.018+Z*.076,(.443,.736,-.335),(.415,.532,-.33),(.314,.446,-.358)],.009)
                anchor("Ground",p)
            else:
                hose("Red",[p,p+Y*.022-X*.047,(.219,.70,-.465),(.23,.488,-.47),(.224,.379,-.33)],.009)
    # Brake hydraulics and the harness are mounted to the cab. The battery
    # stays forward on the inner fender when the cab moves closer to the engine.
    with group("FirewallParts",parent="Utilities"):
        cyl("Black",(-.47,.751,.452),Z,.112,.122,24,.008)
        box("Nickel",(-.47,.759,.306),(.121,.108,.204),.018)
        box("Alloy",(-.47,.817,.306),(.131,.022,.202),.01)
        for j in range(2):
            hose('Copper',[(-.53,.74,.29+j*.035),(-.552,.729,.29+j*.035),(-.525,.67,.322+j*.026),(-.465,.641,.35+j*.026),(-.422,.418,.368+j*.026)],.004)
        for i in range(3):
            path=[(-.53,.665,.417),(-.492,.738,.467),(-.394,.833,.503),(-.24,.855,.505),
                  (.076,.855,.505),(.346,.841,.505),(.462,.799,.491),(.481,.746,.423),
                  (.479,.726,.201),(.465,.709,-.173)]
            hose("Wire",[(x,y+i*.016,z) for x,y,z in path],.0065,8)
        for x in (-.189,.117):
            box("Nickel",(x,.872,.5),(.017,.064,.027),.004)
            screw("Nickel",(x,.899,.487),-Z,.005,.006)
    finish(layout)

if __name__=='__main__':
    for v in ['V8','Flathead','Six','Four']:build(v)
