using UnityEngine;
using UnityEngine.AI; // + NavMeshObstacle için

public class DoorController : MonoBehaviour
{
    public float openAngel;
    public bool isLocked = true;
    public bool isOpen = false;
    Quaternion startRot;

    private NavMeshObstacle obstacle; // + eklendi

    void Start()
    {
        startRot = transform.rotation;

        // + NavMeshObstacle al/ekle ve ayarla
        obstacle = GetComponent<NavMeshObstacle>();
        if (obstacle == null) obstacle = gameObject.AddComponent<NavMeshObstacle>();
        obstacle.carving = true;
        obstacle.carveOnlyStationary = false; // opsiyonel
        obstacle.enabled = !isOpen; // kapalýyken engel açýk, açýksa kapalý
    }

    void Update()
    {
        Quaternion currentRot = transform.rotation;
        Quaternion newRot = Quaternion.Euler(transform.eulerAngles.x, openAngel, transform.eulerAngles.z);

        if (isOpen)
        {
            transform.rotation = Quaternion.Lerp(currentRot, newRot, 0.2f);
        }
        else
        {
            transform.rotation = Quaternion.Lerp(currentRot, startRot, 0.2f);
        }
    }

    public void CheckDoor()
    {
        if (!isLocked)
        {
            isOpen = !isOpen;
            if (obstacle != null) obstacle.enabled = !isOpen; // + sadece engeli aç/kapat
        }
    }
}
