"""legs that hang, swing and push off: springs on every joint, feet that hold the ground"""
from gait import *
RT={'fly':([-66,60,-10,142],[-58,49,-18,130],[-32,2,-76,-26],[-22,-10,-64,-18]),
    'hover':([-49,66,12,128],[-35,48,2,116],[-35,-50,-104,-18],[-24,-36,-88,-22]),
    'near':([-24,70,36,126],[-10,58,26,116],[-26,-52,-98,-18],[-14,-38,-82,-20]),
    'reach':([-4,70,54,120],[6,60,46,114],[-14,-36,-44,-8],[-4,-26,-30,-4]),
    'tuck':([-74,82,-22,146],[-68,74,-28,140],[-44,-8,-92,-28],[-38,-14,-86,-24])}
W_=dict(leg=np.array([8.5,6.8,7.6,8.6]),arm=np.array([9.5,8.0,7.4,9.0])); ZT=.34
GAIN=dict(leg=np.array([-5.,15.,-17.,-15.]),arm=np.array([3.,-13.,-16.,-12.]))   # degrees at a strong beat
PG=dict(leg=np.array([-.35,.30,-.45,-.3]),arm=np.array([-.2,-.35,-.4,-.2]))       # share of the body's swing that a joint lags behind
def target(**w):
    s=sum(w.values()); return [sum(np.array(RT[k][i],float)*v for k,v in w.items())/s for i in range(4)]
def swing(D,tg,fps=30,loop=False,init=None):
    """D: parameter dicts with dy (and lift added in 'h'), tg: per frame 4 joint targets. Fills leg_r.. in D."""
    n=len(D); h=np.array([d['h'] for d in D],float); pit=np.array([d.get('pitch',0) for d in D],float)
    if loop: per=n-1; ha=np.concatenate([h[-3:-1],h,h[1:3]]);pa=np.concatenate([pit[-3:-1],pit,pit[1:3]])
    else: ha=np.concatenate([[h[0]]*2,h,[h[-1]]*2]);pa=np.concatenate([[pit[0]]*2,pit,[pit[-1]]*2])
    acc_=(ha[3:-1]-2*ha[2:-2]+ha[1:-3])*fps*fps; acc_=np.convolve(np.pad(acc_,2,mode='wrap' if loop else 'edge'),np.ones(5)/5,'valid'); pr=(pa[3:-1]-pa[1:-3])*fps/2
    drive=np.tanh(acc_/230)
    for side,(li,ai),lagk in(('r',(0,2),1.0),('l',(1,3),.86)):
        for part,ti in(('leg',li),('arm',ai)):
            w=W_[part]*lagk; x=np.array(tg[0][ti],float); v=np.zeros(4)
            if init and (part+'_'+side) in init: x,v=[np.array(q,float) for q in init[part+'_'+side]]
            for rep in range(6 if loop else 1):
                for k in range(n-1 if loop else n):
                    goal=np.array(tg[k][ti],float)+GAIN[part]*drive[k]*(1 if side=='r' else .85)-PG[part]*pr[k]*.18
                    for _ in range(4):
                        a=w*w*(goal-x)-2*ZT*w*v; v=v+a/fps/4; x=x+v/fps/4
                    D[k][part+'_'+side]=x.copy()
            if loop: D[-1][part+'_'+side]=D[0][part+'_'+side].copy()
    return D
def _between(a,b):
    a=a/np.linalg.norm(a);b=b/np.linalg.norm(b);c=np.cross(a,b); return norm(np.append(c,1+a@b))
def plant(P,side,foot,frot,w,chain=('th','ca','bo')):
    """hold the ankle at a spot on the ground, as far as the leg reaches; returns how much was missing"""
    if w<=0: return P,0
    W=fk(P); i=[idx[f'{b}_{side}'] for b in chain]; H,K,A=[W[j][0] for j in i]
    T=A*(1-w)+foot*w; a=np.linalg.norm(K-H);b=np.linalg.norm(A-K); d0=np.linalg.norm(T-H); d=np.clip(d0,abs(a-b)*1.05,(a+b)*.985)
    n=np.cross(K-H,A-K); n/=np.linalg.norm(n)
    # bend the knee to the right distance, then turn the thigh so that the ankle meets the spot
    cur=np.arccos(np.clip((K-H)@(A-K)/a/b,-1,1)); want=np.arccos(np.clip((d*d-a*a-b*b)/(2*a*b),-1,1))
    qk=ax(n,np.degrees(want-cur)); A2=K+qrot(qk,A-K); qh=_between(A2-H,T-H)
    P={**P}; wp=W[par[i[0]]][1]
    Rh=norm(qmul(qh,W[i[0]][1])); Rk=norm(qmul(qh,qmul(qk,W[i[1]][1]))); Rf=slerp(W[i[2]][1],frot,w)
    P[i[0]]=[P[i[0]][0],norm(qmul(qinv(wp),Rh)),P[i[0]][2]]; P[i[1]]=[P[i[1]][0],norm(qmul(qinv(Rh),Rk)),P[i[1]][2]]; P[i[2]]=[P[i[2]][0],norm(qmul(qinv(Rk),Rf)),P[i[2]][2]]
    return P,max(0,d0-d)
def ankle(P,side):
    W=fk(P)[idx['bo_'+side]]; return W[0].copy(),W[1].copy()

def angles(P,side,part):
    """the joint angles of a leg as the parameters count them"""
    W=fk(P); p=qinv(W[idx['pe']][1]); B=dict(leg=('th','ca','bo','t2'),arm=('bi','fo','fi','c2'))[part]; a=[]
    for b in B[:3]: x=qrot(qmul(p,W[idx[f'{b}_{side}']][1]),X); a.append(np.degrees(np.arctan2(x[1],x[0])))
    r=qrot(P[idx[f'{B[3]}_{side}']][1],X); return np.array(a+[np.degrees(np.arctan2(r[1],r[0]))])
def near_to(a,b): return b+(np.asarray(a)-b+180)%360-180
