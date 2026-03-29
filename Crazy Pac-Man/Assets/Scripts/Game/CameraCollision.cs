using UnityEngine;

/// <summary>
/// Keeps the third-person camera from clipping through walls.
/// Uses a sphere cast toward the target; if blocked, pulls the camera in until it just clears the obstacle.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraCollision : MonoBehaviour
{
    [SerializeField] float radius = 0.35f;
    [SerializeField] float minDistance = 0.5f;

    void LateUpdate()
    {
        if (ThirdPersonOrbitCamera.Instance == null)
            return;

        Vector3 origin = transform.position;
        Vector3 targetPos = ThirdPersonOrbitCamera.Instance.PivotPoint;

        Vector3 dir = (targetPos - origin).normalized;
        float maxDist = Vector3.Distance(origin, targetPos);

        if (Physics.SphereCast(origin, radius, dir, out RaycastHit hit, maxDist, ~0, QueryTriggerInteraction.Ignore))
        {
            float safeDist = Mathf.Max(minDistance, hit.distance - radius * 0.5f);
            transform.position = origin + dir * safeDist;
        }
    }
}
