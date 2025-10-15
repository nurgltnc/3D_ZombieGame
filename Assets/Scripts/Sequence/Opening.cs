using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;
using TMPro;

public class Opening : MonoBehaviour
{
    public GameObject player;
    public GameObject fadeScreen;
    public TextMeshProUGUI textBox;

    // ---- SES ----
    public AudioSource audioSource;        // Inspector'dan ver (bu obje üzerinde)
    public AudioClip wakeUpClip;           // Çalýnacak kýsa efekt
    public bool muteOthersDuringCutscene = true; // Cutscene boyunca diðer sesleri sustur

    void Start()
    {
        // Oyuncu hareketini kilitle ve ekraný karart
        var fpcComp = player != null ? player.GetComponent<FirstPersonController>() : null;
        if (fpcComp != null) fpcComp.enabled = false;
        if (fadeScreen != null) fadeScreen.SetActive(true);

        // AudioSource hazýrlýðý
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.ignoreListenerPause = true; // Pause'da bile çalsýn
            audioSource.spatialBlend = 0f;          // 2D: merkezden gelsin
        }

        // Diðer sesleri sustur
        if (muteOthersDuringCutscene) AudioListener.pause = true;

        // Efekti hemen çal (cutscene baþý)
        if (audioSource != null && wakeUpClip != null)
            audioSource.PlayOneShot(wakeUpClip, 0.8f);

        StartCoroutine(ScenePlayer());
    }

    IEnumerator ScenePlayer()
    {
        yield return new WaitForSeconds(2f);

        if (textBox == null) Debug.LogError("textBox atanmadý!");
        else textBox.text = "N-Neler oluyor Neredeyim ben?";

        yield return new WaitForSeconds(3f);

        if (textBox != null) textBox.text = "";
        if (fadeScreen != null) fadeScreen.SetActive(false);

        // Oyuncu kontrolünü aç
        if (player == null) Debug.LogError("player atanmadý!");
        else
        {
            var fpc = player.GetComponent<FirstPersonController>();
            if (fpc == null) Debug.LogError("player'da FirstPersonController yok!");
            else fpc.enabled = true;
        }

        // Cutscene bitti: diðer sesleri geri aç
        if (muteOthersDuringCutscene) AudioListener.pause = false;
    }
}
