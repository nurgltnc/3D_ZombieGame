using UnityEngine;
using System.Collections;
using UnityStandardAssets.Characters.FirstPerson;

public class JoeReachSequence : MonoBehaviour
{
    [Header("References")]
    public Animator joeAnimator;
    public Transform joeLookTarget;      // Joe'nun göğüs / kafa hizası
    public Camera fpsCamera;
    public FirstPersonController fpsController;
    public CameraShake cameraShake;

    [Header("Timings")]
    public float delayBeforeStart = 10f;
    public float cameraTurnSpeed = 2f;

    private bool sequencePlayed = false;

    private void Start()
    {
        StartCoroutine(PlaySequenceAfterDelay());
    }

    IEnumerator PlaySequenceAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeStart);
        PlaySequence();
    }

    public void PlaySequence()
    {
        if (sequencePlayed) return;
        sequencePlayed = true;

        StartCoroutine(SequenceRoutine());
    }

    IEnumerator SequenceRoutine()
    {
        // 🎮 Player kontrolünü kapat
        fpsController.enabled = false;

        // 🎥 Kamerayı Joeye çevir
        yield return StartCoroutine(LookAtJoe());

        // 😱 Kamera titreme
        StartCoroutine(cameraShake.Shake(0.8f, 0.06f));

        // 🧟 Joe animasyonu
        joeAnimator.SetTrigger("Reach");

        // Animasyonun etkisini hisset
        yield return new WaitForSeconds(1.5f);

        // 🎮 Kontrolü geri ver
        fpsController.enabled = true;
    }

    IEnumerator LookAtJoe()
    {
        Quaternion startRot = fpsCamera.transform.rotation;
        Vector3 dir = (joeLookTarget.position - fpsCamera.transform.position).normalized;
        Quaternion targetRot = Quaternion.LookRotation(dir);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * cameraTurnSpeed;
            fpsCamera.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
    }
}
