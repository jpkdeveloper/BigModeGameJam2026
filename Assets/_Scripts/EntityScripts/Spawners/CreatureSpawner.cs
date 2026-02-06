using UnityEngine;

public class CreatureSpawner : Spawner
{
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected Transform player;
    [SerializeField] protected float minSpawnDistanceFromPlayer = 50;

    public override (bool, Vector3) PickSpawnLocation()
    {
        Vector3 spawnPoint = Vector3.zero;
        bool foundSpawn = false;
        int maxIterations = 30;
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

                Vector3 playerPos = player.position;
                playerPos.y = 0;
                Vector3 potentialSpawn = spawnPoint;
                potentialSpawn.y = 0;

                Debug.Log("playerPos: " + playerPos + " | spawnpos: " + potentialSpawn + " | dist: " + Vector3.Distance(playerPos, potentialSpawn));

                if (Vector3.Distance(playerPos, potentialSpawn) >= minSpawnDistanceFromPlayer) foundSpawn = true;
            }

            currIteration += 1;
        }

        return (foundSpawn, spawnPoint + Vector3.up * 3);
    }

    public override float DetermineSpawnedEntitySize(Entity spawnedEntity, float playerSize)
    {
        float targetSize = Random.Range(spawnedEntity.minSize, spawnedEntity.maxSize);

        return targetSize;
    }
}
