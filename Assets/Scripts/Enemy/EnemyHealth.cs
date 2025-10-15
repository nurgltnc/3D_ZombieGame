using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    public float enemyHealth = 100f;
    EnemyAI enemy;
    public GameObject bloodEffect;
    void Start()
    {
        enemy = GetComponent<EnemyAI>();
        bloodEffect.SetActive(false);
    }

   
    void Update()
    {
        if(enemyHealth <= 0)
        {
            enemyHealth = 0;
        }
    }

    public void ReduceHealth(float reduceHealth)
    {
        enemyHealth -= reduceHealth;
        if (enemy == null)
        {
            Debug.LogWarning("EnemyAI component not found on this object!", this);
            return;
        }
        if (!enemy.isDead)
        {
            enemy.Hurt();
        }
        
        if(enemyHealth <= 0)
        {
           enemy.Dead();
           Dead();
        }
    }
    public void OnDeathAnimationComplete()
    {
        bloodEffect.SetActive(true);
        
    }
    void Dead()
    {
        
        Destroy(gameObject, 10f);
    }
}
