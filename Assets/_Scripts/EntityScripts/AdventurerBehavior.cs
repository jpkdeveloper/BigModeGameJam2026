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

    [SerializeField] private float recoverDuration = 1.15f;
    [SerializeField] private float slipDuration = 0.3f;

    private bool inRagDollState = false;
    private bool isRecovered = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.keepAnimatorStateOnDisable = true;

        creature.OnSlip += () => { 
            rb.linearVelocity = Vector3.zero;
            anim.SetTrigger("Slipped");
            isRecovered = false;
            StartCoroutine(StartRagdollAfterDelay(slipDuration));
        };

        creature.OnRecover += () =>
        {
            SetRagdollState(false);
            anim.Play("Recover");
            StartCoroutine(StartRecovery());
        };

        SetRagdollState(inRagDollState);
    }

    void FixedUpdate()
    {
        if (!isRecovered) return;

        anim.SetFloat("Speed", rb.linearVelocity.magnitude / rbMovementController.speed);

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

    private IEnumerator StartRecovery()
    {
        yield return new WaitForSeconds(recoverDuration);
        isRecovered = true;
    }
}
