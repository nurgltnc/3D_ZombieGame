using UnityEngine;

public class ZombieWakeArea : MonoBehaviour
{
    public ZombieSleeper sleeper;

    void Reset()
    {
        if(sleeper == null) sleeper = FindAnyObjectByType<ZombieSleeper>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            sleeper?.WakeUp();
        }
    }
}
