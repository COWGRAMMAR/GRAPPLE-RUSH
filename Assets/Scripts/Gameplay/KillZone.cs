using UnityEngine;

/// <summary>Memantau area berbahaya dan memicu respawn pemain ke checkpoint aktif.</summary>
public class KillZone : MonoBehaviour
{
    [SerializeField] private float respawnCooldown = 0.5f; // jeda sebelum area bisa memicu respawn lagi

    private float _nextRespawnTime;

    /// <summary>Merespawn pemain sekali per jeda cooldown, tanpa bergantung pada OnTriggerExit.</summary>
    private void OnTriggerEnter(Collider other)
    {
        if (Time.time < _nextRespawnTime) return;
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        CheckpointManager manager = CheckpointManager.Instance != null
            ? CheckpointManager.Instance
            : FindFirstObjectByType<CheckpointManager>();
        if (manager == null) return;

        _nextRespawnTime = Time.time + respawnCooldown;
        manager.Respawn();
    }
}
