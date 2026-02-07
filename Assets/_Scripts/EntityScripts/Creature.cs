using System;
using UnityEngine;

public class Creature : MonoBehaviour
{
    public Action OnSlip;
    public Action OnRecover;

    public bool canSlip = true;

    [SerializeField] private Vector2 knockOutDuration = new Vector2(5, 20);
    [SerializeField] private GameObject dazeFx;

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

        if (dazeFx && dazeFx.activeSelf)
        {
            dazeFx.transform.up = Vector3.down;
            dazeFx.transform.position = dazeFx.transform.parent.position + Vector3.up;
        }
    }

    public void Slip()
    {
        if (isKnockedOut || !canSlip) return;

        // TODO: trigger slip + knock out animation
        isKnockedOut = true;
        knockOutTimer = UnityEngine.Random.Range(knockOutDuration.x, knockOutDuration.y);
        dazeFx.SetActive(true);

        OnSlip?.Invoke();
        Debug.Log("Knocked Out");
    }

    public void Recover()
    {
        if (!isKnockedOut) return;

        OnRecover?.Invoke();
        isKnockedOut = false;
        dazeFx?.SetActive(false);

        Debug.Log("Recovered");
    }

    public bool IsKnockedOut()
    {
        return isKnockedOut;
    }
}
