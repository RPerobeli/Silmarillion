using Assets.Scripts.Helpers;
using Assets.Scripts.Interfaces;
using Assets.Scripts.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FeanorController : Assets.Scripts.Interfaces.CharacterController, IInteractable
{
    [SerializeField] private GameObject _uiManager;
    public static FeanorController Instance { get; private set; }
    public static event Action<FeanorController> OnInstanceChanged;
    public const int InventoryCapacity = 16;
    [SerializeField]
    private InventoryItem[] _inventory = new InventoryItem[InventoryCapacity];

    public IReadOnlyList<InventoryItem> Inventory => _inventory;

    //carrega o Feanor na cena de destino, se houver uma instancia lá, insere na mesma posição
    private static Vector3 _pendingSpawnPosition;
    private static bool _hasPendingSpawnPosition;
    public void Awake()
    {
        if (Instance != null && Instance != this)
        {
            //salva a posição do Feanor da cena de destino para spawnar no mesmo local
            _pendingSpawnPosition = transform.position;
            _hasPendingSpawnPosition = true;
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Animator = GetComponent<Animator>();
        #region Inventory
        if (_inventory == null || _inventory.Length != InventoryCapacity)
        {
            var resized = new InventoryItem[InventoryCapacity];
            if (_inventory != null)
            {
                Array.Copy(_inventory, resized, Math.Min(_inventory.Length, InventoryCapacity));
            }
            _inventory = resized;
        }
        #endregion

        OnInstanceChanged?.Invoke(this);
    }
    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            OnInstanceChanged?.Invoke(null);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }


    //gameplay variables
    private float _gold = 0f;
    private int _craftingLevel = 1;
    private int _experience = 0;

    private List<ECraftingItems> _unlockedCraf = new();



    
    private Vector2 Entrada;
    private LayerMask BattleLayer;


    // Update is called once per frame
    public void HandleUpdate()
    {
        #region Movement
        Position = transform.position;
        if(!IsMoving)
        {
            Entrada.x = Input.GetAxisRaw("Horizontal");
            Entrada.y = Input.GetAxisRaw("Vertical");

            if (Entrada.x != 0) Entrada.y = 0;
            if(Entrada != Vector2.zero)
            {
                Animator.SetFloat(nameof(Entrada.x), Entrada.x);
                Animator.SetFloat(nameof(Entrada.y), Entrada.y);

                Vector3 targetPos = Position;
                targetPos.x += Entrada.x;
                targetPos.y += Entrada.y;

                if(IsWalkable(targetPos))
                {
                    StartCoroutine(Move(targetPos));
                }
            }
        }
        Animator.SetBool(nameof(IsMoving), IsMoving);
        #endregion

        #region Inventario
        if(Input.GetKeyDown(KeyCode.I))
        {
            StartCoroutine(InventoryManager.Instance.ShowInventory());
        }
        #endregion

        #region Crafting Menu
        if (Input.GetKeyDown(KeyCode.C))
        {
            var craftingMenu = _uiManager.GetComponent<CraftingMenuManager>();
            StartCoroutine(InventoryManager.Instance.ShowInventory(() =>
            {
                if (craftingMenu != null)
                    craftingMenu.ShowCraftingMenu();
            }));
        }
        #endregion

        #region Interact
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Interact();
        }
        #endregion
    }
    public void Interact()
    {
        Vector3 facingDirection = new Vector3(Animator.GetFloat(nameof(Entrada.x)), Animator.GetFloat(nameof(Entrada.y)));
        Vector3 interactPosition = Position + facingDirection;

        Debug.DrawLine(Position, interactPosition, Color.red, 1f);
        Collider2D collider = Physics2D.OverlapCircle(interactPosition, 0.2f, InteractableLayer);
        if (collider is not null)
        {
            collider.GetComponent<IInteractable>()?.Interact();
        }
    }

    public bool AddToInventory(InventoryItem item)
    {
        if (item == null)
            return false;

        for (int i = 0; i < _inventory.Length; i++)
        {
            if (_inventory[i]?.Item == null)
            {
                _inventory[i] = item;
                return true;
            }
        }

        return false; // Inventário cheio
    }


    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Garante que apenas a instância viva/persistente aplique a posição pendente
        if (Instance != this || !_hasPendingSpawnPosition)
            return;

        ApplySpawnPosition(_pendingSpawnPosition);
        _hasPendingSpawnPosition = false;
    }

    private void ApplySpawnPosition(Vector3 targetPosition)
    {
        StopAllCoroutines();
        IsMoving = false;

        if (TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = targetPosition;
        }

        transform.position = targetPosition;
        Position = targetPosition;
    }



}
