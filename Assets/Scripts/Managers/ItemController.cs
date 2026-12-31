using Assets.Scripts.Model;
using System.Collections;
using System.Linq;
using UnityEngine;

public class ItemController : MonoBehaviour
{ 
    public Item Item;


    [Header("Pickup Delay")]
    [Min(0f)]
    [SerializeField] private float pickupDelay = 1f;

    [SerializeField] private Collider2D pickupCollider;

    private bool _canBeCollected;
    private Coroutine _delayRoutine;

    private void Awake()
    {
        if (pickupCollider == null)
            pickupCollider = GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        _canBeCollected = false;

        if (pickupCollider != null)
            pickupCollider.enabled = false;

        if (_delayRoutine != null)
            StopCoroutine(_delayRoutine);

        _delayRoutine = StartCoroutine(EnablePickupAfterDelay());
    }

    private IEnumerator EnablePickupAfterDelay()
    {
        if (pickupDelay > 0f)
            yield return new WaitForSeconds(pickupDelay);

        if (pickupCollider != null)
            pickupCollider.enabled = true;

        _canBeCollected = true;
        _delayRoutine = null;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!_canBeCollected || !collision.CompareTag("Player"))
            return;

        var player = collision.gameObject.GetComponent<FeanorController>();
        if (player == null || Item == null)
            return;

        InventoryItem existingSlot = player.Inventory.FirstOrDefault(i => i != null && i.Item != null && i.Item.Id == Item.Id);
        //InventoryItem itemToAdd = player.Inventory.FirstOrDefault(i => i.Item.Id == Item.Id);

        if (existingSlot != null)
        {
            existingSlot.Quantity++;
            Debug.Log("Pegou Item");
            Destroy(gameObject);
            return;
        }
        var newItem = new InventoryItem
        {
            Item = Item,
            Quantity = 1
        };
        if (player.AddToInventory(newItem))
        {
            Debug.Log("Pegou Item");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Inventario cheio, não é possível pegar o item: " + Item.Name);
            // Som de inventário cheio / não pick up
        }
    
    }

    private void OnDisable()
    {
        if (_delayRoutine != null)
        {
            StopCoroutine(_delayRoutine);
            _delayRoutine = null;
        }
    }
}
