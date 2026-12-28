"""Bake the game's original steel plate dies. Run with Python and Shapely 2.1+.
The runtime assembles one mesh per number. Coordinates below are millimetres.
"""
from pathlib import Path
from shapely import LineString, Point, box, constrained_delaunay_triangles, union_all
from shapely.ops import split
from shapely.geometry.polygon import orient

# Centre lines drawn from the top left. The roll of the die rounds each corner.
strokes = {
'0':'9 0 19 0 25 4 28 11 28 55 25 62 19 66 9 66 3 62 0 55 0 11 3 4 9 0',
'1':'4 10 15 0 15 66 / 5 66 25 66',
'2':'0 10 3 4 9 0 19 0 25 4 28 10 28 20 25 27 3 53 0 60 0 66 28 66',
'3':'0 7 6 1 11 0 20 0 26 5 28 12 28 21 25 28 18 32 11 32 / 18 32 25 36 28 43 28 54 25 62 18 66 8 66 2 62 0 58',
'4':'22 66 22 0 0 43 0 46 28 46',
'5':'27 0 2 0 1 30 9 26 19 26 26 31 28 37 28 55 25 62 19 66 9 66 3 62 0 56',
'6':'26 5 20 0 11 0 4 5 0 17 0 54 3 62 9 66 19 66 25 62 28 55 28 41 25 34 19 30 10 30 0 36',
'7':'0 0 28 0 28 5 9 66',
'8':'10 32 3 27 1 21 1 10 4 4 10 0 18 0 24 4 27 10 27 21 25 27 18 32 10 32 3 37 0 43 0 55 3 62 9 66 19 66 25 62 28 55 28 43 25 37 18 32',
'9':'2 61 8 66 17 66 24 61 28 49 28 12 25 4 19 0 9 0 3 4 0 11 0 25 3 32 9 36 18 36 28 30',
'A':'0 66 12 0 16 0 28 66 / 5 44 23 44',
'B':'0 0 18 0 25 4 28 12 28 21 25 28 18 32 0 32 / 18 32 25 36 28 43 28 55 25 62 18 66 0 66 0 0',
'C':'28 11 25 4 19 0 9 0 3 4 0 11 0 55 3 62 9 66 19 66 25 62 28 55',
'D':'0 0 16 0 24 5 28 15 28 51 24 61 16 66 0 66 0 0',
'E':'28 0 0 0 0 66 28 66 / 0 32 22 32',
'F':'28 0 0 0 0 66 / 0 32 22 32',
'G':'28 11 25 4 19 0 9 0 3 4 0 11 0 55 3 62 9 66 19 66 25 62 28 55 28 35 16 35',
'H':'0 0 0 66 / 28 0 28 66 / 0 32 28 32',
'I':'4 0 24 0 / 14 0 14 66 / 4 66 24 66',
'J':'28 0 28 55 25 62 19 66 9 66 3 62 0 54',
'K':'0 0 0 66 / 28 0 0 38 / 11 24 28 66',
'L':'0 0 0 66 28 66',
'M':'0 66 0 0 14 35 28 0 28 66',
'N':'0 66 0 0 28 66 28 0',
'P':'0 66 0 0 19 0 25 4 28 11 28 24 25 31 19 35 0 35',
'R':'0 66 0 0 19 0 25 4 28 11 28 23 25 30 19 34 0 34 / 13 34 28 66',
'S':'28 10 25 4 19 0 9 0 3 4 0 11 0 19 3 25 25 40 28 46 28 55 25 62 19 66 9 66 3 62 0 56',
'T':'0 0 28 0 / 14 0 14 66',
'U':'0 0 0 55 3 62 9 66 19 66 25 62 28 55 28 0',
'V':'0 0 13 66 15 66 28 0',
'W':'0 0 3 66 14 33 25 66 28 0',
'X':'0 0 28 66 / 28 0 0 66',
'Y':'0 0 14 32 28 0 / 14 32 14 66',
'Z':'0 0 28 0 0 66 28 66'
}
strokes['O']=strokes['0']
strokes['i']='14 0 14 66'
strokes['Q']=strokes['O']+' / 16 51 30 67'

# Each part contains indexed XYZ positions (hundredths of a mm), then triangles.
# Z=0 is the base of a pressed shoulder, Z=1 the painted top.
lines=[]
def part(key, top, base=None):
    verts={}
    faces=[]
    def triangles(shape, border=None):
        # Split along the two possible lower-corner creases in Plate.gdshader.
        # No triangle may bridge a crease or a bend lifts the flat centre too.
        pieces=[shape]
        if key in ('steel','rim'):
            for side in [-1,1]:
                cut=LineString([(side*90,-109),(side*185,-14)])
                pieces=[s for p in pieces for s in split(p,cut).geoms]
        for section in pieces: tessellate(section,border)
    def tessellate(shape,border):
        for tri in constrained_delaunay_triangles(shape).geoms:
            face=[]
            for x,y in list(orient(tri,sign=-1).exterior.coords)[:3]:
                h=int(border is None or border.distance(Point(x,y))>.001)
                v=(round(x*100),round(y*100),h)
                face.append(verts.setdefault(v,len(verts)))
            if len(set(face))==3:faces.extend(face)
    triangles(top)
    if base is not None:triangles(base.difference(top),base.boundary)
    lines.append(key+'|'+' '.join(str(c) for v in verts for c in v)+'|'+' '.join(map(str,faces)))

for key,description in strokes.items():
    paths=[]
    for path in description.split('/'):
        values=iter(map(float,path.split()))
        paths.append(LineString([(x-14,33-y) for x,y in zip(values,values)]))
    shape=union_all(paths)
    part(key,shape.buffer(4.2,quad_segs=3),shape.buffer(5.65,quad_segs=3))

def rounded(w,h,r):
    return box(r-w/2,r-h/2,w/2-r,h/2-r).buffer(r,quad_segs=5)
def bead(name,w,h,r):
    edge=rounded(w,h,r).boundary
    part(name,edge.buffer(.52,quad_segs=2),edge.buffer(1.65,quad_segs=2))

part('steel',rounded(304.8,152.4,9))
bead('rim',296,143,6)
bead('well',47,26,2.5)
part('slot',rounded(15,7,3.4))
part('washer',Point(0,0).buffer(5,quad_segs=5),Point(0,0).buffer(6.3,quad_segs=5))
part('bolt',Point(0,0).buffer(3.7,quad_segs=2),Point(0,0).buffer(4.6,quad_segs=2))
part('cut',rounded(5.5,1,.3))
part('decal',rounded(43.5,22,1))
part('seal',Point(0,0).buffer(4.65,quad_segs=8).difference(Point(0,0).buffer(4,quad_segs=8)))
part('star',union_all([LineString([(0,3.2),(1,-2.6),(-2.8,1),(2.8,1),(-1,-2.6),(0,3.2)])]).buffer(.43,quad_segs=2))
(Path(__file__).resolve().parents[1]/'Game'/'Assets'/'PlateDies.txt').write_text('\n'.join(lines)+'\n',encoding='ascii')
