using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
public class ExitLevel : MonoBehaviour
{

    public float theDistance;
    public GameObject actionKey;
    public GameObject actionText;
    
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
                SceneManager.LoadScene(4);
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
