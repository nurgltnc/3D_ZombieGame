using UnityEngine;

public class FlashLight : MonoBehaviour
{
    Light fLight;
    public bool drainOverTime;
    public float maxBrightness;
    public float minBrightness;
    public float drainRate;

    public AudioSource flashAS;
    public AudioClip flashAC;

    void Start()
    {
        fLight = GetComponent<Light>();
        flashAS = GetComponent<AudioSource>();
    }

    
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.F))
        {
            fLight.enabled = !fLight.enabled;
            flashAS.PlayOneShot(flashAC);
        }
        if(drainOverTime && fLight.enabled)
        {
            fLight.intensity = Mathf.Clamp(fLight.intensity, minBrightness, maxBrightness);
            if(fLight.intensity > minBrightness)
            {
                fLight.intensity -= Time.deltaTime * (drainRate / 100);
            }
            
        }
        else if(drainOverTime && fLight.enabled == false)
        {
            if(fLight.intensity < maxBrightness)
            {
                fLight.intensity += Time.deltaTime * (drainRate / 100);
            }
        }
    }
}
