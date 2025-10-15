using UnityEngine;

public class Paper : MonoBehaviour
{

    public GameObject paperPanel;
    public GameObject realPaper;
    void Start()
    {
        paperPanel.SetActive(false);
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            paperPanel.SetActive(true);
            realPaper.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            paperPanel.SetActive(false);
            realPaper.SetActive(true);
        }
    }
}


