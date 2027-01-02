using System;
using UnityEngine;
using UnityEngine.UI;

public class RecipesUIManager : MonoBehaviour
{
    public Transform ContentParent;
    public GameObject RecipeSlotPrefab;
    public Recipe[] AllRecipes;



    private CraftingMenuManager craftingMenuManager;

    private void Awake()
    {
        craftingMenuManager = CraftingMenuManager.Instance;
        craftingMenuManager.OnShowCraftingMenu += ShowRecipes;
        CraftingSlotsManager.OnDiscoveredRecipe += ActivateRecipe;
    }


    private void OnDestroy()
    {
        if (craftingMenuManager != null)
        {
            craftingMenuManager.OnShowCraftingMenu -= ShowRecipes;
        }
        CraftingSlotsManager.OnDiscoveredRecipe -= ActivateRecipe;
    }
    private void ActivateRecipe(Item discoveredItem)
    {
        Recipe recipe = Array.Find(AllRecipes, r => r.CraftedProduct == discoveredItem);
        if (recipe != null)
        {
            recipe.Active = true;
            ShowRecipes();
        }
    }

    private void ShowRecipes()
    {
        if (ContentParent == null || RecipeSlotPrefab == null)
        {
            Debug.LogWarning("RecipesUIManager: ContentParent ou RecipeSlotPrefab não atribuído.");
            return;
        }

        ClearRecipeListGameObj();

        foreach (Recipe recipe in AllRecipes)
        {
            if (recipe.Active)
            {
                GameObject recipeSlot = Instantiate(RecipeSlotPrefab, ContentParent);
                recipeSlot.SetActive(true);
                Text recipeItem = recipeSlot.GetComponentInChildren<Text>();
                recipeItem.text = recipe.CraftedProduct.Name;
            }
        }
    }

    private void ClearRecipeListGameObj()
    {
        // Evita duplicar slots ao reabrir o menu
        for (int i = ContentParent.childCount - 1; i >= 0; i--)
        {
            Destroy(ContentParent.GetChild(i).gameObject);
        }
    }
}
