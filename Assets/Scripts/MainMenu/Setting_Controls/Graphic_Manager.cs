using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Graphic_Manager : MonoBehaviour
{
    public static Graphic_Manager Instance { get; private set; }

    [Header("Quality Details")]
    private TMP_Dropdown qualityDropdown;
    public List<string> qualityOptions = new List<string>();
    private Quality_Data quality_Data=new Quality_Data();

    [Header("V-Sync Details")]
    private Toggle vsyncToggle;

    [Header("Brightness Details")]
    public Slider brightnessSlider;
    public TMP_Text brightnessValue;
    private Light mainDirectionalLight;
    private float minIntensity = 0f;
    private float maxIntensity = 5f;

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
    void OnEnable()=> SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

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
        ClearUIReferences();
        FindUIByTag();
        RefreshAllUI();
        //Debug.Log("[Graphics_Manager] UI refreshed ✅");
    }

    void ClearUIReferences()
    {
        qualityDropdown = null;
        vsyncToggle = null;
        brightnessSlider = null;
        brightnessValue = null;
    }
    void FindUIByTag()
    {
        GameObject qualObj = GameObject.FindWithTag("QualityDropdown");
        if (qualObj != null) qualityDropdown = qualObj.GetComponent<TMP_Dropdown>();

        GameObject vsObj = GameObject.FindWithTag("VsyncToggle");
        if (vsObj != null) vsyncToggle = vsObj.GetComponent<Toggle>();

        GameObject brObj = GameObject.FindWithTag("BrightnessSlider");
        if (brObj != null) brightnessSlider = brObj.GetComponent<Slider>();

        GameObject brtext = GameObject.FindWithTag("BrightnessText");
        if (brtext != null) brightnessValue = brtext.GetComponent<TMP_Text>();

        GameObject mainLight=GameObject.FindWithTag("MainLight");
        if(mainLight!=null) mainDirectionalLight=mainLight.GetComponent<Light>();



    }

    
    void RefreshAllUI()
    {
        InitializeQuality();
        InitializeVSync();
        InitializeBrightness();
    }

    void InitializeQuality()
    {
        if (qualityDropdown == null) return;

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(qualityOptions);

        int saved = PlayerPrefs.GetInt("Quality", 2); // default High
        saved = Mathf.Clamp(saved, 0, qualityOptions.Count - 1);

        qualityDropdown.value = saved;
        qualityDropdown.RefreshShownValue();

        qualityDropdown.onValueChanged.RemoveAllListeners();
        qualityDropdown.onValueChanged.AddListener(SetQuality);
    }
   public void SetQuality(int index)
    {
        switch (index)
        {
            case 0: // Low
                quality_Data.ApplyLowQuality();
                break;
            case 1: // Medium
                
                quality_Data.ApplyMediumQuality();
                break;
            case 2: // High
               
                quality_Data.ApplyHighQuality();
                break;
            case 3: // Ultra
                
                quality_Data.ApplyUltraQuality();
                break;
        }

        PlayerPrefs.SetInt("Quality", index);
        PlayerPrefs.Save();
    }  
    void InitializeVSync()
    {
        if (vsyncToggle == null) return;
        vsyncToggle.isOn = QualitySettings.vSyncCount > 0;
        vsyncToggle.onValueChanged.AddListener(SetVSync); 
    }

    public void SetVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        PlayerPrefs.SetInt("VSync", enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    void InitializeBrightness()
    {
        if (brightnessSlider == null) return;

        brightnessSlider.minValue = 0f;
        brightnessSlider.maxValue = 5f;

        float saved = PlayerPrefs.GetFloat("Brightness", 2f);
        brightnessSlider.value = saved;
        brightnessValue.text = saved.ToString("F1");
        SetBrightness(saved);

        brightnessSlider.onValueChanged.AddListener(SetBrightness);

    }

    public void SetBrightness(float sliderValue)
    {
        float brightness = Mathf.Round(sliderValue * 10f) / 10f;
        // Map slider 0→1 to light intensity minIntensity→maxIntensity
        float intensity = Mathf.Clamp( brightness,minIntensity, maxIntensity);

        // Apply to directional light
        if (mainDirectionalLight != null) mainDirectionalLight.intensity = intensity;
        if (brightnessValue != null) brightnessValue.text = intensity.ToString("F1");

        // Also adjust ambient (environment) light for a fuller effect
        RenderSettings.ambientIntensity = Mathf.Clamp(brightness, minIntensity, maxIntensity);

        // Save
        PlayerPrefs.SetFloat("Brightness", brightness);
        PlayerPrefs.Save();
    }

    void LoadSettings()
    {
        if (PlayerPrefs.HasKey("VSync"))
        {
            if (vsyncToggle == null) return;
            bool saved = PlayerPrefs.GetInt("VSync") == 1;
            vsyncToggle.isOn = saved;
            SetVSync(saved);
        }
    }  

    
    
}
