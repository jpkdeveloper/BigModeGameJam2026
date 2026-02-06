using UnityEngine;

public class ForestStageManager : MonoBehaviour
{
    [Header("Spawn Attributes")]
    [SerializeField] private bool enableEntitySpawning = true;
    [SerializeField] private int initialSpawnAmount = 20;
    [SerializeField] private float spawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;
    [SerializeField] private int environmentSpawnAmount = 30;

    [Header("Other")]
    [SerializeField] private GameObject player;
    [SerializeField] private float adventurerSize;

    private Entity playerEntity;
    private PlayerController playerController;

    private float spawnTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = player.GetComponent<Entity>();
        playerController = player.GetComponent<PlayerController>();

        // Initial spawning
        EntitySpawner.Instance.RandomSpawn("prop", initialSpawnAmount, playerEntity.size);
        EntitySpawner.Instance.RandomSpawn("environment", environmentSpawnAmount, playerEntity.size);

        // Enable player controls and fade from black screen
        InputManager.Instance.EnablePlayerActionMap();

        UIHelpers.Instance.EndBlackScreen(5, false);
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer > 0) spawnTimer -= Time.deltaTime;

        if (enableEntitySpawning && spawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size * playerEntity.absorbableSizeMultiplier) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn("prop", burstSpawnCount, playerEntity.size);
            spawnTimer = spawnCooldown;
        }

        if (CheckPlayerCanEatAdventurer() && playerController.consumeSizeForTrail) playerController.consumeSizeForTrail = false;
    }

    public bool CheckPlayerCanEatAdventurer()
    {
        return playerEntity.size * playerEntity.absorbableSizeMultiplier >= adventurerSize;
    }
}
