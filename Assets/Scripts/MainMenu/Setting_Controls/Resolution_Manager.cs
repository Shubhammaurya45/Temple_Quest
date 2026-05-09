using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[Serializable]
public class Resolution_Options
{
    public string label;  // shown in dropdown
    public int width;
    public int height;

    public Resolution_Options(string label, int width, int height)
    {
        this.label  = label;
        this.width  = width;
        this.height = height;
    }
}

public class Resolution_Manager : MonoBehaviour
{
    public static Resolution_Manager Instance { get; private set; }
    public List<Resolution_Options> resolutions=new List<Resolution_Options>();

    [Header("UI References")]
    public  TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle; 
    private int currentResolutionIndex;
    

    void Awake()
    {
       
        // If no instance exists, this becomes the one
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // survives scene changes
        }
        else
        {
            // If one already exists, destroy this duplicate
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        // Listen for scene changes
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Every time a new scene loads, re-find all UI elements
        RefreshUI();
    }
    void Start()
    {
        RefreshUI();
        LoadSettings();
    }

    public void RefreshUI()
    {
        // Clear old references
        ClearUIReferences();

        // Find fresh UI elements
        FindUIByTag();

        // Fill with saved values
        RefreshAllUI();
    }

    void ClearUIReferences()
    {
        resolutionDropdown = null;
        fullscreenToggle = null;
       
    }
    void FindUIByTag()
    {
       GameObject resObj = GameObject.FindWithTag("ResolutionDropdown");
        if (resObj != null) resolutionDropdown = resObj.GetComponent<TMP_Dropdown>();

        GameObject fsObj = GameObject.FindWithTag("FullscreenToggle");
        if (fsObj != null) fullscreenToggle = fsObj.GetComponent<Toggle>();

    }

    void RefreshAllUI()
    {
        InitializeResolutions();
    }

    void InitializeResolutions()
    {
        if (resolutionDropdown == null) return;

        resolutionDropdown.ClearOptions();

        // Build dropdown from your manual list
        List<string> options = new List<string>();
        foreach (Resolution_Options res in resolutions) options.Add(res.label);
        resolutionDropdown.AddOptions(options);

        // Load saved index
        int saved = PlayerPrefs.GetInt("ResolutionIndex", 2); // default = 1080p
        saved = Mathf.Clamp(saved, 0, resolutions.Count - 1);

        resolutionDropdown.value = saved;
        resolutionDropdown.RefreshShownValue();

        resolutionDropdown.onValueChanged.RemoveAllListeners();
        resolutionDropdown.onValueChanged.AddListener(SetResolution);

        // Apply saved resolution on start
        SetResolution(saved);
    }
        
    public void SetResolution(int index)
    {
        if (index < 0 || index >= resolutions.Count) return;

        currentResolutionIndex=index;
        Resolution_Options selected = resolutions[index];
        Screen.SetResolution(selected.width, selected.height, Screen.fullScreen);

        //Debug.Log("Resolution set to: " + selected.label);
        SaveSettings();
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        SaveSettings();
    }

    void SaveSettings()
    { 
        PlayerPrefs.SetInt("ResolutionIndex", currentResolutionIndex);
        PlayerPrefs.SetInt("Fullscreen", Screen.fullScreen ? 1 : 0);
        PlayerPrefs.Save();
    }

    void LoadSettings()
    {
        if (PlayerPrefs.HasKey("ResolutionIndex"))
        {
            if (resolutionDropdown == null) return;
            int savedIndex = PlayerPrefs.GetInt("ResolutionIndex");
            if (savedIndex < resolutions.Count)
            {
                resolutionDropdown.value = savedIndex;
                resolutionDropdown.RefreshShownValue();
                SetResolution(savedIndex);
            }
        }

        if (PlayerPrefs.HasKey("Fullscreen") && fullscreenToggle != null)
        {
            bool fs = PlayerPrefs.GetInt("Fullscreen") == 1;
            fullscreenToggle.isOn = fs;
            Screen.fullScreen = fs;
        }
    }  
}
