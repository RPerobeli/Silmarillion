using System.Collections;
using UnityEngine;

public class TreeController : MonoBehaviour, IInteractable
{
    [Header("Loot & Spawn")]
    [SerializeField] private GameObject lootPrefab;
    [SerializeField] private Transform lootSpawnPoint;
    [Range(1, 3)][SerializeField] private int minLootAmount = 1;
    [Range(1, 3)][SerializeField] private int maxLootAmount = 3;
    [SerializeField] private float scatterRadius = 0.5f;

    [Header("Respawn")]
    [Min(0.1f)]
    [SerializeField] private float respawnTime = 30f;

    [Header("Optional Collider")]
    [SerializeField] private Collider2D interactionCollider;

    private SpriteRenderer _spriteRenderer;
    private bool _readyToHarvest = true;
    private Coroutine _respawnRoutine;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (interactionCollider == null)
            interactionCollider = GetComponent<Collider2D>();
    }

    public void Interact()
    {
        if (!_readyToHarvest)
            return;

        Harvest();
    }

    private void Harvest()
    {
        _readyToHarvest = false;

        if (_spriteRenderer != null)
            _spriteRenderer.enabled = false;

        if (interactionCollider != null)
            interactionCollider.enabled = false;

        SpawnLoot();

        if (_respawnRoutine != null)
            StopCoroutine(_respawnRoutine);

        _respawnRoutine = StartCoroutine(RespawnRoutine());
    }

    private void SpawnLoot()
    {
        if (lootPrefab == null)
        {
            Debug.LogWarning($"{name}: lootPrefab não atribuído.", this);
            return;
        }

        Vector3 basePosition = lootSpawnPoint != null ? lootSpawnPoint.position : transform.position;

        int lootAmount = Random.Range(minLootAmount, maxLootAmount + 1);
        for (int i = 0; i < lootAmount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * scatterRadius;
            Vector3 spawnPos = basePosition + new Vector3(offset.x, offset.y, 0f);
            Instantiate(lootPrefab, spawnPos, Quaternion.identity);
        }
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(respawnTime);

        _readyToHarvest = true;

        if (_spriteRenderer != null)
            _spriteRenderer.enabled = true;

        if (interactionCollider != null)
            interactionCollider.enabled = true;

        _respawnRoutine = null;
    }

    private void OnDisable()
    {
        if (_respawnRoutine != null)
        {
            StopCoroutine(_respawnRoutine);
            _respawnRoutine = null;
        }
    }

    // Update is called once per frame
    void Update()
    {
        _spriteRenderer.sortingOrder = Mathf.RoundToInt(-transform.position.y * 1);
    }
}
