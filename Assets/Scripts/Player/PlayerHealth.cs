using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityStandardAssets.Characters.FirstPerson;
public class PlayerHealth : MonoBehaviour
{
    public float currentHealth;
    public float maxHealth = 100f;
    public static PlayerHealth PH;
    public bool isDead = false;
    public FirstPersonController playerScript;
    public Slider healthBarSlider;
    public TextMeshProUGUI healthText;

    [Header("Damage Screen")]
    public Color damageColor;
    public Image damageImage;
    bool isTakenDamage = false;
    public float colorSpeed = 5f;
    private void Awake()
    {
        PH = this;
    }
    void Start()
    {
        currentHealth = maxHealth;
        healthBarSlider.value = maxHealth;
        UpdateText();
    }


    void Update()
    {
        if (currentHealth <= 0)
        {
            currentHealth = 0;
        }
        if (isTakenDamage)
        {
            damageImage.color = damageColor;
        }
        else
        {
            damageImage.color = Color.Lerp(damageImage.color, Color.clear, colorSpeed*Time.deltaTime);
        }
        isTakenDamage = false;
    }

    public void DamagePlayer(float damage)
    {
        if(currentHealth > 0)
        {
            if (damage >= currentHealth)
            {
                isTakenDamage = true;
                isDead = true;
                Dead();
            }
            else
            {
                isTakenDamage = true;
                currentHealth -= damage;
                healthBarSlider.value -= damage;
                UpdateText();
            }
            
        }
    }
    public void UpdateText()
    {
        healthText.text = currentHealth.ToString() + "%";
    }
    void Dead()
    {
        currentHealth = 0;
        healthBarSlider.value = currentHealth;
        UpdateText ();
        SceneManager.LoadScene(0);
        playerScript.enabled = false;
        
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
