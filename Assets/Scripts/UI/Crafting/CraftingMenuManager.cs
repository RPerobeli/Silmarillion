using System;
using UnityEngine;

public class CraftingMenuManager : MonoBehaviour
{
    public static CraftingMenuManager Instance { get; private set; }
    public GameObject CraftingMenu;
    public Action OnHideCraftingMenu;

    public Action OnShowCraftingMenu;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }

    public void HandleUpdate()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            StartCoroutine(InventoryManager.Instance.HideInventory());
            HideCraftingMenu();
        }

    }

    public void ShowCraftingMenu()
    {
        CraftingMenu.SetActive(true);
        OnShowCraftingMenu?.Invoke();
    }
    private void HideCraftingMenu()
    {
        CraftingMenu.SetActive(false);
        OnHideCraftingMenu?.Invoke();
    }
}
