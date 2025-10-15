using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;


public class DeadManager : MonoBehaviour
{
    public GameObject restartButton;
    public GameObject menuButton;
    public GameObject exitButton;
    public GameObject deadText;
    public GameObject exitText;   
    public int loadInt;
    [Header("Fade (Animation)")]
    public Animation fadeAnimation;        // RawImage üzerindeki Animation component
    public string fadeClipName = "FadeOut"; // Klip adý (Inspector'daki ile ayný)

    [Header("Flash")]
    public GameObject flashImage;          // Flash görseli (UI Image)
    public GameObject flashImageLater;
    public float flashDuration = 0.3f;
    public GameObject hintText, loadingText;
    bool inProgress;

    void Start()
    {
        loadInt = PlayerPrefs.GetInt("AutoSave");

        if (flashImage) flashImage.SetActive(false);
        if (flashImageLater) flashImageLater.SetActive(false);
        hintText.SetActive(false);
        
        loadingText.SetActive(false);
        exitText.SetActive(false);
        if (fadeAnimation) fadeAnimation.wrapMode = WrapMode.ClampForever;
    }

    
    public void RestartButton()
    {
        if (!inProgress) StartCoroutine(RestartFlow());
    }

    IEnumerator RestartFlow()
    {
        inProgress = true;
        if(deadText) deadText.SetActive(false);
        if (restartButton) restartButton.SetActive(false);
        if (menuButton) menuButton.SetActive(false);
        if (exitButton) exitButton.SetActive(false);

        
        fadeAnimation.Play(fadeClipName);

        yield return new WaitForSeconds(1f);
        hintText.SetActive(true);
        loadingText.SetActive(true);

        yield return new WaitForSeconds(3f);

        
        if (flashImage)
        {
            flashImage.transform.SetAsLastSibling(); // ayný Canvas'ta ise üste al
            flashImage.SetActive(true);
            yield return new WaitForSecondsRealtime(flashDuration);
            flashImage.SetActive(false);
        }
        flashImageLater.SetActive(true);
        
        SceneManager.LoadScene(1);
        inProgress = false;
    }
    public void ToMainMenu()
    {
        if (!inProgress) StartCoroutine(MainMenu());
    }
    IEnumerator MainMenu()
    {
        inProgress = true;
        if (deadText) deadText.SetActive(false);
        if (restartButton) restartButton.SetActive(false);
        if (menuButton) menuButton.SetActive(false);
        if (exitButton) exitButton.SetActive(false);


        fadeAnimation.Play(fadeClipName);

        yield return new WaitForSeconds(1f);
        hintText.SetActive(true);
        loadingText.SetActive(true);

        yield return new WaitForSeconds(3f);


        if (flashImage)
        {
            flashImage.transform.SetAsLastSibling(); // ayný Canvas'ta ise üste al
            flashImage.SetActive(true);
            yield return new WaitForSecondsRealtime(flashDuration);
            flashImage.SetActive(false);
        }
        flashImageLater.SetActive(true);

        SceneManager.LoadScene(3);
        inProgress = false;
    }

    public void ExitGame()
    {
        StartCoroutine(Quit()); 
    }
    IEnumerator Quit()
    {
        if (deadText) deadText.SetActive(false);
        if (restartButton) restartButton.SetActive(false);
        if (menuButton) menuButton.SetActive(false);
        if (exitButton) exitButton.SetActive(false);
        if(hintText) hintText.SetActive(false); 
        exitText.SetActive(true);
        yield return new WaitForSeconds(2f);
        Application.Quit();
    }
}
