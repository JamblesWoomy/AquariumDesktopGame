using UnityEngine;
using System.Collections;

public class ObjectGravity : MonoBehaviour
{
    public float gravityStrength = -9.81f;
    private Vector3 currentVelocity;
    private Collider2D thisBounds; // the bounds of this object
    public Collider2D contactBounds; // the bounds of the object this will be touching
    private bool isGrounded;
    public bool isDragging;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        thisBounds = this.GetComponent<BoxCollider2D>();
        contactBounds = GameObject.FindWithTag("ContactBounds").GetComponent<Collider2D>();
    }

    private void FixedUpdate()
    {
        if (thisBounds.bounds.min.y < contactBounds.bounds.max.y)
        {
            currentVelocity.y = 0.75f;
        }
        else
        {
            if (!isDragging)
            {
                currentVelocity.y += gravityStrength * Time.fixedDeltaTime;
                transform.position += currentVelocity * Time.fixedDeltaTime;
            }
        }
    }
}
