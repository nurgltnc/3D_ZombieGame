using UnityEngine;
using System.Collections;
using UnityStandardAssets.Characters.FirstPerson;
public class GetCross : MonoBehaviour
{
    public bool isCrossTaken = false;
    public GameObject player;
    [Header("UI")]
    public GameObject actionKey;       // E bas
    public GameObject getCrossText;     // Alındı yazısı

    [Header("Visual")]
    public GameObject glowingEffect;
    public GameObject cross;
    [Header("Animation")]
    public Animation crossAnimation;
    public AnimationClip getCrossClip;

    [Header("Audio")]
    public AudioSource AudioSource;
    public AudioClip AudioClip;

    private bool playerInRange = false;
    private bool isTaking = false;

    private void Start()
    {
        actionKey.SetActive(false);
        getCrossText.SetActive(false);
        var fpc = player.GetComponent<FirstPersonController>();
        crossAnimation.clip = getCrossClip;
    }

    private void Update()
    {
        if (playerInRange && !isTaking)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                StartCoroutine(TakeCross());
            }
        }
    }

    IEnumerator TakeCross()
    {
        isTaking = true;
        isCrossTaken = true;
        var fpc = player.GetComponent<FirstPersonController>();
        actionKey.SetActive(false);
        glowingEffect.SetActive(false);

        // 🔥 ANIMATION OYNAT
        fpc.enabled = false;
        crossAnimation.Play(getCrossClip.name);
        AudioSource.PlayOneShot(AudioClip);
        // animasyon süresi kadar bekle
        yield return new WaitForSeconds(6f);
        cross.SetActive(false);
        fpc.enabled = true;
        getCrossText.SetActive(true);
        yield return new WaitForSeconds(2f);

        getCrossText.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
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
