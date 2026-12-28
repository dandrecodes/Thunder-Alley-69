"""CC0 MakeHuman stock figures, in metres with +Y up and -Z down the road.

The original meshes, UVs, wardrobe fits and joint weights are in MakeHuman.zip.
Bake the seat and finger poses once. A small glTF skeleton handles steering.
"""
from pathlib import Path
from math import pi, sin, cos, radians
from functools import lru_cache
from tempfile import TemporaryDirectory
import json, zipfile
import bpy
import numpy as np
from mathutils import Vector

src=Path(__file__).resolve().parent
dest=src.parents[1]/'Game'/'Assets'/'World'
stock=zipfile.ZipFile(src/'MakeHuman.zip')
rig=json.loads(stock.read("default.mhskel"))
weights=json.loads(stock.read("default_weights.mhw"))['weights']
temp=TemporaryDirectory()
X,Y,Z=np.eye(3)
O=np.zeros(3)
def unit(a):return a/np.linalg.norm(a)
def rotate(axis,angle):
    x,y,z=unit(axis)
    cross=np.array([[0,-z,y],[z,0,-x],[-y,x,0]])
    return np.eye(3)+cross*sin(angle)+cross@cross*(1-cos(angle))

def frame(f,up):
    a=unit(f)
    c=unit(np.cross(a,up))
    return np.stack((a,np.cross(c,a),c),axis=1)
def point(v):return Vector((v[0],-v[2],v[1]))*.001

@lru_cache(None)
def geometry(name):
    p=[];uv=[];f=[]
    for line in stock.read(name+'.obj').decode('utf8').splitlines():
        if line.startswith('g ') and name=='base' and line!='g body':break
        if line.startswith('v '):p.append([float(s) for s in line.split()[1:4]])
        if line.startswith('vt '):uv.append([float(s) for s in line.split()[1:3]])
        if line.startswith('f '):f.append([tuple(int(i)-1 for i in s.split('/')[:2]) for s in line.split()[1:]])
    return np.array(p),np.array(uv),f

def outfit(name,body,w):
    # Read the vendor's barycentric clothing coordinates and axis scales.
    data=stock.read(name+'.mhclo').decode().splitlines()
    scales=np.ones(3); hidden=set(); samples=[]
    mode=''
    for row in data:
        line=row.split()
        if not line or line[0]=='#':continue
        if line[0].endswith('_scale'):
            i='xyz'.index(line[0][0])
            scales[i]=abs(body[int(line[1]),i]-body[int(line[2]),i])/float(line[3])
        elif line[0] in ('verts','delete_verts'):mode=line[0]
        elif mode=='verts' and line[0].isdigit():
            if len(line)==1:line=[line[0]]*3+[1,0,0,0,0,0]
            samples.append(list(map(float,line)))
        elif mode=='delete_verts':
            for i,t in enumerate(line):
                if t=='-':hidden.update(range(int(line[i-1]),int(line[i+1])+1))
                else:hidden.add(int(t))
    t=np.array(samples)
    ids=t[:,:3].astype(int)
    xyz=(body[ids]*t[:,3:6,None]).sum(1)+t[:,6:9]*scales
    skin=np.maximum(0,(w[ids]*t[:,3:6,None]).sum(1))
    return xyz,skin/np.maximum(.001,skin.sum(1)[:,None]),hidden

bones=list(weights)
def human(look):
    body=geometry('base')[0].copy()
    t=np.loadtxt(stock.open(look+'.target'))
    body[t[:,0].astype(int)]+=t[:,1:]
    w=np.zeros((len(body),len(bones)))
    for k,entries in weights.items():
        ix,values=np.array(entries).T
        w[ix.astype(int),bones.index(k)]=values
    return body,w/np.maximum(.001,w.sum(1)[:,None])

def split(name):
    if name.startswith(('finger','wrist','metacarpal')):return 'Grip'+name[-1]
    if name.startswith('lowerarm'):return 'Elbow'+name[-1]
    if name.startswith('upperarm'):return 'Shoulder'+name[-1]
    if name.startswith(('head','jaw','eye','oculi','levator','orbicularis','oris','risorius','tongue','special')):return 'Head'
    return 'Torso'

class Pose:
    def __init__(self,look,driving=False,seated=False,variant=0):
        self.look=look
        self.body,self.weights=human(look)
        self.driving=driving
        self.eye=self.joint('eye.L')*[0,1,1]
        self.root=np.diag([-1,1,-1]) if driving else np.eye(3)
        self.offset=-self.root@self.eye if driving else Y*(827-(387 if seated else 0))
        self.transforms={k:(self.root,self.offset) for k in bones}
        self.pivots={'Torso':O,'Head':self.place(self.joint('head'))}
        for side in ('L','R'):
            sign=1 if side=='L' else -1
            if driving or seated:self.legs(side,sign,driving)
            self.arms(side,sign,driving,seated,variant)
        self.m=np.array([self.transforms[k][0] for k in bones])
        self.b=np.array([self.transforms[k][1] for k in bones])
        self.reduce=np.array([[float(split(k)==key) for key in self.pivots] for k in bones])

    def place(self,p):return self.root@p+self.offset
    def joint(self,bone,tip='head'):
        return self.body[rig['joints'][rig['bones'][bone][tip]]].mean(0)*100
    def move(self,names,base,target,m):
        for name in names:self.transforms[name]=(m,target-m@base)
    def legs(self,side,s,driving):
        suffix='.'+side
        hip,knee,heel=[self.joint(k+suffix) for k in ('upperleg01','lowerleg01','foot')]
        h=self.place(hip)
        k=h+self.root@np.array([s*34,99 if driving else -20,407])
        e=k+self.root@np.array([s*12,-286 if driving else -427,267 if driving else -28])
        for a,b,c,d,key in [(hip,knee,h,k,'upperleg'),(knee,heel,k,e,'lowerleg')]:
            rot=frame(d-c,self.root@X)@frame(b-a,X).T
            self.move([key+n+suffix for n in ('01','02')],a,c,rot)
        self.move([k for k in bones if k.endswith(suffix) and k.startswith(('foot','toe'))],heel,e,self.root)

    def relaxed_arm(self,side,s):
        # Leave the thumb forward and curl the fingers slightly toward the palm.
        # Preserve the different upper arm and forearm lengths of all three bodies.
        suffix='.'+side
        def joint(k):return self.joint(k+suffix)
        a,b,c=[joint(k) for k in ('upperarm01','lowerarm01','wrist')]
        shoulder=self.place(a)
        elbow=shoulder+unit(np.array([s*.225,-1,-.1]))*np.linalg.norm(b-a)
        wrist=elbow+unit(np.array([s*.018,-1,.22]))*np.linalg.norm(c-b)
        index,pinky=joint('finger2-1'),joint('finger5-1')
        palm=frame((index+pinky)*.5-c,index-pinky)
        relaxed=frame(np.array([s*.02,-1,.14]),np.array([-s*.28,0,1]))
        hand=relaxed@palm.T
        for part,start,end,new,tip,ref,up in [
            ('upperarm',a,b,shoulder,elbow,Z,Z),
            ('lowerarm',b,c,elbow,wrist,palm[:,1],relaxed[:,1])]:
            rotation=frame(tip-new,up)@frame(end-start,ref).T
            self.move([part+n+suffix for n in ('01','02')],start,new,rotation)
        self.move([k for k in bones if k.endswith(suffix) and k.startswith(
            ('metacarpal','wrist'))],c,wrist,hand)
        thumb=joint('finger1-1')
        self.move([f'finger1-{n}'+suffix for n in (1,2,3)],thumb,wrist+hand@(thumb-c),
            rotate(relaxed[:,2],radians(-10))@rotate(relaxed[:,1],s*radians(16))@hand)
        for digit in range(2,6):
            source=c
            target=wrist
            m=hand
            for i,bend in enumerate((5+2*digit,5+3*digit,6),1):
                key=f'finger{digit}-{i}'+suffix
                pivot=self.joint(key)
                target=target+m@(pivot-source)
                m=rotate(relaxed[:,1],-s*radians(bend))@m
                if i==1:
                    m=rotate(relaxed[:,2],radians((-8,1,9,15)[digit-2]))@m
                self.move([key],pivot,target,m)
                source=pivot
        self.pivots.update({'Arm'+side:shoulder,'Elbow'+side:elbow,'Hand'+side:wrist})

    def arms(self,side,s,driving,seated,variant):
        on_hip=(variant==1 and s==1) or (variant==2 and s==-1)
        if not driving and not seated and not on_hip and variant!=3:
            return self.relaxed_arm(side,s)
        suffix='.'+side
        def joint(k):return self.joint(k+suffix)
        shoulder,elbow,wrist=[joint(k) for k in ('upperarm01','lowerarm01','wrist')]
        shoulder1=self.place(shoulder)
        across=joint('finger2-1')-joint('finger5-1')
        palm=frame((joint('finger2-1')+joint('finger5-1'))*.5-wrist,across)
        if driving:
            elbow1=shoulder1+np.array([-s*54,-207,-169])
            shaft=unit(np.array([0,.318,.948]))
            wheel=np.stack((X,np.cross(shaft,X),shaft),axis=1)
            origin=np.array([0,-370,-397])-X*198*s
            def grip(x,y,z):return origin+wheel@np.array([x*s,y,z])
            wrist1=grip(-5,-45,103)
            palm1=frame(wheel@np.array([-21*s,42,-94]),wheel@np.array([0,94,34]))
            hand=palm1@np.diag([1,.91,1])@palm.T
            self.grip(suffix,grip,hand,palm,side,wrist,wrist1)
        else:
            if seated:
                elbow1=shoulder1+np.array([s*60,-254,38])
                wrist1=elbow1+np.array([-s*86,-74,208])
            elif on_hip:
                elbow1=shoulder1+np.array([s*152,-215,19])
                wrist1=elbow1+np.array([-s*145,-160,147])
            elif variant==3:
                elbow1=shoulder1+np.array([s*118,108,175])
                wrist1=elbow1+np.array([-s*121,201,88])
            fingers=wrist1-elbow1
            if seated:fingers=np.array([-s*44,-39,119])
            elif variant!=3:fingers=np.array([-s*17,-128,39])
            hand=frame(fingers,Z if not seated else Y)@palm.T
        for key,start,end,newStart,newEnd,ref in [
            ('upperarm',shoulder,elbow,shoulder1,elbow1,Z),
            ('lowerarm',elbow,wrist,elbow1,wrist1,palm[:,1])]:
            up=self.root@Z if key=='upperarm' else hand@ref
            f=frame(end-start,ref);g=frame(newEnd-newStart,up)
            rot=g@np.diag([np.linalg.norm(newEnd-newStart)/np.linalg.norm(end-start),1,1])@f.T
            self.move([key+n+suffix for n in ('01','02')],start,newStart,rot)
        self.move([k for k in bones if k.endswith(suffix) and (k.startswith(('metacarpal','wrist')) or
            (not driving and k.startswith('finger')))],wrist,wrist1,hand)
        self.pivots.update({'Shoulder'+side:shoulder1,'Elbow'+side:elbow1,'Grip'+side:wrist1})

    def grip(self,suffix,pt,m,palm,side,wrist,target):
        # Pose the fifteen finger joints around the actual wheel cross section.
        for digit in range(1,6):
            keys=[f'finger{digit}-{j}'+suffix for j in range(1,4)]
            old=[self.joint(key) for key in keys]+[self.joint(keys[-1],'tail')]
            root=target+m@(old[0]-wrist)
            if digit==1:
                new=[root,pt(12,18,54),pt(24,38,29),pt(25,55,7)]
            else:
                y,angles=[(31,(-34,-93,-147)),(9,(-51,-119,-188)),(-12,(-62,-121,-184)),(-31,(-49,-92,-148))][digit-2]
                def at(a):
                    r=27 if digit<5 else 24
                    return pt(198-(198+r*cos(radians(a)))*cos(y/198),(198+r*cos(radians(a)))*sin(y/198),r*sin(radians(a)))
                new=[root]+[at(a) for a in angles]
            for i,key in enumerate(keys):
                a,b=old[i+1]-old[i],new[i+1]-new[i]
                u=palm[:,1 if digit!=1 else 2]
                mat=frame(b,m@u)@np.diag([np.linalg.norm(b)/np.linalg.norm(a),1,1])@frame(a,u).T
                self.move([key],old[i],new[i],mat)

    def deform(self,xyz,w):
        return np.einsum('ijk,ik->ij',(w@self.m.reshape(len(bones),9)).reshape(-1,3,3),xyz*100)+w@self.b

def texture(name):
    p=Path(temp.name)/Path(name).name
    if not p.is_file():p.write_bytes(stock.read(name))
    img=bpy.data.images.load(str(p),check_existing=True)
    img.pack()
    return img

@lru_cache(None)
def material(name,path,cutout=False):
    mat=bpy.data.materials.new(name)
    mat.use_nodes=True
    nodes=mat.node_tree.nodes
    bsdf=nodes.get('Principled BSDF')
    bsdf.inputs['Roughness'].default_value=.19 if name=='Eyes' else .57 if name=='Skin' else .74
    tex=nodes.new('ShaderNodeTexImage')
    tex.image=texture(path)
    tex.location=(-420,240)
    mat.node_tree.links.new(tex.outputs['Color'],bsdf.inputs['Base Color'])
    if cutout:
        mat.node_tree.links.new(tex.outputs['Alpha'],bsdf.inputs['Alpha'])
        mat.surface_render_method='DITHERED'
    mat.use_backface_culling=not cutout
    return mat

def skeleton(pose,name='DriverRig',parents=None):
    data=bpy.data.armatures.new(name)
    obj=bpy.data.objects.new(name,data)
    bpy.context.collection.objects.link(obj)
    bpy.context.view_layer.objects.active=obj
    bpy.ops.object.mode_set(mode='EDIT')
    for k,v in pose.pivots.items():
        bone=data.edit_bones.new(k)
        bone.head=point(v)
        bone.tail=point(v+Y*50)
        if parents and k in parents:
            bone.parent=data.edit_bones[parents[k]]
    bpy.ops.object.mode_set(mode='OBJECT')
    return obj

# Second UV carries a surface ID and rest-space detail. Keep the original
# UV islands intact, even on figures merged into a single crowd draw.
regions={'Arms':0,'Face':0,'Skin':0,'Clothes':1,'Jeans':2,'Shoes':3,
         'Hair':4,'Eyes':5,'Brow':6,'Lash':7}

def surface_data(mesh,label,rest,uv,faces,suit):
    tag=regions[label]
    detail=np.zeros(len(mesh.vertices))
    if tag==0:
        # Signed curvature from the fitted mesh emphasizes finger joints,
        # tendons, the lips and the folds around the eyes.
        edges=np.array([e.vertices[:] for e in mesh.edges])
        a,b=np.concatenate((edges,edges[:,::-1])).T
        xyz=np.array([v.co[:] for v in mesh.vertices])
        normals=np.array([v.normal[:] for v in mesh.vertices])
        delta=xyz[b]-xyz[a]
        turn=(delta*normals[a]).sum(1)/np.maximum(1.e-6,np.linalg.norm(delta,axis=1))
        count=np.maximum(1,np.bincount(a,minlength=len(xyz)))
        curve=np.bincount(a,weights=turn,minlength=len(xyz))/count
        detail=np.clip(.16+.78*curve,.01,.37)
    elif tag==1:
        from collections import Counter
        edges=Counter(k for f in mesh.polygons for k in f.edge_keys)
        border=np.array(list({i for edge,count in edges.items() if count==1 for i in edge}))
        if len(border):
            for start in range(0,len(rest),256):
                chunk=rest[start:start+256,None,:]-rest[border]
                detail[start:start+256]=np.minimum(.28,.1*np.sqrt((chunk*chunk).sum(2).min(1)))
    ids=np.array([l.vertex_index for l in mesh.loops])
    data=np.stack([tag+detail[ids],1.-.1*rest[ids,1]],axis=1)
    if tag==1 and suit=='male_casualsuit01':
        # The long-sleeve suit and trousers share a waist seam and one mesh.
        for poly,face in zip(mesh.polygons,faces):
            if np.mean([rest[k,1] for k in poly.vertices])<1.94 and np.mean([uv[t,0] for _,t in face])>.34:
                data[poly.loop_start:poly.loop_start+poly.loop_total,0]=2
    layer=mesh.uv_layers.new(name='Surface',do_init=False)
    layer.data.foreach_set('uv',data.astype('f').ravel())
    mesh.uv_layers.active_index=0

def make_mesh(label,xyz,uv,faces,mat,arm,weights,rest,part,suit,bindings=None):
    ids=sorted({i for f in faces for i,t in f})
    if bindings is not None:
        # Same vertex order as the UV-preserving, combined visitor mesh.
        bindings.append(np.column_stack([w[ids] for w in weights.values()]))
    remap={i:j for j,i in enumerate(ids)}
    mesh=bpy.data.meshes.new(label)
    mesh.from_pydata([point(xyz[i]) for i in ids],[],[[remap[i] for i,t in f] for f in faces])
    mesh.update()
    layer=mesh.uv_layers.new(name='UVMap')
    layer.data.foreach_set('uv',np.array([uv[t] for f in faces for _,t in f],dtype='f').ravel())
    mesh.materials.append(mat)
    surface_data(mesh,part,rest[ids],uv,faces,suit)
    mesh.polygons.foreach_set('use_smooth',[True]*len(faces))
    obj=bpy.data.objects.new(label,mesh)
    bpy.context.collection.objects.link(obj)
    if arm is not None:
        if part in ('Face','Arms','Clothes'):
            sub=obj.modifiers.new('Close view','SUBSURF')
            sub.levels=sub.render_levels=1
            sub.boundary_smooth='PRESERVE_CORNERS'
        obj.parent=arm
        obj.modifiers.new('Drive','ARMATURE').object=arm
        for k,w in weights.items():
            group=obj.vertex_groups.new(name=k)
            for i in ids:
                if w[i]>.0001:group.add([remap[i]],float(w[i]),'REPLACE')
        if part in ('Face','Arms','Clothes'):
            bpy.context.view_layer.objects.active=obj
            bpy.ops.object.modifier_apply(modifier=sub.name)
    return obj

def contact(pos):
    # Set the soft pads against the wheel, allowing half a millimetre for
    # the smaller steering rim on pickups. Coordinates are in millimetres.
    shaft=unit(np.array([0,.318,.948]))
    hub=np.array([0,-370,-397])
    d=pos-hub
    radial=d-np.outer(d@shaft,shaft)
    diff=d-198*radial/np.maximum(.01,np.linalg.norm(radial,axis=1)[:,None])
    dist=np.linalg.norm(diff,axis=1)
    return pos+diff*np.maximum(0,14.55/np.maximum(.01,dist)-1)[:,None]

def build(pose,hair,suit,prefix='',bindings=None,channels=None):
    look=pose.look
    driver=pose.driving
    rig_obj=skeleton(pose) if driver else None
    hidden=set()
    parts=[]
    for kind,asset,slot in [('clothes',suit,'Clothes'),('clothes','shoes01','Shoes'),
        ('hair',hair,'Hair'),('eyes','high-poly','Eyes'),('eyebrows','eyebrow005','Brow'),
        ('eyelashes','eyelashes01','Lash'),('body','base','Skin')]:
        stem=f'{kind}/{asset}/{asset}'
        if slot=='Skin':
            stem='base'
            xyz,w=pose.body,pose.weights
            folder='skins/young_'+'_'.join(look.split('-')[:2])+'/'
            path=next(p for p in stock.namelist() if p.startswith(folder) and p.endswith('.png'))
        else:
            xyz,w,cut=outfit(stem,pose.body,pose.weights)
            hidden.update(cut)
            path=stem+('.png' if slot in ('Brow','Lash') else '_diffuse.png')
            if slot=='Eyes':path='eyes/materials/brown_eye.png'
        _,uv,faces=geometry(stem)
        if slot=='Skin':
            faces=[f for f in faces if not all(i in hidden for i,_ in f)]
        posed=pose.deform(xyz,w)
        grouped=w@(pose.reduce if channels is None else channels)
        influences=dict(zip(pose.pivots if channels is None else range(grouped.shape[1]),grouped.T))
        mat=material(slot,path,slot in ('Hair','Brow','Lash','Eyes'))
        def add(label,fs):
            parts.append(make_mesh(prefix+label,posed,uv,fs,mat,rig_obj,influences,xyz,label,suit,bindings))
        if slot=='Skin' and not driver:
            faces=[f for f in faces if min(xyz[i,1] for i,_ in f)>-2.5]
        if slot=='Clothes' and suit!='male_casualsuit01':
            # Keep separate UV surfaces for the cotton shirt and denim.
            pants=[f for f in faces if min(xyz[i,1] for i,_ in f)<0]
            waist={i for f in pants for i,_ in f}
            while True:
                joined=waist|{i for f in faces if any(k in waist for k,_ in f) for i,_ in f}
                if joined==waist:break
                waist=joined
            add('Jeans',[f for f in faces if f[0][0] in waist])
            add('Clothes',[f for f in faces if f[0][0] not in waist])
        elif slot=='Skin' and driver:
            # Keep the connected wrist and elbow visible in the cockpit.
            posed=contact(posed)
            arm=grouped[:,2:].sum(1)>.45
            arm_faces=[];rest=[]
            for f in faces:
                (arm_faces if any(arm[i] for i,_ in f) else rest).append(f)
            add('Arms',arm_faces)
            add('Face',rest)
        else:add(slot,faces)
    if driver:
        from watch import watch
        watch(rig_obj,pose.pivots)
    return parts

def clear():
    material.cache_clear()
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.scene.unit_settings.system='METRIC'
    bpy.context.preferences.filepaths.save_version=0

def export(name):
    bpy.ops.wm.save_as_mainfile(filepath=str(src/'Models'/(name+'.blend')),compress=True)
    bpy.ops.export_scene.gltf(filepath=str(dest/(name+'.glb')),export_format='GLB',export_yup=True,
        export_texcoords=True,export_normals=True,export_animations=False,export_skins=True,
        export_cameras=False,export_lights=False,export_morph=False)
