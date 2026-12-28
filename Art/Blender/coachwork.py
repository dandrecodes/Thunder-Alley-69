"""Mesh tools for the Bellflower car shop. Input coordinates are metres, +Y up, -Z forward."""
from math import *
from collections import defaultdict
from pathlib import Path
from mathutils import Vector, Matrix
import bpy, sys, os, json, time, random
from contextlib import contextmanager

BASE=Path(__file__).resolve().parents[2]
ASSETS=BASE/'Game'/'Assets'/'Cars'
SOURCE=BASE/'Art'/'Blender'/'Models'
ASSETS.mkdir(exist_ok=True,parents=True)
SOURCE.mkdir(exist_ok=True,parents=True)
V=Vector
X=V((1,0,0))
Y=V((0,1,0))
Z=V((0,0,1))
O=V((0,0,0))
DT=pi/180
inch=.0254
def clamp(n,a=0,b=1):return min(b,max(a,n))
def lerp(a,b,t):return a+(b-a)*t
def smooth(t):t=clamp(t);return t*t*(3-2*t)
def rng(a,b,n):return [lerp(a,b,i/n) for i in range(n+1)]
def lin(c):return c/12.92 if c<=.04045 else ((c+.055)/1.055)**2.4
def rgb(col):return tuple(lin(int(col[i:i+2],16)/255) for i in (0,2,4))

PALETTE={
 'Paint':('438887',.36,.235),'Roof':('efe3c7',.31,.24),'Polish':('b6bdc1',.97,.153),
 'Chrome':('d3d4d3',1,.116),'Alloy':('a4a7a7',.85,.37),'Nickel':('828688',.89,.293),
 'Iron':('444341',.82,.46),'Black':('212125',.25,.33),'Shadow':('0a0a0b',.1,.78),
 'Seal':('161515',0,.65),'Tyre':('262526',.045,.71),'Tread':('302f30',0,.73),
 'Whitewall':('ded4ad',0,.71),'Ivory':('e4d6ac',.07,.37),'Bakelite':('24201e',.1,.2),
 'Cabin':('393331',.02,.54),'Piping':('c5b891',.06,.54),'Weave':('766a55',0,.76),
 'Glass':('5c8488',.15,.075,.215),'Mirror':('9eaeb3',1,.086),'Lens':('d5d0bb',.52,.13),
 'Headlamp':('f7efdc',.26,.115),'Brake':('750e0c',.41,.166),'Ruby':('c41d13',.42,.16),
 'Hazard':('ef7f14',.16,.22),'Plate':('171712',.4,.42),'Gold':('e7ae49',.65,.31),
 'Decal':('e9e4ce',.23,.31),'Oxide':('703626',.44,.62),'Blue':('1c466c',.46,.22),
 'Block':('ca4c24',.51,.346),'Cover':('bf4825',.62,.3),'Brass':('ae7632',.73,.28),
 'Gasket':('4d2e23',.21,.44),'Red':('a2261f',.32,.41),'Belt':('222023',.05,.7),
 'Ceramic':('e2d9c9',.07,.34),'Wire':('201d1b',.14,.36),'Carb':('928370',.79,.408),
 'Filter':('c4af89',.025,.71),'Satin':('575753',.58,.49),'Copper':('ae6633',.82,.31)
}
def clear():
    global nodes, data, pivots, current, mats
    bpy.ops.wm.read_factory_settings(use_empty=True)
    nodes={};data={};pivots={};current="Body";mats={}
    bpy.context.scene.unit_settings.system='METRIC'
    node("Body")
def node(name,center=(0,0,0),parent=None):
    if name in nodes:return nodes[name]
    ob=bpy.data.objects.new(name,None)
    ob.empty_display_type='PLAIN_AXES';ob.empty_display_size=.045
    bpy.context.collection.objects.link(ob)
    nodes[name]=ob
    pivots[name]=V(center)
    if parent:ob.parent=nodes[parent]
    p=V(center)-(pivots[parent] if parent else O)
    ob.location=(p.x,-p.z,p.y)
    return ob
@contextmanager
def group(name,center=(0,0,0),parent=None):
    global current
    before=current;node(name,center,parent);current=name
    try:yield
    finally:current=before

def material(name):
    if name in mats:return mats[name]
    p=PALETTE[name]
    m=bpy.data.materials.new(name=name)
    color=(*rgb(p[0]),p[3] if len(p)>3 else 1)
    m.diffuse_color=color;m.metallic=p[1];m.roughness=p[2]
    m.use_nodes=True
    b=m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value=color
    b.inputs["Metallic"].default_value=p[1]
    b.inputs["Roughness"].default_value=p[2]
    if len(p)>3:
        b.inputs["Alpha"].default_value=color[3]
        m.surface_render_method='DITHERED'
    if name in ('Paint','Roof','Cover','Ruby','Black','Headlamp'):b.inputs["Coat Weight"].default_value=.4
    m.use_backface_culling=False
    mats[name]=m
    return m

def primitive(mat,verts,faces,soft=True):
    if current not in data:data[current]=[[],[],[],[],{}]
    vs,fs,sm,materials,index=data[current]
    if mat not in index:index[mat]=len(index)
    offset=len(vs);mid=index[mat];pivot=pivots[current]
    vs.extend((x-pivot.x,pivot.z-z,y-pivot.y) for x,y,z in verts)
    fs.extend(tuple(i+offset for i in f) for f in faces)
    sm.extend([soft]*len(faces));materials.extend([mid]*len(faces))

def grid(mat,rows,hint=None,soft=True,loop=False,cycle=False):
    if len(rows)<2:return
    a,b=len(rows),len(rows[0]);verts=[V(p) for row in rows for p in row];faces=[]
    for i in range(a if cycle else a-1):
        k=(i+1)%a
        for j in range(b if loop else b-1):
            l=(j+1)%b
            faces.append((i*b+j,i*b+l,k*b+l,k*b+j))
    if hint is not None:
        d=V(hint)
        if sum((verts[f[1]]-verts[f[0]]).cross(verts[f[3]]-verts[f[0]]).dot(d) for f in faces)<0:
            faces=[f[::-1] for f in faces]
    primitive(mat,verts,faces,soft)

def plate(mat,points,hint):
    pts=[V(p) for p in points]
    if sum(pts[i].cross(pts[(i+1)%len(pts)]).dot(V(hint)) for i in range(len(pts)))<0:pts.reverse()
    primitive(mat,pts,[tuple(range(len(pts)))],False)

def basis(n):
    n=V(n).normalized()
    u=(Y if abs(n.y)<.9 else Z).cross(n).normalized()
    v=n.cross(u).normalized()
    return u,v,n
def lathe(mat,pos,axis,profile,n=32,angle=0,caps=True,soft=True):
    u,v,w=basis(axis)
    q=[u*cos(angle+2*pi*i/n)+v*sin(angle+2*pi*i/n) for i in range(n)]
    rows=[[V(pos)+w*d+s*r for s in q] for d,r in profile]
    grid(mat,rows,soft=soft,loop=True)
    if caps:
        if profile[0][1]>.00001:plate(mat,rows[0],-w)
        if profile[-1][1]>.00001:plate(mat,rows[-1],w)
def cyl(mat,pos,axis,r,length,n=24,bevel=0,soft=True,angle=0):
    h=length/2;a=min(h*.98,r*.8,bevel)
    profile=[(-h,r-a),(-h+a*.3,r-a*.25),(-h+a,r),(h-a,r),(h-a*.3,r-a*.25),(h,r-a)] if a>0 else [(-h,r),(h,r)]
    lathe(mat,pos,axis,profile,n,angle,True,soft)
def ball(mat,pos,size,n=18,m=10,rot=None):
    if type(size) in (float,int):size=(size,)*3
    rows=[]
    for t in rng(-pi/2+.0001,pi/2-.0001,m):
        pts=[]
        for i in range(n):
            a=i*2*pi/n
            p=V((size[0]*cos(t)*cos(a),size[1]*sin(t),size[2]*cos(t)*sin(a)))
            pts.append(V(pos)+(rot@p if rot is not None else p))
        rows.append(pts)
    grid(mat,rows[::-1],loop=True,soft=True)
def torus(mat,pos,axis,r,thick,n=32,m=8):
    profile=[(sin(t)*thick,r+cos(t)*thick) for t in rng(0,2*pi,m)]
    lathe(mat,pos,axis,profile,n,0,False)
def pipe(mat,points,r,n=8,loop=False,caps=True,soft=True):
    pts=[V(p) for p in points]
    if len(pts)<2:return
    rows=[];u=None
    for i,pos in enumerate(pts):
        prev=pts[i-1] if i or loop else pts[0]
        nex=pts[(i+1)%len(pts)] if i+1<len(pts) or loop else pts[-1]
        w=(nex-prev).normalized()
        if not w.length:w=Y
        if u is None or abs(u.dot(w))>.998:u,v,w=basis(w)
        else:
            v=w.cross(u).normalized();u=v.cross(w).normalized()
        rows.append([pos+(u*cos(t*2*pi/n)+v*sin(t*2*pi/n))*(r[i] if isinstance(r,list) else r) for t in range(n)])
    grid(mat,rows,soft=soft,loop=True,cycle=loop)
    if caps and not loop:
        plate(mat,rows[0],pts[0]-pts[1]);plate(mat,rows[-1],pts[-1]-pts[-2])
def line(mat,a,b,r,n=8):pipe(mat,[a,b],r,n)
def spline(pts,count=5,loop=False):
    pts=[V(p) for p in pts];curve=[]
    for i in range(len(pts) if loop else len(pts)-1):
        def p(j):return pts[j%len(pts)] if loop else pts[min(max(0,j),len(pts)-1)]
        a,b,c,d=p(i-1),p(i),p(i+1),p(i+2)
        for j in range(count):
            t=j/count
            curve.append((b*2+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t)*.5)
    if not loop:curve.append(pts[-1])
    return curve
def hose(mat,pts,r,n=9,res=5):pipe(mat,spline(pts,res),r,n)
def rect(w,h,r,steps=4):
    r=min(r,w*.499,h*.499)
    if r<=0:return [(-w/2,-h/2),(w/2,-h/2),(w/2,h/2),(-w/2,h/2)]
    return [(a*(w*.5-r)+r*cos(t),b*(h*.5-r)+r*sin(t)) for j,(a,b) in enumerate([(1,1),(-1,1),(-1,-1),(1,-1)]) for t in rng(j*pi/2,(j+1)*pi/2,steps)]
def rim(mat,pos,axis,w,h,r,thick,steps=4,n=6):
    u,v,_=basis(axis)
    pipe(mat,[V(pos)+a*u+b*v for a,b in rect(w,h,r,steps)],thick,n,True)
def R(axis,angle):return Matrix.Rotation(angle,3,axis)
def box(mat,pos,size,bevel=0,rot=None,radius=0,steps=2):
    # Filleted rectangular extrusion along local z.
    w,h,d=size; p=V(pos); hw,hh,hd=w/2,h/2,d/2
    def add(x,y,z):
        a=V((x,y,z));return p+(rot@a if rot is not None else a)
    normal=Z if rot is None else rot@Z
    b=min(bevel,hw*.95,hh*.95,hd*.97)
    radius=max(radius,b*1.1)
    sections=[(-hd,b),(-hd+b*.28,b*.27),(-hd+b,0),(hd-b,0),(hd-b*.28,b*.27),(hd,b)] if b else [(-hd,0),(hd,0)]
    rows=[]
    for z,inset in sections:
        rows.append([add(x,y,z) for x,y in rect(w-2*inset,h-2*inset,max(radius-inset,.000001) if radius else 0,steps)])
    grid(mat,rows,soft=bool(b or radius),loop=True)
    plate(mat,rows[0],-normal);plate(mat,rows[-1],normal)
def screw(mat,p,n,r=.009,l=.014):
    cyl('Nickel',p,n,r*1.32,l*.24,12)
    cyl(mat,V(p)+V(n)*l*.45,n,r,l*.82,6,soft=False,angle=pi/6)

def finish(name,save=True):
    total=0
    for part,(verts,faces,sm,materials,indices) in data.items():
        if not verts:continue
        mesh=bpy.data.meshes.new(part+' surfaces')
        mesh.from_pydata(verts,[],faces)
        for m in indices:mesh.materials.append(material(m))
        mesh.polygons.foreach_set("use_smooth",sm)
        mesh.polygons.foreach_set("material_index",materials)
        mesh.validate(verbose=False,clean_customdata=False)
        mesh.update()
        obj=bpy.data.objects.new(part+'Mesh',mesh)
        nodes[part].users_collection[0].objects.link(obj);obj.parent=nodes[part]
        total+=len(verts)
    bpy.context.view_layer.update()
    if save:
        bpy.context.preferences.filepaths.save_version=0
        bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/(name+'.blend')),compress=True)
    bpy.ops.export_scene.gltf(filepath=str(ASSETS/(name+'.glb')),export_format='GLB',
        export_yup=True,export_texcoords=False,export_normals=True,export_materials='EXPORT',
        export_animations=False,export_cameras=False,export_lights=False,export_apply=True,
        export_extras=False,export_skins=False,export_morph=False,export_tangents=False)
    print(f'BUILT {name} / {total:,} vertices',flush=True)
def records(filename):
    lines=(BASE/'Game'/'Data'/(filename+'.txt')).read_text(encoding='utf-8').splitlines()
    return [s.split('|') for s in lines if s and s[0]!='#']
