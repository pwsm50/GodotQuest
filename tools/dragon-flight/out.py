"""write new clips to a glTF: clips = {name:(fps,[pose,...])}"""
from rig import *
import copy,os
def save(clips,path):
    g=copy.deepcopy(G)
    if WHO=='vox':                      # her white skin: the same file names with 01 in the middle
        for im in g['images']:
            u=im['uri']; v=u[:-8]+'01'+u[-6:]
            if os.path.exists(D+v): im['uri']=v
            else: print('no white',u)
    buf=bytearray(B); g['animations']=[]
    def add(arr,typ):
        arr=np.asarray(arr,np.float32)
        while len(buf)%4: buf.append(0)
        g['bufferViews'].append({'buffer':0,'byteOffset':len(buf),'byteLength':arr.nbytes}); buf.extend(arr.tobytes())
        a={'bufferView':len(g['bufferViews'])-1,'componentType':5126,'count':len(arr),'type':typ}
        if typ=='SCALAR': a['min']=[float(arr.min())];a['max']=[float(arr.max())]
        g['accessors'].append(a); return len(g['accessors'])-1
    for n,(fps,F) in clips.items():
        an={'name':n,'samplers':[],'channels':[]}; ti=add(np.arange(len(F))/fps,'SCALAR')
        for i in order:
            for k,p,t in((0,'translation','VEC3'),(1,'rotation','VEC4'),(2,'scale','VEC3')):
                v=np.array([f[i][k] for f in F])
                if p=='rotation':
                    for j in range(1,len(v)):
                        if v[j]@v[j-1]<0:v[j]*=-1
                an['samplers'].append({'input':ti,'output':add(v,t),'interpolation':'LINEAR'})
                an['channels'].append({'sampler':len(an['samplers'])-1,'target':{'node':i,'path':p}})
        g['animations'].append(an)
    g['buffers'][0].update(uri='new.bin',byteLength=len(buf))
    os.makedirs(path,exist_ok=True); open(path+'/new.bin','wb').write(buf); json.dump(g,open(path+'/new.gltf','w'))
    if not os.path.exists(path+'/Textures'): os.symlink(D+'Textures',path+'/Textures')
