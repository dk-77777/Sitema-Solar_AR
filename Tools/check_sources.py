"""Static checks only: does not compile Unity assemblies or validate Android."""
from pathlib import Path
import csv,hashlib,json,sys
r=Path(__file__).resolve().parents[1]
for p in [r/'Packages/manifest.json',*r.glob('Assets/**/*.asmdef')]:json.loads(p.read_text())
print('JSON package/assembly declarations: valid')
with (r/'ASSET_MANIFEST.csv').open(encoding='utf-8-sig') as f:
 rows=list(csv.DictReader(f))
 for row in rows:
  candidates=list((r/'Assets').glob('**/'+row['title']+'.'+row['format'].lower()))
  assert len(candidates)==1,row['title']
  assert hashlib.sha256(candidates[0].read_bytes()).hexdigest()==row['sha256'],row['title']
print(f'Asset manifest: {len(rows)} files verified by SHA-256')
from PIL import Image
import wave,numpy as np
for p in (r/'Assets/Resources').rglob('*'):
 if p.suffix not in {'.png','.jpg'}:continue
 im=Image.open(p);im.load()
for p in (r/'Assets/Resources/Audio').glob('*.wav'):
 with wave.open(str(p)) as f:
  assert f.getnchannels()==1
  data=np.frombuffer(f.readframes(f.getnframes()),dtype='<i2')
  assert np.max(np.abs(data.astype(np.int32)))<32767
print('PNG/JPEG decode / mono WAV digital peak: passed (no listening test)')
