using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Mengendalikan state grapple, raycast target, pull velocity, dan visual tali.</summary>
public class GrappleController : MonoBehaviour
{
    /// <summary>Status internal proses grapple.</summary>
    private enum GrappleState
    {
        Idle,
        Shooting,
        Connected
    }

    [Header("Referensi")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform ropeOrigin;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private InputActionReference grappleAction;
    [SerializeField] private InputActionReference cancelAction;

    [Header("Grapple")]
    [SerializeField] private float maxGrappleDistance = 90f;
    [SerializeField] private float pullSpeed = 45f;
    [SerializeField] private float cooldownDuration = 0.1f;
    [SerializeField] private LayerMask grappleLayerMask = 512;
    [SerializeField] private float minimumPullDistance = 0.3f;
    [SerializeField] private float sphereCastRadius = 0.4f;

    [Header("Rope")]
    [SerializeField] private float ropeExtendSpeed = 140f;

    [Header("Crosshair")]
    [SerializeField] private CrosshairUI crosshairUI;

    /// <summary>Bernilai true saat grapple sedang menarik pemain ke target valid.</summary>
    public bool IsPulling { get; private set; }

    /// <summary>Kecepatan tarik world-space yang dibaca PlayerMovement saat pull aktif.</summary>
    public Vector3 PullVelocity { get; private set; }

    /// <summary>Bernilai true selama koneksi grapple masih aktif, termasuk setelah tarikan selesai.</summary>
    public bool IsConnected => _state == GrappleState.Connected;

    private GrappleState _state;
    private Vector3 _pullTarget;
    private Vector3 _ropeAnchor;
    private Collider _targetCollider;
    private Transform _targetTransform;
    private Transform _anchorTransform;
    private float _cooldownRemaining;
    private float _ropeCurrentLength;
    private float _ropeTargetLength;
    private bool _ropeVisible;
    private bool _pullCompleted;

    /// <summary>Menetapkan state grapple berikutnya.</summary>
    private void SetState(GrappleState next)
    {
        _state = next;
    }

    /// <summary>Menyimpan referensi kamera dan menonaktifkan visual tali saat awal.</summary>
    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }
    }

    /// <summary>Mengaktifkan aksi input saat komponen aktif.</summary>
    private void OnEnable()
    {
        if (grappleAction != null && grappleAction.action != null)
        {
            grappleAction.action.Enable();
        }

        if (cancelAction != null && cancelAction.action != null)
        {
            cancelAction.action.Enable();
        }
    }

    /// <summary>Membersihkan state dan visual saat komponen dinonaktifkan agar tidak nyangkut.</summary>
    private void OnDisable()
    {
        StopGrapple(false, false);
        SetCrosshairTargeted(false);

        if (grappleAction != null && grappleAction.action != null)
        {
            grappleAction.action.Disable();
        }

        if (cancelAction != null && cancelAction.action != null)
        {
            cancelAction.action.Disable();
        }
    }

    /// <summary>Memproses cooldown, input, state grapple, visual tali, dan crosshair tiap frame.</summary>
    private void Update()
    {
        if (_cooldownRemaining > 0f)
        {
            _cooldownRemaining -= Time.deltaTime;
            if (_cooldownRemaining < 0f)
            {
                _cooldownRemaining = 0f;
            }
        }

        if (_targetCollider != null && _targetTransform == null)
        {
            StopGrapple(true, false);
        }

        if ((_state == GrappleState.Shooting || _state == GrappleState.Connected) && _targetTransform != null && !_targetTransform.gameObject.activeInHierarchy)
        {
            StopGrapple(true, false);
        }

        bool grapplePressed = grappleAction != null && grappleAction.action != null && grappleAction.action.WasPressedThisFrame();
        bool cancelPressed = cancelAction != null && cancelAction.action != null && cancelAction.action.WasPressedThisFrame();

        if ((grapplePressed || cancelPressed) && (_state == GrappleState.Connected || _state == GrappleState.Shooting))
        {
            StopGrapple(true, false);
            grapplePressed = false;
        }
        else if (grapplePressed && _state == GrappleState.Idle && _cooldownRemaining <= 0f)
        {
            // Blokir grapple baru saat gameplay belum aktif atau sudah selesai.
            if (GameManager.Instance == null || GameManager.Instance.State == GameState.Playing)
            {
                TryStartGrapple();
            }
        }

        UpdateRopeVisual();
        UpdateCrosshair();
        UpdatePullVelocity();
    }

    /// <summary>Mencoba memulai grapple berdasarkan raycast dari tengah kamera.</summary>
    private void TryStartGrapple()
    {
        if (playerCamera == null)
        {
            return;
        }

        Ray ray = GetAimRay();
        Vector3 origin = GetRopeOrigin();
        bool hasHit = TryGetAimHit(out RaycastHit hit);

        _ropeCurrentLength = 0f;
        _ropeVisible = true;
        SetState(GrappleState.Shooting);
        IsPulling = false;
        PullVelocity = Vector3.zero;
        _pullCompleted = false;

        if (!hasHit)
        {
            _pullTarget = ray.GetPoint(maxGrappleDistance);
            _ropeAnchor = _pullTarget;
            _targetCollider = null;
            _targetTransform = null;
            _anchorTransform = null;
            _ropeTargetLength = maxGrappleDistance;
            return;
        }

        _pullTarget = hit.point;
        bool isValidGrapplePoint = ((1 << hit.collider.gameObject.layer) & grappleLayerMask.value) != 0;

        if (isValidGrapplePoint)
        {
            Transform anchor = hit.collider.transform.Find("Anchor");
            _anchorTransform = anchor != null ? anchor : hit.collider.transform;
            _ropeAnchor = _anchorTransform.position;
            _pullTarget = _ropeAnchor;
            _targetCollider = hit.collider;
            _targetTransform = hit.collider.transform;
        }
        else
        {
            _ropeAnchor = hit.point;
            _anchorTransform = null;
            _targetCollider = null;
            _targetTransform = null;
        }

        _ropeTargetLength = Vector3.Distance(origin, _ropeAnchor);
    }

    /// <summary>Memperbarui visual tali sesuai state tembak atau tarik.</summary>
    private void UpdateRopeVisual()
    {
        if (lineRenderer == null)
        {
            return;
        }

        if (!_ropeVisible)
        {
            lineRenderer.enabled = false;
            return;
        }

        Vector3 origin = GetRopeOrigin();
        Vector3 direction = _ropeAnchor - origin;
        if (direction.sqrMagnitude <= 0.0001f)
        {
            direction = playerCamera != null ? playerCamera.transform.forward : transform.forward;
        }

        direction.Normalize();
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, origin);

        if (_state == GrappleState.Shooting)
        {
            _ropeCurrentLength = Mathf.MoveTowards(_ropeCurrentLength, _ropeTargetLength, ropeExtendSpeed * Time.deltaTime);
            float visualLength = Mathf.Min(_ropeCurrentLength, Vector3.Distance(origin, _ropeAnchor));
            lineRenderer.SetPosition(1, origin + direction * visualLength);

            if (_ropeCurrentLength >= _ropeTargetLength)
            {
                if (_targetCollider != null)
                {
                    SetState(GrappleState.Connected);
                }
                else
                {
                    StopGrapple(true, false);
                }
            }

            return;
        }

        if (_state == GrappleState.Connected)
        {
            if (_anchorTransform != null)
            {
                _ropeAnchor = _anchorTransform.position;
                _pullTarget = _ropeAnchor;
            }

            lineRenderer.SetPosition(1, _ropeAnchor);
        }
    }

    /// <summary>Menghitung kecepatan tarik saat terhubung, dan berhenti setelah jarak minimum tercapai tanpa memutus koneksi.</summary>
    private void UpdatePullVelocity()
    {
        if (_state != GrappleState.Connected || _pullCompleted)
        {
            IsPulling = false;
            PullVelocity = Vector3.zero;
            return;
        }

        Vector3 direction = _pullTarget - transform.position;
        if (direction.magnitude <= minimumPullDistance)
        {
            _pullCompleted = true;
            IsPulling = false;
            PullVelocity = Vector3.zero;
            return;
        }

        IsPulling = true;
        PullVelocity = direction.normalized * pullSpeed;
    }

    /// <summary>Memperbarui status crosshair berdasarkan apakah target grapple valid sedang dibidik.</summary>
    private void UpdateCrosshair()
    {
        bool canAim = false;

        if (_state == GrappleState.Idle && _cooldownRemaining <= 0f && playerCamera != null)
        {
            if (TryGetAimHit(out RaycastHit hit))
            {
                canAim = ((1 << hit.collider.gameObject.layer) & grappleLayerMask.value) != 0;
            }
        }

        SetCrosshairTargeted(canAim);
    }

    /// <summary>Mengirim status bidik ke UI crosshair jika tersedia.</summary>
    private void SetCrosshairTargeted(bool targeted)
    {
        if (crosshairUI != null)
        {
            crosshairUI.SetTargeted(targeted);
        }
    }

    /// <summary>Mencari hit SphereCast terdekat di luar hierarki GameObject Player sendiri.</summary>
    private bool TryGetAimHit(out RaycastHit hit)
    {
        Ray ray = GetAimRay();
        RaycastHit[] hits = Physics.SphereCastAll(ray, sphereCastRadius, maxGrappleDistance, ~0, QueryTriggerInteraction.Ignore);
        hit = default;
        float closestDistance = float.MaxValue;
        bool found = false;
        // Hanya hierarki Player sendiri yang dibuang, bukan seluruh root "world".
        Transform playerRoot = transform;

        for (int i = 0; i < hits.Length; i++)
        {
            RaycastHit candidate = hits[i];
            if (candidate.collider.transform.IsChildOf(playerRoot))
            {
                continue;
            }

            if (!found || candidate.distance < closestDistance)
            {
                closestDistance = candidate.distance;
                hit = candidate;
                found = true;
            }
        }

        return found;
    }

    /// <summary>Mengembalikan ray bidik dari tengah layar kamera pemain.</summary>
    private Ray GetAimRay()
    {
        return playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    }

    /// <summary>Mengembalikan titik asal tali, dengan fallback ke posisi objek pemain.</summary>
    private Vector3 GetRopeOrigin()
    {
        if (ropeOrigin != null)
        {
            return ropeOrigin.position;
        }

        return transform.position;
    }

    /// <summary>Menghentikan grapple aktif dan membersihkan state runtime.</summary>
    private void StopGrapple(bool startCooldown, bool clearCooldown)
    {
        SetState(GrappleState.Idle);
        IsPulling = false;
        PullVelocity = Vector3.zero;
        _pullCompleted = false;
        _pullTarget = Vector3.zero;
        _ropeAnchor = Vector3.zero;
        _targetCollider = null;
        _targetTransform = null;
        _anchorTransform = null;
        _ropeVisible = false;
        _ropeCurrentLength = 0f;
        _ropeTargetLength = 0f;

        if (lineRenderer != null)
        {
            lineRenderer.enabled = false;
        }

        if (startCooldown)
        {
            _cooldownRemaining = cooldownDuration;
        }

        if (clearCooldown)
        {
            _cooldownRemaining = 0f;
        }
    }

    /// <summary>Mereset seluruh state grapple, cooldown, target, dan visual tali.</summary>
    public void ResetState()
    {
        StopGrapple(false, true);
    }
}
