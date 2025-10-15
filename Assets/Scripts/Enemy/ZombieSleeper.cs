using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ZombieSleeper : MonoBehaviour
{
    [Header("Refs")]
    public Animator anim;
    public NavMeshAgent agent;
    public EnemyAI enemyAI;
    public AudioSource screamAudio;

    [Header("States (Animator adlarýyla birebir)")]
    public string eatingState = "Eating";
    public string standUpState = "StandUp";
    public string screamState = "Scream";
    public string idleState = "Idle";
    bool _screamEventFired = false;
    Transform player;
    bool isWokenUp;

    int hEating, hStandUp, hScream, hIdle;

    void Reset()
    {
        anim = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        enemyAI = GetComponent<EnemyAI>();
    }

    void Awake()
    {
        player = GameObject.FindWithTag("Player")?.transform;

        hEating = Animator.StringToHash(eatingState);
        hStandUp = Animator.StringToHash(standUpState);
        hScream = Animator.StringToHash(screamState);
        hIdle = Animator.StringToHash(idleState);
        
        if (enemyAI) enemyAI.enabled = false;
        if (agent) agent.enabled = false;

        anim.Play(hEating, 0, 0f);
        anim.Update(0f);
    }

    public void WakeUp()
    {
        if (isWokenUp) return;
        isWokenUp = true;
        StartCoroutine(WakeSequence());
    }
    public void Scream()
    {
        
        if (_screamEventFired) return;
        _screamEventFired = true;

        if (screamAudio && !screamAudio.isPlaying)
            screamAudio.Play();

    }

    IEnumerator WakeSequence()
    {
        // Ayaða kalk
        anim.CrossFadeInFixedTime(hStandUp, 0.1f);
        // Kalkarken oyuncuya dön
        yield return RotateWhileInState(hStandUp);

        // Çýðlýk
        if (screamAudio) screamAudio.Play();
        anim.CrossFadeInFixedTime(hScream, 0.05f);
        // Çýðlýk boyunca da oyuncuya dönük kal
        yield return RotateWhileInState(hScream);

        // AI’yi aç ? normal davranýþ
        if (agent && !agent.enabled) agent.enabled = true;
        if (enemyAI && !enemyAI.enabled) enemyAI.enabled = true;

        anim.CrossFadeInFixedTime(hIdle, 0.1f);
    }

    IEnumerator RotateWhileInState(int stateHash)
    {
        // state’e girsin
        yield return new WaitUntil(() => anim.GetCurrentAnimatorStateInfo(0).shortNameHash == stateHash);

        // Agent’ý geçici olarak rotasyon yönetmesin
        bool prevUpdateRotation = false;
        if (agent && agent.enabled) { prevUpdateRotation = agent.updateRotation; agent.updateRotation = false; }

        while (anim.GetCurrentAnimatorStateInfo(0).shortNameHash == stateHash &&
               anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.98f &&
               !anim.IsInTransition(0))
        {
            if (player)
            {
                Vector3 dir = (player.position - transform.position);
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
                }
            }
            yield return null;
        }

        if (agent && agent.enabled) agent.updateRotation = prevUpdateRotation;
    }
}
