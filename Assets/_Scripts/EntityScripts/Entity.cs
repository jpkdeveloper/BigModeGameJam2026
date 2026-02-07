using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public Action OnAbsorbed;

    public string entityName;
    public string spawner;
    public float size;
    public float minSize = 1;
    public float maxSize = 10;
    public float absorbableSizeDifference = 0.25f;
    public float baseGrowthBonus = 0.1f;
    public float minGrowthBonus = 0.05f;
    public float sizeToScaleMultiplier = 1;
    [SerializeField] private Transform objectPivot;
    [SerializeField] private Vector3 baseScale = Vector3.one;
    [SerializeField] private bool updateObjectScale = false;
    [SerializeField] private Collider col;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float destroyCountdown = 2;
    [SerializeField] private List<DissolveProp> dissolveFX;

    [SerializeField] private GameObject mainModel;
    [SerializeField] private GameObject dissolveModel;

    [Header("Grow Boing Attributes")]
    [SerializeField] private float boingDuration = 0.25f;
    [SerializeField] private float boingSizeAddition = 0.2f;
    private Coroutine growBoingCoroutine = null;

    private bool isAbsorbed = false;
    private Transform absorber;

    private void Update()
    {
        if (updateObjectScale && growBoingCoroutine == null) MatchObjectScaleToSize();

        if (isAbsorbed)
        {
            Vector3 targetPos = absorber.position;
            if (objectPivot != null)
            {
                Vector3 offset = transform.position - objectPivot.position;
                targetPos += offset;
            }
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 20);
        }
    }

    public void Absorbed(Transform absorberTransform)
    {
        if (isAbsorbed) return;

        OnAbsorbed?.Invoke();

        col.enabled = false;
        if (rb != null) rb.isKinematic = true;
        isAbsorbed = true;

        absorber = absorberTransform;
        EntitySpawner.Instance.EntityDestroyed(spawner, entityName, size);
        StartCoroutine(CountdownToDestroy(gameObject));
    }

    public void MatchObjectScaleToSize()
    {
        transform.localScale = baseScale * size * sizeToScaleMultiplier;
    }

    public void MatchObjectScaleToSize(float overrideSize)
    {
        transform.localScale = baseScale * overrideSize;
    }

    public void Grow(float otherSize, float otherGrowthBonus)
    {
        float multiplier = Mathf.Max(otherSize / (size - absorbableSizeDifference), 0.1f);
        size += Mathf.Max(minGrowthBonus, otherGrowthBonus * multiplier);
        size = Mathf.Min(size, maxSize);

        if (growBoingCoroutine != null)
        {
            StopCoroutine(growBoingCoroutine);
        }
        growBoingCoroutine = StartCoroutine(GrowBoing());
    }
    
    public bool CanAbsorb(float otherSize)
    {
        return size - absorbableSizeDifference >= otherSize;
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
        if (dissolveModel != null)
        {
            mainModel.SetActive(false);
            dissolveModel.SetActive(true);
        }
        foreach (DissolveProp dissolve in dissolveFX)
        {
            dissolve.Dissolve = true;
        }
        yield return new WaitForSeconds(destroyCountdown);
        Destroy(obj);
    }

    private IEnumerator GrowBoing()
    {
        float boingSize = size + Mathf.Lerp(boingSizeAddition, 0.5f, size / 10);

        float timer = 0;
        while (timer < boingDuration)
        {
            MatchObjectScaleToSize(Mathf.Lerp(size, boingSize, timer / boingDuration));
            timer += Time.deltaTime;
            yield return null;
        }

        timer = 0;
        while (timer < boingDuration)
        {
            MatchObjectScaleToSize(Mathf.Lerp(boingSize, size, timer / boingDuration));
            timer += Time.deltaTime;
            yield return null;
        }

        growBoingCoroutine = null;
    }
}
