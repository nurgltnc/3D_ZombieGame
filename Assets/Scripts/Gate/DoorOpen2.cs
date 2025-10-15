using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AI;
public class DoorOpen2 : MonoBehaviour
{
    public float theDistance;
    public GameObject actionKey;
    public GameObject actionText;
    public GameObject hinge;
    public AudioSource doorSound;
    public GameObject activeCross;
    public NavMeshObstacle doorObstacle;
    void Update()
    {
        theDistance = PlayerRay.distanceFromTarget;

    }

    void OnMouseOver()
    {
        if (theDistance <= 2)
        {
            actionKey.SetActive(true);
            actionText.SetActive(true);
            activeCross.SetActive(true);
        }
        else
        {
            actionText.SetActive(false);
            actionKey.SetActive(false);
            activeCross.SetActive(false);   
        }
        if (Input.GetButton("Action"))
        {
            if (theDistance < 2)
            {
                this.gameObject.GetComponent<BoxCollider>().enabled = false;
                actionText.SetActive(false);
                actionKey.SetActive(false);
                hinge.GetComponent<Animation>().Play("Door1");
                doorSound.Play();

                if (doorObstacle != null)
                {
                    doorObstacle.carving = false;
                }
            }
        }
    }

    private void OnMouseExit()
    {
        actionText.SetActive(false);
        actionKey.SetActive(false);
        activeCross.SetActive(false);
    }
}
