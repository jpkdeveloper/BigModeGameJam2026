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

    public List<Spawner> spawners;

    public virtual void RandomSpawn(string spawner, int count, float playerSize)
    {
        foreach (Spawner sp in spawners)
        {
            if (sp.spawnerType == spawner)
            {
                sp.RandomSpawn(count, playerSize);
                return;
            }
        }

        Debug.LogWarning("EntitySpawner RandomSpawn: Could not find spawner " + spawner);
    }

    public void EntityDestroyed(string spawner, string entityName, float entitySize)
    {
        foreach (Spawner sp in spawners)
        {
            if (sp.spawnerType == spawner)
            {
                sp.EntityDestroyed(entityName, entitySize);
                return;
            }
        }

        Debug.LogWarning("EntitySpawner EntityDestroyed: Could not find spawner " + spawner);
    }

    public int GetTotalEntitiesInScene()
    {
        int total = 0;
        foreach (Spawner sp in spawners)
        {
            total += sp.GetTotalEntitiesInScene();
        }
        return total;
    }

    public int GetTotalEntitiesInScene(string spawner)
    {
        int total = 0;
        foreach (Spawner sp in spawners)
        {
            if (sp.spawnerType.Equals(spawner))
            {
                total += sp.GetTotalEntitiesInScene();
            }
        }
        return total;
    }

    public int GetNumSmallerSpawnedObjects(float size)
    {
        int total = 0;
        foreach (Spawner sp in spawners)
        {
            total += sp.GetNumSmallerSpawnedObjects(size);
        }
        return total;
    }
}
