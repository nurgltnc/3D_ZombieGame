using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class GetPowercell : MonoBehaviour
{

    public GameObject activisionKey;
    public GameObject activisionText;
    public GameObject getPowercellText;
    public GameObject powercell;
    public GameObject activeCross;
    public float theDistance;
    public AudioSource Pickup;
    public AudioClip pickUp;

    public bool isTaken = false;
    void Start()
    {
        activisionKey.SetActive(false);
        activisionText.SetActive(false);
        activeCross.SetActive(false);
    }

    
    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;
    }

    private void OnMouseOver()
    {
        if (theDistance < 2 && !isTaken)
        {
            activisionKey.SetActive(true);
            activisionText.SetActive(true);
            activeCross.SetActive(true);
            if (Input.GetButton("Action"))
            {
                activisionKey.SetActive(false);
                activisionText.SetActive(false);
                activeCross.SetActive(true) ;
                isTaken = true;
                AudioSource.PlayClipAtPoint(pickUp, transform.position, 1f);
                getPowercellText.SetActive(true);
                StartCoroutine(GetPowercellText()); // önce coroutine
                powercell.GetComponent<MeshRenderer>().enabled = false;
                powercell.GetComponent<BoxCollider>().enabled = false;
            }
        }
    }
    void OnMouseExit()
    {
        activisionKey.SetActive(false);
        activisionText.SetActive(false);
        activeCross.SetActive(false);
    }

    IEnumerator GetPowercellText()
    {
        yield return new WaitForSeconds(2f);
        getPowercellText.SetActive(false);
    }
}
