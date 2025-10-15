using UnityEngine;
using UnityEngine.AI;

public class DrawrOpen : MonoBehaviour
{
    public float theDistance;
    public GameObject actionKey;
    public GameObject drawer;
    //public AudioSource drawerSound;
    public GameObject activeCross;
    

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
            actionKey.SetActive(false);
            activeCross.SetActive(false);
        }

        if (Input.GetButton("Action"))
        {
            if (theDistance < 2)
            {
                actionKey.SetActive(false);
                var anim = drawer.GetComponent<Animation>();
                anim.Play("Drawr");
                
                //drawerSound.Play();
            }
        }
    }

    private void OnMouseExit()
    {
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
}
