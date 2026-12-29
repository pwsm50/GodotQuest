from rig import *
Z=np.array([0,0,1.]); Y=np.array([0,1.,0]); X=np.array([1.,0,0])
REST=sample('p01',0)
# wing reference from the game's own jump clip, right wing, in body space
_W=fk(sample('l03',1.5)); _p=_W[idx['pe']]
wb=['w01','w02','w03','w04','w05','w12','w13','w14','w21','w22','w23']
nxt={'w01':'w02','w02':'w03','w03':'w04','w04':'w05','w12':'w13','w13':'w14','w21':'w22','w22':'w23'}
Rref={b:norm(qmul(qinv(_p[1]),_W[idx[b+'r']][1])) for b in wb}
# local direction of each bone (tip bones: along the farthest of their own points)
_s=G['skins'][0]; _ib=acc(_s['inverseBindMatrices'])
_vv=[];_jj=[]
for q in G['meshes'][0]['primitives']:
    a=q['attributes'];w=acc(a['WEIGHTS_0']);_vv.append(acc(a['POSITION']));_jj.append(acc(a['JOINTS_0'])[np.arange(len(w)),w.argmax(1)])
_vv=np.concatenate(_vv);_jj=np.concatenate(_jj)
def local(b):
    if b in nxt: return np.array(N[idx[nxt[b]+'r']]['translation'],float)
    k=_s['joints'].index(idx[b+'r']); M=_ib[k].reshape(4,4).T; v=(np.c_[_vv[_jj==k],np.ones((_jj==k).sum())]@M.T)[:,:3]
    return v[np.argmax((v**2).sum(1))]
LD={b:local(b)/np.linalg.norm(local(b)) for b in wb}
def frame(d,n):
    d=d/np.linalg.norm(d); n=n-d*(n@d); n/=np.linalg.norm(n); return np.stack([d,n,np.cross(d,n)],1)
def m2q(m):
    t=np.trace(m)
    if t>0: s=2*np.sqrt(t+1);q=[(m[2,1]-m[1,2])/s,(m[0,2]-m[2,0])/s,(m[1,0]-m[0,1])/s,s/4]
    else:
        i=int(np.argmax(np.diag(m)));j=(i+1)%3;k=(i+2)%3;s=2*np.sqrt(1+m[i,i]-m[j,j]-m[k,k]);q=[0]*4;q[i]=s/4;q[j]=(m[j,i]+m[i,j])/s;q[k]=(m[k,i]+m[i,k])/s;q[3]=(m[k,j]-m[j,k])/s
    return norm(q)
_ld=qrot(Rref['w21'],LD['w21']);_rd=qrot(Rref['w03'],LD['w03']);NREF=np.cross(_rd,_ld);NREF*=np.sign(NREF[1])
FREF={b:frame(qrot(Rref[b],LD[b]),NREF) for b in wb}
def wingq(b,phi,theta,tau):
    """phi: sweep forward of straight out, theta: up, tau: leading edge up"""
    p=np.radians(phi); q=qmul(ax(X,-theta),ax(Z,tau))
    d=qrot(q,[np.sin(p),0,np.cos(p)]); n=qrot(q,Y)
    return norm(qmul(m2q(frame(d,n)@FREF[b].T),Rref[b]))
# open wing sweep, folded sweep
OPEN=dict(w01=34,w02=44,w21=8,w22=-8,w23=-16,w12=-36,w13=-42,w14=-46,w03=-72,w04=-78,w05=-82)
FOLD=dict(w01=62,w02=74,w21=-48,w22=-62,w23=-70,w12=-68,w13=-76,w14=-80,w03=-84,w04=-90,w05=-94)
SEG=dict(w01=0,w02=1,w03=2,w12=2,w21=2,w04=3,w13=3,w22=3,w05=4,w14=4,w23=4)
def pose(p):
    """p: th[5] flap angles from shoulder to tip, tw[5], fold, neck[5]+head, jaw, tail pitch/yaw arrays, legs, root pitch/roll/yaw, dy"""
    P={i:[REST[i][0].copy(),REST[i][1].copy(),REST[i][2].copy()] for i in order}
    pe=idx['pe']; Rb={}
    def pit(a,yaw=0,splay=0): return qmul(ax(Y,yaw),qmul(ax(X,splay),ax(Z,a)))
    Rb['wa']=pit(p.get('wa',0)); Rb['ch']=pit(p.get('ch',0))
    for k,a in zip(['ne1','ne2','ne3','ne4','he'],p['neck']): Rb[k]=pit(a)
    Rb['ja']=qmul(Rb['he'],ax(Z,-p.get('jaw',2)))
    for k in range(11): Rb['ta%02d'%(k+1)]=pit(p['tail'][k],p['tyaw'][k])
    for s,sg in(('r',1),('l',-1)):
        L=p['leg_'+s] if 'leg_'+s in p else p['leg']; A=p['arm_'+s] if 'arm_'+s in p else p['arm']; sp=p.get('splay',8)
        Rb['th_'+s]=pit(L[0],0,-sg*sp); Rb['ca_'+s]=pit(L[1],0,-sg*sp*.3); Rb['bo_'+s]=pit(L[2])
        for t in '123': Rb[f't{t}_'+s]=qmul(Rb['bo_'+s],ax(Z,(-170 if L[3] is None else L[3])))
        Rb['bi_'+s]=pit(A[0],0,-sg*sp); Rb['fo_'+s]=pit(A[1]); Rb['fi_'+s]=pit(A[2])
        for t in '123': Rb[f'c{t}_'+s]=qmul(Rb['fi_'+s],ax(Z,A[3]))
        for b in wb:
            j=SEG[b]; f=float(np.broadcast_to(p['fold'],5)[j])
            q=wingq(b,OPEN[b]*(1-f)+FOLD[b]*f,p['th'][j],p['tw'][j])
            Rb[b+s]=q if s=='r' else q*np.array([-1,-1,1,1])
    for i in order:
        n=name[i]
        if n in Rb:
            pa=name[par[i]]; P[i][1]=norm(qmul(qinv(Rb[pa]),Rb[n]) if pa in Rb else Rb[n])
    P[pe][1]=norm(qmul(ax(Y,p.get('yaw',0)),qmul(ax(Z,p.get('pitch',0)),ax(X,p.get('roll',0)))))
    P[pe][0]=REST[pe][0]+np.array([p.get('dx',0),p.get('dy',0),p.get('dz',0)])
    return P
def blend(A,B,t):
    t=float(np.clip(t,0,1)); return {i:[A[i][0]*(1-t)+B[i][0]*t,slerp(A[i][1],B[i][1],t),A[i][2]*(1-t)+B[i][2]*t] for i in order}
def mix(a,b,t):
    return {k:(np.array(a[k],float)*(1-t)+np.array(b[k],float)*t) if k in a and k in b else (a.get(k,b.get(k))) for k in {**a,**b}}
def ease(t): t=np.clip(t,0,1);return t*t*(3-2*t)
