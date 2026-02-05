using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private float damage = 0.2f;
    [SerializeField] private Collider col;
    [SerializeField] private GameObject boingEffector;
    [SerializeField] private AnimatorEvents animEvents;
    [SerializeField] private Creature creature;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animEvents.EnableWeaponAction += EnableCollider;
        animEvents.DisableWeaponAction += DisableCollider;

        creature.OnSlip += DisableCollider;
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
            player.TakeDamage(damage, transform.position);
        }
    }

    public void EnableCollider()
    {
        col.enabled = true;
        boingEffector.SetActive(true);
    }

    public void DisableCollider()
    {
        col.enabled = false;
        boingEffector.SetActive(false);
    }
}
