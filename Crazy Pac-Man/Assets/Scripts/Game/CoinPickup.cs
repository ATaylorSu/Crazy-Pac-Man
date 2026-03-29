using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] int value = 10;
    [SerializeField] float pulseSpeed = 3f;
    [SerializeField] float pulseAmount = 0.08f;

    Vector3 _baseScale;

    void Awake()
    {
        _baseScale = transform.localScale;
    }

    void Update()
    {
        if (GameSession.Instance != null && GameSession.Instance.IsGameOver)
            return;
        float s = 1f + pulseAmount * Mathf.Sin(Time.time * pulseSpeed);
        transform.localScale = _baseScale * s;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        if (GameSession.Instance == null || GameSession.Instance.IsGameOver)
            return;
        GameSession.Instance.AddScore(value);
        GameSession.Instance.RegisterCoinCollected();
        Destroy(gameObject);
    }
}
