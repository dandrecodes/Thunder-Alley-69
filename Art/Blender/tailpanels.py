"""Deck ends, tailgates, bumpers and rear lighting for the production fleet.

automobiles.py executes this module in the same namespace as the body loft.
The stampings below use the same axle, shoulder and trunk datums as that loft.
Positive Z faces the following driver. Coordinates outside the table are metres.
"""


# Inert red trim must not take the brake shader used by the working lenses.
PALETTE['Reflector'] = ('690f13',.38,.19)

# Height at the end of the rear wheel opening, lift at the tail, forward
# sweep of the apron, reach of the chrome return from the rear of the car,
# rake of its lower edge, and rise of the bumper tip. Dimensions are in mm.
# The side profile and the rolled end panel share the first three values.
_QUARTERS = {
    #                wheel  tail   tuck   end   rake  rise
    'falcon':         (399,  100,    38,  128,    42,   10),
    'mustang':        (319,    0,   143,  110,    16,   41),
    'charger':        (337,   37,   114,   98,    57,   26),
    'impala':         (343,   63,    83,  119,    61,   27),
    'nova':           (310,   43,    60,  122,    53,   20),
    'chevelle':       (338,   54,   102,  116,    97,   25),
    'gto':            (327,   65,   118,  132,   111,   37),
    'camaro':         (328,   58,   134,  193,     7,    7),
    'runner':         (350,   56,    65,  114,    57,   26),
    'dart':           (350,   61,    84,  110,    98,   29),
    'starliner':      (336,   31,   106,  148,    77,   19),
    'rambler':        (317,   16,    58,  241,    26,   13),
    'ranchero':       (333,   63,    91,  114,    71,   40),
    'elcamino':       (331,   52,    73,  138,    41,   36),
    'f85':            (320,   31,   100,  112,    87,   21),
    'comet':          (334,   63,   120,  154,   121,   33),
    'signet':         (292,   50,   126,  134,    28,   18),
    'tempest':        (328,   48,    97,  128,    64,   21),
    'biscayne':       (322,   71,    69,  122,    29,   19),
    'catalina':       (338,   72,   112,  115,   110,   35),
    'galaxie':        (322,   47,    25,  143,    13,   19),
    'd330':           (317,   57,    54,  243,    56,   14),
    'savoy':          (315,   52,    71,  198,    44,   17),
    'riviera':        (321,   40,   113,  139,    85,   19),
    'avanti':         (308,  -28,   155,  324,     8,   17),
    'cougar':         (317,   31,   139,  163,    19,   91),
    'barracuda':      (308,   71,   135,  172,    12,   18),
    'firebird':       (327,   53,   128,  189,     8,   16),
    'amx':            (315,   27,    85,  121,    53,   18),
    'javelin':        (323,   54,   105,  124,    67,   19),
    '442':            (333,   56,   102,  103,    95,   33),
    'fairlane':       (326,   63,    84,  131,    62,   25),
    'gtx':            (311,   53,    74,  113,    56,   23),
    'coronet':        (302,   56,    78,  128,    66,   25),
    'torino':         (311,   49,    74,  118,    61,   22),
    'gs':             (357,   84,   203,   87,   208,   17),
    'gp':             (334,   58,   165,  137,   -19,   22),
    'cyclone':        (322,   45,   108,  124,    94,   24),
}


def tail_lift(z):
    """Return the rise of the lower quarter behind the rear wheel, in metres."""
    wheel,tail = _QUARTERS[model][:2]
    start = arch_limits(Zr)[1]
    end = Rr-.127
    u = smooth((z-Zr-.27)/(start-Zr-.27))
    v = clamp((z-start)/(end-start))
    y = lerp(.001*wheel,lower_edge(end)+.001*tail,v*(.77+.23*v))
    return u*(y-lower_edge(z))


def tail_tuck(z,y):
    """Sweep the apron forward below the lights, clear of the wheel opening."""
    if z<=Zr+.56:return 0.
    b,h = _REAR_STATIONS[model][:2]
    limit = Rr-.127
    roll = .001*(b+.405*h)
    if y>=roll:return 0.
    t = clamp((roll-y)/max(.086,roll-rocker(limit)))
    # Keep the tangent shallow under the lip. The tightest bend sits under
    # the chrome, where the apron starts to run in towards the chassis rail.
    return .001*_QUARTERS[model][2] * t*(.43+.57*t) * smooth((z-Zr-.56)/(limit-Zr-.56))


# Bumper center and height, lid drop, width of the lip as a fraction of half
# body width, lamp drop, plan-view sweep, center recess and plate location.
# Dimensions are in mm. The lid drop and lamp drop start at the quarter top.
# A zero lid drop denotes a separate tailgate. Both marks on the deck and the
# quarter-panel seams use this table, so a change cannot strand the trim.
_REAR_STATIONS = {
    #                 bumper    lid   width    lamp  curve  recess  plate
    'falcon':        (536, 196,  158,  .682,    168,   17,    11,  'blade'),
    'mustang':       (522, 107,  104,  .773,    188,   13,     7,  'below'),
    'charger':       (517, 140,   58,  .742,    181,   20,    34,  'blade'),
    'impala':        (487, 202,  131,  .750,    231,   20,     6,  'blade'),
    'nova':          (461, 170,  310,  .762,    166,   13,     7,  'blade'),
    'chevelle':      (469, 178,  249,  .616,    145,   25,     7,  'blade'),
    'gto':           (478, 185,   68,  .763,    185,   23,    26,  'blade'),
    'camaro':        (514,  71,   58,  .752,    147,   29,    19,  'below'),
    'runner':        (463, 164,  292,  .709,    152,   18,    12,  'blade'),
    'dart':          (465, 177,  300,  .738,    145,   20,     9,  'blade'),
    'starliner':     (476, 142,  320,  .692,    197,   54,     2,  'blade'),
    'rambler':       (460, 144,  319,  .589,    211,   25,     4,  'blade'),
    'ranchero':      (397, 137,    0,  .666,    202,   14,     6,  'blade'),
    'elcamino':      (395, 139,    0,  .774,    200,   14,     7,  'blade'),
    'f85':           (427, 148,    0,  .767,    160,   13,     8,  'blade'),
    'comet':         (475, 185,  159,  .724,    226,   25,    16,  'blade'),
    'signet':        (447, 120,  270,  .737,    141,   29,     6,  'below'),
    'tempest':       (418, 132,    0,  .769,    225,   15,     9,  'blade'),
    'biscayne':      (484, 177,  130,  .725,    226,   25,    13,  'blade'),
    'catalina':      (492, 202,  232,  .761,    156,   29,     6,  'blade'),
    'galaxie':       (462, 166,  150,  .643,    176,   30,    12,  'blade'),
    'd330':          (451, 143,  143,  .790,    256,   25,    20,  'above'),
    'savoy':         (443, 121,  111,  .768,    219,   21,    16,  'above'),
    'riviera':       (483, 240,  148,  .716,    348,   34,     6,  'blade'),
    'avanti':        (478,  66,  237,  .718,    161,   38,     4,  'below'),
    'cougar':        (502,  77,   65,  .727,    167,   27,    21,  'above'),
    'barracuda':     (492,  91,  242,  .736,    142,   24,    14,  'below'),
    'firebird':      (482,  96,   45,  .760,    117,   24,     8,  'below'),
    'amx':           (493, 161,   98,  .749,    154,   23,    14,  'blade'),
    'javelin':       (496, 191,  100,  .749,    156,   27,    14,  'blade'),
    '442':           (479, 176,  261,  .775,    145,   22,     6,  'blade'),
    'fairlane':      (473, 168,  308,  .710,    170,   22,    11,  'blade'),
    'gtx':           (474, 173,  273,  .708,    155,   18,     9,  'blade'),
    'coronet':       (476, 164,  284,  .688,    150,   22,    11,  'blade'),
    'torino':        (481, 178,   51,  .741,    166,   21,    15,  'blade'),
    'gs':            (533, 233,  204,  .730,    332,   28,     8,  'blade'),
    'gp':            (544, 244,  160,  .720,    299,   24,     6,  'blade'),
    'cyclone':       (487, 180,   71,  .739,    181,   24,    12,  'blade'),
}


class RearPressing:
    """Common contact surfaces shared by sheet metal, lenses and emblems."""

    def __init__(self):
        beam, height, drop, cut, lamp, sweep, inset, place = _REAR_STATIONS[model]
        self.z = Rr - .127                         # last station of flank()
        self.ridge = Rr - .144                    # last station of trunk()
        self.h = top(self.ridge)
        self.w = crown(self.ridge) - .003
        self.b = beam * .001
        self.bh = height * .001
        self.edge = self.b + self.bh/2
        # A wider lower lip would catch the upper corners as the lid rises.
        self.cut = min(hw*cut,self.w-.002) if drop else hw*cut
        self.lamp = self.h - lamp * .001
        self.sweep = sweep * .001
        self.inset = inset * .001
        self.plate = place
        self.gate = drop == 0
        self.bottom = (self.h - .001*drop if drop else .504 if truck else self.edge + .024)
        self.turn = self.h - min(.072, .001*drop) if drop else self.h - .043
        self.radius = {'starliner': .111, 'avanti': .035, 'gp': .066,
                       'mustang': .025, 'charger': .052, 'torino': .033}.get(model, .055)
        # The rear face of the gate clears its hinge and the top of the blade.
        # The cut line, return flanges and raised trim all share this width.
        self.gap = .0053 if self.gate else .0047
        self.wing = outer(self.z, self.lamp)
        self.beam = min(hw-.016,max(self.wing+.018,outer(self.z,self.b)+.042))
        self.rake = {'camaro': .061, 'avanti': .168,
                     'starliner': -.039, 'dart': .04, 'barracuda': .066,
                     'chevelle': .06, 'runner': .062, 'gp': .093}.get(model, .018)

    def point(self, x, y, d=0):
        """Rear-facing point on the stamping. d raises trim above the metal."""
        u = abs(x)/hw
        if model=='mustang':
            # The tail panel is dished between the two cast corner pieces.
            # A second, tighter crease turns underneath just above the blade.
            t = (y-self.lamp)/.084
            edge = smooth((u-.744)/.145)
            dish = .5+.5*cos(min(1,abs(t))*pi)
            pocket = smooth((1.015-abs(t))/.201)*(1-edge)
            retreat = .044+.018*t + .008*u*u+.011*(u/.922)**7
            retreat += .009*pocket+self.inset*dish*(1-edge)
            # The apron rolls forward below the blade. Its inclined plane
            # also seats the clear reversing lamps and curved lower guards.
            apron = .082+.012*u*u+(.468-min(y,.494))*.711+.026*smooth((.389-y)/.034)
            retreat = lerp(retreat,apron,smooth((self.edge+.036-y)/.109))
            return V((x,y,Rr-retreat+d))
        recess = self.inset * exp(-((y-self.lamp)/.111)**2)
        below = smooth((self.edge-y)/max(.11, self.edge-.282))
        retreat = .051 + self.sweep*u*u + .014*(u/.93)**10
        if self.gate:
            retreat = .062 + self.sweep*u*u + .009*(u/.94)**12
            # Relieve the bottom return at the hinge axis. The tailgate can
            # drop flat without scraping the sill or the top of the bumper.
            retreat += .012*smooth((self.bottom+.093-y)/.087)
        if model == 'starliner':
            retreat += .023*u*u + .026*smooth((self.h-y)/.273)
        if model in ('camaro','avanti','firebird'):
            retreat += .009*u**6
        if model in ('charger','gto','barracuda','runner'):
            recess *= 1-.91*smooth((u-.728)/.21)
        retreat += recess + (self.h-y-.085)*self.rake*(1-below)
        retreat += (.043 if self.bh<.139 else .03)*below
        # The turn under the bumper follows the lower pressing. Carry the
        # mounting pad across the plate and keep both gate hinges straight.
        if y<self.edge and y<self.bottom:
            pad = smooth((abs(x)-.175)/(self.cut-.175))
            support = .608 if model=='gs' else .264 if self.plate=='blade' else .147
            retreat += tail_tuck(self.z,y)*lerp(support,.85,pad)
            if model=='avanti':
                apron = .083+.014*u*u+(.451-y)*.387
                retreat = lerp(retreat,apron,smooth((.497-y)/.077))
            if model=='cougar':
                apron = .134+.018*u*u+(.400-y)*.312
                retreat = lerp(retreat,apron,smooth((.514-y)/.073))
        return V((x, y, Rr - retreat + d))

    def lip(self, u, t):
        """Roll from horizontal deck into the rear face, without a box edge."""
        edge = self.w if not self.gate else self.cut
        x = edge*u
        y = self.h + (.024*(1-u*u)-.035*(1-u**8) if not self.gate else 0)
        a = t*pi/2
        # Ease in the width change around the return, well above the lamp shelf.
        x = lerp(x,self.cut*u,smooth(t))
        y = lerp(y, self.turn, 1-cos(a))
        q = self.point(x, y)
        q.z = lerp(self.ridge, q.z, sin(a))
        if model=='falcon':
            # Fold the upper edge to a shallow peak above the lettering.
            q.z += .009*smooth((t-.19)/.47)*(1-smooth((t-.66)/.30))
        return q

    def wing_face(self, s, y, t):
        """Short radiused return from the end panel to the last flank station."""
        start = self.cut + self.gap
        side = sidepos(s, self.z, y)
        x = lerp(start,abs(side.x), sin(pi*t/2))
        q = self.point(s*x, y)
        if model=='mustang':
            # Keep the stamped seat for each reversing lamp intact while
            # the return beyond the lamp folds forward to meet the quarter.
            q.z -= tail_tuck(self.z,y)*smooth(t/.881)*.408
        q.z = lerp(q.z, side.z, 1-cos(pi*t/2)**.71)
        # The outer tips of the fins and the lamp castings have a positive brow.
        if model in ('starliner','galaxie','falcon','ranchero','nova','442','fairlane','dart','catalina','f85'):
            q.z += .015*sin(pi*t)*smooth((y-self.b)/.145)
        return q

    def wing_cap(self, s, t, a):
        # Blend the four boundaries with a curved front-to-back parameter and
        # keep the corner tangents continuous at the quarter-panel shoulder.
        def start(u):
            p = corner(s,self.z,1-u)
            inner = self.lip(s,0)+X*s*self.gap
            return p + (inner-corner(s,self.z,1))*(1-u)**3
        def blend(u):
            head = start(u)
            low = self.wing_face(s,self.turn,u)
            p = head.lerp(low,1-cos(t*pi/2))
            p.z = lerp(head.z,low.z,sin(t*pi/2))
            return p
        inside = self.lip(s,t)+X*s*self.gap
        outside = sidepos(s,self.z,lerp(top(self.z),self.turn,1-cos(t*pi/2)))
        return blend(a)+(inside-blend(0))*(1-a)**3+(outside-blend(1))*a**4

    def letter(self,x,y,d):
        # Follow the face of the opening lid, including letters placed partway
        # around the roll, so the castings stay bonded when the lid is up.
        if y<=self.turn:return self.point(x,y,d)
        u = clamp(x/self.cut,-1,1)
        for i in range(3):
            h = self.lip(u,0).y
            t = acos(clamp((y-self.turn)/(h-self.turn)))*2/pi
            width = self.lip(1,t).x
            u = clamp(x/width,-1,1)
        return self.lip(u,t)+Z*d

    def floor(self,x):
        # The serviceable exhaust tips live in RunningGear. Leave them room at
        # either suspension height, even on cars that carry the standard single.
        pipe_x = hw*.48/.94
        pipe_top = .336*T/.7 + .0381
        clearance = .011 + pipe_top
        u = abs(x)/(self.cut+self.gap)
        base = lower_edge(self.z) + .021*(1-u**4)
        # The center follows the plate bracket. Farther out the hem rises
        # into the bottom of the fenders on both sides of the car.
        base += tail_lift(self.z)*(.397+.603*smooth((u-.243)/.757))
        if model=='falcon':
            base = rocker(self.z)+.006*(1-u*u)
        if model=='mustang':
            base = rocker(self.z)+.012*(1-u*u)
        if model=='cougar':
            base = .337+.007*u*u
        if model=='avanti':
            base = .301+.012*u*u
        if model in ('gs','gp'):
            base = lerp(self.b-self.bh/2+.007,rocker(self.z),smooth((u-.62)/.38))
        if model in ('camaro','firebird','signet','barracuda'):
            plate = self.b-self.bh*.5-.135+(.063 if model=='firebird' else 0)
            base = lerp(base,min(base,plate),smooth((.368-abs(x))/.187))
        return lerp(base,max(base,clearance),smooth((.113-abs(abs(x)-pipe_x))/.053))

    def lid(self,trunk,xs,limit):
        # Fold the trailing edge of the opening lid. The first row is part of
        # the original deck loft. Continue down to the year-specific cut line.
        rows = [[trunk(u,limit) for u in xs]]
        rows += [[self.lip(u,t) for u in xs] for t in rng(0,1,10)[1:]]
        if self.bottom < self.turn-.001:
            rows += [[self.point(self.cut*u,y) for u in xs] for y in rng(self.turn,self.bottom,13)[1:]]
        grid('Paint',rows,Z+Y)
        inner = [[p+self.fold_depth(i) for p in row] for i,row in enumerate(rows)]
        grid('Paint',inner,-Z-Y)
        self.hem(rows,inner)
        self.inner_lid(trunk,limit)
        if model=='gs':
            # Narrow center channel wraps over the edge of the opening deck.
            for s in (-1,1):
                u = s*.142/self.cut
                points = [trunk(u,z)+Y*.003 for z in rng(Rear+.016,limit,24)]
                points += [self.lip(u,t)+Y*.003*(1-t)+Z*.003*t for t in rng(0,1,9)[1:]]
                points += [self.point(s*.142,y,.005) for y in rng(self.turn,self.bottom+.009,9)[1:]]
                pipe('Chrome',points,.0045,7)
        self.latch()

    def latch(self):
        # The bracket lies against the inside of the folded return. Position
        # the loop behind the fixed weather seal throughout the opening arc.
        p = self.point(0,self.bottom+.013,-.022)
        box('Paint',p,(.128,.026,.016),.005,radius=.009)
        box('Nickel',p-Z*.01,(.086,.022,.01),.003,radius=.006)
        for s in (-1,1):
            screw('Iron',p+X*s*.032-Z*.015,-Z,.0057,.005)
        # The bent wire has a 10 mm centerline radius at each corner.
        # A tighter kink lets the inside of the wire fold through itself.
        def bend(sign):
            return [p+X*sign*(.008+.010*cos(t))-Y*(.006+.005*sin(t))
                    -Z*(.029+.009*sin(t)) for t in rng(0,pi/2,7)]
        loop = [p-X*.018-Z*.012]+bend(-1)+bend(1)[::-1]+[p+X*.018-Z*.012]
        pipe('Iron',loop,.0043,8)
        if self.turn-self.bottom>.12:
            # Pressings on a tall inner panel tie the lower corners back to
            # the horizontal portion of the lid.
            for s in (-1,1):
                rows = []
                for t in rng(0,1,12):
                    x = s*self.cut*lerp(.81,.54,t)
                    y = lerp(self.turn-.011,self.bottom+.015,t)
                    f = smooth(min(t,1-t)*7)
                    rows.append([self.point(x+u,y,-.016-d*f) for u,d in (
                        (-.025,0),(-.014,.01),(-.009,.012),(.009,.012),(.014,.01),(.025,0))])
                grid('Paint',rows,-Z)

    @staticmethod
    def inner_lid(trunk,limit):
        # Shallow stamped reinforcement on the underside of the opening lid.
        # All strips use trunk() to share the deck crown and rear drop.
        span = limit-(Rear+.005)
        width = crown(limit)-.003
        def skin(x,t,d=0):
            z = limit-span+span*t
            return trunk(x,z)-Y*(.026+d)
        rows = [[skin(x,t) for x in rng(-.978,.978,18)] for t in rng(.032,.985,25)]
        grid('Paint',rows,-Y)
        for end in (0,-1):
            for edge in (rows[end],[r[end] for r in rows]):
                grid('Paint',[edge,[p+Y*.006 for p in edge]])
        def rib(u,t,v,j,w=.034,depth=.014):
            a,b = (v-u)*width,(j-t)*span
            length = hypot(a,b)
            axis = (-b*w/length/width,a*w/length/span)
            section = [(-1,-.158),(-.87,.06),(-.75,.22),(-.593,.81),(-.444,.972),
                       (.444,.972),(.593,.81),(.75,.22),(.87,.06),(1,-.158)]
            rows = []
            ramp = min(.04,.026/length)
            for i in [0,ramp*.55]+rng(ramp,1-ramp,max(5,ceil(length/.056)))+[1-ramp*.55,1]:
                height = smooth(min(i,1-i)/ramp)
                points = [skin(lerp(u,v,i)+h*axis[0],lerp(t,j,i)+h*axis[1],lerp(-.002,d*depth,height))
                          for h,d in section]
                rows.append(points)
            grid('Paint',rows,-Y)
        rail = .86
        low = max(.084,.051/span)
        high = min(.902,1-.049/span)
        rib(-rail,low,rail,low)
        rib(-rail,high,rail,high)
        for s in (-1,1):
            rib(rail*s,low,rail*s,high)
            if make in ('Ford','Mercury'):
                rib(.725*s,low,.725*s,high,.031,.012)
                rib(.729*s,.173,0,.793,.037,.016)
            elif make in ('Dodge','Plymouth'):
                rib(.837*s,.134,.239*s,high,.042,.016)
                rib(.845*s,.724,.203*s,low,.032,.011)
            else:
                rib(rail*s,.58,.271*s,high,.032,.011)
                rib(.772*s,low,.189*s,high,.044,.015)
            for t in (.202,.27):
                screw('Nickel',skin(rail*s,t,.013),-Y,.009,.009)
        rib(0,low,0,high,.045,.013)
        if span>.56:
            for s in (-1,1):
                p=skin(s*.069,.841,.01)
                cyl('Iron',p,-Y,.019,.026,16,.004)
                cyl('Shadow',p-Y*.014,-Y,.013,.003,16)

    def fold_depth(self,i):
        # An inward normal on the curved lip keeps the rolled edge clear of
        # the fixed return, including where the cut narrows around the lamps.
        if self.gate:return -Z*.02
        a = pi*.5*min(i/10,1)
        return -Z*.019*sin(a)-Y*.023*cos(a)

    def hem(self,rows,inner):
        for s in (-1,1):
            i = 0 if s<0 else -1
            grid('Paint',[[r[i],b[i]] for r,b in zip(rows,inner)],X*s)
        grid('Paint',[[p,q] for p,q in zip(rows[-1],inner[-1])],-Y)

    def gate_skin(self):
        cols = rng(-1,1,32)
        rows = [[self.lip(u,t) for u in cols] for t in rng(0,1,8)]
        rows += [[self.point(self.cut*u,y) for u in cols] for y in rng(self.turn,self.bottom,18)[1:]]
        grid('Paint',rows,Z+Y)
        inside = [[V((p.x,p.y,Rr-.148)) for p in row] for row in rows]
        grid('Paint',inside,-Z)
        self.hem(rows,inside)
        grid('Paint',[rows[0],inside[0]],Y)
        self.inner_gate()
        y = self.h-.075
        if truck:
            pipe('Polish',[p+Y*.004 for p in rows[0]],.007,7)
        else:
            pipe('Seal',[p+Y*.002 for p in rows[0]],.007,7)
        if model=='ranchero':
            # The Falcon-based Ranchero releases from inside the box.
            # A small round medallion sits on the upper crease outside.
            for dy in (-.047,.095):
                _rear_rule(self,-self.cut+.014,self.cut-.014,
                           self.lamp+dy,.005,'Paint',.008)
            _rear_name(self,'FORD',0,self.lamp+.012,.798,.029,.009)
            p = self.point(0,self.lamp+.095,.009)
            cyl('Nickel',p,Z,.038,.026,24,.004)
            torus('Chrome',p+Z*.012,Z,.031,.004,24,6)
            for s in (-1,1):
                line('Polish',p+Z*.014-Y*.02,p+Z*.014+V((s*.024,.019,0)),.003,6)
                box('Paint',self.point(s*(self.cut-.021),self.bottom+.036,.003),
                    (.028,.057,.022),.005)
            return
        _rear_panel(self,'Chrome',0,y,.142,.055,.015,.013)
        _rear_panel(self,'Shadow',0,y-.003,.103,.029,.009,.017)
        hose('Polish',[self.point(dx,y+.014,.016+.019*(1-(dx/.055)**2))
                       for dx in rng(-.055,.055,7)],.008,7,2)
        _rear_lock(self,0,y-.055)
        if model=='elcamino':
            _rear_rule(self,-self.cut+.022,self.cut-.022,self.h-.132,.005,'Paint',.007)
        if model in ('tempest','f85'):
            _rear_name(self,'PONTIAC' if model=='tempest' else 'OLDSMOBILE',0,
                       self.h-.225,.537 if model=='tempest' else .732,.03,.012)
            if model=='tempest':_rear_rule(self,-.272,.272,self.h-.251,.007,'Polish',.003)
            for s in (-1,1):
                box('Chrome',self.point(s*(self.cut-.042),self.bottom+.028,.002),(.062,.028,.021),.006)

    def inner_gate(self):
        # All four drop gates open through 90 degrees. Negative Z therefore
        # becomes the upper face of the load floor when the gate is down.
        mid = (self.h+self.bottom)*.5
        def inside(x,y,d=0):
            return V((x,y,Rr-.148-d))
        for s in (-1,1):
            x = s*(self.cut-.024)
            y = self.bottom+.069 if truck else .705
            p = inside(x,y)
            box('Nickel',p,(.038,.098,.009),.003,radius=.008)
            for j in (-1,1):
                screw('Chrome',p-Z*.004+Y*j*.036,-Z,.005,.004)
            box('Black',p-Z*.004,(.026,.036,.004),.001,radius=.006)
        if truck:
            ford = model=='ranchero'
            # The Ford gate has nine broad ribs and an inner latch. The
            # Chevrolet's narrow ribs follow the spacing in the load box.
            if not ford:
                for j in (-1,0,1):
                    p = inside(j*.45,mid)
                    box('Paint',p,(.447,self.h-self.bottom-.04,.004),.001,radius=.023)
                    for s in (-1,1):
                        for t in (-1,1):
                            screw('Nickel',p+X*s*.208+Y*t*.137-Z*.002,-Z,.004,.003)
            for i in (range(-4,5) if ford else range(-7,8)):
                x = i*(.122 if ford else .09)
                w = .055 if ford else .026
                y0 = self.bottom+.022
                y1 = self.h-(.092 if ford else .069 if i==0 else .025)
                rows = []
                for t in (0,.025,.06,.12,.88,.94,.975,1):
                    f = smooth(min(t,1-t)*12)
                    rows.append([inside(x+u*w,lerp(y0,y1,t),lerp(-.002,d,f)) for u,d in (
                        (-1,-.002),(-.93,.003),(-.82,.009),(-.7,.01),
                        (.7,.01),(.82,.009),(.93,.003),(1,-.002))])
                grid('Paint',rows,-Z)
            if ford:
                p = inside(0,self.h-.051)
                box('Paint',p,(.206,.087,.009),.004,radius=.04,steps=5)
                box('Shadow',p-Z*.004,(.103,.03,.006),.002,radius=.01)
                cyl('Nickel',p-Z*.009-X*.033,-Z,.015,.012,16,.002)
                line('Chrome',p-Z*.015-X*.034,p-Z*.015+X*.039,.007,8)
        else:
            # Removable inner trim and nine wear strips at the same spacing
            # as the Tempest and F-85 cargo decks in automobiles.py.
            p = inside(0,mid)
            height = self.h-self.bottom-.062
            box('Weave',p,(2*self.cut-.119,height,.011),.004,radius=.023)
            rim('Nickel',p-Z*.005,-Z,2*self.cut-.123,height-.005,.022,.003,4,6)
            for i in range(-4,5):
                p = inside(i*hw*.154,mid,.007)
                box('Bezel',p,(.013,height-.036,.005),.002,radius=.005)
                for s in (-1,1):
                    screw('Nickel',p+Y*s*(height*.5-.033)-Z*.002,-Z,.0032,.0025)

    def fixed_skin(self):
        a = self.cut+self.gap
        us = rng(0,1,16)
        # Use the same edge samples as flank() and the central apron.
        # A deep apron rises into the quarter, so first map the flank's
        # heights onto the inner edge. Interpolate back across the return.
        low = self.floor(a)
        side = rocker(self.z)
        def end_panel(s,y,t):
            rise = (side-low)*clamp((self.b-y)/(self.b-low))*smooth(t)
            return self.wing_face(s,y+rise,t)
        levels = [y-(side-low)*clamp((self.b-y)/(self.b-side))
                  for y in outline_y(self.z,side)]
        levels += rng(self.bottom-self.gap,low,22)
        levels += rng(self.turn,self.bottom,13)
        levels = sorted({round(y,8) for y in levels if y<self.turn-.00001},reverse=True)
        for s in (-1,1):
            # The last fender station shares cap[0]. A second bridge to the
            # nominal shoulder would cross the moving deck.
            cap = [[self.wing_cap(s,t,u) for u in us] for t in rng(0,1,10)]
            rows = cap+[[end_panel(s,y,t) for t in us] for y in levels]
            if model=='falcon':
                _falcon_pocket(self,s,rows,levels)
            else:
                grid('Paint',rows,Z+X*s)
            cut = [self.lip(s,t)+X*s*self.gap for t in rng(0,1,10)]
            if self.bottom < self.turn-.001:
                cut += [self.point(s*a,y) for y in rng(self.turn,self.bottom,13)[1:]]
            # Recessed jambs keep the gap dark across paint colors and when open.
            jamb = [p+self.fold_depth(i)*1.5 for i,p in enumerate(cut)]
            grid('Shadow',[[p,r] for p,r in zip(cut,jamb)],-X*s)
            recess = .15 if model=='charger' else .085
            seal = [p-X*s*self.gap*.5+self.fold_depth(i)*recess for i,p in enumerate(cut)]
            pipe('Shadow',seal,self.gap*.53,7)
            grid('Shadow',[[p+X*s*.003,p-X*s*.016] for p in jamb],Z)
            pipe('Seal',[p-X*s*.004 for p in jamb],.005,6)
            foot = self.point(s*a,.47,-.026)
            foot.z = min(foot.z,Rr-.142)
            line('Seal',self.point(s*a,self.bottom,-.014),foot,.006,7)
        base = self.bottom-self.gap
        xs = rng(-a,a,52)
        top_row = [self.point(x,base) for x in xs]
        # The flat foot and the rounded lip form one rubber weatherstrip.
        grid('Seal',[[p,p-Z*.028-Y*.002] for p in top_row],Y)
        pipe('Seal',[p-Z*.014+Y*.005 for p in top_row],.007,7)
        rows = []
        for t in rng(0,1,22):
            rows.append([self.point(x,lerp(base,self.floor(x),t)) for x in xs])
        grid('Paint',rows,Z)
        grid('Paint',[[p,p-Z*.084] for p in rows[-1]],-Y)
        # Inner sides of the pockets and a turned flange behind the trunk seal.
        if truck:
            # Close the step below the hinge barrel without blocking the
            # bottom edge of the gate as it starts to lower.
            rim = [V((p.x,base-.003,Rr-.173)) for p in top_row]
            grid('Iron',[[p-Z*.028-Y*.002,r] for p,r in zip(top_row,rim)],Y)
        else:
            # Follow the apron from behind. A straight partition breaks
            # through the pressed skin on cars with a steep lower roll.
            grid('Black',[[p-Z*.028 for p in row] for row in rows[::2]],-Z)
        for s in (-1,1):
            p = self.point(s*a,base)
            grid('Paint',[[p+X*s*t,p+X*s*t-Z*.045] for t in rng(-.012,.012,3)],Y)
            # Pressed end of the apron below the wrapped bumper.
            strip = [end_panel(s,low,t) for t in us]
            folded = [p-Z*(.084*cos(t*pi/2))-X*s*(.092*sin(t*pi/2))-Y*.002*t
                      for p,t in zip(strip,us)]
            grid('Paint',[strip,folded],-Y)

    def blade(self,x,y,d=0):
        """Mounting surface on the face of the chrome stamping."""
        u = abs(x)/hw
        relief = (.030 if self.plate=='blade' else .007) * smooth((.249-abs(x))/.055)
        if model=='mustang':relief = 0
        if model=='falcon':relief = .042*smooth((.225-abs(x))/.046)
        r = .017 if model in ('gp','gs','riviera') else .01
        z = Rr-r-.029*u*u-relief
        if model in ('charger','gp','gs','riviera','impala'):
            z -= .009 * min(1,abs(x)/.38)
        return V((x,y,z+d))

    def bumper(self):
        # Sweep a rolled section along the blade and around each quarter.
        wide = self.beam
        reach,rake,tip = [v*.001 for v in _QUARTERS[model][3:]]
        rad = min(self.radius+.048,max(.049,reach-.057))
        corner_x = wide-rad
        length = max(.012,reach-rad-(Rr-self.blade(corner_x,self.b).z)-.009)
        profile = [(-.077,.27),(-.071,.405),(-.055,.484),(-.032,.5),
                   (-.016,.466),(-.007,.381),(-.002,.229),(0,.059),
                   (-.002,-.198),(-.009,-.376),(-.018,-.46),(-.033,-.5),
                   (-.058,-.465),(-.074,-.364),(-.077,-.203)]
        if model in ('riviera','gs','gp','javelin','amx','runner','d330','coronet','torino','cyclone','chevelle'):
            # A flatter plated face. The lip over the recessed light openings
            # on the Riviera and Gran Sport projects past the lens.
            ledge = .021 if model in ('riviera','gs') else .003
            profile = [(-.086,.349),(-.074,.459),(-.052,.502),(-.026,.504),
                       (.003,.471),(.008+ledge,.415),(.007+ledge,.358),
                       (0,.318),(0,.257),(-.003,-.19),(-.01,-.383),
                       (-.021,-.455),(-.04,-.5),(-.074,-.422),(-.086,-.344)]
        if model in ('galaxie','gto','impala','starliner','fairlane','comet','elcamino','ranchero','rambler'):
            profile = [(-.083,.24),(-.081,.392),(-.067,.472),(-.045,.5),
                       (-.012,.484),(-.006,.418),(0,.337),(0,.247),
                       (-.004,.159),(-.012,.11),(-.014,.029),(-.009,-.064),
                       (-.005,-.209),(-.011,-.354),(-.021,-.445),(-.038,-.5),
                       (-.061,-.46),(-.077,-.351),(-.083,-.251)]
        if model in ('ranchero','fairlane','comet','javelin','amx'):
            # Smooth stamping with a rolled top edge and flat plate recess.
            profile = [(-.082,.244),(-.073,.434),(-.049,.501),(-.015,.476),
                       (-.004,.402),(0,.314),(0,.059),(-.005,-.302),
                       (-.011,-.438),(-.027,-.492),(-.061,-.478),(-.082,-.329)]
        if model=='mustang':
            profile = [(-.077,.406),(-.067,.482),(-.049,.502),(-.027,.496),
                       (-.013,.44),(-.006,.371),(-.003,.291),(-.006,.236),
                       (-.002,.199),(0,.133),(-.001,-.283),(-.005,-.403),
                       (-.016,-.473),(-.031,-.503),(-.049,-.465),(-.055,-.399)]
        if model=='falcon':
            # Rolled top shelf and a narrow recessed line along the lower face.
            profile = [(-.089,.319),(-.086,.424),(-.076,.478),(-.055,.501),
                       (-.024,.494),(-.012,.465),(-.004,.401),(-.001,.341),
                       (0,.294),(0,.173),(-.002,-.104),(-.006,-.167),
                       (-.013,-.184),(-.015,-.222),(-.010,-.251),
                       (-.009,-.292),(-.013,-.404),(-.020,-.465),
                       (-.039,-.497),(-.057,-.49),(-.082,-.446),(-.089,-.326)]
        # The blade curls through a quarter turn, then the last centimetre
        # rolls over into the painted panel. The lamp and plate seats on
        # the face use their original mounting planes.
        end_height = {
            'mustang':1.18, 'charger':1.066, 'falcon':1.02, 'gs':.94,
            'camaro':.89, 'barracuda':.83, 'avanti':.86, 'rambler':.83,
            'gp':.86, 'riviera':.918, 'gto':1.046, 'catalina':1.012,
            'cougar':1.43
        }.get(model,.96)
        # Stop the lower sweep below the last lamp or bolt in the bumper.
        mount = .11
        if model in ('riviera','gto','impala','biscayne','f85','tempest','gp','coronet','mustang'):
            mount = -.29
        if model=='gs':mount=-.265

        def section(x,turn=0,extension=0,cap=0):
            s = copysign(1,x)
            bulge = smooth((.348-abs(x))/.123)
            rise = 0.
            if model in ('charger','firebird','camaro','comet','gs','galaxie','impala','gtx'):
                rise = (.036 if model=='charger' else .018)*bulge
            base = self.blade(x,self.b+rise)
            bend = smooth(turn/(pi/2))
            lip = .78*bend+.22*smooth(extension)
            side = smooth((abs(x)-.213)/(corner_x-.213))
            shoulder = smooth((abs(x)-corner_x+.093)/.093)
            roll = lerp(1,end_height,lip)
            base.y += tip*lip
            base.z -= rad*(1-cos(turn))+extension*length+.011*sin(cap)
            tip_radius = 1-cos(cap)
            # Keep the shelf at the top of the GS and Riviera over the lenses.
            # Lower down, the chrome curves forward with the apron.
            result = []
            for depth,t in profile:
                y = base.y+t*self.bh*roll
                if model=='mustang':
                    notch = .043*smooth((.211-abs(x))/.049)
                    y += notch*smooth((.238-t)/.72)
                    # The top bead climbs at each outer corner. The lower
                    # edge rolls into a softer radius around the end cap.
                    y += .023*lip + .011*shoulder*smooth((t+.32)/.79)
                    depth -= .009*side*smooth((.064-t)/.55)
                if model=='firebird':
                    notch = smooth((.237-abs(x))/.057)
                    y += notch*lerp(.063,.015,clamp(t+.5))
                if model=='falcon':
                    recess = .042*smooth((.225-abs(x))/.046)
                    depth += recess*smooth((t-.247)/.148)
                    depth += .022*clamp((1-abs(abs(x)-.443)/.034))*smooth((-.228-t)/.228)
                if model=='elcamino':
                    cut = .025*smooth((.118-abs(abs(x)-hw*.48/.94))/.054)
                    depth += cut*smooth((-depth-.032)/.05)
                angle = clamp(.474-t)
                wrap = rake*angle*(.88+.12*angle)
                apron = clamp((mount-t)/(.5+mount))
                bottom = (.123 if model=='gs' else rake*.49*side)*apron
                pull = lerp(bottom,wrap,bend)
                # Form the inside radius before rounding the corner so the
                # back of the blade cannot fold through itself.
                radius = max(.035,outer(self.z,y)+.019-corner_x) if shoulder else rad
                if depth<-.012:
                    limit = min(rad,radius)*(.51 if model=='gp' else .702)
                    depth = lerp(depth,-.012+(depth+.012)*min(1,(limit-.012)/.074),shoulder)
                depth = lerp(depth,-.012,tip_radius*.663)
                toe = .047*smooth((-.177-t)/.315)*side if model=='gs' else 0.
                px = s*(abs(x)+(lerp(rad,radius,bend)+depth)*sin(turn)-toe)
                pz = base.z+depth*cos(turn)-pull
                result.append(V((px,y,pz)))
            return result

        centerline = sorted(set(rng(-corner_x,corner_x,48)+
            [s*x for x in [.159,.166,.177,.19,.197,.206,.216,.235,.245,.249,.26,.285,.323,.351] for s in (-1,1)]))
        if model=='falcon':
            centerline = sorted(set(centerline+[s*x for s in (-1,1) for x in rng(.408,.478,10)]))
        center = [section(x) for x in centerline]
        ends = {}
        for s in (-1,1):
            ends[s] = [section(s*corner_x,t) for t in rng(0,pi/2,14)[1:]]
            ends[s] += [section(s*corner_x,pi/2,e) for e in rng(0,1,6)[1:]]
            ends[s] += [section(s*corner_x,pi/2,1,t) for t in rng(0,pi/2,5)[1:]]
            plate('Chrome',ends[s][-1],-Z)
            if model=='mustang':
                for dy in (-.029,.033):
                    p = self.blade(s*.554,self.b+dy,-.004)
                    ball('Chrome',p,(.01,.01,.0045),16,7)
            if model=='falcon':
                for x,y,d in ((.699,.033,0),(.589,.038,0),(.596,-.071,-.024)):
                    ball('Chrome',self.blade(s*x,self.b+y,d),(.013,.013,.006),16,7)
            elif model not in ('gp','riviera','gs','mustang'):
                for u in (.311,.695):
                    p = self.blade(s*u*hw,self.b+min(.031,.225*self.bh),-.002)
                    cyl('Chrome',p-Z*.003,Z,.007,.01,12)
                    screw('Polish',p,Z,.007,.005)
            if model in ('nova','rambler','starliner'):
                sep = .28 if model=='starliner' else .478 if model=='nova' else .327
                p = self.blade(s*sep,self.b-.004,.0)
                box('Chrome',p,(.039,self.bh+.05,.078),.015,radius=.018,steps=4)
                if model=='rambler':
                    box('Black',p+Z*.04,(.017,self.bh+.004,.012),.004)
        grid('Chrome',ends[-1][::-1]+center+ends[1],loop=True)
        self.plate_mount()

    def plate_mount(self):
        if self.plate=='blade':
            p = self.blade(0,self.b-(.028 if model=='falcon' else .019),.019)
        elif model=='mustang':
            p = V((0,.421,Rr-.078))
        elif self.plate=='above':
            p = self.point(0,self.lamp,.022)
        else:
            extra = .063 if model=='firebird' else 0.
            p = V((0,self.b-self.bh*.5-.082+extra,Rr-.073))
        tilt = {'mustang':.284, 'camaro':.216, 'firebird':.21, 'barracuda':.243,
                'avanti':.267, 'signet':.221}.get(model,0)
        r = R('X',tilt)
        n = r@Z
        if self.plate=='below':
            # The plate hangs from a pressed steel pad. Tie its top and
            # sides into the curved valance, including below a thin blade.
            edge = [p+r@V((a,b,-.027)) for a,b in rect(.342,.138,.019,5)]
            apron = [self.point(u.x,max(u.y,self.floor(u.x)+.007),-.009) for u in edge]
            grid('Iron',[edge,apron],loop=True)
        # A shallow flange and two upper lamps, behind the readable plate.
        box('Nickel',p-n*.024,(.37,.191,.031),.01,r,radius=.025,steps=4)
        box('Shadow',p-n*.011,(.346,.177,.016),.005,r,radius=.015)
        for s in (-1,1):
            box('Chrome',p+r@V((s*.118,.084,.006)),(.049,.015,.023),.004,r)
        license_panel(p,1,tilt)

    def marker(self,s):
        if year<1968 or model in ('amx','javelin'):return
        z = Rr - {'charger':.199,'runner':.215,'firebird':.232,
                  'gs':.193,'torino':.194,'gp':.188}.get(model,.298)
        y = self.h - {'charger':.218,'runner':.247,'dart':.294,'gs':.197,
                      'gp':.093,'torino':.236,'cyclone':.232,
                      'firebird':.108}.get(model,.196)
        pos = sidepos(s,z,y,.005)
        if model in ('charger','runner','barracuda','gs'):
            r = .027 if model=='gs' else .021
            cyl('Chrome',pos,X*s,r+.005,.016,22,.003)
            cyl('Ruby',pos+X*s*.008,X*s,r,.009,22,.003)
            torus('Brake',pos+X*s*.012,X*s,r*.645,.002,22,5)
        elif model=='firebird':
            # Pontiac's 1968 quarter marker is a downward-pointing V crest.
            # The spread-wing bird belongs to the following model year.
            def crest(scale,d):
                return [sidepos(s,z+v*scale,y+w*scale,d) for v,w in (
                    (-.022,.048),(0,.043),(.022,.048),(0,-.053))]
            grid('Chrome',[crest(1.08,-.004),crest(1.08,.004),crest(1,.008),
                           crest(.83,.009)],loop=True)
            grid('Ruby',[[sidepos(s,z+a*(1-t),y+lerp(h,-.044,t),.009)
                          for a,h in ((-.018,.04),(0,.036),(.018,.04))]
                         for t in rng(0,.999,10)],X*s)
            pipe('Brake',crest(.7,.0098),.00125,6,True)
            pipe('Polish',crest(.97,.008),.0021,6,True)
        else:
            w = .077 if model=='torino' else .105 if model in ('gp','javelin') else .09
            h = .069 if model=='torino' else .034
            if model=='gp':w,h=.046,.092
            # A flat marker floats over the rolled upper quarter of the GP.
            # Sample the body at every point on the lens and its metal base.
            def rectangle(width,height,offset):
                return [sidepos(s,z+a,y+b,offset) for a,b in rect(width,height,.006,4)]
            outer = rectangle(w+.013,h+.012,.005)
            grid('Chrome',[outer,rectangle(w+.013,h+.012,-.004)],loop=True)
            grid('Chrome',[outer,rectangle(w,h,.008)],X*s,loop=True)
            pipe('Chrome',outer,.0027,6,True)
            grid('Ruby',[[sidepos(s,z+a,y+b,.008) for a in rng(-w/2,w/2,7)]
                         for b in rng(-h/2,h/2,7)],X*s)
            pipe('Brake',rectangle(w-.006,h-.006,.009),.0012,6,True)


def _rear_anchor(s,p):
    # Brake-light glow is aligned to each car's lens cluster at run time.
    node('TailLeft' if s<0 else 'TailRight',p)


def _rear_panel(q,mat,x,y,w,h,r,d,*,base=None,trim=None,bead=.004,
                taper=0,lean=0,rise=0,blade=False):
    """Rounded, bowed stamping with angled ends and an optional rolled lip."""
    pos = q.blade if blade else q.point
    def at(a,b,offset):
        return pos(x+a*(1+taper*b/h)+lean*b,y+b+rise*a,offset)
    r = min(w*.485,h*.485,max(.0007,r))
    n = max(1,ceil((w-2*r)/.065))
    stations = [(-w/2+r-r*cos(t),h/2-r+r*sin(t)) for t in rng(0,pi/2,4)]
    stations += [(a,h/2) for a in rng(-w/2+r,w/2-r,n)[1:-1]]
    stations += [(w/2-r+r*sin(t),h/2-r+r*cos(t)) for t in rng(0,pi/2,4)]
    upper = [(a,b) for a,b in stations]
    lower = [(a,-b) for a,b in stations[::-1]]
    poly = upper+lower
    if base is None:base = d-.013
    sections = [at(a,b,d) for a,b in poly]
    grid(mat,[sections,[at(a,b,base) for a,b in poly]],loop=True)
    rows = [[at(a,b*t,d) for a,b in stations] for t in rng(-1,1,max(2,ceil(h/.047)))]
    grid(mat,rows,Z)
    if trim:
        pipe(trim,sections,bead,7,True)


def _rear_rule(q,x0,x1,y,d,mat='Chrome',r=.004,*,blade=False,bridge=False):
    p = q.blade if blade else q.point
    points = [p(x,y,d) for x in rng(x0,x1,max(2,ceil(abs(x1-x0)/.054)))]
    pipe(mat,points,r,6)
    if bridge:
        # The grille is supported by the uprights. Folding a mounting
        # channel behind its entire length would cut through each lens.
        for x in (x0,x1):
            line(mat,p(x,y,d),p(x,y,0),r*.86,6)
        return
    if mat in ('Chrome','Polish','Nickel','Iron') and (blade or d>r):
        # The rounded edge of each strip folds into a narrow channel
        # directly behind it. This also seats the ridges on the bumper.
        depth = d+(.021 if blade else .004)
        grid(mat,[[v-Y*r*.47,v-Y*r*.47-Z*depth,v+Y*r*.47-Z*depth,v+Y*r*.47]
                  for v in points],loop=True)


def _rear_lens(q,s,x,y,w,h,*,d=.026,r=.013,clear=False,
               taper=0,lean=0,rise=0,rim=.005,blade=False):
    """Fluted glass with a distinct gasket, metal bezel and molded border."""
    pos = q.blade if blade else q.point
    x *= s
    opts = dict(taper=taper,lean=s*lean,rise=s*rise,blade=blade)
    _rear_panel(q,'Seal',x,y,w+.018,h+.018,r+.009,d-.012,base=-.005,**opts)
    _rear_panel(q,'Polish',x,y,w+.01,h+.01,r+.006,d-.007,trim='Chrome',bead=rim,**opts)
    glass = 'Lens' if clear else 'Brake'
    flute = 'Alloy' if clear else 'Ruby'
    _rear_panel(q,glass,x,y,w,h,r,d,base=d-.007,trim=flute,bead=.0024,**opts)
    for t in rng(-.5,.5,max(4,min(11,round(h/.016))))[1:-1]:
        b = h*t
        half = max(.003,(w*.5-.006-r*t*t*2.5)*(1+taper*t))
        pts = [pos(x+s*(a+lean*b),y+b+rise*a,d+.0012) for a in rng(-half,half,max(2,ceil(w/.042)))]
        pipe(flute,pts,.00088,5)
    return pos(x,y,d)


def _rear_disc(p,r,*,clear=False,core=False,jet=False,axis=Z):
    """Stepped metal bucket and domed Fresnel lens on a round quarter."""
    n = V(axis).normalized()
    a,b,_ = basis(n)
    glass = 'Lens' if clear else 'Brake'
    flute = 'Alloy' if clear else 'Ruby'
    lathe('Polish',p,n,[(-.068,r*1.135),(-.006,r*1.159),(.003,r*1.119),
                        (.008,r*1.054),(.006,r*.988),(-.003,r*.952)],32)
    torus('Seal',p+n*.004,n,r*.982,.0037,32,5)
    height = .032 if jet else .019
    lathe(glass,p,n,[(.002,r*.953),(.008,r*.912),(height*.66,r*.715),
                     (height*.92,r*.47),(height,r*.267)],36)
    for t in (.44,.685,.831):
        torus(flute,p+n*(height*(1.108-.93*t*t)),n,r*t,.00145,32,5)
    for i in range(12):
        spoke = a*cos(i*pi/6)+b*sin(i*pi/6)
        line(flute,p+spoke*r*.468+n*(height*.913),p+spoke*r*.865+n*(height*.44),.00094,4)
    if core:
        center = .426 if model=='impala' else .279
        torus('Polish',p+n*height,n,r*center,.0038,24,6)
        cyl('Lens',p+n*(height+.004),n,r*center-.003,.006,24,.002)
    elif jet:
        lathe(flute,p,n,[(height-.006,r*.34),(height+.014,r*.225),(height+.021,r*.109)],24)
    else:
        cyl(flute,p+n*(height+.001),n,r*.24,.004,24,.001)


def _rear_lock(q,x,y,d=.009):
    p = q.letter(x,y,d)
    cyl('Nickel',p-Z*d*.5,Z,.011,d+.01,16)
    cyl('Chrome',p,Z,.016,.021,18,.003)
    cyl('Nickel',p+Z*.01,Z,.012,.004,16)
    line('Shadow',p+Z*.013-Y*.007,p+Z*.013+Y*.007,.0017,5)


def _rear_cap(q,y,r,face='Nickel',d=.022):
    p = q.point(0,y,d)
    lathe('Chrome',p,Z,[(-.028,r*.956),(-.004,r*1.07),(.006,r*1.04),(.011,r*.88)],32)
    cyl(face,p+Z*.011,Z,r*.885,.012,28,.004)
    torus('Polish',p+Z*.018,Z,r*.74,.0035,32,6)
    return p+Z*.018


# Simple hand-laid paths for cast, widely spaced deck letters. Each digit pair
# is an (x,y) point on a 4 by 6 grid. Separate strokes use a space.
_DIE_MARKS = {
    'A':'002640 1333', 'B':'00063645443303 3342413000',
    'C':'4536160501103041','D':'00063645413000','E':'46060040 0333',
    'F':'000646 0333','G':'45361605011030414323','H':'0006 0343 4640',
    'I':'002040 2026 062646','J':'064641301001',
    'K':'0006 0346 1340','L':'060040','M':'0006234640','N':'00064046',
    'O':'100105163645413010','P':'00063645443303',
    'Q':'100105163645413010 2240','R':'00063645443303 2340',
    'S':'453616050413324241301001','T':'0646 2620','U':'060110304146',
    'V':'062046','W':'0600234046','X':'0640 0046','Y':'062346 2320',
    'Z':'06460040','0':'100105163645413010','2':'0516364544330040',
    '3':'05163645443323 334241301001','4':'3036 360242','6':'46160501103041423303','9':'0010304145361605041343',
    '-':'0343','/':'0046',
}


def _rear_name(q,label,x,y,w,h,d=.01,mat='Chrome',*,italic=False,blade=False):
    pos = q.blade if blade else q.point
    cw = min(h*.88, w/(len(label)*1.22))
    step = (w-cw)/max(1,len(label)-1)
    for i,c in enumerate(label):
        for path in _DIE_MARKS[c].split():
            pts = []
            for j in range(0,len(path),2):
                dy = h*(int(path[j+1])/6-.5)
                dx = (i-(len(label)-1)/2)*step+cw*(int(path[j])/4-.5)
                if italic: dx += dy*.27
                pts.append((q.letter if not blade else pos)(x+dx,y+dy,d))
            r = min(h*.076,.0034)
            pipe(mat,pts,r,5)
            # Individual letters have hidden locating pins that anchor each
            # casting to the correct panel when the lid opens.
            mid = pts[len(pts)//2]
            line(mat,mid-Z*(d+.004),mid,r*.73,5)


def _falcon_pocket(q,s,rows,levels):
    """Blend the raised belt crease into the rolled circular lamp flange."""
    stop = next(i for i,y in enumerate(levels,11) if y < q.edge-.023)
    apron = rows[stop:]
    grid('Paint',apron,Z+X*s)
    frame = rows[0][:-1]+[r[-1] for r in rows[:stop]]
    frame += rows[stop][:0:-1]+[r[0] for r in rows[stop:0:-1]]
    center = _falcon_center(q,s)
    def return_curve(p,t):
        a = atan2(p.y-center.y,abs(p.x)-abs(center.x))
        v = X*(s*cos(a))+Y*sin(a)
        side = smooth((abs(p.x)-q.cut-.067)/.107)
        belt = exp(-((p.y-q.lamp)/.026)**2)
        # The quarter line points into the center of the lamp, then bends
        # into the ring. The inside edge runs along the trunk opening.
        end = center+v*(.116+.010*max(0,cos(a))**4)-Z*.010
        inner = smooth((q.cut+.056-abs(p.x))/.046)
        bottom = smooth((q.edge+.018-p.y)/.041)
        top = smooth((p.y-q.turn)/.063)
        p1 = p+V((s*(.010*side*belt+.013*inner),.022*bottom,
                  (.032+.011*side)*(1-inner)*(1-bottom*.82)+.013*top))
        p2 = end+v*(.006+.007*top+.003*side*belt)-Z*(.014+.013*side)
        return p*(1-t)**3 + p1*(3*t*(1-t)**2) + p2*(3*t*t*(1-t)) + end*t**3
    grid('Paint',[[return_curve(p,t) for p in frame] for t in rng(0,1,14)],Z+X*s,loop=True)


def _falcon_center(q,s):
    return V((s*.744,q.lamp,Rr-.033))


def _falcon_lamp(q,s):
    p = _falcon_center(q,s)
    _rear_anchor(s,p+Z*.012)
    # A dished red lens inside the die-cast surround. Fine flutes close
    # the gap outboard of the four rim screws. A ribbed metal cup carries
    # the clear reversing lamp on the axis of the red reflector.
    lens = p-X*(s*.009)
    def ring(a,r,d,t):
        x = cos(a)
        delta = .010*max(0,s*x)**4*t
        return lens.lerp(p,t)+(X*x+Y*sin(a))*(r+delta)+Z*d
    angles = rng(0,2*pi,64)[:-1]
    def rim(r,d,t):
        return [ring(a,r,d,t) for a in angles]
    grid('Seal',[rim(r,d,1) for r,d in ((.113,-.024),(.117,-.013),
         (.117,-.008),(.112,-.005))],Z,loop=True)
    grid('Chrome',[rim(r,d,t) for r,d,t in ((.114,-.012,1),(.115,-.003,1),
         (.111,.004,1),(.105,.005,1),(.099,.002,.88),(.095,-.010,.43),
         (.092,-.018,0))],Z,loop=True)
    pipe('Polish',rim(.108,.004,1),.002,6,True)
    pipe('Nickel',rim(.099,.002,.88),.0025,6,True)
    for angle in angles:
        if cos(angle)*s>.3:
            line('Polish',ring(angle,.098,.001,.79),ring(angle,.092,-.015,.08),.00135,5)
    p = lens
    lathe('Brake',p,Z,[(-.017,.094),(-.010,.092),(-.013,.084),(-.019,.076),
                        (-.022,.061),(-.019,.044),(-.012,.029)],56,caps=False)
    for r,d in ((.091,-.010),(.080,-.016),(.068,-.021),(.052,-.020),(.041,-.017)):
        torus('Ruby',p+Z*d,Z,r,.00105,48,5)
    for j in range(48):
        a = j*pi/24
        v = X*cos(a)+Y*sin(a)
        line('Ruby',p+v*.082-Z*.014,p+v*.092-Z*.011,.00107,5)
        if j%12==6:
            screw('Nickel',ring(a,.104,.005,1),Z,.0037,.003)
            screw('Polish',p+v*.084-Z*.012,Z,.003,.003)
    lathe('Polish',p,Z,[(-.016,.032),(-.009,.035),(.008,.031),
                         (.014,.027),(.014,.021),(.010,.018)],40,caps=False)
    for j in range(20):
        a = j*pi/10
        v = X*cos(a)+Y*sin(a)
        line('Chrome',p+v*.034-Z*.008,p+v*.030+Z*.009,.0026,5)
    cyl('Lens',p+Z*.008,Z,.0195,.012,32,.003)
    torus('Chrome',p+Z*.014,Z,.022,.002,32,6)
    for r in (.006,.012,.016):
        torus('Headlamp',p+Z*.014,Z,r,.00091,24,5)


def _falcon_tail(q):
    for s in (-1,1):
        _falcon_lamp(q,s)
    with group('Trunk'):
        # Short, widely spaced letters in the flat land below the crease.
        y = q.bottom+.057
        for x,c in zip(rng(-.437,.437,5),'FALCON'):
            for path in _DIE_MARKS[c].split():
                pts = [q.letter(x+.009*(int(a)-2),y+.00278*(int(b)-3),.005)
                       for a,b in zip(path[::2],path[1::2])]
                pipe('Nickel',[p-Z*.003 for p in pts],.0034,6)
                pipe('Chrome',pts,.0026,7)
        _rear_lock(q,0,y+.025,.006)
    # Stamped aluminum trim stays on the body. The bottom rail extends
    # beneath the outer edges of the lamps, with a tapered return at each end.
    y0 = q.lamp-.111
    y1 = q.bottom-.011
    def point(t,y,d):
        u = (y-q.lamp)/.121
        w = .744-.121*sqrt(max(0,1-u*u))
        return q.point(t*w,y,d+.003*abs(t)**8)
    ys = rng(y0,y1,24)
    ts = rng(-1,1,56)
    grid('Alloy',[[point(t,y,.009) for t in ts] for y in ys],Z)
    for s in (-1,1):
        grid('Polish',[[point(s,y,.010),point(s,y,-.031)] for y in ys],X*s)
        pipe('Chrome',[point(s,y,.012) for y in ys],.005,7)
    for y in (y0,y1):
        edge = [point(t,y,.013) for t in ts]
        grid('Polish',[[p,p-Z*.024] for p in edge],Y)
        pipe('Chrome',edge,.0044,7)
        line_y = y+(.008 if y==y0 else -.008)
        pipe('Iron',[point(t,line_y,.011) for t in ts],.0018,6)
    for x in rng(-.671,.671,71):
        pts = []
        for y in ys[1:-1]:
            dx = x-.006*(y-y0)/(y1-y0)
            if abs(dx)>point(1,y,0).x-.006:continue
            pts.append(q.point(dx,y,.011+.003*(abs(x)/.64)**8))
        if len(pts)>1:
            pipe('Nickel',pts,.00193,6)
            pipe('Polish',[p+X*.0020 for p in pts],.00126,5)
    # The Futura uses a ribbed, polished cap and a separate script badge.
    p = q.point(0,(y0+y1)/2,.025)
    lathe('Chrome',p,Z,[(-.026,.047),(-.018,.051),(.001,.051),
                        (.010,.047),(.012,.041),(.014,.014)],44)
    for a in rng(0,2*pi,38)[:-1]:
        v = X*cos(a)+Y*sin(a)
        line('Nickel',p+v*.050-Z*.012,p+v*.049+Z*.006,.00139,5)
    torus('Polish',p+Z*.012,Z,.041,.0016,36,6)
    box('Chrome',p+Z*.016-Y*.002,(.077,.016,.012),.005,radius=.008,steps=5)
    p = q.point(.458,(y0+y1)/2,.016)
    r = R('Y',.023)@R('X',-.043)
    box('Chrome',p,(.200,.037,.011),.003,r,radius=.004)
    box('Black',p+r@Z*.006,(.193,.030,.003),.001,r)
    # The chrome strokes share the same tilted seat as the dark insert.
    strokes = [
        [(12,18),(6,19),(5,22),(15,24),(44,24),(54,21),(50,17),
         (32,10),(27,4)],
        [(9,12),(24,12),(38,13),(56,14)],
        [(70,17),(55,9),(53,6),(61,6),(75,11),(84,16),(70,7),
         (76,6),(94,11),(104,17),(109,23),(89,8),(92,6),(106,9),
         (116,16),(104,7),(109,6),(122,11),(132,16),(118,7),(124,6),
         (138,11),(142,16),(148,16),(142,12),(138,7),(146,7),(156,12)],
        [(88,19),(119,19)],
        [(176,14),(171,16),(159,14),(151,8),(153,6),(166,8),(180,16),
         (168,7),(177,7),(188,11)]]
    for stroke in strokes:
        pts = [p+r@V(((x-96)*.00098,(y-14)*.00098,.008)) for x,y in stroke]
        for a,b in zip(pts,pts[1:]):
            line('Polish',a,b,.00145,5)
        for v in pts[1:-1]:
            ball('Polish',v,.00144,6,4)


def _wide_fords(q):
    """Large round lens pockets on the Ranchero and Galaxie."""
    y = q.lamp
    big = model=='galaxie'
    r = .120 if big else .100
    cx = hw*(.798 if big else .81)
    for s in (-1,1):
        # Press the perimeter out into the end of the raised body spear.
        p = q.point(cx*s,y,.022)
        lathe('Paint',p,Z,[(-.103,r*1.082),(-.048,r*1.274),(-.012,r*1.275),
                           (.003,r*1.205),(.005,r*1.118)],40)
        _rear_disc(p+Z*.009,r,jet=True,core=model!='ranchero')
        _rear_anchor(s,p+Z*.03)
        if big:
            for angle in (0,pi/2,pi,pi*1.5):
                a = X*cos(angle)+Y*sin(angle)
                # Bow each spoke over the domed lens from hub to bezel.
                pipe('Chrome',[p+a*r*t+Z*d for t,d in
                     ((.276,.047),(.45,.046),(.67,.038),(.86,.029),(.982,.017))],.0043,7)
    if model=='ranchero':return
    with group('Trunk'):
        _rear_name(q,'GALAXIE',0,q.h-.094,.884,.031,.008)
    y = q.bottom-.063
    w = 2*(cx-r*1.025)
    _rear_panel(q,'Iron',0,y,w,.096,.012,.009,trim='Polish')
    for x in rng(-w*.49,w*.49,42):
        line('Polish',q.point(x,y-.046,.012),q.point(x,y+.046,.012),.0029,5)
    for dy in (-.026,.0,.026):
        _rear_rule(q,-w/2,w/2,y+dy,.015,'Chrome',.0037)
    _rear_lock(q,0,y,.019)


def _mustang_cap(q):
    # Standard 1965 filler. Narrow fluted rim with a recessed black face,
    # tri-bar center and a small brushed pony on the cast face.
    y = q.lamp+.008
    p = q.point(0,y,.011)
    lathe('Seal',p,Z,[(-.043,.0513),(-.008,.0541),(.002,.0531)],42)
    lathe('Chrome',p,Z,[(-.006,.0503),(.001,.0531),(.012,.0531),(.017,.0503),
                         (.021,.0438),(.02,.0336),(.015,.0317)],44)
    torus('Polish',p+Z*.021,Z,.0429,.0022,42,6)
    for a in rng(0,2*pi,44)[:-1]:
        v = X*cos(a)+Y*sin(a)
        line('Polish',p+Z*.003+v*.0522,p+Z*.015+v*.0513,.0017,5)
    cyl('Black',p+Z*.019,Z,.0326,.006,34,.002)
    torus('Chrome',p+Z*.022,Z,.0317,.0019,36,5)
    m = p+Z*.023
    for i,material in enumerate(('Red','Ivory','Blue')):
        box(material,m+X*(i-1)*.004,(.004,.0503,.003),.0005)
    _galloping_horse(m+Z*.001,1,.296)


def _mustang_lamp(q,s):
    # The three raised panes kick outward at the middle of the casting.
    x,y = q.beam*.765,q.lamp
    class Casting:
        @staticmethod
        def point(a,b,d=0):
            u = (abs(a)-x)/.095
            v = (b-y)/.071
            return V((a,b,Rr-.049-.017*v-.004*abs(v)-.004*u-.004*u*u+d))
    cast = Casting()
    _rear_panel(cast,'Seal',s*x,y,.203,.149,.023,.002,base=-.048)
    _rear_panel(cast,'Chrome',s*x,y,.194,.142,.019,.008,base=-.003,
                trim='Polish',bead=.0034)
    for i in (-1,0,1):
        k = s*(x+i*.058)
        _rear_panel(cast,'Shadow',k,y,.048,.131,.009,.009)
        _rear_panel(cast,'Brake',k,y,.043,.125,.006,.012,trim='Polish',bead=.0017)
        # One deep red molding per bar, crowned between the bright dividers.
        # Fine vertical flutes break up the reflection on the lens.
        field = []
        for v in rng(-1,1,20):
            field.append([cast.point(k+.0208*u,y+.0610*v,.0095+.0105*sqrt(max(0,(1-u**4)*(1-v**8)))
                                     +.0004*cos(u*7*pi)) for u in rng(-1,1,28)])
        grid('Brake',field,Z)
        _rear_rule(cast,k-.0185,k+.0185,y,.0203,'Ruby',.0010)
    for j in (-1,1):
        k = s*(x+.029*j)
        pipe('Chrome',[cast.point(k,y+t,.012) for t in (-.065,-.052,0,.052,.065)],.0058,8)
        k = s*(x+.087*j)
        pipe('Nickel',[cast.point(k,y+t,.008) for t in (-.047,0,.047)],.002,6)
        for v in (-1,1):
            p = cast.point(k,y+v*.054,.009)
            ball('Nickel',p,(.0045,.0045,.002),12,5)
            line('Iron',p+Z*.002-X*.0027,p+Z*.002+X*.0027,.00052,4)
    _rear_anchor(s,cast.point(s*x,y,.016))


def _mustang_tail(q):
    with group('Trunk'):
        _rear_lock(q,0,q.bottom+.036,.006)
    _mustang_cap(q)
    for s in (-1,1):
        _mustang_lamp(q,s)
        # Trace the edge of each cast corner over the rear quarter, then
        # sweep out to meet the upturned bumper just below the lamp.
        def reveal(x,y):
            start = q.cut+q.gap
            t = (x-start)/(abs(sidepos(s,q.z,y).x)-start)
            return q.wing_face(s,y,2*asin(clamp(t))/pi)+Z*.0008
        pts = [reveal(k,q.bottom) for k in rng(q.cut+.004,.705,6)]
        pts += [reveal(.705+.046*sin(a),q.bottom-.039*(1-cos(a)))
                for a in rng(0,pi/2,10)[1:]]
        pts += [reveal(.751,v) for v in rng(q.bottom-.039,q.lamp-.029,10)[1:]]
        pts += [reveal(.751+.03*(1-cos(a)),q.lamp-.029-.02*sin(a))
                for a in rng(0,pi/2,9)[1:]]
        pipe('Shadow',pts,.00167,6)
        # Clear reversing lamps sit on the plane of the lower apron.
        p = q.point(s*.626,.415,.002)
        n = V((s*.021,-.711,1)).normalized()
        lathe('Seal',p,n,[(-.017,.043),(.002,.043),(.003,.041)],28)
        lathe('Chrome',p,n,[(-.005,.042),(.008,.04),(.012,.036),(.012,.03)],32)
        cyl('Lens',p+n*.012,n,.029,.008,26,.003)
        for r in (.011,.02,.027):
            torus('Alloy',p+n*.016,n,r,.00091,26,5)
        for side in (-1,1):
            ball('Polish',p+n*.012+X*side*.034,(.0037,.0037,.0019),10,5)
        # Non-GT guards follow the apron to the lower return. The bottom
        # of the casting stays clear of the optional dual exhaust.
        rows = []
        for y,d in ((.487,.027),(.461,.022),(.414,.021),(.393,.019),
                    (.381,.016),(.369,.013),(.364,.007)):
            p = q.point(s*.434,y,d)
            rows.append([p+V((a,0,b)) for a,b in rect(.029,.035,.007,3)])
        grid('Chrome',rows,loop=True)
        plate('Polish',rows[-1],-Y)


def _charger_tail(q):
    y = q.lamp
    _rear_panel(q,'Black',0,y+.009,hw*1.767,.213,.063,.004,
                trim='Nickel',bead=.008,taper=.051)
    for s in (-1,1):
        pts = []
        # The lower edge rises at the plate recess, loops over the two lamps
        # and returns along the brow. This reveal stays below the lid seam.
        for u,v in [(0,-.043),(.275,-.043),(.386,-.059),(.502,-.059),
                    (.53,-.053),(.576,.034),(.619,.059),(.728,.066),
                    (.814,.062),(.838,.038),(.839,-.021),(.843,-.031),
                    (.858,.008),(.852,.069),(.823,.099),(.729,.109),
                    (.395,.109),(0,.109)]:
            pts.append(q.point(s*hw*u,y+v,.015))
        hose('Chrome',pts,.0045,6,4)
        for u in (.600,.764):
            p = q.point(s*hw*u,y,.017)
            # Roll the outer ring ahead of the lens to form a deep socket.
            lathe('Chrome',p,Z,[(-.018,.079),(.017,.078),(.027,.074),(.029,.069)],40,caps=False)
            lathe('Iron',p,Z,[(.029,.069),(.024,.065),(.006,.061)],40,caps=False)
            _rear_disc(p,.058)
            torus('Polish',p+Z*.029,Z,.071,.004,36,6)
        _rear_anchor(s,q.point(s*hw*.685,y,.047))
    _rear_lock(q,0,y+.071,.01)
    _rear_name(q,'CHARGER',.017,y,.188,.020,.016,italic=True)


def _camaro_tail(q):
    y = q.lamp
    for s in (-1,1):
        # The inboard half of the single 1967 housing is the reverse light.
        x = hw*.593
        _rear_panel(q,'Black',s*x,y,.441,.137,.029,.011,trim='Polish',bead=.009)
        _rear_panel(q,'Nickel',s*x,y,.416,.108,.017,.019)
        _rear_lens(q,s,x+.088,y,.223,.078,d=.032,r=.009,rim=.003)
        _rear_lens(q,s,x-.111,y,.144,.078,d=.032,r=.009,rim=.003,clear=True)
        _rear_anchor(s,q.point(s*(x+.088),y,.033))
    _rear_lock(q,0,y+.063)
    _rear_cap(q,y-.028,.053,'Black',.019)
    _rear_name(q,'SS',0,y-.028,.055,.023,.04,italic=True)


def _firebird_tail(q):
    y = q.lamp
    for s in (-1,1):
        x = hw*.590
        for j in (-1,1):
            _rear_lens(q,s,x,y+.029*j,.449,.019,r=.007,d=.013,rim=.002)
            for k in (-1,1):
                p = q.point(s*(x+k*.063),y+.029*j,.015)
                line('Ruby',p-Y*.01,p+Y*.01,.003,6)
        _rear_anchor(s,q.point(s*x,y,.017))
    _rear_panel(q,'Paint',0,y-.007,.153,.106,.024,.003,trim='Seal',bead=.0027)
    p = q.point(0,y-.009,.013)
    cyl('Nickel',p-Z*.006,Z,.006,.016,12)
    ball('Chrome',p-Y*.003,(.0054,.012,.003),12,6)
    for s in (-1,1):
        for j in range(3):
            line('Polish',p-Y*.005*j,p+V((s*(.044-j*.008),.015-j*.008,0)),.0029,6)
    _rear_lock(q,0,y+.053)
    with group('Trunk'):
        _rear_name(q,'PONTIAC',0,q.h-.027,.485,.025,.007)
        _rear_name(q,'400',q.cut*.784,q.h-.027,.101,.024,.007,'Red',italic=True)


def _gto_tail(q):
    y = q.lamp
    with group('Trunk'):
        _rear_rule(q,-q.cut+.006,q.cut-.006,q.bottom+.012,.006,'Chrome',.006)
    for s in (-1,1):
        x = hw*.569
        _rear_panel(q,'Paint',s*x,y,.635,.134,.035,.003,trim='Seal',bead=.0025)
        # Three horizontal louver slots. Vertical ribs split each long lens.
        for j in (-1,0,1):
            yy = y+j*.038
            _rear_panel(q,'Brake',s*x,yy,.603,.017,.011,.008,trim='Ruby',bead=.0015)
            for k in (-1,1):
                p = q.point(s*(x+k*.102),yy,.014)
                line('Paint',p-Y*.014,p+Y*.014,.0034,6)
            _rear_rule(q,s*(x-.292),s*(x+.292),yy-.015,.012,'Paint',.0057)
        _rear_anchor(s,q.point(s*x,y,.014))
        p = q.blade(s*.665,q.b-.019,.008)
        _rear_disc(p,.035,clear=True)
        pts = [q.point(s*(q.cut+q.gap),q.bottom+.012,.008)]
        pts += [q.wing_cap(s,.85,t)+Z*.006 for t in rng(.12,.71,6)]
        pts += [q.wing_face(s,v,.752)+Z*.008 for v in rng(q.turn,q.edge-.016,12)]
        pipe('Chrome',pts,.007,7)
    _rear_lock(q,0,y+.05)
    _rear_name(q,'PONTIAC',0,y,.434,.027,.012)


def _rear_chevrolet(p,scale):
    # Flat die-cast layers on the Chevrolet badge share a mounting stud.
    icon(p,1,scale)
    line('Nickel',p-Z*.026,p+Z*.012,.005,8)


def _nova_and_camino(q):
    y = q.lamp
    nova = model=='nova'
    x = .852*hw
    h = .255 if nova else .211
    for s in (-1,1):
        # An upright casting with a narrow top, reflector and clear lower cell.
        _rear_panel(q,'Chrome',s*x,y,.123 if nova else .108,h,.017,.024,
                    base=-.036,trim='Polish',bead=.006,taper=-.199,lean=-.027*s)
        _rear_lens(q,s,x-.002,y+h*.166,.077 if nova else .066,h*.571,
                   d=.041,taper=-.108,lean=-.026,r=.008,rim=.003)
        _rear_lens(q,s,x+.001,y-h*.307,.087 if nova else .075,h*.271,
                   d=.041,clear=True,r=.006,rim=.003)
        _rear_anchor(s,q.point(s*x,y+h*.166,.042))
    if not nova:return
    with group('Trunk'):
        p = y-.017
        w = q.cut-.038
        _rear_panel(q,'Alloy',0,p,w*2,.132,.023,.012,trim='Chrome',bead=.007)
        for j in range(-4,5):
            _rear_rule(q,-w+.011,w-.011,p+j*.012,.014,'Polish',.0017)
        _rear_rule(q,-.401,.401,p,.024,'Chrome',.004)
        _rear_chevrolet(q.point(0,p,.026),1.024)
        _rear_name(q,'SS',w-.102,p,.061,.031,.023,'Iron',italic=True)
        _rear_lock(q,0,p-.071,.021)


def _fairlane_and_dart(q):
    fairlane = model=='fairlane'
    x = hw*(.816 if fairlane else .839)
    y = q.lamp
    w = .136 if fairlane else .120
    h = .276 if fairlane else .228
    for s in (-1,1):
        _rear_panel(q,'Chrome',s*x,y,w+.018,h+.016,.032,.018,base=-.039,
                    trim='Polish',bead=.006,taper=-.066,lean=-.068*s)
        for j in (-1,1):
            _rear_lens(q,s,x-j*.004,y+j*h*(.285 if fairlane else .25),w-.025,h*(.35 if fairlane else .398),
                       d=.036,r=.015 if fairlane else .008,lean=-.068,rim=.004)
        if fairlane:
            _rear_panel(q,'Alloy',s*x,y,w+.009,.042,.005,.044,
                        trim='Polish',bead=.0031)
            _rear_panel(q,'Lens',s*x,y,w-.032,.027,.004,.049)
        else:
            _rear_rule(q,s*(x-.061),s*(x+.061),y,.041,'Chrome',.0055)
            _rear_panel(q,'Seal',s*(x+.006),y-.069,.060,.029,.005,.042)
            _rear_panel(q,'Lens',s*(x+.006),y-.069,.057,.026,.004,.045,base=.041,
                        trim='Chrome',bead=.003)
        _rear_anchor(s,q.point(s*x,y,.038))
    with group('Trunk'):
        _rear_lock(q,0,q.bottom+.053)
        if fairlane:
            _rear_panel(q,'Nickel',0,y,2*q.cut-.021,.049,.01,.009,
                        trim='Chrome',bead=.004)
            _rear_rule(q,-q.cut+.011,q.cut-.011,y-.018,.014,'Iron',.003)
            _rear_name(q,'FORD',0,y+.005,.773,.023,.015,'Black')
            _rear_name(q,'GT',q.cut-.13,y-.073,.068,.029,.009,italic=True)
        else:
            _rear_name(q,'DODGE',0,y+.025,.585,.024,.011)
            for dy in (-.101,.095):
                _rear_rule(q,-q.cut+.01,q.cut-.01,y+dy,.005,'Paint',.007)


def _oldsmobile_442(q):
    y = q.lamp
    for s in (-1,1):
        x = hw*.841
        _rear_panel(q,'Chrome',s*x,y,.102,.261,.018,.022,
                    base=-.032,trim='Polish',bead=.005,taper=-.096)
        _rear_lens(q,s,x,y,.075,.218,d=.042,taper=-.078,r=.008)
        # Metal leading edge links the tall tail lamp to the fender blade.
        pts = [q.point(s*(x+.053),y-.117,.024),q.point(s*(x+.051),y+.085,.021)]
        pts += [q.wing_cap(s,t,.47)+Y*.003 for t in rng(.94,.04,8)]
        pipe('Polish',pts,.005,7)
        _rear_anchor(s,q.point(s*x,y,.044))
    with group('Trunk'):
        y = q.bottom+.061
        _rear_panel(q,'Black',0,y,2*q.cut-.018,.092,.008,.01,trim='Chrome',bead=.008)
        _rear_name(q,'OLDSMOBILE',0,y,.682,.022,.016)
        _rear_name(q,'4-4-2',q.cut-.149,y+.092,.149,.024,.006,'Red',italic=True)
        p = q.point(0,y+.092,.005)
        plate('Chrome',[p+V((a,b,0)) for a,b in [(-.017,.044),(.017,.044),(.009,-.042),(-.009,-.042)]],Z)
        line('Red',p+V((0,.036,.004)),p+V((0,-.03,.004)),.005)
        _rear_lock(q,0,y+.055,.016)


def _gm_wagon(q):
    olds = model=='f85'
    y = q.lamp
    x = hw*(.851 if olds else .861)
    for s in (-1,1):
        _rear_panel(q,'Chrome',s*x,y,.116,.255 if olds else .174,.022,.019,
                    base=-.036,trim='Polish',bead=.006,lean=-.071*s)
        if olds:
            for j in (-1,0,1):
                _rear_lens(q,s,x-j*.004,y+j*.078,.085,.061,r=.008,d=.037,
                           lean=-.074,rim=.003)
        else:
            _rear_lens(q,s,x,y,.082,.133,r=.015,d=.037,lean=-.066,rim=.004)
            _rear_panel(q,'Nickel',s*(x+.007),y-.117,.105,.061,.006,.019,base=-.024)
            for j in range(5):
                _rear_rule(q,s*(x-.048),s*(x+.066),y-.093-j*.012,.022,'Chrome',.0045)
            _rear_disc(q.blade(s*hw*.756,q.b-.012,.01),.035,clear=True)
        _rear_anchor(s,q.point(s*x,y,.039))


def _catalina_tail(q):
    # Three stacked lights turn around a sharp quarter peak above the bumper.
    # A short second run on the side follows the shape of each lens.
    x,y = hw*.865,q.lamp
    for s in (-1,1):
        _rear_panel(q,'Polish',s*x,y,.114,.231,.011,.025,base=-.032,
                    trim='Chrome',bead=.007,lean=-s*.039)
        for j in (-1,0,1):
            at = y+j*.073
            _rear_lens(q,s,x-.003*j,at,.090,.055,d=.039,r=.005,rim=.0025)
            def run(v):
                p = q.point(s*(x+.044-.003*j),at+v,.039)
                b = sidepos(s,q.z-.032,at+v,.009)
                c = V((s*(abs(b.x)+.011),p.y,p.z-.013))
                return [p.lerp(c,t).lerp(c.lerp(b,t),t) for t in rng(0,1,12)]
            grid('Brake',[run(v) for v in rng(-.028,.028,5)],X*s+Z)
            for v in (-.031,.031):pipe('Polish',run(v),.005,7)
        _rear_anchor(s,q.point(s*x,y,.04))
    with group('Trunk'):
        _rear_panel(q,'Alloy',0,q.bottom+.045,q.cut*2-.008,.041,.007,.011,
                    trim='Chrome',bead=.004)
        _rear_name(q,'PONTIAC',0,q.bottom+.045,.584,.024,.015,'Iron')
        _rear_lock(q,0,q.bottom+.089)


def _starliner_tail(q):
    # The long curved trunk finishes between slender fins. Each fin carries
    # a small lower reflector below the main upright red lens.
    x,y = hw*.84,q.lamp
    for s in (-1,1):
        _rear_panel(q,'Polish',s*x,y,.112,.251,.037,.037,
                    base=-.044,trim='Chrome',bead=.007,taper=-.033,lean=.04*s)
        _rear_lens(q,s,x,y,.081,.22,d=.052,r=.026,lean=.039,rim=.003)
        p = q.point(s*x,y-.069,.053)
        cyl('Ruby',p,Z,.025,.009,24,.003)
        torus('Brake',p+Z*.006,Z,.019,.003,22,5)
        p = q.point(s*x,y+.009,.054)
        cyl('Chrome',p,Z,.015,.008,18,.002)
        cyl('Black',p+Z*.005,Z,.011,.005,16)
        hose('Chrome',[q.point(s*x,y+.118,.031),q.wing_cap(s,.315,.572)+Y*.004,
                       corner(s,q.z-.085,.409)+Y*.004,
                       corner(s,q.z-.375,.409)+Y*.003],.005)
        _rear_anchor(s,q.point(s*x,y,.054))
    with group('Trunk'):
        p = q.point(0,q.h-.093,.008)
        for s in (-1,1):
            hose('Polish',[p+V((0,-.014,.004)),p+V((.038*s,.009,.001)),
                           p+V((.092*s,.027,-.004))],.006)
        ball('Gold',p+Y*.014,(.012,.021,.009),12,6)
        _rear_lock(q,0,q.h-.176)
        _rear_panel(q,'Black',0,q.bottom+.06,.505,.044,.011,.01,
                    trim='Chrome',bead=.004,taper=-.063)
        _rear_name(q,'STUDEBAKER',0,q.bottom+.06,.444,.021,.014)


def _rambler_tail(q):
    for s in (-1,1):
        p = q.point(s*hw*.808,q.lamp,.019)
        _rear_disc(p,.076)
        _rear_anchor(s,p+Z*.02)
        _rear_disc(q.point(s*hw*.681,q.lamp,.012),.036,clear=True)
        _rear_rule(q,s*(q.cut+.013),s*hw*.9,q.h-.11,.007,'Polish',.005)
        # Rolled tip of the low rear fin above the circular lamp.
        hose('Chrome',[q.wing_cap(s,.569,.614)+Z*.005,
                       corner(s,q.z-.125,.197)+Y*.004,
                       corner(s,q.z-.553,.211)+Y*.003],.0055)
    with group('Trunk'):
        _rear_rule(q,-q.cut+.009,q.cut-.009,q.h-.11,.007,'Polish',.005)
        _rear_rule(q,-.146,.146,q.lamp+.036,.026,'Chrome',.009)
        _rear_name(q,'RAMBLER',0,q.lamp+.058,.228,.027,.009,'Iron')
        _rear_name(q,'440',q.cut-.162,q.lamp-.013,.141,.024,.009,'Iron')
        _rear_lock(q,0,q.lamp-.006)


def _signet_tail(q):
    y = q.lamp+.022
    for s in (-1,1):
        x = hw*.835
        _rear_panel(q,'Polish',s*x,y,.087,.179,.025,.021,base=-.034,
                    trim='Chrome',bead=.006,taper=-.154)
        _rear_lens(q,s,x,y,.053,.145,d=.039,taper=-.14,r=.014,rim=.003)
        _rear_anchor(s,q.point(s*x,y,.041))
        _rear_disc(q.point(s*x,q.h-.279,.022),.048,clear=True)
    b = q.bottom-.037
    _rear_panel(q,'Alloy',0,b,hw*1.525,.059,.008,.014,trim='Chrome',bead=.006)
    _rear_lock(q,0,b,.023)
    with group('Trunk'):
        _rear_cap(q,q.bottom+.072,.056,'Blue',.017)
        p = q.point(0,q.bottom+.072,.037)
        for s in (-1,1):
            line('Polish',p-Y*.041,p+V((s*.03,.032,0)),.0045)
        _rear_name(q,'SIGNET',q.cut-.165,q.bottom+.07,.171,.021,.005,italic=True)


def _big_chevy(q):
    """The 1962 Biscayne has two red lamps per side. The 1964 Impala
    adds one housing and puts the reverse light in each center lens."""
    impala = model=='impala'
    y = q.lamp
    centers = (.437,.611,.785) if impala else (.615,.811)
    r = .061 if impala else .063
    w = hw*.871
    if impala:
        # The ribbed trunk garnish runs round the two outboard housings.
        # The end castings stay on the quarter when the deck lid opens.
        h = q.bottom+.043
        with group('Trunk'):
            _rear_panel(q,'Alloy',0,h,2*q.cut-.009,.075,.007,.011,trim='Chrome',bead=.004)
            for i in (-1,1):
                _rear_rule(q,-q.cut+.005,q.cut-.005,h+i*.025,.014,'Polish',.003)
            _rear_name(q,'CHEVROLET',0,h,.746,.023,.016,'Iron')
        for s in (-1,1):
            x = w+.027
            _rear_panel(q,'Paint',s*x,y+.016,.056,.214,.019,.01,base=-.04)
            for j,mat in enumerate(('Chrome','Alloy','Polish','Alloy','Chrome')):
                a = w+.013*j
                b = h-.031+.015*j
                pts = [q.point(s*x,b,.016) for x in rng(q.cut+.009,a-.049,5)]
                pts += [q.point(s*(a-.049+.049*sin(t)),b-.049*(1-cos(t)),.016)
                        for t in rng(0,pi/2,7)[1:]]
                pts += [q.point(s*a,v,.016) for v in rng(b-.049,q.edge+.005,9)[1:]]
                pipe(mat,pts,.0081,7)
        p = q.point(0,y+.026,.015)
        for s in (-1,1):
            points = [p+V((s*a,b,-a*a*.019)) for a,b in
                      ((0,.019),(.299,.021),(.253,.002),(.189,-.003),
                       (.164,-.015),(0,-.015))]
            plate('Chrome',points,Z)
            pipe('Chrome',points,.0029,6,True)
            line('Red',p+V((0,-.008,.003)),p+V((s*.17,-.008,.003)),.005,6)
        _rear_chevrolet(p+Z*.005,.793)
        _rear_lock(q,0,y-.032)
    else:
        # The horizontal recess peaks at the center of the 1962 rear panel.
        for s in (-1,1):
            for sign in (-1,1):
                _rear_rule(q,s*.517,s*hw*.87,y+sign*.081,.006,'Paint',.011)
                pts = [q.point(s*x,y+sign*.081-.025*(1-x/.517),.006)
                       for x in rng(0,.517,9)]
                pipe('Paint',pts,.009,7)
            _rear_lens(q,s,.622,q.b-.021,.115,.051,r=.007,clear=True,blade=True,d=.013)
        _rear_name(q,'CHEVROLET',0,y+.008,.523,.027,.008)
        _rear_lock(q,0,y-.039)
        with group('Trunk'):
            _rear_chevrolet(q.point(0,q.bottom+.041,.01),.974)
    for s in (-1,1):
        for i,frac in enumerate(centers):
            p = q.point(s*frac*hw,y,.018)
            if not impala:
                lathe('Paint',p,Z,[(-.066,r*1.38),(-.011,r*1.271),(.002,r*1.173)],32)
            _rear_disc(p,r,core=impala and i==1)
            torus('Chrome',p+Z*.015,Z,r*.692,.0038,30,6)
            if impala:
                for sign in (-1,1):
                    line('Chrome',p+X*sign*r*.691+Z*.012,p+X*sign*r*1.106+Z*.006,.0029,6)
        _rear_anchor(s,q.point(s*centers[-1]*hw,y,.046))
        for i in range(6):
            _rear_rule(q,s*.197,s*(.531 if impala else .401),q.b-.064+.017*i,.004,
                       'Chrome' if i%2==0 else 'Nickel',.007,blade=True)


def _chevelle_tail(q):
    y = q.lamp
    with group('Trunk'):
        _rear_panel(q,'Black',0,y,q.cut*2-.013,.122,.009,.009,
                    trim='Polish',bead=.007)
        for sign in (-1,1):
            _rear_rule(q,-q.cut+.012,q.cut-.012,y+sign*.05,.011,'Chrome',.0027)
        _rear_name(q,'CHEVELLE',0,y-.006,.675,.027,.014)
        _rear_rule(q,-.338,.339,y-.022,.014,'Polish',.002)
        _rear_name(q,'SS',q.cut-.102,y+.009,.086,.036,.015,'Chrome',italic=True)
        _rear_name(q,'396',q.cut-.102,y-.023,.082,.016,.015,'Chrome')
        _rear_lock(q,0,y+.036,.017)
    for s in (-1,1):
        start = q.cut+.014
        stop = hw*.889
        x = (start+stop)/2
        _rear_panel(q,'Polish',s*x,y,stop-start,.131,.027,.018,base=-.037,
                    trim='Chrome',bead=.0075,rise=-.027*s)
        _rear_panel(q,'Shadow',s*x,y,stop-start-.026,.087,.018,.026,rise=-.027*s)
        # The red and clear castings have separate bezels on the same slope.
        _rear_lens(q,s,x+.030,y-.001,stop-start-.101,.063,r=.009,d=.038,rim=.0025,rise=-.027)
        _rear_lens(q,s,start+.046,y+.002,.044,.063,d=.038,r=.009,rim=.0025,rise=-.027,clear=True)
        _rear_anchor(s,q.point(s*(x+.030),y,.04))


def _comet_tail(q):
    y = q.lamp
    with group('Trunk'):
        _rear_name(q,'COMET',0,q.h-.073,.811,.030,.011)
        _rear_lock(q,0,q.bottom+.032)
        _rear_rule(q,-q.cut+.007,q.cut-.007,q.h-.104,.004,'Paint',.005)
    w = hw*.924
    _rear_panel(q,'Black',0,y,2*w,.103,.009,.011,base=-.032,trim='Polish')
    for s in (-1,1):
        x = hw*.749
        _rear_panel(q,'Brake',s*x,y,.226,.079,.008,.019,trim='Ruby',bead=.003)
        _rear_panel(q,'Lens',s*(x+.142),y,.04,.080,.006,.02)
        _rear_panel(q,'Iron',s*.044,y,.079,.095,.004,.024)
        for i in (-1.5,-.5,.5,1.5):
            _rear_rule(q,s*.096,s*w,y+i*.031,.029,'Chrome',.0061,bridge=True)
            _rear_rule(q,0,s*.082,y+i*.032,.028,'Chrome',.0053)
        for aa in (.091,x-.121,x+.119):
            line('Polish',q.point(s*aa,y-.05,.026),q.point(s*aa,y+.05,.026),.0045,6)
        _rear_anchor(s,q.point(s*x,y,.026))


def _early_mopars(q):
    dodge = model=='d330'
    y = q.lamp
    x = hw*(.642 if dodge else .724)
    w = .380 if dodge else .282
    for s in (-1,1):
        # Single low light on the 330, wider stepped bezel on the Savoy.
        _rear_panel(q,'Polish',s*x,y,w+.052,.113 if dodge else .158,.025,
                    .012,base=-.039,trim='Chrome',bead=.007)
        _rear_panel(q,'Black',s*x,y,w+.033,.097 if dodge else .137,.02,.017,
                    trim='Nickel',bead=.003)
        _rear_lens(q,s,x,y,w,.052 if dodge else .084,d=.032,r=.014,rim=.004)
        for sign in (-1,1):
            _rear_rule(q,s*x-w*.446,s*x+w*.446,y+sign*.016,.034,'Ruby',.002)
        if not dodge:
            _rear_panel(q,'Ruby',s*x,y,.148,.019,.004,.036,trim='Brake',bead=.003)
            for j in (-1,1):
                u = s*x+j*.079
                line('Brake',q.point(u,y-.045,.033),q.point(u,y+.046,.033),.004,6)
            _rear_rule(q,s*(q.cut+.009),s*hw*.913,q.bottom+.021,.012,'Polish',.008)
        _rear_anchor(s,q.point(s*x,y,.036))
    with group('Trunk'):
        if dodge:
            p = q.point(0,q.bottom+.061,.013)
            for j in range(3):
                a = R('Z',j*pi*2/3)
                points = [p+a@V((x,y,0)) for x,y in ((-.022,.009),(0,.051),(.022,.009),(-.009,0))]
                pipe('Chrome',points,.0036,6,True)
                line('Nickel',points[-1]-Z*.019,points[-1],.0023,5)
            _rear_lock(q,0,q.bottom+.045,.018)
            _rear_name(q,'DODGE',q.cut-.184,q.bottom+.054,.292,.032,.012,italic=True)
        else:
            _rear_rule(q,-q.cut+.007,q.cut-.007,q.bottom+.021,.012,'Polish',.008)
            _rear_name(q,'PLYMOUTH',0,q.bottom+.069,1.058,.027,.008)
            _rear_lock(q,0,q.bottom+.021,.023)


def _roadrunner_tail(q):
    """A bright central molding passes between two red reflector strips.
    Only the short U-shaped outer light at each end is wired for braking."""
    y = q.lamp
    with group('Trunk'):
        _rear_panel(q,'Shadow',0,y,2*q.cut-.013,.176,.005,.007,trim='Polish',bead=.006)
        _rear_panel(q,'Reflector',0,y,2*q.cut-.015,.122,.005,.012,trim='Reflector',bead=.003)
        _rear_panel(q,'Nickel',0,y,2*q.cut-.012,.063,.006,.018,trim='Chrome',bead=.006)
        _rear_name(q,'PLYMOUTH',0,y,.98,.026,.023,'Shadow')
        _rear_panel(q,'Black',0,y-.061,.178,.034,.004,.017,trim='Polish',bead=.002)
        _rear_name(q,'ROADRUNNER',0,y-.061,.15,.012,.022,italic=True)
        _rear_lock(q,0,y-.095,.014)
    for s in (-1,1):
        inner,outer_x = q.cut+.014,hw*.871
        x = .5*(inner+outer_x)
        w = outer_x-inner
        _rear_panel(q,'Black',s*x,y,w+.006,.186,.037,.01,base=-.033,
                    trim='Polish',bead=.006,lean=s*.049)
        _rear_panel(q,'Brake',s*x,y,w-.009,.127,.027,.02,trim='Ruby',bead=.003,lean=s*.049)
        for j in (-1,1):
            _rear_rule(q,s*inner,s*(outer_x-.031),y+j*.065,.022,'Ruby',.0017)
        _rear_panel(q,'Shadow',s*(inner+.067),y,.128,.073,.015,.024)
        _rear_lens(q,s,inner+.057,y,.103,.042,r=.009,d=.036,clear=True,rim=.004)
        _rear_anchor(s,q.point(s*(outer_x-.044),y,.025))


def _gtx_tail(q):
    y = q.lamp
    def rails(a,b,bridge=False):
        for i in (-1,1):
            for j in range(4):
                _rear_rule(q,a,b,y+i*(.049+j*.014),.025,'Chrome',.003,bridge=bridge)
    with group('Trunk'):
        _rear_panel(q,'Red',0,y,2*q.cut-.012,.181,.008,.013,trim='Polish',bead=.005)
        _rear_panel(q,'Alloy',0,y,2*q.cut-.01,.093,.009,.016)
        rails(-q.cut+.007,q.cut-.007)
        _rear_name(q,'PLYMOUTH',0,y,.887,.021,.021,'Iron')
        # The clear reverse lights are in the opening panel on a 1967 GTX.
        for s in (-1,1):
            _rear_lens(q,s,q.cut-.072,y,.099,.068,clear=True,d=.025,r=.006,rim=.003)
        _rear_name(q,'GTX',q.cut-.115,y+.119,.091,.022,.01,italic=True)
        _rear_lock(q,0,y-.086,.028)
    for s in (-1,1):
        start,end = q.cut+.014,hw*.916
        x = .5*(start+end)
        _rear_panel(q,'Polish',s*x,y,end-start,.188,.016,.009,base=-.031,
                    trim='Chrome',bead=.005)
        _rear_panel(q,'Brake',s*x,y,end-start-.009,.178,.011,.018,
                    trim='Ruby',bead=.002)
        for j in (-1,1):
            _rear_rule(q,s*(x-.036),s*(x+.036),y+j*.02,.019,'Ruby',.0014)
        rails(s*start,s*end,bridge=True)
        _rear_anchor(s,q.point(s*x,y,.025))


def _coronet_tail(q):
    y = q.lamp
    def grille(a,b,count):
        for x in rng(a,b,count-1):
            center = q.point(x,y,.021)
            pipe('Nickel',[q.point(x,y-.056,.006),q.point(x,y-.054,.016),
                           center+Z*.003,q.point(x,y+.054,.016),q.point(x,y+.056,.006)],.0019,5)
    with group('Trunk'):
        _rear_panel(q,'Black',0,y,2*q.cut-.014,.124,.006,.009,trim='Chrome',bead=.006)
        grille(-q.cut+.01,q.cut-.01,87)
        _rear_name(q,'DODGE',0,y+.097,.573,.027,.009)
        _rear_lock(q,0,y-.099)
        x = q.cut-.139
        _rear_panel(q,'Black',x,y,.177,.062,.011,.029,base=.006)
        _rear_name(q,'R/T',x,y,.147,.053,.035,'Red',italic=True)
    for s in (-1,1):
        start,end = q.cut+.014,hw*.917
        x = .5*(start+end)
        _rear_panel(q,'Black',s*x,y,end-start,.126,.018,.008,base=-.041,trim='Chrome',bead=.006)
        _rear_panel(q,'Brake',s*x,y,end-start-.019,.098,.012,.014,trim='Ruby',bead=.002)
        grille(s*(start+.007),s*(end-.008),15)
        _rear_anchor(s,q.point(s*x,y,.027))
        _rear_lens(q,s,.265,q.b-.007,.052,.089,blade=True,d=.012,
                   clear=True,r=.007,rim=.005)


def _barracuda_tail(q):
    # The wide central reflector opens with the deck. The plated surround
    # returns around the two small stop lamps on the fixed end castings.
    y = q.lamp
    with group('Trunk'):
        _rear_panel(q,'Alloy',0,y,2*q.cut-.015,.181,.005,.012,trim='Chrome',bead=.006)
        _rear_panel(q,'Reflector',0,y,2*q.cut-.012,.085,.006,.019,trim='Polish',bead=.005)
        _rear_lock(q,0,y-.018,.027)
        _rear_name(q,'BARRACUDA',q.cut-.187,y,.225,.026,.024,italic=True)
        _rear_rule(q,q.cut-.316,q.cut-.072,y-.018,.024,'Chrome',.0023)
    for s in (-1,1):
        start,end = q.cut+.014,hw*.877
        x = .5*(start+end)
        _rear_panel(q,'Alloy',s*x,y,end-start,.181,.029,.013,base=-.034,
                    trim='Chrome',bead=.007)
        _rear_lens(q,s,x-.005,y,end-start-.021,.083,d=.029,r=.014,rim=.005)
        _rear_anchor(s,q.point(s*(x-.009),y,.03))


def _riviera_tail(q):
    # The 1965 lamps moved down into the bumper. The script and three
    # diagonal shields remain on the metal above, below the short lid.
    y = q.lamp
    for s in (-1,1):
        start,end = .226,hw*.795
        w = end-start
        x = (start+end)*.5
        _rear_panel(q,'Shadow',s*x,y,w+.022,.086,.014,.004,base=-.024,
                    trim='Chrome',bead=.006,blade=True)
        _rear_panel(q,'Brake',s*(x+w/14),y,w*6/7-.006,.051,.007,.009,blade=True)
        _rear_panel(q,'Lens',s*(start+w/14),y,w/7-.006,.051,.004,.009,blade=True)
        for xx in rng(start,end,7):
            p = q.blade(s*xx,y,.015)
            line('Polish',p-Y*.037,p+Y*.037,.0034,6)
        for dy in (-.033,0,.033):
            _rear_rule(q,s*start,s*end,y+dy,.0165,'Chrome',.0031,blade=True,bridge=True)
        _rear_anchor(s,q.blade(s*(x+w/14),y,.017))
        p = q.blade(s*.211,q.b,.013)
        box('Chrome',p,(.021,.191,.04),.006)
    y = .5*(q.bottom+q.edge)
    for j,col in enumerate(('Red','Alloy','Blue')):
        p = q.point((j-1)*.018,y+(j-1)*.011,.009)
        pts = [p+V((x,v,0)) for x,v in ((-.011,.026),(.011,.026),(.009,-.014),(0,-.026),(-.009,-.014))]
        plate(col,pts,Z)
        cyl('Nickel',p-Z*.005,Z,.006,.014,12)
        pipe('Chrome',pts,.0034,6,True)
        line('Polish',p+V((-.009,.017,.003)),p+V((.009,-.004,.003)),.0024,5)
    _rear_name(q,'RIVIERA',q.cut-.137,y,.153,.025,.009,italic=True)


def _grand_prix_tail(q):
    y = q.lamp
    with group('Trunk'):
        _rear_lock(q,0,q.bottom+.104)
        _rear_name(q,'GRAND',-.087,q.bottom+.032,.171,.021,.009)
        _rear_name(q,'PRIX',.099,q.bottom+.032,.141,.021,.009)
    # A deep, bright two-step bumper frames each bank of five lenses.
    for s in (-1,1):
        a,b = .287,hw*.839
        x,w = (a+b)*.5,b-a
        _rear_panel(q,'Polish',s*x,y,w+.054,.146,.024,.009,base=-.036,
                    trim='Chrome',bead=.009,blade=True)
        _rear_panel(q,'Shadow',s*x,y,w+.017,.098,.012,.012,
                    trim='Chrome',bead=.004,blade=True)
        _rear_panel(q,'Brake',s*x,y,w,.068,.005,.016,trim='Ruby',bead=.0017,blade=True)
        for xx in rng(a,b,5)[1:-1]:
            p = q.blade(s*xx,y,.018)
            line('Chrome',p-Y*.038,p+Y*.038,.0038,6)
        _rear_panel(q,'Ruby',s*x,y,w*.186,.067,.004,.018,blade=True)
        _rear_panel(q,'Seal',s*x,y,.047,.033,.005,.022,blade=True)
        _rear_panel(q,'Lens',s*x,y,.044,.029,.004,.024,base=.021,trim='Nickel',bead=.003,blade=True)
        for dy in (-.023,.023):
            _rear_rule(q,s*(a+.006),s*(b-.006),y+dy,.017,'Ruby',.001,blade=True)
        _rear_anchor(s,q.blade(s*x,y,.026))
        p = q.blade(s*.226,q.b,.01)
        box('Chrome',p,(.037,.215,.031),.01)


def _gs_tail(q):
    y = q.lamp
    with group('Trunk'):
        b = q.bottom+.026
        _rear_panel(q,'Black',0,b,.279,.042,.006,.009,trim='Polish',bead=.004)
        _rear_name(q,'GS',-.061,b,.063,.027,.015,'Red',italic=True)
        _rear_name(q,'400',.049,b,.098,.027,.015,italic=True)
        _rear_lock(q,0,b+.048)
    for s in (-1,1):
        a,b = .278,hw*.854
        x,w = (a+b)*.5,b-a
        _rear_panel(q,'Black',s*x,y,w+.036,.101,.023,.005,base=-.027,
                    trim='Polish',bead=.006,taper=.046,blade=True)
        _rear_panel(q,'Brake',s*x,y,w,.063,.014,.012,
                    trim='Ruby',bead=.002,taper=.028,blade=True)
        _rear_panel(q,'Lens',s*(a+.067),y,.078,.048,.009,.019,base=.016,
                    trim='Nickel',bead=.004,blade=True)
        for dy in (-.019,.019):
            _rear_rule(q,s*(a+.115),s*(b-.012),y+dy,.014,'Ruby',.0014,blade=True)
        for lo,hi in ((a-.005,a+.024),(b+.005,a+.110)):
            pts=[q.blade(s*lo,y,.003)]
            pts.extend(q.blade(s*xx,y,.020) for xx in rng(lo,hi,12))
            pipe('Polish',pts,.0032,7)
        _rear_anchor(s,q.blade(s*(x+.063),y,.018))
        screw('Polish',q.blade(s*.54,q.b-.055,-.004),Z,.009,.005)


def _rear_wrap(q,s,y,t0,length,h):
    """Roll a chromed lens around the fixed end casting and onto the side."""
    def point(u,v,d):
        a = .685
        yy = y+v
        if u<a:
            t = lerp(t0,1,u/a)
            p = q.wing_face(s,yy,t)
            n = (Z*cos(pi*t/2)+s*X*sin(pi*t/2))
            return p+n*d
        return sidepos(s,q.z-length*(u-a)/(1-a),yy,d)
    def run(v,d,k=0):
        return [point(u,v*(1-.271*(2*u-1)**8),d) for u in rng(k,1-k,24)]
    for mat,height,d,k in (('Seal',h+.029,.004,0),('Polish',h+.023,.007,.01),('Brake',h,.013,.045)):
        rows = [run(v,d,k) for v in rng(-height*.5,height*.5,7)]
        grid(mat,rows,X*s+Z)
        for j in (-1,0):
            edge = [r[j] for r in rows]
            if mat!='Seal':
                pipe('Ruby' if mat=='Brake' else 'Chrome',edge,.0028,6)
                pipe('Ruby' if mat=='Brake' else 'Chrome',rows[j],.0028,6)
            if mat=='Polish':
                grid('Polish',[rows[j],run(height*(.5 if j else -.5),-.003,k)],Y*(1 if j else -1))
    for dy in (-h*.249,0,h*.249):
        pipe('Ruby',run(dy,.014,.068),.0011,5)
    return point(.253,0,.017)


def _amc_tail(q):
    amx = model=='amx'
    y = q.lamp-.007
    x = hw*.489
    end = hw*.789
    _rear_panel(q,'Shadow',0,y,2*end,.108,.012,.006,trim='Chrome',bead=.004)
    _rear_panel(q,'Reflector',0,y,2*x,.062,.005,.012,trim='Nickel',bead=.003)
    for s in (-1,1):
        _rear_panel(q,'Brake',s*((x+end)/2-.005),y,end-x-.018,.069,.005,.014,
                    trim='Ruby',bead=.0024)
        for dy in (-.017,.017):
            _rear_rule(q,s*(x+.126),s*(end-.012),y+dy,.015,'Ruby',.0012)
        _rear_panel(q,'Seal',s*(x+.067),y,.085,.046,.005,.018)
        _rear_panel(q,'Lens',s*(x+.067),y,.082,.043,.004,.021,base=.017,trim='Polish',bead=.003)
        torus('Alloy',q.point(s*(x+.067),y,.019),Z,.018,.002,16,5)
        _rear_wrap(q,s,y,.091,.034 if amx else .068,.061)
        _rear_anchor(s,q.point(s*(.5*(x+end)+.039),y,.021))
    _rear_name(q,'AMX' if amx else 'JAVELIN',0,y,.214,.028,.019,
               'Black' if amx else 'Chrome',italic=not amx)
    if amx:
        _rear_panel(q,'Black',0,q.b+.039,q.beam*1.816,.047,.011,.008,
                    trim='Polish',bead=.004,blade=True)
    else:
        _rear_rule(q,-.094,.081,y-.017,.014,'Chrome',.0023)
    with group('Trunk'):
        _rear_lock(q,0,q.bottom+.055)


def _cougar_tail(q):
    y = q.lamp
    with group('Trunk'):
        _rear_panel(q,'Black',0,q.bottom+.026,.092,.038,.008,.009,trim='Chrome',bead=.004)
        _rear_name(q,'COUGAR',0,q.bottom+.026,.074,.011,.012)
        _rear_name(q,'MERCURY',q.cut-.122,q.bottom+.03,.16,.021,.006,italic=True)
    for s in (-1,1):
        start,end = .193,hw*.855
        x,w = .5*(start+end),end-start
        _rear_panel(q,'Black',s*x,y,w+.046,.188,.036,.007,base=-.036,
                    trim='Polish',bead=.006,taper=-.032)
        _rear_panel(q,'Brake',s*x,y,w,.092,.020,.013,trim='Ruby',bead=.0024)
        for dy in (-.039,-.015,.015,.039):
            _rear_rule(q,s*(start+.009),s*(end-.009),y+dy,.015,'Ruby',.0013)
        for xx in rng(start+.014,end-.014,22):
            pipe('Polish',[q.point(s*xx,y+dy,.021*cos(17*dy)+.007)
                           for dy in rng(-.087,.087,8)],.0040,6)
        _rear_anchor(s,q.point(s*x,y,.03))
        _rear_disc(q.point(s*hw*.703,.402,.007),.046,clear=True,
                   axis=V((s*.026,-.312,1)))
        # Sweep the upper rail upward from the raised bumper tip.
        pts = [q.point(s*a,y+.092,.014) for a in rng(0,end-.042,15)]
        pts.extend(q.point(s*(end-.042+.084*sin(t)),y+.009+.083*cos(t),.014)
                   for t in rng(0,pi/2,8)[1:])
        pipe('Chrome',pts,.008,7)


def _torino_tail(q):
    y = q.lamp
    x = hw*.759
    _rear_panel(q,'Nickel',0,y,2*x,.032,.008,.01,trim='Chrome',bead=.006)
    _rear_cap(q,y,.072,'Nickel',.022)
    _rear_name(q,'GT',0,y,.064,.025,.044,'Red',italic=True)
    for s in (-1,1):
        _rear_panel(q,'Black',s*x,y,.229,.213,.028,.018,base=-.032,
                    trim='Chrome',bead=.007)
        for i in (-1,0,1):
            # The SportsRoof has a horizontal clear cell between red lenses.
            taper = -.099*i
            _rear_lens(q,s,x,y+.064*i,.188 if i else .194,.041,
                       r=.006,d=.032,clear=i==0,rim=.003,taper=taper)
        _rear_anchor(s,q.point(s*x,y,.033))
        pts = [q.point(s*a,y+.111,.011) for a in rng(0,x+.075,15)]
        pts.extend(q.point(s*(x+.075+.054*sin(t)),y+.057+.054*cos(t),.011)
                   for t in rng(0,pi/2,7)[1:])
        pts += [q.point(s*(x+.129),v,.011) for v in rng(y+.057,q.edge,8)[1:]]
        pipe('Chrome',pts,.007,7)
    _rear_lock(q,0,y+.074,.014)
    _rear_name(q,'FORD',0,y+.091,.788,.023,.012)


def _cyclone_tail(q):
    y = q.lamp
    start,end = hw*.517,hw*.879
    x = .5*(start+end)
    _rear_panel(q,'Black',0,y,2*start,.146,.012,.009,trim='Chrome',bead=.005)
    _rear_name(q,'MERCURY',0,y,.742,.023,.018)
    _rear_lock(q,0,y+.087,.014)
    for s in (-1,1):
        _rear_panel(q,'Polish',s*x,y,end-start,.156,.024,.013,
                    base=-.029,trim='Chrome',bead=.006)
        _rear_panel(q,'Brake',s*x,y,end-start-.023,.099,.011,.019,trim='Ruby',bead=.002)
        _rear_panel(q,'Lens',s*(start+.056),y,.058,.068,.005,.028,base=.0203,trim='Polish',bead=.005)
        for sign in (-1,1):
            _rear_rule(q,0,s*start,y+sign*.046,.027,'Chrome',.0036)
            _rear_rule(q,s*start,s*(end-.004),y+sign*.046,.027,'Chrome',.0036,bridge=True)
            _rear_rule(q,0,s*(end-.021),y+sign*.069,.019,'Polish',.003)
        _rear_anchor(s,q.point(s*(x+.049),y,.022))


def _avanti_tail(q):
    y = q.lamp
    with group('Trunk'):
        # The outboard stop light wraps the fixed fender. The adjacent
        # reverse lamp and slanted script belong to the opening lid.
        _rear_name(q,'STUDEBAKER',.211,y,.286,.024,.01,italic=True)
        _rear_rule(q,.074,.353,y-.016,.009,'Chrome',.0021)
        for s in (-1,1):
            x = q.cut-.118
            _rear_lens(q,s,x,y,.119,.068,clear=True,r=.005,d=.019,lean=.233,rim=.006)
            torus('Alloy',q.point(s*x,y,.021),Z,.021,.0028,18,6)
    for s in (-1,1):
        _rear_anchor(s,_rear_wrap(q,s,y,.08,.085,.059))
        p = q.blade(s*.579,q.b-.018,-.019)
        # The bumper guards turn back under the car.
        a = R('X',.477)
        box('Chrome',p+a@V((0,-.104,0)),(.077,.223,.072),.014,a,.014)
        box('Black',p+a@V((0,-.108,.035)),(.027,.196,.011),.004,a,.006)
        _rear_rule(q,0,s*.707,q.b-.012,.004,'Iron',.003,blade=True)


# The trunk floor is part of the body. The axle, dampers, exhaust and road
# wheels stay on the chassis, so allow for the 38.1 mm suspension option.
_WELL_BASE = .503
_WELL_DROP = .0381


def _well_height(x,z):
    # Gear.Scale uses the nominal wheelbase and tire diameter in running_gear.
    # The raised forward section covers the differential and both pipe bends.
    axle = (z-Zr)*2.80/B
    rise = .525*T/.7+_WELL_DROP+.026
    base = lerp(rise,_WELL_BASE,smooth((axle-.117)/.211))
    # Keep the lip inside the inboard wheel face, including the wider slicks.
    # The shock tower is slightly aft of the axle, under the round shoulder.
    radius = T*.5+.029
    arch = T*.5+_WELL_DROP+.009+sqrt(max(0,radius**2-(z-Zr)**2))
    # Also clear the painted inner arch and its dark splash shield.
    cover = T*.5+sqrt(max(0,(T*.5+.057)**2-(z-Zr)**2))
    arch = max(arch,cover+.014,arc(z)+.017)
    if model=='mustang':
        base += .048*smooth((.411-axle)/.23)*smooth((.327-abs(x))/.147)
    wall = min(.507,.542*hw/.94)
    turn = smooth((abs(x)-wall+.103)/.103)
    return lerp(base,max(arch,base),sin(turn*pi*.5))


def _well_spare(zlid,limit):
    # The C2 has carpeted storage over a separate underbody spare carrier.
    start = max(zlid+.043,Zr+.26*B/2.8)
    end = limit-.068
    if model=='corvette' or end-start<.475:
        return
    pony = model=='mustang'
    r = min(T*.481,(end-start)*.5)
    h = min(.09,r*.286)
    p = V((.306 if pony else -.105,0,lerp(start+r,end-r,.65)))
    # On the Mustang the spare leans up against the right wheel housing.
    rot = R('X',.165 if pony else 0)
    n = rot@Y
    profile = [(-.82,.567),(-.93,.607),(-1,.691),(-1,.756),(-.93,.851),
               (-.74,.96),(-.57,.993),(-.38,1),(.38,1),(.57,.993),
               (.74,.96),(.93,.851),(1,.756),(1,.691),(.93,.607),(.82,.567)]
    # Rest the lower shoulder on the mat, even on cars with a short deck.
    low = [p+rot@V((b*r*cos(t),a*h,b*r*sin(t)))
           for a,b in profile[:8] for t in rng(0,tau,44)[:-1]]
    p.y = max(_well_height(v.x,v.z)-v.y for v in low)+.0015
    lathe('Tyre',p,n,[(a*h,b*r) for a,b in profile],44,caps=False)
    for a in (-.345,0,.345):
        torus('Tread',p+n*h*a,n,r,.0018,44,5)
    for u in (.696,.732,.796):
        torus('Tread',p+n*h*(1 if u<.76 else .985),n,r*u,.0018,44,5)
    for i in range(46):
        a = rot@R('Y',i*tau/46)
        line('Tread',p+a@V((0,h*.940,r*.832)),p+a@V((.019,h*.704,r*.967)),.0024,4)
    rim = [(-.88,.59),(-.81,.616),(-.718,.576),(.732,.576),(.874,.609),
           (.894,.566),(.715,.502),(.168,.482),(.065,.431),(.057,.367),
           (.33,.298),(.364,.202),(.182,.139),(.177,.089)]
    lathe('Nickel' if pony else 'Black',p,n,[(a*h,b*r) for a,b in rim],40)
    torus('Polish',p+n*h*.884,n,r*.591,.0037,40,6)
    if pony:
        lathe('Ivory',p,n,[(h*.990,r*.677),(h*1.013,r*.694),
                           (h*1.013,r*.753),(h*.99,r*.774)],44,caps=False)
        for i in range(5):
            a = rot@R('Y',i*tau/5)
            rows = []
            for t,w,d in ((.119,.038,.32),(.231,.046,.527),(.398,.029,.489),
                          (.477,.038,.514),(.527,.051,.746)):
                rows.append([p+a@V((w*u,h*(d-v),r*t)) for u,v in (
                    (-1,.366),(-.86,.095),(-.71,0),(.71,0),(.86,.095),(1,.366))])
            grid('Chrome',rows,n)
            ball('Shadow',p+a@V((0,h*.552,r*.248)),(.009,.004,.012),10,5,a)
    else:
        for i in range(10):
            a = R('Y',i*tau/10)
            ball('Shadow',p+a@V((0,h*.106,r*.418)),(.026,.006,.012),10,5,a)
            if i%2:
                cyl('Shadow',p+a@V((0,h*.367,r*.249)),Y,.009,.004,12)
    line('Iron',p-n*(p.y-_WELL_BASE+.009),p+n*h*.557,.014,12)
    cyl('Nickel',p+n*h*.40,n,r*.158,.016,18,.003)
    screw('Chrome',p+n*h*.488,n,.013,.013)
    for s in (-1,1):
        line('Nickel',p+n*h*.547,p+rot@V((s*.029,h*.64,s*.012)),.005,6)


def _mustang_mat(ground,a,b):
    # A woven check in four neutral tones. Build shared cells on the actual
    # tub surface so the pattern follows the tunnel and needs no texture.
    for i,shade in enumerate(('b3ada0','8f8b83','605f5a','353434')):
        PALETTE['Mat'+str(i)] = (shade,.025,.88)
    def weave(lo,hi,count):
        step = (hi-lo)/count
        levels = [(0,1),(.14,0),(.386,2),(.455,0),(.542,2),(.61,0),(.861,1)]
        return [(lo+(i+x)*step,c) for i in range(count) for x,c in levels]+[(hi,0)]
    xs = weave(-1,1,18)
    zs = weave(a,b,10)
    points = [[ground(u,z) for u,_ in xs] for z,_ in zs]
    groups = {}
    for j,(z,cv) in enumerate(zs[:-1]):
        for i,(u,cu) in enumerate(xs[:-1]):
            tone = 'Mat'+str(min(3,cu+cv))
            # The mat turns in around the two painted shock towers.
            if abs(u)>.736 and z<Zr+.417:tone = 'Paint'
            verts,faces = groups.setdefault(tone,({},[]))
            faces.append(tuple(verts.setdefault((v,w),len(verts))
                               for v,w in ((j,i),(j+1,i),(j+1,i+1),(j,i+1))))
    for mat,(verts,faces) in groups.items():
        primitive(mat,[points[j][i] for j,i in verts],faces)


def _mustang_striker(q,seat,threshold,us):
    # The deck latch drops into a recessed striker bolted to the rear sill.
    # Place the slot under the loop on the lid, behind the weatherstrip.
    center = q.point(0,q.bottom+.013,-.061)
    rows = []
    for u in us:
        p = threshold(u)
        back = seat(u)
        middle = V((p.x,back.y-.012,center.z))
        recess = Y*.016*smooth((.049-abs(p.x))/.021)
        rows.append([p-Y*.007,p+V((0,.016,.001))-recess,p+V((0,.022,.005))-recess,
                     middle-recess,(back+middle)*.5-recess,back-Y*.001])
    grid('Paint',rows,Y)
    p = V((0,q.bottom-.012,center.z))
    # A broad folded lip frames the black mouth under the latch.
    rings = []
    for w,d,r,h in ((.089,.055,.006,-.013),(.089,.055,.006,0),
                    (.085,.051,.005,.002),(.046,.029,.004,.002),
                    (.043,.026,.003,0),(.043,.026,.003,-.013)):
        rings.append([p+V((x,h,z)) for x,z in rect(w,d,r,4)])
    grid('Nickel',rings,Y,loop=True)
    plate('Black',rings[-1],Y)
    for side in (-1,1):
        screw('Iron',p+X*side*.033+Y*.002,Y,.004,.003)


def _mustang_hinges(trunk,zlid):
    # Nest the stamped hinge leaf inside a fixed curved return. Both share
    # the runtime pivot so the open lid keeps its supports as it lifts.
    for s in (-1,1):
        x = s*crown(zlid)*.78
        pivot = coachwork.pivots['Trunk']+X*x
        def arc(t,off):
            return pivot+V((s*off,-.182*cos(t),.182*sin(t)))
        support = [arc(t,.022) for t in rng(.021,1.103,18)]
        pipe('Paint',support,.0085,7)
        p = support[0]
        box('Iron',p,(.049,.045,.017),.003)
        for j in (-1,1):
            screw('Nickel',p+X*s*j*.014+Z*.008,Z,.005,.004)
        with group('Trunk'):
            leaf = [arc(t,0) for t in rng(.144,1.171,17)]
            pipe('Paint',leaf,.008,7)
            shoe = trunk(x/(crown(leaf[-1].z)-.003),leaf[-1].z)
            box('Iron',shoe-Y*.029,(.031,.019,.064),.004)
            line('Nickel',leaf[-1],shoe-Y*.023,.008,7)
            for j in (-1,1):
                screw('Nickel',shoe-Y*.038+Z*.021*j,-Y,.005,.005)


def luggage_well(trunk,zlid,limit):
    """Build the inner wheel housings, bulkhead, gutters and load floor."""
    q = RearPressing() if model in _REAR_STATIONS else None
    if not q:
        with group('Trunk'):
            RearPressing.inner_lid(trunk,limit)
    # On a narrow tail the liner follows the smaller opening at the latch.
    a,b = zlid+.006,limit-.018
    cut = q.cut if q else crown(limit)-.003
    height = q.bottom if q else {
        '210':.426,'corvette':top(limit)-.021,'buick':.639,
        'merc':.504,'old88':.563,'belair':.466,'custom':.545,'tbird':.632
    }[model]
    def span(z):
        w = crown(z)-.041
        return lerp(w,min(w,cut-.026),smooth((z-b+.182)/.182))
    def shoulder(s,z):
        return V((s*span(z),top(z)-.062,z))
    def ground(u,z):
        x = u*span(z)
        return V((x,_well_height(x,z),z))
    def threshold(u):
        return V((span(b)*u,max(_WELL_BASE+.013,height-.039),b))
    # A closely sampled arc keeps the tub clear of the upper tread. All
    # four walls share their lower edge with the carpeted floor.
    us = rng(-1,1,48)
    zs = rng(a,b,max(14,ceil((b-a)/.026)))
    floor = [[ground(u,z) for u in us] for z in zs]
    if model=='mustang':
        _mustang_mat(ground,a,b)
        _mustang_hinges(trunk,zlid)
    else:
        grid('Cabin',floor,Y)
    grid('Iron',[[p-Y*.007 for p in row] for row in floor],-Y)
    grid('Black',[[p-Y*.007,threshold(u)] for p,u in zip(floor[-1],us)],-Z)
    # The upper portion of the front wall is painted. A fabric-covered
    # partition closes the area above the differential, behind the seat.
    grid('Black',[[p-Y*.007,V((p.x,top(a)-.113,a))] for p in floor[0]],Z)
    def leading(p,u):
        # The rear glass apron stops at Rear + 1 mm. Follow its actual crown
        # up to the seal instead of leaving a slit over the bulkhead.
        z = Rear+.001
        cowl = V((u*crown(z),top(z)+.036*(1-u*u),z))
        return [V((p.x,top(a)-.114,a)),V((p.x,top(a)-.097,a+.004)),
                V((p.x,top(a)-.075,a+.004)),V((p.x,top(a)-.062,a)),
                cowl-Y*.041-Z*.008,cowl-Y*.017-Z*.002,cowl-Y*.004]
    flange = [leading(p,u) for p,u in zip(floor[0],us)]
    grid('Paint',flange,Z)
    pipe('Seal',[r[-1]+Z*.001 for r in flange],.0039,7)
    pipe('Black',[r[2]+Y*.002 for r in flange],.004,6)
    for s in (-1,1):
        cap = flange[0 if s<0 else -1]
        plate('Black',[cap[3],cap[4],cap[5],cap[6],trunk(s,a)-Y*.031],-s*X)
        edge = [r[0 if s<0 else -1] for r in floor]
        grid('Belt',[[p-Y*.007,shoulder(s,z)] for p,z in zip(edge,zs)],-X*s)
        # Fold in the gutter, then turn back up under the outer quarter.
        grid('Paint',[[shoulder(s,z),shoulder(s,z)+V((s*.009,.009,0)),
                       trunk(s,z)+V((-.012*s,-.047,0)),
                       trunk(s,z)+V((s*.011,-.039,0)),
                       trunk(s,z)+V((s*.015,-.024,0))] for z in zs],Y)
        pipe('Seal',[shoulder(s,z)+V((s*.012,.017,0)) for z in zs],.008,7)
        pipe('Black',[p+Y*.003 for p in edge],.007,6)
    # Fill the space between the inner box and the curved jambs. The
    # weatherstrip and these returns share the fixed side of the opening.
    if q:
        x = q.cut+q.gap
        base = q.bottom-q.gap
        def seat(u):
            return q.point((x-.014)*u,base,-.029)
        if model=='mustang':
            _mustang_striker(q,seat,threshold,us)
        else:
            grid('Black',[[threshold(u),seat(u)] for u in us],Y)
        for s in (-1,1):
            edge = [q.lip(s,t)+X*s*q.gap for t in rng(0,1,10)]
            if q.bottom<q.turn-.001:
                edge += [q.point(s*x,y) for y in rng(q.turn,q.bottom,13)[1:]]
            edge = [p-X*s*.014+q.fold_depth(i)*1.5 for i,p in enumerate(edge)]
            edge.append(seat(s))
            start,end = shoulder(s,b),threshold(s)
            grid('Black',[[p,start.lerp(end,t)] for p,t in zip(edge,rng(0,1,len(edge)-1))],-X*s)
    elif model=='corvette':
        grid('Black',[[threshold(u),threshold(u)+V((0,.003,.041))] for u in us],Y)
        for s in (-1,1):
            grid('Black',[[p,p+V((s*.018,0,.032))] for p in (shoulder(s,b),threshold(s))],-X*s)
    elif model=='210':
        def lid(u,t):
            return chevy_return(trunk(u,limit),u,t)
        historic_well(lid,None)
    _well_spare(a,b)


def historic_well(lid,fold):
    """Continue the carpet to the low latch on the older tall trunks."""
    # The Chevrolet 210 rolls over and down in one sweep. The remaining
    # cars have a separate rounded fold between the deck and the return.
    if fold:
        def rolled(u,t):
            if t<.25:return fold(u,t*4)
            return lid(u,(t-.25)/.75)
    else:
        rolled = lid
    limit = Rr-.144
    b = limit-.018
    w = crown(b)-.041
    h = max(_WELL_BASE+.013,lid(0,1).y-.039)
    us = rng(-1,1,40)
    ts = rng(0,1,36)
    def inner(u,t):
        a = min(t/(.25 if fold else .42),1)*pi*.5
        return rolled(u*.969,t)-Y*(.030*cos(a)+.004)-Z*(.031*sin(a))
    with group('Trunk'):
        # Inside the folded panel use a return that turns in with the
        # lower corners. The lip and latch remain on the moving panel.
        rows = [[inner(u,t) for u in us] for t in ts]
        grid('Paint',rows,-Z-Y)
        for j in (0,-1):
            grid('Paint',[[row[j],rolled(us[j],t)-X*us[j]*.003]
                          for row,t in zip(rows,ts)],X*us[j])
        grid('Paint',[[p,rolled(u,1)] for p,u in zip(rows[-1],us)],-Y)
        p = inner(0,.934)
        box('Iron',p,(.099,.028,.017),.004)
        for s in (-1,1):
            screw('Chrome',p+X*s*.033-Z*.009,-Z,.006,.004)
            pipe('Paint',[inner(s*lerp(.834,.367,t),lerp(.361,.913,t))
                          for t in rng(0,1,18)],.011,7)
    with group('Boot'):
        def bottom(u):
            return lid(u,1)-Y*.028-Z*.042
        grid('Black',[[V((u*w,h,b)),V((u*w,h-.019,b+.007)),bottom(u)] for u in us],Y)
        grid('Black',[[bottom(u),lid(u,1)-Y*.024-Z*.006] for u in us],Y)
        if model=='210':
            # The lower corners sweep upward from the horizontal sill.
            grid('Black',[[bottom(u),V((u*.695,.402,Rr-.135))] for u in us],Z)
        for s in (-1,1):
            foot = V((s*w,h,b))
            head = V((s*w,top(b)-.062,b))
            edge = [rolled(s,t)-Z*.054-Y*(.016+.023*(1-t)**8) for t in ts]
            edge[0] = rolled(s,0)-Y*.046
            edge[-1] = bottom(s)
            grid('Black',[[a,head.lerp(foot,t)] for a,t in zip(edge,ts)],-s*X)
            grid('Black',[[p,p+X*s*.019+Z*.021] for p in edge],Z)
            pipe('Seal',edge,.007,6)


def production_lid(trunk,xs,limit):
    RearPressing().lid(trunk,xs,limit)


def production_gate():
    RearPressing().gate_skin()


def production_tail():
    q = RearPressing()
    with group('Tail'):
        q.fixed_skin()
        q.bumper()
        for side in (-1,1):
            q.marker(side)
        _REAR_LIGHTS[model](q)


_REAR_LIGHTS = {
    'falcon':_falcon_tail,'galaxie':_wide_fords,'ranchero':_wide_fords,
    'mustang':_mustang_tail,'charger':_charger_tail,
    'camaro':_camaro_tail,'firebird':_firebird_tail,'gto':_gto_tail,
    'nova':_nova_and_camino,'elcamino':_nova_and_camino,
    'fairlane':_fairlane_and_dart,'dart':_fairlane_and_dart,
    '442':_oldsmobile_442,'f85':_gm_wagon,'tempest':_gm_wagon,
    'catalina':_catalina_tail,'starliner':_starliner_tail,
    'rambler':_rambler_tail,'signet':_signet_tail,
    'impala':_big_chevy,'biscayne':_big_chevy,'chevelle':_chevelle_tail,
    'comet':_comet_tail,
    'd330':_early_mopars,'savoy':_early_mopars,'runner':_roadrunner_tail,
    'gtx':_gtx_tail,'coronet':_coronet_tail,'barracuda':_barracuda_tail,
    'riviera':_riviera_tail,'gp':_grand_prix_tail,'gs':_gs_tail,
    'amx':_amc_tail,'javelin':_amc_tail,'cougar':_cougar_tail,
    'torino':_torino_tail,'cyclone':_cyclone_tail,
    'avanti':_avanti_tail,
}
