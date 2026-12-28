"""Build a medium-distance roadside tree from Poly Haven's CC0 island tree.
Retain the sculpted trunk and major branches. Sample the leaf distribution
into clusters so Godot can instance a whole hillside on the same mesh.
"""
from pathlib import Path
import bpy, random, math
from mathutils import Vector

root=Path(__file__).resolve().parents[2]
game=root/'Game'/'Assets'
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(game/'Props'/'island_tree_01'/'island_tree_01.gltf'),merge_vertices=True)
obj=next(o for o in bpy.context.scene.objects if o.type=='MESH')
bpy.context.view_layer.objects.active=obj
obj.select_set(True)
bpy.ops.object.mode_set(mode='EDIT')
bpy.ops.mesh.separate(type='MATERIAL')
bpy.ops.object.mode_set(mode='OBJECT')
rng=random.Random(856)
piece=[o for o in bpy.context.scene.objects if o.type=='MESH']
for ob in piece:
    name=ob.material_slots[0].material.name
    print(name,len(ob.data.polygons),flush=True)
    bpy.context.view_layer.objects.active=ob
    if 'leaves' in name:
        points,faces,colors=[],[],[]
        canopy=ob.data.polygons
        for k in range(9_358):
            source=canopy[rng.randrange(len(canopy))]
            p=source.center
            n=source.normal.copy()
            if n.length<.8:continue
            t=n.orthogonal().normalized()
            b=n.cross(t)
            angle=rng.random()*math.tau
            co,si=math.cos(angle),math.sin(angle)
            u=(co*t+si*b)*rng.uniform(.044,.094)
            v=(co*b-si*t)*rng.uniform(.025,.059)
            index=len(points)
            points.extend([p-u,p+v,p+u,p-v])
            faces.append((index,index+1,index+2,index+3))
            colors.append(rng.choices([0,1,2,3],[.27,.43,.26,.04])[0])
        data=bpy.data.meshes.new('Crown')
        data.from_pydata(points,[],faces)
        # Keep the road mesh unchanged. The garage can shape individual
        # leaves in its shader using the two diagonals of each quad.
        uv=data.uv_layers.new(name='UVMap')
        corners=((0,0),(0,1),(1,1),(1,0))
        for loop in data.loops:
            uv.data[loop.index].uv=corners[loop.vertex_index%4]
        for j,col in enumerate([(.062,.083,.031),(.117,.145,.039),(.204,.218,.085),(.266,.192,.061)]):
            mat=bpy.data.materials.new('Leaf'+str(j))
            mat.diffuse_color=(*col,1)
            mat.roughness=.883
            mat.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(*col,1)
            mat.node_tree.nodes.get('Principled BSDF').inputs['Roughness'].default_value=.883
            data.materials.append(mat)
        for poly,index in zip(data.polygons,colors):poly.material_index=index
        ob.data=data
    else:
        dec=ob.modifiers.new('Road distance','DECIMATE')
        dec.ratio=.026 if 'branches' in name else .121
        bpy.ops.object.modifier_apply(modifier=dec.name)
        if 'branches' in name:
            ob.data.materials.clear()
            twig=bpy.data.materials.new("Branches")
            twig.diffuse_color=(.145,.087,.057,1)
            twig.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(.145,.087,.057,1)
            ob.data.materials.append(twig)
    print('Retained',len(ob.data.polygons),flush=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.join()
obj=bpy.context.active_object
obj.name='LiveOak'
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Art'/'Blender'/'Models'/'Roadside.blend'))
bpy.ops.export_scene.gltf(filepath=str(game/'World'/'Roadside.glb'),export_format='GLB',export_apply=True,export_yup=True)
