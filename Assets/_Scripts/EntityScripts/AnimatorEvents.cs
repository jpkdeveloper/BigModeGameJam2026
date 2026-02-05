using System;
using UnityEngine;

public class AnimatorEvents : MonoBehaviour
{
    public Action DoneAttackAction;
    public Action EnableWeaponAction;
    public Action DisableWeaponAction;

    public bool canRotateDuringAttack = false;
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

    public void EnableAttackRotate()
    {
        canRotateDuringAttack = true;
    }

    public void DisableAttackRotate()
    {
        canRotateDuringAttack = false;
    }

    public void EnableWeaponCollider()
    {
        EnableWeaponAction?.Invoke();
    }

    public void DisableWeaponCollider()
    {
        DisableWeaponAction?.Invoke();
    }
}
