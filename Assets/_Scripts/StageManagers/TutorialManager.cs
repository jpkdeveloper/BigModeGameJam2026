using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private float spawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;
    [SerializeField] private int initalSpawnCount = 20;
    [SerializeField] private GameObject player;
    private Entity playerEntity;
    private PlayerController playerController;

    [Header("Triggers")]
    [SerializeField] private Trigger enemyTrigger;

    private float spawnTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = player.GetComponent<Entity>();
        playerController = player.GetComponent<PlayerController>();

        enemyTrigger.OnTrigger += StartEnemyMove;

        EntitySpawner.Instance.RandomSpawn("prop", initalSpawnCount, playerEntity.size * playerEntity.absorbableSizeMultiplier);

        // Limit player max size for tutorial
        playerEntity.maxSize = 3;
        // Disable player death for tutorial
        playerController.canDie = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer > 0) spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size * playerEntity.absorbableSizeMultiplier) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn("prop",burstSpawnCount, playerEntity.size);
            spawnTimer = spawnCooldown;
        }
    }

    private void StartEnemyMove()
    {
        // TODO: enable enemy to move
    }
}
