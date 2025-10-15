using UnityEngine;

public class BrokenSceen : MonoBehaviour
{

    public GameObject screenEffect;
    void Start()
    {
        screenEffect.SetActive(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            screenEffect.SetActive(true);
        }
    }
    private void OnTriggerExit(Collider other)
    {
        screenEffect.SetActive(false) ;
    }
}
