using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    // Stores which scene to load after loading screen
    public static string TargetScene { get; private set; }

    private const string LOADING_SCENE = "LoadingScene";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    // ── Main Load Method ───────────────────────────────────

    public void LoadScene(string sceneName)
    {
        // Save data before leaving
        GameData_Manager.Instance?.SaveData();

        // Reset timescale in case game was paused
        Time.timeScale = 1f;

        // Store destination
        TargetScene = sceneName;

        // Go to loading scene first
        SceneManager.LoadScene(LOADING_SCENE);
    }

    public void LoadScene(int buildIndex)
    {
        // Convert index to name
        string sceneName = SceneUtility.GetScenePathByBuildIndex(buildIndex);
        sceneName = System.IO.Path.GetFileNameWithoutExtension(sceneName);
        LoadScene(sceneName);
    }

    public void LoadNextScene()
    {
        GameData_Manager.Instance?.SaveData();
        Time.timeScale = 1f;

        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;

        // Skip loading scene itself if it comes up
        if (SceneManager.GetSceneByBuildIndex(nextIndex).name == LOADING_SCENE)
            nextIndex++;

        string sceneName = SceneUtility.GetScenePathByBuildIndex(nextIndex);
        sceneName = System.IO.Path.GetFileNameWithoutExtension(sceneName);

        TargetScene = sceneName;
        SceneManager.LoadScene(LOADING_SCENE);
    }

    public void ReloadScene()
    {
        string current = SceneManager.GetActiveScene().name;

        // Don't reload the loading scene itself
        if (current == LOADING_SCENE) return;

        LoadScene(current);
    }

    public void GoToMainMenu()
    {
        Debug.Log("Gotomainmenu");
        LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        GameData_Manager.Instance?.SaveData();
        Application.Quit();
    }
}

