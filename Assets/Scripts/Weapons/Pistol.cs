using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Pistol : MonoBehaviour
{
    RaycastHit hit;

    public ParticleSystem muzzleFlash;
    AudioSource pistolAudio;
    public AudioClip shootAudio;
    public AudioClip emptyFire;

    Animator anim;

    
    public int currentAmmo =12;
    public int maxAmmo =12;
    public int carriedAmmo = 60;

    float rateOfFire = 0.2f;
    float nextFire;

    [SerializeField]
    float weaponRange;

    public Transform shootPoint;
    public float damage = 20f;
    EnemyHealth enemy;
    bool isReloading;

    public TextMeshProUGUI currentAmmoText;
    public TextMeshProUGUI carriedAmmoText;

    public GameObject metalBulletHole;
    public AudioClip shootMetalAC;
    public AudioClip reloadAC;

    public GameObject bloodEffect;

    public GameObject headShootBloodEffect;
    public float headShootDamage = 50f;
    public GameObject head;
    public GameObject blood;
    void Start()
    {
        UpdateAmmoUI();
        anim = GetComponent<Animator>();
        pistolAudio = GetComponent<AudioSource>();
        muzzleFlash.Stop();
        //EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
        enemy = FindFirstObjectByType<EnemyHealth>();
        blood.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !PlayerHealth.PH.isDead)
        {
            if (currentAmmo > 0)
            {
                Shoot();
            }
            else if(currentAmmo <= 0 && !isReloading)
            {
                EmptyFire();
            }
        }
        else if (Input.GetKeyDown(KeyCode.R) && currentAmmo <= maxAmmo && !isReloading)
        {
            isReloading = true;
            Reload();
        }
        
    }

    void Shoot()
    {
        if (Time.time > nextFire)
        {
            nextFire = Time.time + rateOfFire;
            anim.SetTrigger("Shoot");
            pistolAudio.PlayOneShot(shootAudio);
            currentAmmo -= 1;
            UpdateAmmoUI();
            ShootRay();
            
        }
    }

    void ShootRay()
    {
        Debug.DrawRay(shootPoint.position, shootPoint.forward * weaponRange, Color.green, 1f);

        if (Physics.Raycast(shootPoint.position, shootPoint.forward, out hit, weaponRange))
        {
            if (hit.transform.CompareTag("Enemy"))
            {
                EnemyHealth hitEnemy = hit.transform.GetComponent<EnemyHealth>();
                Instantiate(bloodEffect, hit.point, transform.rotation);
                if (hitEnemy != null)
                {
                    hitEnemy.ReduceHealth(damage);
                }
            }
            else if (hit.transform.tag == "Head")
            {
                EnemyHealth enemy = hit.transform.GetComponentInParent<EnemyHealth>();
                if (enemy.enemyHealth < headShootDamage)
                {
                    
                    Instantiate(headShootBloodEffect, hit.point, transform.rotation);
                    blood.SetActive(true);
                    if (enemy != null)
                    {
                        enemy.ReduceHealth(headShootDamage);
                    }
                    hit.transform.gameObject.SetActive(false);
                    head.SetActive(false);
                }
                else
                {
                    
                    Instantiate(bloodEffect, hit.point, transform.rotation);
                    if (enemy != null)
                    {
                        enemy.ReduceHealth(damage);
                    }
                }
                  
            }
            else if (hit.transform.tag == "Metal")
            {
                
                pistolAudio.PlayOneShot(shootMetalAC);
                Instantiate(metalBulletHole, hit.point, Quaternion.FromToRotation(Vector3.up, hit.normal));
            }
            else
            {
                Debug.Log("Something else");
            }
        }
        
    }


    void Reload()
    {
        if (carriedAmmo <= 0) return;
        anim.SetTrigger("Reload");
        pistolAudio.PlayOneShot(reloadAC);
        StartCoroutine(ReloadCountDown(2f));
    }

    public void UpdateAmmoUI()
    {
        currentAmmoText.text = currentAmmo.ToString();
        carriedAmmoText.text = carriedAmmo.ToString();  
    }
    void EmptyFire()
    {
        if(Time.time > nextFire)
        {
            nextFire = Time.time + rateOfFire;
            pistolAudio.PlayOneShot(emptyFire);
            anim.SetTrigger("Empty");
        }
    }
    IEnumerator pistolEffect()
    {
       muzzleFlash.Play();
       
       yield return new WaitForEndOfFrame();
       muzzleFlash.Stop();

    }

    IEnumerator ReloadCountDown(float timer)
    {
        while (timer > 0f)
        {
           
            timer -= Time.deltaTime;
            yield return null;
        }
        if(timer < 0f)
        {
            isReloading = false;
            int bulletNeeded = maxAmmo - currentAmmo;
            int bulletToDebut = (carriedAmmo >= bulletNeeded) ? bulletNeeded : carriedAmmo;
            carriedAmmo -= bulletToDebut;
            currentAmmo += bulletToDebut;
            UpdateAmmoUI();
        }
    }
}
