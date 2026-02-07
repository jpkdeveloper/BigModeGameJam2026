using BoingKit;
using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.VFX;

public class PlayerController : MonoBehaviour
{
    public bool consumeSizeForTrail = true;
    public bool canDie = true;
    public bool canTakeDamage = true;
    public bool ateAdventurer = false;
    public bool alwaysEnableTrail = false;

    [Header("Player Components")]
    [SerializeField] private RbMovementController movementController;
    [SerializeField] private Entity slimeEntity;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GameObject trailObj;
    [SerializeField] private Transform slimeCenter;
    [SerializeField] private BoingEffector constantBoing;
    [SerializeField] private GameObject sunglasses;
    [SerializeField] private GameObject model;

    [Header("Other Components")]
    [SerializeField] private Transform cam;
    [SerializeField] private GameObject hitFX;
    [SerializeField] private GameObject deathFX;
    [SerializeField] private GameObject speedLines;
    [SerializeField] private VisualEffect starTrail;

    [Header("Movement Attributes")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float trailMoveSpeed;
    [SerializeField] private float moveAccel = 30;
    [SerializeField] private float trailMoveAccel = 15;
    [SerializeField] private float trailSizeDrainRate = 0.1f;

    public bool IsAlive = true;
    public Action OnDeath;

    private int numConsecutivePickup = 0;
    private float consecutivePickupTimer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AudioManager.Instance.StartEvent(AudioManager.AudioType.SFX, "event:/SFX/slime_movement", 0.5f, "slime_move");
        AudioManager.Instance.AttachEventToObject(AudioManager.AudioType.SFX, "slime_move", gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsAlive) return;

        if (consecutivePickupTimer > 0) consecutivePickupTimer -= Time.deltaTime;

        if (alwaysEnableTrail || (InputManager.Instance.GetTrailInput() && slimeEntity.IsAboveMinSize()))
        {
            movementController.speed = trailMoveSpeed + slimeEntity.size;
            movementController.acceleration = trailMoveAccel + slimeEntity.size / 2f;
            if (consumeSizeForTrail) slimeEntity.TakeDamage(trailSizeDrainRate * Time.deltaTime);
            if (!trailObj.activeSelf && movementController.IsGrounded())
            {
                trailObj.SetActive(true);
                sunglasses.SetActive(true);
                speedLines.SetActive(true);
            }

            AudioManager.Instance.SetEventParameter(AudioManager.AudioType.SFX, "slime_move", "trail", (slimeEntity.size - slimeEntity.minSize < 0.2f) ? 1 : 0.2f);
        }
        else
        {
            movementController.speed = moveSpeed + slimeEntity.size / 2f;
            movementController.acceleration = moveAccel + slimeEntity.size;
            if (trailObj.activeSelf)
            {
                trailObj.SetActive(false);
                sunglasses.SetActive(false);
                speedLines.SetActive(false);
            }

            AudioManager.Instance.SetEventParameter(AudioManager.AudioType.SFX, "slime_move", "trail", 0);
        }

        AudioManager.Instance.SetEventPause(AudioManager.AudioType.SFX, "slime_move", !(rb.linearVelocity.magnitude > 0.1f && movementController.IsGrounded()));
        AudioManager.Instance.SetEventVolume(AudioManager.AudioType.SFX, "slime_move", Mathf.Min(0.3f, rb.linearVelocity.magnitude / 8));

        UpdateConstantBoingEffectorRadiusWithSize();
    }

    private void FixedUpdate()
    {
        if (!IsAlive) return;

        Move();
    }

    private void OnTriggerEnter(Collider other)
    {
        Entity otherEntity = other.gameObject.GetComponent<Entity>();
        if (otherEntity != null)
        {
            if (slimeEntity.CanAbsorb(otherEntity.size))
            {
                starTrail.SendEvent("OnPlay");
                otherEntity.Absorbed(slimeCenter);
                slimeEntity.Grow(otherEntity.size, otherEntity.baseGrowthBonus);

                // Audio stuff
                if (consecutivePickupTimer <= 0) numConsecutivePickup = 0;
                AudioManager.Instance.PlayOneShotWithParameter("event:/SFX/pickup", "consecutive", Mathf.Min(6, numConsecutivePickup), transform.position);
                numConsecutivePickup += 1;
                consecutivePickupTimer = 1;

                if (other.tag == "Adventurer")
                {
                    ateAdventurer = true;
                }
                return;
            }
        }
    }

    public void TakeDamage(float amount, Vector3 damagerPos)
    {
        if (!IsAlive || !canTakeDamage) return;

        Vector3 damagerDir = damagerPos - transform.position;
        Vector3 splatterPos = slimeCenter.position + damagerDir.normalized * slimeEntity.size;

        GameObject hitSplatterFX = Instantiate(hitFX, splatterPos, Quaternion.identity);
        hitSplatterFX.transform.localScale = Vector3.one * slimeEntity.size;
        hitSplatterFX.GetComponent<SlimeHit>().Play(slimeEntity.size);

        AudioManager.Instance.PlayOneShot("event:/SFX/slime_hit", splatterPos);

        if (slimeEntity.isLastLife() && canDie)
        {
            Dead();
            return;
        }

        slimeEntity.TakeDamage(amount);
        Debug.Log("Took " + amount + " damage");
    }

    private void Move()
    {
        Vector3 forward = cam.forward.ProjectOntoPlane(Vector3.up).normalized;
        Vector3 right = cam.right.ProjectOntoPlane(Vector3.up).normalized;

        Vector3 direction = InputManager.Instance.GetMovementInput().x * right + InputManager.Instance.GetMovementInput().y * forward;

        if (direction != Vector3.zero)
        {
            movementController.MoveWithRotation(
                direction,
                Quaternion.LookRotation(direction),
                false
            );
        }
        else
        {
            movementController.Move(direction, false);
        }
    }

    private void UpdateConstantBoingEffectorRadiusWithSize()
    {
        constantBoing.Radius = 0.25f * slimeEntity.size;
    }

    private void Dead()
    {
        IsAlive = false;
        OnDeath?.Invoke();
        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;

        slimeEntity.enabled = false;
        GameObject deathFx = Instantiate(hitFX, slimeCenter.position, Quaternion.identity);
        deathFx.GetComponent<SlimeHit>().Play(slimeEntity.size);

        StartCoroutine(Flatten(1.5f));

        Debug.Log("Died");
    }

    private IEnumerator Flatten(float duration)
    {
        float timer = 0;
        while (timer < duration)
        {
            transform.localScale = Vector3.Lerp(slimeEntity.size * Vector3.one, new Vector3(1, 0.1f, 1), timer / duration);

            timer += Time.deltaTime;
            yield return null;
        }

        model.SetActive(false);
    }
}
