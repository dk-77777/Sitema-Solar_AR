using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
namespace Cosmic {
 public partial class ARPlacementController {
    ARCameraManager feed;
    AROcclusionManager depth;
    Color roomLight=Color.white,targetLight=Color.white;
    float lightStamp=-5;
    void SetSensors(bool enabled){
        if(!Camera)return;
        feed=Camera.GetComponent<ARCameraManager>();
        depth=Camera.GetComponent<AROcclusionManager>();
        if(feed){
            feed.frameReceived-=Lighting;
            if(enabled)feed.frameReceived+=Lighting;
        }
        if(depth)depth.enabled=enabled;
        if(!enabled){roomLight=targetLight=Color.white;Shader.SetGlobalColor("_RoomLight",Color.white);}
    }
    void Lighting(ARCameraFrameEventArgs frame){
        var e=frame.lightEstimation;
        if(!e.averageBrightness.HasValue&&!e.colorCorrection.HasValue)return;
        lightStamp=Time.unscaledTime;
        var color=e.colorCorrection??Color.white;
        float gain=Mathf.Clamp(.78f+.26f*(e.averageBrightness??.85f),.80f,1.12f);
        float white=Mathf.Max(.05f,color.maxColorComponent);
        targetLight=Color.Lerp(Color.white,color/white,.24f)*gain;
    }
    void UpdateLighting(){
        if(Demo||Time.unscaledTime-lightStamp>1.2f)targetLight=Color.white;
        roomLight=Color.Lerp(roomLight,targetLight,1-Mathf.Exp(-2*Time.unscaledDeltaTime));
        Shader.SetGlobalColor("_RoomLight",roomLight);
        if(depth&&depth.enabled&&World){
            bool want=World.Quality>0;
            var mode=want?EnvironmentDepthMode.Fastest:EnvironmentDepthMode.Disabled;
            if(depth.requestedEnvironmentDepthMode!=mode)depth.requestedEnvironmentDepthMode=mode;
        }
    }
    public void ShowHandle(float opacity){
        if(shadowMat)shadowMat.SetFloat("_Visibility",opacity);
    }
    void Reveal(){appeared=Time.unscaledTime;}
    void AnimateAppearance(){
        if(!World||Repositioning)return;
        float t=Mathf.Clamp01((Time.unscaledTime-appeared)/.21f);
        float size=World.ReducedMotion?1:Mathf.SmoothStep(.84f,1,t);
        World.transform.localScale=Vector3.one*size;
        World.transform.localPosition=Vector3.up*World.Height*(1-size);
        if(shadowMat){
            Vector3 axis=shadow.transform.InverseTransformDirection(World.LightAxis);
            float gap=World.Height/ExperienceCatalog.Width(activeItem);
            shadowMat.SetVector("_Cast",new Vector4(-axis.x*gap*.32f,-axis.y*gap*.32f,gap,0));
            Vector3 normal=World.Body?shadow.transform.InverseTransformDirection(World.Body.up):Vector3.forward;
            shadowMat.SetVector("_Axis",normal);
            shadowMat.SetFloat("_Strength",Mathf.Clamp(.52f*roomLight.maxColorComponent/(.83f+gap*.42f),.22f,.52f));
            shadowMat.SetFloat("_Falloff",World.Exploring?3:World.BlackHole?6:World.ActiveIndex==7?9:5);
            shadowMat.SetFloat("_Ring",World.ActiveIndex==7?1:0);
            shadowMat.SetFloat("_Progress",HoldProgress);
            var grip=shadow.transform.InverseTransformPoint(Grip());
            shadowMat.SetVector("_Grip",new Vector4(grip.x*2.16f,grip.y*2.16f,0,0));
        }
    }
    float recoveryYaw,acceptedYaw;
    bool RecoverPose(){
        var target=anchor.transform.TransformPoint(anchorOffset);
        float yaw=Mathf.DeltaAngle(anchorHeading,anchor.transform.eulerAngles.y);
        bool headingJump=Mathf.Abs(Mathf.DeltaAngle(acceptedYaw,yaw))>18&&!Busy&&Time.unscaledTime-appeared>.5f;
        bool jump=!dragging&&!multiple&&(target-root.position).sqrMagnitude>.09f*.09f;
        if(!recovering&&!jump&&!headingJump){acceptedYaw=yaw;return true;}
        if(Mathf.Abs(Mathf.DeltaAngle(recoveryYaw,yaw))>2){recovery.Clear();recoveryYaw=yaw;}
        if(!recovering){recovering=true;recovery.Clear();AbortInput();}
        State=PlacementState.TrackingLost;Status="Recuperando a posição…";
        if(jump||headingJump||lostSince>=0&&Time.unscaledTime-lostSince>.32f)root.gameObject.SetActive(false);
        if(!recovery.Push(target,Time.unscaledTime,.19f,.022f))return false;
        acceptedYaw=yaw;recovering=false;root.position=recovery.Mean;
        root.rotation=Quaternion.Euler(0,requestedYaw+Mathf.DeltaAngle(anchorHeading,anchor.transform.eulerAngles.y),0);
        if(!root.gameObject.activeSelf)Reveal();
        return true;
    }
    bool Usable(ARPlane plane){
        return plane&&!plane.subsumedBy&&plane.trackingState==TrackingState.Tracking&&
            plane.alignment==PlaneAlignment.HorizontalUp&&Mathf.Abs(plane.transform.position.y-root.position.y)<.045f;
    }
    bool FindSurface(){
        if(Demo)return true;
        if(placedPlane&&placedPlane.subsumedBy)placedPlane=placedPlane.subsumedBy;
        if(Usable(placedPlane)&&Clearance(placedPlane,root.position)>=0)return true;
        ARPlane match=null;
        float best=0;
        foreach(var plane in Planes.trackables){
            if(!Usable(plane))continue;
            float available=Clearance(plane,root.position);
            if(available>best){match=plane;best=available;}
        }
        placedPlane=match;return match;
    }
    float BoundScale(float value){
        float limit=ModelGesture.MaxScale;
        if(!Demo&&World&&root){
            if(!FindSurface())return activeItem>=0&&requestedScale>0?requestedScale:ModelGesture.Clamp(value);
            room=Clearance(placedPlane,root.position);
            limit=Mathf.Min(limit,SurfaceFit.Available(room)/ExperienceCatalog.Width(activeItem));
        }
        return Mathf.Min(ModelGesture.Clamp(value),Mathf.Max(.02f,limit));
    }
    Vector3 LimitPosition(Vector3 proposed,float scale){
        proposed.y=root.position.y;
        if(Demo)return proposed;
        if(!FindSurface()){Notify("Volte a mirar a mesa",.85f);return root.position;}
        float radius=SurfaceFit.Footprint(ExperienceCatalog.Width(activeItem)*scale);
        Clearance(placedPlane,proposed);
        var local=placedPlane.transform.InverseTransformPoint(proposed);
        if(!SurfaceFit.Constrain(new Vector2(local.x,local.z),polygon,radius,out var p)){
            Notify("Falta espaço. Reduza o tamanho.",.9f);return root.position;
        }
        var limited=placedPlane.transform.TransformPoint(new Vector3(p.x,local.y,p.y));
        limited.y=root.position.y;
        return limited;
    }
 }
}
