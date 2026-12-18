using System;
using System.IO;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.Profiling;
namespace Cosmic {
 [Serializable] public struct QualityProfile {
    public string name;
    public int mip,particles,rocks;
    public float scale;
    public QualityProfile(string name,int mip,int count,int rocks,float scale){
        this.name=name;this.mip=mip;particles=count;this.rocks=rocks;this.scale=scale;
    }
    public static readonly QualityProfile[] All={
        new("Econômico",1,16,24,.8f), new("Equilibrado",0,32,48,.95f), new("Ultra",0,64,80,1)
    };
 }
 public sealed class QualityController:MonoBehaviour {
    public bool Automatic{get;private set;}
    public float FrameMs{get;private set;}
    public static int Recommend(int level,float ms,int slowWindows,int fastWindows,bool ultraAllowed){
        if(ms>35&&slowWindows>=2)return Mathf.Max(0,level-1);
        if(ms<20&&fastWindows>=4)return Mathf.Min(ultraAllowed?2:1,level+1);
        return level;
    }
    CosmicWorld world;
    int frames,last=-1;
    #if !UNITY_EDITOR
    int slow,fast;
    #endif
    float duration,warmup=3;
    bool high;
    readonly FrameTiming[] timing=new FrameTiming[1];
    ProfilerRecorder draws;
    UniversalRenderPipelineAsset pipeline;
    string file;
    public void Choose(int level){
        Automatic=level<0;
        PlayerPrefs.SetInt("adaptive",Automatic?1:0);
        if(!Automatic){world.Quality=level;PlayerPrefs.SetInt("quality",level);}
        #if !UNITY_EDITOR
        slow=fast=0;
        #endif
        warmup=3;
    }
    void Start(){
        world=GetComponent<CosmicWorld>();
        Automatic=true;
        high=SystemInfo.maxTextureSize>=4096&&SystemInfo.systemMemorySize>=5500&&SystemInfo.SupportsTextureFormat(TextureFormat.ASTC_6x6);
        if(Automatic)world.Quality=SystemInfo.maxTextureSize<2048||SystemInfo.systemMemorySize<3000?0:1;
        draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count",1);
        #if UNITY_ANDROID && !UNITY_EDITOR
        pipeline=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        // ARSession controls frame pacing while tracking. Only set our own cap in demo.
        if(UnityEngine.XR.ARFoundation.ARSession.state!=UnityEngine.XR.ARFoundation.ARSessionState.SessionTracking)Application.targetFrameRate=60;
        if(Debug.isDebugBuild||PlayerPrefs.GetInt("diagnostic",0)==1){
        file=Path.Combine(Application.persistentDataPath,"cosmic-performance.csv");
        try{
            File.AppendAllText(file,$"# {SystemInfo.deviceModel} | {SystemInfo.operatingSystem} | {Screen.width}x{Screen.height} | start {Time.realtimeSinceStartup:F2}s\ntime_s,quality,ms,cpu_ms,gpu_ms,unity_bytes,draws,scale,thermal_status\n");
        }catch(IOException){file=null;}
        }
        #endif
    }
    int Thermal(){
        #if UNITY_ANDROID && !UNITY_EDITOR
        try{
            using var version=new AndroidJavaClass("android.os.Build$VERSION");
            if(version.GetStatic<int>("SDK_INT")<29)return -1;
            using var unity=new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using var activity=unity.GetStatic<AndroidJavaObject>("currentActivity");
            using var power=activity.Call<AndroidJavaObject>("getSystemService","power");
            return power.Call<int>("getCurrentThermalStatus");
        }catch(AndroidJavaException){return -1;}
        #else
        return -1;
        #endif
    }
    void Update(){
        if(last!=world.Quality){
            last=world.Quality;warmup=3;duration=0;frames=0;
            if(pipeline){pipeline.renderScale=QualityProfile.All[last].scale;pipeline.msaaSampleCount=last==0?1:2;}
        }
        if(warmup>0){warmup-=Time.unscaledDeltaTime;return;}
        duration+=Time.unscaledDeltaTime;frames++;
        if(duration<5)return;
        FrameMs=1000*duration/frames;duration=0;frames=0;
        FrameTimingManager.CaptureFrameTimings();
        var available=FrameTimingManager.GetLatestTimings(1,timing)>0;
        int heat=Thermal();
        if(file!=null)try{
            File.AppendAllText(file,FormattableString.Invariant($"{Time.realtimeSinceStartup:F2},{last},{FrameMs:F2},{(available?timing[0].cpuFrameTime:-1):F2},{(available?timing[0].gpuFrameTime:-1):F2},{Profiler.GetTotalAllocatedMemoryLong()},{(draws.Valid?draws.LastValue:-1)},{(pipeline?pipeline.renderScale:1):F2},{heat}\n"));
        }catch(IOException){file=null;}
        if(!Automatic||world.Clock.Paused)return;
        #if !UNITY_EDITOR
        slow=FrameMs>35?slow+1:0;
        fast=FrameMs<20&&heat<2?fast+1:0;
        int next=heat>=3?0:Recommend(last,FrameMs,slow,fast,high);
        if(next!=last){world.Quality=next;slow=fast=0;}
        if(UnityEngine.XR.ARFoundation.ARSession.state!=UnityEngine.XR.ARFoundation.ARSessionState.SessionTracking)Application.targetFrameRate=heat>=3||slow>=2?30:60;
        #endif
    }
    void OnApplicationPause(bool paused){warmup=3;duration=0;frames=0;}
    void OnDestroy(){draws.Dispose();}
 }
}
