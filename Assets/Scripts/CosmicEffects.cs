using System.Collections.Generic;
using UnityEngine;
namespace Cosmic {
public class CosmicEffects:MonoBehaviour {
 public CosmicWorld World;readonly List<LineRenderer> arcs=new();Material material;float time;readonly Transform[] sparks=new Transform[32];
 void Start(){material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));material.color=new Color(1,.5f,.08f);for(int i=0;i<sparks.Length;i++){
 var spark=new GameObject("Plasma",typeof(MeshRenderer),typeof(MeshFilter));
 spark.GetComponent<MeshFilter>().sharedMesh=ExperienceCatalog.Current.rock;
 spark.GetComponent<Renderer>().sharedMaterial=material;
 sparks[i]=spark.transform;sparks[i].SetParent(transform,false);spark.SetActive(false);
 }
 for(int i=0;i<10;i++){var g=new GameObject("Proeminência solar");g.transform.SetParent(transform,false);var line=g.AddComponent<LineRenderer>();line.useWorldSpace=false;line.positionCount=24;line.widthMultiplier=.0008f;line.sharedMaterial=material;arcs.Add(line);}}
 void Update(){if(!World.Clock.Paused)time+=Time.deltaTime;
 for(int i=0;i<sparks.Length;i++){
 float t=1-World.Flare*.5f-i%4*.05f;
 bool show=World.Exploring&&!World.ReducedMotion&&t>0&&t<.84f&&i<World.ParticleCap;
 var spark=sparks[i];spark.gameObject.SetActive(show);if(!show)continue;
 float a=i*2.39996f+t*.25f;
 var ray=new Vector3(Mathf.Cos(a),.1f+.4f*Mathf.Sin(a*3),Mathf.Sin(a)).normalized;
 spark.localPosition=ray*(.043f+t*(.05f+.009f*(i%6)));
 spark.localScale=Vector3.one*.0038f*(1-t);
 }
 for(int i=0;i<arcs.Count;i++){arcs[i].gameObject.SetActive(World.Exploring&&!World.ReducedMotion&&i<(World.Quality==0?3:World.Quality==1?7:10));if(!arcs[i].gameObject.activeSelf)continue;for(int j=0;j<24;j++){float a=(float)j/23*Mathf.PI;float angle=i*2.399f;float radius=.043f+Mathf.Sin(a)*(.009f+.004f*Mathf.Sin(time+i)+.034f*Mathf.Sin(World.Flare*Mathf.PI*.5f));arcs[i].SetPosition(j,new Vector3(Mathf.Cos(angle)*Mathf.Sin(a)*radius,Mathf.Cos(a)*.043f,Mathf.Sin(angle)*Mathf.Sin(a)*radius));}}}
 void OnDestroy(){if(material)Destroy(material);}
}
}
