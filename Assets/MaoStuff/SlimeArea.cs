using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(DecalProjector))]
public class SlimeArea : MonoBehaviour
{
    private float startTime;
    private float duration;

    private AnimationCurve radiusCurve;
    private AnimationCurve opacityCurve;
    private float sizeMultiplier = 1;

    private SphereCollider sphereCollider;
    private DecalProjector decal;

    public void Initialize(float duration, AnimationCurve radiusCurve, AnimationCurve opacityCurve, float sizeMultiplier)
    {
        this.radiusCurve = radiusCurve;
        this.opacityCurve = opacityCurve;
        this.duration = duration;
        this.sizeMultiplier = sizeMultiplier;
        startTime = Time.time;

        sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;

        decal = GetComponent<DecalProjector>();
    }

    void Update()
    {
        float t = (Time.time - startTime) / duration;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        // Update radius
        float radius = radiusCurve.Evaluate(t) * sizeMultiplier;
        sphereCollider.radius = Mathf.Max(radius - 0.2f, 0);
        decal.size = new Vector3(radius * 2f, radius * 2f, decal.size.z);

        float alpha = opacityCurve.Evaluate(t);
        decal.fadeFactor = alpha;
    }

    private void OnTriggerStay(Collider other)
    {
        Creature creature = other.GetComponent<Creature>();
        if (creature != null)
        {
            creature.Slip();
        }
    }

    void OnDrawGizmos()
    {
        var col = sphereCollider != null ? sphereCollider : GetComponent<SphereCollider>();
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.TransformPoint(col.center), col.radius);
    }
}
