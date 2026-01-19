using UnityEngine;
using UnityEngine.EventSystems;

public class WindowOpen : MonoBehaviour
{
    [SerializeField] GameObject objectToShow;
    [SerializeField] Transform pivotTransform;
    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            if (objectToShow.active)
            {
                for (int i = 0; i < objectToShow.transform.childCount; i++)
                {
                    objectToShow.transform.GetChild(i).gameObject.SetActive(false);
                }
                objectToShow.SetActive(false);
            }
            else
            {
                objectToShow.transform.position = pivotTransform.position;
                objectToShow.transform.GetChild(0).gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(2.8f, 0f); // resets the window's position if dragged
                for (int i = 0; i < objectToShow.transform.childCount; i++)
                {
                    objectToShow.transform.GetChild(i).gameObject.SetActive(true);
                }
                objectToShow.SetActive(true);
            }
        }
    }
}
