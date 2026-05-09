using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Score_Manager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private TMP_Text gameOverCoinIcon;
    [SerializeField] private TMP_Text survivalTime;
    

    private CollisionHandler collisionHandler;
    private Player player;
    void Awake()
    {
        player=FindAnyObjectByType<Player>();
        collisionHandler=FindAnyObjectByType<CollisionHandler>();
    }


    public void GameOver()
    {
        Time.timeScale=0;
        player.enabled=false;
        gameOverMenu.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        survivalTime.text=Time.time.ToString();
        gameOverCoinIcon.text=collisionHandler.coinCollected.ToString();
        GameData_Manager.Instance.TotalCoins+=collisionHandler.coinCollected;
    }
}
