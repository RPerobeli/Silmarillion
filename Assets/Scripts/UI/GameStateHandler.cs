using Assets.Scripts.Helpers;
using UnityEngine;

public class GameStateHandler : MonoBehaviour
{
    private EGameState CurrentGameState = EGameState.FreeRoam;
    private EStoryState _currentStoryState = EStoryState.BeforeMelkor;

    public EStoryState CurrentStoryState => _currentStoryState;

    public static GameStateHandler Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject); // Persistência entre cenas
    }


    [SerializeField] private FeanorController _player;

    private void OnEnable()
    {
        FeanorController.OnInstanceChanged += HandleFeanorChanged;
        SyncFeanor(FeanorController.Instance);
    }
    private void OnDisable()
    {
        FeanorController.OnInstanceChanged -= HandleFeanorChanged;
    }

    private void HandleFeanorChanged(FeanorController activeFeanor)
    {
        SyncFeanor(activeFeanor);
    }

    private void SyncFeanor(FeanorController candidate)
    {
        _player = candidate != null ? candidate : FeanorController.Instance;
    }
    private void Start()
    {
        DialogManager.Instance.OnShowDialog += () =>
        {
            CurrentGameState = EGameState.Dialog;
        };
        DialogManager.Instance.OnHideDialog += () =>
        {
            if(CurrentGameState == EGameState.Dialog)
            {
                CurrentGameState = EGameState.FreeRoam;
            }
        };

        InventoryManager.Instance.OnShowInventory += () =>
        {
            CurrentGameState = EGameState.Inventory;
            if (!InventoryManager.Instance.InventoryBox.activeSelf)
            {
                InventoryManager.Instance.InventoryBox.SetActive(true);
            }

        };
        InventoryManager.Instance.OnHideInventory += () =>
        {
            if (CurrentGameState == EGameState.Inventory)
                CurrentGameState = EGameState.FreeRoam;
            
        };

        CraftingMenuManager.Instance.OnHideCraftingMenu += () =>
        {
            if (CurrentGameState == EGameState.Inventory)
                CurrentGameState = EGameState.FreeRoam;

        };



    }
    // Update is called once per frame
    void Update()
    {
        switch(CurrentGameState)
        {
            case (EGameState.FreeRoam):
                {
                    var target = _player != null ? _player : FeanorController.Instance;
                    if (target == null)
                        return;

                    target.HandleUpdate();
                    break;
                }
            case(EGameState.Dialog): 
                {
                    DialogManager.Instance.HandleUpdate();
                    break;
                }
            case (EGameState.Inventory):
                {
                    InventoryManager.Instance.HandleUpdate();
                    CraftingMenuManager.Instance.HandleUpdate();    
                    break;
                }

        }
    }


}
