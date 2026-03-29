using UnityEngine;

/// <summary>Third-person orbit: mouse steers yaw/pitch, scroll zooms. WASD moves relative to this camera.</summary>
public class ThirdPersonOrbitCamera : MonoBehaviour
{
    public static ThirdPersonOrbitCamera Instance { get; private set; }
    public Transform Target;

    /// <summary>The world-space point the camera orbits around (player chest level).</summary>
    public Vector3 PivotPoint
    {
        get
        {
            if (Target == null) return Vector3.zero;
            return Target.position + Vector3.up * pivotHeight;
        }
    }

    [SerializeField] float distance = 12f;
    [SerializeField] float minDistance = 6f;
    [SerializeField] float maxDistance = 8f; // Short distance prevents seeing over walls
    [SerializeField] float pivotHeight = 1.1f;
    [SerializeField] float minPitch = 48f;
    [SerializeField] float maxPitch = 72f;
    [SerializeField] float mouseSensitivity = 2.2f;
    [SerializeField] float zoomSpeed = 3.5f;
    [SerializeField] bool lockCursorWhenPlaying = true;

    float _yaw;
    float _pitch = 52f;
    Camera _cam;

    void Awake()
    {
        Instance = this;
        _cam = GetComponent<Camera>();
        if (_cam == null)
            _cam = gameObject.AddComponent<Camera>();
    }

    void Start()
    {
        if (lockCursorWhenPlaying)
            LockCursor();
    }

    void Update()
    {
        if (GameSession.Instance != null && GameSession.Instance.IsGameOver)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        if (GameSession.Instance != null && GameSession.Instance.IsPaused)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            LockCursor();

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            _yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            _pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }

    void LateUpdate()
    {
        ApplyCamera();
    }

    public void SnapToTarget()
    {
        ApplyCamera();
    }

    /// <summary>Places the camera horizontally behind the target's forward (XZ).</summary>
    public void AlignBehindTarget()
    {
        if (Target == null)
            return;

        Vector3 fwd = Target.forward;
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.0001f)
            fwd = Vector3.forward;
        fwd.Normalize();

        _yaw = Mathf.Atan2(-fwd.x, -fwd.z) * Mathf.Rad2Deg;
        _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);
    }

    void ApplyCamera()
    {
        if (Target == null)
            return;

        Vector3 pivot = Target.position + Vector3.up * pivotHeight;
        Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
        Vector3 offset = rot * (Vector3.back * distance);
        transform.position = pivot + offset;
        transform.LookAt(pivot);
    }

    static void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
