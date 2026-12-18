using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Kind=Cosmic.OrbitGraphic.Kind;
namespace Cosmic {
 public partial class HUDController:MonoBehaviour {
    public ARPlacementController AR;
    ObjectSpawner spawner;
    AudioDirector audioDirector;
    RectTransform safe,sheet,selector,target,cancel,notice,home;
    Canvas canvas;
    Text title,hint,soundText,modeText;
    OrbitGraphic steps;
    Font font;
    CanvasGroup controls;
    float lastUse,lastTap=-5;
    int tapped=-1;
    int last=ExperienceCatalog.Earth;
    void Start(){
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        audioDirector=gameObject.AddComponent<AudioDirector>();
        spawner=GetComponent<ObjectSpawner>();
        canvas=Instantiate(spawner.catalog.hud).GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ConstantPixelSize;
        scaler.scaleFactor=Mathf.Clamp(Density(),Screen.width/454f,Screen.width/324f);
        if(!EventSystem.current)new GameObject("EventSystem",typeof(EventSystem),typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));
        safe=Box("Área segura",canvas.transform,Mid,0,0,0,0);
        var shade=Box("Sombra",safe,new(.5f,1),0,-64,0,128);shade.anchorMin=Vector2.up;shade.anchorMax=Vector2.one;
        Art(shade,Kind.Shade,new Color(.012f,.022f,.06f,.65f));
        Art(Box("Marca",safe,Vector2.up,36,-42,42,42),Kind.Brand,Gold);
        var brand=Box("Órbita",safe,Vector2.up,106,-42,102,32);
        Label(brand,"Ó R B I T A",0,0,102,32,16,White,true);
        Icon("Opções",safe,Vector2.one,-40,-42,Kind.Menu,()=>Toggle(true));
        selector=Box("Seletor",safe,Bottom,0,53,196,58);
        Art(selector,Kind.Glass,Glass).raycastTarget=true;
        Icon("Anterior",selector,Mid,-73,0,Kind.Back,()=>Step(-1),false);
        Icon("Próximo",selector,Mid,73,0,Kind.Next,()=>Step(1),false);
        var nameArea=Box("Restaurar",selector,Mid,0,0,98,54);
        Tap(nameArea,()=>{
            if(AR.CanEdit&&tapped==spawner.Selected&&Time.unscaledTime-lastTap<.34f){
                AR.ResetSize();AR.Haptic();lastTap=-5;
            }else{tapped=spawner.Selected;lastTap=Time.unscaledTime;}
        });
        title=Label(selector,"",0,6,112,30,17,White,true);
        title.resizeTextForBestFit=true;title.resizeTextMinSize=13;title.resizeTextMaxSize=17;
        steps=Art(Box("Órbitas",selector,Mid,0,-12,94,10),Kind.Steps,new Color(.72f,.79f,.86f,.64f));
        var gesture=selector.gameObject.AddComponent<EventTrigger>();
        var end=new EventTrigger.Entry{eventID=EventTriggerType.EndDrag};
        end.callback.AddListener(evt=>{
            var e=(PointerEventData)evt;
            float delta=e.position.x-e.pressPosition.x;
            if(Mathf.Abs(delta)>26*canvas.scaleFactor)Step(delta<0?1:-1);
        });
        gesture.triggers.Add(end);
        home=Icon("Sistema",safe,Bottom,-130,53,Kind.All,()=>Show(spawner.Selected==0?last:0));
        target=Icon("Mira",safe,Bottom,130,53,Kind.Target,()=>AR.Reposition());
        cancel=Icon("Cancelar",safe,Bottom,130,53,Kind.Close,()=>AR.CancelPlacement());
        notice=Box("Orientação",safe,Bottom,0,122,286,54);
        Art(notice,Kind.Glass,Glass);
        hint=Label(notice,"",0,0,254,48,14,White);
        Tap(notice,()=>{if(AR.Ready)AR.Confirm();else if(AR.State==PlacementState.Unavailable||AR.State==PlacementState.Permission)AR.CreateDemo();});
        var down=new EventTrigger.Entry{eventID=EventTriggerType.PointerDown};
        down.callback.AddListener(_=>AR.CapturePlacement());
        notice.gameObject.AddComponent<EventTrigger>().triggers.Add(down);
        controls=safe.gameObject.AddComponent<CanvasGroup>();
        lastUse=Time.unscaledTime;
        BuildSheet();
    }
    public void Select(int body)=>Show(body+2);
    public void Step(int delta)=>Show((spawner.Selected+delta+ExperienceCatalog.Count)%ExperienceCatalog.Count);
    public void Show(int index){
        if(AR.Repositioning||AR.MenuOpen||AR.Anchoring||AR.Busy)return;
        if(index>0)last=index;
        spawner.SetObjectToSpawn(index);AR.Haptic();
    }
    void LateUpdate(){
        var touch=UnityEngine.InputSystem.Touchscreen.current;
        var mouse=UnityEngine.InputSystem.Mouse.current;
        bool active=AR.MenuOpen||!AR.CanEdit||AR.Busy||!string.IsNullOrEmpty(AR.Status)||
           (touch!=null&&touch.primaryTouch.press.isPressed)||(mouse!=null&&mouse.leftButton.isPressed);
        if(active)lastUse=Time.unscaledTime;
        bool hide=Time.unscaledTime-lastUse>6.5f;
        controls.alpha=active?1:Mathf.MoveTowards(controls.alpha,hide?0:1,Time.unscaledDeltaTime*4);
        controls.blocksRaycasts=controls.alpha>.6f;
        AR.ShowHandle(controls.alpha);
        var area=Screen.safeArea;
        if(area.width>0&&area.height>0){
            safe.anchorMin=new Vector2(area.xMin/Screen.width,area.yMin/Screen.height);
            safe.anchorMax=new Vector2(area.xMax/Screen.width,area.yMax/Screen.height);
        }
        audioDirector.UpdateState(AR.World);
        if(steps.selected!=spawner.Selected){
            lastUse=Time.unscaledTime;
            steps.selected=spawner.Selected;steps.SetVerticesDirty();
            title.text=spawner.catalog.items[spawner.Selected].title;
        }
        selector.gameObject.SetActive(!AR.Repositioning);
        home.gameObject.SetActive(!AR.Repositioning);
        target.gameObject.SetActive(AR.World&&!AR.Repositioning);
        cancel.gameObject.SetActive(AR.Repositioning);
        if(!AR.World&&!AR.Repositioning){
            selector.anchoredPosition=new Vector2(28,53);
            home.anchoredPosition=new Vector2(-102,53);
        }else{
            selector.anchoredPosition=new Vector2(0,53);
            home.anchoredPosition=new Vector2(-130,53);
        }
        string msg=AR.Status;
        if(AR.HoldProgress>.14f)msg="Segure para mudar de lugar";
        if(AR.State==PlacementState.Unavailable||AR.State==PlacementState.Permission)msg+="\nToque para ver sem câmera";
        notice.gameObject.SetActive(!AR.MenuOpen&&!string.IsNullOrEmpty(msg));
        hint.text=msg;hint.color=AR.Ready?Gold:White;
        if(UnityEngine.InputSystem.Keyboard.current?.escapeKey.wasPressedThisFrame==true){
            if(AR.MenuOpen)Toggle(false);else if(AR.Repositioning)AR.CancelPlacement();else Toggle(true);
        }
    }
 }
}
