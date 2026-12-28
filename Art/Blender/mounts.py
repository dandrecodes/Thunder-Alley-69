"""Frame-side spring and damper mounts. Loaded by automobiles.py."""

def suspension_mounts(s,rail):
    # Use the same three scale factors as CarModel. The 1.5-inch drop is
    # a translation in car space, independent of tire and wheelbase scales.
    sx,sy,sz=W*.5/.94,T/.7,B/2.8
    rise=.0381
    pickup=model=='f100'

    def fork(x,y,z,r,spacing,sides=(-1,1),short=False):
        # Box-section bracket with paired, rolled slots. The steel eyes stay
        # on their serviceable parts at either ride height.
        def loop(w,r):
            return [V((s*w,y+rise*.5+dy*sy,z+dz*sz))
                    for dz,dy in rect(2*r,2*r+rise/sy,r,6)]
        for side in sides:
            w=x+side*spacing*sx
            if (short and side<0) or len(sides)==1 or (model=="tbird" and z>Zr+.4):
                # Leave the bottom open for the damper or rubber snubber.
                # Both rear tabs also clear the Thunderbird exhaust bend.
                rows=[]
                for dx in (-.0036,.0036):
                    def jaw(rad):
                        base=(.009 if short else -.001)*sy
                        edge=[(-rad,base)]
                        edge.extend((-rad*cos(t),rise+rad*sy*sin(t)) for t in rng(0,pi,14))
                        edge.append((rad,base))
                        return [V((s*(w+dx*sx),y+h,z+dz*sz)) for dz,h in edge]
                    rows.append(jaw(r+.001)+jaw(r+.013)[::-1])
                grid("Iron",rows if s<0 else rows[::-1],loop=True)
                for i,row in enumerate(rows):plate("Iron",row,X*s*(i*2-1))
                continue
            inner=[loop(w+dx*sx,r+.001) for dx in (-.0036,.0036)]
            outer=[loop(w+dx*sx,r+.013) for dx in (-.0036,.0036)]
            for i in (0,1):
                grid("Iron",[outer[i],inner[i]],X*s*(2*i-1),loop=True)
            grid("Iron",inner if s>0 else inner[::-1],loop=True)
            grid("Iron",outer[::-1] if s>0 else outer,loop=True)
        return y+rise+(r+.013)*sy

    def shoulder(a,b,y,z,h=.019,d=.064):
        box("Satin",(s*(a+b)*.5,y,z),(b-a,h,d),.0035)

    def leaf(front,direction):
        x=(.285 if front else .546)*sx
        y=(.298 if front else .398 if pickup else .364)*sy
        z=(Zf if front else Zr)+direction*(.695 if front else .634)*sz
        cap=fork(x,y,z,.025 if pickup else .023,.0356 if pickup else .027,short=direction<0 and not front)
        w,h=rail(z)
        a=min(w,x-.043*sx)
        b=max(w+.012,x+.043*sx)
        if not front and direction<0:
            # A separate lug below the spring eye seats the forward end
            # of the removable radius rod. Leave its nut accessible.
            a=min(a,.468*sx)
            bottom=.333*sy
            box("Iron",(s*.4733*sx,(cap+bottom)/2,z-.021*sz),(.0124*sx,cap-bottom+.002,.0064*sz),.001)
        shoulder(a,b,cap,z)
        if h>cap:
            box("Iron",(s*(w+.008),(h+cap)*.5,z),(.042,h-cap+.011,.056),.004)
        for side in (-1,1):
            screw("Nickel",(s*(x+side*.028*sx),cap+.008,z),Y,.006,.009)

    def rear_shock():
        x=.489*sx
        z=Zr+.222*sz
        cap=fork(x,.360*sy,z,.022,.019,(1,))
        w,h=rail(z)
        if early:
            shoulder(x-.008*sx,x+.028*sx,cap,z,.018,.054)
            za=z+.111*sz
            w,h=rail(za)
            high=max(.476,.378*sy+.074)
            a=V((s*(x+.014*sx),cap,z))
            b=V((a.x,high,za))
            line("Iron",a,b,.013,10)
            shoulder(w,x+.020*sx,high,za,.028,.036)
            line("Iron",(s*w,h,za),V((s*w,high,za)),.013,10)
        else:
            shoulder(min(w,x-.018*sx),max(w,x+.028*sx),cap,z,.018,.054)
            if h>cap:
                box("Iron",(s*w,(h+cap)/2,z),(.037,h-cap+.008,.046),.003)

    def tower():
        x=.532*sx
        y=.659*sy
        z=Zf
        top=y+rise+.034*sy
        # The cap straddles the two possible heights of the upper eye.
        # Its jaws wrap the through-bolt and leave the bottom open for
        # the spring, hose and wrench.
        low=.634*sy+rise
        def arch(dx,r):
            def edge(t):
                off=min(abs(t-y),abs(t-y-rise))/sy
                return sqrt(max(0,r*r-off*off))
            steps=rng(low,y+rise*.5,3)+rng(y+rise*.5,y+rise,5)[1:]
            contour=[(-edge(t),t) for t in steps]
            contour.extend((-r*cos(a),y+rise+r*sy*sin(a)) for a in rng(0,pi,12)[1:-1])
            contour.extend((edge(t),t) for t in reversed(steps))
            return [V((s*(x+sx*dx),t,z+dz*sz)) for dz,t in contour]
        for side in (-1,1):
            edges=[]
            for w in (-.0034,.0034):
                dx=.017*side+w
                edges.append(arch(dx,.0233)+arch(dx,.033)[::-1])
            grid("Iron",edges if s<0 else edges[::-1],loop=True)
            for i,p in enumerate(edges):plate("Iron",p,X*s*(i*2-1))
        # The inboard face stays open in front of the upper coil nut.
        # Turn the pockets into the apron or the separate chassis rail.
        reach=x+.046*sx if early else apron_x(z,top)+.008
        shoulder(x-.035*sx,max(x+.046*sx,reach),top,z,.016,.106*sz)
        for direction in (-1,1):
            p=V((s*x,top,z+direction*.0464*sz))
            box("Iron",p-Y*((top-.611*sy)/2),(.037*sx,top-.611*sy,.009*sz),.002)
            screw("Nickel",p+Y*.008,Y,.007,.008)
            if early:
                b=z+direction*.065*sz
                w,h=rail(b)
                a=V((s*w,h,b))
                line("Iron",a,p,.011,9)

    if pickup:
        for direction in (-1,1):leaf(True,direction)
    for direction in (-1,1):leaf(False,direction)
    rear_shock()
    tower()
