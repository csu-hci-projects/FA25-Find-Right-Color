using UnityEngine;

public class GoalTeleport : MonoBehaviour
{
    [Header("Teleport")]
    [SerializeField] Transform targetSpawnPoint;
    [SerializeField] string playerTag = "Player";

    [Header("Ghosts Reset")]
    [SerializeField] FlyBallToPlayer[] ghosts;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (other.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        other.transform.position = targetSpawnPoint.position;
        foreach (var ghost in ghosts)
        {
            if (ghost != null)
                ghost.ResetToStart();
        }
    }
}
