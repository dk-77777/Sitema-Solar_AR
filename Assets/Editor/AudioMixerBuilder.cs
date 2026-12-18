using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
namespace Cosmic.Editor {
public static class AudioMixerBuilder {
 public static void Generate(){
 const string path="Assets/Resources/Audio/CosmicMixer.mixer";
 if(AssetDatabase.LoadAssetAtPath<AudioMixer>(path))return;
 var type=TypeCache.GetTypesDerivedFrom<AudioMixer>().First(t=>t.Name=="AudioMixerController");
 var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.Instance;
 File.WriteAllText("Builds/mixer-api.txt",string.Join("\n",type.GetMethods(flags).Where(m=>m.Name.Contains("Group")||m.Name.Contains("CreateMixer")).Select(m=>m.ToString())));
 var factory=type.GetMethod("CreateMixerControllerAtPath",flags);var mixer=(AudioMixer)factory.Invoke(null,new object[]{path});
 var master=type.GetProperty("masterGroup",flags).GetValue(mixer);
 var create=type.GetMethods(flags).First(m=>m.Name=="CreateNewGroup");
 foreach(var name in new[]{"Music","Effects","Interface"}){
 var args=create.GetParameters().Select(p=>p.ParameterType==typeof(string)?(object)name:p.ParameterType==typeof(bool)?false:Activator.CreateInstance(p.ParameterType)).ToArray();
 var group=(UnityEngine.Object)create.Invoke(mixer,args);var so=new SerializedObject((UnityEngine.Object)master);var children=so.FindProperty("m_Children");children.InsertArrayElementAtIndex(children.arraySize);children.GetArrayElementAtIndex(children.arraySize-1).objectReferenceValue=group;so.ApplyModifiedPropertiesWithoutUndo();
 }
 EditorUtility.SetDirty(mixer);AssetDatabase.SaveAssets();
 }
}
}
