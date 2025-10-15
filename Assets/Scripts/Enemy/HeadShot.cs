using UnityEngine;

public class HeadShot : MonoBehaviour
{
    
    public GameObject blood;

    
    void Start()
    {
        blood.SetActive(false);
    }

    
    void Update()
    {
        
    }
    private void OnDisable()
    {
        if (blood != null)
        {
            blood.SetActive(true);
        }
    }


}
