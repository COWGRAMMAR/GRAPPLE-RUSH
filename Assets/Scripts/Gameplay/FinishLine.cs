using UnityEngine;

/// <summary>Garis finish yang mengakhiri permainan saat pemain melewatinya.</summary>
public class FinishLine : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private GameManager _gameManager;

    /// <summary>Menyiapkan referensi GameManager dari inspector, singleton, atau pencarian scene.</summary>
    private void Start()
    {
        _gameManager = gameManager != null ? gameManager : GameManager.Instance != null ? GameManager.Instance : FindFirstObjectByType<GameManager>();
        if (_gameManager == null)
        {
            Debug.LogWarning("FinishLine tidak menemukan GameManager di scene.", this);
        }
    }

    /// <summary>Mengakhiri permainan sekali saat pemain menyentuh garis finish.</summary>
    private void OnTriggerEnter(Collider other)
    {
        if (_gameManager == null) return;
        if (other.GetComponentInParent<PlayerMovement>() == null) return;

        _gameManager.FinishGame();
    }
}
