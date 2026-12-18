using System.Collections.Generic;
using UnityEngine;
namespace Cosmic {
public partial class CosmicWorld : MonoBehaviour {
 public SimulationClock Clock=new(); public bool BlackHole,ReducedMotion; public int Quality=1; public float Mass=1,DiskSpeed=1,Glow=1; public bool Jets=false;
 public Transform Solar,Hole; public readonly List<Transform> Bodies=new(); readonly List<Transform> disks=new(),matter=new(); readonly List<Vector3> seeds=new();
 Transform sun,moon,clouds,comet,venusCloud,jetNorth,jetSouth;  Material glow,diskMaterial; float flare,visual,diskPhase;public float Flare=>flare;public bool Exploring=>ActiveIndex==0;
 readonly Dictionary<string,Material> shared=new();
  readonly List<Material> owned=new();int appliedQuality=-1;readonly List<Transform> asteroids=new();readonly List<Mesh> meshes=new();readonly List<Transform> satellites=new();readonly List<int> satelliteParents=new();
 Material MaterialFor(string shader){var m=new Material(Shader.Find(shader));owned.Add(m);return m;}
 Transform Shell(Transform parent,float size,Color color){var s=Sphere("Atmosfera",parent,Vector3.zero,size,color);Destroy(s.GetComponent<Collider>());var m=MaterialFor("Cosmic/Atmosphere");m.SetColor("_Tint",color);s.GetComponent<Renderer>().sharedMaterial=m;return s;}
 public Transform Sphere(string n,Transform parent,Vector3 p,float diameter,Color c,string texture="",bool emissive=false){
 var g=Instantiate(catalog.planet);g.name=n;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=Vector3.one*diameter;
 bool reuse=n=="Asteroide"||n=="Matéria";if(reuse)g.GetComponent<MeshFilter>().sharedMesh=catalog.rock;if(reuse&&shared.TryGetValue(n,out var existing)){g.GetComponent<Renderer>().sharedMaterial=existing;return g.transform;}
 var m=new Material(Shader.Find("Cosmic/Planet"));if(reuse)shared.Add(n,m);owned.Add(m);m.SetColor("_Tint",c);m.SetFloat("_Kind",texture switch {"moon"=>1,"mercury"=>1,"mars"=>2,"venus_atmosphere"=>3,"jupiter"=>4,"uranus"=>5,"neptune"=>6,_=>0});m.SetFloat("_Emission",emissive?1.8f:0);
 var tex=texture.Length>0?Resources.Load<Texture2D>("Textures/"+texture):null;if(tex){if(texture=="sun"||texture=="earth_daymap"||texture=="mars"||texture=="jupiter")maps.Add((m,texture,tex));m.mainTexture=tex;m.SetColor("_Tint",Color.white);} if(texture=="earth_daymap"){m.SetFloat("_Earth",1);m.SetTexture("_Night",Resources.Load<Texture2D>("Textures/earth_nightmap"));}
 g.GetComponent<Renderer>().sharedMaterial=m;return g.transform;}
 Transform Ring(Transform parent,float radius,Color c,int segments=128,float width=.0015f){var g=Instantiate(catalog.orbit,parent);var l=g.GetComponent<LineRenderer>();l.useWorldSpace=false;l.loop=true;l.positionCount=segments;l.widthMultiplier=width;var m=new Material(Shader.Find("Universal Render Pipeline/Unlit"));owned.Add(m);m.color=c;l.sharedMaterial=m;for(int i=0;i<segments;i++){float a=i*Mathf.PI*2/segments;l.SetPosition(i,new Vector3(Mathf.Cos(a)*radius,0,Mathf.Sin(a)*radius));}return g.transform;}

 Transform sunHalo,lens; Material sunAura,holeAura;
 Transform Halo(Transform parent,float diameter,bool black,out Material material){
 var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);quad.name=black?"Lente local":"Corona";
 Destroy(quad.GetComponent<Collider>());quad.transform.SetParent(parent,false);quad.transform.localScale=Vector3.one*diameter*2.5f;
 material=MaterialFor("Cosmic/Halo");material.SetFloat("_Mode",black?1:0);quad.GetComponent<Renderer>().sharedMaterial=material;return quad.transform;
 }
 Vector3 lightAxis=new Vector3(-.94f,.5f,-.54f);
 public Vector3 LightAxis=>lightAxis.normalized;
 float touched=-10;
 readonly float[] tilt={0,3,-23.4f,-25,3,-26.7f,98,28};
 public static float CenterHeight(int id)=>id==0?.09f:id==11?.27f:id==7?.242f:.193f;
 public void SetLighting(Quaternion orientation){
    lightAxis=orientation*new Vector3(-.94f,.5f,-.54f);
 }
 public void Touch(){touched=Time.unscaledTime;}
 public void Spin(Transform viewer,Vector2 delta){
    Touch();
    Focus.rotation=Quaternion.AngleAxis(-delta.x,viewer.up)*Quaternion.AngleAxis(delta.y,viewer.right)*Focus.rotation;
 }
 public void ResetView(){
    Focus.localRotation=Quaternion.identity;
    if(Body)Body.localRotation=ActiveIndex is 1 or 10?Quaternion.identity:DefaultRotation(ActiveIndex-2);
 }
 Quaternion DefaultRotation(int i)=>Quaternion.Euler(0,0,tilt[i])*Quaternion.Euler(0,i==2?185:30,0);
 public void Initialize(int id){
 catalog=ExperienceCatalog.Current;Solar=Instantiate(catalog.items[0].prefab).transform;Solar.SetParent(transform,false);Solar.localPosition=Vector3.up*.09f;
 Hole=Instantiate(catalog.items[11].prefab).transform;Hole.SetParent(transform,false);Hole.localPosition=Vector3.up*.27f;Hole.localScale=Vector3.one*2.2f;
 Focus=new GameObject("Astro").transform;Focus.SetParent(transform,false);
 for(int i=0;i<8;i++)Bodies.Add(null);
 Solar.gameObject.SetActive(false);Hole.gameObject.SetActive(false);
 ShowItem(id);gameObject.AddComponent<QualityController>();
 }
 void PrepareBody(int i){
 if(Bodies[i])return;
 var d=PlanetData.All[i];var b=Sphere(d.name,Solar,new Vector3(d.radius,0,0),d.size,d.color,d.texture);
 b.localRotation=Quaternion.Euler(0,0,tilt[i])*Quaternion.Euler(0,i==2?185:30,0);
 Bodies[i]=b;
 if(i==5){b.GetComponent<Renderer>().sharedMaterial.SetFloat("_Saturn",1);var mesh=CosmicVisuals.Annulus(.65f,1.15f);meshes.Add(mesh);var m=MaterialFor("Cosmic/Rings");m.mainTexture=Resources.Load<Texture2D>("Textures/saturn_ring_alpha");var ring=CosmicVisuals.Ring(b,mesh,m,"Anéis de Saturno");ring.localRotation=Quaternion.identity;}
 if(i==1){venusCloud=Sphere("Nuvens de Vênus",b,Vector3.zero,1.015f,Color.white,"venus_atmosphere");Destroy(venusCloud.GetComponent<Collider>());}
 if(i==2){var cloud=Sphere("Nuvens",b,Vector3.zero,1.007f,Color.white,"earth_clouds");Destroy(cloud.GetComponent<Collider>());var cm=new Material(Shader.Find("Cosmic/Clouds"));owned.Add(cm);cm.mainTexture=Resources.Load<Texture2D>("Textures/earth_clouds");cloud.GetComponent<Renderer>().sharedMaterial=cm;clouds=cloud;}
 if(i==2)Shell(b,1.022f,new Color(.18f,.53f,1,.42f));
 if(i==1)Shell(b,1.028f,new Color(1,.73f,.38f,.31f));
 if(i==3)Shell(b,1.021f,new Color(1,.48f,.23f,.28f));
 if(i==6)Shell(b,1.025f,new Color(.3f,.88f,1,.35f));
 if(i==7)Shell(b,1.028f,new Color(.36f,.56f,1,.44f));
 }
 void Prepare(int id){
 if(id<=1&&!sun){
 sun=Sphere("Sol",Solar,Vector3.zero,.085f,new Color(1,.55f,.12f),"sun",true);glow=sun.GetComponent<Renderer>().sharedMaterial;
 sunHalo=Halo(Solar,.085f,false,out sunAura);
 Shell(sun,1.056f,new Color(1,.45f,.05f,.45f));
 }
 if((id==0||id==10)&&!moon)moon=Sphere("Lua",Solar,Vector3.zero,.009f,Color.gray,"moon");
 if(id>=2&&id<=9)PrepareBody(id-2);
 if(id==0&&!comet){
 for(int i=0;i<8;i++){
    PrepareBody(i);
    Ring(Solar,PlanetData.All[i].radius,new Color(.24f,.32f,.40f),192,.0023f);
 }
 string[] moonNames={"Io","Europa","Ganimedes","Calisto","Titã","Encélado"};
 for(int i=0;i<moonNames.Length;i++){int parent=i<4?4:5;var satellite=Sphere(moonNames[i],Solar,Vector3.zero,i==4?.008f:.006f,new Color(.65f,.62f,.55f),"moon");satellites.Add(satellite);satelliteParents.Add(parent);}
 for(int i=0;i<80;i++){float a=i*2.399963f;var p=Sphere("Asteroide",Solar,new Vector3(Mathf.Cos(a)*(.28f+i%4*.003f),0,Mathf.Sin(a)*(.28f+i%4*.003f)),.002f,Color.gray);Destroy(p.GetComponent<Collider>());asteroids.Add(p);}
 comet=Sphere("Cometa",Solar,Vector3.zero,.004f,Color.cyan,"",true);tail=new GameObject("Cauda").AddComponent<LineRenderer>();tail.transform.SetParent(Solar,false);tail.useWorldSpace=false;tail.positionCount=16;tail.startWidth=.003f;tail.endWidth=0;tail.sharedMaterial=MaterialFor("Universal Render Pipeline/Unlit");tail.sharedMaterial.color=Color.cyan;
 Instantiate(catalog.effects,Solar).GetComponent<CosmicEffects>().World=this;
 }
 if(id==11&&!lens){
 lens=Halo(Hole,.1f,true,out holeAura);
 Sphere("Horizonte de eventos",Hole,Vector3.zero,.10f,Color.black);
 var diskMesh=CosmicVisuals.Annulus(.053f,.14f,192);meshes.Add(diskMesh);diskMaterial=MaterialFor("Cosmic/Accretion");var disk=CosmicVisuals.Ring(Hole,diskMesh,diskMaterial,"Disco de acreção com distorção local");disk.localRotation=Quaternion.Euler(-10,0,-9);disks.Add(disk);

 jetNorth=Ring(Hole,.004f,new Color(.5f,.6f,1,.6f),32,.002f);jetSouth=Ring(Hole,.004f,new Color(.5f,.6f,1,.6f),32,.002f);foreach(var jet in new[]{jetNorth,jetSouth}){var line=jet.GetComponent<LineRenderer>();line.loop=false;line.positionCount=20;line.startWidth=.007f;line.endWidth=.0003f;}jetSouth.localRotation=Quaternion.Euler(170,0,-9);jetNorth.localRotation=Quaternion.Euler(-10,0,-9);
 for(int i=0;i<64;i++){var p=Sphere("Matéria",Hole,Vector3.zero,.002f,new Color(1,.6f,.2f),"",true);Destroy(p.GetComponent<Collider>());p.gameObject.SetActive(false);matter.Add(p);seeds.Add(new Vector3(i*2.39996f,0,.12f+i*.001f));}

 }
 }
 public int ParticleCap=>QualityProfile.All[Quality].particles/(ReducedMotion?2:1);
 public void Launch(){if(Clock.Paused)return;for(int i=0;i<matter.Count;i++){matter[i].gameObject.SetActive(i<ParticleCap);seeds[i]=new Vector3(i*2.39996f,0,.12f+i*.001f);}}
 void Update(){
    if(appliedQuality!=Quality)ApplyQuality();
    float dt=Clock.Paused||ReducedMotion?0:Time.deltaTime;
    float motion=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.35f,1.35f,Time.unscaledTime-touched));
    Clock.Tick(dt*motion);
    visual+=dt;
    diskPhase+=dt*.55f*motion;
    var viewer=Camera.main;
    Shader.SetGlobalFloat("_Detail",Quality);
    Shader.SetGlobalFloat("_CosmicTime",visual);
    Shader.SetGlobalFloat("_Burst",0);
    Shader.SetGlobalVector("_CosmicMoon",Vector4.zero);
    Shader.SetGlobalVector("_CosmicEarth",Vector4.zero);
    if(BlackHole){
        if(visual>=nextMatter){Launch();nextMatter=visual+10;}
        UpdateHole(viewer);return;
    }
    if(ActiveIndex<=1){
    if(viewer)sunHalo.rotation=viewer.transform.rotation;
    sunAura.SetFloat("_Phase",visual*.55f);sunAura.SetFloat("_Power",1);
    glow.SetFloat("_Emission",1.45f+.09f*Mathf.Sin(visual*2));
    }
    if(!Exploring){
        var direction=lightAxis;
        Shader.SetGlobalVector("_CosmicSun",Focus.position+direction*8);
        Body.Rotate(Vector3.up,motion*dt*(ActiveIndex==3?-3:ActiveIndex==1?1.8f:4.4f),Space.Self);
        if(Body==Bodies[1])venusCloud.Rotate(Vector3.up,-dt*motion*1.8f);
        if(Body==Bodies[2])clouds.Rotate(Vector3.up,dt*.65f);
        return;
    }
    if(visual%32<dt)flare=2;
    flare=Mathf.Max(0,flare-dt);
    Shader.SetGlobalFloat("_Burst",.25f*Mathf.Sin(flare*Mathf.PI*.5f));
    Shader.SetGlobalVector("_CosmicSun",sun.position);
    for(int i=0;i<Bodies.Count;i++){
        var d=PlanetData.All[i];
        float a=SimulationClock.Angle(Clock.Days,d.period)*Mathf.Deg2Rad+i*2.39996f;
        Bodies[i].localPosition=new Vector3(Mathf.Cos(a)*d.radius,0,Mathf.Sin(a)*d.radius);
        Bodies[i].Rotate(Vector3.up,motion*dt*(i==1?-7:7),Space.Self);
    }
    clouds.Rotate(Vector3.up,dt*.8f);
    for(int j=0;j<16;j++){
        float ca=visual*.15f-j*.02f;var p=new Vector3(Mathf.Cos(ca)*.55f,.035f,Mathf.Sin(ca)*.2f);
        tail.SetPosition(j,p);if(j==0)comet.localPosition=p;
    }
    for(int i=0;i<satellites.Count;i++){
        float a=(float)(Clock.Days*(.2+i*.04)%6.283185)+i;
        float r=(i<4?.045f:.071f)+(i%4)*.008f;
        satellites[i].localPosition=Bodies[satelliteParents[i]].localPosition+new Vector3(Mathf.Cos(a)*r,.003f,Mathf.Sin(a)*r);
    }
    float ma=SimulationClock.Angle(Clock.Days,27.322f)*Mathf.Deg2Rad;
    var earth=Bodies[2];
    moon.localPosition=earth.localPosition+new Vector3(Mathf.Cos(ma),0,Mathf.Sin(ma))*.032f;
    Shader.SetGlobalVector("_CosmicMoon",new Vector4(moon.position.x,moon.position.y,moon.position.z,moon.lossyScale.x*.5f));
    Shader.SetGlobalVector("_CosmicEarth",new Vector4(earth.position.x,earth.position.y,earth.position.z,earth.lossyScale.x*.5f));
 }
 void UpdateHole(Camera viewer){
 if(viewer)lens.rotation=viewer.transform.rotation;
 holeAura.SetFloat("_Phase",diskPhase);holeAura.SetFloat("_Power",Glow);Shader.SetGlobalFloat("_Detail",Quality);
 diskMaterial.SetFloat("_SimTime",diskPhase);diskMaterial.SetFloat("_Glow",Glow);foreach(var disk in disks)disk.localScale=Vector3.one*Mathf.Clamp(Mass,.95f,1.55f);
 jetNorth.gameObject.SetActive(Jets&&!ReducedMotion);jetSouth.gameObject.SetActive(Jets&&!ReducedMotion);if(Jets&&!ReducedMotion){ShapeJet(jetNorth);ShapeJet(jetSouth);}
 for(int i=ParticleCap;i<matter.Count;i++)matter[i].gameObject.SetActive(false);if(!Clock.Paused&&!ReducedMotion)for(int i=0;i<matter.Count;i++)if(matter[i].gameObject.activeSelf){var v=seeds[i];v.x+=Time.deltaTime*DiskSpeed*(.15f/Mathf.Max(.04f,v.z))*(ReducedMotion?.3f:1);v.z-=Time.deltaTime*.012f;seeds[i]=v;matter[i].localPosition=Quaternion.Euler(-10,0,-9)*new Vector3(Mathf.Cos(v.x*5)*v.z,0,Mathf.Sin(v.x*5)*v.z);matter[i].localScale=Vector3.one*.0012f*Mathf.InverseLerp(.048f,.066f,v.z);if(v.z<.048f)matter[i].gameObject.SetActive(false);}
 }
 void ShapeJet(Transform jet){
 var line=jet.GetComponent<LineRenderer>();
 for(int i=0;i<20;i++){float u=i/19f;float a=u*13-diskPhase*3;float r=u*.005f;line.SetPosition(i,new Vector3(Mathf.Cos(a)*r,.047f+u*.119f,Mathf.Sin(a)*r));}
 }
 void OnDestroy(){ReleaseMaps();foreach(var m in owned)if(m)Destroy(m);foreach(var mesh in meshes)if(mesh)Destroy(mesh);}
}
}
