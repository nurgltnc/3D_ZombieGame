using System.Collections;
using UnityEngine;

public class GetKey : MonoBehaviour
{
    public static bool isKeyTaken = false;
    public float theDistance;
    public GameObject actionKey;
    public GameObject key;
    public GameObject getKeyText;
    public GameObject activeCross;
    public GameObject glowingEffect;

    private void Start()
    {
        getKeyText.SetActive(false);
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }

    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;
    }

    void OnMouseOver()
    {
        if (theDistance <= 1.3f)
        {
            actionKey.SetActive(true);
            activeCross.SetActive(true);

            if (Input.GetButtonDown("Action"))
            {
                isKeyTaken = true;

                actionKey.SetActive(false);
                activeCross.SetActive(false);

                getKeyText.SetActive(true);
                StartCoroutine(KeyTakenText()); // önce coroutine
                key.GetComponent<MeshRenderer>().enabled = false;
                glowingEffect.SetActive(false);
            }
        }
        else
        {
            actionKey.SetActive(false);
            activeCross.SetActive(false);
        }
    }

    void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }

    IEnumerator KeyTakenText()
    {
        yield return new WaitForSeconds(2f);
        getKeyText.SetActive(false);
    }
}
