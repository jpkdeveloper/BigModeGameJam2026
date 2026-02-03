using UnityEngine;

public class AdventurerBehavior : MonoBehaviour
{
    public Transform player;

    [SerializeField] private Rigidbody rb;
    [SerializeField] private RbMovementController rbMovementController;
    [SerializeField] private Creature creature;
    [SerializeField] private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        creature.OnSlip += () => { 
            rb.linearVelocity = Vector3.zero;
            anim.SetBool("Slipped", true);
        };
    }

    void FixedUpdate()
    {
        if (creature.IsKnockedOut()) return;

        if (anim.GetBool("Slipped")) anim.SetBool("Slipped", false);

        Vector3 dir = player.transform.position - transform.position;
        dir.y = 0;
        rbMovementController.MoveWithRotation(dir.normalized, Quaternion.LookRotation(dir));
    }
}
