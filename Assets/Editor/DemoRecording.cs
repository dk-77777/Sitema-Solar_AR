using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Cosmic.Editor {
 [InitializeOnLoad]
 public static class DemoRecording {
  const int Width = 720, Height = 1280, Rate = 24;
  const string Key = "CosmicRecord";
  static MediaEncoder encoder;
  static Texture2D pixels;
  static RenderTexture target;
  static Camera camera;
  static int index, previousFrame = -1;
  static DemoRecording() { EditorApplication.update += Record; }

  public static void Run() {
   EditorSceneManager.OpenScene("Assets/Scenes/CosmicObservatory.unity");
   Directory.CreateDirectory("Builds");
   SessionState.SetBool(Key,true);
   EditorApplication.EnterPlaymode();
  }

  static void Record() {
   if (!SessionState.GetBool(Key,false) || !EditorApplication.isPlaying ||
       Time.frameCount < 12 || previousFrame == Time.frameCount) return;
   previousFrame = Time.frameCount;
   try {
    var hud = UnityEngine.Object.FindAnyObjectByType<HUDController>();
    if (!hud || !hud.AR.World) return;
    if (encoder == null) {
     Time.captureFramerate = Rate;
     camera = Camera.main;
     target = new RenderTexture(Width, Height, 24){antiAliasing=2};
     camera.targetTexture = target;
     var canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
     canvas.renderMode = RenderMode.ScreenSpaceCamera;
     canvas.worldCamera = camera;
     canvas.planeDistance = .3f;canvas.GetComponent<CanvasScaler>().scaleFactor=Width/400f;
     pixels = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
     var video = new VideoTrackAttributes {
      frameRate = new MediaRational(Rate), width = Width, height = Height,
      includeAlpha = false, bitRateMode = VideoBitrateMode.High
     };
     encoder = new MediaEncoder(Path.GetFullPath("Builds/Demonstracao-Unity.mp4"), video);
    }
    int[] order={4,0,1,2,3,5,6,7,8,9,10,11};
    if(index%(Rate*2)==0)hud.Show(order[index/(Rate*2)]);
    hud.AR.FrameDemo();hud.AR.SendMessage("AnimateAppearance");if(index%(Rate*2)==0){hud.SendMessage("LateUpdate");hud.AR.World.SendMessage("Update");}
    Canvas.ForceUpdateCanvases();
    camera.Render();
    var previous = RenderTexture.active;
    RenderTexture.active = target;
    pixels.ReadPixels(new Rect(0,0,Width,Height),0,0,false);
    pixels.Apply(false);
    RenderTexture.active = previous;
    if (!encoder.AddFrame(pixels)) throw new Exception("Falha ao gravar o quadro "+index);
    if (index % Rate == 0) Debug.Log("Cosmic video frame "+index);
    if (++index == Rate*24) {
     encoder.Dispose();
     encoder = null;
     Time.captureFramerate = 0;
     camera.targetTexture = null;
     target.Release();
     SessionState.SetBool(Key,false);
     Debug.Log("Cosmic video complete: "+index+" frames");
     EditorApplication.Exit(0);
    }
   } catch(Exception exception) {
    SessionState.SetBool(Key,false);
    encoder?.Dispose();
    Debug.LogException(exception);
    EditorApplication.Exit(1);
   }
  }
 }
}
