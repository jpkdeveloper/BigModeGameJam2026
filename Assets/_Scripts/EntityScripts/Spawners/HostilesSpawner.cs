using System;
using UnityEngine;

public class HostilesSpawner : CreatureSpawner
{
    public override void SetAdditionalValuesToSpawn(GameObject spawnedObj)
    {
        AdventurerBehavior advBehavior = spawnedObj.GetComponent<AdventurerBehavior>();
        advBehavior.target = player;
    }
}
