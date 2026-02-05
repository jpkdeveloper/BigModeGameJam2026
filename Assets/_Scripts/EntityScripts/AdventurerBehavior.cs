using System.Collections;
using UnityEngine;

public class AdventurerBehavior : MonoBehaviour
{
    public Transform player;
    public bool enableChase = true;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Creature creature;
    [SerializeField] private Animator anim;

    private bool inRagDollState = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        creature.OnSlip += () => { 
            rb.linearVelocity = Vector3.zero;
            anim.SetBool("Slipped", true);
            //rb.AddForce(Vector3.up * rb.mass * 5, ForceMode.Impulse);
            StartCoroutine(StartRagdollAfterDelay(0.40f));
        };

        SetRagdollState(inRagDollState);
    }

    void FixedUpdate()
    {
        if (creature.IsKnockedOut()) return;

        if (anim.GetBool("Slipped")) anim.SetBool("Slipped", false);
        if (inRagDollState) SetRagdollState(false);

        if (enableChase)
        {
            Vector3 dir = player.transform.position - transform.position;
            dir.y = 0;
            rbMovementController.MoveWithRotation(dir.normalized, Quaternion.LookRotation(dir), false);
        }
    }

    public void SetRagdollState(bool isRagdoll)
    {
        // Disable the Animator when turning on the ragdoll
        anim.enabled = !isRagdoll;

        foreach (Transform child in transform)
        {
            foreach (Rigidbody rb in child.GetComponentsInChildren<Rigidbody>())
            {
                // Set rigidbodies to kinematic when animating, and non-kinematic when ragdolling
                rb.isKinematic = !isRagdoll;
            }

            foreach (Collider col in child.GetComponentsInChildren<Collider>())
            {
                col.enabled = isRagdoll;
            }

            GetComponent<Collider>().enabled = !isRagdoll;
            rb.isKinematic = isRagdoll;
        }

        inRagDollState = isRagdoll;
    }

    private IEnumerator StartRagdollAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetRagdollState(true);
    }
}
