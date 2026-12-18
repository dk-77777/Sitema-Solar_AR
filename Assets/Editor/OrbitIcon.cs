using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
namespace Cosmic.Editor {
 internal static class OrbitIcon {
    const string Path="Assets/Settings/Orbita.png";
    static float Stroke(float distance,float thickness)=>1-Mathf.SmoothStep(0,1,Mathf.Clamp01((Mathf.Abs(distance)-thickness)*256));
    public static void Apply(){
        if(!File.Exists(Path)){
            const int size=512;
            var icon=new Texture2D(size,size,TextureFormat.RGBA32,false);
            var pixels=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){
                Vector2 p=new Vector2(x+.5f-size/2,y+.5f-size/2)*(2f/size);
                Vector2 v=new(.891f*p.x+.454f*p.y,-.454f*p.x+.891f*p.y);
                float r=p.magnitude;
                Color ink=Color.Lerp(new Color(.015f,.03f,.075f),new Color(.065f,.16f,.255f),Mathf.Exp(-1.9f*(p-new Vector2(-.3f,.32f)).magnitude));
                Color metal=Color.Lerp(new Color(.93f,.55f,.24f),new Color(1,.91f,.69f),.55f+p.y);
                float band=Stroke(r-.37f,.028f);
                float ring=Stroke(new Vector2(v.x,v.y*3.55f).magnitude-.61f,.046f);
                if(v.y>0&&r<.402f)ring=0;
                if(v.y<0&&Mathf.Abs(new Vector2(v.x,v.y*3.55f).magnitude-.61f)<.116f)band=0;
                var dot=(p-new Vector2(.288f,.33f)).magnitude;
                if(dot<.125f)band=0;
                pixels[y*size+x]=Color.Lerp(ink,metal,Mathf.Max(Mathf.Max(band,ring),Stroke(dot,.079f)));
            }
            icon.SetPixels32(pixels);icon.Apply();File.WriteAllBytes(Path,icon.EncodeToPNG());Object.DestroyImmediate(icon);
            AssetDatabase.ImportAsset(Path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(Path);
            importer.textureCompression=TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled=false;importer.SaveAndReimport();
        }
        var image=AssetDatabase.LoadAssetAtPath<Texture2D>(Path);
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{image},IconKind.Application);
        var android=NamedBuildTarget.Android;
        foreach(var kind in PlayerSettings.GetSupportedIconKinds(android)){
            var slots=PlayerSettings.GetPlatformIcons(android,kind);
            foreach(var slot in slots){
                // Include both layers for adaptive icons and every density for legacy launchers.
                for(int layer=0;layer<slot.minLayerCount;layer++)slot.SetTexture(image,layer);
            }
            PlayerSettings.SetPlatformIcons(android,kind,slots);
        }
    }
 }
}
