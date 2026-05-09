using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingScene_Manager : MonoBehaviour
{
    [Header("UI References")]
    public Slider progressBarFill;
    public TextMeshProUGUI loadingText;
    public TextMeshProUGUI percentageText;
    //public TextMeshProUGUI tipsText;
    public GameObject loadingPanel;

    [Header("Settings")]
    public float minimumLoadTime = 1.5f; // minimum time to show loading screen

    // Random tips shown during loading
    //private string[] tips = new string[]
    //{
    //    "Tip: Save your game regularly!",
    //    "Tip: Explore every corner of the map!",
    //    "Tip: Check your settings for best performance!",
    //    "Tip: Use quality settings to improve FPS!",
    //    "Tip: Adjust brightness for better visibility!",
    //};

    void Start()
    {
        // Get the scene name stored by SceneLoader
        string sceneToLoad = SceneLoader.TargetScene;

        if (string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.LogError("No target scene set!");
            return;
        }

        // Show random tip
        //if (tipsText != null)
        //    tipsText.text = tips[Random.Range(0, tips.Length)];

        // Start loading
        StartCoroutine(LoadSceneAsync(sceneToLoad));
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        float elapsedTime = 0f;

        // Start loading scene in background
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        // Prevent scene from activating until we are ready
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            elapsedTime += Time.deltaTime;

            // Progress goes from 0 to 0.9 (Unity stops at 0.9 until activation)
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Update progress bar
            if (progressBarFill != null)
                progressBarFill.value = progress;

            // Update percentage text
            if (percentageText != null)
                percentageText.text = Mathf.Round(progress * 100f) + "%";

            // Update loading text dots animation
            if (loadingText != null)
            {
                int dots = Mathf.FloorToInt(elapsedTime * 2f) % 4;
                loadingText.text = "Loading" + new string('.', dots);
            }

            // Wait for minimum time AND loading to complete
            if (operation.progress >= 0.9f &&
                elapsedTime >= minimumLoadTime)
            {
                // Fill bar to 100%
                if (progressBarFill != null)
                    progressBarFill.value = 1f;

                if (percentageText != null)
                    percentageText.text = "100%";

                // Small pause before activating
                yield return new WaitForSeconds(0.3f);

                // Now activate the scene
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
