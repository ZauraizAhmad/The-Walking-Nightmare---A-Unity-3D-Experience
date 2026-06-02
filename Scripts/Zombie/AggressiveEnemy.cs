using UnityEngine;
public class AggressiveEnemy : EnemyBaseAI
{
    [Header("Attack")]
    public float attackCooldown = 1.5f;
    private float lastAttackTime;
    protected override void Update()
    {
        base.Update();
        // Always sync animation with NavMeshAgent
        anim.SetFloat("Speed", agent.velocity.magnitude);
        if (playerInSight && !playerInAttackRange)
        {
            ChasePlayer();
        }
        else if (playerInAttackRange)
        {
            AttackPlayer();
        }
        else
        {
            agent.isStopped = true;
            anim.SetFloat("Speed", 0);
        }
    }
    void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }
    void AttackPlayer()
    {
        agent.isStopped = true;
        anim.SetFloat("Speed", 0);
        // Smooth rotation towards player (NO LookAt conflict)
        Vector3 direction = (player.position -
        transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation =
            Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 8f
            );
        }
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            int rand = Random.Range(0, 2);
            if (rand == 0)
                anim.SetTrigger("PunchTrigger");
            else
                anim.SetTrigger("KickTrigger");
            lastAttackTime = Time.time;
        }
    }

    public int damage = 15;

    public void DealDamageToPlayer()
    {
        if (playerInAttackRange)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            if (health != null)
                health.TakeDamage(damage);
        }
    }
}