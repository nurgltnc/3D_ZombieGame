using UnityEngine;

public class LockedZombie : MonoBehaviour
{
    AudioSource AudioSource;
    public AudioClip scream;
    public AudioClip punchAC;
    void Start()
    {
        AudioSource = GetComponent<AudioSource>();
    }

    
    void Update()
    {
        
    }

    public void Scream()
    {
        AudioSource.PlayOneShot(scream);
    }
    public void Punch()
    {
        AudioSource.PlayOneShot(punchAC);
    }
}
