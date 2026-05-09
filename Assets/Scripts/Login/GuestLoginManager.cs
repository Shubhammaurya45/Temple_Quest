using PlayFab;
using PlayFab.ClientModels;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuestLoginManager : MonoBehaviour
{
    public SceneLoader sceneLoader;
    [SerializeField] private GameObject LoginfailedUI;
    [SerializeField] private GameObject sceneManager;

    public bool isLogin { get; private set; }


    private void Start()
    {
        sceneLoader = sceneManager.GetComponent<SceneLoader>();
    }

    public void LoginAsGuest()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = SystemInfo.deviceUniqueIdentifier,
            CreateAccount = true
        };
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);

    }

    private void OnLoginSuccess(LoginResult result)
    {
        isLogin = true;
        if (result.NewlyCreated)
        {
            string userName = AutoGenerate_UserName.GenerateFallback();
        }
        Debug.Log($"Login Sccess {result.PlayFabId} , {result.LastLoginTime}");
        sceneLoader.LoadScene("MainMenu");
        isLogin = false;
    }

    private void OnLoginFailure(PlayFabError error)
    {

        Debug.Log("Login Failure" + error.ErrorMessage);
        LoginfailedUI.SetActive(true);
    }

    //private void SetDisplayName(string username)
    //{
    //    var request = new UpdateUserTitleDisplayNameRequest
    //    {
    //        DisplayName = username
    //    };

    //    PlayFabClientAPI.UpdateUserTitleDisplayName(request,
    //        result =>
    //        {
    //            PlayerDisplayName = result.DisplayName;
    //            Debug.Log($"Username set: {PlayerDisplayName}");
    //        },
    //        error =>
    //        {
    //            // PlayFab display names have restrictions — fall back if it fails
    //            Debug.LogWarning($"Display name failed, using fallback. {error.ErrorMessage}");
    //            SetDisplayName(GuestUsernameGenerator.GenerateFallback());
    //        });
    //}
}
