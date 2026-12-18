using UnityEngine;
namespace Cosmic {
 
 [RequireComponent(typeof(ARPlacementController))]
 public sealed class ObjectSpawner : MonoBehaviour {
    public ExperienceCatalog catalog;
    public int Selected {get; private set;}=ExperienceCatalog.Earth;
    public void SetObjectToSpawn(int objectIndex){
        if((uint)objectIndex >= catalog.items.Length) return;
        Selected=objectIndex;
        var world=GetComponent<ARPlacementController>().World;
        if(world)world.ShowItem(Selected);
    }
 }
}
