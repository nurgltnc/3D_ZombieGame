using System.Collections;
using UnityEngine;

public class ShadowLookSequence : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Camera playerCam;
    [SerializeField] private MonoBehaviour firstPersonController; // FirstPersonController scriptini buraya drag-drop
    [SerializeField] private Transform playerRoot; // opsiyonel, gerekirse

    [Header("Shadow")]
    [SerializeField] private GameObject shadowPrefab;
    [SerializeField] private Transform shadowPoint; // ShadowPoint_01 gibi
    [SerializeField] private float shadowVisibleTime = 2.5f;

    [Header("Blink")]
    [SerializeField] private BlinkEffect blinkEffect;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip branchSnapClip;
    [SerializeField] private AudioClip horrorClip;
    [Range(0f, 1f)][SerializeField] private float sfxVolume = 0.8f;

    [Header("Camera Turn")]
    [SerializeField] private float turnDuration = 2f;
    [SerializeField] private AnimationCurve turnCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Sequence Control")]
    [SerializeField] private bool triggerOnce = true;
    private bool hasPlayed;

    private GameObject shadowInstance;

    private void Awake()
    {
        if (!playerCam) playerCam = Camera.main;
        if (!audioSource) audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        if (shadowPrefab)
        {
            shadowInstance = Instantiate(shadowPrefab);
            shadowInstance.SetActive(false);
        }
    }

    // Trigger ile çalýþtýrmak için:
    private void OnTriggerEnter(Collider other)
    {
        if (hasPlayed && triggerOnce) return;

        // Tag yerine: Player objesinde CharacterController var mý?
        if (other.GetComponent<CharacterController>() == null)
            return;

        StartCoroutine(PlaySequence());
    }


    // Ýstersen baþka scriptten manuel de çaðýrýrsýn:
    public void Play()
    {
        if (hasPlayed && triggerOnce) return;
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        hasPlayed = true;

        // 1) Dal çýtýrtýsý SFX
        if (audioSource && branchSnapClip)
            audioSource.PlayOneShot(branchSnapClip, sfxVolume);
        yield return new WaitForSeconds(2f);
        if (audioSource && horrorClip)
            audioSource.PlayOneShot(horrorClip, sfxVolume);
        // 2) Kontrolleri kilitle
        SetControlsEnabled(false);

        // 3) Kamerayý shadowPoint'e çevir (refleks)
        yield return RotateCameraTowards(shadowPoint.position, turnDuration);

        // 4) Silüeti göster
        if (shadowInstance && shadowPoint)
        {
            shadowInstance.transform.SetPositionAndRotation(shadowPoint.position, shadowPoint.rotation);
            shadowInstance.SetActive(true);
        }

        // 5) Birkaç saniye sahne kalsýn
        yield return new WaitForSeconds(shadowVisibleTime);

        // 6) Blink + silüeti kapat
        if (blinkEffect) blinkEffect.PlayBlink();

        // Blink baþlamasý için minicik bekleme (göz kýrpma tam otursun)
        yield return new WaitForSeconds(0.08f);

        if (shadowInstance) shadowInstance.SetActive(false);

        // 7) Kontrolleri geri ver
        SetControlsEnabled(true);
    }

    private void SetControlsEnabled(bool enabled)
    {
        if (firstPersonController) firstPersonController.enabled = enabled;

        // Mouse cursor iþleri gerekiyorsa (UI ile çakýþýrsa)
        // Cursor.lockState = enabled ? CursorLockMode.Locked : CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    private IEnumerator RotateCameraTowards(Vector3 targetPos, float duration)
    {
        if (!playerCam) yield break;

        Transform camT = playerCam.transform;

        Quaternion startRot = camT.rotation;
        Vector3 dir = (targetPos - camT.position);
        if (dir.sqrMagnitude < 0.0001f) yield break;

        Quaternion endRot = Quaternion.LookRotation(dir.normalized, Vector3.up);

        if (duration <= 0f)
        {
            camT.rotation = endRot;
            yield break;
        }

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / duration);
            k = turnCurve.Evaluate(k);
            camT.rotation = Quaternion.Slerp(startRot, endRot, k);
            yield return null;
        }

        camT.rotation = endRot;
    }
}
