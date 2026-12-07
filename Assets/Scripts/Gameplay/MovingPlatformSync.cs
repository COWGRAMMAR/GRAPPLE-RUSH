using UnityEngine;

/// <summary>
/// Mengumpulkan permintaan sinkronisasi dari Moving Platform dan menjalankan satu Physics.SyncTransforms per frame.
/// </summary>
[DefaultExecutionOrder(-50)]
public sealed class MovingPlatformSync : MonoBehaviour
{
    private static MovingPlatformSync _instance;
    private bool _hasPendingSync;

    /// <summary>Menandai ada platform bergerak yang collider-nya perlu disinkronkan frame ini.</summary>
    public static void RequestSync()
    {
        if (_instance != null)
        {
            _instance._hasPendingSync = true;
        }
    }

    /// <summary>Menetapkan instance tunggal dan menolak komponen duplikat.</summary>
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Debug.LogWarning("MovingPlatformSync sudah ada di scene. Hapus komponen duplikatnya.", this);
            Destroy(this);
            return;
        }

        _instance = this;
    }

    /// <summary>Membersihkan referensi statis saat komponen dihancurkan.</summary>
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    /// <summary>Menyinkronkan physics sekali per frame hanya jika ada permintaan dari platform.</summary>
    private void Update()
    {
        if (_instance != this || !_hasPendingSync)
        {
            return;
        }

        _hasPendingSync = false;
        Physics.SyncTransforms();
    }
}
