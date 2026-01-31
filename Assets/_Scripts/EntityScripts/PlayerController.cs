using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] private RbMovementController movementController;
    [SerializeField] private Entity slimeEntity;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private GameObject trailObj;
    [SerializeField] private Transform slimeCenter;

    [Header("Other Components")]
    [SerializeField] private Transform cam;

    [Header("Movement Attributes")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float trailMoveSpeed;
    [SerializeField] private float moveAccel = 30;
    [SerializeField] private float trailMoveAccel = 15;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InputManager.Instance.GetTrailInput())
        {
            Debug.Log("Got input");
            movementController.speed = trailMoveSpeed;
            movementController.acceleration = trailMoveAccel;
            if (!trailObj.activeSelf && movementController.IsGrounded()) trailObj.SetActive(true);
        }
        else
        {
            Debug.Log("No input");
            movementController.speed = moveSpeed;
            movementController.acceleration = moveAccel;
            if (trailObj.activeSelf) trailObj.SetActive(false);
        }
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void OnTriggerEnter(Collider other)
    {
        Entity otherEntity = other.gameObject.GetComponent<Entity>();
        if (otherEntity != null)
        {
            if (slimeEntity.CanAbsorb(otherEntity.getSize()))
            {
                otherEntity.Absorbed(slimeCenter);
                slimeEntity.Grow(otherEntity.getSize(), otherEntity.getGrowthBonus());
                return;
            }
        }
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
}
