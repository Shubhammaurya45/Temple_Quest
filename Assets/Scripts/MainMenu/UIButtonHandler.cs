using UnityEngine;

public class UIButtonHandler : MonoBehaviour
{
    public void GoToMainMenu()
    {
        SceneLoader.Instance.LoadScene(0);
    }
    public void GoToGameScene()
    {
        SceneLoader.Instance.LoadScene(2);
    }
    public void GoToNextScene()
    {
        SceneLoader.Instance.LoadNextScene();
    }
    public void ReloadScene()
    {
        SceneLoader.Instance.ReloadScene();
    }
    public void QuitGame()
    {
        SceneLoader.Instance.QuitGame();
    }
    
}
