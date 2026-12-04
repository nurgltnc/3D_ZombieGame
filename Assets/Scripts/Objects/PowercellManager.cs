using System.Collections;
using System.Linq;
using UnityEngine;

public class PowercellManager : MonoBehaviour
{
    [Tooltip("Kaçý aktif olunca jeneratör devreye girecek?")]
    public int requiredCount = 3; //powercell sayýsý

    private Powercell[] _cells; //Sahnede bulunan tum Powercell bilesenlerinin listesi
    private int _activeCount; // aktif durumdaki powercell sayisi

    public GameObject Red_Lights;
    public GameObject White_Lights;
    public AudioSource AudioSource;
    public AudioClip AudioClip;
    public bool isActive = false;
    public GameObject red1;
    public GameObject red2;
    public GameObject red3;
    public GameObject red4;
    public GameObject green1;
    public GameObject green2;
    public GameObject green3;
    public GameObject green4;

    public GameObject generator_inactive;
    public GameObject generator_active;

    void Awake()
    {
        // Sahnede bulunan tum AKTIF Powercell bilesenlerini bulur ve sýralama YAPMADAN bir diziye ekler
        _cells = FindObjectsByType<Powercell>(FindObjectsInactive.Exclude, FindObjectsSortMode.None); 


        // Hepsine abone ol
        foreach (var c in _cells)              // Her bir Powercell’in OnActivated olayýna abone olur; 
            c.OnActivated += HandleActivated;  // boylece bir hucre aktif oldugunda HandleActivated tetiklenir
    }
    public void Start()
    {
        Red_Lights.SetActive(true);
        White_Lights.SetActive(false);
        green1.SetActive(false);
        green2.SetActive(false);
        green3.SetActive(false);
        green4.SetActive(false);
        generator_active.SetActive(false);
    }
    void OnDestroy()         // Awake()’te yapýlan abonelikleri temizler: Her Powercell’in OnActivated olayýndan HandleActivated fonksiyonunu çýkarýr.
    {
        // Temizlik         // Amac: Olasi hafiza sizintilarini ve cift tetiklenmeleri onlemek
        foreach (var c in _cells)
            c.OnActivated -= HandleActivated;
    }

    private void HandleActivated(Powercell cell)
    {
        _activeCount = _cells.Count(c => c.IsActive);  //aktif powercell sayisi
        Debug.Log($"Powercell activated -> {_activeCount}/{requiredCount}");

        if (_activeCount >= requiredCount)
            AllCellsActive();
    }

    private void AllCellsActive()
    {
        Debug.Log("Tüm powercell’ler aktif!");

        StartCoroutine(Generator());
    }
    IEnumerator Generator()
    {
        AudioSource.PlayOneShot(AudioClip);
        yield return new WaitForSeconds(3);
        red1.SetActive(false );
        green1.SetActive(true);
        yield return new WaitForSeconds(3);
        red2.SetActive(false );
        green2.SetActive(true);
        yield return new WaitForSeconds(3);
        red3.SetActive(false );
        green3.SetActive(true);
        yield return new WaitForSeconds(3);
        red4.SetActive(false );
        green4.SetActive(true);
        yield return new WaitForSeconds(2);
        isActive = true;
        Red_Lights.SetActive(false);
        White_Lights.SetActive(true);
        generator_inactive.SetActive(false);
        generator_active.SetActive(true);
    }
}
