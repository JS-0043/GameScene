using UnityEngine;
using UnityEngine.UI;

public class CameraControl : MonoBehaviour
{
    [Header("Target")]
    public Transform target;  // Used as third-person reference

    [Header("Offsets")]
    public Vector3 thirdPersonOffset = new Vector3(0, 1.8f, -4f);
    public Vector3 firstPersonOffset = new Vector3(0, 1.8f, 0f);

    [Header("Smoothing")]
    public float smoothTime = 0.1f;
    private Vector3 velocity;

    [Header("UI")]
    [Tooltip("Drag in your POV-toggle Button here")]
    public Button togglePOVButton;

    public bool IsThird = true;

    void Start()
    {
        if (togglePOVButton != null)
            togglePOVButton.onClick.AddListener(TogglePerspective);
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (IsThird)
        {
            // 3rd-person: follow the target's transform + offset
            Vector3 desiredPos = target.position + target.rotation * thirdPersonOffset;
            transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, target.rotation, Time.deltaTime * 10f);
        }
        else
        {
            // 1st-person: snap to firstPersonRef's position and rotation
            transform.position = target.position + target.rotation * firstPersonOffset;
            transform.rotation = target.rotation;
        }
    }

    public void TogglePerspective()
    {
        IsThird = !IsThird;
    }
}
