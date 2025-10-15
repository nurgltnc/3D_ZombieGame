using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class rostrum : MonoBehaviour
{
    public GameObject activisionKey, activisionText, warningText;
    public AnimationClip clip1;   // Legacy
    public AnimationClip clip2;   // Legacy
    public GetStatue statue1;
    public GetStatue statue2;
    private Animation _animation;
    private bool _playerInside;       // trigger içinde miyiz?
    private bool _uiShown;            // UI bir kez gösterildi mi?
    private bool _sequenceRunning;    // animasyonlar oynuyor mu?

    void Awake()
    {
        var col = GetComponent<Collider>();
        col.isTrigger = true;

        if (!TryGetComponent<Rigidbody>(out var rb))
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    void Start()
    {
        if (activisionKey) activisionKey.SetActive(false);
        if (activisionText) activisionText.SetActive(false);
        if (warningText) warningText.SetActive(false);

        _animation = GetComponent<Animation>() ?? gameObject.AddComponent<Animation>();
        _animation.playAutomatically = false;
        _animation.cullingType = AnimationCullingType.AlwaysAnimate;

        if (clip1 && _animation.GetClip(clip1.name) == null) _animation.AddClip(clip1, clip1.name);
        if (clip2 && _animation.GetClip(clip2.name) == null) _animation.AddClip(clip2, clip2.name);

        if (clip1) _animation[clip1.name].wrapMode = WrapMode.Once;
        if (clip2) _animation[clip2.name].wrapMode = WrapMode.Once;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _playerInside = true;
        ShowUI();
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        // Eðer oyuncu trigger'ýn içinde spawn olduysa, Enter gelmeyeceði için burada UI'ý aç.
        if (_playerInside && !_uiShown && !_sequenceRunning)
            ShowUI();

        // Range kontrolünü burada sürekli yap
        if (_playerInside && !_sequenceRunning && PlayerRay.distanceFromTarget < 1.5f && Input.GetKeyDown(KeyCode.E))
        {
            if (statue1 != null && statue1.isTaken && statue2 != null && statue2.isTaken)
            {
                StartCoroutine(PlaySequence());
            }
            else
            {
                if (warningText) warningText.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _playerInside = false;
        _uiShown = false;
        HideAllUI();
        StopAllCoroutines();
        _sequenceRunning = false;
    }

    private void ShowUI()
    {
        if (activisionKey) activisionKey.SetActive(true);
        if (activisionText) activisionText.SetActive(true);
        if (warningText) warningText.SetActive(false);
        _uiShown = true;
    }

    private void HideAllUI()
    {
        if (activisionKey) activisionKey.SetActive(false);
        if (activisionText) activisionText.SetActive(false);
        if (warningText) warningText.SetActive(false);
    }

    IEnumerator PlaySequence()
    {
        _sequenceRunning = true;
        HideAllUI();

        if (clip1)
        {
            _animation.Stop();
            _animation.Play(clip1.name);
            // Gerçek bitiþi bekle
            yield return new WaitWhile(() => _animation.isPlaying);
        }

        if (clip2)
        {
            _animation.Stop();
            _animation.Play(clip2.name);
            yield return new WaitWhile(() => _animation.isPlaying);
        }

        _sequenceRunning = false;

        // Oyun tasarýmýna göre tekrar göster
        if (_playerInside) ShowUI();
    }
}
