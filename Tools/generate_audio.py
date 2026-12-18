"""Generate the six additional original clips outside the runtime asset tree."""
from pathlib import Path
import numpy as np, wave
root=Path(__file__).resolve().parents[1]/'Documentation/GeneratedSources/Audio'
root.mkdir(parents=True, exist_ok=True)
rng=np.random.default_rng(27)
for name,seconds,freq in [('blackhole',8,42),('solar',4,85),('transition',.7,180),('place',.25,660),('select',.15,880),('error',.25,160)]:
 sr=22050;t=np.arange(int(seconds*sr))/sr
 if name in ('blackhole','solar'):
  x=.09*np.sin(2*np.pi*freq*t)+.025*np.sin(2*np.pi*freq*1.5*t)+.008*rng.normal(size=t.shape)
  x*=np.minimum(1,t/.1)*np.minimum(1,(seconds-t)/.1)
 else:
  x=.18*np.sin(2*np.pi*(freq*t+(80 if name=='transition' else 0)*t*t))*np.exp(-t*9)*np.minimum(1,t/.01)
 with wave.open(str(root/(name+'.wav')),'wb') as f:
  f.setnchannels(1);f.setsampwidth(2);f.setframerate(sr);f.writeframes((np.clip(x,-.9,.9)*32767).astype('<i2').tobytes())
