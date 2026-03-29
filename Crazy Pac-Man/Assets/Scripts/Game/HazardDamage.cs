using UnityEngine;

public class HazardDamage : MonoBehaviour
{
    [SerializeField] int damage = 1;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        if (GameSession.Instance == null)
            return;
        GameSession.Instance.TakeDamage(damage);
    }
}
