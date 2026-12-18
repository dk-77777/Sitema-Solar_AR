using NUnit.Framework;
using UnityEngine;
namespace Cosmic.Tests {
 public class PlacementV5Tests {
    [TestCase(15)][TestCase(30)][TestCase(60)][TestCase(120)]
    public void RejectContinuousPan(int fps){
        var w=new PoseWindow();
        for(int i=0;i<fps*2;i++)Assert.IsFalse(w.Push(Vector3.right*(.30f*i/fps),i/(float)fps));
    }
    [TestCase(30)][TestCase(60)]
    public void SteadyWithinSmallNoise(int fps){
        var w=new PoseWindow();bool valid=false;
        for(int i=0;i<fps;i++)valid=w.Push(Vector3.up*(.001f*Mathf.Cos(i)),i/(float)fps);
        Assert.IsTrue(valid);
        Assert.IsFalse(w.Push(Vector3.zero,1.6f),"A missing sequence requires fresh evidence");
    }
    [Test] public void RejectInvalidSamplesAndRepeatedTimestamps(){
        var w=new PoseWindow();
        for(int i=0;i<25;i++)Assert.IsFalse(w.Push(Vector3.zero,1));
        Assert.IsFalse(w.Push(new Vector3(float.NaN,0,0),1.1f));
        Assert.IsFalse(w.Push(Vector3.zero,1.12f));
        Assert.IsFalse(w.Push(Vector3.positiveInfinity,1.2f));
    }
    [Test] public void RejectSlowDriftWithinWindow(){
        var w=new PoseWindow();
        for(int i=0;i<100;i++)Assert.IsFalse(w.Push(Vector3.right*.08f*i/60,i/60f));
    }
    [Test] public void ClearOnPlaneChange(){
        var w=new PoseWindow();
        for(int i=0;i<20;i++)w.Push(Vector3.zero,i/30f);
        w.Clear();Assert.IsFalse(w.Push(Vector3.zero,.7f));
    }
    [Test] public void StableAfterOutlier(){
        var w=new PoseWindow();
        for(int i=0;i<20;i++)w.Push(Vector3.zero,i/30f);
        Assert.IsFalse(w.Push(Vector3.forward,.67f));
        bool ready=false;
        for(int i=21;i<45;i++)ready=w.Push(Vector3.forward,i/30f);
        Assert.IsTrue(ready);Assert.AreEqual(Vector3.forward,w.Mean);
    }
    [Test] public void SlideAlongBoundaryBothWindings(){
        Vector2[] p={new(-.5f,-.5f),new(.5f,-.5f),new(.5f,.5f),new(-.5f,.5f)};
        for(int i=0;i<2;i++){
            float margin=SurfaceFit.Footprint(.38f);
            Assert.IsTrue(SurfaceFit.Constrain(new Vector2(1,.22f),p,margin,out var q));
            Assert.AreEqual(.22f,q.y,.0001f);Assert.GreaterOrEqual(SurfaceFit.Clearance(q,p),margin);
            Assert.IsFalse(SurfaceFit.Constrain(Vector2.zero,p,.6f,out _));
            System.Array.Reverse(p);
        }
    }
    [Test] public void ScaleIndependentOfInitialBody(){
        Assert.AreEqual(.38f,SurfaceFit.Diameter(4,1,.6f),.00001f);
        Assert.AreEqual(.72f,SurfaceFit.Diameter(0,1,.6f),.00001f);
        Assert.AreEqual(.53f,SurfaceFit.Diameter(7,1,.6f),.00001f);
        Assert.LessOrEqual(SurfaceFit.Footprint(SurfaceFit.Diameter(0,.7f,.11f)),.11001f);
    }
    [Test] public void PinchRejectsIncidentalTwist(){
        var g=new ModelGesture();
        var a=new TouchInput.Contact(1,Vector2.zero);
        g.Sample(a,new TouchInput.Contact(2,new Vector2(150,0)),1,0,1);
        g.Sample(a,new TouchInput.Contact(2,new Vector2(250,17)),1,0,1);
        Assert.Greater(g.Scale,1.6f);Assert.AreEqual(0,g.Yaw);
    }
    [Test] public void TwistingRejectsSmallScaleChange(){
        var g=new ModelGesture();
        var a=new TouchInput.Contact(1,Vector2.zero);
        g.Sample(a,new TouchInput.Contact(2,new Vector2(150,0)),1,0,1);
        g.Sample(a,new TouchInput.Contact(2,new Vector2(0,156)),1,0,1);
        Assert.AreEqual(1,g.Scale);Assert.AreEqual(270,g.Yaw);
    }
 }
}
