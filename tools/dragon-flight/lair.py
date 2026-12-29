import os,numpy as np
ZONE={'nagafen':'soldungb','vox':'permafrost'}[os.environ.get('WHO','nagafen')]
V=[];F=[]
for l in open(f'{A}/world/{ZONE}/Zone/{ZONE}_collision.obj'):
    if l.startswith('v '): V.append([float(x) for x in l.split()[1:4]])
    elif l.startswith('f '): F.append([int(x.split('/')[0])-1 for x in l.split()[1:4]])
V=np.array(V);F=np.array(F)
if ZONE=='permafrost': F=F[V[F][:,:,1].min(1)<16.79]   # an unseen lid over her hole, only in the collision
print(V.min(0),V.max(0),len(F))
A,B,C=V[F[:,0]],V[F[:,1]],V[F[:,2]]
def hits(o,d):
    e1,e2=B-A,C-A;p=np.cross(d,e2);det=(e1*p).sum(1);ok=abs(det)>1e-9;inv=np.where(ok,1/np.where(ok,det,1),0)
    t=o-A;u=(t*p).sum(1)*inv;q=np.cross(t,e1);v=(q@d)*inv;w=(e2*q).sum(1)*inv
    return np.sort(w[ok&(u>=0)&(v>=0)&(u+v<=1)&(w>1e-3)])
if __name__=='__main__':
    k=np.abs(V).max()
    sc=1 if k>300 else .1
    for a in(-1,1):
        for b in(-1,1):
            for n,(x,z) in {'xz':(-870*a,-1394*b),'zx':(-1394*a,-870*b)}.items():
                h=hits(np.array([x*sc,-1000*sc,z*sc]),np.array([0,1.,0])); 
                if len(h): print(n,a,b,(h-1000*sc).round(1))
