using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class AdventurerBehavior : MonoBehaviour
{
    public Transform player;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Creature creature;
    [SerializeField] private Animator anim;

    private bool inRagDollState = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        creature.OnSlip += () => { 
            rb.linearVelocity = Vector3.zero;
            anim.SetBool("Slipped", true);
            rb.AddForce(Vector3.up * rb.mass * 5, ForceMode.Impulse);
            StartCoroutine(StartRagdollAfterDelay(0.27f));
        };

        SetRagdollState(inRagDollState);
    }

    void FixedUpdate()
    {
        if (creature.IsKnockedOut()) return;

        if (anim.GetBool("Slipped")) anim.SetBool("Slipped", false);
        if (inRagDollState) SetRagdollState(false);

        Vector3 dir = player.transform.position - transform.position;
        dir.y = 0;
        rbMovementController.MoveWithRotation(dir.normalized, Quaternion.LookRotation(dir), false);

        Debug.Log("Creature speed is " + rb.linearVelocity.magnitude);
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
