using TMPro;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using System.Collections;
public class scene2_opening : MonoBehaviour
{
    public GameObject player;
    public GameObject fadeScreen;
    public TextMeshProUGUI textBox;
    public GameObject infoText;


    void Start()
    {
        infoText.SetActive(false);
        // Oyuncu hareketini kilitle ve ekraný karart
        var fpcComp = player != null ? player.GetComponent<FirstPersonController>() : null;
        if (fpcComp != null) fpcComp.enabled = false;
        if (fadeScreen != null) fadeScreen.SetActive(true);
        // Oyuncu kontrolünü kapat
        if (player == null) Debug.LogError("player atanmadý!");
        else
        {
            var fpc = player.GetComponent<FirstPersonController>();
            if (fpc == null) Debug.LogError("player'da FirstPersonController yok!");
            else fpc.enabled = false;
        }

        

        StartCoroutine(ScenePlayer());
    }

    IEnumerator ScenePlayer()
    {
        yield return new WaitForSeconds(2f);

        if (textBox == null) Debug.LogError("textBox atanmadý!");
        else textBox.text = "Buraya nasýl geldim, Gerçek mi burasý ?";

        yield return new WaitForSeconds(3f);

        if (textBox != null) textBox.text = "";
        if (fadeScreen != null) fadeScreen.SetActive(false);
        yield return new WaitForSeconds(2f);
        // Oyuncu kontrolünü aç
        if (player == null) Debug.LogError("player atanmadý!");
        else
        {
            var fpc = player.GetComponent<FirstPersonController>();
            if (fpc == null) Debug.LogError("player'da FirstPersonController yok!");
            else fpc.enabled = true;
        }
        yield return new WaitForSeconds(2f);
        infoText.SetActive(true);
        yield return new WaitForSeconds(3f);
        infoText.SetActive(false);

    }
}
