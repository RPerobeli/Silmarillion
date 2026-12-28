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
        if (collision.CompareTag("Player"))
        {
            var player = collision.gameObject.GetComponent<FeanorController>();
            InventoryItem itemToAdd = player.Inventory.FirstOrDefault(i => i.Item.Id == Item.Id);
            if (itemToAdd is not null)
            {
                itemToAdd.Quantity++;
                Debug.Log("Pegou Item");
                Destroy(this.gameObject);
            }
            else
            {
                if (player.Inventory.Count < 12)
                {
                    itemToAdd = new InventoryItem()
                    {
                        Item = Item,
                        Quantity = 1
                    };

                    player.AddToInventory(itemToAdd);
                    Debug.Log("Pegou Item");
                    Destroy(this.gameObject);
                }
                else
                {
                    //Som de não pick up
                }
            }
            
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
