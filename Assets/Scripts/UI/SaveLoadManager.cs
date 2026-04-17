using UnityEngine;
using UnityEngine.EventSystems;
using JM.NPC.Fish;
using JM.NPC.Decoration;

public class SaveLoadManager : MonoBehaviour
{
    public FishHandler fishHandlerObject;
    public DecorationHandler decoHandlerObject;
    public bool function; // true for saving, false for loading
    public string fishPath = "fish.json";
    public string decoPath = "deco.json";
    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (!function)
            {
                fishHandlerObject.LoadFish(fishPath);
                decoHandlerObject.LoadDeco(decoPath);
            }
            else
            {
                fishHandlerObject.SaveFish(fishPath);
                decoHandlerObject.SaveDeco(decoPath);
            }
        }
    }
}