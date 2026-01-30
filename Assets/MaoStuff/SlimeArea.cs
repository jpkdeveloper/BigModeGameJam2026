using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class SlimeArea : MonoBehaviour
{
    private float startTime;
    private float duration;
    private SphereCollider sphereCollider;

    public void Initialize(float radius, float duration)
    {
        this.duration = duration;
        startTime = Time.time;

        sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;
        sphereCollider.radius = radius;
    }

    void Update()
    {
        if (Time.time - startTime >= duration)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
    }

    void OnTriggerExit(Collider other)
    {
    }

    void OnDrawGizmos()
    {
        if (sphereCollider == null)
            sphereCollider = GetComponent<SphereCollider>();

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + sphereCollider.center, sphereCollider.radius);
    }
}
