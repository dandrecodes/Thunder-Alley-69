"""Bake relaxed hands, then keep the drive-in cast skinned for runtime acting."""
import bpy
import numpy as np
from people import Pose, bones, skeleton, clear, build, export, Y
from spectators import cast, merge


class VisitorPose(Pose):
    def __init__(self,look):
        super().__init__(look)
        arms=self.pivots
        self.pivots={}
        self.parents={}
        def link(name,parent,location):
            self.pivots[name]=self.place(self.joint(location)) if isinstance(location,str) else location
            if parent:self.parents[name]=parent
        link('Hips',None,self.place((self.joint('upperleg01.L')+self.joint('upperleg01.R'))*.5))
        link('Waist','Hips','spine04')
        link('Chest','Waist','spine02')
        link('Neck','Chest','neck01')
        link('Head','Neck','head')
        link('Jaw','Head','jaw')
        for side in 'LR':
            link('Lid'+side,'Head','eye.'+side)
            link('Collar'+side,'Chest','clavicle.'+side)
            link('Arm'+side,'Collar'+side,arms['Arm'+side])
            link('Elbow'+side,'Arm'+side,arms['Elbow'+side])
            link('Hand'+side,'Elbow'+side,arms['Hand'+side])
            link('Hip'+side,'Hips','upperleg01.'+side)
            link('Knee'+side,'Hip'+side,'lowerleg01.'+side)
            link('Foot'+side,'Knee'+side,'foot.'+side)
            link('Toe'+side,'Foot'+side,'toe3-1.'+side)

        def group(name):
            if name.startswith(('pelvis','root','spine05')):return 'Hips'
            if name.startswith(('spine04','spine03')):return 'Waist'
            if name.startswith(('spine','breast')):return 'Chest'
            if name.startswith('neck'):return 'Neck'
            if name.startswith(('jaw','tongue','oris07')):return 'Jaw'
            for prefix,joint in [
                (('clavicle','shoulder'),'Collar'),('upperarm','Arm'),('lowerarm','Elbow'),
                (('wrist','finger','metacarpal'),'Hand'),('upperleg','Hip'),('lowerleg','Knee'),
                ('foot','Foot'),('toe','Toe'),('orbicularis03','Lid')]:
                if name.startswith(prefix):return joint+name[-1]
            return 'Head'
        self.reduce=np.array([[float(group(k)==key) for key in self.pivots] for k in bones])


def visitors():
    for i,(look,hair,outfit) in enumerate(cast[:3]):
        clear()
        pose=VisitorPose(look)
        bindings=[]
        parts=build(pose,hair,outfit,bindings=bindings)
        body,floor=merge(parts,'Guest'+str(i),True)
        for part,weights in zip(parts,bindings):
            if part.name in ('Hair','Brow','Eyes'):
                weights[:]=0
                weights[:,list(pose.pivots).index('Head')]=1
            bpy.data.objects.remove(part,do_unlink=True)
        for p in pose.pivots.values():p-=floor*1000*Y
        rig=skeleton(pose,'VisitorRig',pose.parents)
        body.parent=rig
        body.modifiers.new('Walk','ARMATURE').object=rig
        # Match the game's four-weight skinning limit before export.
        w=np.concatenate(bindings)
        top=np.argsort(-w,axis=1)[:,:4]
        w[w<.001]=0
        mask=np.zeros_like(w)
        np.put_along_axis(mask,top,1,axis=1)
        w*=mask
        assert w.sum(1).min()>0
        w/=w.sum(1)[:,None]
        for k,values in zip(pose.pivots,w.T):
            group=body.vertex_groups.new(name=k)
            for n in np.flatnonzero(values):
                group.add([int(n)],float(values[n]),'REPLACE')
        # Store bind-space X so shirt stripes don't slide as the torso turns.
        attr=body.data.color_attributes.new(name='Color',type='FLOAT_COLOR',domain='POINT')
        for v in body.data.vertices:attr.data[v.index].color=(.5+v.co.x,0,0,1)
        print('SOLE',i,round(floor,5),'HIP',pose.pivots['HipL'],'FOOT',pose.pivots['FootL'],flush=True)
        export('Visitor'+str(i))


if __name__=='__main__':visitors()
