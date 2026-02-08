using UnityEngine;

public class FrogBehavior : MonoBehaviour
{
    public bool enableBehavior = true;

    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider col;
    [SerializeField] private Animator anim;
    [SerializeField] private Entity frogEntity;
    [SerializeField] private GameObject glasses;
    [SerializeField] private LayerMask largeEnvLayer;

    [SerializeField] private float ChangeDirectionCooldown = 4;

    private bool isDead = false;
    [SerializeField] private bool isInIdle = false;

    private Vector3 randomMovementDir = Vector3.zero;
    private bool adjustToRight = true;
    private float randomMovementDirTimer = 0;
    private float nextIdleActionTimer = 0;
    private float inIdleActionTimer = 0;
    private bool isJumping = false;
    private bool isFalling = false;
    private float timerTillNextJump = 0;

    private string frogInstanceId = "frog" + System.Guid.NewGuid();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        frogEntity.OnAbsorbed += Dead;

        if (Random.Range(0, 2) == 0)
        {
            glasses.SetActive(true);
            frogEntity.baseGrowthBonus += 0.1f;
        }
        else glasses.SetActive(false);
        nextIdleActionTimer = Random.Range(5, 12);

        AudioManager.Instance.StartEvent(AudioManager.AudioType.SFX, "event:/AMB/frog_amb", 1, frogInstanceId);
        AudioManager.Instance.AttachEventToObject(AudioManager.AudioType.SFX, frogInstanceId, gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        randomMovementDirTimer += Time.deltaTime;
        if (nextIdleActionTimer > 0 && !isInIdle) nextIdleActionTimer -= Time.deltaTime;

        if (inIdleActionTimer > 0) inIdleActionTimer -= Time.deltaTime;
        if (isInIdle && inIdleActionTimer <= 0) isInIdle = false;

        if (timerTillNextJump > 0) timerTillNextJump -= Time.deltaTime;

        isFalling = rb.linearVelocity.y < 0;
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        DoBehavior();

        if (isJumping && isFalling && rbMovementController.IsGrounded())
        {
            isJumping = false;
            anim.SetTrigger("Landed");
            timerTillNextJump = 0.5f;
            AudioManager.Instance.PlayOneShot("event:/SFX/adven_movement", transform.position, 1.5f);
        }
    }

    public void DoBehavior()
    {
        if (isInIdle || isJumping) return;

        // If can idle, play idle
        if (nextIdleActionTimer <= 0)
        {
            isInIdle = true;
            nextIdleActionTimer = Random.Range(8, 12);
            inIdleActionTimer = Random.Range(1, 4);
        }
        else if (rbMovementController.IsGrounded() && timerTillNextJump <= 0)
        {
            if (randomMovementDir == Vector3.zero || randomMovementDirTimer > ChangeDirectionCooldown)
            {
                float angle = Random.Range(0, 360);
                Quaternion angleRotation = Quaternion.AngleAxis(angle, Vector3.up);

                randomMovementDir = angleRotation * transform.forward * 5;
                randomMovementDirTimer = 0;
                adjustToRight = !adjustToRight;
            }

            float adjustAngle = 10;
            int iter = 0;
            while (Physics.BoxCast(col.bounds.center + Vector3.up * 2, col.bounds.extents, randomMovementDir, Quaternion.identity, 2, largeEnvLayer))
            {
                randomMovementDir = AdjustedDirection(randomMovementDir, adjustAngle, adjustToRight);
                adjustAngle = Mathf.Min(360, adjustAngle + 5);
                iter += 1;

                if (iter > 10) break;
            }

            rbMovementController.Rotate(Quaternion.LookRotation(randomMovementDir));
            rbMovementController.JumpWithDirection(randomMovementDir);
            anim.SetTrigger("Hop");
            isJumping = true;

            // Audio
            AudioManager.Instance.PlayOneShot("event:/SFX/frog_jump", transform.position, 1.5f);
        }
    }

    private Vector3 AdjustedDirection(Vector3 currDir, float adjustAngle = 20, bool turnRight = true)
    {
        Quaternion angleRotation = Quaternion.AngleAxis(adjustAngle, Vector3.up);
        return angleRotation * currDir;
    }

    private void Dead()
    {
        Debug.Log("frog dead");
        isDead = true;
        rb.isKinematic = true;
        anim.enabled = false;

        // Audio
        AudioManager.Instance.PlayOneShot("event:/SFX/frog_death", transform.position);
        AudioManager.Instance.StopEvent(AudioManager.AudioType.SFX, frogInstanceId);
    }
}
