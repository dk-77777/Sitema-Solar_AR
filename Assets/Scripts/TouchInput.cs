using UnityEngine;
using UnityEngine.InputSystem;
using Touch=UnityEngine.InputSystem.EnhancedTouch.Touch;
using Phase=UnityEngine.InputSystem.TouchPhase;
namespace Cosmic {
 public static class TouchInput {
    public struct Contact {
        public int id;
        public Vector2 position;
        public bool began,ended,canceled;
        public Contact(int id,Vector2 position,bool began=false,bool ended=false,bool canceled=false){
            this.id=id;this.position=position;this.began=began;this.ended=ended;this.canceled=canceled;
        }
    }
    // Only events from the current frame. Ended touchscreen slots can retain their last state.
    public static int Read(Contact[] output){
        var active=Touch.activeTouches;
        int n=0;
        foreach(var t in active){
            if(n==output.Length)break;
            output[n++]=new Contact(t.touchId,t.screenPosition,t.phase==Phase.Began,t.phase==Phase.Ended,t.phase==Phase.Canceled);
        }
        #if UNITY_EDITOR
        if(n==0&&Mouse.current!=null){
            var left=Mouse.current.leftButton;
            if(left.isPressed||left.wasReleasedThisFrame)
                output[n++]=new Contact(-1,Mouse.current.position.ReadValue(),left.wasPressedThisFrame,left.wasReleasedThisFrame);
        }
        #endif
        return n;
    }
 }
}
