using UnityEngine;

public class SettingMenu : MonoBehaviour
{
    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;   // drag your panel here

    [Header("Pause Game While Open? (Game Scene only)")]
    [SerializeField] private bool pauseWhenOpen = false;

    // ── Convenience: find from anywhere ──────────────────────────────────
    public static SettingMenu Instance { get; private set; }

    void Awake()
    {
        // Not a DontDestroyOnLoad — each scene has its own SettingMenu
        Instance = this;

        // Make sure panel starts hidden
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    // ── Open ─────────────────────────────────────────────────────────────
    public void OpenSettings()
    {
        if (settingsPanel == null) return;

        settingsPanel.SetActive(true);

        // Tell every singleton manager to re-find its UI inside this panel
        // and fill the controls with current saved values
        Audio_Manager.Instance?.RefreshUI();
        Graphic_Manager.Instance?.RefreshUI();
        Resolution_Manager.Instance?.RefreshUI();

        if (pauseWhenOpen)
            Time.timeScale = 0f;

        Debug.Log("[SettingMenu] Settings opened");
    }

    // ── Close ─────────────────────────────────────────────────────────────
    public void CloseSettings()
    {
        if (settingsPanel == null) return;

        settingsPanel.SetActive(false);

        if (pauseWhenOpen)
            Time.timeScale = 1f;

        Debug.Log("[SettingMenu] Settings closed");
    }

    // ── Toggle (handy for a single button) ───────────────────────────────
    public void ToggleSettings()
    {
        if (settingsPanel == null) return;

        if (settingsPanel.activeSelf)
            CloseSettings();
        else
            OpenSettings();
    }

    // ── Reset all settings to defaults ───────────────────────────────────
    public void ResetToDefaults()
    {
        Audio_Manager.Instance?.DefaultSound();
        Debug.Log("[SettingMenu] Settings reset to defaults");
    }
}
