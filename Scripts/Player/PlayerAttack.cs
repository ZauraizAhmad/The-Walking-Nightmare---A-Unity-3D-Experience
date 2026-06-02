using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Animator anim;
    public float attackCooldown = 0.8f;
    float lastAttackTime;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= lastAttackTime + attackCooldown)
        {
            anim.SetTrigger("Attack");
            lastAttackTime = Time.time;
        }
    }
}
