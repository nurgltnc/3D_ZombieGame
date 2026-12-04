using System.Collections;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;

public class InspectManager : MonoBehaviour
{
    public float distance;
    public Transform playerSocket; // incelenecek nesnenin ekranda tutulacagi boþ nokta (Transform)
    Vector3 originalPos;        // nesneyi birakirken geri donecegi konum
    bool onInspect= false;   //incelemede mi?
    GameObject inspected;   // incelenen obje

    public FirstPersonController playerScript;
    public GameObject activisionKey;
    public GameObject dropText;

    void Start()
    {
        activisionKey.SetActive(false);
        dropText.SetActive(false);
    }

   
    void Update()
    {
        Vector3 fwd = transform.TransformDirection(Vector3.forward);  // Nesnenin onune dogru ray atar
        RaycastHit hit;
        if (Physics.Raycast(transform.position, fwd, out hit, distance))
        {
            if(hit.transform.tag == "Object")  // objeye carparsa
            {
                activisionKey.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    inspected = hit.transform.gameObject;
                    originalPos = hit.transform.position;
                    onInspect = true;
                    StartCoroutine(PickupItem());
                }
            }
            else
            {
                activisionKey.SetActive(false);
            }
        }

        if (onInspect) 
        {
            // Nesneyi yumuþakça playerSocket’e taþýr (yakýnsama için Lerp).Oyuncunun fare hareketiyle playerSocket’i döndürür; böylece nesne çevrilerek yakýndan incelenir.
            inspected.transform.position = Vector3.Lerp(inspected.transform.position, playerSocket.position, 0.2f);  // Her karede objeyi, bulunduðu konumdan playerSocket’e doðru %20 oranýnda yaklaþtýrýyor
            playerSocket.Rotate(new Vector3(Input.GetAxis("Mouse Y"), Input.GetAxis("Mouse X"),0)*Time.deltaTime*125f);
        }
        //Lerp, objeyi aniden “ýþýnlamaz”, her frame hedefe biraz daha yaklaþtýrýr.
        else if (inspected != null)  // inceleme modunda degilse orijinal konuma goturur
        {
            inspected.transform.SetParent(null);
            inspected.transform.position = Vector3.Lerp(inspected.transform.position, originalPos, 0.2f);  
            
        }
        if (Input.GetKeyDown(KeyCode.G) && onInspect )
        {
            StartCoroutine(DropItem());
            onInspect = false;
        }

    }
    IEnumerator PickupItem()
    {
        playerScript.enabled = false;
        dropText.SetActive(true) ;
        activisionKey.SetActive(false) ;
        yield return new WaitForSeconds(0.2f);
        inspected.transform.SetParent(playerSocket);
    }
    IEnumerator DropItem()
    {
        inspected.transform.rotation = Quaternion.identity;
        dropText.SetActive(false);
        activisionKey.SetActive(true);
        yield return new WaitForSeconds(0.2f);

        playerScript.enabled = true;
        
    }
}
