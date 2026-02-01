using System.Collections.Generic;
using System.Linq;
using UnityEditor;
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

    private void OnDisable()
    {
        _instance = null;
    }

    private void OnEnable()
    {
        if (_instance == this)
        {
            return;
        }
        else if (_instance == null)
        {
            _instance = this;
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

    private List<List<float>> currentSpawns = new List<List<float>>();
    private List<int> spawnableEntityIndexesWithChances = new List<int>();

    [SerializeField] private List<int> debugCount = new List<int>();

    private void Start()
    {
        UpdateSpawnListWithChances();
        currentSpawns.AddRange(Enumerable.Repeat(new List<float>(){ }, maxSpawnCount.Count));

        debugCount.AddRange(Enumerable.Repeat(0, maxSpawnCount.Count));
    }

    private void Update()
    {
        for (int i = 0; i < currentSpawns.Count; i++)
        {
            debugCount[i] = GetSpawnCountAtIndex(i);
        }
    }

    public void RandomSpawn(int count, float playerSize)
    {
        for (int i = 0; i < count; i++)
        {
            if (GetTotalEntitiesInScene() >= GetMaxEntitiesInScene()) return;

            // Pick which entity to spawn
            int idx = spawnableEntityIndexesWithChances[Random.Range(0, spawnableEntityIndexesWithChances.Count)];
            while (GetSpawnCountAtIndex(idx) >= maxSpawnCount[idx])
            {
                idx = Random.Range(0, spawnableEntities.Count);
            }

            // Spawn entity
            GameObject spawnedObj = Instantiate(spawnableEntities[idx]);
            Entity spawnedEntity = spawnedObj.GetComponent<Entity>();

            // Determine entity size
            float targetSize = Random.Range(Mathf.Max(playerSize - 2f, 0.5f), playerSize + 0.25f);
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
            spawnedEntity.baseGrowthBonus = 0.1f;
            spawnedEntity.MatchObjectScaleToSize();

            // Determine entity spawn location
            int spawnAreaIdx = Random.Range(0, spawnableAreas.Count);
            Collider spawnCol = spawnableAreas[spawnAreaIdx];
            Vector3 spawnPoint = new Vector3(Random.Range(spawnCol.bounds.min.x, spawnCol.bounds.max.x), spawnCol.bounds.max.y, Random.Range(spawnCol.bounds.min.z, spawnCol.bounds.max.z));

            // Set entity location
            spawnedObj.transform.position = spawnPoint;

            // Increment spawn counter
            currentSpawns[idx].Add(spawnedEntity.size);
        }
    }

    public void EntityDestroyed(string entityName, float entitySize)
    {
        for (int i = 0;i < spawnableEntities.Count; i++)
        {
            if (spawnableEntities[i].GetComponent<Entity>().entityName == entityName)
            {
                currentSpawns[i].Remove(entitySize);
                return;
            }
        }

        Debug.Log("EntityDestroyed called but no entity with name " + entityName + " found in spawn list.");
    }

    public int GetTotalEntitiesInScene()
    {
        int total = 0;
        for (int i = 0; i < currentSpawns.Count; i++)
        {
            total += GetSpawnCountAtIndex(i);
        }
        return total;
    }

    public int GetMaxEntitiesInScene()
    {
        return maxSpawnCount.Sum();
    }

    public int GetSpawnCountAtIndex(int index)
    {
        return currentSpawns[index].Count;
    }

    public int GetNumSmallerSpawnedObjects(float size)
    {
        int total = 0;
        for (int i = 0; i < currentSpawns.Count; i++)
        {
            foreach (float objSize in currentSpawns[i])
            {
                if (objSize < size)
                {
                    total += 1;
                }
            }
        }

        return total;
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
