using UnityEngine;
using UnityEngine.VFX;

public class SlimeTrail : MonoBehaviour
{
    public SlimeArea SlimeAreaPrefab;

    [SerializeField] private float slimeTrailDuration = 3f;
    [SerializeField] private AnimationCurve slimeRadiusOverTime;
    [SerializeField] private AnimationCurve slimeOpacityOverTime;

    [SerializeField] private float spawnInterval = 0.2f;
    private float spawnTimer;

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
            Quaternion.Euler(90, 0, 0)
        );

        area.Initialize(slimeTrailDuration, slimeRadiusOverTime, slimeOpacityOverTime, gameObject.transform.root.localScale.x);

    }
}
