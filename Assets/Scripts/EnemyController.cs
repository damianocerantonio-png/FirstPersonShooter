using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform player;

    public float speed = 5;
    public float fleeDistance = 10f;

    [Header("Salute")]
    public float maxHealth = 100f;
    public float health;
    public float lowHealthThreshold = 30f;

    [Header("Attacco")]
    public float attackDistance = 2f;
    public float damage = 10f;
    public float attackRate = 1.5f;

    private float nextAttackTime = 0f;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = speed;
        agent.acceleration = 20f;
        agent.angularSpeed = 720f;
        agent.stoppingDistance = 1f;

        health = maxHealth;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

       
        if (distanceToPlayer <= attackDistance)
        {
            agent.SetDestination(transform.position); 

            if (Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }

            return;
        }

        
        if (health <= lowHealthThreshold)
        {
            Flee();
        }
        else
        {
           
            Chase();
        }
    }

    void Chase()
    {
        agent.SetDestination(player.position);
    }

    void Flee()
    {
        Vector3 dirToPlayer = transform.position - player.position;
        Vector3 newPos = transform.position + dirToPlayer.normalized * fleeDistance;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(newPos, out hit, 5f, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    void Attack()
    {
        Debug.Log("Enemy ATTACK!");

        PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}