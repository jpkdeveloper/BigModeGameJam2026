using UnityEngine;

public class ForestStageManager : MonoBehaviour
{
    [Header("Spawn Attributes")]
    [SerializeField] private bool enableEntitySpawning = true;
    [SerializeField] private int initialSpawnAmount = 20;
    [SerializeField] private float propSpawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;

    [SerializeField] private int environmentSpawnAmount = 30;

    [SerializeField] private float targetNumHostiles = 5;
    [SerializeField] private float hostileSpawnCooldown = 5;
    [SerializeField] private int hostileSpawnAmount = 2;

    [Header("Other")]
    [SerializeField] private GameObject player;
    [SerializeField] private float adventurerSize;

    private Entity playerEntity;
    private PlayerController playerController;

    private float propSpawnTimer = 0;
    private float hostileSpawnTimer = 25;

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
        if (propSpawnTimer > 0) propSpawnTimer -= Time.deltaTime;
        if (hostileSpawnTimer > 0) hostileSpawnTimer -= Time.deltaTime;

        if (enableEntitySpawning && propSpawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size * playerEntity.absorbableSizeMultiplier) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn("prop", burstSpawnCount, playerEntity.size);
            propSpawnTimer = propSpawnCooldown;
        }

        if (enableEntitySpawning && hostileSpawnTimer <= 0 && EntitySpawner.Instance.GetTotalEntitiesInScene("hostiles") < targetNumHostiles)
        {
            Debug.Log("Spawning hostiles");
            EntitySpawner.Instance.RandomSpawn("hostiles", hostileSpawnAmount, playerEntity.size);
            hostileSpawnTimer = hostileSpawnCooldown;
        }

        if (CheckPlayerCanEatAdventurer() && playerController.consumeSizeForTrail) playerController.consumeSizeForTrail = false;
    }

    public bool CheckPlayerCanEatAdventurer()
    {
        return playerEntity.size * playerEntity.absorbableSizeMultiplier >= adventurerSize;
    }
}
