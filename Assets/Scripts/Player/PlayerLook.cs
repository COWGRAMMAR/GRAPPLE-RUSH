using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Mengatur rotasi pandang FPS dengan mouse dan penguncian kursor selama gameplay.
/// </summary>
public class PlayerLook : MonoBehaviour
{
    [Header("Referensi Input")]
    [SerializeField] private InputActionReference lookAction;

    [Header("Referensi Kamera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Look")]
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float verticalLookMin = -89f;
    [SerializeField] private float verticalLookMax = 89f;

    [Header("Cursor")]
    [SerializeField] private bool lockCursorOnStart = true;

    private float _pitch;
    private bool _cursorLocked;

    /// <summary>
    /// Menyiapkan referensi kamera dan nilai pitch awal dari rotasi kamera.
    /// </summary>
    private void Awake()
    {
        if (cameraTransform == null)
        {
            Camera childCamera = GetComponentInChildren<Camera>();
            if (childCamera != null)
            {
                cameraTransform = childCamera.transform;
            }
        }

        if (cameraTransform == null)
        {
            _pitch = 0f;
            return;
        }

        _pitch = cameraTransform.localEulerAngles.x;
        if (_pitch > 180f)
        {
            _pitch -= 360f;
        }

        _pitch = Mathf.Clamp(_pitch, verticalLookMin, verticalLookMax);
        cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    /// <summary>
    /// Mengaktifkan input look saat komponen aktif.
    /// </summary>
    private void OnEnable()
    {
        if (lookAction != null && lookAction.action != null)
        {
            lookAction.action.Enable();
        }
    }

    /// <summary>
    /// Menonaktifkan input look saat komponen nonaktif.
    /// </summary>
    private void OnDisable()
    {
        if (lookAction != null && lookAction.action != null)
        {
            lookAction.action.Disable();
        }
    }

    /// <summary>
    /// Mengunci kursor saat awal jika diaktifkan.
    /// </summary>
    private void Start()
    {
        if (lockCursorOnStart && CanLockCursor())
        {
            LockCursor();
        }
    }

    /// <summary>
    /// Memproses input kursor dan rotasi pandang setiap frame.
    /// </summary>
    private void Update()
    {
        HandleCursorInput();

        if (!_cursorLocked)
        {
            return;
        }

        Vector2 lookDelta = Vector2.zero;
        if (lookAction != null && lookAction.action != null)
        {
            lookDelta = lookAction.action.ReadValue<Vector2>();
        }

        transform.Rotate(Vector3.up * (lookDelta.x * mouseSensitivity), Space.Self);

        if (cameraTransform == null)
        {
            return;
        }

        _pitch -= lookDelta.y * mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, verticalLookMin, verticalLookMax);
        cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }

    /// <summary>
    /// Menangani tombol Escape dan klik kiri untuk mengubah status kursor.
    /// </summary>
    private void HandleCursorInput()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            UnlockCursor();
        }

        if (!_cursorLocked && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && CanLockCursor())
        {
            LockCursor();
        }
    }

    /// <summary>
    /// Mengunci dan menyembunyikan kursor untuk mode gameplay.
    /// </summary>
    private void LockCursor()
    {
        if (!CanLockCursor())
        {
            UnlockCursor();
            return;
        }

        _cursorLocked = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// Membuka kunci dan menampilkan kursor saat keluar dari mode gameplay.
    /// </summary>
    private void UnlockCursor()
    {
        _cursorLocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>
    /// Menyesuaikan status kursor saat fokus aplikasi berubah.
    /// </summary>
    /// <param name="hasFocus">Status fokus aplikasi saat ini.</param>
    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            if (CanLockCursor()) LockCursor();
            else UnlockCursor();
            return;
        }

        UnlockCursor();
    }

    /// <summary>
    /// Membuka kursor saat aplikasi dipause agar input tidak terkunci.
    /// </summary>
    /// <param name="pauseStatus">Status pause aplikasi saat ini.</param>
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            UnlockCursor();
        }
    }

    /// <summary>
    /// Mengecek apakah kursor boleh dikunci untuk mode gameplay.
    /// </summary>
    private bool CanLockCursor()
    {
        return GameManager.Instance == null ||
               GameManager.Instance.State == GameState.WaitingForStart ||
               GameManager.Instance.State == GameState.Playing;
    }
}