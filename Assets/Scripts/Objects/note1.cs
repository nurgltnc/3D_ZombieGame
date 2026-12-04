using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class note1 : MonoBehaviour
{
    public GameObject actionKey;
    public GameObject activeCross;
    public GameObject dropText;
    public GameObject Panel;
    public bool isOpen;
    public float theDistance;
    public FirstPersonController playerScript;

    void Start()
    {
        actionKey.SetActive(false);
        Panel.SetActive(false);
        activeCross.SetActive(false);
        dropText.SetActive(false);
        isOpen = false;
    }

    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;
        if (Input.GetKeyDown(KeyCode.G))
        {
            playerScript.enabled = true;
            Panel.SetActive(false);
            isOpen = false;
            dropText.SetActive(false);
        }
    }

    private void OnMouseOver()
    {
        if (theDistance <= 2f)
        {
            Debug.Log("distance");
            actionKey.SetActive(true);
            activeCross.SetActive(true);

            if (Input.GetKeyDown(KeyCode.E))
            {
                actionKey.SetActive(false);
                activeCross.SetActive(false);
                Panel.SetActive(true);
                isOpen = true;
                playerScript.enabled = false;
                dropText.SetActive(true);
            }
        }
        else
        {
            Panel.SetActive(false);
        }
    }
    void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);

    }
}
