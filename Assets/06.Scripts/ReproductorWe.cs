using UnityEngine;
using UnityEngine.Video;

public class ReproductorWe : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string nombreArchivo = "intro.mp4"; // Exactamente igual al archivo en StreamingAssets

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = Application.streamingAssetsPath + "/" + nombreArchivo;

        // Los navegadores bloquean el autoplay si tiene sonido. 
        // Lo silenciamos al inicio para asegurar que arranque visualmente:
        videoPlayer.SetDirectAudioMute(0, true);

        videoPlayer.prepareCompleted += VideoListo;
        videoPlayer.Prepare();
    }

    void VideoListo(VideoPlayer source)
    {
        source.Play();
    }

    // Conecta esta función a un botón "Activar Sonido" o "Empezar"
    public void ActivarSonido()
    {
        videoPlayer.SetDirectAudioMute(0, false);
        if (!videoPlayer.isPlaying)
            videoPlayer.Play();
    }
}
