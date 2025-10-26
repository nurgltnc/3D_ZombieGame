using UnityEngine;
using UnityEngine.AI;

public class Gate : MonoBehaviour
{
    private Animator anim;
    public AudioSource GateSound;
    private NavMeshObstacle obstacle;
    private bool playerInside = false;

    void Start()
    {
        anim = GetComponent<Animator>();

        obstacle = GetComponent<NavMeshObstacle>();
        if (!obstacle) obstacle = gameObject.AddComponent<NavMeshObstacle>();
        obstacle.carving = true;
        obstacle.carveOnlyStationary = false;
        obstacle.enabled = true; // baþlangýçta kapalýysa engel açýk
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || playerInside) return;

        playerInside = true;
        anim.ResetTrigger("Close");
        anim.SetTrigger("Open");        // <-- Tek seferlik tetik
        if (GateSound) GateSound.Play();
        obstacle.enabled = false;       // açýlýnca ajanlar geçebilsin
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player") || !playerInside) return;

        playerInside = false;
        anim.ResetTrigger("Open");
        anim.SetTrigger("Close");       // <-- Tek seferlik tetik
        obstacle.enabled = true;        // kapanýnca engel olsun
    }
}
