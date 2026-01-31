using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private float damage = 0.2f;
    [SerializeField] private Collider col;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && !other.isTrigger)
        {
            player.TakeDamage(damage);
        }
    }

    public void EnableCollider()
    {
        col.enabled = true;
    }

    public void DisableCollider()
    {
        col.enabled = false;
    }
}
