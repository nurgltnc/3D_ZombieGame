using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BlinkEffect : MonoBehaviour
{
    [SerializeField] private Image overlay;
    [SerializeField] private float fadeInTime = 0.18f;
    [SerializeField] private float holdTime = 0.15f;
    [SerializeField] private float fadeOutTime = 0.22f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 0.6f;

    private Coroutine routine;

    private void Awake()
    {
        if (!overlay) overlay = GetComponent<Image>();
        Debug.Log("Overlay is " + (overlay ? overlay.name : "NULL"));
        SetAlpha(0f);
    }

    public void PlayBlink()
    {
        
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(BlinkRoutine());
    }

    private IEnumerator BlinkRoutine()
    {
        yield return Fade(0f, maxAlpha, fadeInTime);
        yield return new WaitForSeconds(holdTime);
        yield return Fade(maxAlpha, 0f, fadeOutTime);
        routine = null;
    }

    private IEnumerator Fade(float from, float to, float t)
    {
        if (t <= 0f)
        {
            SetAlpha(to);
            yield break;
        }

        float time = 0f;
        while (time < t)
        {
            time += Time.unscaledDeltaTime; // UI için güzel
            float a = Mathf.Lerp(from, to, time / t);
            SetAlpha(a);
            yield return null;
        }
        SetAlpha(to);
    }

    private void SetAlpha(float a)
    {
        var c = overlay.color;
        c.a = a;
        overlay.color = c;
    }
}
