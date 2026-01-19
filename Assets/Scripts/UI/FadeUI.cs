using UnityEngine;
using UnityEngine.UI;

public class FadeUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup myUIGroup;

    public void OnMouseEnter()
    {
        myUIGroup.alpha = 1;
        Debug.Log("Jiggy");
    }

    public void OnMouseExit() 
    {
        myUIGroup.alpha = 0; 
        Debug.Log("Jiggy");
    }
}
