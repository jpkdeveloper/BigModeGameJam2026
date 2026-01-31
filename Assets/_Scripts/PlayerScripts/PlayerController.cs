using Unity.Cinemachine;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private RbMovementController movementController;
    [SerializeField] private Transform cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        Move();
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
