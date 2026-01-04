using UnityEngine;

public class CameraPathMover : MonoBehaviour
{
    [Header("Waypoints")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Timing (seconds)")]
    public float duration = 5f;

    private float elapsed = 0f;

    void Start()
    {
        // Snap to the start on play
        if (startPoint != null)
        {
            transform.position = startPoint.position;
            transform.rotation = startPoint.rotation;
        }
    }

    void Update()
    {
        if (startPoint == null || endPoint == null || duration <= 0f)
            return;

        // advance our timer
        elapsed += Time.deltaTime;

        // compute normalized t in [0…1), looping back to 0 when > duration
        float t = (elapsed % duration) / duration;

        // optional: smoothstep (ease‐in‐out)
        t = t * t * (3f - 2f * t);

        // interpolate position & rotation
        transform.position = Vector3.Lerp(startPoint.position, endPoint.position, t);
        transform.rotation = Quaternion.Slerp(startPoint.rotation, endPoint.rotation, t);
    }
}
