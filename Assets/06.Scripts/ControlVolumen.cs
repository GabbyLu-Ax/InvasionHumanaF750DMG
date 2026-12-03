using UnityEngine;
using UnityEngine.UI;

public class ControlVolumen : MonoBehaviour
{
    private Slider slider;

    private void Start()
    {
        slider = GetComponent<Slider>();
        slider.value = PlayerPrefs.GetFloat("volumen", 0.4f);
        slider.onValueChanged.AddListener(CambiarVolumen);
    }

    private void CambiarVolumen(float valor)
    {
        if (Music.instancia != null)
        {
            Music.instancia.GetComponent<AudioSource>().volume = valor;

        }

        PlayerPrefs.SetFloat("volumen", valor);
    }
}
