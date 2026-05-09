using UnityEngine;

public class GameData_Manager : MonoBehaviour
{
    public static GameData_Manager Instance { get; private set; }

    [Header("Player Data")]
    public int TotalCoins;
    // Add any other data you need

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadData(); // auto-load on start
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt("Coins", TotalCoins);
        PlayerPrefs.Save();
        Debug.Log("Data Saved!");
    }

    public void LoadData()
    {
        TotalCoins= PlayerPrefs.GetInt("Coins", 0);
        Debug.Log("Data Loaded!");
    }

    public void ResetData()
    {
        PlayerPrefs.DeleteAll();
        TotalCoins= 0;
    }

}
