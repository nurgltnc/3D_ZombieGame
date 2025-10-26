using UnityEngine;
using UnityEngine.Events;

public class FlagWhenSetInvoke : MonoBehaviour
{
    public string flag = "FLAG_WAKEUP";
    public bool once = true;
    public float delayOnFire = 0f;   // istersen küçük gecikme
    public UnityEvent onSet;

    bool fired;

    void Update()
    {
        if (fired && once) return;
        if (FlagManager.Instance == null) return;

        if (FlagManager.Instance.Has(flag))
        {
            fired = true;
            if (delayOnFire > 0f) { Invoke(nameof(Fire), delayOnFire); }
            else Fire();
            if (once) enabled = false; // artýk kendini kapat
        }
    }

    void Fire() => onSet?.Invoke();
}
