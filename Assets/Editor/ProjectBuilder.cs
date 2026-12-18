using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Android;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Unity.XR.CoreUtils.Editor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.Management;
using Unity.XR.CoreUtils;
namespace Cosmic.Editor {
public static class ProjectBuilder {
 const string ScenePath="Assets/Scenes/CosmicObservatory.unity";
 [MenuItem("Cosmic/1. Preparar projeto e cena")]
 public static void Prepare(){
 Directory.CreateDirectory("Builds");
 AudioMixerBuilder.Generate();
 foreach(var guid in AssetDatabase.FindAssets("t:AudioClip",new[]{"Assets/Resources/Audio"})){
 var path=AssetDatabase.GUIDToAssetPath(guid);
 var importer=(AudioImporter)AssetImporter.GetAtPath(path);
 bool music=path.EndsWith("ambient.wav")||path.EndsWith("blackhole.wav")||path.EndsWith("solar.wav");
 var settings=importer.defaultSampleSettings;
 var format=music?AudioCompressionFormat.Vorbis:AudioCompressionFormat.PCM;
 var loading=music?AudioClipLoadType.CompressedInMemory:AudioClipLoadType.DecompressOnLoad;
 if(importer.forceToMono&&settings.compressionFormat==format&&settings.loadType==loading)continue;
 importer.forceToMono=true;settings.compressionFormat=format;settings.loadType=loading;settings.quality=.82f;
 importer.defaultSampleSettings=settings;importer.SaveAndReimport();}
 
 OrbitIcon.Apply();
 var config=UnityEditor.XR.ARCore.ARCoreSettings.GetOrCreateSettings();
 config.requirement=UnityEditor.XR.ARCore.ARCoreSettings.Requirement.Required;
 config.depth=UnityEditor.XR.ARCore.ARCoreSettings.Requirement.Optional;
 var androidTools=Path.Combine(EditorApplication.applicationContentsPath,"PlaybackEngines/AndroidPlayer");
 AndroidExternalToolsSettings.sdkRootPath=Path.Combine(androidTools,"SDK");AndroidExternalToolsSettings.ndkRootPath=Path.Combine(androidTools,"NDK");AndroidExternalToolsSettings.jdkRootPath=Path.Combine(androidTools,"OpenJDK");
 Directory.CreateDirectory("Assets/Scenes");Directory.CreateDirectory("Assets/Settings");Directory.CreateDirectory("Assets/Prefabs");
 foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/Resources/Textures"})){
 var path=AssetDatabase.GUIDToAssetPath(guid);var importer=(TextureImporter)AssetImporter.GetAtPath(path);
 var initial=importer.GetPlatformTextureSettings("Android");
 if(initial.overridden&&initial.format==TextureImporterFormat.ASTC_6x6&&initial.maxTextureSize==(path.Contains("/Ultra/")?4096:2048)&&importer.wrapModeV==TextureWrapMode.Clamp&&importer.sRGBTexture!=path.Contains("earth_clouds")&&importer.mipmapEnabled)continue;
 importer.mipmapEnabled=true;importer.maxTextureSize=path.Contains("/Ultra/")?4096:2048;
 importer.sRGBTexture=!path.Contains("earth_clouds");importer.wrapModeU=TextureWrapMode.Repeat;importer.wrapModeV=TextureWrapMode.Clamp;importer.textureCompression=TextureImporterCompression.Compressed;
 importer.alphaIsTransparency=path.Contains("ring_alpha");
 var android=importer.GetPlatformTextureSettings("Android");android.overridden=true;android.maxTextureSize=importer.maxTextureSize;android.format=TextureImporterFormat.ASTC_6x6;importer.SetPlatformTextureSettings(android);importer.SaveAndReimport();}
 var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/CosmicURP.asset");
 if(!pipeline){var renderer=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(renderer,"Assets/Settings/CosmicRenderer.asset");
 // AR background requires this renderer feature in URP.
 var featureType=TypeCache.GetTypesDerivedFrom<ScriptableRendererFeature>().FirstOrDefault(t=>t.Name=="ARBackgroundRendererFeature");
 if(featureType==null)throw new InvalidOperationException("ARBackgroundRendererFeature não encontrada. Confirme importação do AR Foundation/URP.");
 var feature=(ScriptableRendererFeature)ScriptableObject.CreateInstance(featureType);feature.name="AR Background";AssetDatabase.AddObjectToAsset(feature,renderer);renderer.rendererFeatures.Add(feature);EditorUtility.SetDirty(renderer);
 pipeline=ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();AssetDatabase.CreateAsset(pipeline,"Assets/Settings/CosmicURP.asset");var so=new SerializedObject(pipeline);so.FindProperty("m_RendererDataList").arraySize=1;so.FindProperty("m_RendererDataList").GetArrayElementAtIndex(0).objectReferenceValue=renderer;so.ApplyModifiedPropertiesWithoutUndo();}
 pipeline.msaaSampleCount=2;EditorUtility.SetDirty(pipeline);
 var graphics=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);var shaders=graphics.FindProperty("m_AlwaysIncludedShaders");if(shaders!=null){foreach(var name in new[]{"Cosmic/Halo","Cosmic/Space","Cosmic/Ghost","Cosmic/Footprint","Cosmic/Planet","Cosmic/Clouds","Cosmic/Atmosphere","Cosmic/Rings","Cosmic/Accretion","Universal Render Pipeline/Unlit"}){var shader=Shader.Find(name);if(!shader)throw new Exception("Shader ausente: "+name);bool present=false;for(int i=0;i<shaders.arraySize;i++)if(shaders.GetArrayElementAtIndex(i).objectReferenceValue==shader)present=true;if(!present){shaders.InsertArrayElementAtIndex(shaders.arraySize);shaders.GetArrayElementAtIndex(shaders.arraySize-1).objectReferenceValue=shader;}}graphics.ApplyModifiedPropertiesWithoutUndo();}
 GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;
 PlayerSettings.bundleVersion="5.0";PlayerSettings.enableFrameTimingStats=true;PlayerSettings.Android.bundleVersionCode=7;PlayerSettings.companyName="Cosmic Observatory";PlayerSettings.productName="Órbita";PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.cosmicobservatory.sistemasolar");PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;PlayerSettings.Android.targetSdkVersion=AndroidSdkVersions.AndroidApiLevelAuto;PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android,false);PlayerSettings.SetGraphicsAPIs(BuildTarget.Android,new[]{GraphicsDeviceType.OpenGLES3});PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
 PlayerSettings.runInBackground=true;PlayerSettings.Android.applicationEntry=AndroidApplicationEntry.Activity;
 var player=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);var input=player.FindProperty("activeInputHandler");if(input!=null){input.intValue=1;player.ApplyModifiedPropertiesWithoutUndo();}
 var general=XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
 if(!general){var perTarget=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();AssetDatabase.CreateAsset(perTarget,"Assets/Settings/XRGeneralSettings.asset");EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey,perTarget,true);general=ScriptableObject.CreateInstance<XRGeneralSettings>();perTarget.SetSettingsForBuildTarget(BuildTargetGroup.Android,general);AssetDatabase.AddObjectToAsset(general,perTarget);}
 if(!general.Manager){var manager=ScriptableObject.CreateInstance<XRManagerSettings>();AssetDatabase.AddObjectToAsset(manager,general);general.Manager=manager;}
 general.InitManagerOnStart=true;
 if(!XRPackageMetadataStore.AssignLoader(general.Manager,"UnityEngine.XR.ARCore.ARCoreLoader",BuildTargetGroup.Android))throw new InvalidOperationException("Não foi possível habilitar ARCore.");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 new GameObject("AR Session",typeof(ARSession),typeof(ARInputManager)).GetComponent<ARSession>().enabled=false;
 var origin=new GameObject("XR Origin",typeof(XROrigin));var offset=new GameObject("Camera Offset");offset.transform.SetParent(origin.transform,false);var cameraGO=new GameObject("AR Camera",typeof(Camera),typeof(AudioListener),typeof(ARCameraManager),typeof(ARCameraBackground));cameraGO.GetComponent<ARCameraManager>().enabled=false;cameraGO.GetComponent<ARCameraBackground>().enabled=false;cameraGO.tag="MainCamera";cameraGO.transform.SetParent(offset.transform,false);var camera=cameraGO.GetComponent<Camera>();camera.nearClipPlane=.01f;camera.farClipPlane=30;
 var feed=cameraGO.GetComponent<ARCameraManager>();
 feed.requestedLightEstimation=LightEstimation.AmbientColor|LightEstimation.AmbientIntensity;
 var depth=cameraGO.AddComponent<AROcclusionManager>();depth.enabled=false;
 depth.requestedEnvironmentDepthMode=EnvironmentDepthMode.Fastest;
 depth.environmentDepthTemporalSmoothingRequested=true;
 depth.requestedOcclusionPreferenceMode=OcclusionPreferenceMode.PreferEnvironmentOcclusion;
 var pose=cameraGO.AddComponent<UnityEngine.InputSystem.XR.TrackedPoseDriver>();
 pose.ignoreTrackingState=true; // HandheldARInputDevice has only position and rotation. ARSession gates interactions.
 pose.updateType=UnityEngine.InputSystem.XR.TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
 pose.positionInput=new UnityEngine.InputSystem.InputActionProperty(new UnityEngine.InputSystem.InputAction("Position",binding:"<HandheldARInputDevice>/devicePosition"));pose.rotationInput=new UnityEngine.InputSystem.InputActionProperty(new UnityEngine.InputSystem.InputAction("Rotation",binding:"<HandheldARInputDevice>/deviceRotation"));
 origin.GetComponent<XROrigin>().CameraYOffset=0;
 origin.GetComponent<XROrigin>().Camera=camera;origin.GetComponent<XROrigin>().CameraFloorOffsetObject=offset;
 var planes=origin.AddComponent<ARPlaneManager>();planes.enabled=false;planes.requestedDetectionMode=PlaneDetectionMode.Horizontal;var rays=origin.AddComponent<ARRaycastManager>();var anchors=origin.AddComponent<ARAnchorManager>();
 var app=new GameObject("Cosmic Application");var placement=app.AddComponent<ARPlacementController>();placement.Camera=camera;placement.Planes=planes;placement.Rays=rays;placement.Anchors=anchors;app.AddComponent<ObjectSpawner>().catalog=CatalogBuilder.Generate();var hud=app.AddComponent<HUDController>();hud.AR=placement;
 // Save reusable authoring prefab; runtime controllers construct the spatial model.
 PrefabUtility.SaveAsPrefabAssetAndConnect(app,"Assets/Prefabs/CosmicApplication.prefab",InteractionMode.AutomatedAction);placement.Camera=camera;placement.Planes=planes;placement.Rays=rays;placement.Anchors=anchors;
 EditorSceneManager.SaveScene(scene,ScenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
 AssetDatabase.SaveAssets();AssetDatabase.Refresh();Debug.Log("Cosmic: projeto preparado. Execute Project Validation antes do build.");
 }
 public static void Validate(){
 var method=typeof(BuildValidator).GetMethod("GetCurrentValidationIssues",BindingFlags.Static|BindingFlags.NonPublic);
 var issues=new HashSet<BuildValidationRule>();
 for(int pass=0;pass<4;pass++){issues.Clear();method.Invoke(null,new object[]{issues,BuildTargetGroup.Android});var fixes=issues.Where(r=>r.Error&&r.FixItAutomatic&&r.FixIt!=null).ToArray();if(fixes.Length==0)break;foreach(var rule in fixes){Debug.Log("Cosmic validation fix: "+rule.Message);rule.FixIt();}}
 issues.Clear();method.Invoke(null,new object[]{issues,BuildTargetGroup.Android});Directory.CreateDirectory("Builds");var registry=(Dictionary<BuildTargetGroup,List<BuildValidationRule>>)typeof(BuildValidator).GetField("s_PlatformRules",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
 if(!registry.TryGetValue(BuildTargetGroup.Android,out var rules)||rules.Count==0)throw new Exception("Regras XR Android não carregadas.");
 File.WriteAllText("Builds/ProjectValidation.txt",$"Android XR: {rules.Count} registered rules, {issues.Count(r=>r.Error)} mandatory errors, {issues.Count(r=>!r.Error)} warnings.\n"+string.Join("\n",issues.Select(r=>(r.Error?"ERROR ":"WARNING ")+r.Message)));
 if(issues.Any(r=>r.Error))throw new Exception("XR Project Validation: mandatory errors remain.");AssetDatabase.SaveAssets();
 }
 [MenuItem("Cosmic/2. Compilar APK Android")]
 public static void Build(){Prepare();Directory.CreateDirectory("Builds");if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android))throw new Exception("Android Build Support ausente.");Validate();EditorUserBuildSettings.buildAppBundle=false;var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{ScenePath},locationPathName="Builds/AR_SistemaSolar.apk",target=BuildTarget.Android,options=BuildOptions.None});File.WriteAllText("Builds/build-summary.txt",$"Unity {Application.unityVersion}\nResultado: {report.summary.result}\nErrors: {report.summary.totalErrors}\nWarnings: {report.summary.totalWarnings}\nBytes: {report.summary.totalSize}\nARM64 / IL2CPP / GLES3 / min API 26\n");if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build falhou: "+report.summary.result);}
}
}
