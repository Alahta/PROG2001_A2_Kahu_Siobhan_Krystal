using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Tooltip("Length of a full day in seconds")]
    public float dayDuration = 120f; // e.g. 2 minutes per full cycle

    [Tooltip("Axis to rotate around (usually X for sunrise/sunset)")]
    public Vector3 rotationAxis = Vector3.right;

    private float rotationSpeed;

    void Start()
    {
        // 360 degrees / total seconds = degrees per second
        rotationSpeed = 360f / dayDuration;
    }

    void Update()
    {
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}
