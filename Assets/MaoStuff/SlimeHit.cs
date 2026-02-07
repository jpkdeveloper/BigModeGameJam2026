using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(VisualEffect))]
public class SlimeHit : MonoBehaviour
{
    private VisualEffect hitVFX;

    public SlimeArea SlimeAreaPrefab;

    [SerializeField] private float slimeTrailDuration = 3f;
    [SerializeField] private AnimationCurve slimeRadiusOverTime;
    [SerializeField] private AnimationCurve slimeOpacityOverTime;
    [SerializeField] private int slimeAreaCount = 4;
    [SerializeField] private float radiusMultiplier = 1.2f;


    void Awake()
    {
        if (hitVFX == null)
            hitVFX = GetComponent<VisualEffect>();

        //Test
        //Play(2);
    }

    public void Play(float particleSize)
    {
        hitVFX.SetFloat("DecalSizeMultiplier", particleSize);
        hitVFX.SetFloat("SlimeSizeMultiplier", particleSize);

        hitVFX.SendEvent("OnPlay");
        SpawnSlimeArea();

        Destroy(gameObject, 5f);
    }

    void SpawnSlimeArea()
    {
        float baseRadius = transform.root.localScale.x * radiusMultiplier;

        for (int i = 0; i < slimeAreaCount; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * baseRadius;

            Vector3 spawnPos =
                transform.position +
                new Vector3(randomOffset.x, 0f, randomOffset.y);

            var area = Instantiate(
                SlimeAreaPrefab,
                spawnPos,
                Quaternion.Euler(90f, 0f, 0f)
            );

            area.Initialize(
                slimeTrailDuration,
                slimeRadiusOverTime,
                slimeOpacityOverTime,
                transform.root.localScale.x
            );
        }
    }


    
}
