using UnityEngine;
using UnityEngine.VFX;

public class SlimeTrail : MonoBehaviour
{
    [Header("Slime Area Prefab")]
    public SlimeArea SlimeAreaPrefab;

    [Header("Slime Trail Settings")]
    public VisualEffect SlimeTrailGameobject;
    public float SlimeTrailDuration = 3f;
    public float SlimeRadius = 1f;

    [SerializeField] private float spawnInterval = 0.2f;
    private float spawnTimer;

    void Awake()
    {
        ApplyVFXProperties();
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnSlimeArea();
            spawnTimer = spawnInterval;
        }
    }

    void SpawnSlimeArea()
    {
        var area = Instantiate(
            SlimeAreaPrefab,
            transform.position,
            Quaternion.identity
        );

        area.Initialize(SlimeRadius / 2, SlimeTrailDuration);
    }

    void OnValidate()
    {
        if (!SlimeTrailGameobject) return;
        ApplyVFXProperties();
    }

    private void ApplyVFXProperties()
    {
        SlimeTrailGameobject.SetFloat("Lifetime", SlimeTrailDuration);
        SlimeTrailGameobject.SetFloat("Size", SlimeRadius);
    }
}
