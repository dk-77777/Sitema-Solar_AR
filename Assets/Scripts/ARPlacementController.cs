using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif
namespace Cosmic {
public enum PlacementState { Initializing,CheckingSupport,Permission,Searching,Preview,Placed,Manipulating,Options,TrackingLost,Unavailable }
public partial class ARPlacementController : MonoBehaviour {
 public ARPlaneManager Planes;public ARRaycastManager Rays;public ARAnchorManager Anchors;public Camera Camera;public CosmicWorld World;public PlacementState State{get;private set;}
 public string Status="Inicializando…";public bool Demo;public bool Vibrate=true;
 readonly List<ARRaycastHit> hits=new();
 readonly List<RaycastResult> uiHits=new();
 readonly TouchInput.Contact[] contacts=new TouchInput.Contact[10];
 readonly ModelGesture gesture=new();
 readonly float[] scales=new float[ExperienceCatalog.Count];
 PointerEventData pointer;
 Transform root;
 ARAnchor anchor;
 ARPlane previewPlane,placedPlane;
 Vector2[] polygon;
 GameObject space,shadow;
 Material skyMat,shadowMat,markMat;
 float footprint,viewWidth,room,holdTime;
 ObjectSpawner spawner;
 Vector3 homePosition,anchorOffset,preview,dragStart;
 readonly PoseWindow aiming=new(),recovery=new();
 float previewWidth,placingScale,appeared=-1;
 bool recovering,explained;
 GameObject ghost;Material ghostMat;
 public float HoldProgress{get;private set;}
 public bool Busy=>pressed||multiple||dragging||adding;
 public Vector3 Pivot=>root?root.position+Vector3.up*World.Height*requestedScale:Vector3.zero;
 GameObject reticle;
 float anchorHeading,density,stableSince,noticeUntil,lostSince=-1;
 float requestedScale=1,requestedYaw;
 int requestId,activeItem=-1,primary;
 bool suspended,adding,blocked,multiple,pressed,dragging,hasGrab,hasPreview;
 Vector2 touchStart;
 string notice;
 public bool MenuOpen;
 public bool Repositioning{get;private set;}
 public bool Anchoring=>adding;
 public bool Placing=>Repositioning||(!World&&!Demo&&State!=PlacementState.Initializing&&State!=PlacementState.Permission&&State!=PlacementState.CheckingSupport&&State!=PlacementState.Unavailable);
 public bool Ready=>hasPreview&&!adding&&!suspended&&(Demo||(ARSession.state==ARSessionState.SessionTracking&&previewPlane&&previewPlane.trackingState==TrackingState.Tracking));
 public float Scale=>requestedScale;
 public float Heading=>requestedYaw;
 public bool CanEdit=>World&&!adding&&!suspended&&!Repositioning&&!recovering&&(Demo||SessionGood&&AnchorGood);
 bool SessionGood=>ARSession.state==ARSessionState.SessionTracking;
 bool AnchorGood=>anchor&&anchor.trackingState==TrackingState.Tracking;
 void OnEnable(){
    UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();
    density=HUDController.Density();spawner=GetComponent<ObjectSpawner>();
 }
 void OnDisable(){
    UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Disable();
    AbortInput();
 }
 IEnumerator Start(){
 #if UNITY_EDITOR
 Demo=true;
 #endif
 if(Demo){CreateDemo();yield break;}
 yield return BeginAR();}
 IEnumerator BeginAR(){State=PlacementState.CheckingSupport;Status="Verificando suporte à RA…";
 #if UNITY_ANDROID
 if(!Permission.HasUserAuthorizedPermission(Permission.Camera)){State=PlacementState.Permission;Status="Autorize a câmera para usar a realidade aumentada.";Permission.RequestUserPermission(Permission.Camera);yield return new WaitForSeconds(1);while(!Permission.HasUserAuthorizedPermission(Permission.Camera)){Status="Ative a câmera nas permissões do Android.";yield return new WaitForSeconds(1);}}
 #endif
 var session=FindAnyObjectByType<ARSession>();
 Planes.enabled=true;Camera.GetComponent<ARCameraManager>().enabled=true;Camera.GetComponent<ARCameraBackground>().enabled=true;
 yield return ARSession.CheckAvailability();
 if(ARSession.state==ARSessionState.NeedsInstall){Status="Instalando Serviços do Google Play para RA…";yield return ARSession.Install();}
 if(ARSession.state==ARSessionState.Unsupported||ARSession.state==ARSessionState.NeedsInstall||ARSession.state==ARSessionState.None){State=PlacementState.Unavailable;Status="RA indisponível neste aparelho.";yield break;}
 if(session)session.enabled=true;SetSensors(true);State=PlacementState.Searching;Status="Aponte para uma mesa ou chão. Toque na superfície para posicionar.";
 }
 public void ReturnToAR(){
 #if UNITY_ANDROID && !UNITY_EDITOR
 if(!Demo)return;
 StopAllCoroutines();Remove();Demo=false;if(space)space.SetActive(false);Camera.ResetProjectionMatrix();
 Camera.transform.SetLocalPositionAndRotation(Vector3.zero,Quaternion.identity);
 Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>().enabled=true;
 StartCoroutine(BeginAR());
 #endif
 }
 public void CreateDemo(){if(Demo&&World)return;StopAllCoroutines();InvalidateRequest();ClearTarget();if(World)Remove();Demo=true;SetSensors(false);var session=FindAnyObjectByType<ARSession>();if(session)session.enabled=false;Planes.enabled=false;Camera.GetComponent<ARCameraManager>().enabled=false;Camera.GetComponent<ARCameraBackground>().enabled=false;var driver=Camera.GetComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>();if(driver)driver.enabled=false;Camera.ResetProjectionMatrix();if(!space){
    space=Quad("Céu",Camera.transform,"Cosmic/Space",out skyMat);
    space.transform.localPosition=Vector3.forward*5;space.transform.localRotation=Quaternion.identity;
 }
 space.SetActive(true);Camera.clearFlags=CameraClearFlags.SolidColor;Camera.backgroundColor=new Color(.025f,.045f,.08f);Camera.transform.SetPositionAndRotation(new Vector3(0,1.31f,-1.86f),Quaternion.Euler(33,0,0));if(!World)CreateAt(new Pose(Vector3.zero,Quaternion.identity),null);State=PlacementState.Placed;Status="Demonstração sem câmera";}
 void CreateAt(Pose pose,ARAnchor placed){
    root=new GameObject("Cosmic Root").transform;
    root.SetPositionAndRotation(pose.position,Quaternion.identity);
    anchor=placed;homePosition=pose.position;anchorOffset=Vector3.zero;
    anchorHeading=placed?placed.transform.eulerAngles.y:0;
    requestedYaw=0;
    var child=new GameObject("Experience");child.transform.SetParent(root,false);
    World=child.AddComponent<CosmicWorld>();World.Initialize(spawner.Selected);
    shadow=Quad("Sombra de contato",root,"Cosmic/Footprint",out shadowMat);
    shadow.transform.localPosition=Vector3.up*.002f;shadow.SetActive(true);
    World.ReducedMotion=PlayerPrefs.GetInt("reduced",0)==1;
    World.Quality=Mathf.Clamp(PlayerPrefs.GetInt("quality",1),0,2);
    World.SetLighting(Camera.transform.rotation);
    System.Array.Clear(scales,0,scales.Length);activeItem=-1;SyncSize();World.ItemChanged+=SyncSize;
    State=PlacementState.Placed;
    Haptic();
 }
 float DefaultScale(int item){
    float desired=Demo?(item==0?1.23f:item==7||item==11?1.12f:.98f):SurfaceFit.Diameter(item,viewWidth,room);
    return ModelGesture.Clamp(desired/ExperienceCatalog.Width(item));
 }
 void SyncSize(){
    if(!World||activeItem==World.ActiveIndex)return;
    bool first=activeItem<0;
    activeItem=World.ActiveIndex;
    if(!Demo&&!first&&FindSurface()){
        viewWidth=ViewWidth(root.position);
        room=Clearance(placedPlane,root.position);
    }
    shadow.transform.localScale=Vector3.one*ExperienceCatalog.Width(activeItem)*1.22f;
    requestedScale=scales[activeItem]>0?scales[activeItem]:DefaultScale(activeItem);
    requestedScale=BoundScale(requestedScale);
    root.localScale=Vector3.one*requestedScale;
    if(!first)Reveal();
 }
 public void Adjust(float factor,float degrees){
    if(!CanEdit)return;
    SyncSize();
    requestedScale=scales[activeItem]=BoundScale(requestedScale*factor);
    requestedYaw=Mathf.Repeat(requestedYaw+degrees,360);
 }
 public void ResetSize(){
    if(!CanEdit)return;
    if(!Demo)viewWidth=ViewWidth(root.position);
    SyncSize();requestedScale=scales[activeItem]=BoundScale(DefaultScale(activeItem));World.ResetView();
    requestedYaw=0;
 }
 void Follow(){
    if(!root||Repositioning||!Demo&&!AnchorGood)return;
    SyncSize();
    float dt=Time.unscaledDeltaTime;
    float blend=World.ReducedMotion?1:1-Mathf.Exp(-25*dt);
    if(!Demo&&!dragging&&!multiple){
        var target=anchor.transform.TransformPoint(anchorOffset);
        root.position=ModelGesture.FilterPosition(root.position,target,dt);
    }
    float heading=Demo?0:Mathf.DeltaAngle(anchorHeading,anchor.transform.eulerAngles.y);
    float current=root.eulerAngles.y;
    if(Mathf.Abs(Mathf.DeltaAngle(current,requestedYaw+heading))>.12f)
        root.rotation=Quaternion.Euler(0,Mathf.LerpAngle(current,requestedYaw+heading,blend),0);
    root.localScale=Vector3.one*Mathf.Lerp(root.localScale.x,requestedScale,blend);
 }
 void DisposeAnchor(ARAnchor value){
    if(!value)return;
    if(Anchors&&Anchors.isActiveAndEnabled&&Anchors.subsystem!=null&&Anchors.subsystem.running&&Anchors.TryRemoveAnchor(value))return;
    if(value)Destroy(value.gameObject);
 }
 async void Place(Vector3 point,ARPlane plane){
    if(adding||suspended||World&&!Repositioning)return;
    if(Demo){Commit(point,null);return;}
    if(!SessionGood||!plane||plane.subsumedBy||plane.trackingState!=TrackingState.Tracking)return;
    adding=true;Status="Fixando na superfície…";
    int token=++requestId;ARAnchor candidate=null;
    try{
        Pose pose=new Pose(point,Quaternion.identity);
        if(Anchors.descriptor!=null&&Anchors.descriptor.supportsTrackableAttachments)
            candidate=Anchors.AttachAnchor(plane,pose);
        if(!candidate){
            var result=await Anchors.TryAddAnchorAsync(pose);
            if(result.status.IsSuccess())candidate=result.value;
        }
        float limit=Time.realtimeSinceStartup+2;
        while(this&&requestId==token&&candidate&&candidate.trackingState!=TrackingState.Tracking&&Time.realtimeSinceStartup<limit&&SessionGood)
            await Awaitable.NextFrameAsync();
        if(!this||token!=requestId||Demo||suspended||!SessionGood)return;
        if(!candidate||candidate.trackingState!=TrackingState.Tracking){Failed();return;}
        if(!plane||plane.subsumedBy||plane.trackingState!=TrackingState.Tracking||
           (candidate.transform.position-point).sqrMagnitude>.0016f||
           Clearance(plane,candidate.transform.position)<SurfaceFit.Footprint(footprint)){Failed();return;}
        placedPlane=plane;
        viewWidth=previewWidth;room=Clearance(plane,candidate.transform.position);
        placingScale=footprint/ExperienceCatalog.Width(spawner.Selected);
        Commit(candidate.transform.position,candidate);candidate=null;
    }catch(System.Exception ex){
        if(this&&token==requestId){Debug.LogWarning("Falha ao ancorar: "+ex.Message);Failed();}
    }finally{
        if(candidate&&candidate!=anchor)DisposeAnchor(candidate);
        if(token==requestId)adding=false;
    }
 }
 void Commit(Vector3 point,ARAnchor next){
    if(!World)CreateAt(new Pose(point,Quaternion.identity),next);
    else{
        var old=anchor;
        float previousHeading=Mathf.Repeat(requestedYaw+(anchor?Mathf.DeltaAngle(anchorHeading,anchor.transform.eulerAngles.y):0),360);
        anchor=next;anchorOffset=Vector3.zero;
        anchorHeading=next?next.transform.eulerAngles.y:0;
        requestedYaw=previousHeading;
        root.position=point;root.gameObject.SetActive(true);
        if(old&&old!=next)DisposeAnchor(old);
        Haptic();
    }
    if(!Demo){
        requestedScale=scales[activeItem]=BoundScale(placingScale);root.localScale=Vector3.one*requestedScale;
        World.SetLighting(Camera.transform.rotation);
    }
    acceptedYaw=0;recovering=false;lostSince=-1;Reveal();
    Repositioning=false;ClearTarget();State=PlacementState.Placed;
    if(!explained&&!Demo&&PlayerPrefs.GetInt("gestureHelp5")==0){
        Notify(World.Body?"Gire o globo com um dedo. Mova pela base dourada.":"Arraste para mover. Use dois dedos para girar e ampliar.",3.6f);
        PlayerPrefs.SetInt("gestureHelp5",1);explained=true;
    }else Status="";
    GetComponent<AudioDirector>()?.Feedback("place");
 }
 void Notify(string message,float seconds=2){Status=notice=message;noticeUntil=Time.unscaledTime+seconds;}
 void Failed(){Notify("Não foi possível fixar. Mire outra área ou cancele.");GetComponent<AudioDirector>()?.Feedback("error");}
 void InvalidateRequest(){requestId++;adding=false;}
 void OnApplicationPause(bool paused){
    suspended=paused;InvalidateRequest();AbortInput();ClearTarget();
    if(paused)PlayerPrefs.Save();
    if(!Demo&&World){State=PlacementState.TrackingLost;recovering=true;recovery.Clear();root.gameObject.SetActive(false);}
 }
 bool Surface(Vector2 p,out Vector3 point,out ARPlane plane){
    point=default;plane=null;
    if(Demo)return ModelGesture.Intersect(Camera.ScreenPointToRay(p),homePosition.y,out point);
    if(!SessionGood||!Rays.isActiveAndEnabled||!Rays.Raycast(p,hits,TrackableType.PlaneWithinPolygon))return false;
    foreach(var hit in hits){
        var surface=Planes.GetPlane(hit.trackableId);
        if(!surface||surface.subsumedBy||surface.trackingState!=TrackingState.Tracking||
           surface.alignment!=PlaneAlignment.HorizontalUp||hit.distance<.15f||hit.distance>5)continue;
        plane=surface;point=hit.pose.position;return true;
    }
    return false;
 }
 bool AtUI(Vector2 position){
    if(!EventSystem.current)return false;
    if(pointer==null)pointer=new PointerEventData(EventSystem.current);
    pointer.position=position;uiHits.Clear();EventSystem.current.RaycastAll(pointer,uiHits);return uiHits.Count>0;
 }
 void ClearTarget(){
    if(reticle)reticle.SetActive(false);
    if(ghost)ghost.SetActive(false);
    previewPlane=null;hasPreview=false;stableSince=-1;aiming.Clear();latched=false;
 }
 float Clearance(ARPlane plane,Vector3 point){
    if(!plane)return -1;
    var boundary=plane.boundary;
    if(!boundary.IsCreated||boundary.Length<3)return -1;
    if(polygon==null||polygon.Length!=boundary.Length)polygon=new Vector2[boundary.Length];
    boundary.CopyTo(polygon);
    var local=plane.transform.InverseTransformPoint(point);
    return SurfaceFit.Clearance(new Vector2(local.x,local.z),polygon);
 }
 float ViewWidth(Vector3 point){
    float depth=Vector3.Dot(point-Camera.transform.position,Camera.transform.forward);
    return 2*depth/Mathf.Max(.01f,Mathf.Abs(Camera.projectionMatrix.m00));
 }
 float capturedAt;
 bool latched;
 Vector3 savedTarget;
 ARPlane savedSurface;
 public void CapturePlacement(){
    latched=Ready&&Placing&&!MenuOpen;
    capturedAt=Time.unscaledTime;
    savedTarget=preview;savedSurface=previewPlane;
 }
 void Aim(){
    var center=new Vector2(Screen.width*.5f,Screen.height*(Demo?.5f:.42f));
    if(!Surface(center,out var point,out var plane)){
        ClearTarget();State=PlacementState.Searching;
        Status="Mova devagar sobre uma mesa";return;
    }
    bool changed=stableSince<0||plane!=previewPlane||Mathf.Abs(preview.y-point.y)>.024f||(point-preview).sqrMagnitude>.0064f;
    if(changed){stableSince=Time.unscaledTime;preview=point;previewPlane=plane;aiming.Clear();latched=false;}
    bool steady=Demo||aiming.Push(point,Time.unscaledTime);
    if(!steady||(savedTarget-point).sqrMagnitude>.0004f)latched=false;
    preview=latched?savedTarget:steady&&!Demo?aiming.Mean:Vector3.Lerp(preview,point,1-Mathf.Exp(-22*Time.unscaledDeltaTime));
    int id=spawner.Selected;
    previewWidth=ViewWidth(preview);
    float extent=Demo?5:Clearance(plane,preview);
    float size=World?Mathf.Min(Scale*ExperienceCatalog.Width(id),SurfaceFit.Available(extent)-.004f):SurfaceFit.Diameter(id,previewWidth,extent);
    float minimum=World?Mathf.Min(Scale,ModelGesture.MinScale)*ExperienceCatalog.Width(id):Mathf.Max(.14f,ExperienceCatalog.Width(id)*ModelGesture.MinScale);
    bool fits=Demo||size>=minimum;
    if(!fits)latched=false;
    hasPreview=fits&&steady;
    float diameter=Mathf.Max(minimum,size);
    footprint=changed||steady?diameter:Mathf.Min(diameter,Mathf.Lerp(footprint,diameter,1-Mathf.Exp(-8*Time.unscaledDeltaTime)));
    Reticle(preview+Vector3.up*.003f,footprint);
    State=Ready?PlacementState.Preview:PlacementState.Searching;
    Status=Ready?"Toque para fixar":fits?"Segure o celular por um instante":"Mire o centro de uma área livre";
 }
 public void Confirm(){
    bool captured=latched&&savedSurface==previewPlane&&Time.unscaledTime-capturedAt<1.2f;
    latched=false;
    if(!Placing||!Ready||(!Demo&&!captured))return;
    var p=captured?savedTarget:preview;
    if(!Demo&&(!Surface(new Vector2(Screen.width*.5f,Screen.height*.42f),out var latest,out var currentPlane)||
        currentPlane!=previewPlane||(latest-p).sqrMagnitude>.0004f)){ClearTarget();return;}
    if(!Demo&&(!previewPlane||previewPlane.subsumedBy||Clearance(previewPlane,p)<SurfaceFit.Footprint(footprint)))return;
    Place(p,previewPlane);
 }
 public void Reposition(){
    if(!World||adding)return;
    AbortInput();ClearTarget();noticeUntil=0;Repositioning=true;recovering=false;
    root.gameObject.SetActive(false);
    State=PlacementState.Searching;Status="Mire o novo local e confirme.";
 }
 public void CancelPlacement(){
    if(!Repositioning)return;
    InvalidateRequest();AbortInput();ClearTarget();Repositioning=false;
    if(root){root.gameObject.SetActive(Demo||AnchorGood&&SessionGood);Reveal();}
    State=PlacementState.Placed;Notify("Posição anterior mantida",1);
 }
 public void Center(){
    if(!root||adding)return;
    CancelPlacement();AbortInput();
    anchorOffset=Vector3.zero;
    root.position=anchor?anchor.transform.position:homePosition;
    ResetSize();root.rotation=Quaternion.identity;root.localScale=Vector3.one*requestedScale;
 }
 public void Remove(){
    InvalidateRequest();AbortInput();ClearTarget();Repositioning=false;
    if(root){root.gameObject.SetActive(false);Destroy(root.gameObject);}
    if(anchor)DisposeAnchor(anchor);
    if(shadowMat)Destroy(shadowMat);placedPlane=null;recovering=false;lostSince=-1;
    if(World)World.ItemChanged-=SyncSize;World=null;root=null;anchor=null;
    if(Demo){State=PlacementState.Searching;Status="Toque em Demonstração para recomeçar.";}
    else if(State!=PlacementState.Unavailable&&State!=PlacementState.Permission&&State!=PlacementState.CheckingSupport)State=PlacementState.Searching;
 }
 static GameObject Quad(string title,Transform parent,string shader,out Material material){
    var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);
    Destroy(quad.GetComponent<Collider>());quad.name=title;
    quad.transform.SetParent(parent,false);quad.transform.localRotation=Quaternion.Euler(90,0,0);
    material=new Material(Shader.Find(shader));
    quad.GetComponent<Renderer>().sharedMaterial=material;return quad;
 }
 void Reticle(Vector3 point,float diameter){
    if(!reticle){reticle=Quad("Mira",null,"Cosmic/Footprint",out markMat);markMat.SetFloat("_Mode",1);}
    reticle.transform.position=point;reticle.transform.localScale=Vector3.one*(diameter*1.08f);
    if(!ghost){
        ghost=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ghost.name="Prévia de volume";ghost.GetComponent<Collider>().enabled=false;
        ghostMat=new Material(Shader.Find("Cosmic/Ghost"));ghost.GetComponent<Renderer>().sharedMaterial=ghostMat;
    }
    int id=spawner.Selected;
    float factor=diameter/ExperienceCatalog.Width(id);
    ghost.transform.position=point+Vector3.up*factor*CosmicWorld.CenterHeight(id);
    ghost.transform.localScale=Vector3.one*factor*(id==0?.085f:id==7?.2f:id==11?.22f:.34f);
    ghost.SetActive(Ready);
    reticle.SetActive(true);markMat.SetColor("_Tint",Ready?new Color(.6f,1,.87f):new Color(1,.74f,.39f));
 }
 public void FrameDemo(){
    if(!Demo||!World)return;
    float pitch=World.Exploring?37:World.BlackHole?24:13;
    Quaternion angle=Quaternion.Euler(pitch,0,0);
    var pivot=Vector3.up*(World.Height*DefaultScale(World.ActiveIndex));
    Camera.transform.SetPositionAndRotation(pivot-angle*Vector3.forward*2.25f,angle);
    Camera.fieldOfView=Mathf.Max(42,2*Mathf.Rad2Deg*Mathf.Atan(.314f/Camera.aspect));
 }
 string Recovery(){
    switch(ARSession.notTrackingReason){
        case NotTrackingReason.InsufficientLight:return "Pouca luz. Ilumine a mesa sem apontar para o reflexo.";
        case NotTrackingReason.ExcessiveMotion:return "Movimento rápido. Mova o celular mais devagar.";
        case NotTrackingReason.InsufficientFeatures:return "Aponte para uma superfície com textura ou objetos.";
        case NotTrackingReason.Relocalizing:return "Volte a apontar para o local onde colocou o modelo.";
        default:return "Reconhecendo o ambiente. Mova o celular devagar.";
    }
 }
 void Update(){
    if(suspended||adding)return;
    UpdateLighting();
    if(Demo){
        FrameDemo();
        if(!World)return;
    }else{
        if(State==PlacementState.Initializing||State==PlacementState.Permission||State==PlacementState.CheckingSupport||State==PlacementState.Unavailable)return;
        if(!SessionGood||World&&!Repositioning&&!AnchorGood){
            if(lostSince<0)lostSince=Time.unscaledTime;
            if(root&&!Repositioning){
                recovery.Clear();recovering=true;
                if(Time.unscaledTime-lostSince>.32f)root.gameObject.SetActive(false);
            }
            ClearTarget();AbortInput();State=PlacementState.TrackingLost;
            Status=!SessionGood?Recovery():"Ponto perdido. Mire a mesa ou escolha outro local.";
            return;
        }
    }
    if(!Demo&&root&&!Repositioning&&!RecoverPose()){AbortInput();return;}
    lostSince=-1;
    if(root&&!Repositioning&&!root.gameObject.activeSelf)root.gameObject.SetActive(true);
    Follow();AnimateAppearance();
    if(MenuOpen){
        ClearTarget();AbortInput();State=PlacementState.Options;return;
    }
    if(!World||Repositioning)Aim();
    else{
        State=PlacementState.Placed;
        Status="";
    }
    if(Time.unscaledTime<noticeUntil)Status=notice;
    ProcessTouches(contacts,TouchInput.Read(contacts));
 }
 void AbortInput(){
    if(dragging&&root)SaveOffset();
    blocked=true;pressed=multiple=dragging=hasGrab=false;gesture.End();ClearGesture();
 }
 void EndDrag(){
    if(!dragging)return;
    if(anchor)anchorOffset=anchor.transform.InverseTransformPoint(root.position);
    dragging=false;
 }
 void OnDestroy(){
    InvalidateRequest();
    SetSensors(false);if(ghost)Destroy(ghost);if(ghostMat)Destroy(ghostMat);
    if(reticle)Destroy(reticle);if(markMat)Destroy(markMat);if(shadowMat)Destroy(shadowMat);if(skyMat)Destroy(skyMat);
 }
 public void Haptic(){if(Vibrate){
 #if UNITY_ANDROID && !UNITY_EDITOR
 try{using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");using var activity=unity.GetStatic<AndroidJavaObject>("currentActivity");using var window=activity.Call<AndroidJavaObject>("getWindow");using var view=window.Call<AndroidJavaObject>("getDecorView");view.Call<bool>("performHapticFeedback",3);}catch(AndroidJavaException){}
 #endif
 }}
}
}
