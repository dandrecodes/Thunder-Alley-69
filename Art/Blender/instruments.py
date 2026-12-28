"""Scale faces, pointers and engraved character locations in vehicle coordinates.
The Godot player reads Sweep and Mark on the instance. The scale lives here with
the physical parts to keep the end stops and numerals on the same lines.
"""
from coachwork import *
PALETTE.update({
    "Dials":("171919",.035,.62), "Inlay":("332b23",.14,.43),
    "Cluster":("80807c",.44,.415), "Bezel":("c7c5bb",.643,.326),
    "Letter":("efd9af",.015,.668), "Pointer":("ef572b",.06,.48),
    "Horn":("a9a08f",.49,.445),"Wicker":("391918",.24,.479)
})

def tick(p,a,r,depth,width=.0012,mat="Letter"):
    unit=V((sin(a),cos(a),0))
    line(mat,p+unit*r,p+unit*(r-depth),width,5)
def mark(p,word,size):
    global number
    number+=1
    node("Mark_%02d_%d_%s"%(number,round(size*10000),word),p)
def arrow(p,length,width,name,angle,limit):
    # Positive Godot Z rotation sweeps the pointer to the left.
    with group(name+"Needle",p):
        plate("Pointer",[p-X*width-Y*length*.146,p+X*width-Y*length*.146,p+X*width*.36+Y*length,p-X*width*.36+Y*length],Z)
        line("Pointer",p,p+Y*length,width*.57,6)
        cyl("Bezel",p+Z*.001,Z,width*2.26,.004,14)
        cyl("Inlay",p+Z*.004,Z,width*1.52,.002,14)
    node("Sweep_%s_%d_%d"%(name,round(angle*1000),limit),p)
def dial(p,r,name,scale=6,increment=1,angle=2.267,raised=True):
    face=p+Z*.011
    lathe("Bezel" if raised else "Dials",p,Z,[(-.032,r+.006),(.007,r+.006),(.013,r+.004),(.013,r+.001),(.01,r),(-.016,r)],36,caps=False)
    cyl('Dials',p+Z*.006,Z,r,.006,40)
    torus("Cluster",face,Z,r*.938,.0014,34,5)
    for i in range(6*scale+1):
        a=angle*(2*i/(6*scale)-1)
        depth=.142 if i%6==0 else .107 if i%3==0 else .057
        tick(face,a,r*.875,r*depth,r*.0126)
        if i%6==0:
            label=i//6
            if name=="Temp":word="C" if i==0 else "H" if i==scale*6 else ""
            elif name=="Fuel":word="E" if i==0 else "F" if i==scale*6 else ""
            elif name=="Oil":word="L" if i==0 else "H" if i==scale*6 else ""
            elif name=="Amp":word="D" if i==0 else "C" if i==scale*6 else ""
            else:word=str(label*increment)
            if word:mark(face+V((sin(a),cos(a),.008))*r*.616,word,r*(.175 if name=="Speed" and scale>9 else .222 if name=="Speed" else .252))
    title={"Temp":"TEMP","Tach":"RPM","Speed":"MPH","Oil":"OIL","Amp":"ALT","Fuel":"FUEL"}[name]
    mark(face-Y*r*.323,title,r*(.148 if name in ('Speed','Tach') else .225))
    pointer=face+Z*.004
    if name in ("Temp","Speed","Tach"):
        limit={"Speed":increment*scale,"Tach":scale*1000,"Temp":84}[name]
        arrow(pointer,r*.824,r*.031,name,angle,limit)
    else:
        tick(pointer,.407 if name=="Fuel" else .072,r*.836,r*.96,r*.03,"Letter")
        cyl("Bezel",pointer,Z,r*.105,.005,13)
    if name=="Speed":
        box("Inlay",face-Y*r*.48,(r*.68,.013,.001),.0003)
        mark(face-Y*r*.478+Z*.0008,"ODO",r*.155)
def accessory(panel):
    # A period column accessory keeps the tach in view on cars without a factory tach.
    p=panel+V((.264,.084,.109))
    cyl("Black",p-Z*.024,Z,.051,.039,28,.006)
    box("Cluster",p-Y*.046-Z*.052,(.024,.077,.089),.005)
    dial(p,.044,"Tach",7,1,2.315)
def fan(panel):
    # A curved hood echoes the speedometer on the driver's side and a mesh radio grille opposite.
    origin=panel+V((0,-.105,.047))
    for sign in [-1,1]:
        p=V((abs(origin.x)*sign,origin.y,origin.z))
        arcs=[V((sin(a),cos(a),0)) for a in rng(-1.045,1.045,39)]
        shell=[p+u*.245-Z*.037 for u in arcs]
        grid("Paint",[[v-Z*.094-Y*.054,v-Z*.046,v,v+Z*.029-Y*.005] for v in shell],Y)
        pipe("Bezel",[v+Z*.036 for v in shell],.011,9)
        plate("Dials" if sign<0 else "Inlay",[p-Z*.002]+[v+Z*.034 for v in shell],Z)
        for border in (-1,1):
            bottom=p+X*(border*.047)
            line("Bezel",bottom,shell[0 if border<0 else -1]+Z*.037,.01,9)
        if sign>0:
            for i in range(30):
                yy=.077+i*.0052
                extent=min(.197,sqrt(.237**2-yy**2),.032+1.22*yy)
                line("Cluster",p+V((-extent,yy,.002)),p+V((extent,yy,.002)),.0015,5)
            c=p+Y*.128+Z*.015
            cyl("Bezel",c,Z,.05,.019,30)
            cyl("Dials",c+Z*.011,Z,.044,.007,30)
            for i in range(12):tick(c+Z*.016,i*tau/12,.041,.007)
            for a in (.985,4.2):tick(c+Z*.017,a,.032,.033,.0016)
    p=origin+Z*.005
    span=1.014
    for k in range(56):
        a=(2*k/55-1)*span
        tick(p,a,.173,.009 if k%5==0 else .004,.00114)
        if k%5==0:mark(p+V((sin(a),cos(a),0))*.146,str(2*k),.028)
    for r in (.126,.183,.222):
        pipe("Cluster",[p+V((sin(a),cos(a),0))*r for a in rng(-1.007,1.007,39)],.0015,6)
    mark(p+Y*.083,"ODO",.015)
    mark(p+V((.104,.177,0)),"FUEL",.012)
    mark(p+V((-.104,.177,0)),"TEMP",.012)
    for side in (-1,1):
        q=p+V((.072*side,.151,.004))
        for j in range(7):tick(q,(j-3)*.227,.051,.006,.0011)
        if side<0:arrow(q,.047,.0023,"Temp",.681,84)
        else:tick(q,.306,.047,.047,.0022)
        cyl("Ruby",p+V((.088*side,.083,.005)),Z,.009,.005,16)
    arrow(p+Z*.009,.164,.0033,"Speed",span,110)
    cyl("Bezel",p+Z*.016,Z,.042,.017,24,.004)
    cyl("Dials",p+Z*.025,Z,.036,.007,24,.003)
    accessory(panel)
def horizontal(panel,pony):
    p=panel+Z*.045
    metal="Dials" if pony else "Cluster"
    box("Bezel",p,(.517,.168,.026),.009,radius=.043,steps=5)
    box(metal,p+Z*.011,(.503,.151,.024),.009,radius=.038,steps=5)
    box("Dials",p+Y*.024+Z*.024,(.388,.084,.009),.004)
    face=p+Y*.006+Z*.029
    width=.124
    line("Letter",face-X*.155,face+X*.155,.0011,6)
    for n in range(13):
        offset=width*(2*n/12-1)
        mark(face+V((offset,.027,.002)),str(n*10),.0205)
        line("Letter",face+X*offset,face+X*offset*.789-Y*.021,.001,5)
        if n<12:cyl("Letter",face+X*(offset+width/12)*.885-Y*.01,Z,.0016,.002,6)
    for j in range(3):
        p0=face+X*(j-1)*.082-Y*.051
        box("Bezel",p0,(.066,.027,.006),.002)
        box("Dials" if j==1 else "Inlay",p0+Z*.004,(.059,.02,.005),.002)
        mark(p0+Z*.008,["OIL","ODO","GEN"][j],.012)
    a=face+Z*.006
    with group("SpeedNeedle",a):
        line("Pointer",a-Y*.023,a+Y*.006,.0027,6)
        cyl("Pointer",a+Y*.003,Z,.0038,.002,8)
    node("Sweep_Speed_0_120",a)
    dial(p+V((-.192,.002,.039)),.051,"Fuel",3,1,1.103,not pony)
    dial(p+V((.192,.002,.039)),.051,"Temp",3,1,1.103,not pony)
    for side in [-1,1]:
        screw("Bezel",p+V((side*.228,-.058,.022)),Z,.004,.003)
    accessory(panel)
def rallye(panel):
    p=panel+Z*.035
    box("Dials",p+X*.037,(.577,.217,.041),.009,radius=.012)
    box("Cluster",p+Y*.104,(.58,.014,.099),.006)
    for j in range(106):
        x=.0053*(j-45)
        line("Inlay",p+V((x,-.098,.021)),p+V((x,.091,.021)),.0015,4)
    dial(p+V((-.091,-.002,.048)),.079,"Tach",8)
    dial(p+V((.09,-.002,.048)),.079,"Speed",15,10,2.326)
    for j,name in enumerate(["Fuel","Temp","Oil","Amp"]):
        dial(p+V((.213+.073*(j%2),.045-.09*(j//2),.048)),.03,name,3,1,1.01)
    for x in (-.215,0,.189):
        screw("Bezel",p+V((x,.076,.024)),Z,.005,.005)
    cyl("Bezel",p+V((0,.07,.037)),Z,.015,.017,18)
    cyl("Blue",p+V((0,.07,.047)),Z,.012,.006,16)
def build(panel,model,year):
    global number
    number=0
    if model in ("210","belair","delivery"):fan(panel)
    elif model in ("mustang","falcon","ranchero"):horizontal(panel,model=="mustang")
    elif model in ("charger","coronet","gtx","runner"):rallye(panel)
    elif year<1942:
        center=panel+V((-.051-panel.x,.021,.056))
        box("Bezel",center,(.499,.188,.044),.018,radius=.094,steps=5)
        box("Dials",center+Z*.022,(.482,.165,.023),.011,radius=.082,steps=5)
        dial(center+Z*.045,.071,"Speed",5,20)
        dial(center+Z*.043-X*.154,.044,"Tach",5)
        dial(center+Z*.043+X*.154,.044,"Temp",3,1,1.149)
    else:
        box("Dials",panel,(.467,.191,.069),.024,radius=.064,steps=4)
        dial(panel+V((0,.014,.053)),.082,"Speed",7,20)
        dial(panel+V((-.153,.014,.053)),.052,"Tach",7)
        dial(panel+V((.153,.014,.053)),.052,"Temp",3,1,1.257)

def glove_lid(center,width,height,finish,trim=False):
    """Lid, inset gasket, push button and a keyway, all inside the dash return."""
    lower=center-Y*(height*.5)
    with group("GloveBox",lower):
        box("Seal",center,(width+.009,height+.009,.012),.004,radius=.015,steps=5)
        box(finish,center+Z*.004,(width,height,.016),.005,radius=.013,steps=5)
        if trim:rim("Nickel",center+Z*.012,Z,width-.009,height-.009,.011,.0014,6)
        q=center+Y*(height*.19)+Z*.014
        cyl("Seal",q,Z,.016,.006,20)
        cyl("Chrome",q+Z*.006,Z,.014,.014,24,.002)
        cyl("Nickel",q+Z*.014,Z,.009,.004,16)
        line("Bakelite",q+Y*.004+Z*.016,q-Y*.005+Z*.016,.0013,6)
        for side in (-1,1):
            a=lower+X*side*width*.324
            cyl("Nickel",a+Z*.005,X,.003,.031,9)
            node("GloveLeft" if side<0 else "GloveRight",a+X*side*width*.176+Z*.014,"GloveBox")
        node("GloveLatch",q+Z*.016,"GloveBox")
