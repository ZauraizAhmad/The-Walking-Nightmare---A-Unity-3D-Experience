using UnityEngine;

public class locked_door : MonoBehaviour
{
    public GameObject lockedDoorText;

    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpen = false;
    private bool isLocked = true;

    private Quaternion closedRot;
    private Quaternion openRot;

    void Start()
    {
        closedRot = transform.rotation;
        openRot = Quaternion.Euler(transform.eulerAngles + new Vector3(0f, openAngle, 0f));
    }

    void Update()
    {
        // Smooth rotation
        if (isOpen)
            transform.rotation = Quaternion.Slerp(transform.rotation, openRot, Time.deltaTime * openSpeed);
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, closedRot, Time.deltaTime * openSpeed);
    }

    // Call when player interacts with the door
    public void Interact(InventoryManager inventory)
    {
        // Check if door is locked
        if (isLocked)
        {
            // Check if player has Key 1 equipped
            if (inventory.GetEquippedItemName() == "Key 1")
            {
                UnlockDoor();
                Debug.Log("Door unlocked with Key 1!");
            }
            else
            {
                lockedDoorText.SetActive(true);
                Invoke("HideDoorLocked", 2f);
            }
        }
        else
        {
            // Toggle open/close if already unlocked
            isOpen = !isOpen;
        }
    }

    private void UnlockDoor()
    {
        isLocked = false;
        isOpen = true;
    }

    public void HideDoorLocked ()
    {
        lockedDoorText?.SetActive(false);
    }
}
