using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject optionsMenu;
    public GameObject mainMenu;

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("00.Introduccion");
    }

    public void Menu()
    {
        Time.timeScale = 1f;
        optionsMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void OptionsMenu()
    {
        Time.timeScale = 1f;
        optionsMenu.SetActive(true);
        mainMenu.SetActive(false);


    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
