using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    public void OnNewGame()
    {
        GameManager.Instance.NextScene();
    }
    public void OnExitGame()
    {
        Application.Quit();
    }
}
