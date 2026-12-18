using UnityEngine;
namespace Cosmic {
 public partial class ARPlacementController {
    Vector2 previousTouch,firstMid,firstProjection;
    Vector3 grabOffset;
    float pairScale,grabY;
    Vector3 pairOrigin;
    float pairDepth;
    bool rotating,canHold,acceptedPair;
    Transform highlighted;
    Vector3 savedSize;
    void ClearGesture(){
        if(highlighted)highlighted.localScale=savedSize;
        highlighted=null;rotating=canHold=acceptedPair=false;HoldProgress=0;
    }
    void SaveOffset(){if(anchor)anchorOffset=anchor.transform.InverseTransformPoint(root.position);}
    bool Near(Vector2 screen,Vector3 center,float radius,float pad){
        var c=Camera.WorldToScreenPoint(center);
        if(c.z<=.01f)return false;
        float pixels=radius*Screen.width/Mathf.Max(.001f,ViewWidth(center));
        return Vector2.Distance(screen,c)<=pixels+pad*density;
    }
    bool OnGlobe(Vector2 screen){
        if(!World.Body)return false;
        return Near(screen,Pivot,World.Body.lossyScale.x*.5f,6);
    }
    Vector3 Grip(){
        var toward=Vector3.ProjectOnPlane(Camera.transform.position-root.position,Vector3.up);
        if(toward.sqrMagnitude<.0001f)toward=Vector3.ProjectOnPlane(-Camera.transform.up,Vector3.up);
        float tilt=Mathf.Abs(Camera.transform.forward.y);
        float reach=Mathf.Lerp(.35f,.57f,Mathf.InverseLerp(.3f,.8f,tilt));
        return root.position+toward.normalized*ExperienceCatalog.Width(activeItem)*requestedScale*reach;
    }
    bool OnBase(Vector2 screen){
        float radius=ExperienceCatalog.Width(activeItem)*requestedScale*.5f;
        if(Near(screen,root.position,radius*.48f,26))return true;
        if(World.Body){
            return ModelGesture.Intersect(Camera.ScreenPointToRay(screen),root.position.y,out var hit)&&
                Vector3.Distance(hit,root.position)<=radius*1.32f;
        }
        return Near(screen,Pivot,radius,24);
    }
    void Pair(TouchInput.Contact a,TouchInput.Contact b){
        bool initial=!multiple;
        if(initial){
            EndDrag();ClearGesture();multiple=true;pressed=false;latched=false;
        }
        if(!CanEdit||a.ended||b.ended){gesture.End();return;}
        var mid=(a.position+b.position)*.5f;
        if(initial){
            firstProjection=Camera.WorldToScreenPoint(Pivot);firstMid=mid;pairScale=requestedScale;
            pairOrigin=root.position;pairDepth=Camera.WorldToScreenPoint(Pivot).z;
            acceptedPair=Near(mid,Pivot,ExperienceCatalog.Width(activeItem)*pairScale*.60f,44)||OnGlobe(a.position)||OnGlobe(b.position);
        }
        if(!acceptedPair)return;
        World.Touch();
        if(!gesture.Sample(a,b,requestedScale,requestedYaw,density))return;
        float next=BoundScale(gesture.Scale);
        gesture.Limit(next);
        if(Mathf.Abs(next-requestedScale)>.00001f){
            // Project the original contact back onto the new height. Avoid unstable grazing rays.
            var wanted=mid+(firstProjection-firstMid)*(next/pairScale);
            float height=World.Height*next;
            var ray=Camera.ScreenPointToRay(wanted);
            if(ray.direction.y<-.21f&&ModelGesture.Intersect(ray,root.position.y+height,out var hit)){
                Vector3 proposed=hit-Vector3.up*height;
                var previous=root.position;
                var limited=LimitPosition(proposed,next);
                root.position=Vector3.MoveTowards(previous,limited,Mathf.Max(.008f,1.6f*Time.unscaledDeltaTime));
                SaveOffset();
            }else if(pairDepth>.04f){
                var desired=Camera.ScreenToWorldPoint(new Vector3(wanted.x,wanted.y,pairDepth));
                var right=Vector3.ProjectOnPlane(Camera.transform.right,Vector3.up).normalized;
                var shift=Vector3.Dot(desired-pairOrigin,right);
                root.position=LimitPosition(pairOrigin+right*shift,next);
                SaveOffset();
            }
        }
        requestedScale=scales[activeItem]=next;requestedYaw=gesture.Yaw;
        State=PlacementState.Manipulating;
    }
    void BeginContact(TouchInput.Contact t){
        holdTime=Time.unscaledTime;primary=t.id;touchStart=previousTouch=t.position;pressed=true;
        if(Placing){CapturePlacement();return;}
        if(!CanEdit)return;
        bool grip=Near(t.position,Grip(),0,21)&&!World.Exploring;
        rotating=OnGlobe(t.position)&&!grip;
        canHold=!rotating&&(grip||OnBase(t.position));
        if(!rotating&&!canHold){pressed=false;return;}
        World.Touch();dragStart=root.position;
        grabY=dragStart.y;
        hasGrab=ModelGesture.Intersect(Camera.ScreenPointToRay(t.position),grabY,out var hit);
        if(hasGrab)grabOffset=dragStart-hit;
        if(World.Exploring){
            highlighted=Pick(t.position);
            if(highlighted){savedSize=highlighted.localScale;highlighted.localScale*=1.23f;}
        }
    }
    void ProcessTouches(TouchInput.Contact[] input,int count){
        if(count==0){
            EndDrag();blocked=multiple=pressed=hasGrab=false;gesture.End();ClearGesture();return;
        }
        if(count>2){AbortInput();return;}
        for(int i=0;i<count;i++){
            var finger=input[i];
            if(finger.canceled||finger.began&&AtUI(finger.position)){AbortInput();return;}
        }
        if(blocked)return;
        if(count==2){Pair(input[0],input[1]);return;}
        if(multiple){gesture.End();return;}
        var t=input[0];
        if(t.began)BeginContact(t);
        if(!pressed||primary!=t.id)return;
        float distance=(t.position-touchStart).magnitude;
        if(t.ended){
            if(dragging&&!rotating&&hasGrab&&ModelGesture.Intersect(Camera.ScreenPointToRay(t.position),grabY,out var endPoint))root.position=LimitPosition(endPoint+grabOffset,requestedScale);
            pressed=false;
            bool tap=!dragging&&distance<9*density;
            var chosen=highlighted;
            EndDrag();ClearGesture();
            if(!tap){latched=false;return;}
            if(Placing){if(Ready)Confirm();}
            else if(World.Exploring&&chosen){
                int id=chosen==World.Sun?1:chosen==World.Solar.Find("Lua")?10:World.Bodies.IndexOf(chosen)+2;
                GetComponent<HUDController>().Show(id);
            }
            return;
        }
        if(!CanEdit)return;
        World.Touch();
        if(canHold&&!dragging&&distance<8*density){
            HoldProgress=Mathf.Clamp01((Time.unscaledTime-holdTime)/.58f);
            if(HoldProgress>=1){Reposition();Haptic();}
            return;
        }
        if(distance<7*density&&!dragging)return;
        if(highlighted){highlighted.localScale=savedSize;highlighted=null;}
        HoldProgress=0;dragging=true;State=PlacementState.Manipulating;
        if(rotating){
            Vector2 delta=t.position-previousTouch;
            float degrees=Mathf.Clamp(ViewWidth(Pivot)/(World.Body.lossyScale.x*Screen.width)*120,.065f,.78f);
            World.Spin(Camera.transform,delta*degrees);
        }else if(hasGrab&&ModelGesture.Intersect(Camera.ScreenPointToRay(t.position),grabY,out var hit)){
            var dest=LimitPosition(hit+grabOffset,requestedScale);
            root.position=Vector3.Lerp(root.position,dest,1-Mathf.Exp(-47*Time.unscaledDeltaTime));
        }
        previousTouch=t.position;
    }
    Transform Pick(Vector2 position){
        if(Physics.Raycast(Camera.ScreenPointToRay(position),out var hit)){
            if(hit.transform==World.Sun||hit.transform==World.Solar.Find("Lua")||World.Bodies.Contains(hit.transform))return hit.transform;
        }
        float tolerance=22*density;Transform best=null;
        foreach(var body in World.Bodies){
            Vector3 p=Camera.WorldToScreenPoint(body.position);
            float d=Vector2.Distance(position,p);
            if(p.z>0&&d<tolerance){best=body;tolerance=d;}
        }
        return best;
    }
 }
}
