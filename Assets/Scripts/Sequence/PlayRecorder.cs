using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class PlayRecorder : MonoBehaviour
{
    [Header("References")]
    public OpenRecorder recorder;          // Recorder objendeki script
    public VideoPlayer videoPlayer;        // Sahnedeki VideoPlayer
    public GameObject videoScreen;         // Ýstersen Canvas/RawImage veya panel (opsiyonel)

    [Header("Player Control Scripts")]
    public MonoBehaviour[] playerControlScripts; // Hareket, mouse look vs.

    private bool hasPlayed = false;        // Video sadece 1 kez oynasýn

    [Header("Sound Effect")]
    public AudioSource audioSource;
    public AudioClip audioClip;

    public bool isVideoFinished;
    public GameObject infoText;
    void Start()
    {
        if (videoScreen != null)
            videoScreen.SetActive(false);
        isVideoFinished = false;
        infoText.SetActive(false);
        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            // Video bittiðinde tetiklenecek event
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }

    void Update()
    {
        // Recorder açýldýysa ve henüz video oynatýlmadýysa
        if (!hasPlayed && recorder != null && recorder.isOpen)
        {
            StartCoroutine(PlayCutscene());
        }
        
    }

    private IEnumerator PlayCutscene()
    {
        hasPlayed = true; // Bir daha tetiklenmesin

        // Player kontrolünü kapat
        TogglePlayerControls(false);

        // Video ekranýný aç (Canvas/panel kullanýyorsan)
        if (videoScreen != null)
            videoScreen.SetActive(true);

        if (videoPlayer != null)
        {
            // Videoyu hazýrlamasýný bekle
            videoPlayer.Prepare();
            while (!videoPlayer.isPrepared)
            {
                yield return null;
            }

            // Video oynat
            videoPlayer.Play();

            //sesi oynat
            audioSource.PlayOneShot(audioClip);
        }
    }
    IEnumerator Played()
    {
        infoText.SetActive(true);
        yield return new WaitForSeconds(3f);
        infoText.SetActive(false);
    }
    private void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("OnVideoFinished CALLED");

        if (videoScreen != null)
            videoScreen.SetActive(false);

        TogglePlayerControls(true);

        // Eðer Camera Near Plane kullanýyorsan:
        vp.targetCameraAlpha = 0f;
        vp.Stop();
        isVideoFinished= true;
        if (isVideoFinished)
        {
            StartCoroutine(Played());
        }
    }


    private void TogglePlayerControls(bool enable)
    {
        if (playerControlScripts == null) return;

        foreach (var script in playerControlScripts)
        {
            if (script != null)
                script.enabled = enable;
        }
    }

    
}
