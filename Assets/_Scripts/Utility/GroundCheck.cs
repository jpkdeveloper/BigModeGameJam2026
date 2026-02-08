using UnityEngine;

[ExecuteInEditMode]
public class GroundCheck : MonoBehaviour
{
    [Tooltip("Maximum distance from the ground.")]
    public float distanceThreshold = .15f;

    [Tooltip("Whether this transform is grounded now.")]
    public bool isGrounded = true;
    /// <summary>
    /// Called when the ground is touched again.
    /// </summary>
    public event System.Action Grounded;

    public bool isOnSlope = false;
    public bool isSlopeTooSteep = false;
    public Vector3 slopeNormal = new Vector3(0, 1, 0);
    public float maxSlope = 50;

    public LayerMask raycastLayers;

    public float OriginOffset = .001f;
    Vector3 RaycastOrigin => transform.position + Vector3.up * OriginOffset;
    float RaycastDistance => distanceThreshold + OriginOffset;

    void LateUpdate()
    {
        // Check if we are grounded now.
        bool isGroundedNow = Physics.Raycast(RaycastOrigin, Vector3.down, distanceThreshold * 2, raycastLayers);

        // Call event if we were in the air and we are now touching the ground.
        if (isGroundedNow && !isGrounded)
        {
            Grounded?.Invoke();
        }

        // Update isGrounded.
        isGrounded = isGroundedNow;

        isOnSlope = IsOnSlope();
        isSlopeTooSteep = IsSlopeTooSteep();
    }

    void OnDrawGizmosSelected()
    {
        // Draw a line in the Editor to show whether we are touching the ground.
        Debug.DrawLine(RaycastOrigin, RaycastOrigin + Vector3.down * RaycastDistance, isGrounded ? Color.white : Color.red);
    }

    /// <summary>
    /// Checks if the player is on a slope.
    /// </summary>
    /// <returns>true if the player is on a slope, false otherwise.</returns>
    private bool IsOnSlope()
    {
        RaycastHit hit;
        if (Physics.Raycast(RaycastOrigin, Vector3.down, out hit, distanceThreshold * 2))
        {
            slopeNormal = hit.normal;
            float currSlope = Vector3.Angle(Vector3.up, slopeNormal);
            return currSlope != 0;
        }
        else
        {
            slopeNormal = new Vector3(0, 1, 0);
        }
        return false;
    }

    /// <summary>
    /// Checks if the player is on a steep slope.
    /// </summary>
    /// <returns>true if player is on a steep slope, false otherwise.</returns>
    private bool IsSlopeTooSteep()
    {
        float currSlope = Vector3.Angle(Vector3.up, slopeNormal);
        return currSlope > maxSlope;
    }
}