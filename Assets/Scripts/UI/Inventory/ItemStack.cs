using UnityEngine;
using UnityEngine.UI;

public class ItemStack : MonoBehaviour
{
    private Item _item;
    [SerializeField] private int quantity = 1;
    [SerializeField] private Text quantityText;

    public string ItemId => _item.Id.ToString();
    public int Quantity => quantity;

    private void Awake()
    {
        if (quantityText == null)
        {
            Transform qPanel = transform.Find("QuantityPanel/ItemQuantity");
            if (qPanel != null)
                quantityText = qPanel.GetComponent<Text>();
        }

        RefreshUI();
    }

    public void Add(int amount)
    {
        quantity += amount;
        RefreshUI();
    }

    public void SetItem(Item newItem)
    {
        _item = newItem;
    }

    public void RefreshUI()
    {
        if (quantityText != null)
            quantityText.text = quantity >= 1 ? quantity.ToString() : string.Empty;
    }
}
