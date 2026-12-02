using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroductionMenu : MonoBehaviour
{

    public void Saltar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("01.Level1");
    }
}
