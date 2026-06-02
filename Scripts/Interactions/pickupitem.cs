using UnityEngine;
using TMPro;

public class PickupItem : MonoBehaviour
{
    public GameObject pickupText;
    public string itemName;
    public GameObject flashlightOnArm; // Drag the flashlight on the Player's arm here

    private TextMeshProUGUI pickupTMP;
    private InventoryManager inventory;
    private bool pickedUp = false;
    public bool hascarkey = false;

    void Start()
    {
        pickupTMP = pickupText.GetComponentInChildren<TextMeshProUGUI>();
        pickupText.SetActive(false);

        inventory = GameObject.FindGameObjectWithTag("Player")
                               .GetComponent<InventoryManager>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player") || pickedUp) return;

        pickupText.SetActive(true);
        pickupTMP.text = "Press E to pick up " + itemName;

        if (Input.GetKeyDown(KeyCode.E))
        {
            // --- NEW LOGIC START ---
            if (itemName == "Flashlight")
            {
                // Just turn on the arm flashlight, don't call inventory
                if (flashlightOnArm != null)
                    flashlightOnArm.SetActive(true);
            }
            else
            {
                inventory.PickupItem(itemName);
            }

            if (itemName == "Car Key")
            {
                inventory.hascarkey = true;
            }

            // --- NEW LOGIC END ---

            pickupText.SetActive(false);
            pickedUp = true;
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            pickupText.SetActive(false);
    }
}