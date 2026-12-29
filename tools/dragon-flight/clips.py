from gait import *; from out import save
FPS=30; H=62.
def near(d,w):
    """close to the ground: level body, tail up, feet reaching down"""
    q=dict(d); q['pitch']=14+.35*(d['pitch']-47); q['tail']=[-16-1.2*k+.5*(d['tail'][k]-4-3.*k) for k in range(11)]
    q['leg']=[14,66,58,117]; q['arm']=[-2,-24,-8,0]; q['neck']=[-6,8,-4,-22,-32]; q['splay']=12
    q['tw']=np.array(d['tw'])+12
    t=np.array(d['th']); q['th']=np.where(t<0,t*.22,t)+4
    return mix(d,q,w)
def idle(t): return sample('p01',t%3.5)
def takeoff():
    T0=.72;beats=[1.15,1.3,1.4];n=int(round((T0+sum(beats))*FPS));F=[];lift=[]
    for k in range(n+1):
        t=k/FPS
        j=sample('l03',min(t*.85,.62)) if t<T0+.4 else None
        u=t-T0; b=np.cumsum([0]+beats); 
        if u<0: ph=0
        else:
            i=min(np.searchsorted(b,u,'right')-1,2); ph=i+(u-b[i])/beats[i]
        g=max(u,0)/sum(beats); L=H*ease(g**1.05) + 0*g
        L+=(13*S(np.pi*np.clip(u/1.9,0,1))**1.2 if u>0 else 0)
        d=near(hover(ph%1),1-ease((L-14)/48)); d['dy']=d['dy']*ease(u/1.2)
        q=pose(d)
        F.append(q if j is None else blend(j,q,ease(u/.4) if u>0 else 0)); lift.append(L)
    return F,lift
def land():
    b=[1.4,1.25,1.05];T=sum(b)-.42;tail_=.95;n=int(round((T+tail_)*FPS));F=[];lift=[];cb=np.cumsum([0]+b)
    for k in range(n+1):
        t=k/FPS; i=min(np.searchsorted(cb,t,'right')-1,2); ph=i+(t-cb[i])/b[i]
        L=H*(1-ease(min(t/T,1)*.985+.015*0)); L=H*(1-ease(t/T))+9*S(np.pi*np.clip((t-1.1)/(T-1.1),0,1))
        d=near(hover(min(ph,2.6)%1),1-ease((L-14)/48)); d['dy']=d['dy']*ease((T-t)/1.) 
        q=pose(d); u=t-(T-.12)
        if u>0: q=blend(q,sample('l03',min(1.62+u*.58/(tail_+.12),2.2)),ease(u/.38))
        F.append(q);lift.append(L)
    return F,lift
def breath(T=2.8):
    n=int(T*FPS);F=[]
    for k in range(n+1):
        t=k/FPS; ph=(t/1.4)%1; d=hover(ph)
        back=ease(t/.6)*(1-ease((t-.6)/.35)); go=ease((t-.6)/.35)*(1-ease((t-2.15)/.55))
        d=mix(d,hover(ph,1),go)
        d['neck']=np.array(d['neck'])+back*np.array([10,22,26,14,20]); d['jaw']=d['jaw']+8*back
        if go>.5: d['neck'][4]+=2.5*S(t*17)*go
        F.append(pose(d))
    return F
LOOPS={'fly':(48,lambda k:pose(cruise(k/48))),'glide':(120,lambda k:pose(glide(k/120))),'hover':(42,lambda k:pose(hover(k/42)))}
def build():
    c={n:(FPS,[f(k) for k in range(m+1)]) for n,(m,f) in LOOPS.items()}
    lifts={}
    F,l=takeoff();c['takeoff']=(FPS,F);lifts['takeoff']=l
    F,l=land();c['land']=(FPS,F);lifts['land']=l
    c['breath']=(FPS,breath()); return c,lifts
def lifted(F,l):
    out=[]
    for P,h in zip(F,l):
        Q=dict(P);r=idx['root'];Q[r]=[P[r][0]+np.array([0,h,0.]),P[r][1],P[r][2]];out.append(Q)
    return out
if __name__=='__main__':
    c,l=build()
    # lowest vertex against the ground
    bones=[name[_s] for _s in G['skins'][0]['joints']]
    import pose as PM
    def low(P):
        W=fk(P); y=[]
        for k,b in enumerate(G['skins'][0]['joints']):
            v=PM._vv[PM._jj==k]
            if not len(v): continue
            M=PM._ib[k].reshape(4,4).T; v=(np.c_[v,np.ones(len(v))]@M.T)[:,:3]; T,R,s_=W[b]
            yy=np.array([ (T+qrot(R,x*s_))[1] for x in v]); y.append((yy.min(),name[b]))
        return min(y)
    print('idle',low(REST))
    for n in('takeoff','land'):
        F=lifted(c[n][1],l[n]); print(n,len(F),[(k,round(l[n][k]),round(low(F[k])[0],1),low(F[k])[1]) for k in range(0,len(F),5)])
        c[n]=(FPS,F)
    save(c,'/tmp/fly/o')
    # continuity
    for n,(f,F) in c.items():
        m=[max((2*np.degrees(np.arccos(min(1,abs(F[k][i][1]@F[k-1][i][1])))),name[i],k) for i in order) for k in range(1,len(F))]
        print(n,len(F),'fastest turn per frame',max(m))
