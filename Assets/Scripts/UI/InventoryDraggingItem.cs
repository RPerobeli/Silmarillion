using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryDraggingItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [HideInInspector]
    public Transform parentAfterDrag;

    public Image image;
    public void OnBeginDrag(PointerEventData eventData)
    {
        Debug.Log("Begin dragging item: " + gameObject.name);
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
        transform.SetAsLastSibling();
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("Dragging item: " + gameObject.name);
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Debug.Log("End dragging item: " + gameObject.name);
        transform.SetParent(parentAfterDrag);
        transform.localPosition = Vector3.zero;
        image.raycastTarget = true;
    }
}
