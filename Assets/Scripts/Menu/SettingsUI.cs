// SettingsUI.cs  (sadece slider kontrolleri)
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class SettingsUI : MonoBehaviour
{
    [Header("Mixer")]
    public AudioMixer mixer;                 // MainMixer.mixer

    [Header("Sliders (0..1)")]
    public Slider masterSlider;              // 0..1
    public Slider musicSlider;               // 0..1
    public Slider sfxSlider;                 // 0..1
    public Slider mouseSensitivitySlider;    // 0.1..5 tavsiye ama bu scriptte 0..1 de çalýþýr
  

    // Mixer parametre adlarý (Expose ettiðin isimlerle birebir ayný)
    const string K_MASTER = "MasterVol";
    const string K_MUSIC = "MusicVol";
    const string K_SFX = "SFXVol";

    public static float CurrentMouseSensitivity => PlayerPrefs.GetFloat("MouseSensitivity", 1f);

    void Awake()
    {
        Load();
        ApplyAllImmediate();
        Wire();
    }

    void Wire()
    {
        if (masterSlider) masterSlider.onValueChanged.AddListener(SetMaster);
        if (musicSlider) musicSlider.onValueChanged.AddListener(SetMusic);
        if (sfxSlider) sfxSlider.onValueChanged.AddListener(SetSFX);
        if (mouseSensitivitySlider) mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
    }

    // 0..1 -> dB
    float ToDb(float x) => (x <= 0.0001f) ? -80f : Mathf.Log10(Mathf.Clamp01(x)) * 20f;

    // ---- Setters (slider eventleri) ----
    public void SetMaster(float v) { if (mixer) mixer.SetFloat(K_MASTER, ToDb(v)); PlayerPrefs.SetFloat(K_MASTER, v); }
    public void SetMusic(float v) { if (mixer) mixer.SetFloat(K_MUSIC, ToDb(v)); PlayerPrefs.SetFloat(K_MUSIC, v); }
    public void SetSFX(float v) { if (mixer) mixer.SetFloat(K_SFX, ToDb(v)); PlayerPrefs.SetFloat(K_SFX, v); }

    public void SetMouseSensitivity(float v)
    {
        // Ýstersen aralýðý geniþlet: var mapped = Mathf.Lerp(0.1f, 5f, v);
        PlayerPrefs.SetFloat("MouseSensitivity", v);
        // FPS controller tarafýnda: sensitivity = SettingsUI.CurrentMouseSensitivity;
    }

    // ---- Load & Apply ----
    void Load()
    {
        if (masterSlider) masterSlider.value = PlayerPrefs.GetFloat(K_MASTER, 1f);
        if (musicSlider) musicSlider.value = PlayerPrefs.GetFloat(K_MUSIC, 1f);
        if (sfxSlider) sfxSlider.value = PlayerPrefs.GetFloat(K_SFX, 1f);

        if (mouseSensitivitySlider) mouseSensitivitySlider.value = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
    }

    void ApplyAllImmediate()
    {
        if (mixer)
        {
            mixer.SetFloat(K_MASTER, ToDb(masterSlider ? masterSlider.value : 1f));
            mixer.SetFloat(K_MUSIC, ToDb(musicSlider ? musicSlider.value : 1f));
            mixer.SetFloat(K_SFX, ToDb(sfxSlider ? sfxSlider.value : 1f));
        }
    }
}
