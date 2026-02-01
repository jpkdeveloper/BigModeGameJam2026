using System;
using UnityEngine;

public class Trigger : MonoBehaviour
{
    public event Action OnTrigger;
    public bool IsTriggered = false;

    [SerializeField] private bool allowMultipleTrigger;

    [SerializeField] private string rootName;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.isTrigger && (other.name == rootName || other.transform.root.name == rootName))
        {
            if (allowMultipleTrigger || !IsTriggered)
            {
                IsTriggered = true;
                OnTrigger?.Invoke();
            }
        }
    }

    public void Reset()
    {
        IsTriggered = false;
    }
}