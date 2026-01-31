using Unity.Mathematics;
using UnityEngine;

public class SpawnTest : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject prefab;
    [SerializeField] private Vector3 spawnPoint;

    public void Spawn()
    {
        if (prefab == null)
        {
            Debug.LogError("SpawnTest: Prefab not assigned", this);
            return;
        }

        Vector3 pos = spawnPoint != null ? spawnPoint : Vector3.zero;

        Instantiate(prefab, pos, quaternion.identity);
    }
}
