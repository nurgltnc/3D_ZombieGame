using UnityEngine;

public class ConrollerRoomPC : MonoBehaviour
{
    public GameObject System_warning;
    public GameObject System_Restored;
    
    public PowercellManager PowercellManager;

    void Start()
    {
        System_Restored.SetActive(false);
        System_warning.SetActive(true);

    }

    
    void Update()
    {
        if(PowercellManager != null && PowercellManager.isActive)
        {
            System_Restored.SetActive(true);
            System_warning.SetActive(false);
        } 
    }
    

}
