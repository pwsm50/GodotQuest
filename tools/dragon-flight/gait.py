from pose import *
C=np.cos;S=np.sin;TAU=2*np.pi
def warp(p,k=.10):  # quicker downstroke, slower recovery
    return p+k*S(TAU*p)/TAU*1.0
def cruise(p,amp=1.,glide=0.):
    """p: beat phase, 0 = wings at the top, .5 = bottom"""
    a=TAU*warp(p,.9*.35)
    A=np.array([20,31,40,47,54])*amp; off=np.array([9,7,4,2,0]); lag=np.array([0,.03,.08,.15,.22])*TAU
    th=A*C(a-lag)+off
    v=S(a-lag)                       # >0 on the way down
    tw=-v*np.array([5,8,13,15,17])*amp+3
    up=np.clip(-S(a-.05*TAU),0,1)**1.3
    f=.50*up*min(1,amp*1.1)
    down=S(a)
    d=dict(th=th,tw=tw,fold=f,wa=2*C(a-1)*amp,ch=3*C(a-1.2)*amp,
      neck=[-26-3*C(a-1.4)*amp,-42-4*C(a-1.7)*amp,-55-3*C(a-2.)*amp,-66,-14+1.5*C(a-2.2)*amp],jaw=2,
      tail=[-3+ (2+.9*k)*C(a-.9-.42*k)*amp for k in range(11)],tyaw=[0.]*11,
      leg=[-62,48,-14,140],arm=[-26,6,-64,-20],pitch=3+1.5*C(a-.6)*amp,dy=-7*S(a-.35)*amp)
    return d
def glide(p):
    d=cruise(.0,0.); w=S(TAU*p);w2=S(TAU*2*p+1)
    d['th']=np.array([13,9,7,11,17])+np.array([1.5,2,2.5,3.5,5])*w+w2*np.array([0,0,.5,1.5,3]); d['tw']=np.array([2,1,0,-1,-2])+w2
    d['roll']=5*S(TAU*p); d['tyaw']=[(1+1.1*k)*S(TAU*p-.35*k) for k in range(11)]; d['tail']=[-2+(.6*k)*C(TAU*p-.4*k) for k in range(11)]
    d['neck']=[-28,-44+1.5*w,-57,-68,-14+3*w]; d['dy']=3*S(TAU*p+.6); d['pitch']=1
    return d
def hover(p,breath=0.):
    a=TAU*warp(p,.25); lag=np.array([0,.03,.08,.15,.22])*TAU
    A=np.array([24,34,42,50,58]); th=A*C(a-lag)+np.array([10,8,5,3,0]); v=S(a-lag)
    up=np.clip(-S(a-.3),0,1)**1.3
    d=dict(th=th,tw=-v*np.array([6,9,14,16,18])-22,fold=.55*up,wa=-3+2*C(a-1),ch=-9+3*C(a-1.2),
      neck=[-20-3*C(a-1.4),-10-3*C(a-1.7),-40,-72,-72],jaw=2,
      tail=[4+3.0*k+(1.5+.8*k)*C(a-.9-.42*k) for k in range(11)],tyaw=[(.7*k)*S(TAU*p-.35*k) for k in range(11)],
      leg=[-28+4*C(a-1),36+5*C(a-1.3),6+6*C(a-1.6),125],arm=[-30+4*C(a-1),-14+5*C(a-1.3),-62,-15],pitch=47+3*C(a-.8),dy=-9*S(a-.4),splay=12)
    if breath>0:
        d2=dict(d); d2['neck']=[-50,-72,-98,-114,-108]; d2['jaw']=36; d=mix(d,d2,breath)
    return d
