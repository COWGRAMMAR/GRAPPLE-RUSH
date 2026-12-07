using UnityEngine;

/// <summary>
/// Menggerakkan platform bolak-balik antara dua titik tetap dan menyediakan pergeseran frame untuk pemain yang berdiri di atasnya.
/// </summary>
[DefaultExecutionOrder(-100)]
public class MovingPlatform : MonoBehaviour
{
    /// <summary>Sumbu pergerakan platform: mengikuti sumbu lokal X atau sumbu Y dunia.</summary>
    public enum MovementAxis
    {
        Horizontal,
        Vertical
    }

    /// <summary>Menentukan sumbu gerak platform.</summary>
    [SerializeField] private MovementAxis movementAxis = MovementAxis.Horizontal;
    /// <summary>Jarak antara titik awal dan titik akhir gerakan.</summary>
    [SerializeField, Min(0.01f)] private float travelDistance = 5f;
    /// <summary>Kecepatan gerak platform dalam unit per detik.</summary>
    [SerializeField, Min(0.01f)] private float speed = 2f;
    /// <summary>Jeda tunggu di setiap ujung sebelum berbalik arah.</summary>
    [SerializeField, Min(0f)] private float waitTime = 1f;
    /// <summary>Transform penentu titik awal; jika kosong memakai Transform platform sendiri.</summary>
    [SerializeField] private Transform pathOrigin;

    /// <summary>Menampilkan garis dan penanda arah lintasan di Scene View.</summary>
    [SerializeField] private bool showPath = true;
    /// <summary>Menampilkan penanda titik awal dan titik akhir di Scene View.</summary>
    [SerializeField] private bool showEndpoints = true;

    /// <summary>
    /// Pergeseran posisi platform pada frame berjalan; ditambahkan ke perpindahan pemain saat berdiri di platform.
    /// </summary>
    public Vector3 FrameDelta { get; private set; }

    private Vector3 _startPoint;
    private Vector3 _endPoint;
    private bool _movingToEnd = true;
    private float _waitTimer;

    /// <summary>
    /// Menentukan titik awal dari pathOrigin lalu menempatkan platform di titik tersebut sebelum gerakan pertama.
    /// </summary>
    private void Awake()
    {
        if (pathOrigin == null)
        {
            pathOrigin = transform;
        }

        // Titik awal di-capture sebelum platform dipindah agar endpoint tidak ikut bergeser.
        _startPoint = pathOrigin.position;
        transform.position = _startPoint;

        Vector3 axis = GetAxis();
        _endPoint = _startPoint + axis * Mathf.Max(0.01f, travelDistance);
        FrameDelta = Vector3.zero;
    }

    /// <summary>
    /// Menggerakkan platform menuju endpoint aktif, berhenti sejenak di ujung, lalu mencatat pergeseran frame ini.
    /// </summary>
    private void Update()
    {
        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.deltaTime;
            FrameDelta = Vector3.zero;
            return;
        }

        Vector3 target = _movingToEnd ? _endPoint : _startPoint;
        Vector3 next = Vector3.MoveTowards(transform.position, target, Mathf.Max(0.01f, speed) * Time.deltaTime);
        FrameDelta = next - transform.position;
        transform.position = next;

        if (FrameDelta.sqrMagnitude > 0f)
        {
            MovingPlatformSync.RequestSync();
        }

        if (next == target)
        {
            _movingToEnd = !_movingToEnd;
            _waitTimer = Mathf.Max(0f, waitTime);
        }
    }

    /// <summary>
    /// Menggambar lintasan, penanda arah, dan titik ujung platform di Scene View.
    /// </summary>
    private void OnDrawGizmos()
    {
        if (pathOrigin == null)
        {
            return;
        }

        Vector3 start = Application.isPlaying ? _startPoint : pathOrigin.position;
        Vector3 axis = GetAxis();
        Vector3 end = start + axis * Mathf.Max(0.01f, travelDistance);

        if (showPath)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, end);

            Vector3 arrowSide = axis == Vector3.up ? Vector3.right : Vector3.up;
            Vector3 arrowBase = end - axis * 0.3f;
            Gizmos.DrawLine(end, arrowBase + arrowSide * 0.15f);
            Gizmos.DrawLine(end, arrowBase - arrowSide * 0.15f);
        }

        if (showEndpoints)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(start, 0.2f);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(end, 0.2f);
        }
    }

    /// <summary>
    /// Mengembalikan arah gerak sesuai sumbu yang dipilih, dihitung ulang dari Transform saat ini.
    /// </summary>
    private Vector3 GetAxis()
    {
        return movementAxis == MovementAxis.Vertical ? Vector3.up : transform.right;
    }
}
