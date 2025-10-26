using TMPro;
using UnityEngine;
using System.Collections;

public class DirectionLetterController : MonoBehaviour
{
    [Header("Refs")]
    public GameObject panel;          // DLetter1 panel (Hierarchy’den sürükle)
    public TextMeshProUGUI textBox;   // DLetter1/TextBox

    [Header("Behavior")]
    public float showSeconds = 10f;

    // Paneli göster ve süre dolunca kapat
    public void ShowWakeupText()
    {
        if (panel) panel.SetActive(true);
        // Metni editörden verdiysen dokunma; boþsa istersen aþaðýyý aç:
        // if (textBox && string.IsNullOrEmpty(textBox.text))
        //     textBox.text = "Sinyal zayýf... baðlantý sürüyor.\nUyanýþ tamamlandý.\nBir kayýt cihazý bulman gerekiyor.";

        StopAllCoroutines();
        StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        if (panel) panel.SetActive(true);
        yield return new WaitForSeconds(showSeconds);
        if (panel) panel.SetActive(false);
    }
}
