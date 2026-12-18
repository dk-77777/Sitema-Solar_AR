using UnityEngine;
using UnityEngine.UI;
namespace Cosmic {
 [RequireComponent(typeof(CanvasRenderer))]
 public sealed class OrbitGraphic:MaskableGraphic {
    public enum Kind {Glass,Brand,Back,Next,All,Target,Close,Menu,Steps,Shade}
    public Kind kind;
    public int selected=-1;
    VertexHelper mesh;
    Vector2 center;
    static readonly Color Gold=new(1,.81f,.53f);
    void V(Vector2 p,Color c)=>mesh.AddVert(center+p,c,Vector2.zero);
    void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color col,Color end){
        int n=mesh.currentVertCount;
        V(a,col);V(b,col);V(c,end);V(d,end);
        mesh.AddTriangle(n,n+1,n+2);mesh.AddTriangle(n,n+2,n+3);
    }
    void Line(Vector2 a,Vector2 b,float width,Color c){
        var normal=Vector2.Perpendicular(b-a).normalized*width*.5f;
        Quad(a-normal,a+normal,b+normal,b-normal,c,c);
    }
    void Disc(Vector2 p,float radius,Color c){
        int start=mesh.currentVertCount;V(p,c);
        for(int i=0;i<=24;i++){
            float a=i*Mathf.PI/12;V(p+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*radius,c);
            if(i>0)mesh.AddTriangle(start,start+i,start+i+1);
        }
    }
    void Arc(float x,float y,float tilt,float from,float to,float width,Color c){
        Vector2 last=default;
        for(int i=0;i<=64;i++){
            float a=Mathf.Lerp(from,to,i/64f)*Mathf.Deg2Rad;
            Vector2 p=Quaternion.Euler(0,0,tilt)*new Vector3(x*Mathf.Cos(a),y*Mathf.Sin(a),0);
            if(i>0)Line(last,p,width,c);
            last=p;
        }
    }
    void Glass(float x,float y){
        float r=Mathf.Min(26,x,y);
        int n=mesh.currentVertCount;V(Vector2.zero,color);
        Color edge=new Color(1,1,1,.19f);
        for(int i=0;i<=68;i++){
            int quadrant=i%68/17;
            float a=(quadrant+i%17/16f)*Mathf.PI*.5f;
            var v=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
            var corner=new Vector2((quadrant==0||quadrant==3?1:-1)*(x-r),(quadrant<2?1:-1)*(y-r));
            V(corner+v*(r-.8f),color);V(corner+v*(r-.8f),edge);V(corner+v*r,edge);
            if(i==0)continue;
            int k=n+(i-1)*3;
            mesh.AddTriangle(n,k+1,k+4);mesh.AddTriangle(k+2,k+3,k+5);mesh.AddTriangle(k+3,k+6,k+5);
        }
    }
    protected override void OnPopulateMesh(VertexHelper vh){
        mesh=vh;mesh.Clear();
        var rect=rectTransform.rect;center=rect.center;var half=rect.size*.5f;
        switch(kind){
            case Kind.Shade:
                Quad(new(-half.x,half.y),half,new(half.x,-half.y),-half,color,Color.clear);break;
            case Kind.Glass:Glass(half.x,half.y);break;
            case Kind.Brand:
                Arc(11,11,0,-16,173,1.55f,color);Arc(11,11,0,198,331,1.55f,color);
                Arc(18,4.8f,27,114,391,1.45f,color);
                Disc(new Vector2(9,10),2.35f,color);break;
            case Kind.All:
                Disc(Vector2.zero,2.7f,color);Arc(7,7,0,0,360,1.15f,color);
                Arc(12,12,0,42,376,1.15f,color);Disc(new(10.4f,6),2.2f,color);
                Disc(new(-5,-5),1.7f,color);break;
            case Kind.Menu:for(int i=-1;i<=1;i++)Disc(new Vector2(i*7,0),1.75f,color);break;
            case Kind.Target:
                Arc(8.8f,8.8f,0,0,360,1.45f,color);
                Disc(Vector2.zero,2.35f,color);
                foreach(Vector2 v in new[]{Vector2.up,Vector2.down,Vector2.right,Vector2.left})Line(v*6,v*12.6f,1.6f,color);
                break;
            case Kind.Close:Line(new(-6,-6),new(6,6),1.8f,color);Line(new(6,-6),new(-6,6),1.8f,color);break;
            case Kind.Back:case Kind.Next:
                int s=kind==Kind.Back?-1:1;
                Line(new(-3*s,-6),new(3.4f*s,.55f),1.9f,color);
                Line(new(-3*s,6),new(3.4f*s,-.55f),1.9f,color);break;
            case Kind.Steps:
                for(int i=0;i<12;i++)Disc(new Vector2((i-5.5f)*7,0),selected==i?2.2f:1.15f,selected==i?Gold:color);
                break;
        }
    }
 }
}
