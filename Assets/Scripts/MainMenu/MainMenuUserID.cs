using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainMenuUserID : MonoBehaviour
{
    public GameObject playfab;
    public PlayfabManager playfabManager;
    [SerializeField] TMP_Text userIDText;


    private void Start()
    {
        playfabManager =playfab.GetComponent<PlayfabManager>();
        //InsertUserID();
    }

    private void Update()
    {
        if(playfabManager.isLogin) InsertUserID();
        
    }
    public void FixedUpdate()
    {
        //InsertUserID();
    }

    private void InsertUserID()
    {
        if (playfabManager.userName == null)
        {
            Debug.Log("Auto Generated Username");
            //userIDText.text = GenerateFallback();
        }
        else
        {
            Debug.Log(playfabManager.userName);
            userIDText.text = playfabManager.userName;
        }
    }

   
}
