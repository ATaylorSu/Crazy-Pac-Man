using UnityEngine;

// Crazy Pac-Man - Greybox Prototype
// GitHub: https://github.com/ATaylorSu/Crazy-Pac-Man

[RequireComponent(typeof(Rigidbody))]
public class PlayerSphereController : MonoBehaviour
{
    [SerializeField] float moveForce = 34f;
    [SerializeField] float maxSpeed = 11f;

    Rigidbody _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void FixedUpdate()
    {
        if (GameSession.Instance != null && (GameSession.Instance.IsGameOver || GameSession.Instance.IsPaused))
            return;

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = GetCameraRelativeDirection(h, v);
        if (dir.sqrMagnitude < 0.0001f)
            return;
        dir.Normalize();

        _rb.AddForce(dir * moveForce, ForceMode.Force);

        var vel = _rb.velocity;
        var flat = new Vector3(vel.x, 0f, vel.z);
        if (flat.magnitude > maxSpeed)
        {
            flat = flat.normalized * maxSpeed;
            _rb.velocity = new Vector3(flat.x, vel.y, flat.z);
        }
    }

    static Vector3 GetCameraRelativeDirection(float horizontal, float vertical)
    {
        Camera cam = Camera.main;
        if (cam == null)
            return new Vector3(horizontal, 0f, vertical);

        Vector3 forward = cam.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.forward;
        forward.Normalize();

        Vector3 right = cam.transform.right;
        right.y = 0f;
        if (right.sqrMagnitude < 0.0001f)
            right = Vector3.right;
        right.Normalize();

        return right * horizontal + forward * vertical;
    }
}
