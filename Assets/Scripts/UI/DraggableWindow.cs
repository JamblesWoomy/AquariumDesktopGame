using UnityEngine;
using UnityEngine.EventSystems;

public class DragWindow : MonoBehaviour, IDragHandler
{
    [SerializeField] private RectTransform dragRectTransform;
    [SerializeField] private Canvas canvas;
    private int dragLimiter = 108;

    public void OnDrag(PointerEventData eventData)
    {
        dragRectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor / dragLimiter;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            dragRectTransform.SetAsLastSibling();
        }
    }
}