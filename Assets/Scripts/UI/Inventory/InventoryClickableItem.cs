using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryClickableItem : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private string tagDoMenu = "CraftingMenu";
    private GameObject _menuCrafting;

    public void OnPointerEnter(PointerEventData eventData)
    {
        BuscarMenu();
        Debug.Log($"[{name}] Menu encontrado: {_menuCrafting != null}", this);
    }

    private void BuscarMenu()
    {
        // Tenta achar se o menu já estiver ativo na cena
        _menuCrafting = GameObject.FindWithTag(tagDoMenu);

        // Fallback caso o menu comece desativado (evita null)
        if (_menuCrafting == null)
        {
            var pai = GetComponentInParent<Transform>();
            while (pai != null)
            {
                if (pai.CompareTag(tagDoMenu))
                {
                    _menuCrafting = pai.gameObject;
                    break;
                }
                pai = pai.parent;
            }
        }
    }
}
