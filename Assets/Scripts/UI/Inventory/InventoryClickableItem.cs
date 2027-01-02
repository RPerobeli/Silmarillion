using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class InventoryClickableItem : MonoBehaviour
{
    [SerializeField] private string tagDoMenu = "CraftingMenu";
    [SerializeField] private string tagSlotsCrafting = "CraftingSlot"; // opcional, se não usar script nos slots
    [SerializeField] private GameObject prefabItemCrafting; // pode ser o próprio prefab do InventoryItem
    [SerializeField] private bool empilharNoCrafting = true;

    private Button _button;
    private ItemStack _stack;
    private GameObject _menuCrafting;
    private InventoryItemController _itemController;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _stack = GetComponent<ItemStack>();
        _itemController = GetComponent<InventoryItemController>();
        _button.onClick.AddListener(AoClicar);
    }

    private void OnDestroy()
    {
        if (_button != null)
            _button.onClick.RemoveListener(AoClicar);
    }

    private void AoClicar()
    {
        if (_stack == null || _stack.Quantity <= 0)
            return;

        if (!MenuEstaAberto())
            return;

        var itemAtual = _itemController != null ? _itemController.GetItem() : null;
        // 1. Tenta empilhar em um CraftingSlot que já tenha o mesmo item
        ItemStack slotExistente = empilharNoCrafting ? FindExistingStackInCrafting(itemAtual) : null;

        if (slotExistente != null)
        {
            slotExistente.Add(1);
            CraftingSlotController.NotifySlotChanged(slotExistente.transform.parent);
        }
        else
        {
            Transform slotVazio = FindFirstEmptyCraftingSlot();
            if (slotVazio == null)
                return;

            // 1. Cria/coloca 1 unidade no primeiro slot vazio do crafting
            GameObject origemPrefab = prefabItemCrafting != null ? prefabItemCrafting : gameObject;
            GameObject novoItem = Instantiate(origemPrefab, slotVazio, false);
            novoItem.transform.localPosition = Vector3.zero;
            novoItem.transform.localScale = Vector3.one;

            ItemStack novoStack = novoItem.GetComponent<ItemStack>();
            if (novoStack != null)
                novoStack.SetQuantity(1); // adicione este método no ItemStack
            var itemController = gameObject.GetComponent<InventoryItemController>();
            novoStack.SetItem(itemController.GetItem());
            CraftingSlotController.NotifySlotChanged(slotVazio);
        }
        // 2. Retira 1 do stack do inventário
        if (_stack.Quantity > 1)
        {
            _stack.Add(-1);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool MenuEstaAberto()
    {
        if (_menuCrafting == null)
            _menuCrafting = GameObject.FindWithTag(tagDoMenu);

        return _menuCrafting != null && _menuCrafting.activeInHierarchy;
    }

    private Transform FindFirstEmptyCraftingSlot()
    {
        if (_menuCrafting == null)
            return null;

        // Procura filhos com a tag de slot (ou ajuste para buscar um componente CraftingSlot)
        Transform[] filhos = _menuCrafting.GetComponentsInChildren<Transform>(false);
        foreach (Transform filho in filhos)
        {
            if (!filho.CompareTag(tagSlotsCrafting))
                continue;

            bool ocupado = filho.GetComponentInChildren<ItemStack>() != null;
            if (!ocupado)
                return filho;
        }

        return null;
    }

    private ItemStack FindExistingStackInCrafting(object itemAtual)
    {
        if (_menuCrafting == null || itemAtual == null)
            return null;

        Transform[] filhos = _menuCrafting.GetComponentsInChildren<Transform>(false);
        foreach (Transform filho in filhos)
        {
            if (!filho.CompareTag(tagSlotsCrafting))
                continue;

            ItemStack stackNoSlot = filho.GetComponentInChildren<ItemStack>();
            if (stackNoSlot == null)
                continue;

            var controllerNoSlot = stackNoSlot.GetComponent<InventoryItemController>();
            if (controllerNoSlot == null)
                continue;

            controllerNoSlot.SetItem(stackNoSlot.GetItem());
            if (SameItem(controllerNoSlot.GetItem(), itemAtual))
                return stackNoSlot;
        }

        return null;
    }

    private bool SameItem(object a, object b)
    {
        if (a == null || b == null)
            return false;

        // Se for ScriptableObject / UnityEngine.Object ou tiver Equals implementado:
        return a.Equals(b);
    }
}