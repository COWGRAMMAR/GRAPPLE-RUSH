using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPulse : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float pulseSpeed = 8f;
    [SerializeField] private float pulseAmount = 0.08f;

    private Vector3 _baseScale;
    private bool _hovered;

    private void Awake()
    {
        _baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        _hovered = false;
        transform.localScale = _baseScale;
    }

    private void Update()
    {
        if (!_hovered)
        {
            transform.localScale = _baseScale;
            return;
        }

        float scale = 1f + ((Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f) * 0.5f * pulseAmount);
        transform.localScale = _baseScale * scale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _hovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _hovered = false;
        transform.localScale = _baseScale;
    }
}