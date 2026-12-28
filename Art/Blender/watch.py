"""Mechanical wristwatch for the driver's left forearm."""
import coachwork
from coachwork import *
PALETTE.update({
    'Leather':('49291c',0,.48),'Stitch':('bd9171',0,.81),'Dial':('141a1d',.23,.32)
})

def watch(arm,pivots):
    coachwork.data={};coachwork.pivots={"Watch":O};coachwork.current="Watch";coachwork.mats={}
    y=0
    def strap(a,d,extra=0):
        return V(((.0284-.10*d+extra)*cos(a),d,(.0322-.049*d+extra)*sin(a)))
    grid("Leather",[[strap(-a,d,r) for a in rng(0,tau,48)[:-1]] for d,r in [
        (-.012,-.004),(-.012,0),(-.011,.0007),(.011,.0007),(.012,0),(.012,-.004)]],loop=True)
    for end in (-.0095,.0095):
        for t in range(52):
            a=t*tau/52
            line("Stitch",strap(a,end,.00075),strap(a+.076,end,.00075),.00032,5)
    for side in [-1,1]:
        box('Nickel',(.018*side,y,.028),(.013,.024,.006),.0014)
    p=Y*y+Z*.033
    cyl("Alloy",p,Z,.021,.009,48,.0011)
    torus("Polish",p+Z*.004,Z,.019,.0017,56)
    cyl("Dial",p+Z*.0048,Z,.0179,.001,48)
    cyl("Alloy",p+Y*.022,Y,.0028,.003,16,.0004)
    c=p+Z*.0055
    for i in range(60):
        a=i*tau/60
        d=X*sin(a)+Y*cos(a)
        line("Ivory",c+d*(.0128 if i%5==0 else .0156),c+d*.0168,.00051 if i%5==0 else .00015,5)
    for h,r,m,w in [(10.15,.009,'Ivory',.00084),(1.84,.014,'Ivory',.00058),(7.1,.016,'Ruby',.00031)]:
        d=X*sin(h*tau/12)+Y*cos(h*tau/12)
        line(m,c-d*.002,c+d*r,w,7)
    cyl("Gold",c,Z,.0014,.002,16)


    v,faces,smooth,materials,indices=coachwork.data['Watch']
    p=V(pivots['GripL'])*.001
    axis=(p-V(pivots['ElbowL'])*.001).normalized()
    x=axis.cross(V((.16,1,.66))).normalized()
    z=x.cross(axis)
    origin=p-axis*.057
    vertices=[]
    for a,b,c in v:
        t=origin+a*x+c*axis-b*z
        vertices.append((t.x,-t.z,t.y))
    mesh=bpy.data.meshes.new('Watch')
    mesh.from_pydata(vertices,[],faces)
    for k in indices:mesh.materials.append(material(k))
    mesh.polygons.foreach_set('use_smooth',smooth)
    mesh.polygons.foreach_set('material_index',materials)
    mesh.update()
    obj=bpy.data.objects.new('Watch',mesh)
    bpy.context.collection.objects.link(obj)
    obj.parent=arm
    obj.modifiers.new('Follow','ARMATURE').object=arm
    obj.vertex_groups.new(name='ElbowL').add(list(range(len(v))),1,'REPLACE')
