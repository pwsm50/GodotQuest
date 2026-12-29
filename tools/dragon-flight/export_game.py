"""the new clips as one small file for the game: bone turns only, no EverQuest art. WHO=nagafen|vox python3 export_game.py out.json"""
import sys
from escape import *
import escape as E
from legs import target
from out import save
def quick(n,shape,base=lambda t:hover((t/1.4)%1,.4)):
    D=[]
    for k in range(n+1):
        d=base(k/FPS); d['h']=d['dy']; shape(k/FPS,d); d['dy']=d['h']; D.append(d)
    h=[hover(k/42) for k in range(43)]
    for d in h: d['h']=d['dy']
    swing(h,[target(hover=1)]*43,loop=True); init={p:(h[0][p],(h[1][p]-h[-2][p])*FPS/2) for p in('leg_r','leg_l','arm_r','arm_l')}
    return D,init
def bump(t,a,b,c): return smooth(t,a,b)*(1-smooth(t,b,c))
def strike():
    """bites down from the air and rakes with his legs"""
    def f(t,d):
        back=bump(t,0,.26,.5); go=bump(t,.26,.50,1.05)
        d['neck']=np.array(d['neck'],float)+back*np.array([14,26,30,10,16])+go*np.array([-20,-34,-22,-14,6.]); d['jaw']=d['jaw']+30*bump(t,.1,.42,.56)
        d['pitch']=d['pitch']+8*back-10*go; d['dx']=-2*back+7*go; d['h']=d['h']+2.5*back-6*go
        d['tail']=[x+go*(4+.8*j)-back*3 for j,x in enumerate(d['tail'])]
    n=42; D,init=quick(n,f); tg=[]
    for k in range(n+1):
        g=bump(k/FPS,.24,.46,.95); tg.append(target(hover=1-g+1e-3,reach=2*g))
    return [pose(d) for d in swing(D,tg,init=init)]
def flinch():
    def f(t,d):
        g=bump(t,0,.12,.7); d['neck']=np.array(d['neck'],float)+g*np.array([10,16,12,-6,-20]); d['jaw']=d['jaw']+16*g
        d['pitch']=d['pitch']+7*g; d['roll']=d.get('roll',0)+9*g; d['dx']=-4*g; d['h']=d['h']+2*g
    D,init=quick(21,f); return [pose(d) for d in swing(D,[target(hover=1)]*22,init=init)]
def pack(F,fps,loop,travel):
    c={'fps':fps,'loop':loop,'bones':{}}; p=idx['pe']; base=REST[p][0]
    for i in order:
        q=np.array([norm(f[i][1]) for f in F])
        for j in range(1,len(q)):
            if q[j]@q[j-1]<0: q[j]*=-1
        r=norm(N[i].get('rotation',[0,0,0,1]))
        if np.abs(np.abs(q@r)-1).max()<1e-7: continue
        if np.abs(q-q[0]).max()<1e-4: q=q[:1]
        c['bones'][name[i]]=[int(x) for x in np.round(q*32767).ravel()]
    t=np.array([f[p][0]-base for f in F]); 
    c['travel' if travel else 'sway']=[round(float(x),2) for x in t.ravel()]
    return c
if __name__=='__main__':
    mx=0
    for i in order:
        for k,df in((0,[0,0,0]),(2,[1,1,1])): 
            e=np.abs(REST[i][k]-np.array(N[i].get(('translation','rotation','scale')[k],df),float)).max(); 
            if e>1e-3: print(name[i],k,e)
    out={}
    if WHO_=='nagafen':
        c,l=build()
        for n in('hover','fly','glide','breath'): out[n]=pack(c[n][1],FPS,n!='breath',False)
        out['strike']=pack(strike(),FPS,False,False); out['flinch']=pack(flinch(),FPS,False,False)
        save({'hover':c['hover'],'strike':(FPS,strike()),'flinch':(FPS,flinch())},'/tmp/fly/o2')
    F,n0=escape(); F=F[n0:]
    o,h=LAIR['org'],LAIR['hole']; e=pack(F,FPS,False,True); e['from']=[round(float(x),2) for x in o]; e['toward']=list(h); e['beat']=round(T0+E.G,3); out['escape_'+('naggy' if WHO_=='nagafen' else 'vox')]=e
    json.dump(out,open(sys.argv[1],'w'),separators=(',',':')); print({k:(len(v['bones']),len(next(iter(v.get('travel',v.get('sway')) for _ in [0])))//3) for k,v in out.items()})
