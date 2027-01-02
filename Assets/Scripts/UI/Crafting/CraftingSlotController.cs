using System;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;

public class CraftingSlotController : MonoBehaviour, IDropHandler
{
    public static event Action<CraftingSlotController> OnAnySlotChanged;

    public void NotifySlotChanged()
    {
        OnAnySlotChanged?.Invoke(this);
    }

    public static void NotifySlotChanged(Transform slotTransform)
    {
        if (slotTransform != null && slotTransform.TryGetComponent(out CraftingSlotController slot))
        {
            slot.NotifySlotChanged();
        }
    }
    public void OnDrop(PointerEventData eventData)
    {
        GameObject dropped = eventData.pointerDrag;
        InventoryDraggingItem draggingItem = dropped.GetComponent<InventoryDraggingItem>();
        if (draggingItem == null) return;

        Transform originSlot = draggingItem.parentAfterDrag;

        // Soltou no mesmo slot: não há o que trocar
        if (originSlot == transform) return;
        // Procura se já existe um item neste slot (ignorando o próprio item arrastado, se houver)
        InventoryDraggingItem existingItem = FindExistingItem(draggingItem);

        if (existingItem != null && originSlot != null)
        {
            // Troca: item que estava aqui vai para o slot de origem
            existingItem.transform.SetParent(originSlot);
            existingItem.transform.localPosition = Vector3.zero;
            existingItem.transform.localScale = Vector3.one;
            existingItem.parentAfterDrag = originSlot;
        }

        // define este slot como destino para o item arrastado
        draggingItem.parentAfterDrag = transform;
        draggingItem.transform.SetParent(transform, false);
        draggingItem.transform.localPosition = Vector3.zero;
        draggingItem.transform.localScale = Vector3.one;

        NotifySlotChanged();
        if (originSlot != null && originSlot != transform)
            NotifySlotChanged(originSlot);
    }
    private InventoryDraggingItem FindExistingItem(InventoryDraggingItem draggingItem)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            InventoryDraggingItem candidate = transform.GetChild(i).GetComponent<InventoryDraggingItem>();
            if (candidate != null && candidate != draggingItem)
                return candidate;
        }

        return null;
    }
}
