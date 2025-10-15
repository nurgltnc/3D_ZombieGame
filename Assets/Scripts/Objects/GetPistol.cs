using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public static bool isKeyTaken = false;

    public float theDistance;
    public GameObject actionKey;

    public GameObject pistol;
    public GameObject realPistol;
    public GameObject activeCross;
    public GameObject ammoPanel;
    public AudioSource Pickup;
    public AudioClip pickUp;
    private void Start()
    {
        ammoPanel.SetActive(false);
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
                this.gameObject.GetComponent<BoxCollider>().enabled = false;
                
                AudioSource.PlayClipAtPoint(pickUp, transform.position, 1f);
                actionKey.SetActive(false);
                activeCross.SetActive(false);
                realPistol.SetActive(true) ;
                ammoPanel.SetActive(true);
                Destroy(pistol);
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

}
