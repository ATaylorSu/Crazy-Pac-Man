using UnityEngine;

public class GoalVolume : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;
        if (GameSession.Instance == null)
            return;
        GameSession.Instance.ReachGoal();
    }
}
