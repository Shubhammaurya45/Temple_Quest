using PlayFab;
using PlayFab.ClientModels;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayfabManager : MonoBehaviour
{
    public PlayfabManager Instance { get; private set; }

    public SceneLoader sceneLoader;
    [SerializeField] private GameObject LoginfailedUI;
    [SerializeField] private GameObject sceneManager;
    [Header("Sign Up Field")]
    public TMP_InputField userNameInputField;
    public TMP_InputField emailInputFiled;
    public TMP_InputField passwordInputField;
    public TMP_InputField confirmPassowrdInputField;
    public string userName { get; private set; }
    public string email { get; private set; }
    public string password {  get; private set; }
    public string confirmPassword {  get; private set; }
    public bool isLogin {  get; private set; }


    

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        sceneLoader= sceneManager.GetComponent<SceneLoader>();
        //if (PlayerPrefs.HasKey("Email") && PlayerPrefs.HasKey("Password"))
        //{
        //    string email = PlayerPrefs.GetString("Email");
        //    string password = PlayerPrefs.GetString("Password");
        //    LoginWithEmail(email, password);
        //}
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



    public void LoginWithEmail(string _email = null, string _password = null)
    {
        string email = _email;
        string password = _password;

        if (_email == null && _password == null)
        {
            email = emailInputFiled.text;
            password = passwordInputField.text;
        }
        var request = new LoginWithEmailAddressRequest
        {
            Email = email,
            Password = password
        };
        PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnLoginFailure); ;
    }

    public void RegisterTheUserEmail()
    {
        userName=userNameInputField.text;
        email = emailInputFiled.text;
        password = passwordInputField.text;
        confirmPassword=confirmPassowrdInputField.text;
        var request = new RegisterPlayFabUserRequest
        {
            Username = userName,
            Email = email,
            Password = password,

        };

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnRegisterFailure);
    }
    private void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {

        //userName = userNameInputField.text;
        //email = emailInputFiled.text;
        //password = passwordInputField.text;
        //confirmPassword=confirmPassowrdInputField.text;
        if (password == confirmPassword)
        {
            isLogin = true;
            PlayerPrefs.SetString("Username", userName);
            PlayerPrefs.SetString("Email", email);
            PlayerPrefs.SetString("Password", password);
            PlayerPrefs.Save();
            Debug.Log("Login Sccess");
            sceneLoader.LoadScene("MainMenu");
            isLogin = false;
        }
        else
        {
            LoginfailedUI.SetActive(true);
        }
    }

    private void OnRegisterFailure(PlayFabError error)
    {
        
        Debug.Log("Login Failure " + error.ErrorMessage);
        LoginfailedUI.SetActive(true);
    }

    //public void UpdateUserName()
    //{
    //    string userName = usernameInputField.text;

    //    var request = new UpdateUserTitleDisplayNameRequest
    //    {
    //        DisplayName = userName
    //    };
    //    PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnUsernameSuccess, OnUsernameFailure);
    //}

    //private void OnUsernameSuccess(UpdateUserTitleDisplayNameResult result)
    //{
    //    Debug.Log("Username Updated: "+ result.DisplayName );
    //}

    //private void OnUsernameFailure(PlayFabError error)
    //{
    //    Debug.Log("Username not Updated: ");
    //}
}
