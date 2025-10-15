using UnityEngine;

public class KeyManager : MonoBehaviour
{
    public bool isKeyObtained;
    public GameObject keyModel; // sadece anahtarýn görsel modeli (objesi)

    void Start()
    {
        isKeyObtained = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Key1"))
        {
            isKeyObtained = true;
            if (keyModel != null)
            {
                Destroy(keyModel); // sadece model yok olur
            }
        }
    }
}
