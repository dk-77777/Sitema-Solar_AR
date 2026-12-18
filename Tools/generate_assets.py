"""Original stylized assets, deterministic seed. Not observational planetary maps."""
from pathlib import Path
import csv, math, random, struct, wave, hashlib
import numpy as np
from PIL import Image
ROOT=Path(__file__).resolve().parents[1]
OUT=ROOT/'Documentation/GeneratedSources'
OUT.mkdir(exist_ok=True,parents=True)
rng=np.random.default_rng(777)
h,w=512,1024
y,x=np.mgrid[0:h,0:w];u=x/w*2*np.pi;v=y/h*np.pi
noise=np.zeros((h,w))
for frequency in (2,5,11,23,47):
 phase=rng.random(3)*6
 noise+=np.sin(np.cos(u)*frequency*np.sin(v)+phase[0])*np.cos(np.sin(u)*frequency*np.sin(v)+phase[1])*np.sin(np.cos(v)*frequency+phase[2])/math.sqrt(frequency)
noise=(noise-noise.min())/(noise.max()-noise.min())
palettes={'sun':[(170,25,2),(255,205,50)],'mercury':[(46,40,38),(166,158,145)],'venus_surface':[(101,57,24),(224,177,95)],'earth_daymap':[(12,42,91),(51,115,62)],'mars':[(70,20,13),(196,101,60)],'jupiter':[(116,66,46),(227,197,160)],'saturn':[(146,122,74),(228,210,153)],'uranus':[(83,158,175),(157,215,221)],'neptune':[(19,39,116),(67,101,211)],'moon':[(65,64,60),(171,169,159)],'earth_clouds':[(0,0,0),(255,255,255)]}
rows=[]
def save(name,pixels,description):
 path=OUT/'Textures'/f'{name}.png';path.parent.mkdir(parents=True,exist_ok=True);Image.fromarray(pixels.astype('uint8')).save(path)
 rows.append([name,'Original procedural asset','Tools/generate_assets.py','','2026-12-11','CC0-1.0','None',f'{w}x{h}' if pixels.ndim>1 else '',path.suffix,path.stat().st_size,description,hashlib.sha256(path.read_bytes()).hexdigest()])
for name,(a,b) in palettes.items():
 field=noise.copy()
 if name in ('jupiter','saturn','uranus','neptune'):field=np.clip(.5+.3*np.sin(v*35+noise*5)+.2*(noise-.5),0,1)
 rgb=np.array(a)+(np.array(b)-a)*field[:,:,None]
 if name=='earth_daymap':
  land=noise>.52;rgb=np.where(land[:,:,None],np.array([40,90,32])+noise[:,:,None]*55,np.array([8,30,80])+noise[:,:,None]*40);ice=np.abs(np.cos(v))>.96;rgb[ice]=[210,225,235]
 if name=='earth_clouds':
  rgba=np.zeros((h,w,4));rgba[:,:,:3]=255;rgba[:,:,3]=np.clip((noise-.57)*600,0,180);rgb=rgba
 save(name,rgb,'Stylized synthetic map; not NASA imagery or geographically accurate.')
night=np.zeros((h,w,3));lights=(noise>.52)&(rng.random((h,w))>.995);night[lights]=[255,180,65];save('earth_nightmap',night,'Synthetic artistic city lights, no geographic claim.')
for name,freq,seconds,gain in [('click',880,.08,.18),('eruption',65,1.8,.3),('ambient',55,8,.12)]:
 sr=22050;t=np.arange(int(sr*seconds))/sr
 if name=='ambient':samples=(np.sin(2*np.pi*freq*t)+.4*np.sin(2*np.pi*82.5*t)+.2*np.sin(2*np.pi*110*t))*gain*np.sin(np.pi*t/seconds)**2
 elif name=='eruption':samples=rng.normal(0,.2,t.shape)*np.exp(-t*2)+np.sin(2*np.pi*(freq*t-8*t*t))*gain*np.exp(-t*3)
 else:samples=np.sin(2*np.pi*freq*t)*gain*np.exp(-t*70)
 samples=np.clip(samples,-.95,.95);path=OUT/'Audio'/f'{name}.wav';path.parent.mkdir(parents=True,exist_ok=True)
 with wave.open(str(path),'wb') as f:f.setnchannels(1);f.setsampwidth(2);f.setframerate(sr);f.writeframes((samples*32767).astype('<i2').tobytes())
 rows.append([name,'Original synthesized sound','Tools/generate_assets.py','','2026-12-11','CC0-1.0','None','Mono 22050 Hz','WAV',path.stat().st_size,'Artistic sound design',hashlib.sha256(path.read_bytes()).hexdigest()])
with (OUT/'SYNTHETIC_MANIFEST.csv').open('w',newline='') as f:
 writer=csv.writer(f);writer.writerow(['title','author','page_url_or_source','download_url','acquired_date','license','attribution','resolution','format','bytes','modifications_or_notes','sha256']);writer.writerows(rows)
print(f'Generated {len(rows)} original assets.')
