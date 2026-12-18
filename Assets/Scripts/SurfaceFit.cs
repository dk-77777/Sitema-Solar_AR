using UnityEngine;
namespace Cosmic {
 public static class SurfaceFit {
    // Signed distance from the pivot to the nearest edge in plane-local XZ.
    public static float Clearance(Vector2 point,Vector2[] polygon){
        if(polygon==null||polygon.Length<3)return -1;
        bool inside=false;
        float distance=float.PositiveInfinity;
        for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++){
            Vector2 a=polygon[j],b=polygon[i],ab=b-a;
            float length=ab.sqrMagnitude;
            if(length<1e-10f)continue;
            Vector2 offset=point-a;
            float t=Mathf.Clamp01(Vector2.Dot(offset,ab)/length);
            distance=Mathf.Min(distance,(offset-t*ab).sqrMagnitude);
            if((a.y>point.y)!=(b.y>point.y)&&point.x<a.x+ab.x*offset.y/ab.y)inside=!inside;
        }
        return (inside?1:-1)*Mathf.Sqrt(distance);
    }
    public static float Footprint(float diameter)=>diameter*.5f+.006f;
    // AR plane boundaries are convex. Project onto the interior half-planes, independent of winding.
    public static bool Constrain(Vector2 desired,Vector2[] polygon,float radius,out Vector2 result){
        result=desired;
        if(polygon==null||polygon.Length<3)return false;
        if(Clearance(desired,polygon)>=radius)return true;
        float winding=0;
        for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++)
            winding+=polygon[j].x*polygon[i].y-polygon[i].x*polygon[j].y;
        for(int pass=0;pass<8;pass++){
            bool moved=false;
            for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++){
                Vector2 edge=polygon[i]-polygon[j];
                if(edge.sqrMagnitude<1e-10f)continue;
                Vector2 normal=Vector2.Perpendicular(edge).normalized*Mathf.Sign(winding);
                float shortfall=radius+.0005f-Vector2.Dot(result-polygon[j],normal);
                if(shortfall>0){result+=normal*shortfall;moved=true;}
            }
            if(!moved)break;
        }
        return Clearance(result,polygon)>=radius-.0001f;
    }
    public static float Available(float room)=>Mathf.Max(0,2*(room-.006f));
    public static float Diameter(int id,float viewWidth,float room){
        float target=id==0?.72f:id==7||id==11?.53f:.38f;
        return Mathf.Min(target,viewWidth*.74f,Mathf.Min(room*1.88f,Available(room)));
    }
 }
}
