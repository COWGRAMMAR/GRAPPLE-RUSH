using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Daftar kemungkinan state permainan.</summary>
public enum GameState { WaitingForStart, Playing, Finished }

/// <summary>Aksi yang dijalankan setelah pemain mencapai finish.</summary>
public enum PostFinishAction { AutoRestart, ShowFinishScreen, ReturnToMainMenu, None }

/// <summary>Mengatur alur permainan: mulai, hitung waktu, finish, dan restart.</summary>
public class GameManager : MonoBehaviour
{
    [Header("Konfigurasi Finish")]
    [SerializeField] private PostFinishAction postFinishAction = PostFinishAction.AutoRestart;
    [SerializeField] private float restartDelay = 1f;

    [Header("Referensi")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private CheckpointManager checkpointManager;
    [SerializeField] private UIManager uiManager;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    /// <summary>Instance tunggal GameManager yang dipakai seluruh sistem permainan.</summary>
    public static GameManager Instance { get; private set; }

    /// <summary>State permainan saat ini.</summary>
    public GameState State { get; private set; }

    private PlayerMovement _playerMovement;
    private PlayerLook _playerLook;
    private GrappleController _grapple;
    private bool _restarting;

    /// <summary>Menyiapkan singleton dan menyimpan referensi komponen pemain.</summary>
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Lebih dari satu GameManager di scene; yang pertama dipakai.", this);
            return;
        }

        Instance = this;

        if (player == null)
        {
            PlayerMovement found = FindAnyObjectByType<PlayerMovement>();
            if (found != null) player = found.transform;
        }

        if (player != null)
        {
            _playerMovement = player.GetComponent<PlayerMovement>();
            _playerLook = player.GetComponent<PlayerLook>();
            _grapple = player.GetComponent<GrappleController>();
        }

        if (timerManager == null) timerManager = FindAnyObjectByType<TimerManager>();
        if (checkpointManager == null) checkpointManager = FindAnyObjectByType<CheckpointManager>();
        if (uiManager == null) uiManager = FindAnyObjectByType<UIManager>();
    }

    /// <summary>Menyiapkan kondisi awal permainan: pemain aktif, timer nol, menunggu start.</summary>
    private void Start()
    {
        Time.timeScale = 1f;
        SetGameplayCursor(true);
        SetPlayerControl(true);
        timerManager?.ResetTimer();
        State = GameState.WaitingForStart;
    }

    /// <summary>Memulai permainan dari garis start jika masih menunggu start.</summary>
    public void StartGame()
    {
        if (State != GameState.WaitingForStart) return;

        timerManager?.StartTimer();
        State = GameState.Playing;
    }

    /// <summary>Mengakhiri permainan, menghentikan timer, dan menjalankan aksi pasca-finish.</summary>
    public void FinishGame()
    {
        if (State != GameState.Playing) return;

        State = GameState.Finished;
        timerManager?.StopTimer();
        if (timerManager != null) Debug.Log($"[GameManager] Waktu akhir: {timerManager.ElapsedTime:F2} s");
        SetPlayerControl(false);
        SetGameplayCursor(false);

        switch (postFinishAction)
        {
            case PostFinishAction.AutoRestart:
                if (!_restarting) StartCoroutine(RestartRoutine());
                break;
            case PostFinishAction.ShowFinishScreen:
                if (uiManager != null) uiManager.ShowWin();
                break;
            case PostFinishAction.ReturnToMainMenu:
                LoadMainMenu();
                break;
            default:
                Debug.LogWarning($"[GameManager] PostFinishAction '{postFinishAction}' belum diimplementasikan.");
                break;
        }
    }

    /// <summary>Menunggu jeda lalu mengembalikan permainan ke kondisi awal.</summary>
    private IEnumerator RestartRoutine()
    {
        _restarting = true;
        yield return new WaitForSeconds(restartDelay);
        ResetToStart();
        _restarting = false;
    }

    /// <summary>Mengembalikan pemain ke spawn point, mereset timer, checkpoint, dan kontrol.</summary>
    private void ResetToStart()
    {
        if (player != null && spawnPoint != null)
        {
            if (checkpointManager != null)
            {
                checkpointManager.MovePlayerTo(spawnPoint.position);
            }
            else
            {
                player.position = spawnPoint.position;
            }

            player.rotation = spawnPoint.rotation;
        }
        else if (spawnPoint == null)
        {
            Debug.LogWarning("GameManager: spawnPoint belum diisi, posisi pemain tidak diubah.", this);
        }

        if (_grapple != null) _grapple.ResetState();

        checkpointManager?.ResetToInitial();
        timerManager?.ResetTimer();
        SetGameplayCursor(true);
        SetPlayerControl(true);
        State = GameState.WaitingForStart;
    }

    /// <summary>Mengaktifkan atau menonaktifkan kontrol gerak, look, dan grapple pemain.</summary>
    private void SetPlayerControl(bool active)
    {
        if (_playerMovement != null) _playerMovement.enabled = active;
        if (_playerLook != null) _playerLook.enabled = active;
        if (_grapple != null) _grapple.enabled = active;
    }

    /// <summary>Mengatur mode kursor untuk gameplay atau menu.</summary>
    private void SetGameplayCursor(bool gameplay)
    {
        Cursor.lockState = gameplay ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !gameplay;
    }

    /// <summary>Memuat ulang scene level yang sedang aktif.</summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Memuat scene main menu.</summary>
    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}