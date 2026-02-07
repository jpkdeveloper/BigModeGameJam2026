using UnityEngine;

public class BoarBehavior : MonoBehaviour
{
    public bool enableBehavior = true;

    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider col;
    [SerializeField] private Animator anim;
    [SerializeField] private AnimatorEvents animEvents;
    [SerializeField] private Entity boarEntity;
    [SerializeField] private GameObject glasses;
    [SerializeField] private LayerMask largeEnvLayer;

    [SerializeField] private float ChangeDirectionCooldown = 5;
    [SerializeField] private float inIdleDuration = 2.2f;

    private bool isDead = false;
    [SerializeField] private bool isInIdle = false;

    private Vector3 randomMovementDir = Vector3.zero;
    private bool adjustToRight = true;
    private float randomMovementDirTimer = 0;
    private float nextIdleActionTimer = 0;
    private float inIdleActionTimer = 0;

    private string boarInstanceId = "boar" + System.Guid.NewGuid();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boarEntity.OnAbsorbed += Dead;

        if (Random.Range(0, 2) == 0)
        {
            glasses.SetActive(true);
            boarEntity.baseGrowthBonus += 0.1f;
        }
        else glasses.SetActive(false);
        nextIdleActionTimer = Random.Range(5, 12);

        AudioManager.Instance.StartEvent(AudioManager.AudioType.SFX, "event:/AMB/boar_amb", 2, boarInstanceId);
        AudioManager.Instance.AttachEventToObject(AudioManager.AudioType.SFX, boarInstanceId, gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        randomMovementDirTimer += Time.deltaTime;
        if (nextIdleActionTimer > 0 && !isInIdle) nextIdleActionTimer -= Time.deltaTime;

        if (inIdleActionTimer > 0) inIdleActionTimer -= Time.deltaTime;
        if (isInIdle && inIdleActionTimer <= 0) isInIdle = false;
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        anim.SetFloat("Speed", rb.linearVelocity.magnitude / rbMovementController.speed);

        DoBehavior();
    }

    public void DoBehavior()
    {
        if (isInIdle) return;

        // If can idle, play idle
        if (nextIdleActionTimer <= 0 )
        {
            isInIdle = true;
            anim.SetTrigger("PlayIdleAction");
            nextIdleActionTimer = Random.Range(8, 12);
            inIdleActionTimer = inIdleDuration;
        }
        else
        {
            if (randomMovementDir == Vector3.zero || randomMovementDirTimer > ChangeDirectionCooldown)
            {
                float angle = Random.Range(0, 360);
                Quaternion angleRotation = Quaternion.AngleAxis(angle, Vector3.up);

                randomMovementDir = angleRotation* transform.forward * 5;
                randomMovementDirTimer = 0;
                adjustToRight = !adjustToRight;
            }

            float adjustAngle = 10;
            int iter = 0;
            while (Physics.BoxCast(col.bounds.center, col.bounds.extents, randomMovementDir, Quaternion.identity, 2, largeEnvLayer))
            {
                randomMovementDir = AdjustedDirection(randomMovementDir, adjustAngle, adjustToRight);
                adjustAngle = Mathf.Min(360, adjustAngle + 5);
                iter += 1;

                if (iter > 10) break;
            }

            rbMovementController.MoveWithRotation(randomMovementDir.normalized, Quaternion.LookRotation(randomMovementDir), false);
        }
    }

    private Vector3 AdjustedDirection(Vector3 currDir, float adjustAngle = 20, bool turnRight = true)
    {
        Quaternion angleRotation = Quaternion.AngleAxis(adjustAngle, Vector3.up);
        return angleRotation * currDir;
    }

    private void Dead()
    {
        Debug.Log("boar dead");
        isDead = true;
        rb.isKinematic = true;
        anim.enabled = false;

        // Audio
        AudioManager.Instance.PlayOneShot("event:/SFX/boar_death", transform.position);
        AudioManager.Instance.StopEvent(AudioManager.AudioType.SFX, boarInstanceId);
    }
}
