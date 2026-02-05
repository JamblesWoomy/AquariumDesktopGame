using UnityEngine;
using UnityEngine.EventSystems;
using JM.NPC.Fish;

public class ColliderToggle : MonoBehaviour
{
    public FishHandler fishHandlerObject;

    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("FEEEEEEE");
            fishHandlerObject.ToggleFishColliders();
        }
    }
}