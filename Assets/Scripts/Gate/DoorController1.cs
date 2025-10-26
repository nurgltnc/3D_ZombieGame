using UnityEngine;
using UnityEngine.AI;

public class DoorController1 : MonoBehaviour
{
    [Header("Slide Settings")]
    public float slideDistance = 1.2f;   // +X yönünde ne kadar kayacak
    public float moveSpeed = 3f;         // hareket hýzý (Lerp katsayýsý)

    [Header("State")]
    public bool isLocked = true;
    public bool isOpen = false;

    private Vector3 startPos;
    private Vector3 openPos;
    private Quaternion startRot;

    private NavMeshObstacle obstacle;

    void Start()
    {
        // Baþlangýç konum/dönüþ
        startPos = transform.position;
        startRot = transform.rotation;

        // Start() içindeki þu satýrý deðiþtir:
        openPos = startPos + Vector3.right * slideDistance; // Dünya X ekseni


        // NavMeshObstacle
        obstacle = GetComponent<NavMeshObstacle>();
        if (obstacle == null) obstacle = gameObject.AddComponent<NavMeshObstacle>();
        obstacle.carving = true;
        obstacle.carveOnlyStationary = false; // istersen true yapabilirsin
        obstacle.enabled = !isOpen;           // kapalýyken engel açýk

        // Döndürme davranýþýný kapatýyoruz; kapý sadece kayacak
        // (startRot'u koruyoruz)
    }

    void Update()
    {
        // Hedef pozisyon
        Vector3 targetPos = isOpen ? openPos : startPos;

        // Yumuþak geçiþ (tek eksende deðil, direkt hedefe doðru kaydýrýyoruz)
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);

        // Rotasyonu sabit tut (istenirse)
        transform.rotation = startRot;
    }

    public void CheckDoor()
    {
        if (!isLocked)
        {
            isOpen = !isOpen;
            if (obstacle != null) obstacle.enabled = !isOpen; // açýkken engeli kapat
        }
    }
}
