using UnityEngine;
using UnityEngine.SceneManagement;


public class PuaseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject optionsPanel;

    public void Pausar()
    {

        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        optionsPanel.SetActive(false);

    }

    public void Opciones()
    {

        Time.timeScale = 0f;
        optionsPanel.SetActive(true);
        pausePanel.SetActive(false);

    }

    public void Continuar()
    {

        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MenuPrincipal()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        optionsPanel.SetActive(false);

        SceneManager.LoadScene("00.MainMenu");

    }
}
