using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    NavMeshAgent agent; 
    Animator anim;
    Transform target;
    public bool isDead = false;
    public float attackDistance = 2.2f; // saldýrý mesafesi
    public float turnSpeed;
    public float damage = 25f;
  
    public float attackTimer = 3f;

    void Start()
    {
       
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        target = GameObject.FindWithTag("Player").transform;
        agent.stoppingDistance = attackDistance;
    }


    void Update()
    {
        float distance = Vector3.Distance(transform.position, target.position);

        if (!isDead)
        {
            if (distance <= attackDistance && !PlayerHealth.PH.isDead)
            {
                AttackPlayer();
            }
            else if (distance < 10f && distance > attackDistance && !isDead && !PlayerHealth.PH.isDead)
            {
                ChasePlayer();
            }
            else
            {
                StopChase();
            }
        }
    }

    public void ChasePlayer()
    {
        agent.isStopped = false; // Ajaný baþlat
        agent.updatePosition = true; // Pozisyonu güncellesin
        agent.SetDestination(target.position); // Takibi baþlat
        anim.SetBool("isWalking", true);
        anim.SetBool("Attack", false);
    }

    public void AttackPlayer()
    {
        // Opsiyonel: karakter yüzünü oyuncuya dönsün
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0f; // yukarý bakmasýn
        transform.forward = direction;
        //transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), turnSpeed * Time.deltaTime);

        agent.isStopped = true; // Tam yerinde dursun
        agent.updatePosition = true;
        anim.SetBool("isWalking", false);
        anim.SetBool("Attack", true);
        
    }


    public void StopChase()
    {
        agent.isStopped = true; // Dur
        anim.SetBool("isWalking", false);
        anim.SetBool("Attack", false);
    }

    public void Hurt()
    {
        anim.SetBool("isWalking", false);
        anim.SetTrigger("Hit");
        StartCoroutine(Nav());
    }

    public void Dead()
    {
        isDead = true;
        anim.SetTrigger("Dead");
    }

    IEnumerator Nav()
    {
        yield return new WaitForSeconds(1.5f);
        anim.SetBool("isWalking", true);
    }
    public void DealDamage()
    {
        if (!isDead && Vector3.Distance(transform.position, target.position) <= attackDistance)
        {
            PlayerHealth.PH.DamagePlayer(damage);
        }
    }

}
