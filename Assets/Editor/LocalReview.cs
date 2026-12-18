using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
namespace Cosmic.Editor {
[InitializeOnLoad] public static class LocalReview {
 static float holdBegin,phaseTime;static int phase,frames,errors,previous=-1;static Vector3 pausedComet;
 static LocalReview(){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;}
 static void Log(string message,string stack,LogType type){if(SessionState.GetBool("CosmicReview",false)&&(type==LogType.Error||type==LogType.Exception||type==LogType.Assert)){if(stack.Contains("UnityEditor.Search.")){File.AppendAllText("Builds/editor-search-warning.txt",message+"\n"+stack+"\n");return;}errors++;File.AppendAllText("Builds/runtime-errors.txt",message+"\n"+stack+"\n");}}
 public static void Run(){Directory.CreateDirectory("Builds/Captures");File.WriteAllText("Builds/runtime-review.txt","");File.WriteAllText("Builds/runtime-errors.txt","");File.WriteAllText("Builds/editor-search-warning.txt","");AudioMixerBuilder.Generate();ProjectBuilder.Prepare();File.WriteAllText("Builds/profile-editor.txt","");double ready=EditorApplication.timeSinceStartup+2;
 void StartWhenReady(){
 if(EditorApplication.timeSinceStartup<ready||EditorApplication.isUpdating||EditorApplication.isCompiling)return;
 EditorApplication.update-=StartWhenReady;
 SessionState.SetBool("CosmicReview",true);EditorApplication.EnterPlaymode();}
 EditorApplication.update+=StartWhenReady;}
 static void Require(bool ok,string message){if(!ok)throw new Exception(message);File.AppendAllText("Builds/runtime-review.txt","PASS "+message+"\n");}
 static void Capture(string name,int width,int height){
 var camera=Camera.main;var canvas=UnityEngine.Object.FindAnyObjectByType<Canvas>();var mode=canvas.renderMode;canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.planeDistance=.3f;var factor=canvas.scaleFactor;canvas.scaleFactor=width/(name.Contains("compact")?320f:400f);
 var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.Default,RenderTextureReadWrite.Default,2);camera.targetTexture=rt;float fov=camera.fieldOfView;UnityEngine.Object.FindAnyObjectByType<ARPlacementController>().FrameDemo();Canvas.ForceUpdateCanvases();
 camera.Render();var previous=RenderTexture.active;RenderTexture.active=rt;var image=new Texture2D(width,height,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,width,height),0,0);image.Apply();File.WriteAllBytes("Builds/Captures/"+name+".png",image.EncodeToPNG());UnityEngine.Object.Destroy(image);RenderTexture.active=previous;camera.targetTexture=null;camera.fieldOfView=fov;RenderTexture.ReleaseTemporary(rt);canvas.renderMode=mode;canvas.scaleFactor=factor;
 }
 static Button Find(string label)=>UnityEngine.Object.FindObjectsByType<Button>().First(b=>b.name==label);
 static void Profile(CosmicWorld w){
 var meshes=w.GetComponentsInChildren<MeshFilter>().Where(f=>f.sharedMesh);
 File.AppendAllText("Builds/profile-editor.txt",$"Play mode {w.ActiveIndex} profile {w.Quality} | Unity allocated {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()} bytes | meshes {meshes.Count()} | triangles {meshes.Sum(f=>(long)f.sharedMesh.GetIndexCount(0)/3)} | day map {w.DayMapWidth}\n");
 }
 static UnityEngine.InputSystem.Touchscreen virtualScreen;
 static UnityEngine.InputSystem.InputSettings.BackgroundBehavior previousBackground;
 static UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode previousRouting;
 static float beforeScale,beforeYaw;static Quaternion globeStart;
 static bool ControllerFlag(ARPlacementController ar,string field)=>(bool)typeof(ARPlacementController).GetField(field,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(ar);
 static void SendContact(int id,UnityEngine.InputSystem.TouchPhase phase,float x,float y=0){
    var center=new Vector2(Screen.width*.5f,Screen.height*.5f);
    var state=new UnityEngine.InputSystem.LowLevel.TouchState{
      touchId=id,phase=phase,position=center+new Vector2(x,y)*Screen.width
    };
    void Dispatch(){
        if(UnityEngine.InputSystem.LowLevel.InputState.currentUpdateType!=UnityEngine.InputSystem.LowLevel.InputUpdateType.Dynamic)return;
        UnityEngine.InputSystem.InputSystem.onBeforeUpdate-=Dispatch;
        UnityEngine.InputSystem.InputSystem.QueueStateEvent(virtualScreen,state);
    }
    UnityEngine.InputSystem.InputSystem.onBeforeUpdate+=Dispatch;
 }
 static void Tick(){if(!SessionState.GetBool("CosmicReview",false)||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;if(previous==Time.frameCount)return;
 previous=Time.frameCount;
 if(++frames<(phase>=31?5:24))return;
 if(phase<31&&Time.unscaledTime-phaseTime<.24f)return;
 phaseTime=Time.unscaledTime;frames=0;
 try{var ar=UnityEngine.Object.FindAnyObjectByType<ARPlacementController>();if(!ar||!ar.World)return;var w=ar.World;

 var hud=ar.GetComponent<HUDController>();
 if(phase==0){
    Require(w.ActiveIndex==4&&w.Body==w.Bodies[2],"Earth is shown at launch");
    Require(w.Bodies.Count(b=>b)==1&&w.Hole.childCount==0,"Only Earth loaded at first placement");
    Require(w.Body.Find("Nuvens")&&w.Body.Find("Atmosfera"),"Earth cloud and atmospheric layers");
    Require(!UnityEngine.Object.FindObjectsByType<TextMesh>().Any(),"No floating labels");
    Require(UnityEngine.Object.FindObjectsByType<Button>().All(b=>((RectTransform)b.transform).rect.height>=47.9f),"Touch controls at least 48 units");
    Require(UnityEngine.Object.FindObjectsByType<AudioSource>().All(a=>a.outputAudioMixerGroup),"Audio routing");
    Capture("terra",720,1280);Capture("terra-compact",720,1600);
    Find("Sistema").onClick.Invoke();
 }
 else if(phase>=1&&phase<=12){
    int id=phase-1;
    if(id==0){
        Require(w.Bodies.Count==8&&w.Bodies.All(b=>b.GetComponent<Renderer>().sharedMaterial.mainTexture),"Eight textured planets");
        Require(w.Bodies[5].Find("Anéis de Saturno"),"Saturn rings");
    }
    Require(w.ActiveIndex==id&&w.transform.childCount==3,"Stable scene roots for item "+id);
    Require((w.Solar.gameObject.activeSelf?1:0)+(w.Focus.gameObject.activeSelf?1:0)+(w.Hole.gameObject.activeSelf?1:0)==1,"One active view "+id);
    if(id>0&&id<11)Require(w.Body.GetComponent<MeshFilter>().sharedMesh==ExperienceCatalog.Current.near,"Detail mesh "+id);
    Profile(w);
    Capture(new[]{"sistema","sol","mercurio","venus","terra-detalhe","marte","jupiter","saturno","urano","netuno","lua","buraco-negro"}[id],720,1280);
    Find("Próximo").onClick.Invoke();
 }
 else if(phase==13){
    Require(w.ActiveIndex==0&&w.Bodies.All(b=>b.parent==w.Solar),"Cycle restores all bodies");
    Find("Anterior").onClick.Invoke();Require(w.BlackHole,"Previous wraps");
    hud.Select(2);Require(w.Body==w.Bodies[2],"Planet click opens Earth");
    Find("Opções").onClick.Invoke();
 }
 else if(phase==14){
    Require(ar.MenuOpen,"Sheet opens");Capture("opcoes",720,1280);
    Find("Fechar").onClick.Invoke();Require(!ar.MenuOpen,"Sheet closes");
    ar.Adjust(1.05f,15);beforeScale=ar.Scale;pausedComet=w.transform.parent.position;
    Find("Mira").onClick.Invoke();
 }
 else if(phase==15){
    Require(ar.Ready&&ar.Repositioning&&!w.gameObject.activeInHierarchy,"Stable demo plane ready");
    Capture("mira",720,1280);
    Find("Cancelar").onClick.Invoke();
    Require(!ar.Repositioning&&w.gameObject.activeInHierarchy&&w.transform.parent.position==pausedComet,"Cancel restores position");
    ar.Reposition();
 }
 else if(phase==16){
    Require(ar.Ready,"Second placement ready");ar.Confirm();
    Require(ar.World==w&&ar.Scale==beforeScale&&ar.Heading==15&&w.transform.parent.position!=pausedComet,"Placement moves same object preserving size and rotation");
    ar.Center();hud.Show(0);
 }
 else if(phase==17){
    Require(w.ActiveIndex==0&&ar.Scale>0,"System ready for gestures");
    Time.captureFramerate=60;phase=31;
    // Headless editor has no focused Game view. Redirect the virtual touchscreen to the player.
    var testSettings=UnityEngine.InputSystem.InputSystem.settings;
    previousBackground=testSettings.backgroundBehavior;
    previousRouting=testSettings.editorInputBehaviorInPlayMode;
    testSettings.backgroundBehavior=UnityEngine.InputSystem.InputSettings.BackgroundBehavior.IgnoreFocus;
    testSettings.editorInputBehaviorInPlayMode=UnityEngine.InputSystem.InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
    virtualScreen=UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Touchscreen>();
    beforeScale=ar.Scale;beforeYaw=ar.Heading;
    SendContact(1,UnityEngine.InputSystem.TouchPhase.Began,-.1f);
    SendContact(2,UnityEngine.InputSystem.TouchPhase.Began,.1f);
 }
 else if(phase==32){
    SendContact(1,UnityEngine.InputSystem.TouchPhase.Moved,-.14f,-.045f);
    SendContact(2,UnityEngine.InputSystem.TouchPhase.Moved,.14f,.045f);
 }
 else if(phase==33){
    Require(ar.Scale>beforeScale*1.3f&&Mathf.Abs(Mathf.DeltaAngle(ar.Heading,beforeYaw))>10,"Synthetic touchscreen pinch and twist reach live controller");
    beforeScale=ar.Scale;beforeYaw=ar.Heading;pausedComet=w.transform.parent.position;
    SendContact(1,UnityEngine.InputSystem.TouchPhase.Ended,-.14f,-.045f);
    SendContact(2,UnityEngine.InputSystem.TouchPhase.Moved,.23f,.08f);
    phase=39;
 }
 else if(phase==40){
    Require(ar.Scale==beforeScale&&ar.Heading==beforeYaw&&w.transform.parent.position==pausedComet,"Lifting one finger does not convert the twist into a drag");
    SendContact(2,UnityEngine.InputSystem.TouchPhase.Ended,.23f,.08f);
    phase=33;
 }
 else if(phase==34){
    Require(!ControllerFlag(ar,"multiple")&&!ControllerFlag(ar,"pressed"),"Released contacts do not persist as phantom fingers");
    pausedComet=w.transform.parent.position;
    SendContact(3,UnityEngine.InputSystem.TouchPhase.Began,.02f);
 }
 else if(phase==35){
    Require(w.transform.parent.position==pausedComet,"Pressing away from the pivot does not snap the object");
    SendContact(3,UnityEngine.InputSystem.TouchPhase.Moved,.14f);
 }
 else if(phase==36){
    Require(w.transform.parent.position.x>pausedComet.x+.002f&&Mathf.Abs(w.transform.parent.position.y-pausedComet.y)<.001f,"Synthetic drag moves horizontally at constant height");
    SendContact(3,UnityEngine.InputSystem.TouchPhase.Ended,.14f);
 }
 else if(phase==37){
    Time.captureFramerate=0;holdBegin=Time.unscaledTime;SendContact(4,UnityEngine.InputSystem.TouchPhase.Began,0);
 }
 else if(phase==38){
    if(!ar.Repositioning){
        if(Time.unscaledTime-holdBegin>2.1f)throw new Exception($"Long press timeout {ar.State}, pressed={ControllerFlag(ar,"pressed")}, blocked={ControllerFlag(ar,"blocked")}");
        phase--; 
    }else{
        Require(ar.Repositioning,"Long hold enters placement");
        SendContact(4,UnityEngine.InputSystem.TouchPhase.Ended,0);ar.CancelPlacement();
    }
 }
 else if(phase==39){
    ar.Center();hud.Show(4);phase=41;
 }
 else if(phase==42){
    globeStart=w.Focus.rotation;pausedComet=w.transform.parent.position;
    SendContact(5,UnityEngine.InputSystem.TouchPhase.Began,0);
 }
 else if(phase==43){
    SendContact(5,UnityEngine.InputSystem.TouchPhase.Moved,.14f,.12f);
 }
 else if(phase==44){
    Require(w.Body==w.Bodies[2]&&Quaternion.Angle(globeStart,w.Focus.rotation)>8,"Free rotation on Earth via synthetic touch");
    Require(Vector3.Angle(globeStart*Vector3.up,w.Focus.up)>4,"Vertical drag reveals poles");
    Require(w.transform.parent.position==pausedComet,"Spinning preserves base position");
    SendContact(5,UnityEngine.InputSystem.TouchPhase.Ended,.14f,.12f);
 }
 else if(phase==45){
    ar.Adjust(1.22f,25);
    Find("Restaurar").onClick.Invoke();Find("Restaurar").onClick.Invoke();
    Require(ar.Heading==0&&w.Focus.localRotation==Quaternion.identity&&w.transform.parent.position==pausedComet,"Double tap resets scale and orientation in place");
    Require(Mathf.Abs(ar.Scale*.34f-.98f)<.001f,"Double tap restores default diameter");
    ar.Reposition();
 }
 else if(phase==46){
    Require(GameObject.Find("Prévia de volume")&&ar.Ready,"Volume preview visible");
    ar.CancelPlacement();
    Require(!GameObject.Find("Prévia de volume"),"Cancel hides preview");
    UnityEngine.InputSystem.InputSystem.RemoveDevice(virtualScreen);
    var settings=UnityEngine.InputSystem.InputSystem.settings;
    settings.backgroundBehavior=previousBackground;
    settings.editorInputBehaviorInPlayMode=previousRouting;

 }
 else {Time.captureFramerate=0;Require(errors==0,"No runtime errors during review");SessionState.SetBool("CosmicReview",false);EditorApplication.ExitPlaymode();EditorApplication.delayCall+=()=>EditorApplication.Exit(0);}
 phase++;
 }catch(Exception e){File.AppendAllText("Builds/runtime-review.txt","FAIL "+e+"\n");SessionState.SetBool("CosmicReview",false);EditorApplication.Exit(1);}}
}
}
