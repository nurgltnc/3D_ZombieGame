using System.Collections;
using UnityEngine;

public class ClooseDoor : MonoBehaviour
{
    public float theDistance;
    public GameObject actionKey;
    public GameObject closedDoorText;
    public float waitSeconds = 1.5f;
    public AudioSource doorSound;
    public GameObject activeCross;

    private void Start()
    {
        closedDoorText.SetActive(false);
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;

    }

    void OnMouseOver()
    {
        if (theDistance <= 2)
        {
            actionKey.SetActive(true);
            activeCross.SetActive(true);
            
        }
        else
        {
            closedDoorText.SetActive(false);
            actionKey.SetActive(false);
            activeCross.SetActive(false);
        }
        if (Input.GetButton("Action"))
        {
            if (theDistance <= 2)
            {
                actionKey.SetActive(false);
                closedDoorText.SetActive(true);
                StartCoroutine(ClosedDoor());
                doorSound.Play();
            }
        }
    }

    private void OnMouseExit()
    {
        closedDoorText.SetActive(false);
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
    IEnumerator ClosedDoor()
    {
        yield return new WaitForSeconds(waitSeconds); 
        closedDoorText.SetActive(false );   
    }
}
