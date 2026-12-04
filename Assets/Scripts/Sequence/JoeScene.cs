using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;


public class JoeScene : MonoBehaviour
{
    public bool isComplited = false;
    
    [Header("Video")]
    public VideoPlayer videoPlayer;
    public GameObject videoScreen;
    public RenderTexture videoRT;
    [Header("Player Control Scripts")]
    public MonoBehaviour[] playerControlScripts;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip audioClip;

    [Header("UI")]
    public GameObject infoText;
    [Header("Scene Transition")]
    public string endSceneName = "A-17_End";
    public float delayBeforeLoad = 3f;

    private bool hasPlayed = false;

    void Start()
    {
        if (videoScreen != null)
            videoScreen.SetActive(false);

        if (infoText != null)
            infoText.SetActive(false);
       

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.loopPointReached += OnVideoFinished;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed)
            return;

        if (!other.CompareTag("Player"))
            return;

        Debug.Log("VIDEO TRIGGER ENTERED");

        hasPlayed = true;
        StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        TogglePlayerControls(false);

        if (videoScreen != null)
            videoScreen.SetActive(true);
        
        videoPlayer.Prepare();
        while (!videoPlayer.isPrepared)
            yield return null;

        videoPlayer.Play();

        if (audioSource != null && audioClip != null)
            audioSource.PlayOneShot(audioClip);
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("VIDEO FINISHED");

        vp.loopPointReached -= OnVideoFinished;

        // 🎥 VideoPlayer kapat
        vp.Stop();
        vp.targetTexture = null;
        vp.enabled = false;

        // 🧼 RenderTexture'ı temizle (KRİTİK NOKTA)
        if (videoRT != null)
        {
            RenderTexture.active = videoRT;
            GL.Clear(true, true, Color.clear);
            RenderTexture.active = null;
        }

        // 🖼 Video ekranını kapat
        if (videoScreen != null)
            videoScreen.SetActive(false);

        TogglePlayerControls(true);

        StartCoroutine(LoadEndScene());
    }




    IEnumerator ShowInfoText()
    {
        infoText.SetActive(true);
        
        yield return new WaitForSeconds(3f);
        infoText.SetActive(false);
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
    IEnumerator LoadEndScene()
    {
        yield return new WaitForSeconds(delayBeforeLoad);

        SceneManager.LoadScene(endSceneName);
    }

}