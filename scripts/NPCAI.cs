using UnityEngine;
using UnityEngine.AI;

public class NPCAI : MonoBehaviour
{
    public float wanderRadius = 10f;
    public float wanderTimer = 5f;
    public float walkSpeed = 2f;
    public float runSpeed = 4f;

    private NavMeshAgent agent;
    private Animator animator;
    private float timer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= wanderTimer && !agent.pathPending)
        {
            Vector3 newPos = GetRandomPoint(agent.transform.position, wanderRadius);
            agent.SetDestination(newPos);
            agent.speed = walkSpeed;
            timer = 0f;
        }
        UpdateAnimator();
    }

    void UpdateAnimator()
    {
        float agentSpeed = agent.velocity.magnitude / runSpeed;
        animator.SetFloat("Speed", agentSpeed);
    }
    Vector3 GetRandomPoint(Vector3 center, float radius)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * radius;
        NavMeshHit hit;

        if (NavMesh.SamplePosition(randomPoint, out hit, radius, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return center;
    }
}
