using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RbMovementController : MonoBehaviour
{
    public float speed = 5;
    public float acceleration = 30;
    public float airAcceleration = 5;
    public float slideDownSpeed = 7;
    public float slideDownAccel = 10;
    public float maxUpSpeed = 15;
    public float maxFallSpeed = 20;
    public float dashForce = 15;
    public float jumpForce = 15;
    public float rotationSpeed = 10;

    [SerializeField]
    private Rigidbody rb;
    [SerializeField]
    private GroundCheck groundCheck;

    /// <summary>
    /// Moves the player in a given direction at a given speed.
    /// </summary>
    /// <param name="dir">The direction to move the player.</param>
    /// <param name="speed">The speed to move the player.</param>
    public void Move(Vector3 dir, bool transformToLocal = true)
    {
        Vector3 step;
        if (transformToLocal)
        {
            step = transform.TransformDirection(dir);
        }
        else
        {
            step = dir;
        }

        if (groundCheck.isOnSlope && groundCheck.isGrounded)
        {
            if (groundCheck.isSlopeTooSteep)
            {
                step = Vector3.ProjectOnPlane(Vector3.down, groundCheck.slopeNormal);
                speed = slideDownSpeed;
            }
            else
            {
                step = Vector3.ProjectOnPlane(step, groundCheck.slopeNormal);
            }
        }
        Vector3 target = step.normalized * speed;
        Accelerate(target);
    }

    /// <summary>
    /// Moves the player in a given direction at a given speed and rotates towards direction.
    /// </summary>
    /// <param name="dir">The direction to move the player.</param>
    /// <param name="speed">The speed to move the player.</param>
    public void MoveWithRotation(Vector3 dir, Vector3 targetLocalEulerAngles, bool transformToLocal = true)
    {
        Vector3 step;
        if (transformToLocal)
        {
            step = transform.TransformDirection(dir);
        }
        else
        {
            step = dir;
        }

        if (groundCheck.isOnSlope && groundCheck.isGrounded)
        {
            if (groundCheck.isSlopeTooSteep)
            {
                step = Vector3.ProjectOnPlane(Vector3.down, groundCheck.slopeNormal);
                speed = slideDownSpeed;
            }
            else
            {
                step = Vector3.ProjectOnPlane(step, groundCheck.slopeNormal);
            }
        }
        Vector3 target = step.normalized * speed;
        Accelerate(target);

        if (target.magnitude > 0.1f) LerpRotate(targetLocalEulerAngles);
    }

    /// <summary>
    /// Accelerate the player to the given velocity.
    /// </summary>
    /// <param name="targetVelocity">The target velocity to move the player.</param>
    private void Accelerate(Vector3 targetVelocity)
    {
        Vector3 deltaV = targetVelocity - rb.linearVelocity;
        Vector3 accel = deltaV / Time.fixedDeltaTime;

        if (accel.sqrMagnitude > acceleration * acceleration)
            accel = groundCheck != null && groundCheck.isGrounded ? (groundCheck.isSlopeTooSteep ? accel.normalized * slideDownAccel : accel.normalized * acceleration) : accel.normalized * airAcceleration;

        float ymove = Mathf.Clamp(rb.linearVelocity.y, -maxFallSpeed, maxUpSpeed);
        if (!groundCheck.isGrounded)
        {
            accel = new Vector3(accel.x, 0, accel.z);
        }
        rb.AddForce(accel, ForceMode.Acceleration);

        if (!groundCheck.isOnSlope || !groundCheck.isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, ymove, rb.linearVelocity.z);
        }
    }

    public void Dash(Vector3 dir)
    {
        if (!groundCheck.isGrounded) return;

        rb.linearVelocity = Vector3.zero;

        dir = Vector3.ProjectOnPlane(dir, groundCheck.slopeNormal);
        rb.AddRelativeForce(dir.normalized * dashForce * rb.mass, ForceMode.Impulse);
    }

    public void Jump()
    {
        if (!groundCheck.isGrounded) return;
        AudioManager.Instance.PlayOneShotAttached("event:/SFX/Jump", gameObject, volume: 0.6f);
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce * rb.mass, ForceMode.Impulse);
    }

    public void ResetPosition(Vector3 pos)
    {
        rb.position = pos;
        rb.linearVelocity = Vector3.zero;
    }

    public bool IsGrounded()
    {
        return groundCheck.isGrounded;
    }

    public void Rotate(Vector3 localEulerAngles)
    {
        Quaternion rot = Quaternion.Euler(localEulerAngles);
        rb.MoveRotation(rot);
    }

    public void LerpRotate(Vector3 localEulerAngles)
    {
        Quaternion rot = Quaternion.Euler(localEulerAngles);
        rb.MoveRotation(Quaternion.Lerp(rb.rotation, rot, Time.deltaTime * rotationSpeed));
    }

    public float GetMovementSpeed()
    {
        return rb.linearVelocity.magnitude;
    }
}