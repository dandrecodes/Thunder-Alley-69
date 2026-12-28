"""Bench models. Units are metres. Most pieces face up for tabletop inspection."""
from coachwork import *
PALETTE.update({
    "Friction":("544338",.13,.77),"Liner":("887157",.27,.685),
    "Cast":("6d6962",.68,.537),"Machined":("b6af9e",.895,.249),"Gunmetal":("393531",.814,.526),
    "Copperplate":("9b5a2f",.817,.38),"Enamel":("cc5532",.34,.31),"Bleu":("324b69",.41,.321),
    "Buff":("f0d399",.064,.578),"Foam":("654330",.03,.814),"Rubber":("1e1a19",.036,.731)
})

def ring(mat,p,axis,r1,r2,h,n=56):
    u,v,w=basis(axis)
    t=h*.5
    lathe(mat,p,w,[(-t,r1),(-t,r2-.001),(-t+.0008,r2),(t-.0008,r2),(t,r2-.001),(t,r1),(-t,r1)],n,caps=False)
def clutch_disc(name,race=False):
    with group(name):
        ring("Gunmetal",Y*.012,Y,.024,.137,.004,64)
        for s in (-1,1):
            ring("Copperplate" if race else "Friction",Y*(.012+s*.004),Y,.088,.136,.005,64)
        ring('Cast',Y*.017,Y,.032,.088,.012,52)
        ring('Machined',Y*.022,Y,.014,.042,.017)
        ring('Iron',Y*.02,Y,.014,.022,.038,36)
        ring('Gunmetal',Y*.021,Y,.013,.029,.029,32)
        torus("Nickel",Y*.036,Y,.021,.0016,36)
        for j in range(14):
            a=j*tau/14
            q=R("Y",a)
            box("Alloy",Y*.021+q@(Z*.013),(.0026,.032,.002),0,q)
        for i in range(24):
            angle=tau*i/24
            q=R("Y",angle)
            p=q@(Z*.1115)+Y*.0188
            if i%2==1 or not race:
                line("Shadow",p+q@V((-.006,0,-.023)),p+q@V((.006,0,.023)),.00079,5)
            for r in (.099,.125):
                point=Y*.0188+R('Y',angle+.132)@(Z*r)
                cyl("Shadow",point,Y,.0047,.0012,13)
                ring('Brass',point+Y*.00041,Y,.0025,.0038,.00196,14)
            if race and i%3==0:
                box('Shadow',p+Y*.00018,(.011,.0012,.048),0,q@R('Y',.161))
        for i in range(6):
            angle=tau*i/6
            q=R("Y",angle)
            mid=q@(Z*.063)+Y*.023
            box("Shadow",mid,(.047,.009,.028),.003,q)
            for s in (-1,1):
                line("Machined",mid+q@V((-.026,.003,.014*s)),mid+q@V((.026,.003,.014*s)),.0025,6)
                box("Cast",mid+q@(X*s*.023),(.005,.018,.031),.002,q)
            pipe("Enamel" if race else "Alloy",[mid+q@V((t*.000701-.02,.012*cos(t),.012*sin(t))) for t in rng(0,18*pi,92)],.00235,6)
            other=R('Y',angle+pi/6)
            for r in (.055,.072):
                p=other@(Z*r)+Y*.023
                cyl('Gunmetal',p,Y,.0059,.005,16,.001)
                cyl("Nickel",p+Y*.003,Y,.0042,.002,16,.0008)
        for r in (.091,.094,.133):
            torus('Liner',Y*.0188,Y,r,.0004,64,4)
def converter():
    with group("Converter"):
        lathe("Bleu",O,Y,[(0,.091),(.012,.121),(.029,.14),(.061,.151),(.083,.152),(.109,.141),(.128,.094),(.13,.047)],44)
        for h in [.057,.075,.079]:torus("Cast",Y*h,Y,.15,.0026,44)
        cyl("Iron",Y*.131,Y,.052,.027,24,.005)
        ring('Machined',Y*.158,Y,.021,.027,.072)
        for i in range(7):
            q=R('Y',tau*i/7)
            screw('Alloy',Y*.135+q@(Z*.041),Y,.005,.009)
def piston_set():
    with group("PistonSet"):
        for j in range(4):
            for s in (-1,1):
                p=X*(j-1.5)*.126+Z*s*.067
                lathe("Alloy",p,Y,[(0,.047),(.009,.05),(.043,.05),(.047,.048),(.072,.048),(.078,.05),(.082,.05),(.085,.048)],36)
                for i in range(3):
                    ring("Gunmetal",p+Y*(.051+.009*i),Y,.046,.05,.005,36)
                    torus("Machined",p+Y*(.054+.009*i),Y,.049,.0013,36)
                for k in [-1,1]:
                    q=p+Y*.029+Z*.047*k
                    cyl('Gunmetal',q,Z,.014,.004,16)
                    torus('Machined',q,Z,.014,.002,16,5)
                    cyl('Cast',p+Y*.084+X*.019*k,Z*.119+Y,.015,.002,18)
                cyl("Machined",p+Y*.085,Y,.016,.001,28)
    with group('Dome'):
        for j in range(4):
            for s in (-1,1):
                p=X*(j-1.5)*.126+Z*s*.067
                ball("Machined",p+Y*.085,(.041,.009,.041),24,5)
def valve_gear():
    with group('Camshaft'):
        cyl('Cast',(0,.034,0),X,.019,.578,24,.004)
        for i in range(5):
            p=V((-.248+i*.124,.034,0))
            cyl("Machined",p,X,.026,.024,26,.001)
            for s in [-1,1]:torus("Cast",p+X*s*.012,X,.024,.002,20)
        for i in range(16):
            p=V((-.25+(i//4)*.124+.029+(i%4)*.021,.034,0))
            normal=R("X",tau*i*.317)@Y
            cyl("Gunmetal",p+normal*.005,X,.024,.016,24,.001)
            for s in [-1,1]:cyl("Alloy",p+X*.0082*s+normal*.005,X,.022,.0011,21)
            p=V((-.232+i*.031,.026,.076))
            cyl("Machined",p,Y,.013,.052,18,.001)
            ring("Iron",p+Y*.022,Y,.006,.013,.005,16)
            cyl("Shadow",p+Y*.027,Y,.004,.001,12)
        for j in range(13):
            q=R('X',j*tau/13)
            box("Cast",V((.274,.033,0))+q@(Z*.021),(.025,.006,.009),0,q@R('Z',.45))
    with group('CylinderHead'):
        box("Cast",Y*.051,(.543,.102,.172),.012,radius=.022)
        box("Machined",Y*.102,(.541,.011,.169),.004,radius=.015)
        for i in range(4):
            p=Y*.108+X*((i-1.5)*.127)
            cyl("Iron",p,Y,.058,.002,36)
            torus("Alloy",p+Y*.001,Y,.058,.0013,29)
            for j in (-1,1):
                q=p+V((j*.0255,.002,0))
                r=.0235-j*.002
                cyl("Gunmetal",q,Y,r,.0035,24,.001)
                cyl("Alloy",q+Y*.002,Y,r*.89,.002,24,.0007)
                cyl("Cast",p+Z*j*.085-Y*.052,Z,.028,.006,20)
                cyl("Shadow",p+Z*j*.088-Y*.052,Z,.022,.006,20)
                for k in [-1,1]:
                    cyl('Shadow',p+V((j*.049,.001,k*.068)),Y,.0069,.0021,13)
                    torus('Iron',p+V((j*.049,.001,k*.068)),Y,.0073,.0008,12,4)
            cyl("Shadow",p+V((0,.001,-.031)),Y,.009,.003,14)
            torus("Brass",p+V((0,.002,-.031)),Y,.01,.0011,12,4)

def ignition():
    with group("Distributor"):
        cyl("Machined",Y*.066,Y,.013,.13,21,.004)
        cyl("Cast",Y*.112,Y,.026,.031,21,.006)
        cyl("Alloy",Y*.152,Y,.067,.062,28,.008)
        torus("Iron",Y*.181,Y,.066,.003,26)
        cyl("Bakelite",Y*.209,Y,.066,.063,31,.009)
        cyl("Bakelite",Y*.249,Y,.012,.044,12,.003)
        cyl("Brass",Y*.269,Y,.008,.005,14,.002)
        for j in range(8):
            q=R("Y",tau*j/8)
            p=Y*.238+q@(Z*.047)
            cyl("Bakelite",p,Y,.012,.047,14,.002)
            cyl("Brass",p+Y*.022,Y,.007,.007,12,.001)
            cyl("Iron",p+Y*.026,Y,.004,.001,12)
            box("Bakelite",p-Y*.013,(.015,.031,.029),.002,q)
        for s in [-1,1]:
            box('Alloy',V((.066*s,.175,0)),(.009,.058,.02),.003)
            cyl('Iron',V((.069*s,.151,0)),X,.006,.015,12)
        lathe('Machined',(0,.152,.085),Z,[(-.024,.013),(-.02,.029),(.007,.033),(.012,.036),(.017,.032),(.027,.015),(.037,.005),(.054,.004)],25)
        torus('Alloy',(0,.152,.095),Z,.035,.003,27)
    for slot in [4,6,8]:
        with group("Plugs"+str(slot)):
            for j in range(slot):
                p=X*(j-(slot-1)*.5)*.029+Y*.011
                cyl("Machined",p,Z,.011,.024,6,soft=False)
                cyl("Gunmetal",p-Z*.017,Z,.009,.016,16)
                for k in range(8):torus('Alloy',p-Z*(.012+k*.0016),Z,.0087,.001,16,5)
                cyl("Ivory",p-Z*.026,Z,.0037,.006,12)
                cylinder_end=p-Z*.031
                line("Alloy",p-Z*.023+Y*.006,cylinder_end+Y*.006,.0018)
                line("Alloy",cylinder_end+Y*.006,cylinder_end,.0018)
                cyl("Ceramic",p+Z*.024,Z,.007,.031,16,.0019)
                for k in range(5):torus("Ceramic",p+Z*(.024+k*.003),Z,.0068,.0014,18,5)
                cyl("Brass",p+Z*.043,Z,.0033,.013,12,.001)
                cyl("Machined",p+Z*.048,Z,.0048,.009,12,.002)
                for k in range(2):torus("Bleu",p+Z*(.015+k*.003),Z,.007,.0008,14,4)
def gears():
    with group("RearGear"):
        q=V((-.053,.024,0))
        ring("Gunmetal",q,Y,.07,.105,.035)
        ring("Machined",q+Y*.021,Y,.074,.094,.008)
        for j in range(41):
            rot=R("Y",j*tau/41)
            box('Cast',q+Y*.031+rot@(Z*.1),(.008,.022,.03),.001,rot@R("Y",-.524)@R("X",-.321))
        for j in range(10):
            rot=R('Y',j*tau/10)
            p=q+rot@(Z*.079)+Y*.025
            cyl("Shadow",p,Y,.005,.002,9)
            torus("Iron",p,Y,.006,.0009,14,4)
        p=V((.11,.045,0))
        cyl("Alloy",p,Z,.019,.221,16,.004)
        cyl("Nickel",p+Z*.016,Z,.026,.025,19,.003)
        for j in range(10):
            rot=R("Z",j*tau/10)
            box("Cast",p-Z*.074+rot@(Y*.032),(.014,.014,.051),.003,rot@R('Y',.298))
        cyl('Gunmetal',p-Z*.074,Z,.031,.051,22,.004)
    with group('Carrier'):
        cyl("Cast",Y*.089,Y,.086,.106,24,.008)
        ring("Iron",Y*.061,Y,.061,.12,.017,36)
        cyl("Gunmetal",Y*.079,Y,.042,.158,20,.006)
        ring("Machined",Y*.144,Y,.019,.039,.066,28)
        cyl("Shadow",Y*.16,Y,.021,.004,20)
        for j in range(12):
            rot=R('Y',j*tau/12)
            screw("Alloy",Y*.069+rot@(Z*.103),Y,.008,.012)
            box("Cast",Y*.143+rot@(Z*.059),(.012,.033,.063),.004,rot@R("X",.231))
            for k in range(2):
                rot2=R('Y',(j*2+k)*tau/24)
                box("Nickel",Y*.164+rot2@(Z*.041),(.007,.022,.009),0,rot2)
def chassis():
    with group('Shocks'):
        for s in [-1,1]:
            p=V((0,.041,.059*s))
            cyl("Enamel",p-X*.069,X,.032,.261,18,.004)
            cyl("Chrome",p+X*.127,X,.013,.157,19,.002)
            for k in range(3):torus("Copperplate",p+X*(.025+.009*k),X,.031,.0025,20,5)
            for j in (-1,1):
                q=p+X*.213*j
                cyl("Iron",q,Y,.036,.054,18,.005)
                cyl("Rubber",q,Y,.029,.061,19,.003)
                ring("Alloy",q,Y,.008,.014,.071,19)
    with group('Springs'):
        for s in [-1,1]:
            p=Z*(s*.109)+Y*.093
            pipe('Cast',[p+V((t*.00639-.177,.078*cos(t),.078*sin(t))) for t in rng(0,18*pi,189)],.012,9)
    with group('Links'):
        for s in [-1,1]:
            p=Z*(s*.103)+Y*.049
            line("Iron",p-X*.354,p+X*.354,.027)
            for a in (-1,1):
                q=p+X*a*.359
                cyl('Cast',q,Z,.047,.096,16,.008)
                cyl('Black',q,Z,.038,.105,20,.006)
                cyl('Alloy',q,Z,.019,.11,17,.003)
def extras():
    with group('SocketRail'):
        box("Alloy",Y*.009,(.285,.015,.041),.003)
        for j in range(9):
            p=X*(-.117+j*.029)+Y*.014
            r=.008+j*.001
            cyl('Nickel',p+Y*.021,Y,r,.041,22,.001)
            torus("Alloy",p+Y*.031,Y,r,.0009,17,5)
            cyl("Black",p+Y*.042,Y,r*.74,.002,6,soft=False)
            torus("Polish",p+Y*.041,Y,r*.88,.001,14,5)
    with group('Ratchet'):
        cyl("Chrome",Y*.019,X,.009,.302,14,.003)
        cyl("Nickel",Y*.019+X*.098,X,.015,.127,15,.002)
        for i in range(20):
            torus('Alloy',Y*.019+X*(.048+.005*i),X,.015,.0007,12,4)
        cyl("Machined",Y*.017-X*.143,Y,.027,.018,26,.004)
        cyl("Iron",Y*.031-X*.143,Y,.018,.011,19,.003)
        box("Nickel",Y*.04-X*.143,(.012,.01,.012),.001)
if __name__=='__main__':
    clear()
    clutch_disc('StreetPlate')
    clutch_disc('RacePlate',True)
    converter()
    piston_set()
    valve_gear()
    ignition()
    gears()
    chassis()
    extras()
    finish('LooseParts')
