using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using TMPro;
using UnityStandardAssets.Characters.FirstPerson;

public class DeerSequence : MonoBehaviour
{
    [Header("References")]
    private GameObject player;
    private FirstPersonController fpc;
    public Camera playerCamera;

    [Header("Deer")]
    public Animator deerAnimator;
    public NavMeshAgent agent;
    public Transform escapeTarget;

    [Header("UI & Audio")]
    public TextMeshProUGUI storyText;
    //public AudioSource deerSound;

    [Header("Cinematic Settings")]
    public float lookDuration = 4f;
    public float rotateSpeed = 2f;
    public float zoomFOV = 55f; // Default genelde 60

    private bool sequencePlayed = false;

    // Cache
    private Quaternion camStartRot;
    private float camStartFOV;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Player bulunamadı!");
            enabled = false;
            return;
        }

        fpc = player.GetComponent<FirstPersonController>();
        if (fpc == null)
        {
            Debug.LogError("FirstPersonController yok!");
            enabled = false;
            return;
        }
    }

    private void Start()
    {
        if (agent != null)
            agent.isStopped = true;

        if (deerAnimator != null)
            deerAnimator.SetBool("isWalking", false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (sequencePlayed) return;
        if (!other.CompareTag("Player")) return;

        sequencePlayed = true;
        StartCoroutine(SequenceRoutine());
    }

    IEnumerator SequenceRoutine()
    {
        // 1️⃣ PLAYER KONTROLÜNÜ KAPAT
        fpc.enabled = false;

        // 2️⃣ Kamera başlangıç değerlerini al
        camStartRot = playerCamera.transform.rotation;
        camStartFOV = playerCamera.fieldOfView;

        // 3️⃣ Kamerayı geyiğe döndür + hafif zoom
        yield return StartCoroutine(LookAtDeer(true));

        // 4️⃣ Metin + ses
        if (storyText != null)
        {
            storyText.text = "Ormanın içinden sana bakan bir çift göz...";
            storyText.gameObject.SetActive(true);
        }

        //if (deerSound != null)
          //  deerSound.Play();

        yield return new WaitForSeconds(lookDuration);

        if (storyText != null)
            storyText.gameObject.SetActive(false);

        // 5️⃣ Geyik yürüyerek kaçar
        deerAnimator.SetBool("isWalking", true);
        agent.isStopped = false;
        agent.SetDestination(escapeTarget.position);

        // 6️⃣ Kamera eski haline dönsün
        yield return StartCoroutine(LookAtDeer(false));

        // 7️⃣ PLAYER KONTROLÜ GERİ VER
        fpc.enabled = true;
    }

    IEnumerator LookAtDeer(bool zoomIn)
    {
        Quaternion targetRot = Quaternion.LookRotation(
            deerAnimator.transform.position - playerCamera.transform.position
        );

        float targetFOV = zoomIn ? zoomFOV : camStartFOV;
        Quaternion startRot = playerCamera.transform.rotation;
        float startFOV = playerCamera.fieldOfView;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * rotateSpeed;

            playerCamera.transform.rotation =
                Quaternion.Slerp(startRot, zoomIn ? targetRot : camStartRot, t);

            playerCamera.fieldOfView =
                Mathf.Lerp(startFOV, targetFOV, t);

            yield return null;
        }
    }
}
