using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DraggableItem : MonoBehaviour
{
    public bool hasBounds;
    public bool draggingItem; //Is this item dragging another?
    private bool canMove; //
    Vector2 difference = Vector2.zero;
    public GameObject originalParent; // the parent before it was set
    public GameObject dragParent; // What this object will parent
    public Collider2D colliderBounds; // What this object will parent
    private Vector2 pos;
    public ObjectGravity gravityScript;

    private void OnMouseEnter()
    {
        Debug.Log("Object detected.");
    }
    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            canMove = true;
            SetChild();
            difference = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - (Vector2)transform.position;
            gravityScript = this.GetComponent<ObjectGravity>();
            if (gravityScript != null )
            {
                gravityScript.isDragging = true;
            }

            Debug.Log("SHNANSH");
        }
    }

    private void OnMouseDrag()
    {
        if (canMove)
        {
            pos = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - difference;
            if (hasBounds)
            {
                pos.x = Mathf.Clamp(pos.x, colliderBounds.bounds.min.x, colliderBounds.bounds.max.x);
                pos.y = Mathf.Clamp(pos.y, colliderBounds.bounds.min.y, colliderBounds.bounds.max.y);
            }
            transform.position = pos;
        }
    }

    private void OnMouseUp()
    {
        canMove = false;
        SetChild();
        if (gravityScript != null)
        {

            gravityScript.isDragging = false;
        }
        if (originalParent != null)
        {
            this.transform.SetParent(originalParent.transform);
        }
        if (dragParent != null)
        {
            if (dragParent.transform.parent != null)
            {
                dragParent.transform.SetParent(null);
            }
        }
    }
    private void SetChild()
    {
        if (dragParent != null)
        {
            if (dragParent.transform.parent != null)
            {
                dragParent.transform.SetParent(null);
            }
            else
            {
                dragParent.transform.SetParent(this.transform);
            }
        }
    }
}