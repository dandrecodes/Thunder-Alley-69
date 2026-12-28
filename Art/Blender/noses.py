"""Formed front panels for the full-width bodies, loaded by pressings.py.

The fixed skin starts at the edge of the moving hood and ends at the same
station as the sides. Grilles, trim and lamp returns follow that skin. The
radiator supports, axle stations and service pivots remain in automobiles.py.
"""
from typing import NamedTuple

PALETTE['AmberGlass'] = ('da4308',.21,.158)
# Yellower lens and brighter cast letters for the 1965 Mustang.
PALETTE['ParkingAmber'] = ('b8650c',.16,.19)
PALETTE['LetterChrome'] = ('f1f1ec',.42,.20)


class _NoseProfile(NamedTuple):
    drop: float       # shoulder down to the top of the grille
    height: float     # clear opening
    shelf: float      # lower edge to the bumper
    blade: float      # bumper section height
    setback: float    # distance behind the front datum on the centerline
    sweep: float      # extra setback at the ends
    rake: float       # change from top to bottom of the opening
    brow: float       # rise over the outer lamps


# Measurements in mm, estimated from the front and three-quarter views.
# Keep the two Falcon-based bodies on the same front stamping.
_NOSES = {
    #              drop  opening shelf blade  z   sweep rake brow
    'falcon':       (112, 248, 56, 179, 62, 23, 55, 26),
    'ranchero':     (112, 248, 56, 179, 62, 23, 55, 26),
    'mustang':      ( 80, 176, 62,  60, 62, 33,  9,  0),
    'camaro':       (107, 221, 18,  70, 63, 34, 15, 21),
    'charger':      (109, 230, 14,  84, 65, 27, 28, 16),
    'cougar':       (104, 225, 14,  96, 49, 30, -5, 22),
    'nova':         (144, 206, 48, 176, 69, 23, 21, 64),
    'dart':         (128, 210, 28, 150, 54, 34, 12, 22),
    'rambler':      (107, 257, 29, 110, 60, 27, 26, 32),
    'signet':       (131, 212, 31, 123, 54, 22,  7, 47),
    'barracuda':    (118, 221, 31,  93, 59, 34,  7, 23),
    'amx':          (114, 208, 25, 189, 41, 39, 16, 32),
    'javelin':      (114, 208, 25, 189, 41, 39, 16, 32),
    'comet':        (133, 202, 77, 159, 70,  8, 25, 54),
    'fairlane':     (112, 252, 67, 150, 53, 22, 16, 58),
    'catalina':     (116, 194, 94, 197, 38, 52, 35, 59),
    'tempest':      (119, 223, 92, 157, 45, 39, 40, 58),
    'gto':          (111, 199, 80, 189, 45, 38, 21, 62),
    'riviera':      (101, 261, 58, 123, 55, 29, 42, 38),
    'impala':       (135, 222, 40, 183, 53, 23, 22, 43),
    'biscayne':     (121, 207, 63, 168, 48, 35, 31, 32),
    'elcamino':     (110, 241, 36, 181, 52, 27, 27, 24),
    'chevelle':     (114, 183, 67, 163, 50, 24, 40, 30),
    'galaxie':      (108, 221, 50, 187, 54, 25, 12, 27),
    'f85':          (122, 223, 61, 184, 59, 25, 27, 30),
    'gs':           (138, 215, 43, 143, 41, 61, 12, 39),
    'firebird':     (132, 202, 17,  53, 40, 53, 10, 23),
    'gp':           (127, 207, 34, 149, 28, 70,  9, 34),
    '442':          (134, 177, 55, 182, 49, 27, 23, 46),
    'starliner':    (303, 105, 28, 125, 53, 37, 12, 94),
    'buick':        (183, 192, 16, 126, 45, 38, 26, 21),
    'runner':       (128, 207, 76, 129, 60, 34, 23, 22),
    'gtx':          (131, 218, 40, 165, 62, 24, 11, 27),
    'coronet':      (107, 228, 27, 166, 55, 29, 10, 18),
    'd330':         (110, 254, 62, 133, 50, 25, 16, 53),
    'savoy':        (126, 205, 48, 186, 54, 21, 41, 30),
    'torino':       (119, 228, 37, 154, 47, 34, 28, 21),
    'cyclone':      (111, 236, 21, 126, 44, 31, 25, 20),
}


class _Turn(NamedTuple):
    # Dimensions in mm on a wheel-aligned side view. The tip of each
    # bumper is measured from F, allowing the lower edge to sweep aft.
    sill: int              # lower edge where the wing joins the valance
    wheel: int             # lower edge at the front of the wheel opening
    hem: int               # center of the rolled lower valance
    top: int               # top of the blade on the return
    bottom: int            # bottom of the blade on the return
    upper: int             # length along the top of the return
    lower: int             # length along the bottom
    sweep: int             # additional fore-aft rake below the rub rail
    radius: int            # radius of the end in side view
    roll: int              # shoulder to the outer corner of the brow
    tuck: int              # sweep of the cheek under the lamps


_TURNS = {
    #             sill wheel hem  top  btm upper lower sweep r  roll tuck
    'falcon':     _Turn(361,340,305, 517,317, 189,225, 49,17, 84, 44),
    'ranchero':   _Turn(361,340,305, 517,317, 189,225, 49,17, 84, 44),
    'nova':       _Turn(385,350,322, 542,342, 213,239, 64,14, 71, 37),
    'impala':     _Turn(397,357,339, 565,361, 276,302, 83,19, 96, 34),
    'biscayne':   _Turn(379,340,330, 553,349, 402,370, 78,27, 63, 52),
    'elcamino':   _Turn(386,344,307, 519,344, 178,266, 74,13, 83, 33),
    'chevelle':   _Turn(389,352,319, 529,341, 214,295, 91,19, 63, 70),
    'gto':        _Turn(409,361,304, 542,320, 215,347,103,16, 64, 30),
    'tempest':    _Turn(421,377,334, 566,366, 231,373,102,26, 50, 41),
    'catalina':   _Turn(381,330,309, 521,321, 247,436,100,24, 52, 51),
    'f85':        _Turn(371,315,314, 515,324, 211,286, 73,15,110, 34),
    '442':        _Turn(399,350,326, 573,338, 235,335,102,22,116, 10),
    'gs':         _Turn(427,358,333, 567,349, 214,415,116,23, 98, 28),
    'gp':         _Turn(379,305,277, 562,416, 234,267, 31,15,104, 12),
    'amx':        _Turn(405,344,321, 654,366, 151,238, 78,16, 88, 11),
    'javelin':    _Turn(398,337,319, 626,354, 166,249, 68,19, 88, 11),
    'camaro':     _Turn(392,333,307, 505,439, 233,251, 19,31,118, 21),
    'firebird':   _Turn(394,322,306, 461,413, 234,269, 28,18,106, 61),
    'cougar':     _Turn(417,346,255, 556,422, 158,224, 50,17,113, 19),
    'barracuda':  _Turn(403,346,281, 490,393, 234,244, 31,41,132, 58),
    'charger':    _Turn(421,341,301, 570,437, 162,220, 37,21, 73, 16),
    'runner':     _Turn(393,355,327, 511,352, 155,256, 71,16, 95, 65),
    'gtx':        _Turn(392,346,327, 530,347, 187,314,102,16,126, 56),
    'coronet':    _Turn(430,388,343, 559,386, 168,269,101,17, 88, 31),
    'dart':       _Turn(417,351,331, 524,416, 166,262, 62,28, 98, 46),
    'signet':     _Turn(359,286,269, 487,376, 312,306, 30,41,121, 54),
    'd330':       _Turn(388,333,278, 508,384, 332,287, 40,37, 91, 72),
    'savoy':      _Turn(383,355,335, 524,350, 226,330, 63,24,132, 49),
    'comet':      _Turn(422,389,347, 561,356, 301,344, 97,31, 36, 43),
    'fairlane':   _Turn(424,389,346, 563,383, 242,389,103,20, 65, 74),
    'torino':     _Turn(416,363,332, 552,368, 158,310,113,14, 98, 52),
    'cyclone':    _Turn(421,368,338, 562,373, 159,242, 63,18, 81, 23),
    'galaxie':    _Turn(414,372,326, 555,342, 389,361,105,22, 87, 61),
    'rambler':    _Turn(359,307,294, 541,425, 332,324, 26,47,116, 23),
    'starliner':  _Turn(345,308,275, 431,313, 241,231, 27,30,162, 55),
    'riviera':    _Turn(380,336,303, 518,456, 315,338, 11,31, 51, 64),
    'buick':      _Turn(411,362,310, 494,399, 421,395, 34,40, 22, 61),
}


def nose_lift(z):
    """Extra tuck at the front fender. Blend to the rocker before the axle."""
    if model=='mustang':
        return 0.
    p = _TURNS[model]
    gap = arch_limits(Zf)[0]
    t = clamp((z-hf)/(gap-hf))
    # The lower edge straightens out as it reaches the rolled wheel lip.
    y = .001*lerp(p.sill,p.wheel,1-(1-t)**1.45)
    return (y-lower_edge(z))*(1-smooth((z-gap)/(Zf-.21-gap)))


class _Front:
    def __init__(self,z0,h):
        self.spec = p = _NoseProfile(*(v*.001 for v in _NOSES[model]))
        self.h = h
        self.hi = self.h-p.drop
        self.lo = self.hi-p.height
        self.mid = (self.hi+self.lo)/2
        self.shelf = self.lo-p.shelf
        self.base = self.shelf-.042
        self.blade = self.shelf-p.blade/2
        self.width = outer(z0,h-.18)-.033
        self.turn = _TURNS.get(model)
        if self.turn:
            self.floor = .001*self.turn.hem
            self.base = max(self.base,.001*self.turn.sill+.059)
            # Keep the encircling top of the blade close to the bodywork.
            self.corner = min(hw+.012,outer(hf+.09,.001*self.turn.top)+.03)
            room = min(self.turn.upper,self.turn.lower-self.turn.sweep)-self.turn.radius
            self.radius = min(.142,self.corner-hw*.753)
            self.reach = clamp(.001*room-.073,.056,.117)
        self.shoulder = hoodwidth(z0)

    def face(self,x,y,d=0):
        """Surface of the grille casting, before adding the depth of its recess."""
        u = abs(x)/self.width
        t = clamp((self.hi-y)/self.spec.height,-.32,1.16)
        f = self.spec.sweep*(.48*u+.52*u*u)
        if model in ('catalina','tempest','gto','firebird','gs'):
            f = self.spec.sweep*(1-(1-u)**3)
        elif model=='cyclone':
            f += .023*smooth((u-.394)/.051)
        elif model=='gp':
            f = self.spec.sweep*min(1,abs(x)/.232)+.012*u*u
        if model in ('comet','fairlane','catalina','riviera','tempest'):
            f -= .025*smooth((u-.63)/.29)
        z = self.spec.setback+f+self.spec.rake*t
        return V((x,y,F+z+d))

    def trim_return(self,p,center):
        """Turn the back edge under the hood lip or around its side seam."""
        x = abs(p.x)
        if x>self.shoulder+.048 or p.y<self.h-.42:
            return p
        if abs(center)>self.shoulder and x>=self.shoulder-.061:
            k = smooth((p.y-self._lip(self.shoulder).y+.042)/.031)
            p.x += copysign(max(0,self.shoulder+.006-x)*k,center)
        else:
            limit = self._lip(min(x,self.shoulder)).y-.012
            p.y = lerp(min(limit,p.y),p.y,smooth((x-self.shoulder-.006)/.042))
        return p

    def turn_in(self,p,center):
        # A casting must end under the wing even when the lamp is farther
        # outboard than the rolled cheek below it.
        p = self.trim_return(p,center)
        x = abs(p.x)
        end = outer(hf,p.y)-.025
        k = smooth((x-end+.028)/.046)*smooth((x-self.shoulder-.022)/.067)
        if k:
            p.x = copysign(lerp(x,min(x,max(self.shoulder+.028,end)),k),p.x)
            p.z = lerp(p.z,max(p.z,hf+.017),k)
        return p

    def _lip(self,x):
        # A small return below the moving panel seals the hood shut line.
        q = hood_roll(x/self.shoulder,1)
        return V((x,q.y-.003,q.z+.004))

    def _brow(self,s,t):
        start = self._lip(s*self.shoulder)
        end_y = self.h-.001*self.turn.roll
        end = self.face(s*self.width,end_y,.025)
        end.z = min(end.z,hf-.046)
        p = start.lerp(end,t)
        arc = sin(t*pi)
        p.y += self.spec.brow*arc
        p.z -= (.017+self.spec.brow*.34)*arc
        return p

    def _front(self,x,t):
        xx = abs(x)
        if xx<=self.shoulder:
            cap = self._lip(x)
        else:
            cap = self._brow(copysign(1,x),(xx-self.shoulder)/(self.width-self.shoulder))
        y = lerp(self.base,cap.y,t)
        p = self.face(x,y,.028)
        # Fold the cheek back under the lamps. A substantial part of the
        # fender is already narrowing here, especially on a stacked car.
        k = smooth((xx-self.shoulder)/(self.width-self.shoulder))
        p.x = lerp(x,copysign(min(xx,outer(hf,y)-.036),x),k*(1-smooth((t-.19)/.57)))
        p.z += k*(.006+.001*self.turn.tuck*(1-smooth((t-.036)/.696)))
        if model in ('comet','fairlane','tempest','gto','catalina','riviera'):
            # Hold the diagonal shut line beside the paired vertical lenses.
            side_z = lerp(hf-.015,self.face(x,cap.y,.001).z,t)
            p.z = lerp(p.z,side_z,k*.923)
        if model=='cyclone':
            p.z += .016*exp(-((xx/self.width-.41)/.123)**2)
        p.z = min(p.z,hf-.013)
        p.z = max(p.z,self._blade_z(x)+.049*(1-smooth(t/.17)))
        p.z = lerp(p.z,cap.z,smooth((t-.883)/.117))
        return p

    def _cheek(self,s,t,u):
        a = self._front(s*self.width,t)
        angle = u*pi*.5
        y = lerp(a.y,lerp(self.base,self.h,t),sin(angle)**1.34)
        z = lerp(a.z,hf,1-cos(angle))
        x = lerp(a.x,s*outer(hf,y),sin(angle))
        return V((x,y,z))

    def _wing(self,s,q,t):
        # Coons patch between the rolled hood, leading brow, outer return
        # and fender. Each boundary is shared with its adjoining surface.
        fore = self._brow(s,q)
        aft = corner(s,hf,1-q)
        inside = hood_roll(s,1-t)+V((s*.004,-.003*(1-t),.004*(1-t)))
        outside = self._cheek(s,1,t)
        a = self._brow(s,0).lerp(corner(s,hf,1),t)
        b = self._brow(s,1).lerp(corner(s,hf,0),t)
        return fore.lerp(aft,t)+(inside-a)*(1-q)+(outside-b)*q+Y*.008*sin(pi*q)*sin(pi*t)

    def apron(self,u,v):
        """Rolled pan between the blade and the returned lower hem."""
        q = self._front(u*self.width,0)
        end = rocker(hf)
        narrow = self.spec.blade<.119
        edge = abs(u)**(6.7 if narrow else 4.6)
        y = lerp(lerp(self.floor,end,edge),q.y,v)
        # Start the radius inboard of the side stamping at every level.
        width = outer(hf,y)-lerp(.036,.033,v)
        x = lerp(u*width,q.x,smooth(v))
        lip = F+.151+(.039 if narrow else .057)*(1-u**4)
        toe = max(F+.074+.039*u*u,self._blade_z(x)+.053)
        z = lerp(toe,lip,(1-v)**1.61)
        z = lerp(z,q.z,smooth((v-.719)/.281))
        return V((x,y,z))

    def _valance_end(self,s,v,t):
        p = self.apron(s,v)
        a = t*pi*.5
        return V((lerp(p.x,s*outer(hf,p.y),sin(a)),p.y,lerp(p.z,hf,1-cos(a))))

    def _chin(self,u,t):
        # Keep the return inside the sill. A straight plate across a
        # tapered lip would leave a projecting triangle on both sides.
        q = self.apron(u,0)
        s = copysign(1,u)
        side = self._valance_end(s,0,t)
        linear = self.apron(s,0).lerp(sidepos(s,hf,rocker(hf)),t)
        inside = 1-u**4
        # The lower radiator tanks on these cars sit
        # immediately above this return, including at the ends of idle roll.
        rise = {'nova':.013,'camaro':.013,'impala':.013,'runner':.013,'dart':.009,'comet':-.018}.get(model,.023)
        target = V((u*outer(hf,rocker(hf)),q.y+rise*inside,hf+.106*inside))
        return q.lerp(target,t)+(side-linear)*abs(u)**6-Y*.003*sin(pi*t)*inside

    def skin(self):
        xs = rng(-self.shoulder,self.shoulder,36)
        for s in (-1,1):
            xs.extend(s*x for x in rng(self.shoulder,self.width,12)[1:])
        xs.sort()
        grid("Paint",[[self._front(x,t) for x in xs] for t in [0,.1,.25,.4,.55,.7,.8,.86,.89,.92,.95,.973,.99,1]],-Z)
        # Return the upper edge under the hood and over the radiator support.
        grid("Paint",[[self._lip(x)+V((0,dy,dz)) for x in rng(-self.shoulder,self.shoulder,36)]
                      for dy,dz in [(0,0),(-.004,.008),(-.009,.031),(-.02,.049)]],Y)
        us = rng(-1,1,46)
        grid('Paint',[[self.apron(u,v) for u in us] for v in rng(0,1,13)],-Z)
        grid('Paint',[[self._chin(u,t) for u in us] for t in rng(0,1,10)],-Y)
        for s in (-1,1):
            grid("Paint",[[self._wing(s,q,t) for q in rng(0,1,18)] for t in rng(0,1,14)],Y-Z)
            grid("Paint",[[self._cheek(s,t,u) for u in rng(0,1,10)] for t in rng(0,1,21)],s*X-Z)
            grid("Paint",[[self._valance_end(s,v,t) for t in rng(0,1,10)] for v in rng(0,1,13)],s*X-Z)
            seam = [self._wing(s,0,t) for t in rng(0,1,12)]
            pipe("Seal",[p-X*s*.002-Y*.001 for p in seam],.0031,5)
            depth = max(.132,self.h-seam[0].y+.017)
            plate("Paint",seam+[V((s*self.shoulder,self.h-depth,hf))],-s*X)
            grid("Paint",[[seam[0],seam[-1]-Y*depth],[seam[0]+V((-s*.049,-.021,.021)),
                  seam[-1]+V((-s*.049,-depth,0))]],Y)

    def _jog(self,x):
        u = abs(x)/hw
        if model=='gs':
            return .047*smooth((u-.47)/.072)
        if model in ('chevelle','galaxie','cyclone'):
            return .023*(1-smooth((u-.406)/.091))
        if model=='buick':
            return .064*smooth((u-.39)/.036)
        if model in ('amx','javelin'):
            return .031*smooth((u-.63)/.11)
        if model in ('tempest','catalina'):
            return .027*smooth((u-.41)/.32)
        return 0

    def _blade_z(self,x):
        k = min(1,abs(x)/(self.corner-self.radius))
        if model=='gp':
            return F+.113-.053*smooth((abs(x)-.209)/.105)+.023*k*k
        if model in ('gs','tempest','catalina','gtx','firebird','cyclone'):
            return F+.018+.052*(1-(1-k)**2)
        return F+.018+.037*k*k

    def _blade_section(self):
        # The cross section is (depth, fraction of the blade height).
        # Preserve the central land for the plate, lamps and bolt heads.
        if model in ('amx','javelin'):
            # One large, shallow stamping with the lamps set into the face.
            return [(.089,-.383),(.067,-.458),(.048,-.489),(.036,-.486),
                    (.019,-.434),(.008,-.311),(.003,-.186),(.001,.048),
                    (.001,.224),(.003,.361),(.009,.438),(.023,.478),
                    (.038,.491),(.061,.489),(.081,.461),(.089,.399)]
        if model in ('falcon','ranchero','nova','impala','biscayne','galaxie'):
            # Early bumpers have a deep skirt below a separate rolled rail.
            return [(.102,-.38),(.091,-.455),(.077,-.486),(.065,-.488),
                    (.052,-.445),(.034,-.308),(.019,-.134),(.012,-.048),
                    (.009,.036),(.012,.092),(.008,.168),(.002,.22),
                    (0,.318),(.005,.391),(.012,.437),(.024,.471),
                    (.044,.491),(.071,.487),(.092,.472),(.102,.437)]
        if self.spec.blade>=.12 and model not in ('riviera','buick','signet','d330'):
            # Later blades have a domed leading bead and a folded lower edge.
            return [(.104,-.37),(.091,-.467),(.076,-.489),(.062,-.492),
                    (.053,-.478),(.039,-.421),(.025,-.301),(.011,-.126),
                    (.006,.017),(.004,.143),(.001,.217),(0,.302),
                    (.002,.368),(.008,.414),(.021,.455),(.043,.487),
                    (.067,.493),(.091,.477),(.102,.441),(.104,.362)]
        # Slender blades roll underneath and leave a wide painted valance.
        return [(.083,-.419),(.061,-.479),(.037,-.486),(.024,-.453),
                (.014,-.382),(.006,-.291),(.002,-.176),(0,-.048),
                (0,.093),(.002,.207),(.007,.308),(.014,.391),
                (.024,.447),(.043,.483),(.068,.475),(.081,.427)]

    def _section(self,x,a=0,tail=0):
        """Sweep the chrome around the corner, then turn it into the wing."""
        s = copysign(1,x)
        p = self.turn
        lateral = abs(x)+self.radius*sin(a)
        change = smooth((lateral-hw*.694)/(self.corner-hw*.694))
        center = self.blade+self._jog(x)
        z = self._blade_z(x)+self.reach*(1-cos(a))
        result = []
        for depth,v in self._blade_section():
            top = clamp(.5+v)
            height = .001*lerp(p.bottom,p.top,top)
            y = lerp(center+self.spec.blade*v,height,change)
            start = z+.001*p.sweep*change*(1-top)**1.38
            # In side view the rear edge is rarely vertical. Use both
            # measured lengths and roll the last few mm back to the body.
            reach = .001*lerp(p.lower,p.upper,top)
            reach -= .001*p.radius*(1-sqrt(4*top*(1-top)))
            end = min(F+reach,arch_limits(Zf)[0]-.022)
            station = lerp(start,max(start+.016,end),tail)
            if model=='442':
                # Upturned horns flank the outer lamps. The upper edge
                # steps down to the broad side trim behind the corner.
                peak = smooth((lateral-.825)/.049)*(1-smooth((station-F-.114)/.058))
                y += .119*peak*top**1.72
            fold = smooth((tail-.786)/.214)
            # Interpolate the whole section from the upper mounting
            # surface. Sampling the folded sill below it would pinch
            # the lower half of a deep bumper into the side of the car.
            width = outer(max(station,hf),p.top*.001)+.032-.041*(1-top)**1.38
            radius = max(.058,width-(self.corner-self.radius))
            inset = min(depth,radius*.792)+.017*fold
            bx = abs(x)+(radius-inset)*sin(a)
            result.append(V((s*bx,y,station+depth*cos(a))))
        return result

    def bumper(self):
        # Firebird carries its chrome around both grille openings instead.
        if model!='firebird':
            e = self.corner-self.radius
            rows = [self._section(x) for x in rng(-e,e,64)]
            for s in (-1,1):
                turn = [self._section(s*e,a) for a in rng(0,pi/2,18)[1:]]
                turn.extend(self._section(s*e,pi/2,t) for t in (.097,.212,.331,.448,.568,.686,.802,.858,.905,.957,1))
                plate('Chrome',turn[-1],Z)
                rows = turn[::-1]+rows if s<0 else rows+turn
            grid('Chrome',rows,-Z,loop=True)
            for s in (-1,1):
                for u in (.283,.667):
                    x = s*u*hw
                    p = self.on_beam(x,.026)+Z*.001
                    cyl('Nickel',p+Z*.011,Z,.006,.026,12)
                    screw('Polish',p,-Z,.008,.006)
                if model in ('starliner','rambler','cougar'):
                    x = s*hw*(.54 if model=='cougar' else .355)
                    p = V((x,self.blade-.041,self._blade_z(x)))
                    box('Chrome',p,(.037,.181,.058),.013,R("X",-.156),.015,4)
                    if model in ('rambler','cougar'):
                        box('Seal',p-Z*.028,(.019,.146,.014),.006,R("X",-.156))
        self._plate()

    def _plate(self):
        y = self.blade+self._jog(0)
        if self.spec.blade<.119:
            y = max(.285,y-self.spec.blade/2-.077)
        if model=='gp':
            y = .251
        if model=='firebird':
            y = self.lo-.139
        if model=='buick':
            y -= .093
        p = V((0,y,F+.001))
        box('Iron',p+Z*.028,(.309,.15,.043),.009)
        for s in (-1,1):
            box('Iron',p+V((s*.119,.019,.084)),(.029,.072,.127),.007)
        license_panel(p,-1)

    def on_beam(self,x,y=0):
        return V((x,self.blade+self._jog(x)+y,self._blade_z(x)+.003))

    def marker(self,x,y,w,h,mat='AmberGlass',vent=False):
        # Seat the lens almost flush. A lamp in a cooling slot needs
        # to stand a few mm forward of the raised lip of the aperture.
        p = self.on_beam(x,y)
        _marker(p+Z*(.004 if vent else .012),w,h,mat)

    def on_pan(self,u,y):
        floor = self.apron(u,0).y
        top = self.apron(u,1).y
        return self.apron(u,(y-floor)/(top-floor))-Z*.006


def sealed_beam_lens(p,rad):
    """Crowned reflector, prismatic glass flutes and horizontal bands.

    Keep the optical center 44 mm ahead of the housing for both nominal
    lamp sizes. Both materials switch to the runtime bulb when lit.
    """
    def depth(r):
        return .0431-.020*r*r-.006*r**4

    lathe('Headlamp',p,-Z,[(.009,rad*.918)]+[(depth(t),rad*.915*t)
          for t in rng(1,.055,12)],36)
    torus('Lens',p-Z*.018,Z,rad*.891,.0019,36,6)
    def glass(x,y,offset):
        return p+V((rad*.915*x,rad*.915*y,-depth(hypot(x,y))-offset))

    # The facets are separate from the bright radial roll near the rim.
    # Wider central prisms and fine flutes at the sides break reflections.
    for i in range(-12,13):
        base = i*.077
        width = .028 if abs(i)>4 else .024
        cols = []
        for dx,d in [(-width,-.0001),(-.008,.00075),(.008,.00082),(width,-.0001)]:
            x = base+dx
            h = sqrt(.959**2-x*x)
            cols.append([glass(x,h*v,d) for v in rng(-1,1,12)])
        grid('Lens',cols,-Z,soft=False)
    for y in (-.715,-.336,.115,.445,.715):
        w = sqrt(.94**2-y*y)
        for t in (-1,1):
            linepts = [glass(x,y+.017*t,.00093) for x in rng(-w,w,20)]
            pipe('Lens',linepts,.00067,5)
    for x in (-.33,.33):
        grid('Lens',[[glass(x+dx,y,.0011) for dx in rng(-.23,.23,8)]
                     for y in (-.094,-.07,-.032,-.01)],-Z,soft=False)


def _lamp(p,r=.071):
    # The original sealed beam and its LightGlass material have a fixed
    # optical axis. Seat the reflector behind the surrounding trim.
    headlight(p+Z*.012,r)
    torus('Shadow',p+Z*.002,Z,r*1.145,.0045,28,6)


def _marker(p,w,h,mat='Hazard',r=.011):
    """Shallow cast bezel, fluted lens and two small attachment screws."""
    box('Seal',p+Z*.031,(w+.006,h+.005,.049),.005,radius=r+.002,steps=3)
    box('Polish',p+Z*.003,(w+.014,h+.013,.031),.006,radius=r+.005,steps=4)
    box('Shadow',p-Z*.011,(w+.004,h+.004,.009),.003,radius=r+.001,steps=4)
    box(mat,p-Z*.015,(w,h,.012),.004,radius=r,steps=4)
    for q in rng(-w*.375,w*.375,max(3,round(w/.015))):
        line(mat,p+V((q,-h*.374,-.021)),p+V((q,h*.374,-.021)),.0015,4)
    for s in (-1,1):
        screw('Nickel',p+V((s*(w/2+.002),0,-.017)),-Z,.0023,.002)


def _round_marker(p,r,mat='Hazard'):
    lathe('Chrome',p,-Z,[(-.033,r*1.069),(.005,r*1.126),(.013,r*1.073),(.016,r*.986)],24)
    cyl('Black',p-Z*.016,Z,r,.006,24)
    lathe(mat,p,-Z,[(.016,r*.918),(.021,r*.903),(.027,r*.694),(.029,r*.347)],26)
    torus(mat,p-Z*.027,Z,r*.653,.0024,26,5)


def _side_lens(s,z,y,w,h,material,skew=0):
    """Cast bezel and fluted reflector conforming to the fender section."""
    def p(x,v,d):
        return sidepos(s,z+x-v*skew,y+v,d)
    def ring(inset,d):
        return [p(x,v,d) for x,v in rect(w+inset,h+inset,.006,4)]
    grid('Chrome',[ring(.014,-.004),ring(.014,.004),ring(.012,.0075),
                   ring(.004,.008),ring(0,.0055)],X*s,loop=True)
    grid(material,[[p(x,v,.0061) for x in rng(-w*.5,w*.5,7)]
                   for v in rng(-h*.5,h*.5,5)],X*s)
    for x in rng(-w*.46,w*.46,max(7,round(w/.007))):
        pipe(material,[p(x,v,.0064) for v in rng(-h*.433,h*.433,4)],.0012,4)


def _side_markers(n):
    if year<1968:
        return
    for s in (-1,1):
        if model in ('runner','barracuda','charger'):
            # The bright ring on the '68 Chrysler cars sits nearly flush.
            z,y = {'charger':(.354,.654),'runner':(.256,.511),
                   'barracuda':(.298,.463)}[model]
            p = sidepos(s,F+z,y,.003)
            cyl('Chrome',p,X,.024,.012,24,.003)
            cyl('Seal',p+X*s*.005,X,.019,.01,20,.002)
            cyl('AmberGlass',p+X*s*.008,X,.016,.008,24,.003)
        elif model in ('amx','javelin'):
            _side_lens(s,F+.263,.643 if model=='amx' else .632,.084,.029,'AmberGlass')
        elif model=='dart':
            _side_lens(s,F+.316,.514,.099,.029,'Hazard')
        elif model=='gs':
            _side_lens(s,F+.302,.525,.075,.038,'Lens')
        elif model=='cyclone':
            _side_lens(s,F+.388,.521,.177,.054,'Lens')
        elif model=='gp':
            _side_lens(s,F+.376,.405,.176,.051,'Lens',.52)


def _corner_lamp(n,s):
    """One lens turns the leading edge into a narrow side reflector."""
    pontiac = model=='gp'
    base = n.mid-(.002 if pontiac else .055)
    half = .084 if pontiac else .048
    start = .753 if pontiac else hw*.851
    width = .072 if pontiac else .026
    def strip(v,offset=0):
        y = base+v*half
        # The side of the casting angles back onto the turned fender.
        z = n.face(start,y).z-.016
        outer_x = outer(hf,y)
        x = min(start+width,outer_x-.024)
        points = [V((s*a,y,z-offset)) for a in rng(start,x,5)]
        for a in rng(0,pi*.5,9)[1:]:
            points.append(V((s*lerp(x,outer_x+.009+offset,sin(a)),y,
                             lerp(z-offset,hf,1-cos(a)))))
        points.extend(sidepos(s,hf+t,y,.009+offset) for t in rng(.002,.019 if pontiac else .033,4))
        return points
    low = strip(-1)
    high = strip(1)
    outline = low+high[::-1]
    grid('Chrome',[outline,strip(-1,-.028)+strip(1,-.028)[::-1]],X*s-Z,loop=True)
    pipe('Polish',outline,.005,7,True)
    if pontiac:
        grid('Lens',[strip(v)[:14] for v in rng(-1,1,7)],-Z)
        grid('AmberGlass',[strip(v)[13:] for v in rng(-1,1,7)],s*X)
        for i in (3,6,13):
            pipe('Chrome',[strip(v,.001)[i] for v in rng(-1,1,9)],.0022,6)
    else:
        for a,b in ((-1,-.063),(.063,1)):
            grid('Lens',[strip(v) for v in rng(a,b,5)],X*s-Z)
        pipe('Polish',strip(0,.001),.004,6)
    for v in rng(-.904,.904,15):
        pipe('Lens',strip(v,.0006)[:13 if pontiac else None],.0012,4)


class _Opening:
    """Recess, return flange and bright lip in a curved fascia.

    u and v run from -1 to +1 across and up the casting. A warp changes the
    shape of the surround and every slat and molded rib within it together.
    """
    def __init__(self,n,x,half,y=None,height=None,r=.026,warp=None,
                 depth=0,lip=.009,metal='Chrome',well='Shadow',rim='Nickel'):
        self.n = n
        self.x,self.a = x,half
        self.y = n.mid if y is None else y
        self.b = (height or n.spec.height)/2
        self.r = min(r,self.a*.994,self.b*.994)
        self.warp,self.depth = warp,depth
        # Sample straight edges too. A four-corner outline would bridge the
        # curved face, leaving the horizontal trim floating above the grille.
        outline = rect(self.a*2,self.b*2,self.r,6)
        uv = []
        for i,(a,b) in enumerate(outline):
            c,d = outline[(i+1)%len(outline)]
            count = max(1,ceil(hypot(c-a,d-b)/.068))
            uv.extend((lerp(a,c,j/count)/self.a,lerp(b,d,j/count)/self.b) for j in range(count))
        def loop(d,width):
            return [self.p(u*(1+width/self.a),v*(1+width/self.b),d) for u,v in uv]
        # Recessed backing follows the bow of the grille.
        # The Cyclone has a narrow jog at both edges of its raised center.
        # Sample across the entire step so paint cannot show between blades.
        layers = rng(.012,1,28) if model=='cyclone' else (.012,.25,.5,.75,1)
        rows = [[self.p(u*k,v*k,.022) for u,v in uv] for k in layers]
        grid(well,rows,-Z,loop=True)
        plate(well,rows[0],-Z)
        grid(rim,[rows[-1],loop(.008,.002),loop(-.001,.003)],-Z,loop=True)
        if lip:
            returns = [[(n.turn_in if d>.04 else n.trim_return)(p,self.x) for p in loop(d,w)]
                       for d,w in ((.009,lip+.003),(.049,lip+.013))]
            grid(metal,[loop(0,.002),loop(-.005,lip*.45),loop(-.006,lip*.83),
                        loop(-.002,lip),returns[0]],-Z,loop=True)
            grid('Paint' if metal=='Chrome' else metal,returns,-Z,loop=True)
            pipe(metal,loop(-.004,lip*.72),min(lip*.38,.004),6,True)

    def p(self,u,v,d=0):
        x,y = self.x+u*self.a,self.y+v*self.b
        if self.warp:
            x,y = self.warp(x,y,u,v)
        return self.n.face(x,y,d+self.depth)

    def _limit(self,t,a,b):
        k = max(0,abs(t)*b-b+self.r)
        return (a-self.r+sqrt(max(0,self.r**2-k*k)))/a

    def across(self,v,mat='Nickel',radius=.0037,z=.011,lo=-1,hi=1):
        bound = self._limit(v,self.a,self.b)
        left,right = max(-bound,lo),min(bound,hi)
        if left < right:
            count = max(4,ceil(self.a*(right-left)/.081))
            pts = [self.p(u,v,z) for u in rng(left,right,count)]
            pipe(mat,pts,radius,5)
            if z<.006:
                grid('Iron',[pts,[p+Z*(.024-z) for p in pts]],Y)

    def up(self,u,mat='Iron',radius=.0033,z=.014,lo=-1,hi=1):
        bound = self._limit(u,self.b,self.a)
        pts = [self.p(u,v,z) for v in rng(max(-bound,lo),min(bound,hi),6)]
        pipe(mat,pts,radius,5)
        if z<.006:
            grid('Iron',[pts,[p+Z*(.024-z) for p in pts]],X)

    def mesh(self,rows,cols,cross='Nickel',vertical='Iron',span=1):
        if cols:
            for u in rng(-span,span,cols+1)[1:-1]:
                self.up(u,vertical)
        if rows:
            for v in rng(-1,1,rows+1)[1:-1]:
                self.across(v,cross,lo=-span,hi=span)


def _bezel(n,x,y,r=.092,skin='Paint',flare=.024,depth=0,visor=.025,drop=0):
    """Cast ring with an integral brow. Blend the rear skirt into the fender."""
    p = n.face(x,y,depth)
    def section(t,reach,d,extension=0):
        a,b = cos(t),sin(t)
        edge = r*1.14+reach
        q = n.face(x+a*edge,y+b*edge+drop*b*b,0)
        q.z = lerp(p.z,q.z,extension)+d-visor*max(0,b)**1.5*min(1,reach/flare)*(1-extension)
        if extension==1:
            return n.turn_in(q,x)
        return n.trim_return(q,x) if extension>=.53 else q
    angles = rng(0,tau,40)[:-1]
    rows = [[section(t,*s) for t in angles] for s in [
        (0,-.002),(.004,-.011),(.009,-.013),(flare*.79,-.011,.31),
        (flare,-.002,.53),(flare+.004,.014,.89),(flare+.009,.057,1)]]
    grid(skin,rows,-Z,loop=True)
    pipe('Polish',rows[2],.003,6,True)
    _lamp(p,r)


# Short die-cast emblems. Keep their relief and placement legible in the
# inspection camera without putting flat lettering across a curved surface.
_LETTER_PATHS = {
    'F': ('000989','0464'),
    'B': ('00096988867404','7483817000'),
    'E': ('89090080','0464'),
    'H': ('0009','0484','8089'),
    'I': ('4940',),
    'L': ('090080',),
    'P': ('00097988867404',),
    'U': ('090110708189',),
    'V': ('094089',),
    'Y': ('094489','4440'),
    'K': ('0900','890480'),
    'W': ('0910457089',),
    'N': ('00098089',),
    'D': ('00094988814000',),
    'S': ('887919080615748381701001',),
    'G': ('88791908011070818444',),
    'T': ('0989','4940'),
    'O': ('197988817010010819',),
    'C': ('8879190801107081',),
    'J': ('0989','6961602102'),
    'R': ('00097988867404','4480'),
    'A': ('0028496880','1373'),
    'M': ('0009458980',),
    'X': ('0980','8900'),
    '0': ('197988817010010819',),
    '3': ('081979888674448381701001',),
    '5': ('890905758481701001',),
    '6': ('887919080110708184751505',),
    '9': ('011070818879190806157585',),
    '4': ('6960','690383'),
    '2': ('08197988860080',),
    '/': ('2089',)
}


def _stud(p,r=.003,reach=.043):
    """Cast retaining post from the back of the trim to the stamped panel."""
    cyl('Iron',p+Z*(reach*.5),Z,r,reach,10)


def _bowtie(p,scale):
    _stud(p-Z*.0126,.005*scale)
    icon(p,scale=scale)


def _script(p,text,h=.031,mat='Polish',back=None):
    if back:
        box(back,p+Z*.005,(len(text)*h*1.2+.012,h*1.38,.014),.003,radius=.005)
    for j,ch in enumerate(text):
        offset = (j-(len(text)-1)*.5)*h*1.18
        for path in _LETTER_PATHS[ch]:
            pts = [p+V((-offset-(int(path[i])-4)*h*.104,(int(path[i+1])-4.5)*h/9,-.005))
                   for i in range(0,len(path),2)]
            pipe(mat,pts,h*.081,6)
            for q in (pts[0],pts[len(pts)//2]):
                _stud(q,h*.058)


def _crest(p,scale=1,mat='Red'):
    _stud(p-Z*.004,.007*scale,.055)
    for m,k,d in [('Chrome',1,0),(mat,.74,-.004)]:
        points = [p+V((x*k*scale,y*k*scale,d)) for x,y in
                  [(-.024,.031),(.024,.031),(.016,.002),(0,-.044),(-.016,.002)]]
        plate(m,points,-Z)
        pipe(m,points,.0023,5,True)
    line('Polish',p+V((0,.018*scale,-.006)),p+V((0,-.023*scale,-.006)),.0021,5)


def _pan_slot(n,u,w,h):
    # Vent slots in the rolled valance follow the panel in both directions.
    def pt(x,y,d):
        q = n.apron(u+x,w+y)
        return q+Z*d
    border = [pt(x,y,-.005) for x,y in rect(h,.209,.046,6)]
    grid('Seal',[border,[p+Z*.014 for p in border]],-Z,loop=True)
    grid('Shadow',[[pt(x,y,-.004) for x in rng(-h/2,h/2,15)] for y in rng(-.099,.099,6)],-Z)
    pipe('Iron',border,.004,6,True)


def mustang_hood_roll(u,t):
    """The front hem narrows as it rolls over the open grille."""
    p = hood_skin(u,hf)
    turn = pi*t*.5
    a = sin(turn)
    b = 1-cos(turn)
    # Each corner kicks up along the crease over the fluted cheek.
    kick = max(0,9*abs(u)-8)
    hem = .741+.010*(1-u*u)+.010*kick
    return V((p.x*(1-.016*b),lerp(p.y,hem,b),
              hf-(.132-.022*u*u-.004*kick)*a))


class _Mustang(_Front):
    """1965 hardtop. The lamp castings join the ends of the grille panel."""

    def __init__(self,z0,h):
        super().__init__(z0,h)
        self.base = .463
        self.corner = .850
        self.radius = .090
        self.lamp_x = .703

    def _edge(self,s,q,v):
        # Bounds of the removable headlamp casting. The inside of the top
        # edge turns under the narrowing corner of the moving hood.
        a = hood_roll(s,1)+V((s*.004,-.003,.004))
        wave = max(0,sin(pi*v))
        x = lerp(lerp(.567,abs(a.x),v)+.003*wave,
                 lerp(.769,.775,v)+.043*wave**.66,q)
        bottom = V((s*x,.549+.007*q**7,F+.104+.012*q-.023*sin(pi*q)))
        top_pt = V((s*x,a.y+.009*q+.003*sin(pi*q),a.z+.026*q-.024*sin(pi*q)))
        p = bottom.lerp(top_pt,v)
        p.z += wave*(.039-.022*q)
        return p

    def _lamp_wall(self,s,v,t):
        edge = self._edge(s,1,v)
        # Ease into the side stamping at the hood station. A straight
        # return catches a triangular reflection at the outer corner.
        y = lerp(edge.y,lerp(.556,self.h,v),t*t*(2.94-1.94*t))
        z = lerp(edge.z,hf,1-cos(pi*.5*t))
        p = edge.lerp(sidepos(s,hf,y),sin(pi*.5*t))
        p.y,p.z = y,z
        p.x -= s*.010*sin(pi*t)*t*v
        return p

    def _wing(self,s,q,t):
        edge = self._edge(s,q,1)
        end = corner(s,hf,1-q)
        inside = hood_roll(s,1-t)+V((s*.004,-.003*(1-t),.004*(1-t)))
        outside = self._lamp_wall(s,1,t)
        f = smooth(t)
        a = self._edge(s,0,1).lerp(corner(s,hf,1),f)
        b = self._edge(s,1,1).lerp(corner(s,hf,0),f)
        p = edge.lerp(end,f)+(inside-a)*(1-q)+(outside-b)*q
        return p+Y*.0035*sin(pi*t)**2*sin(pi*q)

    def _bucket(self,s):
        # Form the concave cast bezel around a recessed 7-inch beam. The
        # outer edge also defines the leading end of the front wing.
        p = V((s*self.lamp_x,.651,F+.123))
        headlight(p,.089)
        torus('Chrome',p-Z*.019,Z,.0945,.0036,48,8)
        border = []
        for q in rng(0,1,16)[:-1]:
            border.append(self._edge(s,q,0))
        for v in rng(0,1,20)[:-1]:
            border.append(self._edge(s,1,v))
        for q in rng(1,0,16)[:-1]:
            border.append(self._edge(s,q,1))
        for v in rng(1,0,20)[:-1]:
            border.append(self._edge(s,0,v))
        rim = [p+V((e.x-p.x,e.y-p.y,0)).normalized()*.096-Z*.021 for e in border]
        grid('Paint',[[a.lerp(b,u)+Z*(.007*sin(pi*u)**1.5)
                       for a,b in zip(rim,border)] for u in rng(0,1,9)],-Z,loop=True)
        grid('Seal',[rim,[e+Z*.026 for e in rim]],loop=True)
        pipe('Seal',border,.0014,5,True)
        for i in (2,15,37,50):
            e = rim[i].lerp(border[i],.883)+Z*.0017
            cyl('Shadow',e-Z*.0008,-Z,.0051,.0026,16)
            screw('Nickel',e-Z*.0013,-Z,.0037,.0032)
        # One surface gives the raised shoulder a continuous highlight.
        sweep = []
        for t in rng(0,1,12):
            row = [self._wing(s,q,t) for q in rng(0,1,16)]
            row.extend(self._lamp_wall(s,v,t) for v in rng(1,0,20)[1:])
            sweep.append(row)
        grid('Paint',sweep,Y-Z+X*s)
        slots = [row[0] for row in sweep]
        pipe('Seal',[e-X*s*.002-Y*.001 for e in slots],.003,6)
        grid('Paint',[slots,[e+V((s*.003,-.046,.045)) for e in slots]],-s*X)
        grid('Paint',[[slots[0],slots[-1]-Y*.075],
                      [slots[0]+V((-s*.024,-.016,.075)),slots[-1]+V((-s*.024,-.075,0))]],Y)

    def _grill(self,u,v,d=0):
        # The bottom corners have a large radius. The sides turn in again
        # just under the hood. u spans -1..1 and v runs from bottom to top.
        t = min(1,v/.278)
        w = .445+.046*sqrt(max(0,1-(1-t)**2))+.009*sin(pi*v)-.002*v
        y = lerp(self.lo,self.hi,v)+.005*(1-u*u)
        z = F+.062+.033*u*u+.009*(1-v)**2+d
        return V((w*u,y,z))

    def _flutes(self,s,v,q):
        # Three deep, narrow gills curl back toward each headlamp rim.
        p = self._grill(s,v).lerp(self._edge(s,0,v),q)
        arc = max(0,sin(pi*v))
        p.z -= .013*sin(pi*q)*(.81-.99*arc)
        # Rounded ends on each flute stop before the raised outer lip.
        for x in (.365,.559,.752):
            k = smooth((v-.152)/.082)*smooth((.795+.092*x-v)/.082)
            c = (q-x+.022*arc)/.050
            p.z += .0150*k*exp(-c*c)-.0035*k*exp(-(c-1.75)**2)
        return p

    def _honeycomb(self):
        # The 1965 grille has a staggered hexagonal screen behind the
        # chrome crossbars. Batch the cell lips into one indexed surface.
        g = self._grill
        verts,faces = [],[]
        dx,dy = .025,.087
        for i in range(-39,40):
            u = i*dx
            for j in range(11):
                v = .055+j*dy+(i%2)*dy*.5
                if v>.959:
                    continue
                k = len(verts)
                for t,d in ((1,.057),(.844,.0582)):
                    for b in range(6):
                        a = pi*b/3
                        verts.append(g(u+dx*t*cos(a)/1.5,v+dy*t*sin(a)/sqrt(3),d))
                for b in range(6):
                    h = (b+1)%6
                    faces.append((k+b,k+b+6,k+h+6,k+h))
        coachwork.primitive('Iron',verts,faces,False)

    def _grille_panel(self):
        g = self._grill
        us = rng(-1,1,48)
        vs = [0,.006,.017,.032,.053,.081]+rng(.113,1,23)
        # The rolled hood is the top moulding. Below it a chrome U follows
        # the sides and bottom, stepped back inside the painted return.
        rim = [g(-1,v) for v in reversed(vs[1:])]
        rim += [g(u,0) for u in us]
        rim += [g(1,v) for v in vs[1:]]
        def step(dx,dy,dz):
            return [V((p.x*(1-dx/.517),p.y+dy*clamp((self.hi-p.y)/.071),p.z+dz)) for p in rim]
        grid('Paint',[rim,step(.003,.003,-.001),step(.006,.006,.005),step(.008,.007,.016)],Y-Z)
        grid('Chrome',[step(.008,.007,.017),step(.009,.009,.010),step(.011,.012,.008),
                       step(.013,.015,.010),step(.016,.016,.034)],Y-Z)
        grid('Black',[step(.016,.016,.034),step(.017,.017,.061),step(0,0,.063)],Y-Z)
        grid('Shadow',[[g(u,v,.064) for u in us] for v in vs],-Z)
        self._honeycomb()
        # Match the x stations of the grille and cheeks to the hood hem.
        # Otherwise a flat triangle folds across the first pressing.
        qs = rng(0,1,64)
        edge = [g(u,1) for u in us]
        for s in (-1,1):
            cheek = [self._flutes(s,1,q) for q in qs[1:]]
            edge = cheek[::-1]+edge if s<0 else edge+cheek
        lip = []
        for p in edge:
            u = p.x/edge[-1].x
            lip.append(hood_roll(u,1)+V((.004*u,-.003,.004)))
        grid('Paint',[lip,edge],-Y-Z)
        grid('Paint',[edge,[p+V((0,-.003,.064)) for p in edge]],-Y)
        grid('Paint',[lip,[p+V((0,-.007,.092)) for p in lip]],Y)
        for s in (-1,1):
            grid('Paint',[[self._flutes(s,v,q) for q in qs] for v in vs],-Z)
            for x in (.365,.559,.752):
                path = []
                for v in rng(.215,.735+.092*x,16):
                    path.append(self._flutes(s,v,x-.022*sin(pi*v))-Z*.0004)
                pipe('Shadow',path,[.0008]+[.0024]*(len(path)-2)+[.0008],6)
            # Chrome crossbar tapers toward the outer grille frame.
            beam = []
            for t in rng(0,1,18):
                p = g(s*lerp(.238,.997,t),.528,.010+.013*t*t)
                h = lerp(.010,.0043,t)
                beam.append([p+V((0,y*h,d)) for y,d in
                             [(-1,.024),(-1,.005),(-.52,-.002),(0,-.004),(.63,-.002),(1,.006),(1,.024)]])
            grid('Chrome',beam,-Z,loop=True)
        for a,b in ((.083,.259),(.795,1.008)):
            pipe('Chrome',[g(0,i,.009) for i in rng(a,b,4)],[.009,.0036,.003,.0036,.007],10)
        _pony_badge(g(0,.527,-.002))

    def _bridge(self):
        # A narrow air slot separates the grille panel from the filler
        # above the bumper. It becomes a closed fender end at each side.
        front = [self._grill(u,0) for u in rng(-1,1,48)]
        for s in (-1,1):
            path = [self._flutes(s,0,q) for q in rng(0,1,64)[1:]]
            path.extend(self._edge(s,q,0) for q in rng(0,1,16)[1:])
            front = path[::-1]+front if s<0 else front+path
        def line_at(p,dy,z):
            k = smooth((abs(p.x)-.477)/.092)
            return V((p.x,lerp(.526,.524,k)+dy,F+z+.021*(p.x/.769)**2))
        high = [p+V((0,-.011,.012)) for p in front]
        mid = [line_at(p,.003,.124) for p in front]
        low = [line_at(p,-.023,.086)+V((0,.001,.027))*smooth((abs(p.x)-.451)/.104) for p in front]
        grid('Paint',[front,[p+V((0,-.006,.005)) for p in front],high,mid],-Z-Y)
        k = next(i for i,p in enumerate(mid) if abs(p.x)<.566)
        under = [p+V((0,-.019,.005)) for p in mid]
        for a,b,m in [(0,k+1,'Paint'),(k,len(mid)-k,'Shadow'),(len(mid)-k-1,len(mid),'Paint')]:
            grid(m,[mid[a:b],under[a:b]],-Z)
        ledge = [p.lerp(q,.764)+V((0,.001,-.005)) for p,q in zip(under,low)]
        grid('Paint',[under,ledge,low,[p-Y*.011-Z*.005 for p in low]],Y-Z)
        grid('Paint',[[p-Y*.011-Z*.005 for p in low],[self.apron(p.x/.769,1) for p in front]],-Z)
        for s in (-1,1):
            i = 0 if s<0 else -1
            points = [front[i],front[i]+V((0,-.006,.005)),high[i],mid[i],
                      under[i],ledge[i],low[i],low[i]-Y*.011-Z*.005,self.apron(s,1)]
            def arc(p,t):
                return V((lerp(p.x,s*outer(hf,p.y),sin(pi*.5*t)),p.y,lerp(p.z,hf,1-cos(pi*.5*t))))
            grid('Paint',[[arc(p,t) for t in rng(0,1,12)] for p in points],X*s-Z)

    def apron(self,u,v):
        x = u*lerp(.706,.769,v)+.014*u**7*sin(pi*v)**.633
        y = lerp(.268+.019*u*u+.023*u**8,self.base,v)
        z = F+.089+.068*(1-v)**1.5+.012*u*u-.019*u**8*(1-v)**2
        # The recess behind the number plate blends into two shallow
        # shoulders under the bumper and returns around the overriders.
        z += .012*(1-smooth((abs(x)-.096)/.077))*smooth((v-.059)/.463)
        # Diagonal pressings, with soft corners across the top edge.
        fold = smooth((abs(x)-.262-.088*v)/.023)*smooth(v/.138)
        z += .007*fold*smooth((.903-v)/.151)
        z += .008*smooth((abs(x)-.414)/.043)+.026*smooth((v-.833)/.087)
        # The lamp housing sits in a pressed pocket on the same axis.
        # Keep the rim flush with the sheet even at the lower outer corner.
        d = hypot(abs(x)-.685,y-.365)
        surface = F+.144+.216*(abs(x)-.685)-.324*(y-.365)
        z = lerp(z,surface+.014*(1-smooth((d-.032)/.013)),1-smooth((d-.038)/.049))
        return V((x,y,z))

    def _valance_end(self,s,v,t):
        # The flasher sits low in this corner. Keep horizontal sections
        # across its pocket and turn the wing below the front sill.
        p = self.apron(s,v)
        edge = outer(hf,p.y)-.603*max(0,rocker(hf)-p.y)
        return V((lerp(p.x,s*edge,sin(t*pi*.5)),p.y,lerp(p.z,hf,1-cos(t*pi*.5))))

    def _chin(self,u,t):
        p = self.apron(u,0)
        s = copysign(1,u)
        end = self._valance_end(1,0,1)
        target = V((u*end.x,lerp(.286,end.y,u*u),hf+.081*(1-u**4)))
        edge = self._valance_end(s,0,t)
        side = self.apron(s,0).lerp(self._valance_end(s,0,1),t)
        return p.lerp(target,t)+(edge-side)*abs(u)**6-Y*.003*sin(pi*t)*(1-u*u)

    def _lower_wing(self,s):
        # Extend the rolled hem below the rising sill. Finish the fold
        # just before the first station of the painted wheel opening.
        first = self._valance_end(s,0,1)
        end = min(hf+.277,arch_limits(Zf)[0]-.011)
        def point(t,q):
            z = lerp(hf,end,t)
            edge = sidepos(s,z,rocker(z))
            y = min(edge.y,lerp(first.y,rocker(end),smooth(t)))
            foot = V((edge.x-s*.603*(edge.y-y),y,z))
            return foot.lerp(edge,q)
        grid('Paint',[[point(t,q) for q in rng(0,1,3)] for t in rng(0,.999,12)],X*s)
        grid('Paint',[[point(t,0)+V((-s*d,.27*d,0)) for d in (0,.009,.084)]
                      for t in rng(0,1,12)],-Y)

    def _parking_light(self,s):
        p = V((s*.685,.365,F+.142))
        axis = V((s*.216,-.324,-1)).normalized()
        lathe('Paint',p,axis,[(-.019,.038),(-.014,.044),(-.007,.049),(.001,.048)],32)
        lathe('Chrome',p,axis,[(-.011,.048),(.002,.050),(.006,.048),(.006,.041),(-.003,.040)],32)
        cyl('Black',p,axis,.042,.004,32)
        lathe('ParkingAmber',p,axis,[(.001,.039),(.008,.038),(.014,.035),(.016,.026),(.017,.012)],32)
        for radius in (.008,.016,.023,.029,.034):
            torus('ParkingAmber',p+axis*(.0174-.0027*(radius/.034)**2),axis,radius,.00072,28,5)
        for j in (-1,1):
            e = p+V((0,.042*j,-.0136*j))
            screw('Polish',e+axis*.006,axis,.0038,.003)

    def _blade_z(self,x):
        # The blade comes to a shallow point in plan. Two short shoulders
        # take it back sharply below the flutes at the ends of the grille.
        return F+.005+.038*abs(x)+.031*smooth((abs(x)-.432)/.106)

    def _section(self,x,a=0,tail=0):
        tip = smooth((abs(x)-.426)/.138)
        y = self.blade+.004*abs(x)+.005*tip+.002*sin(a)
        z = self._blade_z(x)+self.radius*(1-cos(a))+tail
        s = copysign(1,x)
        bx = x+s*self.radius*sin(a)
        # A rounded nose curls over a wide flat shelf. The outer shelf
        # sweeps up at the corner and then rolls down to a blunt end.
        k = smooth(tail/.114)
        shape = [(.084,-.016),(.066,-.019),(.042,-.021),(.024,-.021),
                 (.014,-.019),(.006,-.016),(.001,-.011),(0,-.005),
                 (.0003,.002),(.002,.008),(.006,.012),(.012,.014),
                 (.022,.015),(.049,.014),(.071,.018),(.081,.021),
                 (.087,.021),(.092,.018),(.094,.012),(.094,-.011)]
        # The stamping is about 65 mm deep, a third of the grille height.
        return [V((bx-s*sin(a)*d,y+.002+1.56*h*(1-.119*k)+.0008*tip,z+cos(a)*d)) for d,h in shape]

    def bumper(self):
        # The '65 carriage bolts sit on the shelf. Only the small bolts
        # through the tops of the two guards face forward.
        e = self.corner-self.radius
        xs = sorted(set(rng(0,e,28)+rng(.435,.541,13)))
        rows = [self._section(x) for x in [-x for x in reversed(xs[1:])]+xs]
        for s in (-1,1):
            turn = [self._section(s*e,a) for a in rng(0,pi*.5,19)[1:]]
            turn.extend(self._section(s*e,pi*.5,t) for t in rng(0,.158,11)[1:])
            last = turn[-1]
            cy = (max(p.y for p in last)+min(p.y for p in last))*.5
            for a in rng(0,pi*.5,9)[1:]:
                turn.append([V((p.x-s*.017*(1-cos(a)),lerp(cy,p.y,1-.673*(1-cos(a))),
                                p.z+.033*sin(a))) for p in last])
            plate('Chrome',turn[-1],Z)
            rows = turn[::-1]+rows if s<0 else rows+turn
            for x in (.455,.762):
                section = self._section(s*x)
                p = section[12].lerp(section[14],.468)
                lathe('Chrome',p,Y,[(-.005,.005),(-.001,.008),(.001,.009),
                                    (.003,.0066),(.0046,.003)],16)
            p = self._section(s*e,pi*.5,.089)[7]
            lathe('Chrome',p,s*X,[(-.006,.005),(.001,.009),(.004,.007),(.005,.003)],14)
        grid('Chrome',rows,-Z,loop=True)
        self._plate()

    def _plate(self):
        for s in (-1,1):
            # The guard is a deep wedge in profile. The rolled heel turns
            # under the lower panel, while the narrow foot sits on the blade.
            sections = []
            for y,x,z,depth,width in [
                    (.272,.447,.117,.050,.007),(.274,.447,.105,.071,.008),
                    (.278,.447,.099,.084,.009),(.287,.448,.092,.088,.0098),
                    (.319,.450,.076,.083,.0102),(.361,.452,.057,.073,.010),
                    (.405,.454,.039,.062,.009),(.431,.455,.031,.052,.008),
                    (.442,.456,.026,.041,.0075),(.448,.456,.024,.029,.007),
                    (.453,.456,.025,.024,.006),(.457,.456,.03,.019,.005)]:
                profile = [(-.77,1),(-1,.77),(-1,.264),(-.94,.129),(-.79,.054),
                           (-.54,.015),(0,0),(.54,.015),(.79,.054),(.94,.129),
                           (1,.264),(1,.77),(.77,1)]
                sections.append([V((s*(x+a*width*1.55),y,F+z+b*depth)) for a,b in profile])
            grid('Chrome',sections,-Z,loop=True)
            plate('Chrome',sections[0],-Y)
            plate('Chrome',sections[-1],Y)
            p = V((s*.456,.449,F+.025))
            lathe('Chrome',p,-Z,[(-.012,.004),(.001,.006),(.003,.004),(.0035,.002)],12)
            box('Iron',(s*.103,.355,F+.111),(.022,.096,.055),.005)
        p = V((0,.348,F+.071))
        tilt = -.147
        box('Iron',p+Z*.019,(.294,.144,.018),.004,R('X',tilt))
        license_panel(p,-1,tilt)

    def _aerial(self):
        # Radio-equipped hardtop. The mast stays with the right fender
        # when the hood opens. Match the slight forward lean of the whip.
        p = corner(1,hoodend-.107,.326)
        axis = V((.004,1,-.024)).normalized()
        lathe('Seal',p,axis,[(-.009,.018),(.001,.022),(.003,.021)],20)
        lathe('Chrome',p,axis,[(.001,.021),(.006,.02),(.01,.014),(.012,.010),
                               (.019,.01),(.022,.008),(.025,.006)],22)
        cyl('Nickel',p+axis*.018,axis,.011,.006,6,.0006)
        lathe('Polish',p,axis,[(.022,.005),(.039,.004),(.045,.0031),
                               (.323,.0027),(.325,.0019),(.581,.0014)],10)
        ball('Chrome',p+axis*.581,.0037,10,5)

    def _letters(self):
        """Wide die-cast letters on the rolled hem, with narrow bevels."""
        def strip(left,right,closed=False):
            sections = []
            for a,b in zip(left,right):
                points = []
                for t,d in ((0,-.0016),(0,.0023),(.14,.0035),(.86,.0035),(1,.0023),(1,-.0016)):
                    x = offset-.001*lerp(a[0],b[0],t)
                    v = .738-.0068*lerp(a[1],b[1],t)
                    points.append(hood_roll(x/(hoodwidth(hf)-.004),v)+normal*d)
                sections.append(points)
            grid('LetterChrome',sections,normal,loop=False,cycle=closed,soft=False)
            if not closed:
                plate('LetterChrome',sections[0],normal-X)
                plate('LetterChrome',sections[-1],normal+X)
        with group('Hood'):
            for j,letter in enumerate('FORD'):
                offset = (1.5-j)*.222
                normal = V((.103*offset,.568,-.823)).normalized()
                if letter=='F':
                    strip([(-19,-10),(-19,10)],[(-13,-10),(-13,10)])
                    strip([(-13,10),(19,10)],[(-13,5),(19,5)])
                    strip([(-13,2),(13,2)],[(-13,-2.5),(13,-2.5)])
                elif letter=='O':
                    strip(rect(40,20,9,5),rect(28,11,5,5),True)
                elif letter=='D':
                    def bowl(r):
                        return [(-r*1.92,r)]+[(r+cos(a)*r,sin(a)*r)
                                for a in rng(pi*.5,-pi*.5,11)]+[(-r*1.92,-r)]
                    inner = [(-13,5.5)]+[(8+cos(a)*6,sin(a)*5.5)
                             for a in rng(pi*.5,-pi*.5,11)]+[(-13,-5.5)]
                    strip(bowl(10),inner,True)
                else:
                    strip([(-19,-10),(-19,10)],[(-13,-10),(-13,10)])
                    strip([(-13,10),(12,10),(18,8),(19,3),(17,-2),(12,-3),(-13,-3)],
                          [(-13,6),(9,6),(12,5),(12.5,3),(12,2),(9,1),(-13,1)])
                    strip([(4,-3),(12,-10)],[(11,-3),(19,-10)])

    def skin(self):
        self._letters()
        self._aerial()
        self._grille_panel()
        self._bridge()
        us = sorted(set(rng(-1,1,110)+rng(-1,-.826,26)+rng(.826,1,26)))
        grid('Paint',[[self.apron(u,v) for u in us] for v in rng(0,1,23)],-Z)
        grid('Paint',[[self._chin(u,t) for u in us] for t in rng(0,1,9)],-Y)
        for s in (-1,1):
            self._bucket(s)
            grid("Paint",[[self._valance_end(s,v,t) for t in rng(0,1,12)]
                          for v in rng(0,1,23)],s*X-Z)
            self._parking_light(s)
            self._lower_wing(s)


def _small_ford(n):
    _bonnet_letters('FORD',.153,.030,mat='Nickel')
    g = _Opening(n,0,hw*.846,r=.048,lip=.018,
                 warp=lambda x,y,u,v:(x+.046*u*v,y-.006*(1-u*u)))
    # Nine columns of individually flanged slots follow the taper of
    # the surround. The center upright is slightly heavier than the ribs.
    g.mesh(5,10,'Black','Black')
    for col in range(9):
        for row in range(5):
            cell = [g.p((col-4)*.145+x/g.a,(row-2)*.386+y/g.b,.004)
                    for x,y in rect(.145*g.a-.012,.035,.006,3)]
            pipe('Nickel',[p+Z*.006 for p in cell],.006,6,True)
            pipe('Chrome',cell,.0038,6,True)
    for col in range(10):
        g.up((col-4.5)*.145,'Polish',.0055,-.001)
    for v in (-.61,-.22,.18,.57):
        g.across(v,'Nickel',.004,.008,-.97,-.65)
        g.across(v,'Nickel',.004,.008,.65,.97)
    for s in (-1,1):
        _bezel(n,s*hw*.738,n.mid-.028,.09,'Polish',.016,-.002,.004)
        n.marker(s*hw*.721,-.009,.086,.052)
        nudge = n.on_beam(s*hw*.398,.021)
        line('Nickel',nudge-X*.159,nudge+X*.159,.0044)


def _camaro(n):
    g = _Opening(n,0,hw*.848,r=.074,lip=.013,
                 warp=lambda x,y,u,v:(x+.013*u*v,y-.006*(1-u*u)))
    g.mesh(13,63,'Black','Black')
    for v in (-.89,.89):g.across(v,'Nickel',.0035,.002)
    for s in (-1,1):
        _bezel(n,s*hw*.731,n.mid,.089,'Iron',.013,-.003,.005)
        _round_marker(g.p(s*.612,.002,-.007),.053,'Nickel')
        _pan_slot(n,s*.416,.568,.54)
    _script(g.p(0,.09,-.009),'SS',.047,back='Black')
    _script(g.p(0,-.31,-.009),'350',.017)


def _concealed(n):
    # Each car keeps the same fixed surround in both states. The grille
    # covers disappear to expose the sealed beams and their black recesses.
    vertical = model=='riviera'
    x,spacing = {'charger':(.645,.165),'cougar':(.649,.161),'riviera':(.776,.162)}[model]
    with group('NightLamps'):
        for s in (-1,1):
            cx,cy = s*hw*x,n.mid-(.017 if vertical else 0)
            if not vertical:
                _Opening(n,cx,.171,cy,.179,.036,depth=-.008,lip=.005,
                         metal='Black',rim='Seal')
            for j in (-.5,.5):
                p = n.face(cx if vertical else cx+s*j*spacing,
                           cy+j*spacing if vertical else cy,-.014)
                headlight(p+Z*.006,.069)
                torus('Black',p+Z*.003,Z,.079,.005,32,6)
    if model=='charger':
        g = _Opening(n,0,hw*.843,r=.032,lip=.006,metal='Polish',rim='Black',
                     warp=lambda x,y,u,v:(x+.009*u*v,y-.005*(1-u*u)))
        g.mesh(15,53,'Black','Iron',.585)
        with group('LampDoors'):
            for s in (-1,1):
                for u in rng(.585,.997,19)[1:]:
                    g.up(s*u,'Iron')
                for v in rng(-1,1,16)[1:-1]:
                    g.across(v,'Black',lo=-1 if s<0 else .585,hi=-.585 if s<0 else 1)
                outline = [g.p(s*.784+x,v,.004) for x,v in rect(.394,1.89,.063,5)]
                pipe('Seal',outline,.0036,5,True)
        for s in (-1,1):
            _marker(n.on_pan(s*.695,.362),.155,.043)
        _charger_badge(g)
    elif model=='cougar':
        for s in (-1,1):
            g = _Opening(n,s*hw*.453,hw*.409,r=.049,lip=.008,metal='Polish',
                         warp=lambda x,y,u,v:(x+s*.029*(1-s*u)**3*.125*(1+v)*.5,y-.008*s*u))
            for u in rng(-.942,.942,25):
                with group('LampDoors' if s*u>.021 else 'Nose'):
                    g.up(u,'Chrome',.005,.001)
                    g.up(u-.009,'Nickel',.004,.008)
            g.up(s*.053,'Seal',.004,.001)
            _round_marker(n.on_pan(s*.783,.336),.043,'Lens')
        # The shield sits on the leading edge of a narrow projecting divider.
        for s in (-1,1):
            trim = [n.face(s*(.046+.024*t*t),lerp(n.lo,n.hi,t),-.018) for t in rng(0,1,10)]
            pipe('Chrome',trim,.006)
            grid('Nickel',[trim,[p+Z*.053 for p in trim]],s*X)
        shield = n.face(0,n.mid,-.025)
        box('Chrome',shield,(.079,.143,.023),.008,radius=.014,steps=4)
        box('Black',shield-Z*.013,(.063,.129,.012),.004,radius=.010,steps=4)
        _crest(shield-Z*.024,.84,'Red')
        with group('LampDoors'):
            badge = n.face(hw*.649,n.mid-.006,-.021)
            box('Black',badge+Z*.009,(.142,.071,.030),.005)
            rim('Chrome',badge-Z*.008,-Z,.142,.071,.007,.0034)
            hose('Polish',[badge+V((x,y,-.009)) for x,y in
                           [(-.062,.013),(-.023,.004),(-.014,.013),(.021,.01),(.039,-.003),(.06,-.011)]],.005)
    else:
        g = _Opening(n,0,hw*.652,r=.021,lip=.011,
                     warp=lambda x,y,u,v:(x+.017*u*v,y-.045*(1-abs(u))))
        g.mesh(6,18,'Nickel','Iron')
        g.up(0,'Chrome',.005,-.006)
        for s in (-1,1):
            blind = _Opening(n,s*hw*.776,hw*.091,n.mid-.017,.327,.033,
                             lambda x,y,u,v:(x+s*.013*v,y),-.006,.011,rim='Black')
            with group('LampDoors'):
                for v in rng(-.905,.905,19):
                    blind.across(v,'Iron',.0055,.002)
            n.marker(s*hw*.611,-.012,.122,.044,'Lens')
        _crest(g.p(-.515,.13,-.008),.69)


def _air_slot(n,x,width,height=.055):
    def p(a,b):
        return V((x+a,n.blade+n._jog(x)+b-.016,n._blade_z(x+a)-.004))
    border = [p(a,b) for a,b in rect(width,height,.012,5)]
    grid('Seal',[border,[q+Z*.047 for q in border]],-Z,loop=True)
    grid('Shadow',[[p(a,b) for a in rng(-width/2,width/2,14)] for b in (-height/2,height/2)],-Z)
    pipe('Polish',border,.0047,6,True)


def _nova(n):
    g = _Opening(n,0,hw*.663,r=.015,lip=.013)
    _script(g.p(-.48,.088,-.009),'SS',.026,back='Black')
    for v in rng(-.63,.63,6):
        g.across(v,'Polish',.004)
    for u in rng(-.944,.944,11):
        g.up(u,'Nickel',.0034)
    for v in (-.77,.77):
        g.across(v,'Chrome',.008,-.001)
    for s in (-1,1):
        x = s*hw*.786
        _Opening(n,x,.108,n.mid+.005,.247,.031,depth=-.003,lip=.013,metal='Polish',well='Alloy')
        _bezel(n,x,n.mid+.009,.09,'Chrome',.011,-.005,.004)
        _air_slot(n,s*hw*.438,.445)
        n.marker(s*hw*.579,-.015,.148,.049,vent=True)
    with group('Hood'):
        rail = [hood_roll(u,.776)-Z*.003 for u in rng(-.394,.394,18)]
        pipe('Polish',rail,.0048)
        _bowtie(rail[9]-Z*.006,.639)


def _dart(n):
    def ridge(x,y,u,v):
        return x,y+(.008+.004*v)*(1-smooth(abs(u)*2.66))-.006*smooth((abs(u)-.54)/.11)
    g = _Opening(n,0,hw*.851,r=.033,lip=.014,warp=ridge)
    g.mesh(4,67,'Black','Iron')
    for k in (-.912,-.023,.909):
        g.across(k,'Polish',.005,.0)
    g.across(.006,'Chrome',.009,-.007)
    g.up(0,'Nickel',.008,-.004)
    for s in (-1,1):
        x = s*hw*.753
        _Opening(n,x,.107,n.mid-.012,.216,.023,depth=-.008,lip=.009,well='Iron')
        _bezel(n,x,n.mid-.01,.089,'Polish',.008,-.009,.003)
        _marker(g.p(s*.571,.012,-.017),.162,.041,'Lens')
    _crest(g.p(0,.033,-.021),.66)


def _rambler(n):
    g = _Opening(n,0,hw*.548,r=.043,lip=.021,
                 warp=lambda x,y,u,v:(x-.066*u*v,y+.008*(1-u*u)))
    for u in rng(-.975,.975,44):
        g.up(u,'Nickel',.0047,.004,-.792,.731)
    for y in (-.783,.759):
        g.across(y,'Polish',.0058,.002)
    for s in (-1,1):
        _bezel(n,s*hw*.743,n.mid+.016,.089,'Paint',.022,-.002,.024)
        _marker(n.on_pan(s*.706,.335),.156,.041,'AmberGlass')
        _pan_slot(n,s*.335,.553,.304)


def _signet(n):
    g = _Opening(n,0,hw*.758,r=.012,lip=.011,
                 warp=lambda x,y,u,v:(x,y-.009*abs(u)))
    g.mesh(10,16,'Nickel','Iron')
    # The outer bars terminate against two narrow painted fields.
    for s in (-1,1):
        for v in (-.50,-.32,-.14,.04,.22,.40,.58,.76):
            g.across(v,'Polish',.005,.002,*((.432,.924) if s>0 else (-.924,-.432)))
        for v in (-.775,.861):
            g.across(v,'Paint',.016,-.004,*((.436,.926) if s>0 else (-.926,-.436)))
    for s in (-1,1):
        _bezel(n,s*hw*.801,n.mid-.002,.09,'Paint',.013,-.001,.011)
        pipe('Chrome',[g.p(s*(.412+.052*v),v,-.005) for v in rng(-1,1,10)],.015)
        _marker(n.on_pan(s*.706,.346),.137,.045)
    p = g.p(0,0,-.019)
    _stud(p,.027)
    cyl('Polish',p,Z,.059,.028,28,.005)
    cyl('Black',p-Z*.013,Z,.052,.013,28,.005)
    for s in (-1,1):
        line('Chrome',p-Y*.034-Z*.022,p+V((s*.024,.031,-.022)),.006)
    _crest(p-Z*.025,.49)


def _barracuda(n):
    for s in (-1,1):
        # A slim painted bridge separates the two rounded grille castings.
        def bevel(x,y,u,v):
            return x+s*.034*((1-s*u)*.5)**3*v*v,y
        g = _Opening(n,s*hw*.449,hw*.399,r=.065,warp=bevel,lip=.010)
        g.mesh(10,31,'Black','Black')
        for k in (-.858,.858):
            g.across(k,'Nickel',.0046,.002)
        _bezel(n,s*hw*.736,n.mid,.087,'Iron',.012,.001,.006)
        _marker(n.face(s*hw*.480,n.mid,-.004),.125,.049,'Nickel',.011)
        _pan_slot(n,s*.431,.577,.496)


def _amc(n):
    if model=='amx':
        g = _Opening(n,0,hw*.624,r=.027,lip=.012,
                     warp=lambda x,y,u,v:(x+.012*u*v,y-.004*(1-u*u)))
        g.mesh(12,36,'Black','Black')
        for u in (-.68,-.34,0,.34,.68):
            g.up(u,'Satin',.0038,.003)
        _script(g.p(-.623,-.048,-.013),'AMX',.032)
        _crest(g.p(.674,.107,-.012),.79,'Blue')
    else:
        # The 1969 SST has two recessed grilles separated by a cast web.
        for s in (-1,1):
            half = _Opening(n,s*hw*.324,hw*.304,n.mid,.224,.035,
                            lambda x,y,u,v:(x+.007*u*v,y-.017*(1-s*u)*.5),
                            lip=.012,rim='Iron')
            half.mesh(13,20,'Black','Black')
        web = [n.face(0,n.mid+dy,-.01) for dy in rng(-.132,.101,7)]
        grid('Chrome',[[p-X*.019,p-Z*.007,p+X*.019] for p in web],-Z)
    for s in (-1,1):
        x = hw*.765*s
        _Opening(n,x,.111,n.mid,.221,.051,depth=.001,lip=.009,well='Iron')
        _lamp(n.face(x,n.mid,.003),.09)
        p = n.on_beam(x,-.004)+Z*.007
        axis = V((.119*s,-.134,-1)).normalized()
        lathe('Chrome',p,axis,[(-.04,.058),(.004,.062),(.012,.059),
                               (.014,.055),(.01,.049)],28)
        cyl('Seal',p+axis*.011,axis,.052,.005,30)
        mat = 'Lens' if model=='amx' else 'AmberGlass'
        lathe(mat,p,axis,[(.012,.048),(.015,.046),(.017,.031),(.019,.011)],32)
        for radius in (.011,.023,.033,.041):
            torus(mat,p+axis*(.019-.004*radius/.044),axis,radius,.0012,26,5)
    _air_slot(n,0,.561,.078)


def _pony_badge(p):
    # A narrow, deep, open corral. Only the bars and two dark attachment
    # posts support the ornament, so the mesh shows behind the horse.
    def profile(w,h,z):
        return [p+V((x*(1+.041*y/.047),y+.003*(x/.131)**2,z))
                for x,y in rect(w,h,.019,7)]
    grid('Chrome',[profile(.263,.096,.026),profile(.264,.096,.003),
                   profile(.262,.094,-.001),profile(.257,.089,-.003),
                   profile(.252,.084,-.001),profile(.252,.084,.027)],-Z,loop=True)
    for s in (-1,1):
        _stud(p+X*s*.129+Z*.012,.0048,.061)
        _stud(p+X*s*.023,.004,.072)

    _galloping_horse(p)


def _galloping_horse(p,sign=-1,scale=1,rotation=None):
    """Cast horse used in the grille, on the fuel cap and on the wheel."""
    orient=rotation if rotation is not None else Matrix.Identity(3)
    def relief(coords,d=.002):
        return [p+orient@V((-sign*x*.001,y*.001,sign*d))*scale for x,y in coords]
    body = relief([(87,-6),(89,-3),(84,5),(73,20),(69,31),(67,21),(64,26),
                   (61,20),(46,22),(53,17),(36,19),(42,15),(21,16),(27,13),
                   (11,12),(-10,16),(-23,19),(-39,16),(-49,10),(-54,7),(-51,-1),
                   (-35,-12),(-26,-11),(-13,-8),(1,-15),(16,-15),(24,-11),
                   (34,-9),(45,-3),(50,5),(62,10),(66,6),(75,4),(82,-5)])
    plate('Polish',body,sign*Z)
    pipe('Chrome',body,.0019*scale,5,True)
    for x,y,w,h in [(9,0,23,14),(33,3,16,14),(-29,3,18,13)]:
        ball('Chrome',relief([(x,y)])[0],V((w*.001,h*.001,.003))*scale,12,6,rotation)
    for path,radii in [
            ([(-41,6),(-55,6),(-62,15),(-69,16),(-80,13),(-93,14),(-99,19)],[5,3,6,6,5,3,1]),
            ([(44,11),(32,1),(26,-13),(18,-23),(4,-33),(-4,-35)],[5,11,7,4,2,3]),
            ([(43,4),(39,-6),(47,-20),(29,-22),(24,-25)],[8,5,3,2,3]),
            ([(-31,5),(-31,-9),(-23,-16),(-13,-26),(-2,-33),(5,-38)],[10,9,6,4,2,3]),
            ([(-38,1),(-24,-7),(-17,-16),(-9,-19),(3,-20),(10,-26)],[7,6,4,3,2,3])]:
        pipe('Polish',relief(path,.005),[r*.001*scale for r in radii],7)
    ball('Iron',relief([(73,11)],.0032)[0],.0019*scale,8,4)


def _charger_badge(g):
    # Fine script on the right half of the grille. No optional engine badge.
    letters = [
        [(15,10),(18,15),(12,16),(3,9),(1,3),(4,1),(16,3)],
        [(15,1),(25,16),(26,12),(19,6),(17,1),(26,8),(25,2),(29,2)],
        [(40,8),(35,10),(29,5),(30,1),(36,3),(40,9),(37,1),(44,4)],
        [(43,1),(47,9),(45,11),(44,8),(52,8),(50,4),(55,3)],
        [(67,8),(63,10),(56,5),(57,1),(61,2),(68,9),(61,-6),(56,-8),(55,-4),(70,4)],
        [(70,4),(77,7),(77,10),(71,8),(69,2),(73,1),(82,4)],
        [(81,1),(86,10),(83,11),(82,7),(90,8),(89,4),(95,4)]]
    for stroke in letters:
        points = [g.p(-.293-x*.0023,-.026+y*.018,-.007) for x,y in stroke]
        _stud(points[2],.0013)
        hose('Polish',points,.0018,5,3)


def _bonnet_letters(word,spacing=.122,h=.025,x0=0,mat='Polish'):
    """Follow the hood radius, keeping each letter on the opening panel."""
    with group('Hood'):
        for j,letter in enumerate(word):
            offset = (j-(len(word)-1)*.5)*spacing
            for path in _LETTER_PATHS[letter]:
                points = []
                for i in range(0,len(path),2):
                    x = x0-offset-(int(path[i])-4)*h*.116
                    v = .739+(4.5-int(path[i+1]))*h*.864
                    points.append(hood_roll(x/(hoodwidth(hf)-.004),v)-Z*.0025)
                pipe(mat,points,.0023,6)


def _stacked(n):
    pontiac = model in ('gto','tempest','catalina')
    angle = {'comet':.025,'fairlane':.053,'tempest':.008,'gto':.004,'catalina':.013}[model]
    spacing = .162
    middle = (n.shelf+n.h-.022)/2
    if model in ('gto','catalina'):
        middle -= .019 if model=='gto' else .013
    track = hw*{'gto':.8,'catalina':.793,'comet':.791}.get(model,.779)
    for s in (-1,1):
        # The upper beam sits farther out on the flared Ford and Mercury
        # castings. The lower beam leans back into the fender below it.
        def mask(x,y,u,v):
            return x+s*angle*v+u*.009*abs(v),y
        _Opening(n,s*track,.088,middle,.337,r=.072,warp=mask,
                 depth=-.009,lip=.009,metal='Chrome',well='Nickel')
        for j in (-1,1):
            x = s*(track+angle*j*.509)
            p = n.face(x,middle+j*spacing/2,-.011)
            _lamp(p)
            torus('Polish',p+Z*.001,Z,.084,.0044,30,6)
        if not pontiac:
            n.marker(s*.731*hw,-.009,.096,.045)
    if not pontiac:
        fairlane = model=='fairlane'
        g = _Opening(n,0,track-.087,r=.017,lip=.011,
                     warp=lambda x,y,u,v:(x+.023*u*v,y+.009*abs(u)))
        if fairlane:
            g.mesh(12,24,'Black','Iron')
            for v in (-.77,-.58,-.39,-.20,.29,.47,.65,.83):
                g.across(v,'Nickel',.005,.005)
            for u in (-.511,0,.511):
                g.up(u,'Chrome',.011,-.001)
            g.across(.045,'Polish',.015,-.009)
            _script(g.p(0,.053,-.026),'GT',.041,'Red','Polish')
            _bonnet_letters('FORD')
        else:
            g.mesh(15,29,'Black','Black')
            for v in rng(-.817,.826,4):
                g.across(v,'Nickel',.006,-.001)
            p = g.p(0,0,-.005)
            box("Polish",p,(.044,.118,.014),.005)
            _crest(p-Z*.012,.737,'Blue')
        return

    # A painted prow divides Pontiac's two separate castings.
    inboard = .043 if model=='gto' else .038
    outboard = track-.118
    for s in (-1,1):
        def spear(x,y,u,v):
            k = (s*u+1)/2
            taper = .004 if model=='gto' else .021
            return (x+s*taper*v*(1-k),y+k*(.014 if model!='gto' else .034))
        g = _Opening(n,s*(inboard+outboard)/2,(outboard-inboard)/2,
                     r=.034 if model=='gto' else .024,warp=spear,lip=.008,
                     metal='Nickel' if model=='gto' else 'Chrome')
        if model=='gto':
            g.mesh(16,36,'Black','Black')
            _marker(g.p(s*.639,0,-.003),.114,.057,'Iron',.014)
            _air_slot(n,s*.381,.397,.061)
            if s<0:
                _script(g.p(.138,.131,-.011),'GTO',.037)
        elif model=='tempest':
            g.mesh(11,18,'Black','Iron')
            for v in (-.31,.391):
                g.across(v,'Polish',.0066,-.003)
            g.up(-s*.651,'Nickel',.005)
            _air_slot(n,s*.327,.242,.055)
        else:
            g.mesh(11,31,'Black','Black')
            for v in (-.50,0,.50):g.across(v,'Iron',.0045,.002)
            if s<0:_script(g.p(-.36,.04,-.008),'PONTIAC',.019)
    if model!='gto':
        _crest(n.face(0,n.mid+.063,-.002),.891)
    if model=='catalina':
        _air_slot(n,0,.996,.061)


def _twins(n,center,y,gap=.169,d=.001,mat=None,w=.172,h=.19,r=.084):
    for s in (-1,1):
        if mat:
            _Opening(n,s*center,w,y,h,r,depth=d-.002,lip=.009,well=mat)
        for j in (-1,1):
            x = s*(center+gap*.5*j)
            _lamp(n.face(x,y,d))
            torus('Polish',n.face(x,y,d+.003),Z,.082,.0039,30,5)


def _impala(n):
    def rim_line(x,y,u,v):
        flare = smooth((abs(u)-.50)/.14)
        return x,y+.024*flare*(.5+.5*v)
    g = _Opening(n,0,hw*.874,r=.102,warp=rim_line,lip=.019)
    g.mesh(7,10,'Polish','Nickel',.606)
    for i in (-1,1):
        for v in rng(-.681,.612,4):
            g.across(v,'Nickel',.004,.01,*((.584,.999) if i>0 else (-.999,-.584)))
        n.marker(i*hw*.703,-.015,.128,.046)
    _twins(n,hw*.684,n.mid+.012,.175,-.002,'Nickel',.178,.185,.084)
    # A fluted alloy panel bridges the two outer bumper sections.
    for k in (-.041,-.019,.003,.025):
        pipe('Alloy',[n.on_beam(x,k)-Z*.009 for x in rng(-.459,.459,25)],.0058,6)
    for s in (-1,1):
        p = n.on_beam(s*.462,-.012)
        box('Chrome',p,(.019,.141,.034),.009)
    _bowtie(g.p(0,1.142,-.012),.932)


def _biscayne(n):
    # A broad trapezoid between separate four-lobed lamp surrounds.
    g = _Opening(n,0,hw*.497,r=.024,lip=.014,
                 warp=lambda x,y,u,v:(x+.027*u*v,y+.009*abs(u)))
    g.mesh(0,12,'Nickel','Polish')
    for v in (-.73,-.345,.061,.459,.815):
        g.across(v,'Polish',.009,.002)
    g.across(.943,'Chrome',.011,-.003)
    for s in (-1,1):
        def surround(x,y,u,v):
            return x-.019*u*v,y+.018*cos(pi*u)*v
        _Opening(n,s*hw*.695,.171,n.mid+.001,.207,.062,surround,-.003,.011,
                 well='Nickel')
        for j in (-1,1):
            x = s*(hw*.695+j*.085)
            _lamp(n.face(x,n.mid+.009,-.011))
            torus('Polish',n.face(x,n.mid+.009,-.006),Z,.084,.0058,32,6)
        _marker(n.face(s*hw*.698,n.lo-.01,.007),.193,.033,'Nickel')
    with group('Hood'):
        p = hood_roll(0,.732)
        _bowtie(p-Z*.007,.823)
        pipe('Chrome',[hood_roll(u,.713)-Z*.004 for u in rng(-.216,.216,20)],.005)


def _malibu(n):
    if model=='elcamino':
        g = _Opening(n,0,hw*.874,r=.116,lip=.018)
        g.mesh(8,10,'Polish','Polish',.644)
        _twins(n,hw*.693,n.mid,.176,-.002,'Nickel',.176,.190,.085)
        _bonnet_letters('CHEVROLET',.078,.021)
    else:
        def raised_lamps(x,y,u,v):
            rise = smooth((abs(u)-.513)/.108)
            return x,y+.019*v*rise+.004*(1-u*u)
        g = _Opening(n,0,hw*.858,r=.033,lip=.013,warp=raised_lamps)
        g.mesh(7,7,'Iron','Iron',.604)
        for v in (-.741,.74):
            g.across(v,'Polish',.008,.002,-.609,.609)
        _twins(n,hw*.684,n.mid,.169,-.004)
        _script(g.p(0,.139,-.008),'SS',.047,'Polish')
        _script(g.p(0,-.33,-.009),'396',.018,'Chrome')
        for s in (-1,1):
            _air_slot(n,s*.358,.299,.051)
    for s in (-1,1):
        n.marker(s*hw*.718,-.02,.148,.047)


def _galaxie(n):
    def lower_lip(x,y,u,v):
        return x,y+.021*(1-smooth((abs(u)-.436)/.115))*(1-v)*.5
    g = _Opening(n,0,hw*.858,r=.052,lip=.014,warp=lower_lip)
    g.mesh(7,23,'Nickel','Polish',.633)
    for s in (-1,1):
        for v in rng(-.729,.729,4):
            g.across(v,'Polish',.0037,.01,*((.59,.979) if s>0 else (-.979,-.59)))
        n.marker(s*hw*.724,-.022,.113,.051,'Lens')
        arm = [g.p(0,-.013,-.01),g.p(s*.076,.139,-.013),g.p(s*.128,.179,-.013)]
        _stud(arm[1],.005)
        hose('Polish',arm,.008)
    _twins(n,hw*.696,n.mid+.002,.177,-.003,'Nickel',.180,.201,.082)
    _bonnet_letters('FORD',.178,.024)


def _oldsmobile(n):
    if model=='442':
        def rise(x,y,u,v):
            shoulder = smooth((abs(u)-.51)/.127)
            return x,y+shoulder*(.019*v+.009)
        g = _Opening(n,0,hw*.862,r=.04,lip=.014,warp=rise)
        g.mesh(6,13,'Black','Black',.583)
        g.across(-.027,'Polish',.0067,.002)
        g.up(0,'Polish',.007,-.003)
        _script(g.p(-.348,.063,-.017),'442',.034,'Red','Polish')
        _crest(g.p(0,.461,-.011),.77,'Red')
        _twins(n,hw*.673,n.mid+.009,.182,-.007,'Black',.177,.197,.032)
        for s in (-1,1):
            _air_slot(n,s*.492,.484)
            n.marker(s*.653,-.017,.139,.042,'Lens',True)
            # Continue the ribbed trim in front of the wheel opening.
            a,b = F+.279,arch_limits(Zf)[0]-.012
            def height(z):
                return lerp(.515,.507,(z-a)/(b-a))
            split_line(s,a,b,height,.066,inlay='Nickel')
            for d in (-.012,0,.012):
                split_line(s,a+.005,b-.005,lambda z:height(z)+d,.006,'Shadow',.010)
            tip = n._section(s*(n.corner-n.radius),pi*.5,.179)[12]
            screw('Chrome',tip,s*X,.009,.004)
    else:
        g = _Opening(n,0,hw*.866,r=.046,lip=.011,
                     warp=lambda x,y,u,v:(x+.012*u*v,y+.008*abs(u)))
        g.mesh(12,29,'Black','Black',.612)
        for v in (-.527,-.061,.513):
            g.across(v,'Chrome',.007,.003)
        _twins(n,hw*.688,n.mid,.168,-.002)
        _crest(g.p(0,.059,-.011),1.19)
        _bonnet_letters('OLDSMOBILE',.083,.02)
        for s in (-1,1):
            n.marker(s*.561,-.003,.14,.048,'Lens')


def _skylark(n):
    g = _Opening(n,0,hw*.514,r=.025,lip=.021,
                 warp=lambda x,y,u,v:(x+.013*u*v,y+.047*abs(u)))
    g.mesh(12,19,'Black','Black')
    _script(g.p(-.737,.334,-.011),'GS',.034,'Red')
    _bonnet_letters('BUICK',.087,.023)
    _twins(n,hw*.714,n.mid+.027,.174,-.002,'Iron',.179,.193,.019)
    for s in (-1,1):
        _air_slot(n,s*.322,.237,.046)
        n.marker(s*.711,-.014,.144,.041,'Lens')


def _grand_prix(n):
    # The Pontiac's projecting grille and center blade form a sharp V over
    # the main bumper. The header carries the crest on the moving hood.
    g = _Opening(n,0,.178,.545,.375,.022,depth=-.016,lip=.032,metal='Polish',
                 warp=lambda x,y,u,v:(x*(1+.047*v),y+.009*abs(u)))
    g.mesh(25,15,'Black','Black')
    rows = []
    for y in rng(.321,.779,15):
        rows.append([n.face(x,y,d) for x,d in
                     ((-.018,.003),(-.017,-.013),(-.007,-.022),(0,-.025),
                      (.007,-.022),(.017,-.013),(.018,.003))])
    grid('Polish',rows,-Z)
    for s in (-1,1):
        for j in (-1,1):
            xx = s*(.517+j*.099)
            _Opening(n,xx,.094,n.mid,.200,.042,depth=-.002,lip=.009,well='Alloy')
            _lamp(n.face(xx,n.mid,-.008))
        _corner_lamp(n,s)
    with group('Hood'):
        _crest(hood_roll(0,.766)-Z*.008,.685)


def _firebird(n):
    # The bright loop is the bumper. Its two halves meet at a chrome beak.
    for s in (-1,1):
        def beak(x,y,u,v):
            return x+.012*s*v,y+.009*(s*u+1)*.5
        g = _Opening(n,s*hw*.444,hw*.400,r=.058,lip=.035,warp=beak)
        g.mesh(11,23,'Black','Black')
        g.across(0,'Nickel',.005,.002)
        _pan_slot(n,s*.397,.58,.489)
        # Wraparound lamps transition from the front apron to the fender.
        def strip(v):
            # The lower edge runs parallel to the upper one, even where
            # the valance tucks beneath the lamp.
            def level(u):
                h = n.apron(s,v).y
                lo = n.apron(s*u,0).y
                return n.apron(s*u,(h-lo)/(n.base-lo))-Z*.009
            front = [level(u) for u in rng(.842,1,5)]
            corner = [n._valance_end(s,v,t)+V((s*.008*sin(pi*t/2),0,-.009*cos(pi*t/2))) for t in rng(0,1,8)[1:]]
            side = [sidepos(s,hf+t,corner[-1].y,.008) for t in rng(.001,.126,6)]
            return front+corner+side
        grid('Lens',[strip(v) for v in rng(.086,.889,8)],X*s-Z)
        pipe('Chrome',strip(.086)+strip(.889)[::-1],.0032,6,True)
        for v in rng(.214,.759,4):
            pipe('Lens',strip(v),.0013,5)
    _twins(n,hw*.647,n.mid+.011,.162,-.002)
    grid('Chrome',[[n.face(x*(1+.20*v),n.mid+v*.122,-.014+.019*x*x/.0049)
                    for x in rng(-.078,.078,14)] for v in rng(-1,1,9)],-Z)
    _crest(n.face(0,n.mid+.053,-.022),.948)


def _starliner(n):
    for s in (-1,1):
        # Low air intakes flare outward at the base of the pointed hood.
        def sweep(x,y,u,v):
            return x-.036*u*v,y+.012*(1-u*u)-.012*s*u
        g = _Opening(n,s*hw*.448,hw*.335,n.mid+.002,.103,.038,sweep,lip=.013)
        g.across(-.126,'Chrome',.009,.003)
        _marker(g.p(s*.731,.008,-.004),.115,.029,'Nickel')
        x = s*hw*.783
        _bezel(n,x,n.mid+.184,.09,'Paint',.024,-.005,.021)
        z = n.face(x,n.mid+.184,-.003).z
        torus('Polish',V((x,n.mid+.184,z)),Z,.109,.008,36,6)
    with group('Hood'):
        p = hood_roll(0,.868)
        _crest(p-Z*.014,1.047,'Gold')
        for s in (-1,1):
            pipe('Chrome',[hood_roll(s*u,.876-.098*u)-Z*.006 for u in rng(.021,.32,14)],.005)


def _lesabre(n):
    g = _Opening(n,0,hw*.637,r=.022,lip=.008,
                 warp=lambda x,y,u,v:(x*(.976+.033*v),y+.014*u*u))
    # The intersections of the grille bars carry small raised square jewels.
    for v in rng(-.783,.76,4):
        g.across(v,'Nickel',.0038,.008)
        for u in rng(-.945,.945,18):
            p = g.p(u,v,.004)
            box('Polish',p,(.028,.019,.019),.004)
    for u in rng(-.945,.945,18):
        g.up(u,'Iron',.003,.013)
    for s in (-1,1):
        xmid = hw*.746*s
        ymid = n.mid+.071
        def rake(x,y,u,v):
            return x,y+.083*s*u
        _Opening(n,xmid,.161,ymid,.178,.061,rake,depth=-.001,lip=.012,well='Nickel')
        for j in (-1,1):
            x = xmid+s*.078*j
            y = ymid+.041*j
            _lamp(n.face(x,y,-.009))
            torus('Chrome',n.face(x,y,-.007),Z,.082,.0057,32,6)
        # The metal eyebrow flows outward over both angled beams.
        xs = rng(.522,n.shoulder,10) + rng(n.shoulder,n.width,18)[1:]
        seam = [n._front(s*x,1) for x in xs]
        edge = [n.face(s*x,n.hi+.028+.135*smooth((x-.503)/.469),-.019) for x in xs]
        # The chrome curls over a full-width stamped return and rolls
        # back into the fender at the tip, following the hood shut line.
        rows = [[a.lerp(b,t)-Z*.005*sin(t*pi) for a,b in zip(seam,edge)]
                for t in rng(0,1,6)]
        grid('Paint',rows,Y-Z)
        grid('Paint',[edge,[p+V((0,-.028,.023)) for p in edge],
                      [p+V((0,-.046,.068)) for p in edge]],-Y-Z)
        plate('Paint',[r[-1] for r in rows]+[edge[-1]+V((0,-.028,.023)),
                       edge[-1]+V((0,-.046,.068))],X*s)
        pipe('Chrome',edge,.011,9)
        n.marker(s*.657,.003,.354,.042,'Lens',True)
    p = g.p(0,-.112,-.011)
    torus('Chrome',p,Z,.062,.006,34)
    for s in (-1,1):
        line('Polish',p-Y*.056-Z*.004,p+V((s*.049,.038,-.004)),.009)
    with group('Hood'):
        p = hood_roll(0,.702)
        _crest(p-Z*.013,.886,'Blue')
        pipe('Polish',[hood_roll(u,.73)-Z*.005 for u in rng(-.318,.318,24)],.0064)


def _road_runner(n):
    # Two rows of seven individual raised cells between the headlamp doors.
    g = _Opening(n,0,hw*.856,n.mid,.188,.067,
                 lambda x,y,u,v:(x,y+.024*v*smooth((abs(u)-.548)/.096)),lip=.014)
    g.mesh(9,31,'Black','Black',.57)
    pitch = hw*.142
    for i in range(-3,4):
        for j in (-1,1):
            cell = [n.face(i*pitch+x,n.mid+j*.038+y,.004)
                    for x,y in rect(pitch-.013,.048,.008,4)]
            pipe('Polish',cell,.006,6,True)
            pipe('Nickel',[p+Z*.008 for p in cell],.006,5,True)
    g.across(-.011,'Nickel',.0036,.01,-.609,.609)
    _twins(n,hw*.677,n.mid,.169,-.004,'Iron',.172,.194,.078)
    _bonnet_letters('PLYMOUTH',.031,.017,-hw*.335,'Nickel')
    for s in (-1,1):
        _air_slot(n,s*.463,.505,.065)
        n.marker(s*.621,-.016,.143,.044,vent=True)
        _Opening(n,s*.276,.266,n.lo-.036,.027,.008,lip=.002,metal='Paint')


def _gtx(n):
    g = _Opening(n,0,hw*.878,n.mid,.212,.035,
                 lambda x,y,u,v:(x+.012*u*v,y+.021*abs(u)**5*(v+.74)),lip=.012)
    g.mesh(11,33,'Black','Black')
    for v in (-.733,-.686,.697,.749):
        g.across(v,'Nickel',.004,.007)
    g.across(.024,'Polish',.009,-.003,-.532,.532)
    _script(g.p(0,.036,-.012),'GTX',.029,'Red','Polish')
    for s in (-1,1):
        for i in (-1,1):
            x = s*(hw*.675+i*.095)
            y = n.mid+(.018 if i==1 else -.003)
            _bezel(n,x,y,.071,'Chrome',.013,-.006,.009)
        _air_slot(n,s*.608,.354,.071)
        n.marker(s*.643,-.015,.127,.046,'Lens',True)
    _bonnet_letters('PLYMOUTH',.108,.023)


def _coronet(n):
    g = _Opening(n,0,hw*.876,r=.029,lip=.011,
                 warp=lambda x,y,u,v:(x+.005*u*v,y-.013*(1-abs(u))))
    g.mesh(8,106,'Black','Iron')
    for v in (-.713,-.639,.601,.673):
        g.across(v,'Nickel',.0037,.004)
    g.up(0,'Iron',.0054,.002)
    _bonnet_letters('DODGE',.093,.024)
    _script(g.p(-.292,-.016,-.013),'R/T',.052,'Red','Black')
    _twins(n,hw*.682,n.mid-.005,.183,-.004)
    for s in (-1,1):
        _air_slot(n,s*.631,.173,.062)
        n.marker(s*.631,-.014,.094,.041,'Lens',True)


def _dodge_330(n):
    # Folded vertical blades project in front of the inner pair of lights.
    g = _Opening(n,0,hw*.656,n.mid,.271,.055,
                 lambda x,y,u,v:(x+.016*u*v,y+.006*abs(u)),lip=.011)
    g.mesh(6,14,'Black','Black')
    # Six individual cast openings, each with its own rolled edge and
    # a bank of narrow projecting blades. The inner lamps sit in front.
    for cell in range(6):
        middle = (cell-2.5)*.319
        frame = [g.p(middle+dx/g.a,dy/g.b,-.019)
                 for dx,dy in rect(.308*g.a,.248,.039,6)]
        pipe('Chrome',frame,.010,8,True)
        pipe('Polish',[p-Z*.006 for p in frame],.004,6,True)
        for u in rng(-.119,.119,6):
            x = g.a*(middle+u)
            _dodge_blade(n,x)
    for s in (-1,1):
        _bezel(n,s*hw*.526,n.mid-.048,.071,'Chrome',.018,-.056,.008)
        _bezel(n,s*hw*.770,n.mid+.048,.074,'Paint',.032,-.019,.034)
        torus('Polish',n.face(s*hw*.770,n.mid+.048,-.032),Z,.096,.008,36,6)
        _marker(n.on_pan(s*.629,.315),.162,.043,'Hazard',.021)
    _crest(n.face(0,n.hi-.017,-.023),.691)


def _dodge_blade(n,x):
    rows = []
    for dy,dz in ((-.125,.002),(-.108,-.006),(.017,-.034),(.065,-.029),(.121,.001)):
        rows.append([n.face(x+dx,n.mid+dy,dz+q) for dx,q in
                     ((-.011,.006),(-.006,0),(.004,0),(.011,.017),(.012,.052))])
    grid('Nickel',rows,-Z)
    pipe('Chrome',[r[1] for r in rows],.0046,6)


def _savoy(n):
    g = _Opening(n,0,hw*.877,n.mid,.204,.032,
                 lambda x,y,u,v:(x+.012*u*v,y+.007*u*u),lip=.015)
    g.mesh(15,26,'Nickel','Black')
    for u in rng(-.563,.563,7):
        spine = [g.p(u,v,-.013*(1-v*v)) for v in rng(-1,1,9)]
        pipe('Chrome',spine,.0085,6)
        pipe('Polish',[p+X*.006+Z*.005 for p in spine],.004,5)
    _twins(n,hw*.688,n.mid,.177,-.003)
    for s in (-1,1):
        n.marker(s*.659,-.011,.161,.045)
        _Opening(n,s*.264,.258,n.lo-.023,.021,.008,lip=.004)
    _bonnet_letters('PLYMOUTH',.098,.021)


def _torino(n):
    # The inboard lamps leave a short, narrow parking lens at each end.
    g = _Opening(n,0,hw*.837,r=.018,lip=.009,
                 warp=lambda x,y,u,v:(x,y-.005*(1-u*u)))
    g.mesh(14,36,'Black','Black')
    for v in (-.183,.143):
        g.across(v,'Polish',.0052,.002)
    _twins(n,hw*.636,n.mid,.181,-.009)
    badge = g.p(0,-.016,-.012)
    box('Nickel',badge+Z*.005,(.196,.073,.019),.008)
    box('Black',badge-Z*.003,(.180,.058,.012),.005)
    _script(badge-Z*.011,'GT',.041,'Red')
    for s in (-1,1):
        _corner_lamp(n,s)
    _air_slot(n,0,hw*1.255,.065)
    _bonnet_letters('FORD',.177,.024)


def _cyclone(n):
    # The side housings continue the central horizontal blades, stepped
    # down at the outer ends. Separate ribs bound the central grille.
    def sweep(x,y,u,v):
        return x+.011*u*v,y-.017*(1-abs(u))+.014*abs(u)**5
    g = _Opening(n,0,hw*.884,n.mid,.221,.023,sweep,lip=.013)
    g.mesh(15,35,'Black','Black')
    for v in (-.244,.208):
        g.across(v,'Nickel',.0042,.003)
    for s in (-1,1):
        g.up(s*.405,'Chrome',.008,.002)
        g.up(s*.431,'Nickel',.004,.008)
        _air_slot(n,s*.449,.521,.048)
        n.marker(s*.303,-.015,.092,.029,'Nickel',True)
    _twins(n,hw*.696,n.mid+.003,.182,-.006)
    p = g.p(0,.015,-.009)
    box('Black',p,(.194,.074,.022),.006)
    rim('Chrome',p-Z*.012,-Z,.194,.074,.005,.0043)
    _script(p-Z*.013,'MERCURY',.019)


def sixties_nose(z0,h):
    with group('Nose'):
        n = _Mustang(z0,h) if model=='mustang' else _Front(z0,h)
        n.skin()
        n.bumper()
        _side_markers(n)
        if model=='mustang':
            return
        if model in ('falcon','ranchero'):
            _small_ford(n)
        elif model=='camaro':
            _camaro(n)
        elif front in ('hide','clams'):
            _concealed(n)
        elif model=='nova':
            _nova(n)
        elif model=='dart':
            _dart(n)
        elif model=='rambler':
            _rambler(n)
        elif model=='signet':
            _signet(n)
        elif model=='barracuda':
            _barracuda(n)
        elif model in ('amx','javelin'):
            _amc(n)
        elif front=='stack':
            _stacked(n)
        elif model=='impala':
            _impala(n)
        elif model=='biscayne':
            _biscayne(n)
        elif model in ('elcamino','chevelle'):
            _malibu(n)
        elif model=='galaxie':
            _galaxie(n)
        elif model in ('f85','442'):
            _oldsmobile(n)
        elif model=='gs':
            _skylark(n)
        elif model=='gp':
            _grand_prix(n)
        elif model=='firebird':
            _firebird(n)
        elif model=='starliner':
            _starliner(n)
        elif model=='buick':
            _lesabre(n)
        elif model=='runner':
            _road_runner(n)
        elif model=='gtx':
            _gtx(n)
        elif model=='coronet':
            _coronet(n)
        elif model=='d330':
            _dodge_330(n)
        elif model=='savoy':
            _savoy(n)
        elif model=='torino':
            _torino(n)
        elif model=='cyclone':
            _cyclone(n)
        else:
            raise ValueError('Missing front for '+model)
