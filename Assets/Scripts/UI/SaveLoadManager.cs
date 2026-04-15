using UnityEngine;
using UnityEngine.EventSystems;
using JM.NPC.Fish;

public class SaveLoadManager : MonoBehaviour
{
    public FishHandler fishHandlerObject;
    public bool function; // true for saving, false for loading
    public string path = "fish.json";
    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (!function)
            {
                fishHandlerObject.LoadFish(path);
            }
            else
            {
                fishHandlerObject.SaveFish(path);
            }
        }
    }
}