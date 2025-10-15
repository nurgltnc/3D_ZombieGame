using UnityEngine;

public class GetStatue : MonoBehaviour
{
    public GameObject actionKey;
    public GameObject activeCross;
    public GameObject text;
    public GameObject statue;
    public bool isTaken;
    public float theDistance;
    public ChestOpen chest;
    public bool isOpen;

    void Start()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
        text.SetActive(false);
        isTaken = false;
        
    }

    
    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;
        isOpen = chest.isOpen;
    }

    private void OnMouseOver()
    {
        if(theDistance < 2 && isOpen)
        {
            actionKey.SetActive(true);
            activeCross.SetActive(true);
            text.SetActive(true);

            if (Input.GetButtonDown("Action"))
            {
                actionKey.SetActive(false);
                activeCross.SetActive(false);
                text.SetActive(false);
                isTaken = true;
                statue.SetActive(false );

            }
        }
    }
    void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
        text.SetActive(false);
    }
}
