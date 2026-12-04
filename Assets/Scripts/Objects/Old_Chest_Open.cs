using UnityEngine;
using System.Collections;

public class Old_Chest_Open : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public GetCross getCross;

    [Header("UI")]
    public GameObject actionKey;
    public GameObject openChestText;

    [Header("Animation")]
    public Animator chestAnimator;
    public string openTriggerName = "Open";

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip openChestClip;

    [Header("Trigger")]
    public Collider triggerCollider;   // 🔥 SADECE trigger collider

    private bool playerInRange = false;
    private bool isOpened = false;
    private bool isBusy = false;

    private void Start()
    {
        actionKey.SetActive(false);
        openChestText.SetActive(false);
    }

    private void Update()
    {
        if (!playerInRange || isOpened || isBusy)
            return;

        if (Input.GetKeyDown(KeyCode.E) && getCross.isCrossTaken)
        {
            StartCoroutine(OpenChest());
        }
    }

    private IEnumerator OpenChest()
    {
        isBusy = true;
        isOpened = true;

        actionKey.SetActive(false);

        // 🔥 Trigger collider’ı KAPAT
        if (triggerCollider != null)
            triggerCollider.enabled = false;

        // Animasyon + Ses
        chestAnimator.SetTrigger(openTriggerName);
        audioSource.PlayOneShot(openChestClip);

        openChestText.SetActive(true);

        yield return new WaitForSeconds(3.2f);

        openChestText.SetActive(false);

        isBusy = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpened)
        {
            playerInRange = true;
            actionKey.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            actionKey.SetActive(false);
        }
    }
}
