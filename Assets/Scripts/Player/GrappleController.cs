using UnityEngine;

public class GrappleController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>Hook reset yang dipanggil GameManager setelah restart; masih no-op karena state grapple/rope belum diimplementasikan.</summary>
    public void ResetState()
    {
        // no-op: belum ada state grapple yang perlu direset sampai fitur grapple diimplementasikan.
    }
}
