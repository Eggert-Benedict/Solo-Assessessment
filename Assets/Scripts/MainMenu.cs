using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("generation");
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("exiting");
    }
}
