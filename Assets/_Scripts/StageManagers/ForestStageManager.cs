using UnityEngine;

public class ForestStageManager : MonoBehaviour
{
    [SerializeField] private bool enableEntitySpawning = true;
    [SerializeField] private int initialSpawnAmount = 20;
    [SerializeField] private float spawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;
    [SerializeField] private GameObject player;
    private Entity playerEntity;

    private float spawnTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = player.GetComponent<Entity>();

        // Initial spawning
        EntitySpawner.Instance.RandomSpawn(initialSpawnAmount, playerEntity.size);
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer > 0) spawnTimer -= Time.deltaTime;

        if (enableEntitySpawning && spawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size * playerEntity.absorbableSizeMultiplier) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn(burstSpawnCount, playerEntity.size);
            spawnTimer = spawnCooldown;
        }
    }
}
