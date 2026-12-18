using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
namespace Cosmic.Editor {
 internal static class CatalogBuilder {
    const string Folder="Assets/Prefabs/";
    static GameObject Save(GameObject go){
        var prefab=PrefabUtility.SaveAsPrefabAsset(go,Folder+go.name+".prefab");
        UnityEngine.Object.DestroyImmediate(go);
        if(!prefab)throw new Exception("Prefab inválido");
        return prefab;
    }
    static Mesh LoadMesh(string name){
        var mesh=AssetDatabase.LoadAllAssetsAtPath("Assets/Models/"+name+".fbx").OfType<Mesh>().First();
        if(Math.Abs(mesh.bounds.size.x-1)>(name=="Rock"?.25f:.1f) || mesh.uv.Length==0)throw new Exception("UV/escala "+name+" "+mesh.bounds);
        return mesh;
    }
    public static ExperienceCatalog Generate(){
        var data=AssetDatabase.LoadAssetAtPath<ExperienceCatalog>("Assets/Resources/Catalog.asset");
        if(!data){data=ScriptableObject.CreateInstance<ExperienceCatalog>();AssetDatabase.CreateAsset(data,"Assets/Resources/Catalog.asset");}
        data.items=new ExperienceDefinition[ExperienceCatalog.Count];
        data.items[0]=new ExperienceDefinition("Sistema Solar",Save(new GameObject("SistemaSolar")));
        data.items[1]=new ExperienceDefinition("Sol",null);
        for(int i=0;i<8;i++)data.items[i+2]=new ExperienceDefinition(PlanetData.All[i].name,null);
        data.items[10]=new ExperienceDefinition("Lua",null);
        data.items[11]=new ExperienceDefinition("Buraco negro",Save(new GameObject("BuracoNegro")));
        data.near=LoadMesh("PlanetNear");data.far=LoadMesh("PlanetFar");data.rock=LoadMesh("Rock");
        var planet=new GameObject("PlanetView",typeof(MeshRenderer),typeof(MeshFilter),typeof(SphereCollider));
        planet.GetComponent<MeshFilter>().sharedMesh=data.far;
        data.planet=Save(planet);
        data.orbit=Save(new GameObject("OrbitView",typeof(LineRenderer)));
        data.effects=Save(new GameObject("SolarEffects",typeof(CosmicEffects)));
        data.hud=Save(new GameObject("CosmicHUD",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster)));
        EditorUtility.SetDirty(data);
        return data;
    }
 }
}
