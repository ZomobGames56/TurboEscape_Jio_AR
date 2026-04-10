using UnityEngine;

public class PoliceAI : MonoBehaviour
{
    [SerializeField] private Transform target; // The target to follow (e.g., player)
    [SerializeField] private float moveSpeed = 5f; // Speed of forward movement
    [SerializeField] private float rotationSpeed = 180f; // Degrees per second
    [SerializeField] private float driftFactor = 0.5f; // Factor for drift effect
    [SerializeField] private Transform carVisual; // The child car visual
    [SerializeField] private int targetAngle;
    [SerializeField] private int maxRotationAngle;
    void FixedUpdate()
    {
        // Calculate direction to target
        Vector3 direction = target.position - transform.position;
        direction.y = 0; // Assuming we're on a plane, ignore y difference
        if (direction == Vector3.zero) return; // Avoid invalid operations

        // Calculate desired rotation
        Quaternion desiredRotation = Quaternion.LookRotation(direction);

        // Rotate towards target
        transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, rotationSpeed * Time.fixedDeltaTime);

        // Move forward
        transform.Translate(transform.forward * moveSpeed * Time.fixedDeltaTime, Space.World);

        // Calculate signed angle for drift effect
        float signedAngle = Vector3.SignedAngle(transform.forward, direction.normalized, Vector3.up);

        // Apply drift rotation to car visual
        if (carVisual != null)
        {
            Vector3 directionToTarget = (target.position - transform.position).normalized;
            float dotProduct = Vector3.Dot(this.transform.right, directionToTarget);
            RotateSmoothly(dotProduct);
        }
    }
    void RotateSmoothly(float input)
    {
        if (input > .1)
            targetAngle = maxRotationAngle;  // Rotate to +15 degrees
        else if (input < -.1)
            targetAngle = -maxRotationAngle; // Rotate to -15 degrees
        else
            targetAngle = 0; // Return to center smoothly

        // Smoothly interpolate local Y-axis rotation
        float newAngle = Mathf.LerpAngle(carVisual.transform.localEulerAngles.y, targetAngle, Time.deltaTime * rotationSpeed);

        // Convert to local Quaternion
        Quaternion targetRotation = Quaternion.Euler(0, newAngle, 0);

        // Apply rotation locally
        carVisual.transform.localRotation = Quaternion.Slerp(carVisual.transform.localRotation, targetRotation, Time.deltaTime * 5f);
    }
}