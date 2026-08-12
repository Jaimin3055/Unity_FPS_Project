using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public float health = 100f;
    public Animator animator;
    public string hitTrigger = "Hit";
    public string dieTrigger = "die";
    public EnemyAI enemyAI;
    public NavMeshAgent agent;
    public RagdollController ragdollController;

    [Header("Death Effects")]
    public GameObject bloodEffectPrefab;      // Spray
    public GameObject bloodPoolPrefab;         // Naya - growing pool
    public float bloodEffectLifetime = 5f;
    public Vector3 bloodSpawnOffset = new Vector3(0f, 1f, 0f);

    private bool isDead = false;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (enemyAI == null)
            enemyAI = GetComponent<EnemyAI>();

        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (ragdollController == null)
            ragdollController = GetComponent<RagdollController>();
    }

    public void GetDamaged(float damage)
    {
        if (isDead) return;

        health -= damage;

        if (animator != null)
            animator.SetTrigger(hitTrigger);

        if (health <= 0f)
        {
            health = 0f;
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (enemyAI != null)
            enemyAI.enabled = false;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.enabled = false;
        }

        if (ragdollController != null)
            ragdollController.EnableRagdoll();

        // Turant spawn karne ke bajaye, thoda wait karke spawn karo
        StartCoroutine(SpawnBloodAfterRagdollSettles());
    }

    IEnumerator SpawnBloodAfterRagdollSettles()
    {
        // Ragdoll ko girne/settle hone ka time do
        yield return new WaitForSeconds(1.2f);

        SpawnBloodEffect();
    }

    void SpawnBloodEffect()
    {
        Vector3 bodyPosition = transform.position; // fallback

        if (animator != null)
        {
            Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            if (hips != null)
                bodyPosition = hips.position;
        }

        if (bloodEffectPrefab != null)
        {
            Vector3 spawnPos = bodyPosition + Vector3.up * 0.1f;
            GameObject effect = Instantiate(bloodEffectPrefab, spawnPos, Quaternion.identity);
            if (bloodEffectLifetime > 0f)
                Destroy(effect, bloodEffectLifetime);
        }

        if (bloodPoolPrefab != null)
        {
            Vector3 poolPos = new Vector3(bodyPosition.x, 0.05f, bodyPosition.z);
            Instantiate(bloodPoolPrefab, poolPos, Quaternion.Euler(-90, 0, 0));
        }
    }
}