using UnityEngine;
using System.Collections;
public class GetFlashLight : MonoBehaviour
{
    public static bool isFlashTaken = false;

    public float theDistance;
    public GameObject actionKey;
    public GameObject flashLight;
    public GameObject getFlashText;
    public GameObject activeCross;
    public GameObject glowingEffect;
    public GameObject realFlashLight;
    public GameObject flashActivison;

    private void Start()
    {
        getFlashText.SetActive(false);
        actionKey.SetActive(false);
        activeCross.SetActive(false);
        realFlashLight.SetActive(false);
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
                isFlashTaken = true;

                actionKey.SetActive(false);
                activeCross.SetActive(false);

                getFlashText.SetActive(true);
                flashActivison.SetActive(true);
                StartCoroutine(KeyTakenText()); // önce coroutine
                flashLight.GetComponent<MeshRenderer>().enabled = false;
                glowingEffect.SetActive(false);
                realFlashLight.SetActive(true) ;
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
        getFlashText.SetActive(false);
        flashActivison.SetActive(false);
    }
}
