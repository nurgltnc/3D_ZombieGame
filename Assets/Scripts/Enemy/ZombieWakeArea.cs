using UnityEngine;

public class ZombieWakeArea : MonoBehaviour
{
    public ZombieSleeper sleeper;

    [SerializeField] bool triggerOnlyOnce = true;
    bool _triggered;

    void Reset()
    {
        if (sleeper == null) sleeper = FindAnyObjectByType<ZombieSleeper>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (_triggered) return;                     // zaten çalýþtýysa çýk

        if (other.CompareTag("Player"))
        {
            _triggered = true;                      // bir daha çalýþmasýn
            sleeper?.WakeUp();

            if (triggerOnlyOnce && TryGetComponent<Collider>(out var col))
                col.enabled = false;                // istersen alaný da kapat
        }
    }
}
