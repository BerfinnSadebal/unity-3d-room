using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day Settings")]
    [Tooltip("How many real-time seconds a full day takes")]
    public float dayDurationInSeconds = 120f;

    [Header("Rotation Settings")]
    [Tooltip("Starting rotation of the sun (morning)")]
    public float startAngle = -90f;

    [Tooltip("Ending rotation of the sun (next morning)")]
    public float endAngle = 270f;

    private float timePassed = 0f;

    void Start()
    {
        // Set initial sun position
        transform.rotation = Quaternion.Euler(startAngle, 0f, 0f);
    }

    void Update()
    {
        if (dayDurationInSeconds <= 0f) return;

        timePassed += Time.deltaTime;

        float t = (timePassed % dayDurationInSeconds) / dayDurationInSeconds;
        float currentAngle = Mathf.Lerp(startAngle, endAngle, t);

        transform.rotation = Quaternion.Euler(currentAngle, 0f, 0f);
    }
}
