using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Audio_Manager : MonoBehaviour
{
    public static Audio_Manager Instance { get; private set; }

    public CollisionHandler collisionHandler;
    [SerializeField] private AudioMixer mainMixer;

    [Header("Volume Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
 
    [Header("Audio Clips")]
    public AudioClip mainBackground;
    public AudioClip inGameAudio;
    public AudioClip clickSfx;
    public AudioClip coinPickupSfx;

    [Header("Slider")]
    public Slider  musicSlider;
    public Slider  sfxSlider;
    public  TMP_Text musicText;
    public TMP_Text sfxText;
    public Toggle  muteToggle;

    private float defaultVolume = 0.7f;
    private bool inGameAudioStarted = false;
    private bool mainMenuAudioStarted = false;

    // Persist previous volumes so we can restore after unmuting
    private float prevMusicVolume;
    private float prevSfxVolume;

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

        // Initialize previous volumes from saved prefs so they are defined before any toggle events
        prevMusicVolume = PlayerPrefs.GetFloat("Music_Volume", defaultVolume);
        prevSfxVolume   = PlayerPrefs.GetFloat("Sfx_Volume", defaultVolume);
    }
 
    void OnEnable()  => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;
 
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        inGameAudioStarted = false; // Reset when loading new scene
        mainMenuAudioStarted = false;
        collisionHandler=FindAnyObjectByType<CollisionHandler>();

        RefreshUI();
    }
 
    private void Start()
    {
        //prevMusicVolume = PlayerPrefs.GetFloat("MusicVolume");
        RefreshUI();
        //if(PlayerPrefs.)

    }

    private void Update()
    {
        BackgroundMusicPlayer();
        
    }

    public void RefreshUI()
    {
        ClearUIReferences();
        FindUIByTag();
        RefreshAllUI();
    }

    void ClearUIReferences()
    {
        musicSlider = null;
        sfxSlider   = null;
        muteToggle  = null;
    }
 
    void FindUIByTag()
    {
        GameObject msObj = GameObject.FindWithTag("MusicSlider");
        if (msObj != null) musicSlider = msObj.GetComponent<Slider>();

        GameObject mstext=GameObject.FindWithTag("MusicText");
        if(mstext!=null) musicText=mstext.GetComponent<TMP_Text>();
            

        GameObject ssObj = GameObject.FindWithTag("SfxSlider");
        if (ssObj != null) sfxSlider = ssObj.GetComponent<Slider>();
             

        GameObject sftext=GameObject.FindWithTag("SfxText");
        if(sftext!=null) sfxText=sftext.GetComponent<TMP_Text>();
             
        GameObject mtObj = GameObject.FindWithTag("MuteToggle");
        if (mtObj != null) muteToggle = mtObj.GetComponent<Toggle>();
    }
 
    void RefreshAllUI()
    {
        if (musicSlider != null)
        {
            float savedMusic = PlayerPrefs.GetFloat("Music_Volume", defaultVolume);
            musicSlider.value = savedMusic;
            SetMusicVolume(savedMusic);
            musicSlider.onValueChanged.RemoveAllListeners();
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
            //musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }
 
        if (sfxSlider != null)
        {
            float savedSfx = PlayerPrefs.GetFloat("Sfx_Volume", defaultVolume);
            sfxSlider.value = savedSfx;
            SetSFXVolume(savedSfx);
            sfxSlider.onValueChanged.RemoveAllListeners();
            //sfxSlider.onValueChanged.AddListener(SetSFXVolume);
            //sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged);
        }
 
        if (muteToggle != null)
        {
            bool savedMute = PlayerPrefs.GetInt("Muted",0)==1;
            Debug.Log(savedMute);
            muteToggle.isOn = savedMute;
            MuteMusic(savedMute);
            muteToggle.onValueChanged.RemoveAllListeners();
            muteToggle.onValueChanged.AddListener(MuteMusic);
            //muteToggle.onValueChanged.AddListener(MuteMusic);

        }
    }

    private void BackgroundMusicPlayer()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        MainMenuMusic(currentIndex);
        InGameMusic(currentIndex);
    }

    private void MainMenuMusic(int currentIndex)
    {
        if (currentIndex == 0 && !mainMenuAudioStarted && musicSource != null && mainBackground != null)
        {
            musicSource.clip = mainBackground;
            musicSource.loop = true;
            musicSource.Play();
            mainMenuAudioStarted = true;
        }
        if (currentIndex != 0)
        {
            mainMenuAudioStarted = false;
        }
    }

    private void InGameMusic(int currentIndex)
    {
        if (currentIndex == 2 && !inGameAudioStarted)
        {
            if (musicSource != null && inGameAudio != null)
            {
                musicSource.clip = inGameAudio;
                musicSource.loop = true;
                musicSource.Play();
                inGameAudioStarted = true;
            }
        }

        if(collisionHandler!=null &&collisionHandler.playerDeath)
        {
            musicSource.Stop();
        }
        if (currentIndex != 2)
        {
            inGameAudioStarted = false;
        }
    }

    // Values should be in range 0.0001f to 1f (convert to dB)
    public void SetMusicVolume(float volume)
    {
        float musicValue = Mathf.Round(volume * 10f) / 10f;
        mainMixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
        musicText.text = musicValue.ToString("F1");
        PlayerPrefs.SetFloat("Music_Volume", musicValue);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        float sfxValue = Mathf.Round(volume * 10f) / 10f;
        mainMixer.SetFloat("SFXVol", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
        sfxText.text = sfxValue.ToString("F1");
        PlayerPrefs.SetFloat("Sfx_Volume", sfxValue);
        PlayerPrefs.Save();
    }

    public void MuteMusic(bool mute)
    {
        if (mute)
        {
            mainMixer.SetFloat("MusicVol", -80f);
            mainMixer.SetFloat("SFXVol", -80f);
            musicSlider.value = 0.0f;
            sfxSlider.value = 0.0f;
            musicSlider.interactable = false;
            sfxSlider.interactable = false;
        }
        else
        {

            mainMixer.SetFloat("MusicVol", Mathf.Log10(defaultVolume) * 20);
            mainMixer.SetFloat("SFXVol", Mathf.Log10(defaultVolume) * 20);
            //AudioListener.volume = defaultVolume;
            if (musicSlider != null) musicSlider.value = defaultVolume;
            if (sfxSlider != null) sfxSlider.value = defaultVolume;
            musicSlider.interactable = true;
            sfxSlider.interactable = true;
        }

        PlayerPrefs.SetInt("Muted", mute ? 1 : 0);
        PlayerPrefs.Save();

    }
    
    public void PlayClickSfx()
    {
        if (sfxSource != null && clickSfx != null)
            sfxSource.PlayOneShot(clickSfx);
    }

    public void PlayCoinPickupSfx()
    {
        if (sfxSource != null && coinPickupSfx != null)
        {
            sfxSource.PlayOneShot(coinPickupSfx);
        }
    }
 
    public void DefaultSound()
    {
        AudioListener.volume = defaultVolume;
        if (musicSlider != null) musicSlider.value = defaultVolume;
        if (sfxSlider   != null) sfxSlider.value   = defaultVolume;
        if (muteToggle  != null) muteToggle.isOn   = false;
 
        PlayerPrefs.SetFloat("Music_Volume", defaultVolume);
        PlayerPrefs.SetFloat("Sfx_Volume",   defaultVolume);
        PlayerPrefs.SetInt("Muted", 0);
        PlayerPrefs.Save();
    }

    

}
