using UnityEngine;

public class EndingSceneReset : MonoBehaviour
{
    void Awake()
    {
        // ⏱ Zamanı normale al
        Time.timeScale = 1f;

        // 🖱 Cursor'u serbest bırak
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 🎮 FPS controller'ları kapat
        var fpsControllers = FindObjectsOfType<MonoBehaviour>();
        foreach (var c in fpsControllers)
        {
            if (c.GetType().Name.Contains("FirstPerson"))
                c.enabled = false;
        }
    }
}
