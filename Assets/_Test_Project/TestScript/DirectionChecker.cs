using UnityEngine;

public class SmoothAngleRotation : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 5f; // Speed of smoothing
    [SerializeField] private float maxRotationAngle = 15f; // Limit for rotation

    private float targetAngle = 0f; // The desired angle

    void Update()
    {
        // Get input (-1 for left, 1 for right, 0 for no input)
        float input = Input.GetAxis("Horizontal"); // Can be replaced with other input

        // Set target rotation based on input
        if (input > 0)
            targetAngle = maxRotationAngle;  // Rotate to +15 degrees
        else if (input < 0)
            targetAngle = -maxRotationAngle; // Rotate to -15 degrees
        else
            targetAngle = 0; // Return to center smoothly

        // Smoothly interpolate rotation
        float newAngle = Mathf.LerpAngle(transform.localEulerAngles.y, targetAngle, Time.deltaTime * rotationSpeed);

        // Apply rotation
        transform.localEulerAngles = new Vector3(0, newAngle, 0);
    }
}
