using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    public bool IsPaused { get; private set; }
    private Player player;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject settingsPanel;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    private void Start()
    {
        player = FindFirstObjectByType<Player>();

    }

    void Update()
    {
        if (player.playerInput.Player.PauseGame.WasPerformedThisFrame())
        {
             PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        IsPaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    public void OpenSettings()
    {
        if (pausePanel != null) pausePanel.SetActive(false);

        if (settingsPanel != null) settingsPanel.SetActive(true);

        // Refresh UI when panel opens
        Resolution_Manager.Instance?.RefreshUI();
        Graphic_Manager.Instance?.RefreshUI();
        Audio_Manager.Instance?.RefreshUI();
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // Go back to pause menu
        if (pausePanel != null) pausePanel.SetActive(true);
    }

   
}