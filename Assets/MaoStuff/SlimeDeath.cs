using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(VisualEffect))]
public class SlimeDeath : MonoBehaviour
{
    private VisualEffect hitVFX;

    public SlimeArea SlimeAreaPrefab;

    [SerializeField] private float slimeTrailDuration = 3f;
    [SerializeField] private AnimationCurve slimeRadiusOverTime;
    [SerializeField] private AnimationCurve slimeOpacityOverTime;
    [SerializeField] private float sizeMultiplier = 1.25f;
    [SerializeField] private float radiusMultiplier = 1.25f;



    void Awake()
    {
        if (hitVFX == null)
            hitVFX = GetComponent<VisualEffect>();

        //Test
        //Play(2);
    }

    public void Play(float particleSize)
    {
        particleSize *= sizeMultiplier;
        hitVFX.SetFloat("DecalSizeMultiplier", particleSize);
        hitVFX.SetFloat("SlimeSizeMultiplier", particleSize);

        hitVFX.SendEvent("OnPlay");
        SpawnSlimeArea();

        Destroy(gameObject, 5f);
    }

    void SpawnSlimeArea()
    {
        float baseRadius = transform.root.localScale.x * radiusMultiplier;

        var area = Instantiate(
            SlimeAreaPrefab,
            transform.position,
            Quaternion.Euler(90f, 0f, 0f)
        );

        area.Initialize(
            slimeTrailDuration,
            slimeRadiusOverTime,
            slimeOpacityOverTime,
            baseRadius
        );
        
    }


    
}
