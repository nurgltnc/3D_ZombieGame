using TMPro;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class KeyPad1 : MonoBehaviour
{
    [SerializeField] private DoorController1 doorToOpen; // Inspector boþsa runtime’da bulunur
    public GameObject keypadUI;
    public TextMeshProUGUI passwordText;
    public string password;
    public GameObject dropText;
    public FirstPersonController playerScript;
    public MonoBehaviour gunScript;

    private bool uiOpen;

    void Awake()
    {
        if (!doorToOpen)
            doorToOpen = GetComponentInParent<DoorController1>();
        if (!doorToOpen)
            doorToOpen = FindNearestDoor(4f);

        SetUI(false);
        LockCursor(true);
    }

    DoorController1 FindNearestDoor(float radius)
    {
        DoorController1 best = null;
        float bestDist = float.MaxValue;

        foreach (var col in Physics.OverlapSphere(transform.position, radius))
        {
            var d = col.GetComponentInParent<DoorController1>();
            if (!d) continue;

            float dist = (d.transform.position - transform.position).sqrMagnitude;
            if (dist < bestDist) { bestDist = dist; best = d; }
        }
        return best;
    }

    void Update()
    {
        // UI açýkken cursor’u her frame serbest býrak (FPC vb. yeniden kilitlemesin)
        if (uiOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Acil çýkýþ
        if (uiOpen && Input.GetKeyDown(KeyCode.G))
            CloseUIAndResume();

        // Kapý açýldýysa UI’ý kapat
        if (uiOpen && doorToOpen && doorToOpen.isOpen)
            CloseUIAndResume();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!doorToOpen)
            doorToOpen = GetComponentInParent<DoorController1>() ?? FindNearestDoor(4f);

        OpenUIAndPause();
    }

    // ----- UI & Cursor kontrolü -----

    void OpenUIAndPause()
    {
        SetUI(true);
        if (playerScript) playerScript.enabled = false;
        if (gunScript) gunScript.enabled = false;
        LockCursor(false);
    }

    void CloseUIAndResume()
    {
        SetUI(false);
        if (playerScript) playerScript.enabled = true;
        if (gunScript) gunScript.enabled = true;
        LockCursor(true);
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

    // ----- Keypad butonlarý -----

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
