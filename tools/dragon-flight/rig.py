import json,os,numpy as np
WHO=os.environ.get('WHO','nagafen'); MODEL={'nagafen':'dra','vox':'dra_00'}[WHO]   # her head is the next mesh
A=os.environ.get('EQ_ASSETS','eq-assets')
D=A+'/world/dra/Characters/'
G=json.load(open(D+MODEL+'.gltf')); B=open(D+MODEL+'.bin','rb').read()
CT={5121:np.uint8,5123:np.uint16,5125:np.uint32,5126:np.float32}; NC={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}
def acc(i):
    a=G['accessors'][i]; v=G['bufferViews'][a['bufferView']]; n=NC[a['type']]; t=np.dtype(CT[a['componentType']])
    o=v.get('byteOffset',0)+a.get('byteOffset',0); st=v.get('byteStride') or n*t.itemsize
    return np.stack([np.frombuffer(B,t,n,o+k*st) for k in range(a['count'])]).astype(float if t==np.float32 else int)
N=G['nodes']; name={i:n.get('name') for i,n in enumerate(N)}; idx={v:k for k,v in name.items() if v}
par={c:i for i,n in enumerate(N) for c in n.get('children',[])}
order=[]
def _w(i):
    order.append(i)
    for c in N[i].get('children',[]): _w(c)
_w(idx['root'])
def qmul(a,b):
    ax,ay,az,aw=np.moveaxis(np.asarray(a,float),-1,0);bx,by,bz,bw=np.moveaxis(np.asarray(b,float),-1,0)
    return np.stack([aw*bx+ax*bw+ay*bz-az*by,aw*by-ax*bz+ay*bw+az*bx,aw*bz+ax*by-ay*bx+az*bw,aw*bw-ax*bx-ay*by-az*bz],-1)
def qinv(q): return np.asarray(q)*np.array([-1,-1,-1,1.])
def qrot(q,v):
    q=np.asarray(q,float);v=np.asarray(v,float);t=2*np.cross(q[:3],v);return v+q[3]*t+np.cross(q[:3],t)
def ax(axis,deg):
    a=np.array(axis,float);a/=np.linalg.norm(a);h=np.radians(deg)/2;return np.append(a*np.sin(h),np.cos(h))
def norm(q): q=np.asarray(q,float);return q/np.linalg.norm(q,axis=-1,keepdims=True)
def slerp(a,b,t):
    a=norm(a);b=norm(b);d=a@b
    if d<0:b=-b;d=-d
    if d>.9995:return norm(a+(b-a)*t)
    w=np.arccos(d);return (np.sin((1-t)*w)*a+np.sin(t*w)*b)/np.sin(w)
CL={}
for a in G['animations']:
    c={}
    for ch in a['channels']:
        s=a['samplers'][ch['sampler']]; c.setdefault(ch['target']['node'],{})[ch['target']['path']]=(acc(s['input'])[:,0],acc(s['output']))
    CL[a['name']]=c
def sample(clip,t):
    """local pose: node -> (T,R,S)"""
    P={}
    for i in order:
        ch=CL[clip].get(i,{}); out=[]
        for p,df in(('translation',[0,0,0]),('rotation',[0,0,0,1]),('scale',[1,1,1])):
            if p in ch:
                k,v=ch[p]; j=int(np.clip(np.searchsorted(k,t,'right')-1,0,max(len(k)-2,0)))
                if len(k)==1: out.append(v[0]);continue
                f=np.clip((t-k[j])/(k[j+1]-k[j]),0,1); out.append(slerp(v[j],v[j+1],f) if p=='rotation' else v[j]*(1-f)+v[j+1]*f)
            else: out.append(np.array(N[i].get(p,df),float))
        P[i]=out
    return P
def fk(P):
    W={}
    for i in order:
        T,R,S=P[i]
        if i in par and par[i] in W:
            pt,pr,ps=W[par[i]]; W[i]=(pt+qrot(pr,T*ps),norm(qmul(pr,R)),ps*S)
        else: W[i]=(np.array(T,float),norm(R),np.array(S,float))
    return W
def pe(W,n):
    p=W[idx['pe']]; return qrot(qinv(p[1]),W[idx[n]][0]-p[0])/p[2][0]
