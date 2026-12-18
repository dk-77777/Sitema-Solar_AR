"""Refresh media records for the 5.0 release from reviewed local inputs."""
from pathlib import Path
from hashlib import sha256
import csv, json, math
from PIL import Image
r=Path(__file__).resolve().parents[1]
csvfile=r/'ASSET_MANIFEST.csv'
with csvfile.open(encoding='utf-8-sig') as f:
 reader=csv.DictReader(f)
 columns=reader.fieldnames
 records={row['title']:row for row in reader}
def entry(p,author,page,url,license,credit,dimensions,notes):
 records[p.stem]=dict(zip(columns,[p.stem,author,page,url,'2026-12-11',license,credit,dimensions,p.suffix[1:],p.stat().st_size,notes,sha256(p.read_bytes()).hexdigest()]))
def dims(f):
 with Image.open(f) as im:return '%dx%d'%im.size
textures=r/'Assets/Resources/Textures'
scope='https://www.solarsystemscope.com/textures/'
for p in sorted((textures/'Ultra').glob('*.jpg')):
 entry(p,'Solar System Scope / INOVE',scope,scope+'download/'+p.name.replace('ultra_','8k_'),'CC-BY-4.0','Solar System Scope / INOVE • CC BY 4.0',dims(p),'Unity max 4096x2048, mipmaps, Android ASTC 6x6, Ultra')
entry(r/'Assets/Resources/Audio/click_002.ogg','Kenney','https://kenney.nl/assets/interface-sounds','Interface Sounds 1.0 / Audio/click_002.ogg (temporary download link)','CC0-1.0','Optional Kenney','Mono 44100 Hz','Catalog click, decoded PCM, gain 0.17')
meshes=json.loads((r/'Documentation/Modeling/mesh-audit.json').read_text())
for p in sorted((r/'Assets/Models').glob('*.fbx')):
 n=sum(o['triangles'] for o in meshes[p.stem])
 entry(p,'Cosmic Observatory','Tools/review_models.py','','Project original','None',f'{n} triangles','Blender, UV, FBX, applied axes')
with csvfile.open('w',encoding='utf-8-sig',newline='') as f:
 writer=csv.DictWriter(f,fieldnames=columns)
 writer.writeheader()
 writer.writerows(records.values())
def astc(w,h):
 total=0
 while True:
  total+=16*math.ceil(w/6)*math.ceil(h/6)
  if max(w,h)==1:return total
  w=max(1,w//2)
  h=max(1,h//2)
def rgba(w,h):
 total=0
 while True:
  total+=w*h*4
  if max(w,h)==1:return total
  w=max(1,w//2)
  h=max(1,h//2)
for k in (1024,2048,4096):
 w=min(2048,k)
 def size(calc):return (13*calc(w,w//2)+calc(w,int(125*w/2048))+(4*calc(4096,2048) if k==4096 else 0))/2**20
 print('Profile',k,'ASTC MiB',round(size(astc),2),'RGBA32 MiB',round(size(rgba),2))
