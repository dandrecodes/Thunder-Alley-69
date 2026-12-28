"""Lightweight, parked traffic derived from our authored full-size vehicles.
Discard the interiors behind opaque glass. Bake the body transforms and reduce
detail once here instead of spending draw calls on a working engine at every curb.
"""
from coachwork import *

traffic=['rambler','f85','comet','impala','deluxe','ranchero','f100','galaxie','biscayne','buick','merc','belair','starliner']
drop={'Seats','Steering','Dashboard','Column','Tank','Boot','NoseBrace','Scoop','BlowerHood','BlowerCowl','NightLamps','Frame','WingNut'}
coat={}
clear()
def paint(name,tint,metal=.22,rough=.33):
    if name in coat:return coat[name]
    PALETTE[name]=(tint,metal,rough)
    result=material(name)
    coat[name]=result
    return result
rubber=paint("Charcoal","1c1918",0,.726)
bright=paint("Trim","aeaaa2",.724,.31)
glazing=paint("Tinted","30444a",.533,.166)
red=paint("Marker","98271e",.17,.265)
for row in records('vehicles'):
    id=row[0]
    if id not in traffic:continue
    skin=paint("Coat_"+id,row[16],.313,.291)
    roof=paint("CoatRoof_"+id,row[17],.259,.317) if row[16]!=row[17] else skin
    with bpy.data.libraries.load(str(SOURCE/(id+'.blend')),link=False) as (lib,load):
        load.objects=lib.objects
    for obj in load.objects:
        if obj:bpy.context.scene.collection.objects.link(obj)
    bpy.context.view_layer.update()
    groups=[]
    for ob in load.objects:
        if not ob or ob.type!='MESH' or not ob.parent:continue
        groupname=ob.parent.name.split('.')[0]
        if groupname in drop or groupname.startswith(('Stripe','Speed','Temp','Tach')):continue
        # Combine metals, lights and glass into four shared materials.
        for slot in ob.material_slots:
            tag=slot.material.name.split('.')[0]
            slot.material=skin if tag=='Paint' else roof if tag=='Roof' else (
                red if tag in ['Brake','Ruby'] else glazing if tag in ['Glass','Mirror'] else
                rubber if tag in ['Black','Tyre','Iron','Seal','Shadow','Cabin','Weave','Bakelite'] else bright)
        groups.append(ob)
    bpy.ops.object.select_all(action='DESELECT')
    for mesh in groups:mesh.select_set(True)
    root=groups[0]
    bpy.context.view_layer.objects.active=root
    # Use a temporary object at the origin as the join target so pivots such as
    # the steering column never become the origin of a parked car.
    master=bpy.data.objects.new("Park_"+id,bpy.data.meshes.new("Park_"+id+"_body"))
    bpy.context.scene.collection.objects.link(master)
    master.select_set(True)
    bpy.context.view_layer.objects.active=master
    bpy.ops.object.join()
    for ob in list(bpy.context.scene.objects):
        if not ob.name.startswith("Park_") and ob.name!="Body":bpy.data.objects.remove(ob,do_unlink=True)
    dec=master.modifiers.new("Street distance","DECIMATE")
    triangles=len(master.data.loop_triangles)
    dec.ratio=min(.46,15500/max(1,triangles))
    dec.use_collapse_triangulate=True
    bpy.ops.object.modifier_apply(modifier=dec.name)
    # A black floor and concentric steel wheels. Blender has Z up, +Y points at the nose.
    length,width,_,wheelbase,overhang,diameter=[float(x)*.0254 for x in row[5:11]]
    def cube(p,dims,mat):
        bpy.ops.mesh.primitive_cube_add(size=1,location=p)
        m=bpy.context.object
        m.scale=dims;m.data.materials.append(mat);return m
    extra=[cube((0,0,.306),(width*.695,length-.682,.146),rubber)]
    for s in [-1,1]:
        for fore in [0,1]:
            c=(s*(width*.5-.159),length*.5-overhang-wheelbase*fore,diameter*.5)
            for r,w,off,mat in [(diameter*.5,.192,0,rubber),(diameter*.309,.014,.094,bright),(diameter*.266,.016,.099,rubber),(diameter*.183,.032,.113,bright)]:
                bpy.ops.mesh.primitive_cylinder_add(vertices=26,radius=r,depth=w,location=(c[0]+off*s,c[1],c[2]),rotation=(0,pi*.5,0))
                obj=bpy.context.object
                obj.data.materials.append(mat)
                for face in obj.data.polygons:face.use_smooth=len(face.vertices)==4
                extra.append(obj)
    bpy.ops.object.select_all(action='DESELECT')
    for item in [master]+extra:item.select_set(True)
    bpy.context.view_layer.objects.active=master
    bpy.ops.object.join()
    print("PARKED",id,len(master.data.loop_triangles),flush=True)
bpy.ops.wm.save_as_mainfile(filepath=str(SOURCE/'Parked.blend'),compress=True)
bpy.ops.export_scene.gltf(filepath=str(BASE/'Game'/'Assets'/'World'/'Parked.glb'),export_format='GLB',
    export_yup=True,export_texcoords=False,export_normals=True,export_materials='EXPORT',
    export_animations=False,export_cameras=False,export_lights=False,export_apply=True,
    export_extras=False,export_skins=False,export_morph=False,export_tangents=False)
