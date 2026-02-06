using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public string spawnerType = "base";

    [SerializeField] protected List<Collider> spawnableAreas;
    [SerializeField] protected List<GameObject> spawnableEntities;
    [SerializeField] protected List<int> maxSpawnCount;
    [SerializeField] protected List<int> spawnChance;

    protected Dictionary<string, List<float>> currentSpawns = new Dictionary<string, List<float>>();
    protected List<int> spawnableEntityIndexesWithChances = new List<int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateSpawnListWithChances();
    }

    public virtual GameObject PickEntityToSpawn()
    {
        if (spawnableEntityIndexesWithChances.Count == 0) UpdateSpawnListWithChances();

        int idx = spawnableEntityIndexesWithChances[Random.Range(0, spawnableEntityIndexesWithChances.Count)];
        string entityName = spawnableEntities[idx].name;
        while (currentSpawns.GetValueOrDefault(entityName, new List<float>()).Count >= maxSpawnCount[idx])
        {
            idx = spawnableEntityIndexesWithChances[Random.Range(0, spawnableEntityIndexesWithChances.Count)];
        }

        return spawnableEntities[idx];
    }

    public virtual (bool, Vector3) PickSpawnLocation()
    {
        // Determine entity spawn location
        int spawnAreaIdx = Random.Range(0, spawnableAreas.Count);
        Collider spawnCol = spawnableAreas[spawnAreaIdx];
        Vector3 spawnPoint = new Vector3(Random.Range(spawnCol.bounds.min.x, spawnCol.bounds.max.x), spawnCol.bounds.max.y, Random.Range(spawnCol.bounds.min.z, spawnCol.bounds.max.z));

        return (true, spawnPoint);
    }

    public virtual float DetermineSpawnedEntitySize(Entity spawnedEntity, float playerSize)
    {
        float targetSize = Random.Range(Mathf.Max(playerSize - 2f, 0.5f), playerSize);
        if (spawnedEntity.maxSize < targetSize)
        {
            targetSize = spawnedEntity.maxSize;
        }
        else if (spawnedEntity.minSize > targetSize)
        {
            targetSize = spawnedEntity.minSize;
        }

        return targetSize;
    }

    public virtual void SetAdditionalValuesToSpawn(GameObject spawnedObj)
    {

    }

    public virtual void RandomSpawn(int count, float playerSize)
    {
        for (int i = 0; i < count; i++)
        {
            if (GetTotalEntitiesInScene() >= GetMaxEntitiesInScene()) return;

            // Pick which entity to spawn
            GameObject objToSpawn = PickEntityToSpawn();

            // Spawn entity
            GameObject spawnedObj = Instantiate(objToSpawn);
            Entity spawnedEntity = spawnedObj.GetComponent<Entity>();

            // Set spawner
            spawnedEntity.spawner = spawnerType;

            // Determine entity size
            float targetSize = DetermineSpawnedEntitySize(spawnedEntity, playerSize);

            // Set entity size
            spawnedEntity.size = targetSize;
            spawnedEntity.baseGrowthBonus = 0.1f;
            spawnedEntity.MatchObjectScaleToSize();

            // Determine entity spawn location
            (bool foundSpawn, Vector3 spawnPoint) = PickSpawnLocation();
            if (!foundSpawn)
            {
                Debug.LogError(spawnerType + "Spawner: Could not find a spawn location, skipping...");
                continue;
            }

            // Set entity location
            spawnedObj.transform.position = spawnPoint;
            float randomYAngle = Random.Range(0, 360f);
            spawnedObj.transform.rotation = Quaternion.Euler(0, randomYAngle, 0);

            Rigidbody spawnedRb = spawnedObj.GetComponent<Rigidbody>();
            if (spawnedRb != null)
            {
                spawnedRb.position = spawnPoint;
                spawnedRb.rotation = Quaternion.Euler(0, randomYAngle, 0);
            }

            SetAdditionalValuesToSpawn(spawnedObj);

            // Increment spawn counter
            if (currentSpawns.ContainsKey(spawnedEntity.entityName))
            {
                currentSpawns[spawnedEntity.entityName].Add(spawnedEntity.size);
            }
            else
            {
                currentSpawns[spawnedEntity.entityName] = new List<float>() { spawnedEntity.size };
            }
        }
    }

    public virtual void EntityDestroyed(string entityName, float entitySize)
    {
        if (currentSpawns.ContainsKey(entityName) && currentSpawns[entityName].Contains(entitySize))
        {
            currentSpawns[entityName].Remove(entitySize);
            return;
        }

        Debug.Log("DEBUG: After: " + currentSpawns[entityName].Count);
    }

    public virtual int GetTotalEntitiesInScene()
    {
        int total = 0;
        foreach (var kvp in currentSpawns)
        {
            total += kvp.Value.Count;
        }
        return total;
    }

    public virtual int GetMaxEntitiesInScene()
    {
        return maxSpawnCount.Sum();
    }

    public virtual int GetNumSmallerSpawnedObjects(float size)
    {
        int total = 0;
        for (int i = 0; i < currentSpawns.Count; i++)
        {
            foreach (var kvp in currentSpawns)
            {
                foreach (float objSize in kvp.Value)
                {
                    if (objSize < size)
                    {
                        total += 1;
                    }
                }
            }
        }

        return total;
    }

    public virtual void UpdateSpawnListWithChances()
    {
        spawnableEntityIndexesWithChances = new List<int>();
        for (int i = 0; i < spawnableEntities.Count; i++)
        {
            spawnableEntityIndexesWithChances.AddRange(Enumerable.Repeat(i, spawnChance[i]));
        }
    }
}
