using UnityEngine;
using NUnit.Framework;
namespace Cosmic.Tests {
 public class SurfaceTests {
    readonly Vector2[] boundary={new(-1,-1),new(1,-1),new(1,1),new(-1,1)};
    [Test] public void PlaneEdgeDistance(){
        Assert.AreEqual(1,SurfaceFit.Clearance(Vector2.zero,boundary),.001f);
        Assert.Less(SurfaceFit.Clearance(new(1.02f,0),boundary),0);
        System.Array.Reverse(boundary);
        Assert.AreEqual(.02f,SurfaceFit.Clearance(new(0,.98f),boundary),.001f);
    }
    [Test] public void RejectMissingBoundary(){Assert.Less(SurfaceFit.Clearance(Vector2.zero,null),0);}
    [Test] public void FitUsesAvailableWidth(){
        for(int i=0;i<12;i++){
            Assert.LessOrEqual(SurfaceFit.Diameter(i,.4f,2),.30f);
            Assert.LessOrEqual(SurfaceFit.Diameter(i,2,.1f),.2f);
        }
    }
 }
}
