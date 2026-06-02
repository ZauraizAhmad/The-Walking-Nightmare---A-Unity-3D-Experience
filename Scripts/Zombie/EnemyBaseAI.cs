using UnityEngine;
using UnityEngine.AI;
public class EnemyBaseAI : MonoBehaviour
{
    protected NavMeshAgent agent;
    protected Transform player;
    protected Animator anim;
    [Header("Common Settings")]
    [SerializeField] float sightRange = 5f;
    [SerializeField] float attackRange = 2f;
    protected bool playerInSight;
    protected bool playerInAttackRange;
    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
        anim = GetComponent<Animator>();
    }
    protected virtual void Update()
    {
        float distance = Vector3.Distance(transform.position,
        player.position);
        playerInSight = distance <= sightRange;
        playerInAttackRange = distance <= attackRange;
    }
}