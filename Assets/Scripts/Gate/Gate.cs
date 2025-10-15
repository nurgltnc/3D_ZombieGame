using UnityEngine;

public class Gate : MonoBehaviour
{
    Animator anim;
    public AudioSource GateSound;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    bool playerInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !playerInside)
        {
            playerInside = true;
            anim.SetBool("Gate", true);
            GateSound.Play();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && playerInside)
        {
            playerInside = false;
            anim.SetBool("Gate", false);
        }
    }


}
