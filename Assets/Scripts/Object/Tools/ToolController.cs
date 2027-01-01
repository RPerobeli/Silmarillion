using Assets.Scripts.Model;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ToolController : MonoBehaviour, IInteractable
{

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    [SerializeField] private float activeDuration = 4f;



    private Coroutine _animateRoutine;
    private Coroutine _inventoryCoroutine;

    [SerializeField] GameObject _uiManager;

    [SerializeField] private Item toolItemData;
    [SerializeField] private GameObject inventoryItemPrefab;


    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    public void Interact()
    {
        if (_animateRoutine != null)
            StopCoroutine(_animateRoutine);
        if (_inventoryCoroutine != null)
            StopCoroutine(_inventoryCoroutine);

        _animateRoutine = StartCoroutine(AnimateCoroutine());
        /*
         Abrirá a aba de crafting, mostrando as receitas disponíveis para o jogador. 
         Mostrará os slots de criação sendo que o primeiro será um ícone da ferramenta que o jogador está usando (este objeto)
         */
        InventoryItem toolItem = CreateToolInventoryItem();
        Transform toolSlot = FindFirstEmptyCraftingSlot();
        FillPrefabItem(toolItem, toolSlot);

        var craftingMenu = _uiManager.GetComponent<CraftingMenuManager>();
        _inventoryCoroutine = StartCoroutine(InventoryManager.Instance.ShowInventory(() =>
        {
            if (craftingMenu != null)
                craftingMenu.ShowCraftingMenu();
        }));
    }

    private void FillPrefabItem(InventoryItem toolItem, Transform toolSlot)
    {
        if (toolItem != null && toolItem.Item != null && toolSlot != null && inventoryItemPrefab != null)
        {
            GameObject obj = Instantiate(inventoryItemPrefab, toolSlot);

            var controller = obj.GetComponent<InventoryItemController>();
            if (controller != null)
                controller.SetItem(toolItem.Item);

            var stack = obj.GetComponent<ItemStack>();
            if (stack != null)
            {
                stack.SetItem(toolItem.Item);
                stack.SetQuantity(toolItem.Quantity);
            }

            var itemName = obj.transform.Find("ItemName")?.GetComponent<Text>();
            var itemIcon = obj.transform.Find("ItemIcon")?.GetComponent<Image>();
            var itemQuantity = obj.transform.Find("QuantityPanel")?.Find("ItemQuantity")?.GetComponent<Text>();

            if (itemName != null) itemName.text = toolItem.Item.Name;
            if (itemIcon != null) itemIcon.sprite = toolItem.Item.Icon;
            if (itemQuantity != null) itemQuantity.text = toolItem.Quantity.ToString();
        }
    }

    private InventoryItem CreateToolInventoryItem()
    {
        if (toolItemData != null)
            return new InventoryItem(toolItemData, 1);
        return null;
    }

    // Update is called once per frame
    void Update()
    {
        _spriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 1);
    }

    private IEnumerator AnimateCoroutine()
    {
        _animator.SetBool("IsActive", true);
        yield return new WaitForSeconds(activeDuration); // Duração da animação
        _animator.SetBool("IsActive", false);

        _animateRoutine = null;
    }

    private Transform FindFirstEmptyCraftingSlot()
    {
        var menuCrafting = _uiManager.GetComponent<CraftingMenuManager>().CraftingMenu;
        if (menuCrafting == null)
            return null;

        // Procura filhos com a tag de slot (ou ajuste para buscar um componente CraftingSlot)
        Transform[] filhos = menuCrafting.GetComponentsInChildren<Transform>(false);
        foreach (Transform filho in filhos)
        {
            if (!filho.CompareTag("CraftingSlot"))
                continue;

            bool ocupado = filho.GetComponentInChildren<ItemStack>() != null;
            if (!ocupado)
                return filho;
        }

        return null;
    }
}
