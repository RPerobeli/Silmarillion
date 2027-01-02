using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryDraggingItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [HideInInspector]
    public Transform parentAfterDrag;

    private Canvas _rootCanvas;

    private void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();

        CacheRootCanvas();
    }
    private void CacheRootCanvas()
    {
        var canvas = GetComponentInParent<Canvas>();
        _rootCanvas = canvas != null ? canvas.rootCanvas : null;
    }

    public Image image;
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_rootCanvas == null)
            CacheRootCanvas();
        Debug.Log("Begin dragging item: " + gameObject.name);
        parentAfterDrag = transform.parent;
        if (_rootCanvas != null)
        {
            transform.SetParent(_rootCanvas.transform, true);
            transform.SetAsLastSibling();
        }
        image.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        //Debug.Log("Dragging item: " + gameObject.name);
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        Transform previousParent = transform.parent;

        Debug.Log("End dragging item: " + gameObject.name);
        transform.SetParent(parentAfterDrag);
        transform.localPosition = Vector3.zero;
        image.raycastTarget = true;

        if (previousParent != parentAfterDrag)
        {
            CraftingSlotController.NotifySlotChanged(previousParent);
            CraftingSlotController.NotifySlotChanged(parentAfterDrag);
        }

        //// Visualizar onde soltou o item
        //var ped = new PointerEventData(EventSystem.current) { position = eventData.position };
        //var hits = new System.Collections.Generic.List<RaycastResult>();
        //EventSystem.current.RaycastAll(ped, hits);
        //Debug.Log($"[EndDrag] hits: {string.Join(" > ", hits.ConvertAll(h => h.gameObject.name))}");
    }
}
