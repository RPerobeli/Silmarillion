using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ToolController : MonoBehaviour, IInteractable
{

    private SpriteRenderer _spriteRenderer;
    private Animator _animator;
    [SerializeField] private float activeDuration = 4f;



    private Coroutine _animateRoutine;
    private Coroutine _inventoryCoroutine;

    [SerializeField] GameObject _uiManager;
    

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
        var craftingMenu = _uiManager.GetComponent<CraftingMenuManager>();
        _inventoryCoroutine = StartCoroutine(InventoryManager.Instance.ShowInventory(() =>
        {
            if (craftingMenu != null)
                craftingMenu.ShowCraftingMenu();
        }));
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
}
