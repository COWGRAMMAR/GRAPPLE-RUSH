using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Menggerakkan karakter pemain berbasis CharacterController dengan gravitasi manual, cek tanah, dan penanganan lereng.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Referensi Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference sprintAction;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 7f;
    [SerializeField] private float sprintSpeed = 10f;
    [SerializeField] private float jumpHeight = 1.8f;

    [Header("Ground & Gravity")]
    [SerializeField] private float gravity = 21f;
    [SerializeField] private float groundStickForce = 5f;
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private float groundCheckRadiusScale = 0.95f;
    [SerializeField] private LayerMask groundMask = ~0;

    [Header("Slope")]
    [SerializeField] private float steepSlideSpeed = 8f;

    private CharacterController _controller;
    private float _verticalVelocity;
    private bool _jumpRequested;
    private bool _isGrounded;
    private RaycastHit _groundHit;
    /// <summary>Menyimpan kecepatan horizontal terakhir saat di tanah agar momentum bertahan saat airborne.</summary>
    private Vector3 _horizontalVelocity;

    /// <summary>
    /// Menyimpan referensi CharacterController saat komponen diinisialisasi.
    /// </summary>
    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    /// <summary>
    /// Mengaktifkan aksi input saat komponen aktif.
    /// </summary>
    private void OnEnable()
    {
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Enable();
        }

        if (jumpAction != null && jumpAction.action != null)
        {
            jumpAction.action.Enable();
        }

        if (sprintAction != null && sprintAction.action != null)
        {
            sprintAction.action.Enable();
        }
    }

    /// <summary>
    /// Menonaktifkan aksi input saat komponen tidak aktif.
    /// </summary>
    private void OnDisable()
    {
        if (moveAction != null && moveAction.action != null)
        {
            moveAction.action.Disable();
        }

        if (jumpAction != null && jumpAction.action != null)
        {
            jumpAction.action.Disable();
        }

        if (sprintAction != null && sprintAction.action != null)
        {
            sprintAction.action.Disable();
        }
    }

    /// <summary>
    /// Membaca input, memproses cek tanah dan lereng, lalu menggerakkan karakter setiap frame.
    /// </summary>
    private void Update()
    {
        Vector2 moveInput = Vector2.zero;
        if (moveAction != null && moveAction.action != null)
        {
            moveInput = moveAction.action.ReadValue<Vector2>();
        }

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        if (jumpAction != null && jumpAction.action != null && jumpAction.action.WasPressedThisFrame())
        {
            _jumpRequested = true;
        }

        Vector3 horizontal = transform.right * moveInput.x + transform.forward * moveInput.y;
        horizontal = Vector3.ClampMagnitude(horizontal, 1f);

        float radius = _controller.radius * groundCheckRadiusScale;
        float castDistance = (_controller.height * 0.5f) - _controller.radius + groundCheckDistance;
        Vector3 origin = transform.position + _controller.center;
        bool hasGroundHit = Physics.SphereCast(
            origin,
            radius,
            Vector3.down,
            out _groundHit,
            castDistance,
            groundMask,
            QueryTriggerInteraction.Ignore);

        bool isWalkableSlope = false;
        bool isSteepSlope = false;
        if (hasGroundHit)
        {
            float slopeAngle = Vector3.Angle(_groundHit.normal, Vector3.up);
            isWalkableSlope = slopeAngle <= _controller.slopeLimit;
            isSteepSlope = !isWalkableSlope;
        }

        // Jangan anggap menyentuh tanah saat masih bergerak naik (mis. sudut atas objek saat melompat).
        _isGrounded = isWalkableSlope && _verticalVelocity <= 0f;

        bool isSprinting = sprintAction != null && sprintAction.action != null && sprintAction.action.IsPressed();

        Vector3 moveDir;
        float currentSpeed;

        if (_isGrounded)
        {
            moveDir = Vector3.ProjectOnPlane(horizontal, _groundHit.normal);
            moveDir = Vector3.ClampMagnitude(moveDir, 1f);
            currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

            // Simpan momentum horizontal selagi di tanah untuk dipakai saat airborne.
            _horizontalVelocity = moveDir * currentSpeed;

            if (_verticalVelocity < 0f)
            {
                _verticalVelocity = -groundStickForce;
            }

            if (_jumpRequested)
            {
                _verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);
                _isGrounded = false;
            }
        }
        else
        {
            // Airborne: input diabaikan, momentum horizontal dipertahankan.
            moveDir = _horizontalVelocity;
            currentSpeed = 1f;
            _verticalVelocity -= gravity * Time.deltaTime;
        }

        // Slide lereng hanya berlaku saat turun/berdiri, bukan saat menabrak sudut objek di udara.
        if (isSteepSlope && _verticalVelocity <= 0f)
        {
            Vector3 slideDir = Vector3.ProjectOnPlane(Vector3.down, _groundHit.normal);
            slideDir = new Vector3(slideDir.x, 0f, slideDir.z);
            if (slideDir.sqrMagnitude > 0f)
            {
                slideDir.Normalize();
            }

            moveDir = slideDir;
            currentSpeed = steepSlideSpeed;
            _horizontalVelocity = moveDir * currentSpeed;
        }

        _jumpRequested = false;

        Vector3 velocity = moveDir * currentSpeed;
        velocity.y = _verticalVelocity;
        CollisionFlags collisionFlags = _controller.Move(velocity * Time.deltaTime);
        if ((collisionFlags & CollisionFlags.Sides) != 0 && !_isGrounded && _verticalVelocity <= 0f)
        {
            // Hentikan momentum supaya controller tidak mengulang step dan terdorong mundur.
            _horizontalVelocity = Vector3.zero;
        }
    }

    /// <summary>Mengosongkan momentum dan state lompat saat pemain direspawn.</summary>
    public void ResetState()
    {
        _verticalVelocity = 0f;
        _horizontalVelocity = Vector3.zero;
        _jumpRequested = false;
        _isGrounded = false;
    }
}
