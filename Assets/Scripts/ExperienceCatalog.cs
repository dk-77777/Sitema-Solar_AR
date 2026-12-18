using System;
using UnityEngine;
namespace Cosmic {
 [Serializable] public struct ExperienceDefinition {
    public string title;
    public GameObject prefab;
    public ExperienceDefinition(string name, GameObject model){title=name;prefab=model;}
 }
 public class ExperienceCatalog : ScriptableObject {
    public ExperienceDefinition[] items;
    public GameObject planet, orbit, hud, effects;
    public Mesh near, far, rock;
    public const int Solar=0, Sun=1, Earth=4, Saturn=7, Moon=10, Hole=11, Count=12;
    public static float Width(int index)=>index==Solar?1.21f:index==Hole?.616f:index==Saturn?.46f:.34f;
    public static ExperienceCatalog Current => Resources.Load<ExperienceCatalog>("Catalog");
 }
}
