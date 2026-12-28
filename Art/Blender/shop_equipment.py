"""Period tools and personal effects. Each group sits on its own pivot.
All coordinates in metres, +Y up, fronts along +Z. Place in GarageDetails.cs.
"""
import coachwork
from coachwork import *
PALETTE.update({
    'Porcelain':('fff1d4',.12,.28),'Cherry':('a31f1c',.38,.32),
    'Seafoam':('57a99d',.27,.334),'Indigo':('244969',.42,.35),
    'Enamel':('e99a26',.24,.33),'Sage':('67725a',.28,.34),'Leather':('683827',.04,.62),
    'Hose':('211f1c',.05,.53),'Paper':('f1deac',0,.82),'Silver':('c3bbae',.63,.298),
    'Cabinet':('285a7e',.52,.37),'Plug':('d5c698',.09,.43),'RubberGrip':('262426',0,.73),
    'Bottle':('255a38',.08,.127),'Badge':('8f1d1b',.13,.24),'Cloth':('943931',0,.94),
    'Cream':('e6c485',.08,.49),'Cork':('96613e',0,.87),'BlueWall':('427286',.32,.386)})
def dial(c,r,hand=1.3,case='Shadow',divs=13):
    p=V(c)
    cyl(case,p,Z,r,.033,28,.004)
    cyl("Ivory",p+Z*.018,Z,r*.9,.006,28)
    torus("Nickel",p+Z*.021,Z,r*.9,r*.041,28,6)
    for a in rng(-2.34,2.34,divs-1):
        d=V((sin(a),cos(a),0))
        line("Black",p+d*(r*.61)+Z*.022,p+d*(r*.78)+Z*.022,r*.024,4)
    line('Ruby',p+Z*.023,p+Z*.023+V((sin(hand),cos(hand),0))*r*.76,r*.047,6)
    cyl('Shadow',p+Z*.024,Z,r*.094,.004,10)
def loop(c,radius,mat,wire=0.013,turns=4,sag=.29):
    p=V(c)
    path=[]
    for t in rng(0,tau*turns,turns*28):
        u=t/tau
        path.append(p+V((radius*sin(t)+.012*cos(u*3),(radius+sag*.5)*(cos(t)-1)+.011*sin(u*7),.022*u+.006*cos(t+u*2))))
    pipe(mat,path,wire,6)
    end=path[-1]
    hose(mat,[end,end+V((radius,.026,.103)),end+V((radius+.087,-.173,.146)),end+V((radius+.081,-.4,.159))],wire,6)
    cyl('Brass',end+V((radius+.081,-.418,.159)),Y,wire*1.5,.063,6)
def workshop_clock():
    with group("Clock"):
        p=Y*.3
        lathe('Cherry',p,Z,[(-.056,.278),(-.044,.303),(.012,.302),(.039,.299),(.06,.283),(.072,.251)],56,caps=False)
        torus('Silver',p+Z*.067,Z,.249,.009,55,6)
        cyl('Ivory',p+Z*.063,Z,.245,.012,56)
        for i in range(60):
            a=-i*tau/60
            d=R('Z',a)@Y
            box('Black',p+d*.224+Z*.071,(.007 if i%5==0 else .0026,.026 if i%5==0 else .013,.003),rot=R('Z',a))
        for hand,length,width,depth,m in [('ClockHour',.123,.024,.078,'Black'),('ClockMinute',.198,.013,.083,'Black'),('ClockSecond',.217,.004,.088,'Red')]:
            with group(hand,p+Z*depth,'Clock'):
                box(m,p+Y*(length*.422)+Z*depth,(width,length*1.176,.004))
        cyl('Brass',p+Z*.094,Z,.016,.01,20,.002)
def desk_fan():
    # Enamel pedestal, oscillating gearbox, spun guard and swept metal blades.
    p=V((0,.281,0))
    with group('DeskFan'):
        lathe('RubberGrip',O,Y,[(0,.097),(.009,.104),(.013,.104)])
        lathe('Seafoam',O,Y,[(.011,.104),(.017,.107),(.035,.101),(.048,.083),(.058,.046),(.069,.039),(.118,.029),(.161,.033),(.181,.038)])
        torus('Silver',Y*.022,Y,.104,.0026)
        cyl('Silver',Y*.181,Y,.032,.029,22,.003)
        cyl('Bakelite',V((0,.044,.081)),Y,.014,.025,14,.002)
        box('Ivory',(0,.057,.086),(.003,.001,.012))
    with group('FanHead',p,'DeskFan'):
        cyl('Seafoam',Y*.206,Y,.037,.038,22,.003)
        lathe('Seafoam',p,Z,[(-.153,.018),(-.15,.038),(-.132,.058),(-.115,.067),(-.092,.069),(-.019,.069),(.002,.06),(.013,.034)],28)
        for z in [-.108,-.092,-.029]:
            torus('Silver',p+Z*z,Z,.068,.0024)
        for i in range(14):
            r=R('Z',tau*i/14)
            box('Iron',p+r@Y*.065-Z*.117,(.008,.003,.021),.001,rot=r)
        cyl('Bakelite',p+V((0,.077,-.096)),Y,.009,.023,14,.002)
        cyl('Brass',p+Z*.027,Z,.011,.043,16)
        for z,r in [(.008,.184),(.045,.187),(.081,.184),(.096,.14),(.103,.093),(.109,.044)]:
            torus('Silver',p+Z*z,Z,r,.0031 if r>.16 else .0022,44,5)
        for i in range(12):
            d=R('Z',i*tau/12)@Y
            pipe('Silver',[p+d*r+Z*z for r,z in [(.061,-.019),(.173,.001),(.184,.008),(.187,.045),(.184,.081),(.14,.096),(.093,.103),(.025,.111)]],.0023,6)
        cyl('Seafoam',p+Z*.109,Z,.035,.015,28,.004)
        torus('Brass',p+Z*.115,Z,.032,.0021,28,6)
        for s in [-1,1]:
            line('Ivory',p+V((s*.019,.012,.118)),p+V((0,-.012,.118)),.0028)
            line('Ivory',p+V((s*.018,.003,.118)),p+V((0,-.018,.118)),.0015)
    hub=p+Z*.045
    with group('FanBlades',hub,'FanHead'):
        cyl('Indigo',hub,Z,.036,.05,24,.006)
        for i in range(4):
            spin=R('Z',i*tau/4)
            rows=[]
            # The leading and trailing edges change pitch toward the rounded tip.
            for radius,offset,width,pitch in [(.019,0,.009,.011),(.054,.002,.029,.023),(.098,.01,.046,.024),(.128,.022,.05,.022),(.146,.031,.039,.015),(.154,.038,.023,.009),(.155,.044,.003,.001)]:
                rows.append([hub+spin@V((offset+width*t,radius,pitch*t-.004*t*t)) for t in (-1,-.5,0,.5,1)])
            for sign in [1,-1]:
                grid('Indigo',[[p+Z*(.0008*sign) for p in row] for row in rows],Z*sign)


def radio():
    with group("Radio"):
        box('Leather',(0,.164,0),(.517,.29,.197),.017,radius=.028)
        box('Porcelain',(0,.16,.096),(.494,.259,.018),.005,radius=.019)
        box('Iron',(-.074,.157,.108),(.306,.216,.009),.003,radius=.016)
        for i in range(14):
            box('Cream',(-.074,.062+i*.0146,.116),(.297,.006,.008),.001)
        box('Bakelite',(.156,.218,.109),(.13,.083,.013),.005)
        box('Sage',(.156,.218,.118),(.122,.062,.004))
        for i in range(18):
            box('Ivory',(.102+i*.0063,.237,.122),(.0014,.012 if i%3 else .021,.002))
        box('Red',(.184,.22,.125),(.0032,.054,.002))
        for s in (-1,1):
            p=V((.154+s*.036,.092,.126))
            cyl('Bakelite',p,Z,.03,.039,18,.003)
            cyl('Silver',p+Z*.021,Z,.021,.006,18,.001)
            box("Ivory",p+V((-.007,.018,.025)),(.003,.013,.003),rot=R('Z',.31))
            for z in [-.071,.069]:box('RubberGrip',(s*.199,.014,z),(.056,.029,.029),.003)
        box('Cream',(0,.309,0),(.322,.012,.052),.004)
        line('Silver',(.171,.305,-.036),(.281,.728,-.081),.003)
        ball('Silver',(.281,.728,-.081),.007)
def locker():
    with group("Locker"):
        box('Cabinet',(0,1.,0),(.914,1.791,.5),.014)
        for s in (-1,1):
            for z in [-.207,.207]:box('Iron',(s*.412,.069,z),(.066,.14,.064),.005)
            x=s*.222
            box('Shadow',(x,1,.252),(.441,1.746,.01))
            box('BlueWall' if s==1 else 'Cabinet',(x,1,.26),(.431,1.733,.015),.005)
            for base in [.245,1.517]:
                for k in range(6):
                    box('Shadow',(x,base+k*.041,.269),(.213,.021,.003))
                    box('Cabinet',(x,base+k*.041+.009,.275),(.225,.022,.026),.004,rot=R('X',-.43))
            box('Silver',(x,1.786,.274),(.113,.046,.009),.003)
            box('Paper',(x,1.786,.28),(.1,.026,.003))
            box('Silver',(x-.163,.993,.274),(.049,.204,.018),.007)
            box('Iron',(x-.163,.993,.286),(.028,.086,.016),.004)
            box('Silver',(x-.163,.985,.297),(.042,.026,.036),.003)
            torus('Silver',(x-.163,.943,.308),Z,.021,.0047,16,6)
            box('Brass',(x-.163,.912,.308),(.046,.048,.017),.004)
            for h in (.34,.9,1.575):cyl('Iron',(x+.216,h,.277),Y,.011,.073,9)
def torch():
    with group('Welder'):
        box('Cherry',(0,.136,0),(.574,.055,.36),.013)
        for s in [-1,1]:
            cyl('Hose',(s*.313,.136,-.12),X,.135,.055,26,.017)
            cyl('Alloy',(s*.313,.136,-.12),X,.094,.06,26,.009)
            screw('Iron',(s*.347,.136,-.12),X*s,.018,.029)
            box("Cherry",(s*.252,.081,.141),(.046,.162,.048))
            line('Cherry',(s*.199,.17,-.157),(s*.199,1.374,-.269),.018)
        hose("Cherry",[(-.199,1.374,-.269),(-.176,1.413,-.274),(0,1.424,-.276),(.176,1.413,-.274),(.199,1.374,-.269)],.018)
        box('Cherry',(0,.734,-.133),(.51,.118,.054))
        for s,h,color in [(-1,1.538,'Sage'),(1,1.171,'Oxide')]:
            x=s*.131
            lathe(color,(x,0,0),Y,[(.16,.114),(.174,.118),(.212,.118),(h-.13,.116),(h-.098,.113),(h-.061,.103),(h-.026,.079),(h-.013,.031),(h,.028)],24)
            for y in [.214,.641,.724,h-.111]:cyl('Brass' if y==.641 else 'Black',(x,y,0),Y,.118,.011,24)
            cyl('Brass',(x,h+.047,0),Y,.026,.103,12)
            cyl('Nickel',(x,h+.094,0),Y,.056,.016,10)
            cyl('Brass',(x,h+.054,.036),Z,.022,.144,14)
            dial((x,h+.057,.115),.052)
            dial((x+.086*s,h+.035,.055),.045,-.98)
            hose("Hose" if s==-1 else "Red",[(x,h+.053,.065),(.338*s,h-.071,.108),(.371*s,.976,.2),(.339*s,.342,.221),(.154*s,.215,.27),(.199*s,.663,.219)],.01)
        loop((0,1.156,.172),.197,'Hose',.012,4,.25)
        line('Brass',(.193,.726,.22),(.214,1.069,.234),.017)
        hose('Silver',[(.214,1.069,.234),(.242,1.147,.241),(.197,1.203,.289)],.009)
def compressor():
    with group("Compressor"):
        lathe("Seafoam",(0,.324,0),X,[(-.597,.067),(-.578,.154),(-.532,.208),(-.448,.242),(-.406,.247),(.406,.247),(.448,.242),(.532,.208),(.578,.154),(.597,.067)],26)
        for x in [-.421,.421]:
            torus('Sage',(x,.324,0),X,.245,.008,27,6)
            box('Iron',(x,.104,0),(.046,.165,.418),.004)
            for s in (-1,1):cyl('Black',(x,.069,s*.204),Z,.07,.044,15,.006)
        box("Iron",(0,.567,0),(.779,.045,.288),.006)
        cyl('Shadow',(.193,.709,-.039),Z,.129,.296,23,.009)
        for i in range(5):cyl('Satin',(.193,.709,.054*i-.176),Z,.133,.012,24)
        cyl("Iron",(.193,.709,.159),Z,.046,.051,16)
        cyl("Iron",(-.24,.696,.014),Z,.118,.236,17,.009)
        for s in [-1,1]:
            a=V((-.24,.71,0));d=V((s*.479,.879,0))
            cyl('Alloy',a+d*.156,d,.067,.206,13)
            for j in range(6):cyl('Black',a+d*(.135+j*.019),d,.081,.009,13)
            cyl('Nickel',a+d*.258,d,.084,.036,13)
            hose('Copper',[a+d*.264,a+d*.318,V((-.268+s*.235,.854,-.147)),(-.471,.459,-.11)],.015)
        torus('Red',(-.24,.731,.17),Z,.152,.015)
        for a in rng(0,tau,7)[:-1]:
            line('Red',(-.24,.731,.17),(-.24+.15*sin(a),.731+.15*cos(a),.17),.011,6)
        for s in [-1,1]:
            line('Hose',(-.218,.731+s*.161,.17),(.204,.709+s*.046,.17),.011)
        box('Brass',(.5,.585,.04),(.08,.093,.071),.007)
        dial((.493,.683,.079),.066,.768)
        box('Badge',(0,.326,.246),(.358,.111,.01),.004,radius=.032)
        hose("Hose",[(.519,.6,0),(.732,.423,0),(.812,.057,.013),(.91,.013,.259),(1.027,.014,.375),(1.144,.026,.108),(1.149,.393,-.18)],.011)

def smalls():
    with group("Vise"):
        cyl('Iron',(0,.026,0),Y,.117,.052,18,.009)
        cyl('BlueWall',(0,.081,0),Y,.088,.069,16,.008)
        box('BlueWall',(0,.136,.006),(.139,.097,.288),.016)
        for z in [-.043,.126]:
            box('Cabinet',(0,.204,z),(.144,.113,.071),.012)
            box('Nickel',(0,.261,z),(.181,.075,.089),.005)
        cyl('Silver',(0,.139,.19),Z,.034,.167,16,.004)
        line('Silver',(-.052,.021,.248),(.079,.34,.248),.009)
        for a in [(-.052,.021,.248),(.079,.34,.248)]:ball('Nickel',a,.024)
    with group("AirReel"):
        box("Iron",(0,-.074,0),(.201,.088,.083),.007)
        loop((0,0,.049),.19,"Oxide",.014,5,.352)
        cyl('Iron',(0,-.063,.119),Z,.046,.236,16)
        cyl('Silver',(0,-.063,.233),Z,.08,.021,19)
    with group("Cord"):
        box("Iron",(0,-.077,0),(.152,.088,.083),.007)
        loop((0,0,.047),.147,"Hose",.011,6,.25)
        cyl('Nickel',(0,-.059,.127),Z,.027,.184,16)
    with group("Bottle"):
        lathe("Bottle",O,Y,[(0,.03),(.004,.033),(.021,.032),(.134,.031),(.151,.028),(.166,.022),(.18,.016),(.212,.012),(.221,.014),(.226,.014),(.231,.011)],17)
        cyl("Badge",(0,.088,0),Y,.032,.057,18)
        for y in [.065,.109]:torus("Ivory",(0,y,0),Y,.032,.0016,16,4)
        cyl("Cherry",(0,.233,0),Y,.015,.007,15)
    with group("FireBottle"):
        lathe("Cherry",O,Y,[(0,.083),(.009,.087),(.407,.087),(.441,.081),(.466,.067),(.482,.042),(.49,.026)],22)
        cyl("Porcelain",(0,.245,0),Y,.088,.195,22)
        cyl("Iron",(0,.508,0),Y,.024,.062,11)
        box("Black",(.041,.54,0),(.159,.018,.034),.002)
        box("Cherry",(.041,.565,0),(.159,.015,.025),.002,R('Z',.18))
        hose("Hose",[(-.012,.526,0),(-.129,.516,0),(-.118,.311,.047),(-.104,.203,.067)],.013)
        dial((0,.496,.003),.031,.211)
    with group("Jack"):
        for s in [-1,1]:
            box("Cherry",(s*.115,.102,0),(.041,.113,.582),.012)
            for z in [-.232,.232]:
                cyl("Iron",(s*.151,.059,z),X,.059,.051,14,.011)
                screw("Silver",(s*.186,.059,z),X*s)
            for z in [-.15,.122]:screw("Nickel",(s*.132,.114,z),X*s,.019,.015)
        box('Black',(0,.072,0),(.194,.033,.481))
        cyl("Silver",(0,.137,.086),Z,.038,.354,18)
        box("Cherry",(0,.143,-.133),(.139,.074,.312),.009,R("X",.391))
        cyl("Iron",(0,.208,-.262),Y,.078,.031,18,.005)
        line("Iron",(0,.136,.25),(0,.961,.597),.019)
        line("Hose",(0,.745,.51),(0,.968,.599),.027)
    with group("Rag"):
        grid("Cloth",[[V((x,.016+.011*cos(z*24+x*63)+.006*sin(x*92+z*17)-.158*smooth((z-.057)/.076),min(z,.095)+.044*max(0,z)*cos(x*49))) for x in rng(-.136,.136,19)] for z in rng(-.165,.144,14)],Y)
    with group("Drill"):
        box("Seafoam",(0,.099,0),(.061,.179,.074),.007,R("X",.211))
        cyl("Seafoam",(0,.185,0),Z,.062,.186,21,.012)
        cyl("Nickel",(0,.185,.099),Z,.054,.057,16,.008)
        cyl("Black",(0,.185,.153),Z,.032,.071,14)
        line("Silver",(0,.185,.159),(0,.185,.251),.005)
        hose('Hose',[(0,.03,0),(.044,.005,-.054),(.13,.01,-.084),(.218,.009,.038),(.235,.01,.166)],.006)
    with group("Trophy"):
        box("Black",(0,.039,0),(.168,.078,.126),.009)
        box("Brass",(0,.039,.063),(.107,.043,.004),.002)
        lathe("Brass",O,Y,[(.077,.063),(.092,.062),(.099,.029),(.124,.019),(.198,.014),(.205,.038),(.229,.062),(.253,.083),(.328,.087),(.331,.092),(.339,.092),(.34,.079),(.26,.071),(.232,.05),(.22,.01)],24)
        for s in [-1,1]:hose('Brass',[(s*.079,.304,0),(s*.123,.317,0),(s*.11,.273,0),(s*.058,.215,0),(s*.062,.192,0)],.006)
    with group("Clipboard"):
        box('Leather',(0,.193,0),(.281,.385,.018),.004,radius=.012)
        box('Paper',(0,.191,.012),(.256,.354,.014),.003)
        box("Nickel",(0,.363,.025),(.152,.049,.028),.004)
        for i in range(11):
            box('Sage',(0,.062+i*.021,.019),(.219,.0015,.001))
        torus('Iron',(0,.387,0),Z,.022,.004,12,6)

def telephone():
    PALETTE['Olive']=('495039',.09,.229)
    with group('Rotary'):
        box('Seal',(0,.01,0),(.201,.214,.02),.006,R('X',pi/2),.045,5)
        row=[]
        for y,w,l,offset in ((.014,.201,.222,0),(.019,.215,.231,0),(.036,.211,.226,0),(.063,.202,.213,-.002),(.109,.188,.109,-.04),(.117,.169,.081,-.061)):
            row.append([V((x,y,offset-z)) for x,z in rect(w,l,.029,6)])
        grid('Olive',row,loop=True)
        plate("Olive",row[-1],Y)
        dial_axis=V((0,.838,.546)).normalized()
        base=V((0,.081,.038))
        u,v,w=basis(dial_axis)
        cyl('Black',base,w,.072,.015,40,.004)
        cyl('Ivory',base+w*.01,w,.069,.009,40,.003)
        cyl('Olive',base+w*.015,w,.056,.007,40,.002)
        torus("Nickel",base+w*.02,w,.064,.0021,40)
        torus("Black",base+w*.017,w,.029,.0034,36)
        cyl("Paper",base+w*.021,w,.023,.004,32)
        for j in range(10):
            a=pi*.47+j*.5
            p=base+w*.0191+(u*cos(a)+v*sin(a))*.044
            cyl("Shadow",p,w,.0089,.002,12)
            cyl("Cream",p+w*.001,w,.0068,.001,12)
            cyl("Black",p+w*.002,w,.0015,.001,8)
        line("Chrome",base+w*.024+u*.014,base+w*.024+u*.064,.003,7)
        for s in [-1,1]:
            box("Olive",(s*.069,.122,-.068),(.026,.034,.074),.009)
            for t in [-1,1]:ball('Olive',(s*.069,.14,-.068+t*.034),(.016,.03,.013))
        hose('Olive',[(-.126,.133,-.066),(-.096,.156,-.06),(-.069,.16,-.057),(0,.158,-.059),(.069,.16,-.057),(.096,.156,-.06),(.126,.133,-.066)],.021,14,6)
        for s in [-1,1]:
            n=V((-s*.195,-1,.14)).normalized()
            p=V((s*.122,.142,-.061))
            lathe("Olive",p,n,[(-.022,.014),(-.018,.025),(-.01,.034),(.012,.039),(.034,.046),(.042,.043)],28)
            torus("Black",p+n*.025,n,.043,.0018,28)
            u,v,w=basis(n)
            for j in range(9):cyl("Shadow",p+n*.042+(u*cos(tau*j/9)+v*sin(tau*j/9))*.019,n,.0021,.002,6)
        hose("Black",[(.136,.137,-.06),(.173,.14,-.055),(.181,.087,-.036),(.15,.009,.019)],.003,7)
        pipe("Black",[(.15+.009*cos(t),.012+.009*sin(t),.019+t*.00094) for t in rng(0,tau*23,230)],.0021,6)
        hose("Black",[(.159,.012,.155),(.141,.007,.18),(.114,.006,.129),(.101,.043,.012)],.0032,7)
def instruments():
    with group("Tester"):
        box("Seafoam",(0,.168,0),(.485,.336,.14),.012,radius=.046,steps=5)
        box("Black",(0,.165,.072),(.443,.291,.015),.006,radius=.023)
        box("Paper",(0,.21,.081),(.389,.162,.009),.003,radius=.019)
        center=V((0,.148,.092))
        for j in range(31):
            a=-1.17+j*2.34/30
            def point(r):return center+V((1.44*r*sin(a),r*cos(a),0))
            p=point(.124)
            line("Cherry" if j>24 else 'Black',p,point(.102 if j%5==0 else .116),.0015 if j%5==0 else .001,5)
            if j>0:line("Cherry" if j>24 else 'Black',prev,p,.0012,4)
            prev=p
        line('Cherry',center,center+V((-.126,.085,0)),.0029,6)
        cyl('Iron',center,Z,.011,.009,14)
        for j in [-1,0,1]:
            p=V((j*.141,.083,.094))
            cyl("Silver",p,Z,.031,.022,18,.006)
            cyl("Bakelite",p+Z*.017,Z,.026,.034,20,.003)
            line('Cream',p+Z*.034,p+Z*.034+V((.01,.018,0)),.0016,5)
        for s in [-1,1]:
            p=V((s*.211,.056,.076))
            color='Cherry' if s<0 else 'Hose'
            cyl(color,p,Z,.013,.043,12)
            hose(color,[p+Z*.017,p+Z*.061,p+V((s*.088,-.167,.007)),p+V((s*.151,-.31,.035)),p+V((s*.137,-.084,.053)),p+V((s*.06,.091,.002))],.0056,7)
            line('Iron',p+V((s*.06,.091,.002)),p+V((s*.067,.171,.002)),.012,6)
            line("Silver",p+V((s*.067,.171,.002)),p+V((s*.069,.204,.002)),.005,7)
        hose("Black",[(-.159,.324,0),(-.143,.391,0),(0,.396,0),(.15,.39,0),(.159,.324,0)],.012,8)
    with group('DropLight'):
        cyl('Black',(0,.16,0),Y,.043,.145,22,.007)
        cyl('Hose',(0,.056,0),Y,.026,.123,16,.009)
        cyl('Iron',(0,.23,0),Y,.046,.03,22)
        ball('Ceramic',(0,.299,0),(.043,.065,.043),16)
        for i in range(10):
            a=i*tau/10
            radial=V((cos(a),0,sin(a)))
            hose("Silver",[Y*.206+radial*.038,Y*.264+radial*.061,Y*.327+radial*.061,Y*.358+radial*.052,Y*.371+radial*.016],.0026,5,3)
        for h in [.279,.335]:torus("Silver",Y*h,Y,.06,.0027,22,5)
        hose("Iron",[(0,.367,0),(0,.414,0),(-.024,.433,0),(-.045,.421,0),(-.045,.398,0)],.005,7)
def stand():
    with group("MotorStand"):
        for s in (-1,1):
            line('Cherry',(.331*s,.138,-.465),(.331*s,.138,.565),.043,6)
            box("Cherry",(.331*s,.151,-.464),(.126,.093,.159),.007)
            for d in [-.449,.503]:
                p=V((.331*s,.064,d))
                cyl("Black",p,X,.059,.047,18,.006)
                cyl("Silver",p,X,.037,.071,14,.008)
                for a in [-1,1]:box("Iron",p+V((a*.032,.042,0)),(.009,.089,.026))
        for z in [-.429,-.096]:box("Cherry",(0,.136,z),(.732,.077,.079),.009)
        box('Cherry',(0,.533,-.429),(.118,.807,.106),.014)
        cyl('Cherry',(0,.886,-.426),Z,.087,.253,18,.011)
        cyl('Iron',(0,.886,-.282),Z,.054,.128,18)
        line("Silver",(-.279,.859,-.583),(.274,.914,-.583),.014,8)
        for s in [-1,1]:
            line('Iron',(0,.883,-.252),(.197*s,.989,-.257),.04,7)
            line('Iron',(0,.885,-.25),(.197*s,.714,-.258),.04,7)
            line('Cherry',(.257*s,.127,-.106),(0,.525,-.435),.032,6)
def spray():
    with group('SprayGun'):
        box("BlueWall",(0,.111,0),(.038,.14,.063),.009,R('X',-.322))
        cyl("Alloy",(0,.186,0),Z,.034,.152,19,.006)
        cyl("Brass",(0,.186,.085),Z,.027,.064,12,.004)
        cyl('Iron',(0,.186,.12),Z,.011,.023,9)
        cyl("Nickel",(0,.169,.049),Y,.013,.061,9)
        line("Silver",(0,.174,.037),(0,.084,.037),.007,7)
        cyl("Silver",(0,.069,.119),Y,.061,.132,18,.009)
        cyl("Iron",(0,.135,.119),Y,.064,.014,19,.006)
        line("Brass",(0,.143,.119),(0,.159,.055),.009,7)
        cyl('Brass',(0,.028,.009),Y,.014,.041,6)
clear()
def daily_use():
    with group("PegTools"):
        def hook(p):
            line("Nickel",p-Z*.045,p+Z*.021,.005,7)
            line("Nickel",p+Z*.02,p+Z*.021+Y*.019,.004,7)
        # Combination spanners with split jaws, recessed shanks and 12-point rings.
        for j in range(10):
            p=X*(.107*j)
            size=1-.047*j
            l=.389*size
            hook(p)
            lathe("Polish",p+Y*.012*size,Z,[(-.009,.022),(-.007,.029),(.005,.029),(.009,.026),(.009,.019),(.006,.017),(-.009,.018),(-.009,.022)] if j<3 else [(-.008,.018),(-.006,.025),(.006,.025),(.008,.017),(.006,.014),(-.008,.014),(-.008,.018)],22,caps=False)
            for i in range(12):
                q=R('Z',i*tau/12)
                box("Nickel",p+Y*.012*size+q@X*(.0175 if j<3 else .014),(.006,.004,.013),.001,q)
            box("Satin",p-Y*(l*.51),(.031*size,l,.013*size),.004*size)
            box("Nickel",p-Y*(l*.49)+Z*.006*size,(.016*size,l*.697,.003*size),.001*size)
            for d in (-1,1):
                r=R("Z",.229)
                root=p-Y*l
                path=[V((x*d,y,0)) for x,y in [(0,.017),(.022,.011),(.034,-.007),(.031,-.038)]]
                hose("Polish",[root+r@(v*size) for v in path],.0105*size,9)
        for j in range(2):
            p=X*(1.104+.14*j)-Y*.076
            color="Cherry" if j==0 else "Enamel"
            hook(p+Y*.018)
            for d in (-1,1):
                jaw=R('Z',d*.137)
                line("Iron",p,p+V((.011*d,.067+.043*j,0)),.009,6)
                q=p+V((.035*d,-.107,.002*d))
                line("Silver",p,q,.012,8)
                box(color,q+V((.009*d,-.041,0)),(.026,.16,.026),.009,jaw)
            cyl("Iron",p,Z,.027,.032,16,.004)
            screw("Nickel",p+Z*.019,Z,.009,.004)
        for j in range(3):
            p=V((1.383+.106*j,-.141,0))
            hook(p-X*.016);hook(p+X*.016)
            line("Polish",p,p-Y*(.19+.016*j),.006,8)
            cyl("Black",p+Y*.006,Y,.021,.023,16,.002)
            cyl("Cherry" if j!=1 else "Enamel",p+Y*.076,Y,.024,.124,10,.007)
            for k in range(6):
                u=R("Y",tau*k/6)@X*.023
                line("Badge" if j!=1 else "Cork",p+u+Y*.048,p+u+Y*.116,.002,6)
        hammer=X*1.295-Y*.474
        cyl("Cork",hammer,X,.019,.411,14,.005)
        line("Leather",hammer-X*.183,hammer-X*.046,.022,12)
        lathe("Iron",hammer+X*.151,Y,[(-.078,.032),(-.06,.034),(-.039,.021),(-.027,.032),(.029,.03),(.041,.017),(.053,.022)],16)
        ball("Nickel",hammer+X*.151+Y*.056,(.023,.022,.024))
        for p in [hammer-X*.113,hammer+X*.074]:hook(p-Y*.021)
        offset=X*.774-Y*.478
        for i in range(3):
            p=offset+X*i*.088
            hook(p)
            lathe("Seal" if i==1 else "Ivory",p+Y*.02,Z,[(-.012,.032),(-.011,.039),(.012,.039),(.012,.024),(-.012,.024),(-.012,.032)],22,caps=False)
    # Upholstered service stool, chrome-plated tubular legs and a welded foot ring.
    with group("Stool"):
        for k in range(4):
            q=R('Y',pi*k/2+pi*.25)
            a=q@(X*.235)
            cyl("Seal",a+Y*.018,Y,.021,.036,13,.003)
            hose("Polish",[a+Y*.022,q@V((.196,.282,0)),q@V((.145,.535,0)),q@V((.101,.591,0))],.012,10)
        torus("Polish",Y*.24,Y,.205,.012,32)
        cyl("Black",Y*.589,Y,.171,.024,24,.006)
        cyl("Silver",Y*.603,Y,.183,.017,32,.004)
        lathe('Cherry',O,Y,[(.611,.177),(.617,.185),(.646,.185),(.668,.176),(.677,.16),(.679,.03)],36)
        torus("Cream",Y*.659,Y,.181,.003,36,7)
        for j in range(-3,4):
            b=.041*j
            d=sqrt(.154**2-b*b)
            line("Badge",(-d,.677,b),(d,.677,b),.0013,6)
    # Steel lunch pail, wire bail and a vacuum flask with a ribbed cup.
    with group("Pail"):
        box("Sage",(0,.071,0),(.302,.134,.151),.013)
        box("Silver",(0,.136,0),(.305,.008,.152),.003)
        box("Sage",(0,.172,0),(.306,.074,.156),.032,radius=.033)
        for sign in (-1,1):
            box("Silver",(sign*.092,.126,.08),(.025,.048,.012),.003)
            box("Iron",(sign*.092,.114,.081),(.016,.016,.016),.002)
            line("Silver",(sign*.08,.205,0),(sign*.068,.246,0),.006)
        cyl("Black",(0,.244,0),X,.012,.142,14,.005)
        for j in range(4):
            box("Iron",(0,.031+.018*j,.076),(.258,.003,.002),.001)
    with group("Flask"):
        lathe("Cherry",O,Y,[(0,.04),(.012,.046),(.195,.046),(.23,.037)],24)
        for i in range(15):
            a=tau*i/15
            p=(.046*sin(a),.115,.046*cos(a))
            cyl("Cream",p,Y,.001,.179,5)
        cyl("Ivory",Y*.236,Y,.042,.066,24,.004)
        for h in (.006,.014,.19,.197,.205):torus("Silver",Y*h,Y,.045,.002,24,5)
    with group("Creeper"):
        for side in (-1,1):
            box("Cherry",(.17*side,.078,0),(.032,.046,1.031),.007)
            for j in (-1,0,1):
                c=V((.17*side,.031,.402*j))
                cyl("Seal",c,X,.031,.027,19,.004)
                cyl("Nickel",c,X,.017,.029,14)
                screw("Alloy",c+X*side*.015,X*side,.008,.005)
        for j in range(5):
            x=.061*(j-2)
            box("Cork",(x,.092,0),(.056,.018,1.021),.004)
            for z in (-.477,.477):screw("Iron",(x,.103,z),Y,.006,.004)
        for z in (-.477,0,.477):box("Iron",(0,.074,z),(.350,.019,.036),.003)
        box("Leather",(0,.128,.364),(.322,.068,.175),.017)
        for j in range(-3,4):
            box("Black",(j*.042,.161,.364),(.002,.003,.137),.001)
    with group("CornBroom"):
        line("Cork",(0,.201,0),(0,1.52,0),.014,12)
        cyl("Enamel",(0,1.405,0),Y,.015,.231,12)
        for j in range(31):
            t=j/15-1
            a=V((.104*t,.006,.005*sin(7*j)))
            line("Cream" if j%3 else "Cork",a,V((.034*t,.237,.009)),.009,5)
        for h in (.109,.122,.175):
            box("Badge",(0,h,0),(.183-h*.4,.007,.046),.002)
        cyl("Iron",(0,.24,0),Y,.037,.043,14)
    # Two-tone club pennant. The second face and the seam give the felt a little depth.
    for i,mat in enumerate(["Cherry","Seafoam","Indigo"]):
        with group("Flag"+str(i)):
            for side in (1,-1):
                plate(mat,[V((-.44,-.134,0)),V((.44,-.039,.005)),V((.44,.039,.005)),V((-.44,.134,0))],Z*side)
                line('Cream',(-.44,.13*side,.002),(.44,.037*side,.007),.0033,6)
                cyl('Silver',(-.41,.101*side,.007),Z,.009,.016,10)
            box("Porcelain",(-.421,0,.003),(.041,.263,.007),.003)
workshop_clock()
desk_fan()
daily_use()
telephone()
instruments()
stand()
spray()
radio()
locker()
torch()
compressor()
smalls()
coachwork.ASSETS=BASE/'Game'/'Assets'/'World'
finish("ShopEquipment")
