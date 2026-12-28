"""Build single-surface, UV-mapped MakeHuman poses for the stands and drive-in."""
import bpy
import numpy as np
from people import Pose, build, clear, export, stock, dest, bones

def merge(parts,name,close=False,pivots=None):
    verts=[]; faces=[]; layers=[[],[]]; motion=[]
    budgets={'Skin':2750,'Shoes':270,'Hair':680,'Eyes':150,'Brow':60,'Clothes':2000}
    for obj in parts:
        slot=obj.data.materials[0].name.split('.')[0]
        if not close and slot=='Lash':continue
        if not close and slot!='Brow':
            mod=obj.modifiers.new('Grandstand','DECIMATE')
            count=sum(len(f.vertices)-2 for f in obj.data.polygons)
            budget=1100 if slot=='Clothes' and name.endswith(('0','1')) else budgets[slot]
            mod.ratio=min(1.,budget/max(1,count))
            mod.use_collapse_triangulate=True
        dg=bpy.context.evaluated_depsgraph_get()
        m=obj.evaluated_get(dg).data
        if pivots is not None:
            data=np.empty((len(m.vertices),4),dtype='f')
            m.color_attributes['Motion'].data.foreach_get('color',data.ravel())
            motion.append(data)
        start=len(verts)
        verts.extend(v.co.copy() for v in m.vertices)
        faces.extend([start+i for i in p.vertices] for p in m.polygons)
        for i in range(2):
            coords=np.empty(len(m.loops)*2,dtype='f')
            m.uv_layers[i].data.foreach_get('uv',coords)
            layers[i].append(coords)
    mesh=bpy.data.meshes.new(name)
    floor=min(v.z for v in verts)
    for v in verts:v.z-=floor
    mesh.from_pydata(verts,[],faces)
    mesh.update()
    mesh.polygons.foreach_set('use_smooth',[True]*len(faces))
    for label,values in zip(('UVMap','Surface'),layers):
        layer=mesh.uv_layers.new(name=label,do_init=False)
        layer.data.foreach_set('uv',np.concatenate(values))
    mesh.uv_layers.active_index=0
    if pivots is not None:
        weights=np.concatenate(motion)
        weights[:,2:]=(pivots-floor)*.5
        colors=mesh.color_attributes.new(name='Motion',type='FLOAT_COLOR',domain='POINT')
        colors.data.foreach_set('color',weights.ravel())
    obj=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(obj)
    print(name,len(verts),len(faces),round(obj.dimensions.z,2),flush=True)
    return obj,floor

cast=[
    ('caucasian-male-young','short02','male_casualsuit06'),
    ('caucasian-female-young','ponytail01','female_casualsuit01'),
    ('african-male-young','short04','male_casualsuit01'),
    ('caucasian-male-young','short04','male_casualsuit01')]

def crowd_pose(pose,hair,outfit,label):
    # Preserve two weight channels through decimation. The grandstand can
    # animate hundreds of people in batches without a skeleton per seat.
    below=('root','pelvis','upperleg','lowerleg','foot','toe','spine05')
    upper=('clavicle','shoulder','breast','upperarm','lowerarm','wrist','metacarpal','finger','spine')
    channels=np.array([[float(not k.startswith(below)),float(not k.startswith(below+upper))]
                       for k in bones])
    motion=[]
    parts=build(pose,hair,outfit,label,bindings=motion,channels=channels)
    for obj,w in zip(parts,motion):
        layer=obj.data.color_attributes.new(name='Motion',type='FLOAT_COLOR',domain='POINT')
        values=np.ones((len(w),4),dtype='f')
        values[:,:2]=w
        layer.data.foreach_set('color',values.ravel())
    pivots=np.array([pose.place(pose.joint(k))[1] for k in ('spine05','neck01')])*.001
    merge(parts,label,pivots=pivots)
    for obj in parts:bpy.data.objects.remove(obj,do_unlink=True)

def spectators():
    clear()
    # Extract only the additional original maps. Driver.glb supplies the rest.
    for path in stock.namelist():
        if path.endswith('.png') and any(k in path for k in
            ('darkskinned','female_diffuse','casualsuit01','ponytail01','short04')):
            (dest/('Cast_'+path.split('/')[-1])).write_bytes(stock.read(path))
    for i,(look,hair,outfit) in enumerate(cast):
        for seated in (False,True):
            if i==3 and seated:continue
            label=('Seat' if seated else 'Fan')+str(i)
            crowd_pose(Pose(look,seated=seated,variant=i),hair,outfit,label)
    export('Bystanders')
