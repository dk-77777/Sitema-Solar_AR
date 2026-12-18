using UnityEngine;
using UnityEngine.Audio;
namespace Cosmic {
public class AudioDirector:MonoBehaviour {
 AudioSource ambient,hole,solar,fx,ui,feedback;AudioClip catalogClick,standardClick;float mix,lastClick=-1;bool previousHole;
 public float Master=1,Music=.2f,Effects=.5f,Interface=.5f;
 AudioSource Source(string clip,bool loop,bool spatial,string group){var o=new GameObject("Audio "+clip);o.transform.SetParent(transform,false);var source=o.AddComponent<AudioSource>();source.loop=loop;source.playOnAwake=false;source.spatialBlend=spatial?1:0;source.rolloffMode=AudioRolloffMode.Linear;source.minDistance=.05f;source.maxDistance=4;source.volume=0;source.clip=Resources.Load<AudioClip>("Audio/"+clip);var mixer=Resources.Load<AudioMixer>("Audio/CosmicMixer");if(mixer){var groups=mixer.FindMatchingGroups(group);if(groups.Length>0)source.outputAudioMixerGroup=groups[0];}if(loop)source.Play();return source;}
 void Awake(){Master=PlayerPrefs.GetFloat("master",.7f);Music=PlayerPrefs.GetFloat("music",.2f);Effects=PlayerPrefs.GetFloat("fx",.5f);Interface=PlayerPrefs.GetFloat("ui",.5f);ambient=Source("ambient",true,false,"Music");hole=Source("blackhole",true,false,"Music");solar=Source("solar",true,true,"Effects");fx=Source("eruption",false,true,"Effects");ui=Source("click",false,false,"Interface");standardClick=ui.clip;catalogClick=Resources.Load<AudioClip>("Audio/click_002");feedback=Source("place",false,false,"Interface");}
 public void Click(bool catalog=false){if(Time.unscaledTime-lastClick<.06f)return;lastClick=Time.unscaledTime;ui.clip=catalog?catalogClick:standardClick;ui.volume=Master*Interface*(catalog?.17f:.65f);ui.Play();}
 public void Feedback(string name){feedback.volume=Master*Interface;feedback.clip=Resources.Load<AudioClip>("Audio/"+name);feedback.Play();}
 public void Eruption(){fx.volume=Master*Effects*.45f;if(!fx.isPlaying)fx.Play();}
 public void UpdateState(CosmicWorld w){bool black=w&&w.BlackHole;if(black!=previousHole){previousHole=black;Feedback("transition");}mix=Mathf.MoveTowards(mix,black?1:0,Time.unscaledDeltaTime);float duck=w&&w.Clock.Paused?.2f:1;ambient.volume=Master*Music*(1-mix)*duck;hole.volume=Master*Music*mix*duck;fx.volume=w&&w.ActiveIndex<=1&&!w.Clock.Paused?Master*Effects*.45f:0;solar.volume=w&&w.ActiveIndex<=1?Master*Effects*.18f*(1-mix)*duck:0;if(w&&w.Sun){solar.transform.position=w.Sun.position;fx.transform.position=w.Sun.position;} }
 public void Save(){PlayerPrefs.SetFloat("master",Master);PlayerPrefs.SetFloat("music",Music);PlayerPrefs.SetFloat("fx",Effects);PlayerPrefs.SetFloat("ui",Interface);PlayerPrefs.Save();}
}
}
