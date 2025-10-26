using TMPro;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class KeyPad : MonoBehaviour
{
    [SerializeField] private DoorController doorToOpen; // Inspector boþsa runtime’da bulunur
    public GameObject keypadUI;
    public TextMeshProUGUI passwordText;
    public string password;
    public GameObject dropText;
    public FirstPersonController playerScript;
    public MonoBehaviour gunScript;

    // UI açýk mý?
    private bool uiOpen;

    void Awake()
    {
        if (!doorToOpen)
            doorToOpen = GetComponentInParent<DoorController>();

        if (!doorToOpen)
            doorToOpen = FindNearestDoor(4f);

        // Baþlangýç güvenliði
        SetUI(false);
        LockCursor(true);
    }

    DoorController FindNearestDoor(float radius)
    {
        DoorController best = null;
        float bestDist = float.MaxValue;
        foreach (var col in Physics.OverlapSphere(transform.position, radius))
        {
            var d = col.GetComponentInParent<DoorController>();
            if (!d) continue;
            float dist = (d.transform.position - transform.position).sqrMagnitude;
            if (dist < bestDist) { bestDist = dist; best = d; }
        }
        return best;
    }

    void Update()
    {
        // UI açýkken her frame cursor’u ZORLA unlock et (FPC vs. tekrar kilitlemesin)
        if (uiOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Acil çýkýþ tuþu
        if (uiOpen && Input.GetKeyDown(KeyCode.G))
        {
            CloseUIAndResume();
        }

        // Kapý dýþarýdan açýldýysa UI’ý kapat
        if (uiOpen && doorToOpen && doorToOpen.isOpen)
        {
            CloseUIAndResume();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!doorToOpen)
            doorToOpen = GetComponentInParent<DoorController>() ?? FindNearestDoor(4f);

        OpenUIAndPause();
    }

    // --- Yardýmcýlar ---

    void OpenUIAndPause()
    {
        SetUI(true);
        // UI açýkken oyuncu kontrolü kapalý olmalý (cursor’u kilitlemelerini engeller)
        if (playerScript) playerScript.enabled = false;
        if (gunScript) gunScript.enabled = false;
        LockCursor(false); // unlock + visible
    }

    void CloseUIAndResume()
    {
        SetUI(false);
        if (playerScript) playerScript.enabled = true;
        if (gunScript) gunScript.enabled = true;
        LockCursor(true); // lock + invisible
    }

    void SetUI(bool on)
    {
        uiOpen = on;
        if (keypadUI) keypadUI.SetActive(on);
        if (dropText) dropText.SetActive(on);
    }

    void LockCursor(bool shouldLock)
    {
        if (shouldLock)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // --- Keypad butonlarý ---

    public void KeyButton(string key) => passwordText.text += key;
    public void ResetPassword() => passwordText.text = "";

    public void CheckPassword()
    {
        if (!doorToOpen) return;

        if (passwordText.text == password)
        {
            doorToOpen.isLocked = false;
            doorToOpen.CheckDoor();
            CloseUIAndResume();
        }
        else
        {
            ResetPassword();
        }
    }
}
