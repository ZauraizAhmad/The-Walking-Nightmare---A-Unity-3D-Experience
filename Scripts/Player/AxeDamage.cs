using UnityEngine;

public class AxeDamage : MonoBehaviour
{
    public int damage = 25;
    Collider col;

    void Start()
    {
        col = GetComponent<Collider>();
        col.enabled = false;
    }

    public void EnableDamage()
    {
        col.enabled = true;
        Debug.Log("AXE DAMAGE ON");
    }

    public void DisableDamage()
    {
        col.enabled = false;
        Debug.Log("AXE DAMAGE OFF");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("HIT: " + other.name);

        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemy = other.GetComponent<EnemyHealth>();
            if (enemy != null)
                enemy.TakeDamage(damage);
            else
                Debug.Log("NO EnemyHealth FOUND");
        }
    }
}
