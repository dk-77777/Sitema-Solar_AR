using UnityEngine;
namespace Cosmic {
 public sealed class ModelGesture {
    public const float MinScale=.25f, MaxScale=6;
    public float Scale{get;private set;}
    public float Yaw{get;private set;}
    int first,second;
    bool paired,zooming,turning;
    float span,bearing;
    public void Limit(float applied){Scale=applied;}
    public void End(){paired=false;zooming=false;turning=false;}
    public static float Clamp(float s)=>Mathf.Clamp(s,MinScale,MaxScale);
    public bool Sample(TouchInput.Contact a,TouchInput.Contact b,float scale,float yaw,float density){
        if(a.id>b.id)(a,b)=(b,a);
        Vector2 line=b.position-a.position;
        float distance=line.magnitude;
        if(distance<24*density){End();return false;}
        float angle=Mathf.Atan2(line.y,line.x)*Mathf.Rad2Deg;
        if(!paired||first!=a.id||second!=b.id){
            End();paired=true;first=a.id;second=b.id;
            span=distance;bearing=angle;Scale=scale;Yaw=yaw;return false;
        }
        float delta=Mathf.DeltaAngle(bearing,angle);
        float movement=Mathf.Abs(distance-span);
        float twist=Mathf.Abs(delta);
        float threshold=Mathf.Max(3*density,.025f*span);
        bool scaleChange=zooming?movement>.55f*density:movement>(turning||twist>6?threshold*2:threshold);
        bool rotationChange=turning?twist>.48f:twist>(zooming||movement>threshold*2?6:3);
        if(scaleChange){zooming=true;Scale=Clamp(Scale*distance/span);span=distance;}
        if(rotationChange){turning=true;Yaw=Mathf.Repeat(Yaw-delta,360);bearing=angle;}
        return scaleChange||rotationChange;
    }
    public static Vector3 FilterPosition(Vector3 current,Vector3 measured,float dt){
        float d=Vector3.Distance(current,measured);
        if(d<.0015f)return current;
        if(d>.09f)return current;
        float rate=Mathf.Lerp(7,40,Mathf.InverseLerp(.002f,.04f,d));
        return Vector3.Lerp(current,measured,1-Mathf.Exp(-rate*dt));
    }
    public static bool Intersect(Ray ray,float height,out Vector3 point){
        point=default;
        if(ray.direction.y>-.065f)return false;
        float t=(height-ray.origin.y)/ray.direction.y;
        if(t<.05f||t>6)return false;
        point=ray.GetPoint(t);return true;
    }
 }
}
