using Assets.Scripts.Model;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }
    public GameObject InventoryBox;
    public GameObject CraftingMenu;
    private Animator Animator;

    public event Action OnShowInventory;
    public event Action OnHideInventory;

    public Transform ItemContent;
    public GameObject InventoryItemPrefab;
    [SerializeField] private GameObject InventorySlot;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    private void Start()
    {
        Animator = InventoryBox.GetComponent<Animator>();
    }

    public void HandleUpdate()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            StartCoroutine(HideInventory());
        }
        
    }

    public IEnumerator<WaitForEndOfFrame> HideInventory()
    {
        yield return new WaitForEndOfFrame();
        OnHideInventory?.Invoke();
        Animator.SetBool("InventoryState", false);
        if(CraftingMenu.activeSelf) CraftingMenu.SetActive(false);
    }

    public IEnumerator<WaitForEndOfFrame> ShowInventory(Action onComplete = null)
    {
        yield return new WaitForEndOfFrame();
        ListItems();
        OnShowInventory?.Invoke();
        Animator.SetBool("InventoryState", true);
        onComplete?.Invoke();
    }

    public void ListItems()
    {
        if (ItemContent == null || InventoryItemPrefab == null)
        {
            Debug.LogWarning($"[{nameof(InventoryManager)}] ItemContent ou InventoryItem não atribuído.", this);
            return;
        }
        //Clear Inventory
        foreach (Transform slot in ItemContent)
        {
            for (int i = slot.childCount - 1; i >= 0; i--)
            {
                GameObject childObj = slot.GetChild(i).gameObject;
                childObj.SetActive(false);
                Destroy(childObj);
            }
        }

        if (FeanorController.Instance == null || FeanorController.Instance.Inventory == null)
            return;
        foreach (InventoryItem item in FeanorController.Instance.Inventory)
        {
            
            if (item == null || item.Item == null)
                continue;
            Transform emptySlot = FindFirstEmptySlot();
            if (emptySlot == null)
            {
                Debug.LogWarning($"[{nameof(InventoryManager)}] Inventário cheio: não há mais slots vazios para '{item.Item.Name}'.", this);
                break;
            }
            GameObject obj = Instantiate(InventoryItemPrefab, emptySlot);
            var controller = obj.GetComponent<InventoryItemController>();
            controller.SetItem(item.Item);

            ItemStack stack = obj.GetComponent<ItemStack>();
            stack.SetItem(item.Item);
            stack.SetQuantity(item.Quantity);


            var itemName = obj.transform.Find("ItemName").GetComponent<Text>();
            var itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();
            var itemQuantity = obj.transform.Find("QuantityPanel").Find("ItemQuantity").GetComponent<Text>();

            itemName.text = item.Item.Name;
            itemIcon.sprite = item.Item.Icon;
            itemIcon.sprite = item.Item.Icon;
            itemQuantity.text = item.Quantity.ToString();
        }
    }
    private Transform FindFirstEmptySlot()
    {
        foreach (Transform slot in ItemContent)
        {
            bool hasActiveChild = false;

            foreach (Transform child in slot)
            {
                // Como Destroy() só roda no fim do frame, ignoramos objetos já desativados
                if (child.gameObject.activeSelf)
                {
                    hasActiveChild = true;
                    break;
                }
            }

            if (!hasActiveChild)
                return slot;
        }

        return null;
    }


}
