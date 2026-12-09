using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TimerManager timerManager;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text recordTimeText;

    private void Start()
    {
        if (winPanel != null) winPanel.SetActive(false);
        RefreshTimer();
    }

    private void Update()
    {
        RefreshTimer();
    }

    private void RefreshTimer()
    {
        if (timerText != null && timerManager != null)
            timerText.text = timerManager.GetFormattedElapsedTime();
    }

    public void ShowWin()
    {
        if (winPanel != null) winPanel.SetActive(true);
        if (recordTimeText != null && timerManager != null)
            recordTimeText.text = $"Time: {timerManager.GetFormattedElapsedTime()}";
    }
}