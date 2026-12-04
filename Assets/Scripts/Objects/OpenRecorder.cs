using System.Collections;
using System.Security.Cryptography;
using UnityEngine;

public class OpenRecorder : MonoBehaviour
{
    [Header("UI")]
    public GameObject activisionKey;
    public GameObject activisionText;

    [Header("Anim (Legacy)")]
    public AnimationClip OpenClip; 
    private Animation anim;
    private bool inside;
    public bool isOpen = false;
    

    void Start()
    {
        activisionKey?.SetActive(false);
        activisionText?.SetActive(false);

        anim = GetComponent<Animation>();
        if (anim && OpenClip)
        {
            if (anim.GetClip(OpenClip.name) == null)
                anim.AddClip(OpenClip, OpenClip.name);
        }
    }

    void Update()
    {
        
        if (!inside) return;
        if (isOpen)
        {
            activisionKey?.SetActive(false);
            activisionText?.SetActive(false);
        }
        else
        {
            activisionKey?.SetActive(true);
            activisionText?.SetActive(true);
        }
        

        if (Input.GetKeyDown(KeyCode.E) && !isOpen)
        {
            activisionKey.SetActive(false);
            activisionText.SetActive(false);

            if (anim && OpenClip)
            {
                StartCoroutine(OpenRec());
            }
            else
            {
                Debug.LogWarning("Animation veya powercellClip eksik.");
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        inside = true;            
        Debug.Log("ENTERR");
    }

    void OnTriggerExit(Collider other)
    {
        inside = false;
        activisionKey?.SetActive(false);
        activisionText?.SetActive(false);
        Debug.Log("EXIT");
    }

    IEnumerator OpenRec()
    {
        Debug.Log($"Play clip: {OpenClip.name}");
        anim.Play(OpenClip.name); 
        yield return new WaitForSeconds(1.5f);
        isOpen = true;
    }
}
