using System;
using UnityEngine;
namespace Cosmic {
[Serializable] public class PlanetData {
 public string name,texture; public float diameter,distance,period,radius,size; public Color color;
 public PlanetData(string n,string tex,float d,float au,float days,float r,float s,Color c){name=n;texture=tex;diameter=d;distance=au;period=days;radius=r;size=s;color=c;}
 public static PlanetData[] All = {
 new("Mercúrio","mercury",4879,0.387f,87.97f,.10f,.024f,Color.gray),
 new("Vênus","venus_surface",12104,.723f,224.7f,.15f,.037f,new Color(.85f,.64f,.35f)),
 new("Terra","earth_daymap",12756,1,365.256f,.20f,.041f,new Color(.2f,.5f,1)),
 new("Marte","mars",6792,1.524f,686.98f,.25f,.031f,new Color(.8f,.25f,.1f)),
 new("Júpiter","jupiter",142984,5.203f,4331f,.33f,.076f,new Color(.8f,.65f,.5f)),
 new("Saturno","saturn",120536,9.537f,10747f,.42f,.059f,new Color(.9f,.8f,.5f)),
 new("Urano","uranus",51118,19.191f,30589f,.50f,.048f,Color.cyan),
 new("Netuno","neptune",49528,30.069f,59800,.58f,.047f,new Color(.15f,.25f,.9f))};
}
[Serializable] public sealed class SimulationClock {
 public double Days {get;private set;} public bool Paused; public float Speed=1;
 public void Tick(float dt){if(!Paused) Days+=Math.Max(0,dt)*Speed*2;}
 public void Reset(){Days=0;}
 public static float Angle(double days,float period) => (float)(days/period*360%360);
}
}
