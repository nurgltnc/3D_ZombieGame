using UnityEngine;

public class GetAmmo : MonoBehaviour
{
    public static bool isKeyTaken = false;

    public float theDistance;
    public GameObject actionKey;

    public GameObject pistol;
    
    public GameObject activeCross;
    public GameObject ammoBox;
    public AudioSource Pickup;
    public AudioClip pickUp;
    private void Start()
    {
        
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
                var pistolScript = pistol.GetComponent<Pistol>();
                pistolScript.carriedAmmo += 8;

                // Ses: obje yok olsa bile çalsýn
                AudioSource.PlayClipAtPoint(pickUp, transform.position, 1f);

                pistolScript.UpdateAmmoUI();

                GetComponent<BoxCollider>().enabled = false;
                actionKey.SetActive(false);
                activeCross.SetActive(false);

                Destroy(ammoBox); // veya Destroy(ammoBox, pickUp.length);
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
