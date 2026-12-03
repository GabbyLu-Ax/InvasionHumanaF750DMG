using UnityEngine;
using UnityEngine.SceneManagement;

public class Devolver : MonoBehaviour
{
    public void QuitGame()
    {
        Application.Quit();
    }

    public void MenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("00.MainMenu");

    }
}
