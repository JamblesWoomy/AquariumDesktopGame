using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonHover : MonoBehaviour
{
    public Animator animator;

    private void OnMouseEnter()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            animator.SetBool("Hovering", true);
        }
    }
    private void OnMouseExit()
    {
        animator.SetBool("Hovering", false);
    }
}
