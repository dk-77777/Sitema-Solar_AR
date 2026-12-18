using UnityEngine;
namespace Cosmic {
public static class CosmicVisuals {
 public static Mesh Annulus(float inner,float outer,int segments=128){
 var vertices=new Vector3[(segments+1)*2];var uv=new Vector2[vertices.Length];var triangles=new int[segments*6];
 for(int i=0;i<=segments;i++){float a=i*Mathf.PI*2/segments;var v=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));vertices[i*2]=v*inner;vertices[i*2+1]=v*outer;uv[i*2]=new Vector2((float)i/segments,0);uv[i*2+1]=new Vector2((float)i/segments,1);if(i==segments)continue;int t=i*6,j=i*2;triangles[t]=j;triangles[t+1]=j+2;triangles[t+2]=j+1;triangles[t+3]=j+1;triangles[t+4]=j+2;triangles[t+5]=j+3;}
 var mesh=new Mesh{name="Cosmic annulus"};mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;
 }
 public static Transform Ring(Transform parent,Mesh mesh,Material material,string name){var o=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));o.transform.SetParent(parent,false);o.GetComponent<MeshFilter>().sharedMesh=mesh;o.GetComponent<MeshRenderer>().sharedMaterial=material;return o.transform;}
}
}
