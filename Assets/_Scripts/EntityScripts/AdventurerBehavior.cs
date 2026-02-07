using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdventurerBehavior : MonoBehaviour
{
    public Transform target;
    public bool enableBehavior = true;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider col;
    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Creature creature;
    [SerializeField] private Entity adventurerEntity;
    [SerializeField] private Animator anim;
    [SerializeField] private AnimatorEvents animEvents;
    [SerializeField] private LayerMask largeEnvLayer;
    
    private Entity playerEntity;

    [Header("Slipping Attributes")]
    [SerializeField] private float recoverDuration = 1.15f;
    [SerializeField] private float slipDuration = 0.3f;
    [SerializeField] private SkinnedMeshRenderer body;
    [SerializeField] private Material normalFace;
    [SerializeField] private Material dazedFace;
    [SerializeField] private Material startleFace;
    [SerializeField] private List<GameObject> dazeEyes;

    [Header("Other Behavior Attributes")]
    [SerializeField] private float attackRange;
    [SerializeField] private float attackCooldown = 2;
    [SerializeField] private float ChangeDirectionCooldown = 5;
    [SerializeField] private float startleRange = 5;

    private bool isDead = false;
    private bool inRagDollState = false;
    private bool isRecovered = true;
    private bool isFleeing = false;
    private bool shouldFlee = false;
    private bool isStartled = false;
    private bool isAttacking = false;
    private float attackTimer = 0;

    private Vector3 randomMovementDir = Vector3.zero;
    private bool adjustToRight = true;
    private float randomMovementDirTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = target.GetComponent<Entity>();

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
        animEvents.DoneStartledAction += DoneStartled;

        adventurerEntity.OnAbsorbed += Dead;

        SetRagdollState(inRagDollState);
    }

    private void Update()
    {
        if (attackTimer > 0) attackTimer -= Time.deltaTime;

        randomMovementDirTimer += Time.deltaTime;

        if (playerEntity != null && playerEntity.size - playerEntity.absorbableSizeDifference >= adventurerEntity.size) shouldFlee = true;
    }

    void FixedUpdate()
    {
        if (isDead) return;

        anim.SetFloat("Speed", rb.linearVelocity.magnitude / rbMovementController.speed);

        DoBehavior();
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

            rb.isKinematic = isRagdoll;
        }

        inRagDollState = isRagdoll;

        if (isRagdoll)
        {
            // Audio
            AudioManager.Instance.PlayOneShot("event:/SFX/adven_slip", transform.position);
        }
    }

    private void DoBehavior()
    {
        if (!enableBehavior || !isRecovered) return;

        float targetDist = target.GetComponent<Entity>().size + col.bounds.extents.z + attackRange;

        Vector3 dir = target.transform.position - transform.position;
        dir.y = 0;

        if (isAttacking || isStartled)
        {
            // Only rotate if currently attacking and allow rotation
            if (animEvents.canRotateDuringAnim)
            {
                rbMovementController.Rotate(Quaternion.LookRotation(dir));
            }

            // Simulate attack root motion
            Vector3 targetVel = new Vector3(animEvents.animDeltaPosition.x * 100, rb.linearVelocity.y, animEvents.animDeltaPosition.z * 100);
            rbMovementController.Accelerate(targetVel);

            randomMovementDirTimer = ChangeDirectionCooldown + 1;    // reset random movement dir next time
        }
        else {
            float fleeDist = target.GetComponent<Entity>().size + startleRange;
            Vector3 myPos = transform.position;
            myPos.y = 0;
            Vector3 targetPos = target.position;
            targetPos.y = 0;
            if (!isFleeing && shouldFlee && Vector3.Distance(myPos, targetPos) < fleeDist)
            {
                // If not already fleeing/startled, and should be fleeing, and close enough, start startle
                Startled();
            }
            else if (!isFleeing && Vector3.Distance(myPos, targetPos) < targetDist && attackTimer <= 0)
            {
                // If can attack and close enough, attack
                Attack();
                attackTimer = attackCooldown;
            }
            else {
                // Default dir is chasing player
                Vector3 chosenDir = dir;
                if (isFleeing || attackTimer > 0)
                {
                    // If is fleeing or cannot attack, run in random direction.
                    if (randomMovementDir == Vector3.zero || randomMovementDirTimer > ChangeDirectionCooldown)
                    {
                        float angle = Random.Range(-90, 90);
                        Quaternion angleRotation = Quaternion.AngleAxis(angle, Vector3.up);

                        randomMovementDir = angleRotation * -dir;
                        randomMovementDirTimer = 0;
                        adjustToRight = !adjustToRight;
                    }
                    chosenDir = randomMovementDir;
                }

                float adjustAngle = 10;
                int iter = 0;
                while (Physics.BoxCast(col.bounds.center, col.bounds.extents, chosenDir, Quaternion.identity, 2, largeEnvLayer))
                {
                    chosenDir = AdjustedDirection(chosenDir, adjustAngle, adjustToRight);
                    adjustAngle = Mathf.Min(360, adjustAngle + 5);
                    iter += 1;

                    if (iter > 10) break;
                }

                randomMovementDir = chosenDir; // Keep adjusted direction

                rbMovementController.MoveWithRotation(chosenDir.normalized, Quaternion.LookRotation(chosenDir), false);

            }
        }
    }

    private void Attack()
    {
        if (isAttacking) return;

        isAttacking = true;
        anim.SetTrigger("Attack");

        // Audio
        AudioManager.Instance.PlayOneShot("event:/SFX/adven_swing", transform.position);
    }

    private void DoneAttack()
    {
        isAttacking = false;
    }

    private void Startled()
    {
        if (isStartled) return;

        isStartled = true;
        anim.SetTrigger("Startled");

        // Audio
        AudioManager.Instance.PlayOneShot("event:/SFX/adven_spotted", transform.position, 10);
    }

    private void DoneStartled()
    {
        isStartled = false;
        isFleeing = true;
    }

    private Vector3 AdjustedDirection(Vector3 currDir, float adjustAngle = 20, bool turnRight=true)
    {
        Quaternion angleRotation = Quaternion.AngleAxis(adjustAngle, Vector3.up);
        return angleRotation * currDir;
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
        mats[0] = isFleeing || isStartled ? startleFace : normalFace;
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
        DoneStartled();

        // Audio
        AudioManager.Instance.PlayOneShot("event:/SFX/adven_death", transform.position);
    }

    private void DisableAllColliders()
    {
        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }
    }
}
