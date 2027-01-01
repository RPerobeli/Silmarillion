using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlotController : MonoBehaviour, IDropHandler
{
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

        if (existingItem != null)
        {
            ItemStack existingStack = existingItem.GetComponent<ItemStack>();
            ItemStack draggedStack = draggingItem.GetComponent<ItemStack>();

            // Mesmo item: agrupa somando as quantidades e remove o arrastado
            if (existingStack != null && draggedStack != null && existingStack.ItemId == draggedStack.ItemId)
            {
                existingStack.Add(draggedStack.Quantity);
                Destroy(draggingItem.gameObject);
                return;
            }

            // Itens diferentes: faz a troca se houver slot de origem
            if (originSlot != null)
            {
                existingItem.transform.SetParent(originSlot, false);
                existingItem.transform.localPosition = Vector3.zero;
                existingItem.transform.localScale = Vector3.one;
                existingItem.parentAfterDrag = originSlot;
            }
        }

        // define este slot como destino para o item arrastado
        draggingItem.parentAfterDrag = transform;
        draggingItem.transform.SetParent(transform, false);
        draggingItem.transform.localPosition = Vector3.zero;
        draggingItem.transform.localScale = Vector3.one;
    }
    private InventoryDraggingItem FindExistingItem(InventoryDraggingItem draggingItem)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform candidateObj = transform.GetChild(i);
            InventoryDraggingItem candidate = candidateObj.GetComponent<InventoryDraggingItem>();


            if (candidate != null && candidate != draggingItem)
                return candidate;
        }

        return null;
    }
}
