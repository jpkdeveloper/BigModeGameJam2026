using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public string entityName;
    public float size;
    public float minSize = 1;
    public float maxSize = 10;
    public float absorbableSizeMultiplier = 0.7f;
    public float baseGrowthBonus = 0.2f;
    [SerializeField] private Vector3 baseScale = Vector3.one;
    [SerializeField] private bool updateObjectScale = false;
    [SerializeField] private Collider col;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float destroyCountdown = 2;
    [SerializeField] private DissolveProp dissolveFX;

    private bool isAbsorbed = false;
    private Transform absorber;

    private void Update()
    {
        if (updateObjectScale) MatchObjectScaleToSize();

        if (isAbsorbed)
        {
            transform.position = Vector3.Lerp(transform.position, absorber.position, Time.deltaTime * 20);
        }
    }

    public void Absorbed(Transform absorberTransform)
    {
        if (isAbsorbed) return;

        col.enabled = false;
        if (rb != null) rb.isKinematic = true;
        isAbsorbed = true;

        absorber = absorberTransform;
        EntitySpawner.Instance.EntityDestroyed(entityName, size);
        StartCoroutine(CountdownToDestroy(gameObject));
    }

    public void MatchObjectScaleToSize()
    {
        transform.localScale = baseScale * size;
    }

    public void Grow(float otherSize, float otherGrowthBonus)
    {
        float multiplier = Mathf.Max(otherSize / (size * absorbableSizeMultiplier), 0.1f);
        size += otherGrowthBonus * multiplier;
        size = Mathf.Min(size, maxSize);
    }
    
    public bool CanAbsorb(float otherSize)
    {
        return size * absorbableSizeMultiplier >= otherSize;
    }

    public bool IsAboveMinSize()
    {
        return size > minSize;
    }

    public void TakeDamage(float amount)
    {
        size = Mathf.Max(size - amount, minSize);
    }

    public bool isLastLife()
    {
        return size == minSize;
    }

    private IEnumerator CountdownToDestroy(GameObject obj)
    {
        if (dissolveFX != null) dissolveFX.Dissolve = true;
        yield return new WaitForSeconds(destroyCountdown);
        Destroy(obj);
    }
}
