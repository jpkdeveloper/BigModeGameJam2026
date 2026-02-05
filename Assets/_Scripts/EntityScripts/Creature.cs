using System;
using System.Collections;
using UnityEngine;

public class Creature : MonoBehaviour
{
    public Action OnSlip;
    public Action OnRecover;

    [SerializeField] private float knockOutDuration = 10;

    private float knockOutTimer = 0;

    private bool isKnockedOut = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (knockOutTimer > 0)
        {
            knockOutTimer -= Time.deltaTime;
        }

        if (isKnockedOut && knockOutTimer <= 0)
        {
            Recover();
        }
    }

    public void Slip()
    {
        if (isKnockedOut) return;

        // TODO: trigger slip + knock out animation
        isKnockedOut = true;
        knockOutTimer = knockOutDuration;

        OnSlip?.Invoke();
        Debug.Log("Knocked Out");
    }

    public void Recover()
    {
        if (!isKnockedOut) return;

        OnRecover?.Invoke();
        isKnockedOut = false;

        Debug.Log("Recovered");
    }

    public bool IsKnockedOut()
    {
        return isKnockedOut;
    }
}
