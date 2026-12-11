using UnityEngine;
using UnityEngine.UI;

/// <summary>Mengatur tampilan crosshair sederhana berdasarkan status bidik grapple.</summary>
public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private Image targetImage;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color targetColor = Color.green;

    /// <summary>Menyimpan referensi Image saat komponen diinisialisasi.</summary>
    private void Awake()
    {
        if (targetImage == null)
        {
            targetImage = GetComponent<Image>();
        }
    }

    /// <summary>Menampilkan crosshair hanya selama gameplay aktif, menyembunyikannya di MainMenu dan setelah permainan selesai.</summary>
    private void Update()
    {
        if (targetImage == null)
        {
            return;
        }

        GameManager gm = GameManager.Instance;
        bool visible = gm != null && gm.State != GameState.Finished;

        if (targetImage.enabled != visible)
        {
            targetImage.enabled = visible;
        }
    }

    /// <summary>Mengubah warna crosshair sesuai apakah target grapple valid sedang dibidik.</summary>
    public void SetTargeted(bool targeted)
    {
        if (targetImage == null)
        {
            return;
        }

        targetImage.color = targeted ? targetColor : normalColor;
    }
}
