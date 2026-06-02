using UnityEngine;

public class DoorInteract : MonoBehaviour
{
    public float range = 3f;
    public LayerMask doorLayer;
    public GameObject doorText;
    public GameObject lockedDoorText;

    void Update()
    {
        // 1. Define the Ray once
        Ray ray = new Ray(transform.position, transform.forward);

        // 2. Check if the player is looking at a door
        bool isLookingAtDoor = Physics.Raycast(ray, out RaycastHit hit, range, doorLayer);

        // 3. Update the UI visibility based on the Raycast result
        doorText.SetActive(isLookingAtDoor);

        // 4. Handle Interaction
        if (isLookingAtDoor && Input.GetKeyDown(KeyCode.E))
        {
            // We already have the 'hit' data from the check above!
            DoorController door = hit.collider.GetComponentInParent<DoorController>();

            if (door != null)
            {
                door.ToggleDoor();
            }
        }
    }
}