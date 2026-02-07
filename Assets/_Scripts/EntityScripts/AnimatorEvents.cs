using System;
using UnityEngine;

public class AnimatorEvents : MonoBehaviour
{
    public Action DoneAttackAction;
    public Action DoneStartledAction;
    public Action EnableWeaponAction;
    public Action DisableWeaponAction;

    public bool canRotateDuringAnim = false;
    public Vector3 animDeltaPosition = Vector3.zero;
    public Quaternion animDeltaRotation = Quaternion.identity;

    [SerializeField] private Animator anim;

    public void OnAnimatorMove()
    {
        animDeltaPosition = anim.deltaPosition;
        animDeltaRotation = anim.deltaRotation;

        //Debug.Log("delta pos is " + anim.deltaPosition);
    }

    public void DoneAttack()
    {
        DoneAttackAction?.Invoke();
    }

    public void DoneStartled()
    {
        DoneStartledAction?.Invoke();
    }

    public void EnableAttackRotate()
    {
        canRotateDuringAnim = true;
    }

    public void DisableAttackRotate()
    {
        canRotateDuringAnim = false;
    }

    public void EnableWeaponCollider()
    {
        EnableWeaponAction?.Invoke();
    }

    public void DisableWeaponCollider()
    {
        DisableWeaponAction?.Invoke();
    }

    public void PlayFootstepSound()
    {
        AudioManager.Instance.PlayOneShot("event:/SFX/adven_movement", transform.position, 2);
    }
}
