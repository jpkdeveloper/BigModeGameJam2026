using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class EnvironmentSpawner : Spawner
{
    public override string spawnerType { get; set; } = "environment";

    [SerializeField] private LayerMask groundLayer;

    public override (bool, Vector3) PickSpawnLocation()
    {
        Vector3 spawnPoint = Vector3.zero;
        bool foundSpawn = false;
        int maxIterations = 10;
        int currIteration = 0;

        while (!foundSpawn && currIteration < maxIterations)
        {
            // Determine entity spawn location
            int spawnAreaIdx = Random.Range(0, spawnableAreas.Count);
            Collider spawnCol = spawnableAreas[spawnAreaIdx];
            Vector3 location = new Vector3(Random.Range(spawnCol.bounds.min.x, spawnCol.bounds.max.x), spawnCol.bounds.max.y, Random.Range(spawnCol.bounds.min.z, spawnCol.bounds.max.z));

            RaycastHit hit;
            if (Physics.Raycast(location, Vector3.down, out hit, 1000, groundLayer))
            {
                spawnPoint = new Vector3(location.x, hit.point.y - 0.1f, location.z);
                foundSpawn = true;
            }

            currIteration += 1;
        }

        return (foundSpawn, spawnPoint);
    }

    public override float DetermineSpawnedEntitySize(Entity spawnedEntity, float playerSize)
    {
        float targetSize = Random.Range(spawnedEntity.minSize, spawnedEntity.maxSize);

        return targetSize;
    }
}
