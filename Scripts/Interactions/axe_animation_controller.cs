using UnityEngine;

public class axe_animation_controller : MonoBehaviour
{
    private Animator animator;
    private bool canAttack = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        animator.SetTrigger("Equip");
        canAttack = true;
    }

    void Update()
    {
        float speed = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) ? 1f : 0f;
        animator.SetFloat("Speed", speed); // Controls Idle ↔ Walk blend

        if (!canAttack) return;

        if (Input.GetMouseButtonDown(0)) // Left click
        {
            animator.SetTrigger("Attack"); // Interrupts movement
        }
    }
}