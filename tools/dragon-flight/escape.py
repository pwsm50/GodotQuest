"""the way out of his lair: f = feet towards the hole (it is 79 away), up = feet"""
from clips2 import *
# where: start (feet, as in the zone file: x, height, z), middle of the hole, how far the hips travel to stand under it
LAIR={'nagafen':dict(org=(1394-20*.822,104.8,-870+20*.569),hole=(1329,-825),far=59),
      'vox':dict(org=(-857,21.9,-261),hole=(-925,-266),far=69)}[__import__('rig').WHO]
FH=79.; HIT=1.5; PRE=.6
B=[1.1,1.15,1.3,1.1,.95,1.15,1.2,1.25,1.25]       # beats: leap, forward, roar, gather, great beat, then outside
cb=np.cumsum([0]+B); T0=.72
def curve(t,pts):
    """smooth curve through (time,value) points"""
    x=np.array([p[0] for p in pts],float);y=np.array([p[1] for p in pts],float); m=np.zeros(len(x)); s=np.diff(y)/np.diff(x)
    for i in range(1,len(x)-1): m[i]=0 if s[i-1]*s[i]<=0 else 2*s[i-1]*s[i]/(s[i-1]+s[i])
    t=np.clip(t,x[0],x[-1]); i=int(np.clip(np.searchsorted(x,t,'right')-1,0,len(x)-2)); h=x[i+1]-x[i];u=(t-x[i])/h
    return (2*u**3-3*u**2+1)*y[i]+(u**3-2*u*u+u)*h*m[i]+(-2*u**3+3*u*u)*y[i+1]+(u**3-u*u)*h*m[i+1]
G=cb[4]; END=cb[-1]     # the great beat starts at G
LIFT=[(0,0),(.55,9),(1.1,19),(cb[2],25),(cb[3],28),(G-.5,38),(G-.06,36),(G+.12,47),(G+.3,74),(G+.5,103),(G+.75,152),(G+1.05,200),(G+1.5,254),(G+2.4,330),(END,540)]
FWD=[(0,0),(.3,4),(1.1,36),(cb[2],66),(cb[3],76),(G-.1,86),(G+.3,92),(G+.8,89),(G+1.4,90),(G+2.6,104),(END,220)]
WHO_=__import__('rig').WHO
if WHO_=='vox':     # walls to the left of the hole: she gathers in front of it and shoots in at a slant
    FWD=[(0,0),(.3,2),(1.1,14),(cb[2],22),(cb[3],25),(G-.1,30),(G+.12,42),(G+.3,56),(G+.5,65),(G+.8,69),(G+1.4,71),(G+2.6,84),(END,200)]
PITCH=[(0,14),(1.1,16),(cb[2],30),(cb[3],27),(G-.5,40),(G-.05,56),(G+.22,82),(G+.6,88),(G+1.2,80),(G+2.2,55),(END,30)]
def raw(u):
    i=min(np.searchsorted(cb,u,'right')-1,len(B)-1); ph=min(i+(u-cb[i])/B[i],len(B)-1e-6); v=u-G
    L=curve(u,LIFT); a=hover(ph%1); w=1-smooth(u,cb[3]+.2,G-.1); d=near(a,w); d['dy']=d['dy']*1.
    c=cruise(ph%1); d=mix(d,c,smooth(v,2.0,3.0))
    go=smooth(u,cb[2]+.10,cb[2]+.45)*(1-smooth(u,cb[3]-.30,cb[3]+.15)); r=dict(d); r['neck']=[-34,-40,-62,-88,-80+3*S(u*19)]; r['jaw']=36; d=mix(d,r,go)
    d['th']=CAP(np.array(d['th'],float),34 if v<0 else 46); d['fold']=np.ones(5)*(float(d['fold'])+(.95-.85*float(d['fold']))*(1-smooth(u,.6,1.7))); d['tw']=np.array(d['tw'],float)
    d['fold']=np.maximum(d['fold'],.24*smooth(u,.8,1.4)*(1-smooth(v,1.3,1.8)))
    p0=curve(u,PITCH); e=1.25*max(p0-24,0)*smooth(u,cb[3],G-.4)*(1-smooth(v,.2,.45)); d['tail']=[x-1.25*e*min(1,(j+1)/4) for j,x in enumerate(d['tail'])]
    d['pitch']=p0; d['L']=L; d['w']=w; d['v']=v; d['ph']=ph; return d
# the launch: what each part is after, from which moment (seconds around the great beat); springs do the travelling
COIL,STROKE,SHUT,OPEN_=-.42,-.04,.17,1.12
def goals(v,d):
    th,tw,fo=np.array(d['th']),np.array(d['tw']),np.array(d['fold']); nk=np.array(d['neck'],float); wa,ch=float(d['wa']),float(d['ch'])
    if COIL<=v<STROKE: th=np.array([26,31,33,32,30.]);tw=np.ones(5)*-14;fo=np.array([.4,.5,.65,.7,.7]);nk=np.array([22,30,16,-14,0.]);wa,ch=-7,-10
    elif STROKE<=v<SHUT: th=np.array([-34,-50,-60,-66,-70.]);tw=np.array([-14,-22,-30,-34,-36.]);fo=np.array([.5,.55,.6,.55,.5]);nk=np.array([-44,-68,-80,-84,-24.]);wa,ch=9,10
    elif SHUT<=v<OPEN_: th=np.array([-14,-34,-46,-50,-52.]);tw=np.zeros(5);fo=np.ones(5)*1.5;nk=np.array([-34,-56,-66,-76,-22.]);wa,ch=0,0
    if .05<v<OPEN_+.5:                      # a wave runs from the head to the tail while he shoots up
        e=smooth(v,.05,.3)*(1-smooth(v,OPEN_,OPEN_+.5)); f=lambda lag:S(TAU*1.7*v-lag)
        nk=nk+e*np.array([9*f(1.5),11*f(1.1),12*f(.7),11*f(.35),8*f(0)]); ch+=e*8*f(1.9); wa+=e*7*f(2.3)
    return th,tw,fo,nk,wa,ch
def table():
    n=int((T0+END)*FPS)+2; T=[raw(max(k/FPS-T0,0)) for k in range(n)]
    SW=np.array([31,28,23,18.5,15.5]); ZW=.60; SN=np.array([15,17,19,21,23.]); st=np.array([15-.95*j for j in range(11)])
    x=None; sub=10; h=1/FPS/sub
    tx=np.array(T[0]['tail'],float)+T[0]['pitch']; tv=np.zeros(11); yx=np.zeros(11); yv=np.zeros(11); roll_=0
    for k,d in enumerate(T):
        v=d['v']; W=smooth(v,-.75,COIL)*(1-smooth(v,OPEN_+.55,OPEN_+1.0)); g=goals(v,d)
        if x is None or W==0: x=[np.array(q,float) for q in g]; vel=[np.zeros_like(q) for q in x]
        for _ in range(sub):
            for i,(w,z) in enumerate(((SW,ZW),(SW*.8,.7),(SW*.95,.66),(SN,.6),(14.,.6),(14.,.6))):
                acc=w*w*(np.asarray(g[i])-x[i])-2*z*w*vel[i]; vel[i]=vel[i]+acc*h; x[i]=x[i]+vel[i]*h
        for i,p in enumerate(('th','tw','fold','neck','wa','ch')): d[p]=np.asarray(d[p],float)*(1-W)+x[i]*W
        # the roll: once around his own length on the way through the hole
        r=360*smooth(v,.06,1.22); rr=(r-roll_)*FPS; roll_=r
        # the tail keeps its own direction for a moment when the body swings round, joint after joint
        goal=np.array(d['tail'],float)+d['pitch']; side=np.array([-(.018+.004*j)*rr for j in range(11)])*(1-smooth(v,1.2,1.5))
        for _ in range(sub):
            a=st*st*(goal-tx)-2*.42*st*tv; tv+=a*h; tx+=tv*h; a=st*st*(side-yx)-2*.4*st*yv; yv+=a*h; yx+=yv*h
        W2=smooth(v,-.75,-.4)*(1-smooth(v,2.2,3)); lagged=tx-d['pitch']
        d['tail']=list(np.array(d['tail'],float)*(1-W2)+lagged*W2); d['tyaw']=list(np.array(d['tyaw'],float)*(1-W2)+yx*W2)
        u=v+G; k_=smooth(v,.1,.35)*(1-smooth(v,OPEN_,OPEN_+.45)); sway=ease(u/1.2)*(1-smooth(v,-.45,-.2)*(1-smooth(v,1.6,2.4)))
        d['dy']=d['L']+d['dy']*sway*.75; d['h']=d['dy']; f=curve(u,FWD); d['dx']=(f*59/79 if f<79 else f-20) if WHO_=='nagafen' else f; d['dz']=5*S(TAU*(v-.1)/1.5)*smooth(v,.05,.3)*(1-smooth(v,1.1,1.6))
        d['pitch']=d['pitch']+1.5*C(TAU*d['ph']-.8)*sway; d['roll']=r+3*S(TAU*u/3.1)*sway-14*smooth(v,1.5,2.2)*(1-smooth(v,2.6,3.6)); d['k']=k_; d['splay']=d.get('splay',8)*(1-.6*k_)
    return T
TAB=table()
def param(t): return dict(TAB[min(int(round(t*FPS)),len(TAB)-1)])
def wm(t):
    d=param(t); v=d['v']; k=d['k']; coil=smooth(v,COIL-.1,STROKE)*(1-smooth(v,STROKE,.05)); kick=smooth(v,STROKE,.04)*(1-smooth(v,.2,.42)); f=smooth(v,1.6,2.6)*(1-k)
    rest=max(1-k-coil-kick-f,0); n=d['w']*.75*rest; return dict(near=n+1e-4,hover=rest-n,tuck=k*(1-kick)+coil,fly=f+kick*1.4)
def escape():
    n=int((T0+END)*FPS); hit=lambda t:sample('d02',t)
    F,D=flight(n,param,wm,T0,lambda t:sample('l03',min(t*.85,.62)))
    pre=[idle(k/30) for k in range(int(PRE*30))]+[blend(idle(PRE+k/30),sample('d02',k/30),ease(k/5)) for k in range(int(HIT*30))]
    last=pre[-1]; F=[blend(last,P,ease(k/6)) if k<6 else P for k,P in enumerate(F)]
    return pre+F,len(pre)
if __name__=='__main__':
    from out import save
    c,l=build(); F,n0=escape(); c['escape']=(FPS,F); P_={'nagafen':'/tmp/fly/film','vox':'/tmp/fly/film_vox'}[__import__('rig').WHO]; save(c,P_); json.dump({n:len(f) for n,(_,f) in c.items()},open(P_+'/len.json','w')); print({n:len(f) for n,(_,f) in c.items()},'great beat at frame',n0+(T0+G)*30)
    # does he touch the rock? from the hips to every far point of the wings, tail and head
    from lair import hits
    import pose as PM
    o_,h_=LAIR['org'],LAIR['hole']; yaw=np.arctan2(-(h_[1]-o_[2]),h_[0]-o_[0]); print('yaw',yaw); far=[]
    for b in G_JOINTS if 'G_JOINTS' in globals() else [idx[x] for x in('w05r','w14r','w23r','w22r','w05l','w14l','w23l','w22l','w03r','w03l','he','ta11','ta07','t2_r','t2_l')]:
        k=__import__('rig').G['skins'][0]['joints'].index(b); v=PM._vv[PM._jj==k]; M=PM._ib[k].reshape(4,4).T; v=(np.c_[v,np.ones(len(v))]@M.T)[:,:3]; far.append((b,v[np.argmax((v**2).sum(1))]))
    cy,sy=np.cos(yaw),np.sin(yaw); R=np.array([[cy,0,sy],[0,1,0],[-sy,0,cy]]); org=np.array(LAIR['org'])
    for k in range(n0+20,len(F),1):
        W=fk(F[k]); h=R@W[idx['pe']][0]+org; bad=[]
        for b,v in far:
            T,r,s=W[b]; p=R@(T+qrot(r,v*s))+org; d=(p-h)/10; L=np.linalg.norm(d); x=hits(h/10,d/L)
            if len(x) and x[0]<L-.05: bad.append((name[b],round((L-x[0])*10)))
        u=(k-n0)/30-T0; print(k,'u%.2f'%(u-__import__('escape').G),'hips',h.round().tolist(),bad) if bad or k%15==0 else None
