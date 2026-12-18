using NUnit.Framework;
namespace Cosmic.Tests {
public class CosmicTests {
 [Test] public void EightDistinctPlanets(){Assert.AreEqual(8,PlanetData.All.Length);var names=new System.Collections.Generic.HashSet<string>();foreach(var p in PlanetData.All){Assert.IsTrue(names.Add(p.name));Assert.Greater(p.period,0);Assert.Greater(p.diameter,0);}}
 [Test] public void PausePreservesTime(){var c=new SimulationClock();c.Tick(1);var initial=c.Days;c.Paused=true;c.Tick(10);Assert.AreEqual(initial,c.Days);}
 [Test] public void SpeedAndResume(){var c=new SimulationClock{Speed=10};c.Tick(1);Assert.AreEqual(20,c.Days);c.Paused=true;c.Tick(1);c.Paused=false;c.Tick(1);Assert.AreEqual(40,c.Days);}
 [Test] public void OrbitWraps(){Assert.AreEqual(0,SimulationClock.Angle((double)365.256f*3,365.256f),.001f);}
 [Test] public void NegativeDeltaIgnored(){var c=new SimulationClock();c.Tick(-1);Assert.AreEqual(0,c.Days);}
}
}