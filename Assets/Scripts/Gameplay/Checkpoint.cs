using UnityEngine;

/// <summary>Menandai area checkpoint dan menyimpan posisi respawn baru saat pemain masuk.</summary>
public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint; // titik respawn opsional, biasanya child Transform
    [SerializeField] private float respawnHeightOffset = 1f; // jarak bebas di atas titik respawn
    [SerializeField] private Renderer indicatorRenderer; // indikator visual opsional

    private bool _activated;
    private Color _initialColor;

    private void Awake()
    {
        _initialColor = indicatorRenderer != null ? indicatorRenderer.material.color : Color.white;

        if (CheckpointManager.Instance != null) return;

        CheckpointManager manager = FindFirstObjectByType<CheckpointManager>();
        if (manager == null)
        {
            Debug.LogWarning("Checkpoint tidak menemukan CheckpointManager di scene.", this);
        }
    }

    /// <summary>Menyimpan posisi respawn sekali saat pemain menyentuh checkpoint.</summary>
    private void OnTriggerEnter(Collider other)
    {
        if (_activated) return;

        PlayerMovement movement = other.GetComponentInParent<PlayerMovement>();
        if (movement == null) return;

        Vector3 respawnBase = respawnPoint != null ? respawnPoint.position : transform.position;
        Vector3 respawnPosition = respawnBase + Vector3.up * respawnHeightOffset;

        CheckpointManager manager = CheckpointManager.Instance != null
            ? CheckpointManager.Instance
            : FindFirstObjectByType<CheckpointManager>();
        if (manager == null) return;

        manager.SetCheckpoint(respawnPosition);
        _activated = true;

        if (indicatorRenderer != null) indicatorRenderer.material.color = Color.green;
    }

    /// <summary>Mengaktifkan kembali checkpoint dan mengembalikan warna indikator ke kondisi awal.</summary>
    public void ResetActivation()
    {
        _activated = false;

        if (indicatorRenderer != null) indicatorRenderer.material.color = _initialColor;
    }
}
