using UnityEngine;
using UnityEngine.UI;
using Kind=Cosmic.OrbitGraphic.Kind;
namespace Cosmic {
 public partial class HUDController {
    public static float Density(){
        #if UNITY_ANDROID && !UNITY_EDITOR
        try{
            using var player=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var app=player.GetStatic<AndroidJavaObject>("currentActivity");
            using var res=app.Call<AndroidJavaObject>("getResources");
            using var metrics=res.Call<AndroidJavaObject>("getDisplayMetrics");
            return metrics.Get<float>("density");
        }catch(AndroidJavaException){}
        #endif
        return Mathf.Max(1,Screen.width/432f);
    }

    static readonly Color Gold=new(1,.81f,.53f),White=new(.96f,.97f,1),Glass=new(.032f,.057f,.105f,.92f);
    static readonly Vector2 Mid=new(.5f,.5f),Bottom=new(.5f,0);
    RectTransform Box(string name,Transform parent,Vector2 anchor,float x,float y,float width,float height){
        var t=(RectTransform)new GameObject(name,typeof(RectTransform)).transform;
        t.SetParent(parent,false);t.anchorMin=t.anchorMax=anchor;t.sizeDelta=new(width,height);
        t.anchoredPosition=new(x,y);return t;
    }
    OrbitGraphic Art(RectTransform t,Kind kind,Color color){
        var g=t.gameObject.AddComponent<OrbitGraphic>();g.kind=kind;g.color=color;g.raycastTarget=false;return g;
    }
    Text Label(Transform t,string value,float x,float y,float width,float height,int size,Color color,bool bold=false){
        var a=Box("Texto",t,Mid,x,y,width,height).gameObject.AddComponent<Text>();
        a.raycastTarget=false;a.font=font;a.text=value;a.fontSize=size;a.color=color;a.alignment=TextAnchor.MiddleCenter;
        a.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        return a;
    }
    Button Tap(RectTransform t,UnityEngine.Events.UnityAction action){
        Graphic g=t.GetComponent<Graphic>();
        if(!g){g=t.gameObject.AddComponent<Image>();g.color=Color.clear;}
        g.raycastTarget=true;
        var b=t.gameObject.AddComponent<Button>();b.targetGraphic=g;
        var colors=b.colors;colors.pressedColor=new(.53f,.69f,.8f);colors.fadeDuration=.085f;b.colors=colors;
        b.navigation=new Navigation{mode=Navigation.Mode.None};
        b.onClick.AddListener(()=>{audioDirector.Click();action();});return b;
    }
    RectTransform Icon(string name,Transform parent,Vector2 anchor,float x,float y,Kind kind,UnityEngine.Events.UnityAction action,bool chip=true){
        var btn=Box(name,parent,anchor,x,y,48,48);
        if(chip)Art(btn,Kind.Glass,Glass);
        Art(Box("Símbolo",btn,Mid,0,0,40,40),kind,kind==Kind.All?Gold:White);
        Tap(btn,action);return btn;
    }
    void BuildSheet(){
        sheet=Box("Preferências",safe,Mid,0,0,0,0);
        sheet.anchorMin=Vector2.zero;sheet.anchorMax=Vector2.one;
        Tap(sheet,()=>Toggle(false));sheet.GetComponent<Image>().color=new(0,.01f,.04f,.55f);
        var panel=Box("Painel",sheet,Bottom,0,170,290,304);
        Art(panel,Kind.Glass,new Color(.036f,.061f,.11f,.99f)).raycastTarget=true;
        Label(panel,"Ó R B I T A",0,119,155,28,15,Gold,true);
        Icon("Fechar",panel,Mid,114,119,Kind.Close,()=>Toggle(false),false);
        var sound=Box("Som",panel,Mid,0,63,254,48);Art(sound,Kind.Glass,Glass);
        soundText=Label(sound,"",0,0,240,46,16,White);
        Tap(sound,()=>{audioDirector.Master=audioDirector.Master>0?0:.7f;audioDirector.Save();RefreshSheet();});
        var mode=Box("Câmera",panel,Mid,0,7,254,48);Art(mode,Kind.Glass,Glass);
        modeText=Label(mode,"",0,0,240,46,16,White);
        Tap(mode,()=>{Toggle(false);
        #if UNITY_EDITOR
        AR.Center();
        #else
        if(AR.Demo)AR.ReturnToAR();else AR.CreateDemo();
        #endif
        });
        Label(panel,"Gire o globo. Mova pela base. Amplie com dois dedos. Toque duas vezes no nome para restaurar.",0,-54,262,60,12,White);
        Label(panel,"Mapas adaptados de Solar System Scope",0,-96,280,22,12,new Color(.73f,.81f,.9f));
        var source=Box("Fonte",panel,Mid,-53,-124,163,48);
        Label(source,"solarsystemscope.com",0,0,160,30,12,Gold);
        Tap(source,()=>Application.OpenURL("https://www.solarsystemscope.com/textures/"));
        var license=Box("Licença",panel,Mid,81,-124,103,48);
        Label(license,"CC BY 4.0",0,0,99,30,12,Gold);
        Tap(license,()=>Application.OpenURL("https://creativecommons.org/licenses/by/4.0/"));
        Toggle(false);
    }
    void RefreshSheet(){
        soundText.text=audioDirector.Master>0?"Som ligado":"Som desligado";
        modeText.text=AR.Demo?"Usar câmera em RA":"Ver sem câmera";
        #if UNITY_EDITOR
        modeText.text="Voltar ao centro";
        #endif
    }
    void Toggle(bool open){
        AR.MenuOpen=open;sheet.gameObject.SetActive(open);
        if(open)RefreshSheet();
    }
 }
}
