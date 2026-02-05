using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdventurerBehavior : MonoBehaviour
{
    public Transform target;
    public bool enableChase = true;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Creature creature;
    [SerializeField] private Entity adventurerEntity;
    [SerializeField] private Animator anim;
    [SerializeField] private AnimatorEvents animEvents;

    [Header("Slipping Attributes")]
    [SerializeField] private float recoverDuration = 1.15f;
    [SerializeField] private float slipDuration = 0.3f;
    [SerializeField] private SkinnedMeshRenderer body;
    [SerializeField] private Material normalFace;
    [SerializeField] private Material dazedFace;
    [SerializeField] private Material startleFace;
    [SerializeField] private List<GameObject> dazeEyes;

    [Header("Atacking Attributes")]
    [SerializeField] private float attackRange;
    [SerializeField] private float attackCooldown = 2;
    [SerializeField] private float ChangeDirectionCooldown = 5;

    private bool isDead = false;
    private bool inRagDollState = false;
    private bool isRecovered = true;
    private bool isFleeing = false;
    private bool isAttacking = false;
    private float attackTimer = 0;

    private Vector3 randomMovementDir = Vector3.zero;
    private float randomMovementDirTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.keepAnimatorStateOnDisable = true;

        creature.OnSlip += () => { 
            if (isDead) return;

            rb.linearVelocity = Vector3.zero;
            anim.SetTrigger("Slipped");
            isRecovered = false;
            DoneAttack();
            StartCoroutine(StartRagdollAfterDelay(slipDuration));
        };

        creature.OnRecover += () =>
        {
            if (isDead) return;

            SetRagdollState(false);
            anim.Play("Recover");
            StartCoroutine(StartRecovery());
        };

        animEvents.DoneAttackAction += DoneAttack;

        adventurerEntity.OnAbsorbed += Dead;

        SetRagdollState(inRagDollState);
    }

    private void Update()
    {
        if (attackTimer > 0) attackTimer -= Time.deltaTime;

        randomMovementDirTimer += Time.deltaTime;
    }

    void FixedUpdate()
    {
        if (isDead) return;

        anim.SetFloat("Speed", rb.linearVelocity.magnitude / rbMovementController.speed);

        ChaseTarget();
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
                if (rb.tag == "Weapon") continue;

                col.enabled = isRagdoll;
            }

            GetComponent<Collider>().enabled = !isRagdoll;
            rb.isKinematic = isRagdoll;
        }

        inRagDollState = isRagdoll;
    }

    private void ChaseTarget()
    {
        if (!enableChase || !isRecovered) return;

        float targetDist = target.GetComponent<Entity>().size + attackRange;

        Vector3 dir = target.transform.position - transform.position;
        dir.y = 0;

        if (isAttacking)
        {
            // Only rotate if currently attacking and allow rotation
            if (animEvents.canRotateDuringAttack)
            {
                rbMovementController.Rotate(Quaternion.LookRotation(dir));
            }

            // Simulate attack root motion
            Vector3 targetVel = new Vector3(animEvents.animDeltaPosition.x * 100, rb.linearVelocity.y, animEvents.animDeltaPosition.z * 100);
            rbMovementController.Accelerate(targetVel);
        }
        else if (Vector3.Distance(transform.position, target.position) >= targetDist && attackTimer <= 0)
        {
            // If not close enough and able to attack, chase player
            rbMovementController.MoveWithRotation(dir.normalized, Quaternion.LookRotation(dir), false);
        }
        else
        {
            // If in range, try to attack player. Otherwise, run in random direction.
            if (attackTimer <= 0)
            {
                Attack();
                attackTimer = attackCooldown;
            }
            else
            {
                if (randomMovementDir == Vector3.zero || randomMovementDirTimer > ChangeDirectionCooldown)
                {
                    float angle = Random.Range(-90, 90);
                    Quaternion angleRotation = Quaternion.AngleAxis(angle, Vector3.up);
                    Vector3 randomDir = angleRotation * -dir;

                    randomMovementDir = angleRotation * -dir;
                    randomMovementDirTimer = 0;
                }
                rbMovementController.MoveWithRotation(randomMovementDir.normalized, Quaternion.LookRotation(randomMovementDir), false);
            }
        }

    }

    private void Attack()
    {
        if (isAttacking) return;

        isAttacking = true;
        anim.SetTrigger("Attack");
        rb.linearVelocity = Vector3.zero;
    }

    private void DoneAttack()
    {
        isAttacking = false;
    }

    private IEnumerator StartRagdollAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetRagdollState(true);

        // Set face to daze
        var mats = body.materials;
        mats[0] = dazedFace;
        body.materials = mats;

        foreach (GameObject obj in dazeEyes)
        {
            obj.SetActive(true);
        }
    }

    private IEnumerator StartRecovery()
    {
        // Set face to normal or startle
        var mats = body.materials;
        mats[0] = isFleeing ? startleFace : normalFace;
        body.materials = mats;

        foreach (GameObject obj in dazeEyes)
        {
            obj.SetActive(false);
        }

        yield return new WaitForSeconds(recoverDuration);
        isRecovered = true;
    }

    private void Dead()
    {
        Debug.Log("Adventurer dead");
        isDead = true;
        rb.isKinematic = true;
        anim.enabled = false;
        DisableAllColliders();

        DoneAttack();
    }

    private void DisableAllColliders()
    {
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }
    }
}
