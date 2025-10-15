using System.Collections;
using UnityEngine;

public class Med : MonoBehaviour
{
    

    public float theDistance;
    public GameObject actionKey;

    public GameObject medkitBox;

    public GameObject activeCross;
    public GameObject fullText;

    PlayerHealth player;
    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        player = playerObj.GetComponent<PlayerHealth>();
        actionKey.SetActive(false);
        activeCross.SetActive(false);
        fullText.SetActive(false);
    }

    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;
    }

    void OnMouseOver()
    {
        if (theDistance <= 5f)
        {
            if (player.currentHealth == 100)
            {
                actionKey.SetActive(false);
                activeCross.SetActive(true);
                fullText.SetActive(true);
                StartCoroutine(Full());
            }
            else if(player.currentHealth < 100)// Can 100 deðilse sadece medkiti kullanabilsin
            {
                actionKey.SetActive(true);
                activeCross.SetActive(true);
                fullText.SetActive(false); // Tam dolu uyarýsý gösterme
            }

            if (Input.GetButtonDown("Action"))
            {
                if (player.currentHealth < 100)
                {
                    player.currentHealth += 25;
                    player.healthBarSlider.value = player.currentHealth;
                    player.UpdateText();

                    actionKey.SetActive(false);
                    activeCross.SetActive(false);

                    Destroy(medkitBox);
                }
            }
        }
        else
        {
            actionKey.SetActive(false);
            activeCross.SetActive(false);
            fullText.SetActive(false);
        }
    }


    void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
    IEnumerator Full()
    {
        yield return new WaitForSeconds(2f);
        if (fullText != null)
            fullText.SetActive(false);
    }

}
