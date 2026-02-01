using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EntitySpawner : MonoBehaviour
{
    private static EntitySpawner _instance;
    public static EntitySpawner Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("EntitySpawner is null");
            }

            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Debug.Log("EntitySpawner already exists");
            Destroy(gameObject);
        }
    }

    [SerializeField] private List<Collider> spawnableAreas;
    [SerializeField] private List<GameObject> spawnableEntities;
    [SerializeField] private List<int> maxSpawnCount;
    [SerializeField] private List<int> spawnChance;

    private List<int> currentSpawnCount = new List<int>();
    private List<int> spawnableEntityIndexesWithChances = new List<int>();

    private void Start()
    {
        UpdateSpawnListWithChances();
    }

    public void RandomSpawn(int count, float playerSize)
    {
        for (int i = 0; i < count; i++)
        {
            // Pick which entity to spawn
            int idx = spawnableEntityIndexesWithChances[Random.Range(0, spawnableEntityIndexesWithChances.Count)];
            while (currentSpawnCount[idx] >= maxSpawnCount[idx])
            {
                idx = Random.Range(0, spawnableEntities.Count);
            }

            // Spawn entity
            GameObject spawnedObj = Instantiate(spawnableEntities[idx]);
            Entity spawnedEntity = spawnedObj.GetComponent<Entity>();

            // Determine entity size
            float targetSize = Random.Range(Mathf.Max(playerSize - 0.25f, 0), playerSize + 0.25f);
            if (spawnedEntity.maxSize < targetSize)
            {
                targetSize = spawnedEntity.maxSize;
            }
            else if (spawnedEntity.minSize > targetSize)
            {
                targetSize = spawnedEntity.minSize;
            }

            // Set entity size
            spawnedEntity.size = targetSize;
            spawnedEntity.baseGrowthBonus = Mathf.Max(0.2f, targetSize * 0.2f);
            spawnedEntity.MatchObjectScaleToSize();

            // Determine entity spawn location
            int spawnAreaIdx = Random.Range(0, spawnableAreas.Count);
            Collider spawnCol = spawnableAreas[spawnAreaIdx];
            Vector3 spawnPoint = new Vector3(Random.Range(spawnCol.bounds.min.x, spawnCol.bounds.max.x), spawnCol.bounds.max.y, Random.Range(spawnCol.bounds.min.z, spawnCol.bounds.max.z));

            // Set entity location
            spawnedObj.transform.position = spawnPoint;

            // Increment spawn counter
            currentSpawnCount[idx] += 1;
        }
    }

    public void EntityDestroyed(string entityName)
    {
        for (int i = 0;i < spawnableEntities.Count; i++)
        {
            if (spawnableEntities[i].name == entityName)
            {
                currentSpawnCount[i] = Mathf.Max(0, currentSpawnCount[i] - 1);
                break;
            }
        }

        Debug.Log("EntityDestroyed called but no entited with name " + entityName + " found in spawn list.");
    }

    public int GetTotalEntitiesInScene()
    {
        return currentSpawnCount.Sum();
    }

    public void UpdateSpawnListWithChances()
    {
        spawnableEntityIndexesWithChances = new List<int>();
        for (int i = 0; i < spawnableEntities.Count; i++)
        {
            spawnableEntityIndexesWithChances.AddRange(Enumerable.Repeat(i, spawnChance[i]));
        }
    }
}
