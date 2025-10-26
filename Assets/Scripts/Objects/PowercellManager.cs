using System.Linq;
using UnityEngine;

public class PowercellManager : MonoBehaviour
{
    [Tooltip("Kaçý aktif olunca jeneratör devreye girecek?")]
    public int requiredCount = 3;

    private Powercell[] _cells;
    private int _activeCount;

    public GameObject Red_Lights;
    public GameObject White_Lights;
    public bool isActive = false; 
    void Awake()
    {
        
        _cells = FindObjectsByType<Powercell>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);


        // Hepsine abone ol
        foreach (var c in _cells)
            c.OnActivated += HandleActivated;
    }
    public void Start()
    {
        Red_Lights.SetActive(true);
        White_Lights.SetActive(false);
    }
    void OnDestroy()
    {
        // Temizlik
        foreach (var c in _cells)
            c.OnActivated -= HandleActivated;
    }

    private void HandleActivated(Powercell cell)
    {
        _activeCount = _cells.Count(c => c.IsActive);
        Debug.Log($"Powercell activated -> {_activeCount}/{requiredCount}");

        if (_activeCount >= requiredCount)
            AllCellsActive();
    }

    private void AllCellsActive()
    {
        Debug.Log("Tüm powercell’ler aktif!");

        isActive = true;
        Red_Lights.SetActive(false);
        White_Lights.SetActive(true);
    }
}
