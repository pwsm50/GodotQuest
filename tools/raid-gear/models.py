# Low-poly held items for Terrorantula, at EverQuest's level of detail. +X is the head, like EverQuest's held models.
# pip install bpy, then: python models.py [dagger leg shield distaff rod]. Writes glb files, textures and pictures to raid-gear-out in the
# temporary folder. dagger, leg, distaff, rod are Models/RaidGear it99001 to it99004, shield is it11099.
import bpy,sys,os,json,math,random
from math import pi,sin,cos
import numpy as np
from mathutils import Matrix,Vector as V
import tempfile
OUT=os.path.join(tempfile.gettempdir(),'raid-gear-out',''); T=OUT+'tex/'
os.makedirs(T,exist_ok=True)
S=None
def scene():
    global S
    bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene
    S.render.engine='CYCLES'; S.cycles.samples=24; S.cycles.device='CPU'; S.render.film_transparent=True
    S.view_settings.view_transform='Standard'
    w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1); w.node_tree.nodes['Background'].inputs[1].default_value=.75
    for e,rot in ((2.2,(.7,.5,0)),(.8,(1.2,-.9,0))):
        l=bpy.data.lights.new('l','SUN'); l.energy=e; l.angle=.05; o=bpy.data.objects.new('l',l); o.rotation_euler=rot; S.collection.objects.link(o)
def tex(name,a):
    a=np.clip(a,0,1); h,w=a.shape[:2]; im=bpy.data.images.new(name,w,h,alpha=False)
    # sixteen steps per color, like a small palette
    a=np.round(a*20)/20
    im.pixels=np.dstack([a[::-1],np.ones((h,w))]).astype('f').ravel().tolist(); im.filepath_raw=T+name+'.png'; im.file_format='PNG'; im.save(); im.pack(); return mat(name,im)
def mat(name,im,tint=(1,1,1)):
    m=bpy.data.materials.new(name); m.use_nodes=True; n=m.node_tree; b=n.nodes['Principled BSDF']; b.inputs['Roughness'].default_value=1; b.inputs['Specular IOR Level'].default_value=0
    t=n.nodes.new('ShaderNodeTexImage'); t.image=im; t.interpolation='Linear'
    if tint!=(1,1,1):
        x=n.nodes.new('ShaderNodeVectorMath'); x.operation='MULTIPLY'; x.inputs[1].default_value=tint; n.links.new(t.outputs[0],x.inputs[0]); n.links.new(x.outputs[0],b.inputs['Base Color'])
    else: n.links.new(t.outputs[0],b.inputs['Base Color'])
    return m
R=np.random.default_rng(4)
def noise(w,h,k=.08): return 1+R.normal(0,k,(h,w,1))
def col(*c): return np.array(c,float)
def grad(w,h,stops,axis=1):
    n=w if axis==1 else h; x=np.linspace(0,1,n); xs=[s[0] for s in stops]; c=np.stack([np.interp(x,xs,[s[1][i] for s in stops]) for i in range(3)],1)
    return np.repeat(c[None],h,0) if axis==1 else np.repeat(c[:,None],w,1)
def chitin():
    a=grad(16,32,[(0,(.10,.06,.05)),(.45,(.34,.20,.13)),(.6,(.44,.29,.19)),(1,(.12,.07,.05))])
    for y in range(0,32,8): a[y:y+2]*=.45
    return a*noise(16,32,.13)
def hair():
    a=np.ones((32,16,3))*col(.23,.13,.09); a*=noise(16,32,.1)
    for _ in range(46):
        x,y,l=R.integers(16),R.integers(32),R.integers(3,8); a[y:min(32,y+l),x]=col(.52,.36,.23)*R.uniform(.6,1)
    a[13:17]=a[13:17]*.3+col(.55,.24,.07)*.7
    return a
def ivory():
    return grad(16,32,[(0,(.05,.03,.03)),(.35,(.16,.07,.06)),(.7,(.45,.20,.12)),(1,(.78,.70,.50))],0)*np.linspace(.7,1.15,16)[None,:,None]*noise(16,32,.05)
def silk():
    a=np.ones((16,16,3))*col(.72,.70,.63)
    for y in range(16):
        for x in range(16):
            if (x+y)%4==0: a[y,x]*=.62
            elif (x+y)%4==1: a[y,x]*=.86
    return a*noise(16,16,.05)
def face():
    n=32; a=np.ones((n,n,3))*col(.25,.15,.10); yy,xx=np.mgrid[0:n,0:n]; r=np.hypot(xx-15.5,yy-15.5)/16
    a*=(1.15-.5*r)[...,None]; th=np.arctan2(yy-15.5,xx-15.5)
    a[(np.abs(np.sin(th*4))<.16)&(r>.35)]*=.45
    a[(r>.84)]=col(.42,.30,.19); a[r>.95]*=.5
    a[(r>.36)&(r<.43)]=col(.09,.05,.04)
    a*=noise(n,n,.1)
    for x,y,s in ((11,14,2),(18,14,2),(8,11,1),(22,11,1),(12,10,1),(18,10,1),(14,19,1),(17,19,1)):
        a[y:y+s+1,x:x+s+1]=col(.75,.09,.03); a[y,x]=col(1,.75,.5)
    return a
def back():
    n=32; a=np.ones((n,n,3))*col(.17,.11,.08)*noise(n,n,.12); a[13:19,6:26]=col(.38,.24,.13); a[13,6:26]=a[18,6:26]=col(.15,.08,.05); return a
def eye():
    a=np.ones((16,16,3))*col(.10,.02,.02); yy,xx=np.mgrid[0:16,0:16]; r=np.hypot(xx-7.5,yy-7.5); a[r<6]=col(.45,.05,.02); a[r<4]=col(.8,.2,.04); a[5:7,5:7]=col(1,.9,.7); return a
def mk(name,v,f,uv,m):
    me=bpy.data.meshes.new(name); me.from_pydata(v,[],f); u=me.uv_layers.new(); i=0
    for p,q in zip(me.polygons,uv):
        for k,li in enumerate(p.loop_indices): u.data[li].uv=q[k]
    me.materials.append(m); o=bpy.data.objects.new(name,me); S.collection.objects.link(o); return o
def loft(pts,rad,n,m,ends=(0,0),flat=1,vrep=1,twist=0):
    """Rings of n corners along pts; a radius of 0 is a tip."""
    P=[V(p) for p in pts]; v=[];rings=[]; L=[0]
    for a,b in zip(P,P[1:]): L.append(L[-1]+(b-a).length)
    for i,p in enumerate(P):
        d=(P[min(i+1,len(P)-1)]-P[max(i-1,0)]).normalized(); s=V((0,1,0)); s=(s-d*s.dot(d)).normalized(); t=d.cross(s)
        if rad[i]==0: rings.append([len(v)]); v.append(p); continue
        rings.append(list(range(len(v),len(v)+n))); v+= [p+(s*cos(2*pi*k/n+twist)*flat+t*sin(2*pi*k/n+twist))*rad[i] for k in range(n)]
    f=[];uv=[]
    for i,(a,b) in enumerate(zip(rings,rings[1:])):
        y0,y1=L[i]/L[-1]*vrep,L[i+1]/L[-1]*vrep
        for k in range(n):
            k2=(k+1)%n; u0,u1=k/n,(k+1)/n
            if len(a)==1: f.append((a[0],b[k2],b[k])); uv.append(((u0,y0),(u1,y1),(u0,y1)))
            elif len(b)==1: f.append((a[k],a[k2],b[0])); uv.append(((u0,y0),(u1,y0),(u0,y1)))
            else: f.append((a[k],a[k2],b[k2],b[k])); uv.append(((u0,y0),(u1,y0),(u1,y1),(u0,y1)))
    for e,r in ((ends[0],rings[0]),(ends[1],rings[-1])):
        if e and len(r)>1: f.append(tuple(r)); uv.append([(.5+.5*cos(2*pi*k/n),.5+.5*sin(2*pi*k/n)) for k in range(n)])
    return mk('p',[tuple(x) for x in v],f,uv,m)
def dagger():
    c,h,i=tex('fang_grip',silk()),tex('fang_base',hair()),tex('fang_blade',ivory())
    loft([(-.32,0,0),(.12,0,0)],[.06,.055],4,c,(1,0),vrep=2)
    loft([(.10,0,0),(.24,0,.0),(.42,0,.03)],[.10,.17,.12],4,h,(1,0),flat=.7)
    loft([(.40,0,.03),(.72,0,.09),(1.02,0,.02),(1.22,0,-.16)],[.12,.10,.06,0],4,i,flat=.55)
def leg():
    c,h,k,i=tex('leg_hair',hair()),tex('leg_shell',chitin()),tex('leg_wrap',silk()),tex('leg_claw',ivory())
    loft([(-1.7,0,0),(-1.2,0,0),(.9,0,0)],[.07,.11,.12],4,h,(1,0),vrep=2)
    loft([(-.35,0,0),(.45,0,0)],[.135,.14],4,k,vrep=4)
    loft([(.85,0,0),(1.15,0,.06),(2.0,0,.10),(2.55,0,-.02)],[.13,.25,.27,.15],5,c,(0,0),vrep=2)
    loft([(2.5,0,0),(2.8,0,-.14),(3.0,0,-.62)],[.16,.13,0],4,h)
    for y in (-.07,.07): loft([(2.0,y,.30),(2.12,y*2.6,.58)],[.06,0],3,i)
def shield():
    f,b,i=tex('shield_face',face()),tex('shield_back',back()),tex('shield_spine',ivory())
    n=8; r=1.15; v=[(0,-.42,0)]; q=[]; uv=[]
    for rr,y in ((.62,-.30),(r,0)): v+=[(cos(2*pi*(k+.5)/n)*rr*.95,y,sin(2*pi*(k+.5)/n)*rr) for k in range(n)]
    U=lambda j:(.5+v[j][0]/2.3,.5+v[j][2]/2.3)
    for k in range(n):
        a,b2=1+k,1+(k+1)%n; q+=[(0,a,b2),(a,a+n,b2+n,b2)]; uv+=[tuple(map(U,q[-2])),tuple(map(U,q[-1]))]
    mk('front',v,q,uv,f)
    v2=v[1+n:]; mk('back',v2,[tuple(range(n))],[[(.5+p[0]/2.3,.5+p[2]/2.3) for p in v2]],b)
    for s in (-1,1):
        loft([(s*.16,-.36,-.10),(s*.2,-.62,-.26),(s*.10,-.60,-.62)],[.11,.085,0],3,i)
def distaff():
    w,s,c=tex('distaff_wood',chitin()*col(1.5,1.35,1.1)),tex('distaff_silk',silk()),tex('distaff_shell',hair())
    loft([(-.55,0,0),(1.0,0,0)],[.07,.06],4,w,(1,0),vrep=2)
    loft([(.85,0,0),(1.15,0,0),(1.6,0,0),(1.95,0,0)],[.08,.30,.27,.07],6,s,vrep=2)
    loft([(1.9,0,0),(2.05,0,0),(2.35,0,0)],[.08,.10,0],4,c)
    loft([(-.62,0,0),(-.5,0,0)],[.11,.11],4,c,(1,1))
def rod():
    w,k,e,i=tex('rod_shell',chitin()),tex('rod_wrap',silk()),tex('rod_eye',eye()),tex('rod_claw',ivory())
    loft([(-2.6,0,0),(2.1,0,0)],[.06,.09],4,w,(1,0),vrep=4)
    loft([(-.3,0,0),(.5,0,0)],[.10,.10],4,k,vrep=4)
    loft([(2.2,0,0),(2.5,0,0),(2.8,0,0)],[0,.27,0],5,e)
    for a in range(4):
        d=V((0,cos(a*pi/2+pi/4),sin(a*pi/2+pi/4)))
        loft([V((2.0,0,0)),V((2.4,0,0))+d*.42,V((3.0,0,0))+d*.20],[.07,.07,0],3,i)
def tris(): return sum(len(p.vertices)-2 for o in S.objects if o.type=='MESH' for p in o.data.polygons)
def shoot(path,R4,w=640,h=640,pad=1.08,scale=None,center=None,ss=1):
    bpy.context.view_layer.update(); P=[R4@o.matrix_world@v.co for o in S.objects if o.type=='MESH' for v in o.data.vertices]
    lo=V([min(p[i] for p in P) for i in range(3)]);hi=V([max(p[i] for p in P) for i in range(3)]); c=(lo+hi)/2
    for o in S.objects:
        if o.type=='MESH' and not o.parent: o.matrix_world=Matrix.Translation(-c)@R4@o.matrix_world
    cd=bpy.data.cameras.new('c'); cd.type='ORTHO'; cam=bpy.data.objects.new('c',cd); S.collection.objects.link(cam); S.camera=cam; cam.location=(0,-20,0); cam.rotation_euler=(pi/2,0,0)
    sx,sz=(hi.x-lo.x)*pad,(hi.z-lo.z)*pad; cd.ortho_scale=max(sx,sz*w/h) if w>=h else max(sz,sx*h/w)
    S.render.resolution_x=w; S.render.resolution_y=h; S.render.filepath=path; bpy.ops.render.render(write_still=True)
rot=lambda a,b=0,c=0: Matrix.Rotation(a,4,'Y')@Matrix.Rotation(b,4,'X')@Matrix.Rotation(c,4,'Z')
VIEW=dict(dagger=rot(-.75,.35),leg=rot(-.75,.3),shield=rot(0,-.12,.5),distaff=rot(-.75,.3),rod=rot(-.75,.3))
if __name__=='__main__':
    res={}
    for n in (sys.argv[1:] or VIEW):
        scene(); globals()[n](); t=tris(); P=[v.co for o in S.objects if o.type=='MESH' for v in o.data.vertices]
        res[n]=[t,[tuple(i.size) for i in bpy.data.images if i.size[0]]]; print(n,res[n],[round(max(p[i] for p in P)-min(p[i] for p in P),2) for i in range(3)],flush=True)
        bpy.ops.export_scene.gltf(filepath=OUT+n+'.glb',use_selection=False)
        shoot(OUT+n+'.png',VIEW[n])
