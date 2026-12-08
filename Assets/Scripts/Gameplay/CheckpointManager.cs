using UnityEngine;

/// <summary>Menyimpan titik respawn aktif dan memindahkan pemain ke titik tersebut saat respawn.</summary>
public class CheckpointManager : MonoBehaviour
{
    [SerializeField] private Transform player; // referensi opsional Player
    [SerializeField] private Vector3 initialRespawnPoint; // dipakai jika Player belum ada saat Start

    /// <summary>Instance tunggal CheckpointManager yang dipakai checkpoint dan kill zone.</summary>
    public static CheckpointManager Instance { get; private set; }

    private Transform _player;
    private Vector3 _respawnPosition;
    private Vector3 _initialRespawnPosition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Lebih dari satu CheckpointManager di scene; yang pertama dipakai.", this);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        _player = ResolvePlayer();
        _respawnPosition = _player != null ? _player.position : initialRespawnPoint;
        _initialRespawnPosition = _respawnPosition;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>Mencari Player dari referensi inspector atau komponen PlayerMovement di scene.</summary>
    private Transform ResolvePlayer()
    {
        if (player != null) return player;

        PlayerMovement movement = FindAnyObjectByType<PlayerMovement>();
        player = movement != null ? movement.transform : null;
        return player;
    }

    /// <summary>Mengganti posisi respawn dengan posisi checkpoint terakhir yang aktif.</summary>
    public void SetCheckpoint(Vector3 position)
    {
        _respawnPosition = position;
    }

    /// <summary>Mengembalikan titik respawn ke posisi awal dan mengaktifkan kembali seluruh checkpoint.</summary>
    public void ResetToInitial()
    {
        _respawnPosition = _initialRespawnPosition;

        foreach (Checkpoint checkpoint in FindObjectsByType<Checkpoint>())
        {
            checkpoint.ResetActivation();
        }
    }

    /// <summary>Memindahkan pemain ke titik respawn aktif.</summary>
    public void Respawn()
    {
        MovePlayerTo(_respawnPosition);
    }

    /// <summary>Memindahkan pemain sehingga telapak kakinya tepat berada di worldPosition, lalu mereset state movement.</summary>
    public void MovePlayerTo(Vector3 worldPosition)
    {
        Transform target = _player != null ? _player : ResolvePlayer();
        if (target == null)
        {
            Debug.LogWarning("Respawn gagal: Player tidak ditemukan.", this);
            return;
        }

        CharacterController controller = target.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;

        // Origin Player ada di tengah kapsul, jadi kaki berada setengah tinggi kapsul di bawah origin.
        float feetOffset = controller != null ? controller.height * 0.5f - controller.center.y : 0f;
        target.position = worldPosition + Vector3.up * feetOffset;

        PlayerMovement movement = target.GetComponent<PlayerMovement>();
        if (movement != null) movement.ResetState();

        GrappleController grapple = target.GetComponent<GrappleController>();
        if (grapple != null) grapple.ResetState();

        if (controller != null) controller.enabled = true;
    }
}
