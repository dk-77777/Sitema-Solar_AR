using System.Collections.Generic;
using UnityEngine;
namespace Cosmic {
 public partial class CosmicWorld {
    ExperienceCatalog catalog;
    readonly List<(Material mat,string key,Texture2D low)> maps=new();
    readonly List<Texture2D> loaded=new();
    LineRenderer tail;
    public int ActiveIndex{get;private set;}
    public Transform Sun=>sun;
    public Transform Focus{get;private set;}
    public Transform Body{get;private set;}
    public int DayMapWidth=>!Bodies[2]?0:Bodies[2].GetComponent<Renderer>().sharedMaterial.mainTexture.width;
    public event System.Action ItemChanged;
    float nextMatter;
    public void ShowItem(int index){
        if((uint)index>=catalog.items.Length)return;
        // A single copy of every textured mesh moves between the orrery and the close view.
        if(Body){
            Body.SetParent(Solar,false);
            Body.localScale=Vector3.one*(ActiveIndex==1?.085f:ActiveIndex==10?.009f:PlanetData.All[ActiveIndex-2].size);
            Body.localPosition=Vector3.zero;
            Body=null;
        }
        Prepare(index);Focus.localRotation=Quaternion.identity;
        if(sunHalo)sunHalo.SetParent(Solar,false);if(sunHalo)sunHalo.localScale=Vector3.one*(.085f*2.5f);
        ActiveIndex=index;BlackHole=index==ExperienceCatalog.Hole;
        Solar.gameObject.SetActive(index==0);
        Hole.gameObject.SetActive(BlackHole);
        Focus.gameObject.SetActive(index>0&&!BlackHole);
        if(Focus.gameObject.activeSelf){
            Body=index==1?sun:index==10?moon:Bodies[index-2];
            Body.SetParent(Focus,false);Body.localPosition=Vector3.zero;
            float size=index==7?.20f:.34f;
            Body.localScale=Vector3.one*size;
            Focus.localPosition=Vector3.up*CenterHeight(index);
            if(index==1){sunHalo.SetParent(Focus,false);sunHalo.localScale=Vector3.one*size*2.5f;}
        }
        if(BlackHole)nextMatter=0;
        appliedQuality=-1;
        ItemChanged?.Invoke();
    }
    public float Height=>BlackHole?Hole.localPosition.y:Exploring?Solar.localPosition.y:Focus.localPosition.y;
    void Detail(Transform t,bool large){
        if(!t)return;
        foreach(var filter in t.GetComponentsInChildren<MeshFilter>(true)){
            if(filter.sharedMesh==catalog.near||filter.sharedMesh==catalog.far)
                filter.sharedMesh=large?catalog.near:catalog.far;
        }
    }
    void ReleaseMaps(){
        foreach(var entry in maps)if(entry.mat)entry.mat.mainTexture=entry.low;
        // Unity owns Resources assets, including shared maps during a quick remove/replace.
        if(loaded.Count>0){loaded.Clear();if(Application.isPlaying)Resources.UnloadUnusedAssets();}
    }
    int generation;
    System.Collections.IEnumerator Upgrade(int token,Material mat,string key){
        var request=Resources.LoadAsync<Texture2D>("Textures/Ultra/ultra_"+key);
        yield return request;
        if(token!=generation||Quality!=2||!mat||!Body||Body.GetComponent<Renderer>().sharedMaterial!=mat)yield break;
        var tex=request.asset as Texture2D;
        if(tex){loaded.Add(tex);mat.mainTexture=tex;}
    }
    void ApplyQuality(){
        generation++;
        Quality=Mathf.Clamp(Quality,0,2);
        var profile=QualityProfile.All[Quality];
        QualitySettings.globalTextureMipmapLimit=profile.mip;
        if(Quality==2&&Body){
            var visible=Body.GetComponent<Renderer>().sharedMaterial;
            foreach(var entry in maps)if(entry.mat==visible&&entry.mat.mainTexture==entry.low)
                StartCoroutine(Upgrade(generation,entry.mat,entry.key));
        }else if(Quality<2 && loaded.Count>0)ReleaseMaps();
        for(int j=0;j<asteroids.Count;j++)asteroids[j].gameObject.SetActive(Exploring&&j<profile.rocks);
        foreach(var body in Bodies)Detail(body,body==Body||Quality==2);
        Detail(moon,moon==Body);
        Detail(sun,sun==Body||Quality>0);
        appliedQuality=Quality;
    }
 }
}
