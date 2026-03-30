using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("KahuGame"); 
    }

    public void OpenControls()
    {
        Debug.Log("Control button clicked");
    }

    public void OpenCredits()
    {
        Debug.Log("Credit button clicked");
    }

    public void QuitGame()
    {
        Debug.Log("Quit button clicked");
        Application.Quit();
    }
}