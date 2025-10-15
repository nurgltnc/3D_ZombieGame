using UnityEngine;

public class ChestOpen : MonoBehaviour
{
    public float theDistance;
    public GameObject actionKey;
    public GameObject chest;
    public AudioSource chestSound;
    public GameObject activeCross;
    public bool isOpen;

    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;
    }

    void OnMouseOver()
    {
        if (theDistance <= 2 && !isOpen)
        {
            actionKey.SetActive(true);
            activeCross.SetActive(true);
        }
        else
        {
            actionKey.SetActive(false);
            activeCross.SetActive(false);
        }

        if (Input.GetButton("Action"))
        {
            if (theDistance < 2)
            {
                actionKey.SetActive(false);
                var anim = chest.GetComponent<Animation>();
                anim.Play("ChestOpen");
                isOpen = true;
                chestSound.Play();
            }
        }
    }

    private void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
}
