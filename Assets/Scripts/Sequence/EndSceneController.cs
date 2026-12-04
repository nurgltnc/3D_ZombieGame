using UnityEngine;
using UnityEngine.SceneManagement;

public class EndSceneController : MonoBehaviour
{
    [Header("Scene")]
    public string endingSceneName = "Ending"; // animasyonlu orman sahnesi

    // ❌ AYRIL
    public void Disconnect()
    {
        Debug.Log("ENDING: DISCONNECT");
        Application.Quit();
    }

    // ✅ KAL
    public void ContinueConnection()
    {
        Debug.Log("ENDING: CONTINUE");
        SceneManager.LoadScene(endingSceneName);
    }
}
