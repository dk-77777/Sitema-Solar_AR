using UnityEngine;
namespace Cosmic {
 // Sample raw positions before smoothing, so a slow pan cannot masquerade as a steady pose.
 public sealed class PoseWindow {
    readonly Vector3[] samples=new Vector3[96];
    readonly float[] stamps=new float[96];
    int head,count;
    public Vector3 Mean {get;private set;}
    public void Clear(){head=count=0;}
    public bool Push(Vector3 point,float now,float seconds=.26f,float spread=.018f){
        if(!float.IsFinite(point.x)||!float.IsFinite(point.y)||!float.IsFinite(point.z)){Clear();return false;}
        if(count>0&&now<=stamps[(head+count-1)%samples.Length])return false;
        if(count>0&&now-stamps[(head+count-1)%samples.Length]>.14f)Clear();
        while(count>0&&(count==samples.Length||now-stamps[head]>seconds+.065f)){
            head=(head+1)%samples.Length;count--;
        }
        int k=(head+count)%samples.Length;
        samples[k]=point;stamps[k]=now;count++;
        var min=point;var max=point;var early=Vector3.zero;var late=Vector3.zero;
        int half=count/2;
        for(int i=0;i<count;i++){
            var p=samples[(head+i)%samples.Length];
            min=Vector3.Min(min,p);max=Vector3.Max(max,p);
            if(i<half)early+=p;else late+=p;
        }
        Mean=(early+late)/count;
        float age=now-stamps[head];
        if(age<seconds||count<5)return false;
        return (max-min).sqrMagnitude<=spread*spread&&max.y-min.y<spread*.7f&&
            (late/(count-half)-early/half).magnitude<=.052f*age*.5f;
    }
 }
}
