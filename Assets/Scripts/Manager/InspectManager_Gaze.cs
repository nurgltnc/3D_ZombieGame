using System.Collections;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class InspectManager_Gaze : MonoBehaviour
{
    [Header("Inspect Settings")]
    public float maxDistance = 3f;
    public float viewAngle = 10f;

    [Header("Inspect Hold Point")]
    public Transform playerSocket;

    [Header("Inspect Scale")]
    public float inspectScaleMultiplier = 1.5f;
    public float moveSpeed = 8f;
    public float scaleSpeed = 8f;

    [Header("UI")]
    public GameObject activationKey;
    public GameObject dropText;
    public GameObject info;

    [Header("Player")]
    public FirstPersonController playerController;
    public Camera playerCamera;

    private Vector3 originalPos;
    private Quaternion originalRot;
    private Vector3 originalScale;

    private Rigidbody rb;
    private Collider col;

    private bool isInspecting = false;
    private bool canInspect = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();

        Debug.Log("INSPECT READY: " + gameObject.name);
    }

    void Start()
    {
        activationKey.SetActive(false);
        dropText.SetActive(false);
        info.SetActive(false);
    }

    void Update()
    {
        CheckLookAtObject();

        if (canInspect && Input.GetKeyDown(KeyCode.E) && !isInspecting)
        {
            StartCoroutine(PickupItem());
        }

        if (isInspecting)
        {
            transform.position = Vector3.Lerp(
                transform.position,
                playerSocket.position,
                Time.deltaTime * moveSpeed
            );

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                playerSocket.rotation,
                Time.deltaTime * moveSpeed
            );

            transform.localScale = Vector3.Lerp(
                transform.localScale,
                originalScale * inspectScaleMultiplier,
                Time.deltaTime * scaleSpeed
            );

            if (Input.GetKeyDown(KeyCode.G))
            {
                StartCoroutine(DropItem());
            }
        }
    }

    void CheckLookAtObject()
    {
        if (isInspecting)
            return;

        Vector3 dirToObject =
            (transform.position - playerCamera.transform.position).normalized;

        float angle = Vector3.Angle(playerCamera.transform.forward, dirToObject);
        float distance =
            Vector3.Distance(playerCamera.transform.position, transform.position);

        if (angle <= viewAngle && distance <= maxDistance)
        {
            canInspect = true;
            activationKey.SetActive(true);
        }
        else
        {
            canInspect = false;
            activationKey.SetActive(false);
        }
    }

    IEnumerator PickupItem()
    {
        isInspecting = true;
        canInspect = false;

        originalPos = transform.position;
        originalRot = transform.rotation;
        originalScale = transform.localScale;

        activationKey.SetActive(false);
        dropText.SetActive(true);
        

        // 🔴 FİZİĞİ KAPAT
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        if (col != null)
            col.enabled = false;

        playerController.enabled = false;

        yield return new WaitForSeconds(0.05f);

        transform.SetParent(playerSocket);
    }

    IEnumerator DropItem()
    {
        transform.SetParent(null);
        info.SetActive(true);
        yield return new WaitForSeconds(3f);
        info.SetActive(false);
        yield return new WaitForSeconds(0.05f);

        transform.position = originalPos;
        transform.rotation = originalRot;
        transform.localScale = originalScale;

        // 🔵 FİZİĞİ GERİ AÇ
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }

        if (col != null)
            col.enabled = true;

        dropText.SetActive(false);
       
        playerController.enabled = true;
        isInspecting = false;
    }
}
