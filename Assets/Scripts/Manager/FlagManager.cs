using System.Collections.Generic;
using UnityEngine;

public class FlagManager : MonoBehaviour
{
    public static FlagManager Instance { get; private set; }
    private readonly HashSet<string> _flags = new();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public bool Has(string flag) => _flags.Contains(flag);

    public void Set(string flag, bool silent = false)
    {
        if (_flags.Add(flag))
        {
#if UNITY_EDITOR
            Debug.Log($"[FLAGMANAGER] invoking {flag}, listeners=0");
#endif
            // (Event sistemi kapalý — ileride istersen ekleyebilirsin)
        }
    }

    public void ResetAll() => _flags.Clear();
}
