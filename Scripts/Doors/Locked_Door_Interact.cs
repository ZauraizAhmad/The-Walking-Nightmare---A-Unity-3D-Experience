using UnityEngine;

public class Locked_Door_Interact : MonoBehaviour
{
    public float interactDistance = 3f;
    public LayerMask doorLayer;

    private InventoryManager inventory;

    void Start()
    {
        inventory = GetComponent<InventoryManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, doorLayer))
        {
            locked_door door = hit.collider.GetComponentInParent<locked_door>();
            if (door != null)
            {
                door.Interact(inventory);
            }
        }
    }
}
