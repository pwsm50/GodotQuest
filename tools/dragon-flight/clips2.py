from legs import *; from clips import near,idle,FPS
H=62.
CAP=lambda th,c:np.where(th>0,c*np.tanh(th/c),th)
def loop(fn,n,mix_):
    D=[]
    for k in range(n+1):
        d=fn(k/n); d['h']=d['dy']; d['splay']=d.get('splay',8)+1.5*S(TAU*k/n+1); D.append(d)
    return [pose(d) for d in swing(D,[target(**mix_)]*(n+1),loop=True)]
def smooth(t,a,b): return ease((t-a)/(b-a))
def stand_blend(D,T0,j_of,n,wt):
    pass
def flight(n,param,wmix,T0,first,most=11):
    """a take-off: `first(t)` is the crouch from the game's own jump until T0, then the parameters take over.
    The feet hold the ground until the legs are stretched, and swing on from there."""
    D=[param(k/FPS) for k in range(n+1)]; tg=[target(**wmix(k/FPS)) for k in range(n+1)]; k0=int(T0*FPS); P0=first(T0)
    feet={s:ankle(P0,s) for s in 'rl'}; out=[first(k/FPS) for k in range(k0+1)]
    for d in D:
        for i,p in enumerate(('leg_r','leg_l','arm_r','arm_l')): d[p]=tg[0][i]
    def body(k):
        t=k/FPS; b=ease((t-T0)/.40); q=pose(D[k])
        if b<1:
            j=first(t); a,z=j[idx['pe']][0],q[idx['pe']][0]; q=blend(j,q,b)
        return q
    arms={}; free={'r':None,'l':None}; last={}
    held=[]
    for k in range(k0+1,k0+most+1):          # both feet down
        q=body(k); miss=0
        for s in 'rl':
            if free[s] is not None: continue
            e=ease((k-k0)/(most-1)); spot,rot=feet[s]; q,m=plant(q,s,spot+np.array([1.6,3.4,0])*e,norm(qmul(ax(Z,-50*e),rot)),1)
            if (m>.5 and k-k0>4+(s=='l')) or k==k0+most: free[s]=k
        held.append(q)
        if free['r'] and free['l']: break
    kr=min(free['r'],free['l']); held=held[:kr-k0]; out+=held; a,b=held[-1],held[-3]; init={}
    for p,s,i in(('leg','r',0),('leg','l',1),('arm','r',2),('arm','l',3)):
        x=near_to(angles(a,s,p),np.array(tg[kr][i])); v=(x-near_to(angles(b,s,p),x))*FPS/2; init[f'{p}_{s}']=(x,np.clip(v,-260,260))
    swing(D[kr:],tg[kr:],init=init); LB=[i for i in order if name[i].split('_')[0] in('th','ca','bo','t1','t2','t3','bi','fo','fi','c1','c2','c3')]
    for k in range(kr+1,n+1):
        q=pose(D[k]); t=k/FPS; b=ease((t-T0)/.40)
        if b<1:
            m=blend(first(t),q,b); 
            for i in order:
                if i not in LB: q[i]=m[i]
        w=1-ease((k-kr)/9)
        if w>0:
            for i in LB: q[i]=[q[i][0],slerp(q[i][1],a[i][1],w),q[i][2]]
        out.append(q)
    print('feet leave the ground after',kr-k0,'frames'); return out,D
def takeoff():
    T0=.72;beats=[1.15,1.3,1.4];cb=np.cumsum([0]+beats);n=int(round((T0+cb[-1])*FPS)); lift=[]
    def param(t):
        u=max(t-T0,0); i=min(np.searchsorted(cb,u,'right')-1,2); ph=i+(u-cb[i])/beats[i]
        L=H*ease((u/cb[-1])**1.05)+13*S(np.pi*np.clip(u/1.9,0,1))**1.2
        w=1-ease((L-14)/48); d=near(hover(ph%1),w); d['dy']=d['dy']*ease(u/1.2); d['h']=d['dy']+L; d['dy']=d['h']; d['L']=L; d['w']=w; return d
    F,D=flight(n,param,lambda t:(lambda w:dict(near=w*.75,hover=1-w*.75))(param(t)['w']),T0,lambda t:sample('l03',min(t*.85,.62)))
    return F,[d['L'] for d in D]
def land():
    b=[1.4,1.25,1.05];T=sum(b)-.42;tail_=1.0;n=int(round((T+tail_)*FPS));cb=np.cumsum([0]+b);D=[];tg=[]
    for k in range(n+1):
        t=k/FPS; i=min(np.searchsorted(cb,t,'right')-1,2); ph=min(i+(t-cb[i])/b[i],2.6); L=H*(1-ease(t/T))+9*S(np.pi*np.clip((t-1.1)/(T-1.1),0,1))
        w=1-ease((L-14)/48); d=near(hover(ph%1),w); d['dy']=d['dy']*ease((T-t)/1.)+L; d['h']=d['dy']; d['L']=L; D.append(d); r=smooth(t,T-1.1,T-.35); tg.append(target(near=w*.75*(1-r)+.001,reach=2*r,hover=(1-w*.75)*(1-r)))
    # come in from the hover loop with its own swing
    h=[hover(k/42) for k in range(43)]
    for d in h: d['h']=d['dy']
    swing(h,[target(hover=1)]*43,loop=True); init={p:(h[0][p],(h[1][p]-h[-2][p])*FPS/2) for p in('leg_r','leg_l','arm_r','arm_l')}
    swing(D,tg,init=init); feet={s:ankle(REST,s) for s in 'rl'}; F=[]
    for k in range(n+1):
        t=k/FPS;q=pose(D[k]);u=t-(T-.12)
        if u>0:
            q=blend(q,sample('l03',min(1.62+u*.58/(tail_+.12),2.2)),ease(u/.42))
        for s,lag in(('r',0),('l',.07)):
            w=ease((t-(T-.34+lag))/.26)*(1-smooth(t,T+.45,T+.95))
            if w>0:
                a=1-ease((t-(T-.34+lag))/.40); q,_=plant(q,s,feet[s][0]+np.array([0,2.5,0])*a,norm(qmul(ax(Z,-28*a),feet[s][1])),w)
        F.append(q)
    return F,[d['L'] for d in D]
def breath():
    n=84;D=[]
    for k in range(n+1):
        t=k/FPS;d=hover((t/1.4)%1);back=ease(t/.6)*(1-ease((t-.6)/.35));go=ease((t-.6)/.35)*(1-ease((t-2.15)/.55)); d=mix(d,hover((t/1.4)%1,1),go)
        d['neck']=np.array(d['neck'])+back*np.array([10,22,26,14,20]); d['jaw']=d['jaw']+8*back
        if go>.5: d['neck'][4]+=2.5*S(t*17)*go
        d['h']=d['dy']-7*go+4*back; d['dy']=d['h']; D.append(d)
    h=[hover(k/42) for k in range(43)]
    for d in h: d['h']=d['dy']
    swing(h,[target(hover=1)]*43,loop=True); init={p:(h[0][p],(h[1][p]-h[-2][p])*FPS/2) for p in('leg_r','leg_l','arm_r','arm_l')}
    return [pose(d) for d in swing(D,[target(hover=1)]*(n+1),init=init)]
def unlift(F,L):
    out=[]
    for P,h in zip(F,L): Q=dict(P); i=idx['pe']; Q[i]=[P[i][0]-np.array([0,h,0]),P[i][1],P[i][2]]; out.append(Q)
    return out
def build():
    c={'fly':(FPS,loop(cruise,48,{'fly':1})),'glide':(FPS,loop(glide,120,{'fly':1})),'hover':(FPS,loop(hover,42,{'hover':1})),'breath':(FPS,breath())}
    l={}; F,l['takeoff']=takeoff(); c['takeoff']=(FPS,F); F,l['land']=land(); c['land']=(FPS,F); return c,l   # take-off and landing carry their height in the hips
def low(P):
    import pose as PM
    W=fk(P);y=[]
    for k,b in enumerate(G['skins'][0]['joints']):
        v=PM._vv[PM._jj==k]
        if len(v):
            M=PM._ib[k].reshape(4,4).T;v=(np.c_[v,np.ones(len(v))]@M.T)[:,:3];T,R,s_=W[b];q=R;t=2*np.cross(q[:3],v*s_);yy=(v*s_+q[3]*t+np.cross(q[:3],t)+T)[:,1];y.append((round(float(yy.min()),1),name[b]))
    return min(y)
if __name__=='__main__':
    c,l=build()
    for n in('takeoff','land'): print(n,[(k,low(c[n][1][k])) for k in range(0,len(c[n][1]),6)])
    for n,(f,F) in c.items():
        m=max((2*np.degrees(np.arccos(min(1,abs(F[k][i][1]@F[k-1][i][1])))),name[i],k) for i in order for k in range(1,len(F)) if name[i][:2] in('th','ca','bo','bi','fo','fi','pe')); print(n,len(F),'fastest leg turn',m)
    from out import save; save(c,'/tmp/fly/o')
