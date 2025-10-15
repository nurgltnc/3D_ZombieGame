using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;
public class KeyPad : MonoBehaviour
{
    public DoorController doorToOpen;
    public GameObject keypadUI;
    public TextMeshProUGUI passwordText;
    public string password;
    public GameObject dropText;
    public FirstPersonController playerScript;
    public MonoBehaviour gunScript;
    void Start()
    {
       
    }

    
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            playerScript.enabled = true;
            gunScript.enabled = true;
            keypadUI.SetActive(false);
        }
        if (doorToOpen.isOpen)
        {
            keypadUI.SetActive(false);
            playerScript.enabled = true;
            gunScript.enabled = true;
            dropText.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            keypadUI.SetActive(true);
            playerScript.enabled = false;
            gunScript.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            dropText.SetActive(true);
        }
    }
   
    public void KeyButton(string key)
    {
        passwordText.text = passwordText.text + key;
    }
    public void ResetPassword()
    {
        passwordText.text = "";
    }
    public void CheckPassword()
    {
        if(passwordText.text == password)
        {
            doorToOpen.isLocked = false;
            doorToOpen.CheckDoor();
            playerScript.enabled = true;
            gunScript.enabled = true;
            keypadUI.SetActive(false);
            dropText.SetActive(false);
        }
        else{
            ResetPassword();
        }
    }
}
