using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    public Audio_Manager audio_Manager;
    [SerializeField] private TMP_Text  coinText;
    public int coinCollected=0;
    public bool playerDeath=false;
    public bool playerHit = false;

    void OnEnable()  => SceneManager.sceneLoaded += OnSceneLoaded;
    void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;
 
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
       audio_Manager=FindFirstObjectByType<Audio_Manager>();
    }

    private  void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "ObstacleType_1") playerDeath = true;
        if (collision.gameObject.tag == "ObstacleType_2") playerHit = true;

        CoinPicked(collision);
    }

    public virtual void CoinPicked(Collision collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            coinCollected += 1;
            if (audio_Manager != null)
            {

            audio_Manager.PlayCoinPickupSfx();
            }

            coinText.text = coinCollected.ToString();
            Destroy(collision.gameObject);
        }
    }

}
