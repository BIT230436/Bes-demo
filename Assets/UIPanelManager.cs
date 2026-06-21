using UnityEngine;

public class UIPanelManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject eventPanel;

    private void Awake()
    {
        HideAllPanels();
    }

    public void ToggleSettingsPanel()
    {
        TogglePanel(settingsPanel);
    }

    public void ToggleAudioPanel()
    {
        TogglePanel(audioPanel);
    }

    public void ToggleEventPanel()
    {
        TogglePanel(eventPanel);
    }

    public void HideAllPanels()
    {
        SetPanelActive(settingsPanel, false);
        SetPanelActive(audioPanel, false);
        SetPanelActive(eventPanel, false);
    }

    private void TogglePanel(GameObject targetPanel)
    {
        bool shouldShow = targetPanel != null && !targetPanel.activeSelf;
        HideAllPanels();
        SetPanelActive(targetPanel, shouldShow);
    }

    private static void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null)
        {
            panel.SetActive(isActive);
        }
    }
}
