using UnityEngine;

/// <summary>
/// A red sphere enemy that patrols between two points.
/// Deals damage on contact with the player.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class RedEnemy : MonoBehaviour
{
    [SerializeField] float moveSpeed = 4f;
    public Vector3 patrolOffset = new Vector3(5f, 0f, 0f);

    Vector3 _startPos;
    float _t;
    bool _forward = true;

    void Start()
    {
        _startPos = transform.position;
    }

    void Update()
    {
        if (GameSession.Instance != null && GameSession.Instance.IsGameOver)
            return;

        float speed = moveSpeed * Time.deltaTime;
        _t += (_forward ? speed : -speed) / (patrolOffset.magnitude * 2f);
        _t = Mathf.Clamp01(_t);

        Vector3 target = _startPos + (_forward ? patrolOffset : -patrolOffset);
        transform.position = Vector3.MoveTowards(transform.position, target, speed);

        if (_t >= 1f) { _forward = false; }
        else if (_t <= 0f) { _forward = true; }
    }
}
