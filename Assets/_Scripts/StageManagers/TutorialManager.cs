using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private float spawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;
    [SerializeField] private GameObject player;
    private Entity playerEntity;

    [Header("Triggers")]
    [SerializeField] private Trigger enemyTrigger;

    private float spawnTimer = 0;
    private bool enableEntitySpawning = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = player.GetComponent<Entity>();

        enemyTrigger.OnTrigger += () => { enableEntitySpawning = true; };
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer > 0) spawnTimer -= Time.deltaTime;

        if (enableEntitySpawning && spawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size * playerEntity.absorbableSizeMultiplier) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn("prop",burstSpawnCount, playerEntity.size);
            spawnTimer = spawnCooldown;
        }
    }
}
