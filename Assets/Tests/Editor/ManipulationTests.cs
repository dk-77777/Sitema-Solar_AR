using NUnit.Framework;
using UnityEngine;
namespace Cosmic.Tests {
 public class ManipulationTests {
    TouchInput.Contact Point(int id,float x,float y)=>new TouchInput.Contact(id,new Vector2(x,y));
    [Test] public void PinchSurvivesReorderedContacts(){
        var g=new ModelGesture();
        g.Sample(Point(1,0,0),Point(2,160,0),1,75,2);
        Assert.IsTrue(g.Sample(Point(2,320,0),Point(1,0,0),1,75,2));
        Assert.That(g.Scale,Is.EqualTo(2).Within(.001f));
        Assert.That(g.Yaw,Is.EqualTo(75).Within(.001f));
    }
    [Test] public void RotationWithoutZoom(){
        var g=new ModelGesture();
        g.Sample(Point(1,0,0),Point(2,180,0),1.5f,10,1);
        g.Sample(Point(1,0,0),Point(2,0,180),1.5f,10,1);
        Assert.That(g.Scale,Is.EqualTo(1.5f).Within(.001f));
        Assert.That(g.Yaw,Is.EqualTo(280).Within(.01f));
    }
    [Test] public void NewFingerStartsANewPair(){
        var g=new ModelGesture();
        g.Sample(Point(1,0,0),Point(2,180,0),1,10,1);
        Assert.IsFalse(g.Sample(Point(1,0,0),Point(3,0,340),1,10,1));
        Assert.That(g.Yaw,Is.EqualTo(10));
    }
    [Test] public void RejectsSmallTwistAndPinchNoise(){
        var g=new ModelGesture();
        g.Sample(Point(1,0,0),Point(2,180,0),1,10,2);
        Assert.IsFalse(g.Sample(Point(1,0,0),Point(2,182,4),1,10,2));
    }
    [Test] public void NoJumpAtAngleSeam(){
        var g=new ModelGesture();
        g.Sample(Point(1,0,0),Point(2,-180,10),1,10,2);
        g.Sample(Point(1,0,0),Point(2,-180,-10),1,10,2);
        Assert.That(g.Yaw,Is.InRange(3f,4f));
    }
    [Test] public void ScaleReversesImmediatelyAtLimit(){
        var g=new ModelGesture();
        g.Sample(Point(1,0,0),Point(2,100,0),5,0,1);
        g.Sample(Point(1,0,0),Point(2,260,0),5,0,1);
        Assert.AreEqual(6,g.Scale);
        g.Sample(Point(1,0,0),Point(2,130,0),6,0,1);
        Assert.AreEqual(3,g.Scale);
        Assert.AreEqual(.25f,ModelGesture.Clamp(0));
    }
    [Test] public void RejectsHorizontalAndUnreachableDrag(){
        Assert.IsFalse(ModelGesture.Intersect(new Ray(Vector3.up,Vector3.forward),0,out _));
        Assert.IsFalse(ModelGesture.Intersect(new Ray(Vector3.up*8,Vector3.down),0,out _));
        Assert.IsTrue(ModelGesture.Intersect(new Ray(Vector3.up,new Vector3(1,-1,0)),0,out var p));
        Assert.That(p.x,Is.EqualTo(1).Within(.001));
    }
    [Test] public void RejectsAnchorNoiseAndFollowsCorrections(){
        var p=Vector3.zero;
        Assert.AreEqual(p,ModelGesture.FilterPosition(p,Vector3.right*.001f,.03f));
        var step=ModelGesture.FilterPosition(p,Vector3.right*.009f,.03f);
        Assert.That(step.x,Is.InRange(.0001f,.0089f));
        Assert.AreEqual(p,ModelGesture.FilterPosition(p,Vector3.forward,.03f),"Outlier waits for stable relocalization");
    }
 }
}
