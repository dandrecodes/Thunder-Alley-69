"""Roof, glazing and door tops. Executed in the dimension context of automobiles.py."""
from typing import NamedTuple

class Cabin(NamedTuple):
    # The rake is the angle *above the road at the pillar*, not the center
    # glass angle. Bow is the return of the lower windshield into the A-post.
    rake: float
    bow: float
    # Longitudinal stations measured from the front bumper as fractions of L.
    latch: float
    rail_end: float
    quarter_base: float
    quarter_top: float
    # Drop at center of front header, rear glass width relative to its surround,
    # and how far the waist sweeps down beside the front seat. All lengths in m.
    drop: float
    back_width: float
    waist: float

# Side elevations from the reference cars. Each roof has its own window cut.
# Isolate the body styling from the original cowl, hinge and firewall datums.
CABINS={
    #           rake  bow  latch rail    q0   q1   drop  rear waist
    '210':     Cabin(87,.288,.563,.676,.740,.640,.052,.912,.004),
    'falcon':  Cabin(48,.138,.578,.678,.736,.651,.033,.908,.018),
    'mustang': Cabin(40,.093,.623,.702,.698,.650,.046,.908,.0),
    'charger': Cabin(40,.103,.566,.643,.696,.590,.038,.736,.038),
    'impala':  Cabin(43,.131,.557,.655,.682,.608,.030,.852,.029),
    'nova':    Cabin(48,.129,.569,.650,.706,.617,.031,.854,.015),
    'chevelle':Cabin(43,.097,.566,.661,.697,.602,.035,.811,.019),
    'gto':     Cabin(42,.096,.548,.652,.677,.594,.037,.796,.026),
    'camaro':  Cabin(43,.104,.601,.641,.675,.622,.036,.810,.026),
    'runner':  Cabin(42,.094,.570,.653,.701,.586,.035,.812,.012),
    'dart':    Cabin(51,.136,.563,.660,.713,.615,.034,.869,.023),
    'merc':    Cabin(51,.131,.557,.663,.707,.607,.106,.891,.028),
    'old88':   Cabin(55,.161,.572,.680,.732,.621,.091,.799,.021),
    'starliner':Cabin(49,.127,.581,.694,.635,.672,.048,.983,.025),
    'belair':  Cabin(96,.348,.564,.664,.730,.636,.039,.950,.009),
    'delivery':Cabin(95,.341,.561,.880,0,0,.046,.621,.007),
    'rambler': Cabin(56,.132,.570,.689,.684,.646,.032,.821,.020),
    'ranchero':Cabin(49,.118,.574,.596,0,0,.032,.883,.013),
    'elcamino':Cabin(48,.112,.568,.562,0,0,.033,.888,.014),
    'f85':     Cabin(44,.117,.516,.907,.946,.893,.030,.886,.019),
    'comet':   Cabin(43,.104,.556,.649,.714,.599,.025,.817,.018),
    'signet':  Cabin(48,.143,.575,.694,.717,.662,.030,.820,.020),
    'tempest': Cabin(44,.126,.518,.906,.943,.891,.029,.878,.021),
    'custom':  Cabin(102,.278,.541,.657,.734,.623,.040,.892,.014),
    'buick':   Cabin(96,.498,.556,.648,.734,.628,.023,.975,.031),
    'biscayne':Cabin(48,.119,.545,.685,.704,.648,.034,.838,.032),
    'catalina':Cabin(43,.117,.555,.662,.672,.610,.030,.875,.024),
    'galaxie': Cabin(45,.130,.564,.646,.710,.596,.033,.866,.017),
    'd330':    Cabin(50,.128,.548,.700,.686,.624,.035,.802,.025),
    'savoy':   Cabin(49,.127,.542,.696,.673,.620,.034,.824,.024),
    'riviera': Cabin(43,.126,.572,.645,.702,.603,.024,.736,.024),
    'tbird':   Cabin(101,.342,.579,.643,0,0,.041,.824,.003),
    'avanti':  Cabin(46,.091,.601,.715,.681,.710,.032,.889,.028),
    'corvette':Cabin(44,.075,.647,.712,0,0,.041,.976,.028),
    'cougar':  Cabin(45,.104,.605,.658,.674,.628,.035,.790,.022),
    'barracuda':Cabin(46,.097,.596,.715,.676,.699,.042,.892,.024),
    'firebird':Cabin(43,.105,.598,.638,.672,.620,.036,.816,.027),
    'amx':     Cabin(35,.045,.646,.675,.710,.641,.032,.805,.023),
    'javelin': Cabin(42,.094,.599,.675,.704,.646,.030,.763,.026),
    '442':     Cabin(42,.105,.555,.664,.693,.604,.033,.834,.022),
    'fairlane':Cabin(44,.092,.578,.677,.718,.600,.032,.826,.021),
    'gtx':     Cabin(43,.112,.558,.659,.710,.583,.027,.854,.022),
    'coronet': Cabin(44,.102,.559,.644,.725,.580,.028,.832,.021),
    'torino':  Cabin(40,.085,.565,.710,.592,.686,.033,.822,.036),
    'gs':      Cabin(42,.093,.588,.665,.640,.614,.030,.808,.024),
    'gp':      Cabin(47,.103,.617,.693,.663,.663,.031,.718,.022),
    'cyclone': Cabin(40,.084,.564,.714,.597,.688,.032,.823,.034),
}

# Sedans have a steel post. Hardtops use the meeting strip on the quarter glass.
POSTS={'210':.071,'delivery':.079,'custom':.070,'merc':.085,'old88':.077,
       'biscayne':.065,'d330':.061,'savoy':.059,'f85':.066,'tempest':.065,
       'runner':.047,'avanti':.049}
VENTLESS={'firebird','amx','javelin','cougar','gp','gs','torino','cyclone'}
PANORAMIC={'210','delivery','belair','tbird','custom','buick'}
ROUND_ROOFS={'merc','old88'}
# Small rear header drop (metres). The rear window has a distinct break
# from the nearly level roof on these cars, even on the pillarless models.
NOTCHBACK={'falcon':.033,'impala':.029,'nova':.031,'dart':.032,
           'rambler':.034,'comet':.024,'signet':.029,'biscayne':.037,
           'catalina':.033,'d330':.032,'savoy':.035,'riviera':.023,
           'galaxie':.029,'gp':.034,'ranchero':.027,'elcamino':.032,
           'f85':.034,'tempest':.033,'gtx':.030,'coronet':.032,
           'fairlane':.034,'runner':.035,'cougar':.037}
SAILS={'charger','gp','chevelle','gto','442','gs','fairlane','runner'}
# Width of the column at the top vs the bottom of a hardtop window.
BAR_INCLINE={'mustang':.022,'charger':.024,'camaro':.029,'firebird':.029,
             'avanti':-.003,'corvette':.052,'amx':-.094,'javelin':-.035,
             'torino':-.009,'cyclone':-.009,'barracuda':-.035,'cougar':-.013,
             'gp':-.025,'tbird':-.153,
             'merc':-.004,'old88':-.004,'starliner':.022,'ranchero':-.049,'elcamino':-.174}

def configure_cabin():
    global cab,SWt,RearT,Rear,DB,roofheight,topW,screen_base,screen_curve,header_corner
    cab=CABINS[model]
    landing={'buick':.746,'mustang':.795,'torino':.915,'cyclone':.919,
             'avanti':.876,'amx':.897,'javelin':.858,'barracuda':.878,
             'gs':.813,'gp':.820,'riviera':.778,'runner':.802,'comet':.773,'dart':.788}.get(model)
    if landing:Rear=F+L*landing
    if model in ('tempest','f85'):Rear=Rr-.154
    DB=min(F+cab.latch*L,Zr-T*.5-.085)
    roofheight=H-cab.drop
    header_corner=.049 if classic else .034
    if model in ('210','belair','delivery','custom','tbird'):header_corner=.078
    if model=='merc':header_corner=.104
    if model=='old88':header_corner=.103
    if model=='mustang':header_corner=.043
    if model=='starliner':header_corner=.051
    screen_base=SW-(.006 if model in PANORAMIC else .037)
    screen_curve=.067 if model not in PANORAMIC else .083
    if model=='merc':screen_curve=.103
    if model in ('belair','delivery'):screen_curve=.052
    if model in ROUND_ROOFS:topW-=.017
    if model=='old88':topW-=.029
    if model in ('camaro','firebird','charger','mustang','barracuda','riviera'):topW+=.014
    side=screen_base+cab.bow
    rise=roofheight-header_corner-top(side)-.012
    SWt=side+rise/tan(cab.rake*DT)-screen_curve
    RearT=F+cab.rail_end*L

def waist_drop(z):
    # Leave the nose, engine compartment, trunk and lamp seats at the
    # original heights. Only draw down the upper door reveal.
    if early or z<=hoodend or z>=Rear:return 0
    width=.38 if model in PANORAMIC else .49
    return cab.waist*smooth((z-hoodend)/width)*smooth((Rear-z)/max(.24,(Rear-DB)*.98))

# Fractions of the rear body used by both halves of the Sedan Delivery
# hatch. The fixed steel pillars close the gap beside the moving window.
DELIVERY_HATCH=.704
DELIVERY_JAMB=DELIVERY_HATCH+.008

def delivery_header(u):
    return V((u*hw*.888,lerp(top(Rear)+.036,top(Rear-.031)+.012,u*u),
              Rear-.031*(.36*u*u+.64*u**6)))

def sail_joint(s,p):
    # Common endpoint for the belt moulding, drip rail and vinyl reveal.
    return p+X*s*.004+Y*.001

def glazing_sill(front,base_w):
    # Turn the windshield channel down behind the cowl and into the
    # leading edge of the dash pad. The ends tuck under the vent windows
    # without spanning the moving door ledges on wraparound screens.
    end=hw*(.746 if classic else .79)-.004
    face=end-.039
    def fold(u):
        foot=front(u*face/base_w,0)
        side=abs(u)**5
        z0=SW-.050+.052*side
        z1=SW+.213-.018*side
        pad=V((u*end,Belt-.006-.055*side,lerp(z0,z1,.47)))
        lip=foot+V((0,-.011,.006))
        return [foot,lip,lip.lerp(pad,.66)-Y*.004,pad,pad-Y*.027]
    us=rng(-1,1,40)
    rows=[fold(u) for u in us]
    grid('Bakelite',rows,Y+Z)
    # Two recessed defroster grilles follow the dashboard leather.
    for s in (-1,1):
        for v in (.42,.54,.66):
            slot=[]
            for u in rng(.172,.638,24):
                q=fold(u*s)
                slot.append(q[1].lerp(q[2],v)+Y*.0006)
            pipe('Seal',slot,.00185,6)
    if model=='mustang':return
    # Lined kick panels meet the carpet under the leading edge of the
    # door cards. Fold their forward edges over the painted toe boards.
    _,_,invert=floor_profile(.293)
    for s in (-1,1):
        def kick(z):
            f=clamp((z-SW-.026)/.232)
            y=invert(z)+.017
            w=min(hw*.758,hw-.163)
            x=w-.032+.024*f
            return [V((s*(x+dx),h,z)) for dx,h in (
                (.026,.316),(.008,y-.024),(0,y),(-.011,y+.034),
                (-.018,Belt-.305),(-.017,Belt-.267))]
        rows=[kick(z) for z in rng(SW+.012,SW+.258,9)]
        grid('Cabin',rows,-X*s)
        grid('Cabin',[[p,V((s*.447,p.y,p.z+.005))] for p in rows[0][2:]],Z)
        pipe('Seal',[row[3] for row in rows],.0048,7)
        for row in (rows[1],rows[-2]):
            cyl('Iron',row[3]-X*s*.003,X,.006,.008,12,.001)

def pillar_liner(p):
    # Offset the same stamping along both faces of the wrapped rear pillar.
    return V((p.x*.971,p.y-.016,p.z-.018))

def greenhouse():
    gate=model in ('tempest','f85')
    panoramic=model in PANORAMIC
    rounded=model in ROUND_ROOFS
    back_curve=.153 if panoramic else .080
    if model in ('ranchero','elcamino','f85','tempest','delivery'):back_curve=.031
    if model=='mustang':back_curve=.056
    if model=='starliner':back_curve=Rear-(F+.681*L)
    if model=='corvette':back_curve=.155
    if model=='avanti':back_curve=.133
    base_w=hw*(.783 if model=='corvette' else .888 if panoramic else .861 if rounded else .874)
    eave_w=hw*topW
    rear_w=base_w*(.955 if rounded or model in ('corvette','avanti') else 1)
    screen_edge=screen_base+cab.bow
    rear_edge=Rear-back_curve
    corner_drop=header_corner
    rear_drop={'mustang':.038,'torino':.102,'cyclone':.109,'corvette':.085,'barracuda':.085,
        'amx':.061,'javelin':.058,'charger':.049,'avanti':.062,
        'chevelle':.042,'gto':.045,'442':.044,'camaro':.042,'firebird':.041,
        'merc':.093,'old88':.075,'buick':.036,'tbird':.045,'starliner':.081,'gs':.062,
        '210':.059,'belair':.054,'custom':.053,'delivery':.082}.get(model,cab.drop+.016)
    bend={'mustang':.010,'buick':.013,'starliner':.012,'210':.024,
          'belair':.029,'custom':.017,'corvette':.013,'avanti':.015,'tbird':.008,
          'chevelle':.012,'gto':.012,'442':.012,'charger':.009,'camaro':.010,'firebird':.010,
          'amx':.005,'javelin':.012,'torino':.005,'cyclone':.004,'barracuda':.009}.get(model,.022)
    if model in NOTCHBACK:
        rear_drop=NOTCHBACK[model]
        bend=.006
    back_roll={'charger':.541,'gp':.253,'gto':.205,'chevelle':.184,
               '442':.143,'runner':.124,'gs':.137,'fairlane':.126}.get(model,0)
    def coupe_section(a,b,c,d,t):
        # Cubic sections in the longitudinal plane, shared by the crown
        # and the rear window so the paint meets the glass tangentially.
        q=1-t
        return a*q**3+b*(3*q*q*t)+c*(3*q*t*t)+d*t**3
    def coupe_tangent(u):
        # Keep this control point below the peak across the whole roof.
        # Even a shallow reverse bend shows up in the shop light reflection.
        return V((-.013*u,-rear_drop*(.84+.10*u*u),.252 if model=='merc' else .204))
    def front(u,v):
        x=abs(u)
        if model=='merc':arc=x
        elif panoramic:arc=.36*x*x+.34*x**5+.30*x**13
        else:arc=.71*x*x+.29*x**6
        z0=screen_base+cab.bow*arc
        z1=SWt+screen_curve*(x if model=='merc' else .69*x*x+.31*x**7)
        y0=lerp(top(SW)+(.084 if model=='corvette' else .035),top(screen_edge)+.012,x*x)
        y1=roofheight-corner_drop*(.57*x*x+.43*x**8)
        crown=sin(pi*v)
        # The Chevy has curved glass across the cowl but a nearly straight,
        # rearward-leaning A-pillar at the end of each wraparound corner.
        bow=.002 if model=='merc' else .017 if panoramic else .009
        if model=='210':bow-=.013*x**4
        return V((u*(lerp(base_w,eave_w,v)+.013*crown),lerp(y0,y1,v),
                  lerp(z0,z1,v)-bow*crown))
    def back(u,v):
        x=abs(u)
        # Extend the sails outside the backlight. The foot of the glass on
        # the Charger and Grand Prix is well forward of the tips of the fins.
        recess=back_roll*(1-smooth((x-cab.back_width)/max(.02,1-cab.back_width)))
        turn=.21*x*x+.79*x**9 if model=='starliner' else .36*x*x+.64*x**6
        z0=Rear-back_curve*turn-recess
        z1=RearT+(.121 if rounded else .038 if model=='mustang' else .079)*(1-x*x)
        if model=='ranchero':
            # Keep the nearly upright cab glass behind the roof edge.
            z1=RearT+.024*(1-x*x)
        if model in SAILS:
            # Set the header between the raised outer shoulders. A rearward
            # bow here would leave a ledge above the recessed back window.
            z1=RearT-min(.090,back_roll*.26)*(1-x**4)
        y0=lerp(top(Rear)+.036,top(rear_edge)+.012,x*x)
        y0+=sting_spine(u*rear_w/crown(Rear),Rear)
        if gate:y0=top(Rear)+.003
        y1=H-rear_drop-corner_drop*(.57*x*x+.43*x**8)
        if model in ROUND_ROOFS:
            base=V((u*rear_w,y0,z0))
            head=V((u*eave_w,y1,z1))
            heel=V((-.012*u,.181,-.181)) if model=='merc' else V((-.012*u,.184,-.100))
            return coupe_section(base,base+heel,
                                head+coupe_tangent(u),head,v)
        arch=sin(pi*v)
        if model=='corvette':
            # The coupe's single rear window follows a curved wrap into
            # the sides. Its upper corners continue behind the door jamb.
            # The foot of the glass bows forward around the painted spine and
            # runs back to a low point on each side before the sail turns in.
            z0=Rear-.062*max(0,1-(x/.82)**2)-(back_curve+.174)*x**12
            y0+=.016*(1-x*x)**2
            z1-=.073*x*x
        return V((u*(lerp(rear_w,eave_w,v)+.015*arch),
                  lerp(y0,y1,v)+bend*arch*(.84+.16*x),
                  lerp(z0,z1,v)+(.005 if model in NOTCHBACK else .018)*arch))
    start=front(1,0).z
    end=back(1,0).z
    def roof(u,t):
        a=front(u,1);b=back(u,1)
        if model in ROUND_ROOFS:
            # The club coupe holds its crown over the door post, with a
            # rolled brow and a steep return around the rear quarter glass.
            peak=V((u*(eave_w+.024),H-corner_drop*(.57*u*u+.43*u**8),F+(.507 if model=='merc' else .524)*L))
            if t<.5:
                return coupe_section(a,a+V((.006*u,.067,.060)),peak-Z*.328,peak,2*t)
            return coupe_section(peak,peak+Z*.328,b-coupe_tangent(u),b,2*t-1)
        arch=max(0,sin(pi*t))
        peak=.38 if model in ('torino','cyclone','amx','barracuda') else .43 if fast else .48
        height=H-corner_drop*(.57*u*u+.43*u**8)
        if t<peak:
            f=1-t/peak
            fall=cab.drop*f*f*(1.24-.24*f)
        else:
            f=(t-peak)/(1-peak)
            # Match the tangent into the rear glass. A common sinusoidal
            # arch leaves a hook above a shallow fastback or a domed sedan.
            toe=back(u,.979)
            slope=(b.y-toe.y)/max(.003,toe.z-b.z)
            k=clamp(slope*(b.z-a.z)*(1-peak)/rear_drop,.65,2.5)
            fall=rear_drop*f*f*((3-k)+(k-2)*f)
        if model in NOTCHBACK:
            # Roll the ends without a continuous bow across the doors.
            fall=(cab.drop if t<peak else rear_drop)*(.22*f*f+.78*f**4)
        elif panoramic:
            # The wraparound windshield sits under a rolled lip. Keep the
            # long panel van's drip rail level all the way to the hatch.
            fall=(cab.drop if t<peak else rear_drop)*f*f*(.52+.48*f**3)
            if model=='delivery':fall*=.25+.75*f**3
        elif model=='mustang':
            # A shallow crown and a rolled brow above the screen. Carry
            # the center rise smoothly back to the top of the rear glass.
            height+=.012*(1-f*f)
            fall*=.56+.44*f**2
            if t<peak:fall*=1-.34*sqrt(max(0,1-f*f))
        elif not rounded and not panoramic:
            # The upper rail stays comparatively level before the curve
            # into the windshield, particularly on pillarless hardtops.
            if t<peak:fall*=.51+.49*f**2
            elif model in ('chevelle','gto','442','charger','camaro','firebird','javelin'):
                fall*=.56+.44*f**2
            height+=.006*(1-f*f)
        roll=.026 if rounded else .017
        return V((u*(eave_w+roll*arch),height-fall,lerp(a.z,b.z,t)))
    if model in ROUND_ROOFS:
        # Use the exact edges of the sampled roof for the nonuniform
        # longitudinal spacing at the rolled front and rear corners.
        from bisect import bisect_right
        coupe_stations=rng(0,1,48)
        for u in (0,.5,.9,1):
            heights=[roof(u,t).y for t in coupe_stations]
            assert all(a<b for a,b in zip(heights[:24],heights[1:25]))
            assert all(a>b for a,b in zip(heights[24:],heights[25:]))
        coupe_edge=[roof(1,t) for t in coupe_stations]
        edge_z=[p.z for p in coupe_edge]
    def rail(s,t,v):
        a=front(s,v);b=back(s,v)
        p=a.lerp(b,t)
        # Interpolate between four shared edges. No independent roof trim
        # curve can run out into space when the glass angle changes.
        chord=front(s,1).lerp(back(s,1),t)
        if model in ROUND_ROOFS:
            i=min(len(edge_z)-2,max(0,bisect_right(edge_z,chord.z)-1))
            edge=coupe_edge[i].lerp(coupe_edge[i+1],(chord.z-edge_z[i])/(edge_z[i+1]-edge_z[i]))
            edge.x*=s
        else:edge=roof(s,t)
        p+=(edge-chord)*v
        p.y+=(top(p.z)-lerp(top(a.z),top(b.z),t))*(1-v)
        p.x+=s*.018*sin(t*pi)*(1-v)
        return p
    def along(s,z,v):
        a=front(s,v).z;b=back(s,v).z
        return rail(s,clamp((z-a)/(b-a)),v)
    xs=[sin(t) for t in rng(-pi/2,pi/2,60 if panoramic or classic else 48)]
    levels=[.5-.5*cos(a) for a in rng(0,pi,24)]

    # Reserve whole roof columns for the painted upper corners. The pane
    # spans the entire cowl and ends at the inner columns of the header.
    rx,ry={'belair':(.136,.32),'delivery':(.146,.30),'210':(.083,.25),
           'custom':(.105,.28),'tbird':(.098,.29),'buick':(.114,.26),'mustang':(.073,.21),
           'merc':(.141,.336),'old88':(.103,.239),'starliner':(.117,.264),
           'avanti':(.089,.241),'corvette':(.124,.246)}.get(model,(.068,.179))
    n=round(acos(1-rx)*(len(xs)-1)/pi)
    span=xs[-n-1]
    cols=rng(-1,1,len(xs)-1-2*n)
    # Leave a continuous painted header above the raised rubber and
    # chrome, including at the lowest point of the rounded roof corners.
    cap=1-.019/(front(1,1).y-front(1,0).y)
    front.levels=sorted(set(levels+[.012,.034,.066,.12,.21,.32,.46,.59,.71,.81,.88,
                                    .934,.966,.988,.999,cap-ry,cap-.001,cap]))
    glass_levels=[v for v in front.levels if v<=cap]
    def glass_width(v):
        t=clamp(1-(cap-v)/ry)
        return span+(1-span)*sqrt(max(0,1-t*t))
    def screen_x(u,v):
        # Concentrate samples near the wrap at the base. Preserve the
        # spacing of the roof itself across the upper reveal.
        sweep=lerp(pi/2,asin(span),v/cap)
        return glass_width(v)*sin(u*sweep)/sin(sweep)
    def screen(u,v):return front(screen_x(u,v),v)
    with group("Cowl"):
        def cowl(u,t):
            a=V((u*hoodwidth(hoodend),top(hoodend)+.024*(1-u*u),hoodend))
            if model=='corvette':a=hood_skin(u,hoodend)-Y*.003
            if t==1:return front(u,0)
            return a.lerp(front(u,0),t)+Y*(.007*(1-u**12)*sin(pi*t))
        grid("Paint",[[cowl(screen_x(u,0),t) for u in cols] for t in rng(0,1,5)],Y)
        glazing_sill(front,base_w)
        for s in (-1,1):
            # The fixed cowl turns down to the recessed door ledge.
            # Only the flexible weatherstrip bears against the door.
            pts=[cowl(s,t) for t in rng(0,1,5)]
            # The domed sedans swing closer to the cowl as the door opens.
            fold=Y*(.003 if rounded else .012)+X*s*.003
            grid('Paint',[[p,p-fold] for p in pts],X*s)
            grid('Seal',[[p-fold,p-Y*.036-X*s*.005,p-Y*.036+X*s*.002]
                         for p in pts],X*s)
            for j in range(15):
                u=s*(.079+.036*j)
                pipe('Iron',[cowl(u,t)+Y*.0006 for t in rng(.14,.68,5)],.0022,5)
            base=cowl(s*.525,.79)
            cyl('Nickel',base+Y*.009,Y,.015,.017,14,.002)
            root=front(s*.282,.089)-Z*.014
            pipe('Nickel',[base+Y*.018,base+V((-.072*s,.026,.008)),root],.005,7)
            blade=[front(s*u,.073+.017*u)-Z*.012 for u in rng(.029,.622,20)]
            pipe('Seal',blade,.0058,6)
            pipe('Nickel',[p+Y*.004-Z*.004 for p in blade[2:-2]],.0029,5)
    def seal(fn,d,thick,us=xs,vs=levels):
        edge=([fn(u,0) for u in us[:-1]]+[fn(1,v) for v in vs[:-1]]+
              [fn(u,vs[-1]) for u in us[:0:-1]]+[fn(-1,v) for v in vs[:0:-1]])
        pipe('Seal',edge,thick,8,True)
        pipe('Chrome',[q+V((q.x*.006,.005,d*.009)) for q in edge],thick*.59,7,True)
    with group('Top'):
        grid('Roof',[[front(u,v) for u in xs] for v in front.levels if v>=cap],-Z)
        for s in (-1,1):
            corner_rows=[[front(s*lerp(glass_width(v),1,(u-span)/(1-span)),v)
                          for u in xs[-n-1:]] for v in glass_levels if v>cap-ry]
            grid('Roof',corner_rows,X*s-Z)
            # A triangle fan closes the tangent with no zero-width quads.
            apex=front(s,cap-ry)
            for a,b in zip(corner_rows[0],corner_rows[0][1:]):
                plate('Roof',[apex,a,b],X*s-Z)
    with group('Windshield'):
        grid('Glass',[[screen(u,v) for u in cols] for v in glass_levels],-Z)
        # A round cord sticks out at the brow of a wrapped windshield.
        # Roll a flat rubber channel and stainless reveal around the edge
        # in the local plane of the glass, including both upper corners.
        border=([(u,0) for u in cols[:-1]]+[(1,v) for v in glass_levels[:-1]]+
                [(u,cap) for u in cols[:0:-1]]+[(-1,v) for v in glass_levels[:0:-1]])
        path=[screen(u,v) for u,v in border]
        rubber=[]
        bright=[]
        for i,(u,v) in enumerate(border):
            x=screen_x(u,v)
            across=front(min(x+.001,1),v)-front(max(x-.001,-1),v)
            rise=front(x,v+.001)-front(x,max(v-.001,0))
            normal=rise.cross(across).normalized()
            p=path[i]
            tangent=(p-path[i-1]).normalized()+(path[(i+1)%len(path)]-p).normalized()
            band=tangent.cross(normal).normalized()*(.013 if classic else .010)
            rubber.append([p+band*w+normal*h for w,h in
                           ((-1,-.003),(-1,.001),(-.75,.003),(.75,.003),(1,.001),(1,-.003))])
            bright.append([p+band*w+normal*h for w,h in
                           ((-.54,.002),(-.47,.0045),(.10,.0055),(.52,.004),(.56,.002))])
        grid('Seal',rubber,cycle=True,loop=True)
        grid('Chrome',bright,cycle=True)
        if model=='merc':
            pipe('Seal',[front(0,v) for v in glass_levels],.015,7)
            pipe('Chrome',[front(0,v)-Z*.012 for v in glass_levels],.008,7)
    if model=='charger':
        # Extra samples describe the rounded corners of the recessed glass
        # and the return from its channel to the tops of the sail panels.
        levels=[.5-.5*cos(a) for a in rng(0,pi,28)]
    hatch=model=='delivery'
    with group('Trunk' if hatch else 'Windshield'):
        # Bodywork surrounds the rear glass on four sides. Bend the actual
        # aperture to give each backlight its own corner radius and depth.
        lo=.152 if model in ('tbird','buick') else .064
        hi=.913 if classic else .930
        if model=='merc':lo=.148;hi=.714
        if model=='old88':lo=.075;hi=.756
        if model=='buick':lo=.042;hi=.926
        if model=='corvette':lo=.115;hi=.923
        if model=='gp':lo=.135
        if model=='mustang':hi=.912
        if model=='starliner':lo=.071;hi=.859
        if gate:lo=.003
        if hatch:hi=.848
        if model=='charger':lo=.076;hi=.902
        def cut(v):
            if model=='corvette':
                # The sides spread upward from a sharp lower corner, then
                # sweep round into the header in one broad curve.
                a=max(0,1-v/.62);b=clamp((v-.40)/.60)
                return cab.back_width*(1-.165*a**1.35-.185*(1-sqrt(1-b*b)))
            if hatch:
                t=clamp(1-min(v,1-v)/.139)
                return cab.back_width-.019*v-.041*(1-sqrt(max(0,1-t*t)))
            if model=='starliner':
                # The glass wraps forward around the heel of the narrow
                # reverse-raked pillar, just behind the quarter window.
                t=clamp(1-min(v,1-v)/.222)
                return cab.back_width-.027*(1-sqrt(max(0,1-t*t)))
            if model=='mustang':
                t=clamp(1-min(v,1-v)/(.16 if v<.5 else .23))
                return cab.back_width-.025*v-.065*(1-sqrt(max(0,1-t*t)))
            if model=='charger':
                r=.046 if v<.5 else .118
                t=clamp(1-min(v,1-v)*.49/r)
                return cab.back_width-r*(1-sqrt(max(0,1-t*t)))
            rounding=.162 if rounded else .044 if model=='buick' else .085 if classic else .042
            return cab.back_width*(1-rounding*abs(2*v-1)**8)
        # Share the glass perimeter with the metal, including the rounded
        # corners. Reserve the outer columns on each side for the sails.
        half=DELIVERY_HATCH if hatch else 1.
        cap=.895 if hatch else 1.
        # The lower half of the Delivery hatch uses 36 equal divisions.
        span=rng(-1,1,36) if hatch else xs
        count=4 if hatch else round(acos((cut(0)+cut(1))/2)*(len(xs)-1)/pi)
        us=[u/span[-count-1] for u in span[count:-count]]
        def back_band(edge):
            return rng(-half,-edge,count)[:-1]+[u*edge for u in us]+rng(edge,half,count)[1:]
        # The side pillars and the rear face meet along this same set of
        # stations. Include the foot and header, even on steep fastbacks.
        side=[0,.012,.034,.066,.12,.21,.32,.46,.59,.71,.81,.88,.934,.966,.988,1]
        if model in ('rambler','mustang'):side.extend((.905,.954,.979,.995,.999))
        lower=sorted(set(rng(0,lo,5)+[v for v in side if v<lo]))
        upper=sorted(set(rng(hi,cap,5)+[v for v in side if hi<v<cap]))
        vs=sorted(set(levels+[(v-lo)/(hi-lo) for v in side if lo<v<hi]))
        frame=lower+[lerp(lo,hi,v) for v in vs[1:-1]]+upper
        back.levels=sorted(set(levels+side+rng(.919,1,5))) if hatch else frame
        def sill(u):
            # Lower edge of the glass. Only the Sting Ray dips at the corners.
            return lo-(.080*abs(u)**5 if model=='corvette' else 0)
        def outer_sill(t):return lerp(sill(1),lo,smooth(t))
        def pane(u,v):return back(u*cut(v),lerp(sill(u),hi,v))
        grid('Glass',[[pane(u,v) for u in us] for v in vs],Z+Y)
        seal(pane,1,.010 if hatch else .015 if classic else .010 if model=='charger' else .012,us,vs)
        if rounded or panoramic:
            pipe('Cabin',[pane(u,.94)-Z*.021 for u in us],.011,6)
    bottom=back_band(cut(0))
    head=back_band(cut(1))
    # Bridge the glass and the two sail panels to the leading edge of the deck.
    if not wagon:
        with group('Cowl'):
            z=Rear+.001
            grid('Paint',[[back(u,0),V((u*crown(z),top(z)+.036*(1-u*u)+sting_spine(u,z),z))] for u in bottom],Y)
    with group('Trunk' if hatch else 'Top'):
        def foot_level(u):
            # The trim runs down from the glass to the point of each sail.
            # The vinyl and the deck share this boundary.
            return lo*(1-clamp((abs(u)-cut(0))/(1-cut(0))))**1.23
        def surround(rows,normal):
            grid('Roof',rows,normal)
            if model in ROUND_ROOFS:
                grid('Cabin',[[pillar_liner(p) for p in row] for row in rows],-normal)
        if model=='charger':
            grid('Paint',[[back(u,v/lo*foot_level(u)) for u in bottom] for v in lower],Z+Y)
        elif hatch:
            grid('Roof',[[back(lerp(x*half,u,v/lo),v)
                          for u,x in zip(bottom,span)] for v in lower],Z+Y)
        else:
            # Match each column to the sill of the glass above it.
            sills=[outer_sill(t) for t in rng(1,0,count)][:-1]+[sill(u) for u in us]+[outer_sill(t) for t in rng(0,1,count)][1:]
            surround([[back(u,v/lo*foot) for u,foot in zip(bottom,sills)] for v in lower],Z+Y)
        # Fan the header back out to the roof's original vertices.
        surround([[back(lerp(u,x*half,(v-hi)/(cap-hi)),v)
                      for u,x in zip(head,span)] for v in upper],Z+Y)
        for s in (-1,1):
            surround([[back(s*lerp(cut(v),half,t),lerp(outer_sill(t),hi,v)) for t in rng(0,1,count)] for v in vs],Z+Y+X*s*.6)
            if model in ROUND_ROOFS:
                # Turn the upholstery into the seal around the back window.
                rim=([pane(s*t,0) for t in rng(0,1,len(us)//2)]+[pane(s,v) for v in vs[1:]]+
                     [pane(s*t,1) for t in rng(1,0,len(us)//2)[1:]])
                grid('Seal',[[p,pillar_liner(p)] for p in rim],-X*s)
            if model=='charger':
                foot_us=rng(cut(0),1,count)
                grid('Roof',[[back(s*u,lerp(foot_level(u),lo,v/lo)) for u in foot_us] for v in lower],Z+Y)
                foot=[back(s*u,foot_level(u))+Y*.002 for u in foot_us]
                foot[-1]=sail_joint(s,back(s,0))
                pipe('Nickel',foot,.0057,8)
            if hatch:
                edge=[back(s*half,v) for v in frame]
                pipe('Seal',edge,.005,6)
                grid('Paint',[[e,e-Z*(.032-.026*(v/cap)**9)] for e,v in zip(edge,frame)],X*s)
    with group("Top"):
        if hatch:
            # Keep the drip rail fixed above the top hinge. End the opening
            # below the headliner so the panel rolls out under the rail.
            # Ease the fixed jamb into the nearest existing roof column.
            gap=round(acos(DELIVERY_JAMB)*(len(xs)-1)/pi)
            split=xs[-gap-1]
            def jamb(v):return lerp(DELIVERY_JAMB,split,clamp((v-.919)/.081))
            brow=[back(u*DELIVERY_JAMB,.919) for u in xs]
            grid("Roof",[[back(u*jamb(v)/split,v) for u in xs[gap:-gap]]
                         for v in back.levels if v>=.919],Z+Y)
            # Recess a flexible lip behind the moving top edge.
            grid("Seal",[[p-Z*.005,back(u*DELIVERY_JAMB,cap)-Z*.010-Y*.004]
                         for p,u in zip(brow,xs)],Z)
            pipe("Seal",[p-Z*.005 for p in brow],.0065,7)
            pipe("Roof",[back(u*DELIVERY_JAMB,.964)+Z*.003 for u in xs],.0048,7)
        for s in (-1,1):
            if hatch:
                grid('Roof',[[back(s*lerp(jamb(v),1,(u-split)/(1-split)),v)
                             for u in xs[-gap-1:]] for v in back.levels],Z+X*s)
                post=[back(s*jamb(v),v) for v in back.levels]
                grid("Paint",[[p,p-Z*.035] for p in post],-X*s)
                pipe('Seal',[p-Z*.013 for p in post],.008,6)
            if model=='charger':
                # Carry the drip rail through the corner without a gap.
                ridge=[sail_joint(s,back(s,v))+(X*s*.010-Y*.008)*v**9 for v in levels]
                pipe('Polish',ridge,.006,8)
                ball('Nickel',ridge[0],(.0065,.0065,.0065),10,6)
            elif model in SAILS:
                pipe('Polish',[back(s*.998,v)+X*s*.002 for v in levels],.006,7)
        ts=[0,.009,.023,.049,.082,.13,.19,.26,.34,.42,.5,.58,.66,.74,.81,.87,.918,.951,.977,.991,1]
        if model in ROUND_ROOFS:ts=coupe_stations
        elif model!='mustang':ts=rng(0,1,40)
        grid("Roof",[[roof(x,t) for x in xs] for t in ts],Y)
        def lining(x,t):
            # Tuck the front corners under the pillar upholstery, clear
            # of the outer paint on upright and reverse-rake screens.
            if model in ROUND_ROOFS:
                return roof(x*(1-.034*x**8),t)-Y*.030+Z*(.009-.020*t)
            return roof(x*(1-.029*abs(x)**8*(1-t)**6),t)-Y*.030+Z*(.006-.012*t)
        grid('Cabin',[[lining(x,t) for x in xs] for t in ts],-Y)
        for t in (0,1):
            grid('Cabin',[[lining(u,t),roof(u,t)] for u in xs],Z if t==0 else -Z)
            inset=Z*.016 if t==0 else O
            pipe('Cabin',[lining(u,t)+inset for u in xs],.015,7)
        for t in (.18,.5,.82):
            pipe('Cabin',[lining(u*.973,t) for u in xs],.003,6)
        if model=='tempest':
            # Feet sit directly on the curved roof skin.
            for s in (-1,1):
                edge=[]
                for t in (.232,.572,.908):
                    foot=roof(s*.888,t)
                    post=foot+Y*.104
                    ball('Seal',foot,(.027,.011,.037),12,6)
                    line('Chrome',foot,post,.011,8)
                    edge.append(post)
                    if s<0:
                        pipe('Alloy',[post.lerp(roof(.888,t)+Y*.104,f)+Y*.016*sin(pi*f) for f in rng(0,1,12)],.009,7)
                pipe('Chrome',spline(edge,12),.010,8)
        for s in (-1,1):
            eave=[roof(s,t) for t in ts]
            drop=glass_reveal()
            pipe('Cabin',[p-X*s*.033-Y*(drop-.011) for p in eave],.018,7)
            _cabin_side(s,front,back,along,start,end,eave)

def glass_reveal():
    return {'merc':.083,'old88':.071,'starliner':.062,'ranchero':.058,
            'elcamino':.056,'tbird':.066,'buick':.047,'delivery':.051}.get(model,.037)

def _meeting_strip(s,along,vs,reveal,latch):
    # Only the fixed side carries the polished upright. The flexible lip
    # contacts the rubber edge of the moving door all the way up its rake.
    out=X*s
    def strip(profile,lift):
        return [[along(s,lerp(DB,latch,v)+z,v)+out*x-Y*((reveal-lift)*v)
                 for z,x in profile] for v in vs]
    steel=model in POSTS
    end=.005 if steel else .015
    rubber=strip([(-.005,-.003),(-.003,.002),(end,.002),(end,-.005)],.004)
    rubber.insert(0,[p-Y*.004 for p in rubber[0]])
    grid('Seal',rubber,loop=True)
    plate('Seal',rubber[-1],Y)
    plate('Seal',rubber[0],-Y)
    if not steel:
        grid('Chrome',strip([(.001,.002),(.002,.007),(.011,.007),(.013,.002)],.003),out)

def _cabin_side(s,front,back,along,start,end,eave):
    """Cut the door, quarter glass and steel posts from the same side surface."""
    door='DoorLeft' if s<0 else 'DoorRight'
    a=front(s,1).z
    b=back(s,1).z
    latch=DB+BAR_INCLINE.get(model,0)
    post=POSTS.get(model,.012)
    reveal=glass_reveal()
    vent=model not in VENTLESS
    vs=front.levels
    out=X*s
    def channel(z,v):
        return along(s,z,v)-Y*(reveal*v)

    # The glass sits below the roof rebate. On a raked screen a constant
    # horizontal offset would make the post much wider at its upper end.
    def leading_z(v):
        t=clamp((v-.8)/.2)
        radius=.018 if vent else .043
        toe=.052 if model in PANORAMIC else .074
        return front(s,v).z+lerp(toe,.047,v)+radius*(1-sqrt(max(0,1-t*t)))

    # A single return joins the windscreen, door seal and roof lip. Only
    # the soft edge reaches the glass, clear of the moving window frame.
    post_rows=[]
    gasket=[]
    for v in vs:
        z=leading_z(v)
        p=front(s,v)
        q=channel(z-.016,v)
        post_rows.append([p,q])
        gasket.append([q-out*.006,q+out*.002,channel(z+.002,v)-out*.002,
                       channel(z+.002,v)-out*.009])
    grid('Roof',post_rows,out)
    grid('Seal',gasket,loop=True)
    plate('Seal',gasket[-1],Y)
    plate('Seal',gasket[0],-Y)
    pipe('Cabin',[p.lerp(q,.55)-out*.021 for p,q in post_rows],.018,7)
    p,q=post_rows[-1]
    joint=latch+(.002 if model in POSTS else .012)
    brow=along(s,q.z,1)
    cap=[p]+[e for e in eave if a+.0001<e.z<brow.z-.0001]+[brow,q]
    plate('Roof',cap,out)
    lip=[brow]+[e for e in eave if brow.z+.001<e.z<joint-.001]+[along(s,joint,1)]
    grid('Roof',[[p,p-Y*(reveal-.011)] for p in lip],out)
    grid('Seal',[[p-Y*(reveal-.011),p-Y*(reveal+.004)-out*.003] for p in lip],out)
    # Stop the pillar moulding at the gutter, with a short curved join
    # on the wraparound screens. The two strips share the endpoint.
    rail=a+.019
    eave=[along(s,rail,1)]+[e for e in eave if e.z>rail+.009]
    bright=[]
    for (p,q),v in zip(post_rows,vs):
        t=smooth((v-.82)/.18)
        rail_point=along(s,p.z+.019,v)+out*(.009 if model=='rambler' else .014)-Y*.007
        bright.append((p.lerp(q,.38)+out*.006).lerp(rail_point,t))
    pipe('Chrome',bright,.007 if classic else .0055,8)
    if model not in ('210','rambler','mustang','old88','merc'):
        rail_path=[p for p in eave if p.z<DB-.017] if model=='corvette' else eave
        pipe('Chrome',[p+out*.014-Y*.007 for p in rail_path],.0074,7)

    def quarter_end(right,tright,v):
        z=lerp(right,tright,v)
        if model in ROUND_ROOFS:
            # Swept quarter light with a short radius where it meets the sill.
            return tright+(right-tright)*sqrt(max(0,1-v*v))-.197*v*(1-v)-.032*(1-v)**9
        if model in ('torino','cyclone','barracuda','avanti'):
            power={'avanti':.53,'barracuda':.41}.get(model,.48)
            return lerp(right,tright,v**power)
        if model=='gs':
            return min(back(s,v).z-.055,z+.362*max(0,sin(pi*v))**.86)
        if model in ('d330','savoy'):
            # The trailing corner turns inward just before the sill.
            return z-(.075 if model=='d330' else .036)*(1-smooth(v/.235))
        curve=(.052 if model in ('210','belair','custom')
               else .026 if model=='starliner' else 0)
        return z+curve*sin(pi*v)

    def draw(left,right,tleft,tright,glass=True,first=False,last=False,roundness=.031,leading=None):
        quarter=glass and left>DB
        moving=glass and not quarter
        hardtop=model not in POSTS
        meeting=moving and right==DB-.005
        def limits(v):
            l=leading_z(v) if first else lerp(left,tleft,v)
            r=back(s,v).z if last else lerp(right,tright,v)
            if leading:l=leading(v)
            if not glass:return l,r
            if quarter:r=quarter_end(right,tright,v)
            far=0
            if quarter:
                far=min((r-l)*.20,roundness)*(.22*(1-v)**12+v**8)
                if model in ROUND_ROOFS:far=0
                if model in NOTCHBACK:far=.023*v**12+.011*(1-v)**12
                if model in ('mustang','rambler'):
                    depth,bend=(.081,.27) if model=='mustang' else (.086,.28)
                    t=clamp(1-(1-v)/bend)
                    far=depth*(1-sqrt(max(0,1-t*t)))
                    if model=='mustang':far+=.011*(1-v)**9
                if model=='gs':far*=.24
                if model=='avanti':far+=.046*(1-v)**5
                if wagon and right<Zr:far=0
            return l,r-far
        def point(u,v):
            if last and u==1:return back(s,v)
            z=lerp(*limits(v),u)
            if last:return along(s,z,v)-Y*(reveal*v*(1-u))
            return channel(z,v)
        us=rng(0,1,15 if glass or last else 3)
        if last and model!='mustang':
            # Match every crown station across the top of the C-pillar.
            left_z,right_z=limits(1)
            us=sorted(set(us+[(p.z-left_z)/(right_z-left_z) for p in eave
                              if left_z+.0001<p.z<right_z-.0001]))
        rows=[[point(u,v) for u in us] for v in vs]
        head=rows[-1]
        if last and model in ROUND_ROOFS:
            grid('Cabin',[[pillar_liner(p) for p in row] for row in rows],-out)
            grid('Seal',[[row[0],pillar_liner(row[0])] for row in rows],-Z)
            grid('Cabin',[[pillar_liner(p),pillar_liner(along(s,p.z,1))] for p in head[:-1]],-out)
        if not moving:
            # The pillar rises to full height where it meets the back
            # glass. Close the final triangular corner without a folded quad.
            top=head[:-1] if last else head
            grid('Roof',[[q,along(s,q.z,1)] for q in top],X*s)
            if last:plate('Roof',[head[-2],along(s,head[-2].z,1),head[-1]],X*s)
        if glass:
            if meeting:
                pipe('Seal',[row[-1] for row in rows],.0038,8)
            if quarter:
                border=head+[row[-1] for row in rows[-2::-1]]
                if not hardtop:border=[row[0] for row in rows[:-1]]+border
            else:
                # Carry the perimeter across the header. The vent and drop
                # glass share one divider instead of two chrome outlines.
                border=([row[0] for row in rows[:-1]] if first else [])+head
            width=.0055 if model=='mustang' else .009 if classic else .007
            pipe('Seal',border,width,8)
            if model!='mustang':
                pipe('Chrome',[q+X*s*.006 for q in border],.006 if classic else .0043,8)
            elif first:
                pipe('Chrome',[row[0]+X*s*.006 for row in rows],.0043,7)
            if quarter and model in ('210','mustang','rambler','old88','merc'):
                # One continuous drip rail follows the upper rear radius.
                z=head[-1].z
                off=X*s*(.009 if model=='rambler' else .014)
                gutter=[p+off-Y*.007 for p in eave if p.z<z-.12]
                gutter.extend(along(s,z-d,1)+off-Y*.007 for d in (.081,.046,.022))
                for row,v in zip(reversed(rows),reversed(vs)):
                    gutter.append(row[-1]+off+Y*((reveal-.007)*v**5)+Z*(.023*(1-v**5)))
                gutter[-2:]=[along(s,rows[0][-1].z+.020,0)+off+Y*.006]
                pipe('Chrome',spline(gutter,3),.0074,8)
        if not glass and last and model=='tbird':
            # Open the hardtop around the porthole. Use a ring of quads,
            # so the view through it is clear from inside the cabin too.
            c=point(.475,.525)
            path=([point(u,0) for u in us[:-1]]+[point(1,v) for v in vs[:-1]]+
                  [point(u,1) for u in us[:0:-1]]+[point(0,v) for v in vs[:0:-1]])
            radius=.099
            normal=V((s,.195,0)).normalized()
            rimloop=[c+((q-c)-normal*(q-c).dot(normal)).normalized()*radius for q in path]
            grid('Roof',[[p.lerp(q,t) for p,q in zip(rimloop,path)] for t in rng(0,1,6)],s*X,loop=True)
            pipe('Seal',rimloop,.011,7,True)
            pipe('Chrome',[p+normal*.009 for p in rimloop],.0085,7,True)
            plate('Glass',rimloop,normal)
            return
        grid('Glass' if glass else 'Roof',rows,X*s)
        return lambda v:limits(v)[1]

    # The waist moulding and the horizontal ledge above the door card
    # belong to the moving leaf. Split even when a line looks continuous.
    def sill(z):
        if z<start:
            p=V((s*hoodwidth(hoodend),top(hoodend),hoodend))
            return p.lerp(front(s,0),clamp((z-hoodend)/(start-hoodend)))
        if z>end:
            p=V((s*crown(Rear),top(Rear),Rear))
            return back(s,0).lerp(p,clamp((z-end)/(Rear-end)))
        return along(s,z,0)
    cuts=[(hoodend,DA-.0038,'Fenders'),(DA+.0028,DB-.0028,door),(DB+.0038,Rear,'Fenders')]
    if model in ('f85','tempest'):
        cuts[-1]=(DB+.0038,Zr-.254,'Fenders')
        cuts.append((Zr-.246,Rear,'Fenders'))
    for lo,hi,parent in cuts:
        if hi<=lo:continue
        with group(parent):
            zz=sorted({*rng(lo,hi,max(5,ceil((hi-lo)*19))),*(z for z in (start,end) if lo<z<hi)})
            ledge=[sill(z) for z in zz]
            if parent==door:
                for p in ledge:
                    p.y-=.035*(1-smooth((p.z-start-.014)/.101))
                # The recessed door shoulder clears the fixed cowl. A
                # flexible return closes the space below the vent glass.
                foot=[sill(z) for z in rng(start, start+.125, 12)]
                grid('Seal',[[q+Y*.002,q-out*.004-Y*(.006+.035*(1-smooth((q.z-start-.014)/.101)))]
                             for q in foot],out)
            grid('Paint',[[corner(s,z,1),q] for q,z in zip(ledge,zz)],Y)
            grid('Cabin',[[q-X*s*.020-Y*.002,q-Y*.061-X*s*.026] for q in ledge],-X*s)
            lhs=max(lo+.002,leading_z(0));rhs=min(hi-.002,end)
            if rhs>lhs+.01:
                zs=rng(lhs,rhs,max(4,ceil((rhs-lhs)*22)))
                if parent=='Fenders' and lo>DB and model in ('210','charger'):
                    if model=='210':chevy_divider(s,sill)
                    blend=[smooth((end-z)/.121) for z in zs]
                    trim=[sail_joint(s,sill(z))+X*s*.008*f for z,f in zip(zs,blend)]
                    pipe('Nickel',trim,[.006+(.004 if classic else .0025)*f for f in blend],8)
                    pipe('Polish',[p+(Y*.006+X*s*.003)*f for p,f in zip(trim,blend)],.004,7)
                else:
                    trim=[sill(z)+X*s*.008+Y*.001 for z in zs]
                    grid('Nickel',[[p-Y*.002,p-X*s*.010-Y*.005] for p in trim],Y)
                    pipe('Nickel',trim,.010 if classic else .0085,7)
                    pipe('Polish',[p+Y*.006+X*s*.003 for p in trim],.004,6)
            if model in ('rambler','old88','merc') and parent=='Fenders' and lo>DB:
                # Return the rear window ledge into the quarter upholstery.
                lining=[]
                for q in ledge:
                    # Lift the card above the rear tire at full compression.
                    wheel=smooth((q.z-Zr+.58)/.232)
                    foot=lerp(door_floor(q.z)+.01,T+.093,wheel)
                    edge=q-X*s*.078-Y*.012
                    lining.append([q-Y*.002,edge,V((edge.x,foot,q.z))])
                grid('Cabin',lining,-X*s,soft=False)
            if parent==door:
                grid('Cabin',[[q-Y*.002,V((s*(hw-.144),Belt-.062,z))] for z,q in zip(zz,ledge)],Y)
    with group(door):
        if vent:
            # Distance from the A-pillar foot and lean of the division bar.
            # Keep the small top of the vent clear of the rolled glass corner.
            width,lean={
                '210':(.245,.0),'belair':(.215,-.008),'delivery':(.218,-.006),
                'custom':(.207,-.032),'buick':(.200,-.032),'tbird':(.21,-.026),
                'rambler':(.25,.010),'starliner':(.253,.108),'avanti':(.24,.116),
                'mustang':(.24,.092),'signet':(.23,.078),'galaxie':(.25,.102),
                'riviera':(.25,.09),'d330':(.25,.067),'savoy':(.24,.072),
                'charger':(.24,.085),'camaro':(.25,.055),'dart':(.24,.07),
                'fairlane':(.25,.093),'coronet':(.25,.081),'barracuda':(.245,.046),
                'impala':(.24,.041),'nova':(.24,.034),'falcon':(.24,.016),
                'comet':(.24,.014),'corvette':(.21,.031),'442':(.24,.03)
            }.get(model,(.242,.023))
            tip=min(latch-.167,max(leading_z(1)+.029,start+width+lean))
            bot=tip-lean
            draw(start,bot-.008,a,tip-.008,first=True)
            draw(bot+.008,DB-.005,tip+.008,latch-.005)
            bar=[channel(lerp(bot,tip,v),v) for v in vs]
            grid('Seal',[[p+Z*z+out*x for z,x in
                          ((-.011,-.005),(-.011,.003),(.011,.003),(.011,-.005))]
                         for p in bar],loop=True)
            pipe('Chrome',[p+out*.005 for p in bar],.008,8)
            latch_base=along(s,lerp(bot,tip,.202),.202)-Y*(reveal*.202)
            knob=latch_base-X*s*.016
            cyl('Chrome',latch_base-X*s*.007,X,.010,.022,12,.001)
            line("Nickel",knob,knob-Z*.049,.006,6)
        else:
            draw(start,DB-.005,a,latch-.005,first=True)
    _meeting_strip(s,along,vs,reveal,latch)
    vs=back.levels
    if post>.012:
        draw(DB+.002,DB+post,latch+.002,latch+post,False)
        if model in ('210','custom','merc','old88','avanti'):
            pipe('Chrome',[channel(lerp(DB,latch,v)+.014,v)+X*s*.005 for v in vs],.004,6)
    base=DB+post
    head=latch+post
    q0=min(F+cab.quarter_base*L,end-.029)
    q1=min(F+cab.quarter_top*L,b-.021)
    def edge(v):return lerp(base,head,v)
    if cab.quarter_top and q0>base+.028 and q1>head+.018:
        if wagon:
            rear_cut=Zr-.25
            upper_cut=rear_cut-(.316 if model=='tempest' else .293)
            draw(base,rear_cut-.033,head,upper_cut-.033)
            draw(rear_cut-.033,rear_cut+.031,upper_cut-.033,upper_cut+.031,False)
            edge=draw(rear_cut+.031,q0,upper_cut+.031,q1,roundness=.047)
        else:
            edge=draw(base,q0,head,q1,roundness=.117 if model in ROUND_ROOFS else .069 if classic or model in ('camaro','firebird','javelin','gs','cougar','charger') else .046)
        base,head=q0,q1
    draw(base,end,head,b,False,last=True,leading=edge)
    # Project the sail ornaments onto the same tapered panel as the skin.
    def sail(z,v):
        l=edge(v)
        u=clamp((z-l)/(back(s,v).z-l))
        return along(s,z,v)-Y*(reveal*v*(1-u))
    if model=='charger':
        # The small script sits on the sail, clear of the quarter window.
        z=lerp(base,head,.19)+.217
        node('SailLeft' if s<0 else 'SailRight',sail(z,.19)+X*s*.008)
    if model in ('torino','cyclone'):
        for j in range(5 if model=='torino' else 3):
            pts=[]
            for v in rng(.43,.81,11):
                z=lerp(base,head,v**.48)+.058+j*(.036 if model=='torino' else .055)
                pts.append(sail(z,v)+X*s*.004)
            pipe('Shadow',pts,.010,7)
            pipe('Polish' if model=='torino' else 'Paint',[p+Z*.009+X*s*.005 for p in pts],.007,6)
    if model in ('corvette','avanti','amx','gp','riviera'):
        train=.246 if model=='amx' else .58
        p=sail(lerp(lerp(base,head,train),back(s,train).z,.38 if model=='amx' else .44),train)
        if model=='corvette':
            for v in (.44,.69):
                # A pair of simulated cooling slots in the Sting Ray pillar.
                z=lerp(base,head,v)+.044
                for delta in rng(-.065,.065,7):
                    row=[sail(z+u,v+delta)+s*X*.004 for u in rng(.0,.046,6)]
                    pipe('Iron',row,.004,5)
        elif model=='amx':
            # Turn the medallion onto the sail so its lower rim stays
            # above the paint and its upper rim sits against the panel.
            n=(sail(p.z,train+.01)-p).cross(sail(p.z+.01,train)-p).normalized()*s
            across=Y.cross(n).normalized()
            up=n.cross(across)
            # Each quarter wears a thin circular outline around the
            # separate AMX letters. The body paint shows through the ring.
            def on_sail(u,v):
                # Project the ornament onto the curved quarter. A flat
                # badge leaves individual letters above the paint.
                a=p+across*u+up*v
                lo,hi=0,1
                for _ in range(14):
                    t=(lo+hi)*.5
                    if sail(a.z,t).y<a.y:lo=t
                    else:hi=t
                return sail(a.z,(lo+hi)*.5)
            ring=[on_sail(.074*cos(t),.074*sin(t)) for t in rng(0,tau,48)[:-1]]
            pipe('Black',[q+n*.003 for q in ring],.0048,7,True)
            pipe('Nickel',[q+n*.006 for q in ring],.0031,7,True)
            def mark(u,v):return on_sail(u*.0022,v*.0016)+n*.00225
            for stroke in (((-30,-9),(-24,10),(-18,-9)),((-28,-2),(-20,-2)),
                           ((-12,-9),(-12,10),(-4,0),(4,10),(4,-9)),((12,-9),(27,10)),
                           ((12,10),(27,-9))):
                pipe('Black',[mark(a,b) for a,b in stroke],.0036,6)
                pipe('Nickel',[mark(a,b)+n*.003 for a,b in stroke],.0024,6)
        else:
            q=p+X*s*.009
            for d in (-1,1):line('Polish',q+Y*.029+Z*d*.017,q-Y*.03,.0045)
            ball('Blue' if model=='avanti' else 'Ruby',q,(.004,.015,.008),12,6)

