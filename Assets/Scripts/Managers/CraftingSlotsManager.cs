using System;
using System.Collections.Generic;
using UnityEngine;

public class CraftingSlotsManager : MonoBehaviour
{
    public int CraftingSlotsNumber = 3;
    public GameObject[] craftingSlots;

    public static Action<Item> OnDiscoveredRecipe;
    private CraftingMenuManager craftingMenuManager;


    private void OnEnable()
    {
        craftingMenuManager = CraftingMenuManager.Instance;
        craftingMenuManager.OnHideCraftingMenu += ClearSlots;
        CraftingSlotController.OnAnySlotChanged += VerifyIfDiscoveredRecipe;
    }


    private void OnDisable()
    {
        CraftingSlotController.OnAnySlotChanged -= VerifyIfDiscoveredRecipe;
    }

    public void VerifyIfDiscoveredRecipe(CraftingSlotController controller)
    {
        #region Opcional: ignora eventos de slots que não pertencem a este manager
        if (controller != null && craftingSlots != null && craftingSlots.Length > 0)
        {
            bool pertence = false;
            for (int i = 0; i < craftingSlots.Length; i++)
            {
                if (craftingSlots[i] == controller.gameObject)
                {
                    pertence = true;
                    break;
                }
            }
            if (!pertence) return;
        }
        #endregion

        #region 1. Coleta os itens atuais dos slots
        List<Item> slotItems = new List<Item>();
        int count = Mathf.Min(CraftingSlotsNumber, craftingSlots != null ? craftingSlots.Length : 0);

        for (int i = 0; i < count; i++)
        {
            GameObject slot = craftingSlots[i];
            if (slot == null) continue;

            InventoryItemController itemController = slot.GetComponentInChildren<InventoryItemController>(true);
            if (itemController == null) continue;

            Item item = itemController.GetItem();
            if (item != null)
            {
                slotItems.Add(item);
            }
        }
        if (slotItems.Count == 0)
        {
            Debug.Log("Nenhum item nos slots de crafting.");
            return;
        }
        #endregion

        #region 2. Calcula os candidatos (interseção de IsIngredientOf entre os itens nos slots)
        HashSet<Item> candidateProducts = new HashSet<Item>();

        if (slotItems[0].IsIngredientOf != null)
        {
            foreach (Item product in slotItems[0].IsIngredientOf)
            {
                if (product != null)
                    candidateProducts.Add(product);
            }
        }

        for (int i = 1; i < slotItems.Count; i++)
        {
            HashSet<Item> currentSet = new HashSet<Item>();
            if (slotItems[i].IsIngredientOf != null)
            {
                foreach (Item product in slotItems[i].IsIngredientOf)
                {
                    if (product != null)
                        currentSet.Add(product);
                }
            }

            candidateProducts.IntersectWith(currentSet);
        }
        #endregion

        #region 3. Verifica se há exatamente 1 item possível
        if (candidateProducts.Count == 1)
        {
            Item discoveredItem = null;
            foreach (Item product in candidateProducts)
            {
                discoveredItem = product;
                break;
            }

            Debug.Log($"Único item possível de ser fabricado: {discoveredItem.Name}");
            OnDiscoveredRecipe?.Invoke(discoveredItem);
        }
        else if (candidateProducts.Count == 0)
        {
            Debug.Log("Nenhum item comum possível com essa combinação.");
        }
        else
        {
            Debug.Log($"Há {candidateProducts.Count} itens possíveis (ainda não é único).");
        }
        #endregion
    }
    private void ClearSlots()
    {
       foreach (GameObject slot in craftingSlots)
        {
            if (slot == null) continue;

            Transform slotTransform = slot.transform;
            for (int i = slotTransform.childCount - 1; i >= 0; i--)
            {
                Destroy(slotTransform.GetChild(i).gameObject);
            }
        }
    }

}
