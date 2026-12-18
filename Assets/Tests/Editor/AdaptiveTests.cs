using NUnit.Framework;
namespace Cosmic.Tests {
 public class AdaptiveTests {
    [TestCase(1,42,1,0,true,1)]
    [TestCase(1,42,2,0,true,0)]
    [TestCase(1,16,0,4,true,2)]
    [TestCase(1,16,0,4,false,1)]
    [TestCase(0,16,0,4,false,1)]
    [TestCase(2,30,0,0,true,2)]
    public void ProfileRequiresSustainedLoad(int initial,float ms,int slow,int fast,bool high,int expected){
        Assert.AreEqual(expected,QualityController.Recommend(initial,ms,slow,fast,high));
    }
 }
}
