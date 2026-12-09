using UnityEngine;

/// <summary>Menghitung waktu tempuh permainan selama state bermain aktif.</summary>
public class TimerManager : MonoBehaviour
{
    /// <summary>Total waktu yang sudah berjalan sejak timer dimulai.</summary>
    public float ElapsedTime { get; private set; }

    /// <summary>Menandakan apakah timer sedang berjalan.</summary>
    public bool IsRunning { get; private set; }

    [Tooltip("Label timer debug di pojok kiri atas. Matikan saat UI timer resmi dibuat.")]
    [SerializeField] private bool showDebugTimer = true;

    /// <summary>Memulai timer dari nol dan mengaktifkan penghitungan.</summary>
    public void StartTimer()
    {
        ElapsedTime = 0f;
        IsRunning = true;
    }

    /// <summary>Menghentikan timer dan mempertahankan waktu terakhir sebagai waktu akhir.</summary>
    public void StopTimer()
    {
        IsRunning = false;
    }

    /// <summary>Mengembalikan waktu ke nol dan memastikan timer berhenti.</summary>
    public void ResetTimer()
    {
        ElapsedTime = 0f;
        IsRunning = false;
    }

    public string GetFormattedElapsedTime()
    {
        int minutes = Mathf.FloorToInt(ElapsedTime / 60f);
        float seconds = ElapsedTime % 60f;
        return $"{minutes:00}:{seconds:00.00}";
    }

    /// <summary>Menampilkan waktu berjalan di pojok kiri atas sebagai alat uji sementara.</summary>
    private void OnGUI()
    {
        if (!showDebugTimer) return;
        GUI.Label(new Rect(10f, 10f, 320f, 24f), $"Timer: {ElapsedTime:F2} s ({(IsRunning ? "jalan" : "berhenti")})");
    }

    /// <summary>Menambah waktu berjalan setiap frame selama timer aktif.</summary>
    private void Update()
    {
        if (IsRunning)
        {
            ElapsedTime += Time.deltaTime;
        }
    }
}
