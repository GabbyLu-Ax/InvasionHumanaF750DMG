using UnityEngine;

public class Music : MonoBehaviour
{
    public static Music instancia;
    private void Awake()
    {
        if (instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
        GetComponent<AudioSource>().volume = PlayerPrefs.GetFloat("volumen", 0.4f);
    }
}
