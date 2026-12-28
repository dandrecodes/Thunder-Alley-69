"""Body, trim, cockpit and opening panels for the Bellflower fleet."""
from coachwork import *
import coachwork
import instruments
# Windshield base, roof lead and trail, rear glass base, front door cut, belt height, upper greenhouse width.
GLASS={
 'post':(.299,.345,.682,.798,.565,.656,.798),
 'sedan':(.322,.402,.666,.763,.603,.676,.79),
 'pony':(.367,.458,.652,.752,.626,.64,.765),
 'tunnel':(.368,.464,.661,.787,.603,.666,.764),
 'hardtop':(.324,.414,.664,.756,.594,.675,.797),
 'flying':(.338,.434,.644,.786,.604,.681,.769),
 'rod':(.415,.434,.677,.69,.653,.638,.738),
 'buck':(.395,.407,.622,.646,.621,.603,.69),
 'fat':(.344,.411,.632,.784,.618,.617,.735),
 'chop':(.315,.382,.639,.836,.563,.654,.781),
 'slope':(.344,.44,.642,.803,.607,.652,.748),
 'truck':(.316,.358,.555,.589,.565,.586,.833),
 'fin':(.303,.354,.684,.791,.579,.655,.832),
 'panel':(.324,.389,.872,.916,.587,.652,.828),
 'ute':(.323,.404,.574,.609,.567,.664,.786),
 'wagon':(.318,.402,.869,.919,.557,.667,.806),
 'wide':(.339,.421,.658,.756,.599,.682,.804),
 'bird':(.361,.433,.641,.714,.595,.666,.806),
 'glass':(.389,.466,.642,.781,.657,.662,.73),
 'vette':(.409,.499,.657,.805,.661,.658,.71),
 'fast':(.349,.453,.624,.823,.625,.673,.753),
 'stub':(.39,.487,.626,.80,.659,.678,.758)
}
# Specific pressings, independent of wheelbase and cabin family.
OFFSETS={
 'corvette':(-.019,-.021,.055,.015,0,0,-.110),
 'falcon':(-.022,-.008,.014,.017,-.002,-.006,.024),'mustang':(-.032,-.009,.005,.025,-.018,.014,-.011),
 'charger':(-.054,-.044,-.021,.035,-.035,.018,-.029),'belair':(.003,.002,-.008,.012,.004,-.003,.003),
 'coronet':(.012,.003,-.017,.004,.005,.0,-.021),'nova':(.008,.011,-.017,-.016,.006,.001,-.018),
 'avanti':(.0,.01,.017,.02,.001,.008,-.016),'fairlane':(.01,.007,-.02,-.01,.01,.006,.02),
 'barracuda':(-.011,-.006,.008,.03,.006,-.014,.003),'javelin':(.018,.022,.021,-.012,.019,.011,-.006),
 'chevelle':(.005,.009,.001,-.01,.006,-.01,.006),'gto':(.003,.006,.012,.009,.014,.011,.0),
 '442':(.007,.006,.009,-.005,-.005,-.016,.014),'gs':(.024,.014,-.011,-.007,.016,.002,-.018),
 'gp':(.027,.018,-.012,-.018,.022,.006,-.009),'comet':(.016,.012,-.008,-.005,.009,-.01,-.016),
 'cougar':(-.006,-.005,-.003,-.011,-.003,.014,.015),'camaro':(-.009,-.005,-.002,.019,.0,.009,.015),
 'starliner':(.007,-.008,-.013,-.014,.01,.011,-.008),'rambler':(-.028,-.021,.034,.014,.001,.007,.04),
 'buick':(-.033,-.067,.039,.014,-.039,-.015,.059),'riviera':(.023,.032,.017,-.01,.003,.005,-.017),
 'old88':(-.007,-.025,.007,-.034,-.011,.014,.021),'merc':(.009,-.001,.002,-.011,.003,.017,-.012),
 'custom':(-.004,.001,.012,.014,-.014,-.018,.005),'galaxie':(-.019,-.033,.021,-.017,.002,.017,.028),
 'gtx':(.003,.007,.006,.018,.001,.002,.001),'delivery':(-.031,-.031,.003,.008,-.009,.001,.012),
 'firebird':(-.013,-.008,-.006,.022,-.002,.009,.014),'impala':(-.005,-.006,.006,-.004,.002,.014,.013),
 'torino':(.006,.014,-.004,.003,.001,.012,.002),'cyclone':(.009,-.001,-.01,-.018,-.006,.008,-.013),
 'runner':(-.004,.001,.003,-.029,-.006,-.003,.024),'willys':(.01,.005,-.021,.003,.036,.012,.013)
}
def setup(row):
    global model,year,make,shape,L,W,H,B,A,T,F,Rr,Zf,Zr,SW,SWt,RearT,Rear,DA,DB,Belt,topW
    global classic,early,fast,open_top,truck,wagon,rod,rear_fin,hw,front,taillight,output,roofheight,hoodend,hf
    model=row[0];year=int(row[1]);make=row[2];shape=row[4]
    L,W,H,B,A,T=[float(t)*inch for t in row[5:11]]
    PALETTE['Paint']=(row[16],.36,.235)
    PALETTE['Roof']=(row[17],.22,.255)
    # The Chevrolets carry a yellower amber than the shared lens.
    PALETTE['AmberGlass']=('b8650c',.16,.19) if make=='Chevrolet' else ('da4308',.21,.158)
    F=-L*.5;Rr=-F;hw=W/2;Zf=F+A;Zr=Zf+B
    sw,wt,rt,r,db,h,topW=[i+j for i,j in zip(GLASS[shape],OFFSETS.get(model,[0]*7))]
    SW,SWt,RearT,Rear,DB=[F+t*L for t in [sw,wt,rt,r,db]]
    DA=SW+(.047 if model=='210' else .035 if model=='mustang' else .012)
    DB=min(DB,Zr-T*.5-.085)
    Belt=H*h
    front,taillight=row[18],row[19]
    classic=year<=1959
    rod=shape in ('buck','rod')
    early=shape in ('fat','rod','buck','truck')
    fast=shape in ('fast','vette','stub','glass','slope','chop','flying')
    open_top=rod
    wagon=shape in ('wagon','panel')
    truck=shape in ('truck','ute','buck')
    rear_fin=shape=='fin' or model in ['buick','tbird','delivery','210']
    roofheight=H-(.091 if classic else .059)
    if model in ('buick','falcon','galaxie','ranchero','d330','runner','nova','biscayne','comet','gtx','impala','f85','tempest'):roofheight=H-.048
    hoodend=SW-.083
    hf=F+(.169 if not early else .206)
    if not early:configure_cabin()
    if model=='corvette':sting_layout()
def sting_edge(t):return 1-.86*t**.85
def sting_spine(x,z):
    # The Sting Ray coupe carries its roof down the deck in a tapering
    # spine. The glass, its lower rail and the lid share this rise.
    if model!='corvette':return 0
    t=clamp((z-Rear-.005)/(Rr-.149-Rear))
    # A narrow ridge stays proud between the two valleys of the deck.
    # Its two edges start at the points of the glass and close toward the
    # tail. The center ridge is folded, not rounded.
    edge=sting_edge(t)
    rise=.146*(1-t)**1.4*max(0,1-(x/edge)**2)**lerp(1.5,1.03,smooth(t/.22))+.015*exp(-abs(x)/.075)*smooth(t/.50)
    return rise-.022*exp(-((abs(x)-.70)/.17)**2)*(1-abs(x)**9)*smooth(t/.22)*smooth((1-t)/.55)
def swell(z):
    return max(exp(-((z-Zr)/.67)**2),.73*exp(-((z-Zf)/.68)**2))
def top(z):
    t=(z-F)/L
    n=.0
    if t<.35:n=-((.35-t)/.35)**2*(.082 if classic else .042)
    if model in ('corvette','avanti'):n-=.125*max(0,1-t/.32)
    if model=='corvette':n-=.079*smooth((.184-t)/.184)
    if model in ('charger','camaro','firebird','mustang','barracuda','runner','javelin','cougar','amx','gs','gto','chevelle','corvette'):
        n+=.05*exp(-((z-Zr+.13)/.61)**2)+(.024 if model=='charger' else .014)*exp(-((z-Zf)/.44)**2)
    if t>.73:
        n+=(.017 if rear_fin else -.051)*smooth((t-.73)/.27)
    if model in ('old88','merc'):
        n-=.088*smooth((.34-t)/.34)+.181*smooth((t-.65)/.35)+.081*smooth((t-.917)/.091)
    if model=='buick':n+=.011*smooth((t-.58)/.42)-buick_fall(z)
    if model=='tbird':n-=.059*smooth((t-.625)/.359)
    if model=='falcon':n+=.058*smooth((t-.73)/.227)
    if model in ('firebird','corvette','avanti'):n-=.076*smooth((t-.78)/.22)
    if model=='corvette':n-=.0215*clamp((.46-(Rr-z))/.316)**2
    if model=='charger':n+=.005*exp(-((z-Zr+.13)/.61)**2)-.013*exp(-((z+.20)/.69)**2)
    if early:n-=.119*(1-exp(-((z-.02)/1.1)**2))
    if model=='mustang':
        # The hardtop has a straight cowl and a short kick behind the
        # door handle. Carry it out across the deck at almost full height.
        # Keep the hinge and firewall heights fixed for engine swaps.
        if z<=hoodend:
            return .816697+.0335083*(1-(1-clamp((z-hf)/(hoodend-hf)))**2.15)
        return .8502053+.018*smooth((z-hoodend)/.22)+.042*smooth((z-.613)/.206)-.054*smooth((z-Zr+.183)/(Rr-.144-Zr+.183))
    return Belt+n-waist_drop(z)
def width(z):
    f=smooth((.396-(z-F))/.405)
    r=smooth((.449-(Rr-z))/.455)
    band=1-.078*f-.059*r
    if shape in ('fast','pony','tunnel','flying','glass','vette','stub'):band+=.041*(swell(z)-1)
    if shape in ('chop','fat'):band-=.068*f+.085*r
    if model in ('old88','merc'):band+=.046*swell(z)-.036
    if model in ('charger','chevelle','camaro','gto','firebird','gs','442','amx','javelin','gtx','fairlane','coronet','barracuda','cyclone','torino','runner'):
        band+=.031*exp(-((z-Zr)/.68)**2)-.018*exp(-((z-.24)/.71)**2)
    if model=='corvette':band-=.066*smooth((.50-(Rr-z))/.50)
    if model=='charger':band+=.025*exp(-((z-Zr)/.58)**2)-.029*exp(-((z-.25)/.81)**2)
    if early:band-=.082*(1-swell(z))
    return hw*band
def crown(z):
    if model=='delivery' and z>DB:
        return lerp(width(z)*.782,hw*.805,smooth((z-DB)/(Rear-.036-DB)))
    if model=='buick' and z>Rear+.010:
        return lerp(width(z)*.782,.542,smooth((z-Rear-.010)/(Rr-.154-Rear)))
    return width(z)*(.782 if classic else .816)
def hoodwidth(z):
    if model=='mustang':
        return lerp(.573,.660178,clamp((z-hf)/(hoodend-hf)))
    span=hw*((.487 if early else .666 if classic else .713)+.052*clamp((z-F)/(SW-F)))
    if model in ('old88','merc'):
        # Keep the hinges and cowl fixed as the hood tapers to the grille.
        span=lerp(.548 if model=='merc' else .545,span,smooth((z-hf)/(hoodend-hf)))
    return span
def hoodcenter(z):
    t=clamp((z-hf)/(hoodend-hf))
    height=lerp(top(hf)+(.076 if classic else .041),top(hoodend)+.024,t)+.029*sin(pi*t)-.022*smooth(1-t*8)+(.056 if early else 0)
    # The pre-1951 hoods stand proud between the individual fender tops.
    height+={'merc':.068,'old88':.044,'starliner':.028}.get(model,0)*(1-smooth(t))
    return height

def hood_skin(x,z):
    h=lerp(hoodcenter(z),top(z),.49*x*x+.51*abs(x)**(6 if classic else 9))
    if model in _NOSES:h+=factory_hood_shape(x,z)
    if model in ('old88','merc'):h+=fifties_crown(x,z)
    if model=='corvette':
        # The small-block hood has a pointed center spear, concave
        # valleys and high shoulders that continue onto the fixed clip.
        run=clamp((z-hf)/(hoodend-hf))
        peak=.036+.215*min(1,(run/.389)**.72)
        rise=.011+.045*smooth(run/.324)
        h+=rise*max(0,1-(x/peak)**2)**.60*(1-smooth((run-.806)/.194))
        # The radiator top tank is just aft of the hood opening. Carry
        # the crown across the full core and round it down at the seams.
        crown_rise=.057*exp(-((run-.246)/.273)**2)+.015*exp(-((run-.55)/.251)**2)
        h+=crown_rise*smooth(run/.189)*(1-x*x)
        h-=.011*sin(pi*run)*exp(-((abs(x)-.646)/.182)**4)
    if model=='mustang':
        h-=.013*(1-x*x)*sin(pi*clamp((z-hf)/(hoodend-hf)))
    if model=='avanti':
        # Driver-side power bulge blends into the fixed header.
        h+=.025*exp(-((x+.382)/.219)**4)*smooth((hoodend-z)/.193)
        h+=avanti_clearance(x,z)
    return V((x*(hoodwidth(z)-.004),h,z))

def hood_roll(u,t):
    """Common seam for moving hood and fixed header. t runs from hf to the lip."""
    if model=='mustang':return mustang_hood_roll(u,t)
    p=hood_skin(u,hf)
    a=sin(pi*.5*t)
    b=1-cos(pi*.5*t)
    if model=='210':
        return V((p.x*(1-.059*t*t),lerp(p.y,.747+.018*(1-u*u),b),hf-(.131-.036*u*u)*a))
    if model in ('merc','old88'):
        drop=.089+(.081 if model=='merc' else .061)*(1-u*u)
        return p+V((-.022*u*b,-drop*b,-(.119-.046*u*u)*a))
    if model=='starliner':return p+V((0,-lerp(.349,.157,u*u)*b,-lerp(.119,.076,u*u)*a))
    if model=='buick':return p+V((0,-lerp(.198,.111,abs(u)**4)*b,-lerp(.124,.085,u*u)*a))
    if model in FIFTIES:
        return p+V((0,-.089*b,-(.104-.031*abs(u)**3)*a))
    reach,drop={
        'gp':(.166,.087),'firebird':(.139,.071),'gto':(.136,.071),
        'camaro':(.120,.078),'charger':(.099,.073),'mustang':(.112,.092),
        'riviera':(.095,.066),
        'torino':(.129,.082),'cyclone':(.129,.081),'gs':(.138,.083),
        'barracuda':(.122,.098),'amx':(.135,.078),'javelin':(.135,.078)
    }.get(model,(.115,.089))
    # Hold the outer joint at the fenders, with a longer central peak.
    return p+V((0,-lerp(drop,.089,u*u)*b,-lerp(reach,.084,abs(u)**2.25)*a))
def rocker(z):
    y=lower_edge(z)
    if early:return y
    if z<Zf-.21:
        return y+nose_lift(z) if model in _NOSES else y
    if z>Zr+.27:
        return y+tail_lift(z) if model in _REAR_STATIONS else y
    return y+.001*SILL_LIFT[model]*smooth((z-Zf+.21)/.514)*smooth((Zr+.27-z)/.57)

def lower_edge(z):
    if model=='mustang':
        return .262+.08815*smooth((Zf-.248-z)/.391)+.093*smooth((z-Zr-.242)/(Rr-.127-Zr-.242))
    if model=='210':
        # Ahead of the front opening the lower pan meets the bumper. It
        # finishes much higher than the rocker behind the front wheel.
        return .208+.123*smooth((z-Zr+.13)/.751)+.198*smooth((Zf-.29-z)/.115)
    if model in ('tbird','custom','delivery','belair'):return fifties_rocker(z)
    if classic and model not in ('buick','starliner'):
        return .248+(.058 if early else 0)+.08*smooth((z-Zr+.13)/.751)+.069*smooth((Zf-.31-z)/.46)
    # Tuck the valances up into the bumper returns, independently of the pan.
    rise,tail={
        '210':(.128,.127),'avanti':(.159,.158),'corvette':(.123,.112),
        'charger':(.145,.154),'mustang':(.141,.112),'falcon':(.118,.137),
        'ranchero':(.118,.117),'dart':(.131,.126),'runner':(.112,.125),
        'nova':(.124,.122),'chevelle':(.122,.119),'gto':(.129,.112),
        'galaxie':(.098,.114),'camaro':(.127,.118),'firebird':(.131,.123),
        'amx':(.118,.127),'javelin':(.118,.130),'cyclone':(.122,.141),
        'torino':(.118,.128),'gp':(.133,.133),'starliner':(.101,.132)
    }.get(model,(.106,.107))
    height=.246 if classic else .227 if model in ('avanti','corvette') else .211
    return height+tail*smooth((z-Zr+.052)/(Rr-Zr-.118))+rise*smooth((Zf-.202-z)/(Zf-hf-.169))
def outer(z,y):
    t=clamp((top(z)-y)/max(.01,top(z)-rocker(z)))
    off=.003+.058*(1-t)**7+.082*t**4
    if model=='210':off+=.027*t**5-.013*exp(-((t-.4)/.3)**2)
    if not classic:off+=.031*t**6
    if model in ('merc','old88'):off+=.089*t**3+.048*(1-t)**6
    if model=='merc':
        # The skirt stands proud of the inturned hem over the rear tire.
        off-=.054*smooth((.66-abs(z-Zr))/.275)*smooth((.655-y)/.221)
    if early:off+=.028*(1-swell(z))
    if model=='mustang':
        off-=(.020+.024*t**.66)*(1-smooth((z-hf)/.403))
        off-=.034*t**4*(1-smooth((z-hf)/.362))
        # The sides turn inward under the headlight castings.
        off+=.038*smooth((.618-y)/.099)*smooth((y-.406)/.083)*(1-smooth((z-hf)/.399))
    if model=='corvette':off-=(.016+.032*t+.022*exp(-((t-.34)/.155)**2))*(1-smooth((z-hf)/.295))
    return width(z)-off+side_pressing(z,y,t)
def sidepos(sign,z,y,extra=0):
    if model=='mustang':
        # The latch edge runs diagonally forward to the sill. Deform both
        # sides of the cut, including the livery and bottom flanges.
        z-=.084*clamp((top(DB)-y)/.532)*smooth((.307-abs(z-DB))/.28)
        z-=.022*sin(pi*clamp((top(DA)-y)/.532))*smooth((.205-abs(z-DA))/.17)
    if model in ('delivery','belair','custom','tbird') and z>Zr+.27:
        return V((sign*(outer(z,y)+extra),y,z-fifties_tuck(z,y)))
    if model in _REAR_STATIONS and z>Zr+.27:
        return V((sign*(outer(z,y)+extra),y,z-tail_tuck(z,y)))
    return V((sign*(outer(z,y)+extra),y,z))
def corner(sign,z,t):
    # Rolls the shoulder over into the hood or the window sill.
    w0=outer(z,top(z));w1=hoodwidth(z) if z<=hoodend else crown(z)
    if model=='210' and z>hoodend:
        w1=lerp(hoodwidth(hoodend),w1,smooth((z-hoodend)/.16))
    y0=top(z)
    lift=.023 if classic else .012
    x=lerp(w0,w1,t)
    y=y0+lift*sin(pi*t)
    if not early and DA<z<DB:
        nose=1-smooth((z-(screen_base+cab.bow+.016))/.108)
        y-=nose*smooth(t/.26)*(lift*sin(pi*t)+.020*t)
    if model=='210' and hoodend<z<=DA:
        # Both sides of the hinge cut have the same return under the
        # wraparound windshield. The door can swing under the fixed cowl.
        y-=smooth((z-hoodend)/.112)*smooth(t/.26)*(lift*sin(pi*t)+.020*t)
    if z<hoodend:
        # Return the raised fender to the cowl before the rear hood seam.
        rise=.048*smooth((hoodend-z)/.34) if model=='210' else .005 if model=='mustang' else .018
        y+=rise*exp(-((z-Zf)/.87)**2)*sin(pi*t)
    if model=='corvette':
        # High, rounded rear fenders on either side of the sunken deck.
        y+=.024*exp(-((z-Zr-.13)/.34)**2)*sin(pi*t)
    if rear_fin:
        fin={'belair':.037,'custom':.028,'buick':0,'tbird':.045,'210':.017,'delivery':.017}.get(model,.046)
        y+=fin*smooth((z-Zr+.68)/1.66)*exp(-((t-.108)/.127)**2)*smooth(t/.108)
    if not early and DA<z<DB:
        # The inboard ledge travels in an arc past the latch. Ease the
        # shoulder into the return without widening the visible gap.
        inset=max(0,door_pin()-x)
        z-=smooth((z-DB+.105)/.10)*max(0,inset**2/(2*(DB-DA))-.001)
    return V((sign*x,y,z))
def door_pin():
    return width(DA)+(.025 if model=='corvette' else -.015)
def rolled_z(a,b):
    # Match the wheel lip at every node, including the steep returns.
    pts={a,b}
    for z in (hf,hoodend,SW,Rear,Rr-.144,*rng(hf,Rr-.127,ceil(L*19))):
        if a<z<b:pts.add(z)
    for axle in (Zf,Zr):
        lo,hi=arch_limits(axle)
        if lo>b or hi<a:continue
        for u in rng(0,pi,52):
            z=lerp(lo,hi,.5-.5*cos(u))
            if a<z<b:pts.add(z)
    if model=='charger' and DA<a<DA+.01:
        pts.update(DA+d for d in (.041,.053,.066,.078,.099,.154,.235,.349,.47))
    return sorted(pts)

def flank(sign):
    side='Left' if sign<0 else 'Right'
    zend=Rr-.127
    def patch(a,b,door=False):
        stations=rolled_z(a,b)
        bottom=door_floor if door else arc
        # End the shoulder at the rolled tail panel. A flat flange here
        # would project through the opening trunk as the lid turns down.
        tail=RearPressing() if model in _REAR_STATIONS and b==zend else None
        chevy=model=='210' and b==zend
        shoulder=rng(0,1,16 if tail else 22)[1:] if tail or chevy else [.107,.201,.371,.558,.78,1]
        def outline(z):
            ys=outline_y(z,bottom(z))
            if tail and z==b:
                roll=[tail.wing_cap(sign,0,1-t) for t in shoulder]
            elif chevy and z==b:
                roll=[chevy_cap_start(sign,t) for t in shoulder]
            else:
                roll=[corner(sign,z,t) for t in shoulder]
            return [sidepos(sign,z,y) for y in ys]+roll
        grid("Paint",[outline(z) for z in stations],X*sign)
        def flange(z):
            # Return the wheel lip into the liner, not through the tyre.
            depth=.012 if not door and arc(z)>rocker(z)+.002 else .092
            p=sidepos(sign,z,bottom(z))
            bevel=.031*smooth((z-DB+.06)/.055) if door else -.028*smooth((DB+.06-z)/.056) if z>=DB else 0.
            return [p,p-X*sign*depth-Y*.002-Z*bevel]
        grid("Paint",[flange(z) for z in stations],-Y)
        for z,d in [(a,-1),(b,1)]:
            if z==hf or (z==zend and (tail or chevy or model in FIFTIES or model in ("buick","corvette"))):continue
            ps=outline(z)
            # Turn the latch return inward with a bevel. The full width
            # of the jamb cannot swing past a square-cut rear corner.
            gap=.031 if door and d>0 or not door and d<0 else .007
            def jamb(p):
                turn=X*sign
                if model=='rambler' and abs(z-DB)<.005:
                    # Keep the return behind the trim card at the latch.
                    depth=min(.092,max(.018,abs(p.x)-(hw-.135)))
                    return [p,p-turn*.018-Z*d*gap*.21,p-turn*depth-Z*d*gap]
                if abs(z-DA)<.005:
                    # At the shoulder the flange points down into the
                    # door. A horizontal turn cuts through the cowl.
                    turn=turn.lerp(Y,smooth((p.y-top(z)+.057)/.035))
                return [p,p-turn*.018-Z*d*gap*.21,p-turn*.092-Z*d*gap]
            grid("Paint",[jamb(p) for p in ps],Z*d)
    with group("Fenders"):
        patch(hf,DA-.0038)
        patch(DB+.0038,zend)
        for axle in (Zf,Zr):bright_arch(sign,axle)
        if model=='corvette':sting_gills(sign)
    # Put the pin near the door skin. A pivot deep inside the cabin
    # drives the leading edge of the trim into the fender as it opens.
    pin=door_pin()
    with group("Door"+side,(sign*pin,Belt-.29,DA-.066)):
        patch(DA+.0028,DB-.0028,True)
        for z in (DA+.0028,DB-.0028):
            pipe("Shadow",[sidepos(sign,z,y,-.002) for y in outline_y(z,door_floor(z))],.0024 if model=='mustang' else .0035,6)
        if model=='210':
            pipe('Shadow',[corner(sign,DA+.0028,t)-Y*.002-Z*.003 for t in rng(0,1,18)],.0038,7)
        pipe("Seal",[sidepos(sign,z,door_floor(z),-.003) for z in rng(DA+.006,DB-.006,30)],.003,6)
        outside_handle(sign)
        if sign<0 or year>=1967:
            m=sidepos(sign,DA+.149,top(DA+.149)-.015,.009)
            ball("Chrome",m,(.036,.018,.064),14,7)
            hose("Chrome",[m,m+V((.035*sign,.037,-.014)),m+V((.096*sign,.1,.013))],.011,10)
            c=m+V((.109*sign,.101,.023))
            axis=V((-sign*.31,0,.95))
            lathe("Chrome",c,axis,[(-.038,.018),(-.024,.047),(-.003,.061),(.012,.061),(.017,.057)],24)
            cyl("Mirror",c+axis*.018,axis,.054,.002,24)
        # Inside door card, armrest, chrome window crank
        card_end=DB-(.089 if model=='mustang' else .078 if model=='corvette' else 0)
        z=(card_end+DA)*.5
        floor=door_floor(z)+.016
        height=min(top(d) for d in (DA+.003,z,DB-.003))-.035-floor
        panel=V((sign*min(hw-.146,outer(z,floor)-.055),floor+height/2,z))
        if model=='mustang':
            pony_door_card(sign,panel,height,card_end-DA-.014)
        else:
            box("Cabin",panel,(.049,height,card_end-DA-.014),.014)
            box("Weave",panel-X*sign*.031+Y*.013,(.012,.214,card_end-DA-.079),.004)
            for i in [-.095,.127,height/2-.024]:
                # The lower molding returns into the inset, the other two
                # seat against the card itself.
                offset=.037 if i<.119 else .027
                line("Polish",panel+V((-offset*sign,i,max(DA+.03,SW+.249)-z)),
                     panel+V((-offset*sign,i,card_end-z-.03)),.0055)
            box("Cabin",panel-X*sign*.065+Y*.006,(.101,.068,.385),.014)
            c=panel+V((-.058*sign,.09,max(-.322,SW+.286-z)))
            lathe("Nickel",c,-X*sign,[(-.039,.024),(-.028,.027),(-.022,.025),(-.017,.017),(0,.014)],18)
            line("Chrome",c,c+Y*.07+Z*.036,.01)
            cyl("Bakelite",c+Y*.07+Z*.036-X*sign*.015,X,.017,.039,12)
    lower_sill(sign)
    rocker_chrome(sign)
    side_livery(sign)
    side_identity(sign)
    if model in ('f85','tempest'):rear_door(sign)
    if model in FIFTIES or model=='buick':
        with group("Fenders"):fifties_side(sign,zend)

def decks():
    lid=hood_skin
    xs=rng(-1,1,36)
    zs=rng(hood_start(),hoodend-.005,34)
    node('HoodAxis',lid(0,zs[-1]))
    with group('Hood',(0,top(hoodend)-.031,hoodend)):
        hood_panels(xs,zs)
        for sign in [-1,1]:
            linepts=[lid(sign,z) for z in zs]
            grid("Paint",[[p,p-Y*.021] for p in linepts],X*sign)
            pipe("Seal",[p+X*sign*.001-Y*.001 for p in linepts],.0038,5)
        rolled=[[hood_roll(x,t) for x in xs] for t in rng(0,1,12)]
        if model not in ('corvette','avanti'):grid('Paint',rolled,-Z)
        for sign in (-1,1):
            if model not in ('210','corvette','avanti'):
                edge=[row[0 if sign<0 else -1] for row in rolled]
                plate('Paint',edge+[V((edge[0].x,edge[-1].y,hf))],X*sign)
            elif model=='210':
                edge=[row[0 if sign<0 else -1] for row in rolled]
                pipe("Seal",edge,.0031,6)
                grid("Paint",[[p,p+V((-sign*.009,-.037,.029))] for p in edge],X*sign)
        if model not in ('corvette','avanti','merc','old88','delivery','belair','custom'):
            pipe('Shadow',rolled[-1],.004)
    with group("HoodDetails",coachwork.pivots['Hood'],'Hood'):
        if model=='210':
            chevy_bird()
        factory_hood()
    with group("Scoop",(0,top(hoodend)-.031,hoodend),"Hood"):
        aftermarket_scoop()
    with group('Apron'):
        for s in (-1,1):
            grid('Seal',[[p-V((s*.028,.012,0)),p+V((s*.054,-.024,0))] for p in [lid(s,z) for z in (zs[1:] if model=='210' else zs)]],Y)
        for s in [-1,1]:
            # Keep the fixed hinge brackets below the hood rib. The
            # nominal cowl height is not the underside of the curved hood.
            high=lid(.838*s,zs[-1]).y-.078
            # Keep the hinge foot outboard of the vacuum booster and pipes.
            offset=.056 if model in ('old88','rambler','delivery') else 0.
            foot=V((s*(hw*.606+offset),high-.103,hoodend-.031))
            knuckle=V((s*(hw*.612+.78*offset),high,hoodend-.040))
            line("Satin",(s*(hw*.644+offset*.6),.48,hoodend-.029),foot,.018)
            line("Black",foot,knuckle,.021)
            cyl("Nickel",knuckle,X,.014,.061,16,.003)
            line("Nickel",foot,(s*hw*.58,high-.026,hoodend-.173),.012)
    zlid=Rear+.005
    limit=Rr-.144
    # Closer columns follow the edges and the fold of the Sting Ray's spine.
    if model=='corvette':xs=sorted({*rng(-1,1,72),*(s*u for s in (-1,1) for u in (.006,.014,.042))})
    def trunk(x,z):
        t=clamp((z-zlid)/max(.05,limit-zlid))
        if model in ('old88','merc'):return fifties_deck(x,z,t)
        return V((x*(crown(z)-.003),top(z)+sting_spine(x,z)+(.024+.012*(1-t))*(1-x*x)*(1-.65*t if model=='corvette' else 1)-(0 if model=='corvette' else .035)*smooth((t-.84)/.16)*(1-abs(x)**8),z))
    hinge=(0,.507,Rr-.076) if truck else (0,top(zlid)+.040,zlid-.002)
    if model in ('tempest','f85'):hinge=(0,.508 if model=='tempest' else .525,Rr-.076)
    if model=='delivery':hinge=(0,H-.100,RearT+.079)
    with group("Trunk",hinge):
        if not truck and not wagon:
            sts=rng(zlid,limit,54 if model=='corvette' else 27)
            def across(u,z):
                # Lay a column of the mesh along each edge of the spine.
                if model!='corvette':return u
                e=min(.90,sting_edge(clamp((z-Rear-.005)/(Rr-.149-Rear))))
                v=abs(u)
                return copysign(v*2*e if v<=.5 else lerp(e,1,2*v-1),u)
            grid("Paint",[[trunk(across(x,z),z) for x in xs] for z in sts],Y)
            def inner(x,z):
                # Fold the front corners of the deck inward so the seam
                # clears the taper of the quarter when the lid rotates.
                return trunk(x,z)-Y*.023-X*x*.019*(1-smooth((z-zlid)/.103))
            grid("Black",[[inner(across(x,z),z) for x in xs[::3]] for z in sts],-Y)
            for s in [-1,1]:
                pipe("Shadow",[trunk(s,z) for z in sts],.003,6)
                grid("Paint",[[trunk(s,z),inner(s,z)] for z in sts],X*s)
            if model=='buick':buick_emblem(trunk)
            if model=='210':chevy_lid(trunk,xs,limit)
            elif model=='corvette':sting_lid(trunk,xs,limit)
            elif model in _REAR_STATIONS:production_lid(trunk,xs,limit)
            else:
                def fold(x,t):
                    return trunk(x,limit)-Y*(.085*(1-cos(pi*t*.5)))+Z*(.097*sin(pi*t*.5)*(1-.28*abs(x)**4))
                grid('Paint',[[fold(x,t) for x in xs] for t in rng(0,1,7)],Z)
        elif model in _REAR_STATIONS:
            production_gate()
    with group("Boot"):
        if truck:
            pickup_bed()
            return
        if model in ('tempest','f85'):
            wagon_sides()
            return
        if not wagon:
            luggage_well(trunk,zlid,limit)
            return
        load_deck()

def pickup_bed():
    # Continuous pressed tub and separate hinged gate. The inner flanks
    # wrap over the wheel tubs and turn under the two upper bed rails.
    chevy=model=='elcamino'
    a,b=Rear+.012,Rr-.173
    width=.735 if chevy else .650
    span,center=b-a,(a+b)/2
    # Form the bed around each inner wheelhouse. A full-width sheet
    # here would run through the upper shock mounts under both tubs.
    inner=.524 if chevy else .502
    arch_half=.412
    zsteps=sorted({*rng(a,b,53),*[Zr+t*arch_half for t in rng(-1,1,40)]})
    def crown_rise(u):return .249*max(0,1-u*u)**.62
    for lo,hi,w in ((a,Zr-arch_half,width),(Zr-arch_half,Zr+arch_half,inner),
                    (Zr+arch_half,b,width)):
        box('Paint',(0,.573,(lo+hi)/2),(w*2,.012,hi-lo),.0015)
    box('Paint',(0,.530,b-.017),(width*2,.093,.034),.007)
    wall=top(Rear)+.014
    box('Paint',(0,(wall+.551)/2,a-.021),(width*2,wall-.551,.052),.011)
    for s in (-1,1):
        def sidewall(z):
            q=corner(s,z,1)
            # The bedside ends on the tub. Continuing it to the floor would
            # leave a wall through the tire, visible from underneath.
            low=.578+crown_rise((z-Zr)/arch_half)
            return [V((width*s,low,z)),V((width*s,q.y-.039,z)),q-Y*.019,q]
        grid('Paint',[sidewall(z) for z in zsteps],-X*s)
        rail=[corner(s,z,.84)+Y*.006 for z in zsteps]
        rail.extend([rail[-1]+V((-.012*s,-.002,.027)),V(((width+(.016 if chevy else 0))*s,rail[-1].y-.005,b+.047))])
        pipe('Chrome',rail,.012 if chevy else .009,9)
        # The outside wall of each pressed arch blends back into the tub.
        def arch(u,v):
            x=width-(width-inner)*cos(v)
            h=.578+sin(v)*crown_rise(u)
            return V((x*s,h,Zr+u*arch_half))
        pipe('Seal',[arch(u,0) for u in rng(-1,1,26)],.0035,5)
        grid('Paint',[[arch(u,v) for v in rng(0,pi*.5,19)] for u in rng(-1,1,40)],Y-X*s)
        for z in (a+.112,Zr+.481,b-.095):
            at=V((s*(width-.035),.581,z))
            box('Satin',at,(.054,.006,.102),.003)
            for d in (-1,1):screw('Alloy',at+Z*d*.033+Y*.004,Y,.006,.004)
    count,pitch=(7,.090) if chevy else (6,.096)
    for i in range(-count,count+1):
        x=i*pitch
        for lo,hi in [(a+.017,b-.018)] if abs(x)<inner-.029 else [(a+.017,Zr-arch_half-.009),(Zr+arch_half+.009,b-.018)]:
            if hi-lo>.035:
                box('Paint',(x,.582,(lo+hi)*.5),(.049,.014,hi-lo),.006)
        if abs(i)%2==0:
            box('Paint',(x,(wall+.58)/2,a+.006),(.045,wall-.645,.017),.006)

def wagon_sides():
    # The load deck sits over the rear axle. The tailgate opens down,
    # exposing the floor and the lock plates on both sides.
    a,b=Zr-.143,Rr-.186
    for s in (-1,1):
        def jamb(z):
            low=cargo_cap(z)-.003
            high=top(z)-.037
            return [V((s*(hw*.742+x),y,z)) for x,y in
                    [(.034,low),(.002,low),(-.006,low+.01),(-.006,high-.009),(.003,high),(.034,high)]]
        grid('Cabin',[jamb(z) for z in rng(a,b,56)],-X*s)
        pipe('Polish',[V((s*hw*.730,top(z)-.044,z)) for z in rng(a,b,28)],.006,6)
        box('Nickel',(s*hw*.755,.705,b),(.076,.103,.025),.009)
        cyl('Shadow',(s*hw*.755,.706,b+.014),Z,.020,.008,15)
    load_deck()
    box('Nickel',(0,.566,b-.013),(hw*1.52,.034,.067),.007)
    for s in range(-5,6):screw('Chrome',(s*.126,.585,b-.017),Y,.005,.004)

def license_panel(p,s,tilt=0):
    # Keep the fasteners and the in-game lettering on the same plane.
    r=R('X',tilt)
    n=r@Z*s
    box("Chrome",p,(.327,.171,.026),.006,r,radius=.018)
    box("Plate",p+n*.013,(.312,.158,.012),.004,r,radius=.012)
    for i in (-1,1):
        for j in (-1,1):
            screw("Nickel",p+r@V((i*.121,j*.061,s*.019)),n,.0045,.005)
    anchor=node("FrontPlate" if s<0 else "BackPlate",p+n*.021,coachwork.current)
    anchor.rotation_euler.x=tilt

def icon(p,sign=-1,scale=1):
    n=Z*sign
    if make=='Chevrolet':
        for mat,r,d in [('Chrome',1,0),('Red',.82,.004),('Polish',.65,.006)]:
            vertices=[p+V((x,y,0))*r*scale+n*d for x,y in [(-.099,.017),(-.045,.015),(-.052,.029),(.049,.029),(.045,.015),(.099,.017),(.078,-.021),(.031,-.023),(.0,-.03),(-.074,-.02)]]
            plate(mat,vertices,n)
            pipe(mat,vertices,.0038 if mat=='Chrome' else .0017,6,True)
        for mat,f,d in [('Chrome',1.23,.011),('Blue',1,.013)]:
            plate(mat,[p+V((x,y,0))*scale*f+n*d for x,y in [(-.049,.004),(-.013,.004),(-.012,.012),(.014,.012),(.012,.004),(.049,.004),(.044,-.005),(.011,-.005),(.009,-.013),(-.016,-.013),(-.014,-.005),(-.053,-.005)]],n)
    elif model=='mustang' and sign<0:
        rim("Chrome",p,n,.201,.108,.021,.007)
        # A small cast galloping pony.
        ball('Polish',p,(.041,.016,.009),12,6)
        for side in [-1,1]:
            hose('Chrome',[p+X*side*.019,p+X*side*.04-Y*.019,p+X*side*.067-Y*.021],.004)
        hose('Chrome',[p+X*.018,p+X*.04+Y*.026,p+X*.059+Y*.022],.008)
        hose('Polish',[p-X*.03,p-X*.054+Y*.014,p-X*.079+Y*.008],.005)
    else:
        ball("Chrome",p,(.063,.026,.012),20,8)
        ball("Blue" if make in ('Ford','Mercury') else "Red",p+n*.009,(.054,.021,.009),20,8)
        for j in [-1,1]:line('Polish',p+n*.021,p+X*.036*j+Y*.005+n*.021,.0023,6)
def bumper(end):
    classicbig=classic and not early
    y=.372 if classicbig else .356 if classic else .348
    if model=='210' and end>0:y=.326
    if model in ('merc','old88','custom'):y=.351
    if model=='belair' and end>0:y=.343
    if model=='buick' and end>0:y=.281
    if year>=1960 and front!='smooth':
        y=(Belt*.519-.015 if end<0 else Belt*.543)
        if front=='stack':y-=.041
        if model in ('gp','gs','buick','cougar','camaro','firebird'):y+=.013
    if model=='mustang':y=.477 if end<0 else .483
    if model=='charger':y=.47 if end<0 else .541
    if model in ('falcon','ranchero'):y=.368 if end<0 else .411
    if model in ('corvette','avanti'):y=.315
    width_=hw*(.997 if classic else .961)
    dz=.111 if classicbig else .080
    h=.178 if classicbig else .089
    zz=F if end<0 else Rr
    # Rectangular chrome blade bent around the corners.
    def section(t):
        k=abs(t)
        a=smooth((k-.66)/.27)*pi*.5
        x0=width_-.191
        x=min(1,k/.66)*x0+.145*sin(a)
        z=zz-end*(.075+.052*min(1,k/.66)**2+.153*(1-cos(a))+max(0,k-.928)*1.79)
        ax=sin(a);az=cos(a)
        if model=='210' and end>0:
            profile=[(-.041,-.071),(.013,-.078),(.046,-.063),(.068,-.036),
                     (.076,.016),(.069,.052),(.052,.076),(.016,.088),(-.048,.079),(-.064,.055)]
        elif classicbig:
            profile=[(-.06,-.059),(-.053,-.081),(-.009,-.093),(.027,-.089),(.054,-.075),
                 (.062,-.052),(.043,-.026),(.034,.007),(.041,.04),(.069,.06),(.074,.074),(.068,.088),(.046,.094),(-.049,.089),(-.063,.069)]
        else:
            profile=[(-.039,-.028),(-.031,-.038),(.002,-.047),(.042,-.041),(.061,-.033),(.069,-.018),(.067,.016),(.057,.034),(.038,.042),(-.021,.041),(-.038,.032)]
        if end>0:profile=profile[::-1]
        return [V((copysign(x+depth*ax,t),y+yy,z+end*depth*az)) for depth,yy in profile]
    samples=rng(-1,1,88)
    grid("Chrome",[section(t) for t in samples],loop=True)
    for s in (-1,1):
        plate('Chrome',section(s),-Z*end)
        if model=='210':
            # Rolled bumper returns and brackets that follow the lower quarter.
            if end>0:
                q=V((s*.854,.388,Rr-.267))
                box('Paint',q-X*s*.021,(.085,.091,.273),.022)
                box('Iron',q-X*s*.032-Y*.059,(.14,.071,.155),.014)
            sx=width_+.028 if end<0 else .934
            screw('Alloy',(s*sx,y+.074,zz-end*.316),X*s,.009,.009)
        if classicbig and model not in ('buick','belair','delivery') or model in ('comet','impala','galaxie','d330'):
            clearance=.046 if model=='210' and end>0 else 0.
            p=V((s*hw*.428,y+.01,zz-end*(.021-clearance)))
            box("Polish",p,(.069,.215 if classicbig else .145,.123),.024,radius=.036)
            if classicbig:ball('Chrome',p+V((0,.092,end*.011)),(.033,.038,.059),14,7)
            else:box("Seal",p+Z*end*.058,(.033,.103,.015),.006)
        for t in [.293,.651]:
            if model=='210' and end>0:
                depth=.075+.052*(t*hw/(width_-.191))**2-.0735
            else:depth=.032+.093*t**2
            screw('Polish',(s*t*hw,y,zz-end*depth),Z*end,.009,.005)
    if classicbig and not (model=='210' and end>0):line('Polish',(-hw*.69,y+.079,zz-end*.033),(hw*.69,y+.079,zz-end*.033),.006)
    if model not in ('corvette','tbird','210','mustang','falcon','charger') and year<1960 and not (end>0 and model=='belair'):
        license_panel(V((0,y-.009,zz+end*.019)),end)
    if model=='210' and end<0:
        box('Iron',(0,y-.009,F+.023),(.294,.13,.061),.009)
        for s in (-1,1):
            cyl('Nickel',(s*hw*.293,y,F+.054),Z,.006,.03,12)
        license_panel(V((0,y-.009,F-.017)),-1)
    if year>=1960 and model!='corvette':
        p=V((0,y-.114,zz-end*.031))
        license_panel(p,end)
        for side in [-1,1]:
            box('Nickel',p+V((side*.211,.021,-end*.031)),(.027,.176,.058),.009,R('Z',side*.196))
    return y+h*.5

def headlight(pos,rad,skin=False):
    p=V(pos)
    prefix='LampLeft' if p.x<0 else 'LampRight'
    node(prefix+('2' if prefix+'1' in coachwork.nodes else '1'),p-Z*.044)
    if skin:
        lathe('Paint',p,Z,[(-.009,rad*1.096),(.003,rad*1.204),(.047,rad*1.265),(.118,rad*1.291)],36)
    lathe('Chrome',p,-Z,[(-.052,rad*1.13),(.0,rad*1.135),(.018,rad*1.065),(.022,rad*1.016),(.019,rad*.973),(.008,rad*.931)],36)
    torus("Shadow",p-Z*.016,Z,rad*.936,.0051,38,6)
    with group("LightGlass"):
        sealed_beam_lens(p,rad)
        for t in [-.78,.78]:screw("Alloy",p+X*t*rad+Y*.739*rad-Z*.019,-Z,.004,.003)

def face():
    z0=hf
    h=top(z0)
    if model in ('corvette','avanti'):sports_nose()
    elif model=='210':chevy_nose(z0,h)
    elif model in FIFTIES:fifties_nose(z0,h)
    else:sixties_nose(z0,h)

def back():
    if model=='corvette':
        sting_tail()
    elif model in FIFTIES or model=='buick':
        with group('Tail'):fifties_tail()
    elif model=='210':
        with group('Tail'):
            chevy_bumper()
            chevy_tail()
    else:
        production_tail()

exec((Path(__file__).parent/'seatbase.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'pony_interior.py').read_text(encoding='utf8'))

def column_shift():
    return model in ('210','belair','delivery','rambler','falcon','f100','ranchero','c10')

def dash_fascia(x,y,z):
    panel=V((x,y-.106,z+.196))
    with group('Dashboard'):
        if model=='mustang':return pony_fascia(panel)
        # The curved ends stop inside the moving door cards. The cowl and
        # quarter-light ledges come farther inboard on older bodies.
        end=hw*(.785 if rod else .821 if early else .746 if classic else .79)
        color='Paint' if classic else 'Cabin'
        if early:
            box(color,(0,y-.157,z+.011),(2*end,.304,.379),.052,radius=.068,steps=4)
            box(color,(0,y-.023,z+.014),(2*end-.008,.055,.398),.023)
        else:
            # The old slab reached 185 mm ahead of the windshield. Stop
            # behind the hood hinge and roll the ends under the glass.
            lead=-.050
            box(color,(0,y-.170,z+(.200+lead)/2),(2*end,.278,.200-lead),.038,radius=.055,steps=4)
            def pad(u):
                shoulder=abs(u)**5
                front=z+lead+.052*shoulder
                fall=.055*shoulder
                rear=z+.213-.018*shoulder
                h=y+.004-fall
                scale=min(1,(rear-front)/.110)
                return [V((u*(end-.004),yy,zz)) for zz,yy in [
                    (front+.016*scale,min(y-.099,h-.064)),(front,h-.054),
                    (front,h-.038),(front+.011*scale,h-.025),(lerp(front,rear,.47),h-.010),
                    (rear-.035*scale,h),(rear-.014*scale,h-.002),(rear-.004*scale,h-.008),
                    (rear,h-.022),(rear-.003*scale,h-.039),(rear-.012*scale,h-.049),
                    (rear-.046*scale,h-.074)]]
            grid(color,[pad(u) for u in rng(-1,1,40)],Y,loop=True)
            for s in (-1,1):plate(color,pad(s),X*s)
        box('Chrome' if classic else 'Iron',(0,y-.148,z+.206),(2*end-.022,.106,.032),.011)
        old_chevy=model in ('210','belair','delivery')
        right=min(hw*.782,end-.016)
        if old_chevy:
            # The clock is in the passenger-side radio grille, above the glove box.
            width=min(.416,hw*.50)
            instruments.glove_lid(V((-x,y-.26,z+.207)),width,.084,"Paint",True)
        else:
            start=.275 if model in ('charger','coronet','gtx','runner') else .214
            width=min(.426,right-start)
            instruments.glove_lid(V((start+width*.5,y-.161,z+.229)),width,.147,"Paint" if classic else "Cabin",classic)
        for i in range(8):
            line("Iron",(.197,y-.109-.0094*i,z+.224),(right,y-.109-.0094*i,z+.224),.0018,4)
        if year>=1942:
            rx=.117 if model in ('charger','coronet','gtx','runner') else .032 if model in ('falcon','mustang','ranchero') else 0
            box('Bakelite',(rx,y-.146,z+.226),(.276,.094,.025),.008)
            box('Ivory',(rx,y-.134,z+.242),(.147,.033,.014),.004)
            for i in range(-6,7):
                line("Red" if i==2 else "Black",(rx+i*.01,y-.127,z+.25),(rx+i*.01,y-.143,z+.25),.0009,4)
            for i in range(-2,3):box("Nickel",(rx+i*.026,y-.175,z+.246),(.021,.013,.022),.003)
            for i in (-1,1):
                cyl("Polish",(rx+i*.101,y-.146,z+.246),Z,.022,.032,18,.005)
                cyl("Black",(rx+i*.101,y-.146,z+.263),Z,.015,.021,14,.004)
        for i in range(6):
            start=min(end-.033,.514 if rod else .634)
            p=V((-start+i*min(.091,(start-.151)/5),y-.241,z+.209))
            cyl('Nickel',p,Z,.023,.021,14)
            cyl('Bakelite' if not classic else 'Ivory',p+Z*.024,Z,.014,.041,14,.005)
        instruments.build(panel,model,year)

def dash():
    x,y,z=-hw*.418,Belt,SW
    dash_fascia(x,y,z)
    with group('Dashboard'):
        foot_controls()
        if column_shift():
            start=V((x,y-.154,z+.351))
            tip=start+V((.219,.041,.065))
            line("Horn",start,tip,.008)
            cyl("Bakelite" if not classic else "Ivory",tip+X*.028,X,.018,.084,15,.006)
        else:
            floor_shifter()
        # Rear view mirror.
        # Raked glass brings the windscreen header far back on the Charger.
        # The stalk seats on the glass and the driver can still see the mirror.
        base=SW if early else screen_base
        rise=max(.229,roofheight-top(SW)-.035)
        rake=SWt-base
        drop=clamp(.122+(rake-.22)*.114,.119,.174)
        height=roofheight-drop
        def glass_face(v):
            bend=.002 if model=='merc' else .017 if not early and model in PANORAMIC else .009
            return base+rake*v-bend*sin(pi*v)
        edge=glass_face(1-drop/rise)
        forward=max(edge+.062,glass_face(1-(drop-.037)/rise)+.045)
        if classic:forward=max(forward,SW+.221)
        px=min(0,x+.709*(SW+.852-forward))
        p=V((px,height,forward))
        if early:
            support=V((px,roofheight-.012,SWt+(.036 if rod else .024)))
            cyl("Bakelite",support,Z,.024,.022,20,.004)
        else:
            # The mirror pad lies on the cabin side of the windshield.
            # Its short stalk leaves room for the upper corner of the glass.
            v=clamp(1-(drop-.051)/rise)
            dz=glass_face(v+.005)-glass_face(v-.005)
            normal=V((0,-dz,rise*.01)).normalized()
            seat=V((px,height+.051,glass_face(v)))
            cyl('Seal',seat+normal*.002,normal,.025,.006,20,.002)
            support=seat+normal*.015
            cyl("Bakelite",support,normal,.022,.022,20,.004)
        line('Bezel',support,p,.008)
        ball('Black',p+Y*.01,.016,12)
        box('Nickel',p,(.211,.072,.035),.011,R('Y',-.09),.021,3)
        box('Mirror',p+Z*.02,(.198,.062,.008),.003,R('Y',-.09),.017)
        node("InsideMirror",p+Z*.0243)
        for s in (-1,1):
            screw("Nickel",p+V((s*.099,0,.021-s*.0089)),Z,.0026,.002)
        box("Black",p+V((0,-.039,0)),(.025,.012,.018),.003)
    hub=V((x,y-.099,z+.448))
    axis=V((0,.318,.948)).normalized()
    with group('Column'):
        line('Cabin',hub+V((0,-.207,-.473)),hub,.027)
        if model=='mustang':pony_indicator(hub,axis)
        else:
            line('Nickel',hub-axis*.099,hub+V((-.189,.073,-.071)),.006)
            ball('Bakelite',hub+V((-.189,.073,-.071)),.019)
    node("DriverEye",(x,min(y+.257,H-.162),z+.852))
    with group("Steering",hub):
        if model=='mustang':return pony_wheel(hub,axis)
        u,v,w=basis(axis)
        sport=model in ('charger','corvette','javelin','camaro','gto','firebird')
        wood=model in ('charger','cougar','javelin')
        torus("Wicker" if wood else "Bakelite",hub,axis,.198,.015,64,12)
        torus("Bezel",hub-axis*.003,axis,.182,.0027,58,7)
        if classic or model in ('falcon','ranchero'):
            pipe("Horn",[hub+axis*.019+(cos(t)*u+sin(t)*v)*.13 for t in rng(pi-.299,tau+.299,43)],.0053,8)
        for t in ([-.197,pi+.197,pi*1.5] if sport else [-.092,pi+.092] if not rod else [0,pi/2,pi,pi*1.5]):
            a=cos(t)*u+sin(t)*v
            n=-sin(t)*u+cos(t)*v
            for sign in (-1,1):
                line("Bezel",hub+axis*.028+sign*n*.017,hub+a*.194+n*sign*.008,.0037)
            plate("Horn",[hub+axis*.028+n*.017,hub+a*.194+n*.008,hub+a*.194-n*.008,hub+axis*.028-n*.017],axis)
            if sport:
                for j in range(3):
                    p=hub+a*(.089+.031*j)+axis*(.019-.0044*j)
                    cyl("Dials",p,axis,.009-.001*j,.002,15)
                    torus("Bezel",p+axis*.001,axis,.009-.001*j,.0012,14,5)
        cyl("Bakelite",hub,axis,.045,.082,32,.007)
        cyl("Horn",hub+axis*.043,axis,.042,.009,32,.004)
        cyl("Inlay" if classic else "Dials",hub+axis*.05,axis,.035,.009,32,.003)
        torus("Bezel",hub+axis*.055,axis,.028,.0016,28,6)
        cyl("Ruby",hub+axis*.054,axis,.021,.007,21,.003)
        if model=='210':
            for j in [-1,0,1]:
                line("Horn",hub+axis*.059+u*(j*.009-.005)+v*.009,hub+axis*.059+u*(j*.009)+v*(-.011),.0015,7)

def floor_profile(floor):
    # Leave the bellhousing at the firewall. The tunnel follows the much
    # smaller slip yoke behind it and ends ahead of the differential.
    def tunnel(z):
        if not early and Belt<1.016:
            # Clear the driver's right wrist on low dashboards. Start the
            # taper over the gearbox and reach shaft height beneath the rim.
            scale=min(.985,hw/.863,(Belt-.018)/1.02)
            start=max(SW,Zf+.668*scale)
            return lerp(floor+.419,max(.535,.466*T/.7+.062),smooth((z-start)/.448))
        return lerp(floor+.419,max(.535,.466*T/.7+.062),smooth((z-SW-.274)/.775))
    def outer_level(z):
        # Sweep above the spring eyes and rear control arms.
        rise=smooth(((z-Zr)*2.8/B+.986)/.302)
        if model=='f100':rise=max(rise,1-smooth((z-Zf-.592)/.159))
        return lerp(floor+.007,(.518 if model=='f100' else max(.467,.403*T/.7+.072)),rise)
    def invert(z):
        # Room for two mufflers and the pipe bends at either ride height.
        u=(z-Zr)*2.8/B
        rise=.346+.171*smooth((u+.635)/.524)
        return max(floor-.009,outer_level(z)-.017,rise*T/.7+.045)
    return tunnel,outer_level,invert

def pan(floor):
    lateral=.648 if model=='f100' else hw*.797
    if not early:
        lateral=min(hw*.758,min(outer(z,door_floor(z))-.103 for z in (DA,DB)))
    front=SW+.061 if model=='f100' else SW-.138
    end=min(Rear-.047 if truck else Rear+.138,Zr-.228)
    stations=rng(front,end,39)
    tunnel,outer_level,invert=floor_profile(floor)
    def flange(z):
        # Turn the two coupe floor pans inward at the rear wheel housings.
        if early:
            if shape!='fat':return lateral
            bound=W*.2755+.057
        else:
            bound=min(lateral,tub_limit(False,z))
        return lerp(lateral,bound,smooth((z-Zr+.593)/.161))
    for sign in (-1,1):
        # A single pressing turns around the exhaust and drops into the
        # sill. The return along the tunnel leaves the shaft visible below.
        def section(z):
            h=invert(z)
            top=tunnel(z)
            lip=min(W*.2755,flange(z)-.057)
            low=outer_level(z)
            return [V((sign*x,y,z)) for x,y in [
                (0,top),(.203,top),(.228,top-.005),(.245,top-.022),
                (.250,top-.042),(.250,h+.028),(.261,h+.018),
                (lip,h+.018),(lip+.016,h+.012),(lip+.035,low+.013),
                (lip+.051,low),(flange(z),low),(flange(z),low-.016),
                (lip+.040,low-.016),(lip+.021,low), (lip+.004,h),
                (lip-.026,h),(.25,h),(.235,h+.013),(.235,top-.046),
                (.225,top-.027),(.20,top-.018),(0,top-.018)]]
        grid("Black",[section(z) for z in stations] if sign<0 else [section(z) for z in reversed(stations)])
        for z in (front,end):grid("Black",[[a,b] for a,b in zip(section(z)[:12],section(z)[::-1][:12])],Z*copysign(1,z))
        if not early:
            foot=door_floor(DA)-.015
            grid('Black',[[V((sign*x,y,at)) for x,y in ((lateral-.018,outer_level(at)),
                (lateral-.004,outer_level(at)-.006),(lateral,foot),(hw-.178,foot-.011))]
                for at in rng(SW,DB+.036,26)],Y)
        for x in (.292,.363,.434):
            pipe("Iron",[V((sign*x,invert(z)+.004,z)) for z in stations[1:-1]],.009,7)
        # Keep the fuel and brake lines inboard of the frame rails, with
        # their clips clear of the muffler and the U-bolts at the axle.
        points=[V((sign*min(W*.3195,flange(z)-(.009 if early and shape!='fat' else .021)),outer_level(z)-.022,z)) for z in stations]
        pipe("Nickel",points,.005,8)
        for pt in points[3:-1:8]:
            box("Iron",pt,(.038,.017,.019),.004)
            screw("Nickel",pt-X*sign*.013-Y*.009,-Y,.005,.009)
    # The Model A tank is part of its upper cowl. See ford_open_hood().
    if model=='pickup':return
    # The tank sits behind the rear end. On short decks it is narrower fore to aft.
    # Hang the tank just under the load floor. The rear edge stays
    # ahead of the crossmember, between the outlets and their clamps.
    if not early:floor=.381
    reserve=max(.215,Rr-Zr-(.497 if early else .682))
    depth=min(.51,reserve)
    station=Zr+.376+depth*.5
    with group("Tank"):
        box("Iron",(0,floor+.024,station),(W*.382,.129,depth),.031)
        for s in (-1,1):
            box("Satin",(W*.133*s,floor-.039,station),(.033,.012,depth-.021),.004)
            for t in (-1,1):screw("Nickel",(W*.133*s,floor-.042,station+t*(depth*.5-.025)),-Y,.009,.014)
        screw("Alloy",(.123,floor-.042,station-.057),-Y,.016,.013)

def frame():
    node("Bulkhead",(0,.74,SW-.092))
    with group("Frame"):
        floor=.293 if not early else .344
        pan(floor)
        # Keep the firewall clear of the bellhousing and the tunnel under the toe board.
        for s in (-1,1):
            span=hw*(.771 if model=='corvette' else .851)-.25
            # Turn up the toe board over the header outlet and clamp.
            bottom=max(Belt*.333,.338*T/.7+.051)
            box("Paint",(s*(.25+span/2),(.991*Belt+bottom)/2,SW-.039),(span+.005,.991*Belt-bottom,.105),.018)
        ht=max(.094,.987*Belt-.68)
        box("Paint",(0,.68+.5*ht,SW-.039),(.523,ht,.105),.017)
        # Register the upper latch, rail fasteners and apron to the nose end
        # of low, falling hoods. Cowl height alone can put bolts above the skin.
        datum = min(Belt,top(F+.207)-.01) if model in ('merc','old88','avanti','corvette') else Belt
        upper = min(top(hoodend),datum+.027)
        for s in (-1,1):
            # Form a kick-up over the live axle. Outboard of the muffler
            # the rail steps up again to clear the last exhaust clamp.
            def rail(z):
                u=(z-Zr)*2.80/B
                out=smooth((z-Zf-.220)/.356)
                kick=smooth((u+1.080)/.405)
                y=lerp(floor-.006,.500-.044*smooth((u-.100)/.300),kick)
                x0=hw*(.547+.056*out-.070*kick)
                narrow=smooth((.650-abs(z-Zr))/.231)
                w=.092-.031*narrow-.023*smooth((Zf+.757-z)/.296)
                x0=lerp(x0,min(x0,tub_limit(False,z)-w*.5),narrow)
                end_rise=.014*smooth((u-.457)/.138)
                y+=end_rise
                h=lerp(.116,.066,kick)-2*end_rise
                x0,y,h=cradle(z,x0,y,h)
                if model=='mustang' or tucked_frame():
                    # Kick up behind the lower valance. The end of the
                    # rail sits beside the radiator, above the painted lip.
                    y+=frame_kick()[0]*smooth((Zf-z-.298)/.164)
                return [V((s*x0+x,y+dy,z)) for x,dy in rect(w,h,.013,3)]
            begin=F+(.242 if model=='mustang' else .301)
            zs=[*rng(begin,Zf-.184,14),*rng(Zf+.237,Zf+.815,28),
                *rng(Zr-1.080*B/2.8,Zr+.610*B/2.8,36),Rr-.218]
            grid('Iron',[rail(z) for z in zs],loop=True)
            for z in (zs[0],zs[-1]):plate('Iron',rail(z),Z*copysign(1,z))
            inner_wing(s,upper,datum)
            def anchor(z):
                outline=rail(z)
                center=(outline[0]+outline[len(outline)//2])*.5
                return abs(center.x),center.y
            suspension_mounts(s,anchor)
        with group("NoseBrace"):
            scale,engine_z=engine_datum()
            latch=min(F+.24,engine_z-.685*scale-.045)
            box("Black",(0,datum*.871,latch),(hw*1.31,.053,.073),.011)
            for i in [-1,1]:
                for k in range(4):
                    p=V((i*(.11+k*.109),datum*.899,latch))
                    cyl("Satin",p,Y,.013,.006,14)
                    screw("Nickel",p+Y*.003,Y,.008,.007)
            box("Iron",(0,datum*.912,latch),(.202,.031,.086),.015)
            box("Shadow",(0,datum*.93,latch),(.093,.012,.052),.006)
            for s in (-1,1):
                screw("Nickel",(s*.078,datum*.93,latch),Y,.009,.009)
        radiator_cradle(datum)
        box("Iron",(0,.449,Rr-.235),(hw*1.232,.080,.103),.013)
exec((Path(__file__).parent/'aprons.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'mounts.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'fiberglass.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'sidework.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'cabins.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'tailpanels.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'pressings.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'hoods.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'fifties.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'vintage.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'f100.py').read_text(encoding='utf8'))
exec((Path(__file__).parent/'stingray.py').read_text(encoding='utf8'))
def make_car(row):
    clear()
    setup(row)
    if model=='f100':
        f100()
        finish(model)
        return
    if early:
        classic_body()
        finish(model)
        return
    frame()
    for s in [-1,1]:
        flank(s)
        flutes(s)
    decks()
    greenhouse()
    face()
    back()
    dash()
    seats()
    finish(model)
if __name__=='__main__':
    ids=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
    for row in records('vehicles'):
        if not ids or row[0] in ids:make_car(row)
