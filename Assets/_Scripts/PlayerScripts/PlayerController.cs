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
        movementController.MoveWithRotation(InputManager.Instance.GetMovementInputVector3(), new Vector3(transform.localEulerAngles.x, cam.localEulerAngles.y, transform.localEulerAngles.z));
    }
}
