using TMPro;
using UnityEngine;

public class MainMenuCoin : MonoBehaviour
{
    [SerializeField] private TMP_Text totalCoinText;
    void Update()
    {
        UpdateTotalCoin();
    }

    private void UpdateTotalCoin()
    {
        totalCoinText.text=GameData_Manager.Instance.TotalCoins.ToString();
    }
}
