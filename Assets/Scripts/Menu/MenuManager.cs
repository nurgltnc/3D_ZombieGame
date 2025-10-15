using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Fade (Animation)")]
    public Animation fadeAnimation;        // RawImage üzerindeki Animation component
    public string fadeClipName = "FadeOut"; // Klip adý (Inspector'daki ile ayný)

    [Header("Flash")]
    public GameObject flashImage;          // Flash görseli (UI Image)
    public GameObject flashImageLater;
    public float flashDuration = 0.3f;

    public GameObject newGameB, continueB, settingsB, exitB;
    public GameObject hintText, hintText2, loadingText;
    bool inProgress;
    public GameObject loadButton;
    public int loadInt;

    [Header("Settings")]
    public GameObject settingsPanel; // Canvas altýndaki panel, kapalý baþlasýn
    public Button backButtonInSettings;

    void Start()
    {
        loadInt = PlayerPrefs.GetInt("AutoSave");
        if (loadInt > 0)
        {
            loadButton.SetActive(true);
        }

        if (flashImage) flashImage.SetActive(false);
        if (flashImageLater) flashImageLater.SetActive(false);
        hintText.SetActive(false);
        hintText2.SetActive(false);
        loadingText.SetActive(false);
        // Fade son karede siyah kalsýn:
        if (fadeAnimation) fadeAnimation.wrapMode = WrapMode.ClampForever;
        if (settingsPanel) settingsPanel.SetActive(false);
        if (backButtonInSettings) backButtonInSettings.onClick.AddListener(CloseSettings);
    }

    public void NewGameButton()
    {
        if (!inProgress) StartCoroutine(NewGameFlow());
    }

    IEnumerator NewGameFlow()
    {
        inProgress = true;
        if (newGameB) newGameB.SetActive(false);
        if (continueB) continueB.SetActive(false);
        if (settingsB) settingsB.SetActive(false);
        if (exitB) exitB.SetActive(false);

        // 1) FADE OUT animasyonunu oynat
        fadeAnimation.Play(fadeClipName);

        yield return new WaitForSeconds(1f);
        hintText.SetActive(true);
        loadingText.SetActive(true);

        yield return new WaitForSeconds(3f);

        // 2) FLASH (üstte görünsün)
        if (flashImage)
        {
            flashImage.transform.SetAsLastSibling(); // ayný Canvas'ta ise üste al
            flashImage.SetActive(true);
            yield return new WaitForSecondsRealtime(flashDuration);
            flashImage.SetActive(false);
        }
        flashImageLater.SetActive(true);
        // 3) SAHNEYÝ YÜKLE
        SceneManager.LoadScene(1);
        inProgress = false;
    }

    public void LoadGameButton()
    {
        
        if (!inProgress) StartCoroutine(LoadGame());
    }
    IEnumerator LoadGame()
    {
        inProgress = true;
        if (newGameB) newGameB.SetActive(false);
        if (continueB) continueB.SetActive(false);
        if (settingsB) settingsB.SetActive(false);
        if (exitB) exitB.SetActive(false);

        
        fadeAnimation.Play(fadeClipName);

        yield return new WaitForSeconds(1f);
        hintText2.SetActive(true);
        loadingText.SetActive(true);

        yield return new WaitForSeconds(3f);

        
        if (flashImage)
        {
            flashImage.transform.SetAsLastSibling(); 
            flashImage.SetActive(true);
            yield return new WaitForSecondsRealtime(flashDuration);
            flashImage.SetActive(false);
        }
        flashImageLater.SetActive(true);
        
        SceneManager.LoadScene(loadInt);
    }
    public void Settings()
    {
        if (inProgress) return;
        // Menü butonlarýný gizlemek isterseniz:
        if (newGameB) newGameB.SetActive(false);
        if (continueB) continueB.SetActive(false);
        if (settingsB) settingsB.SetActive(false);
        if (exitB) exitB.SetActive(false);

        if (settingsPanel) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel) settingsPanel.SetActive(false);
        // Menü butonlarýný geri göster
        if (newGameB) newGameB.SetActive(true);
        if (continueB) continueB.SetActive(true);
        if (settingsB) settingsB.SetActive(true);
        if (exitB) exitB.SetActive(true);
    }
}
