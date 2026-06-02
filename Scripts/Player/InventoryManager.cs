using System;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [System.Serializable]
    public class InventoryItem
    {
        public string itemName;          // Name to display / identify
        public GameObject inHandObject;  // Object to show in hand
        public GameObject uiObject;      // UI icon for inventory

        [HideInInspector]
        public bool isPickedUp = false; // Track if player has picked it up
    }

    public InventoryItem[] items;      // All items in the game

    private InventoryItem currentItem; // Currently equipped item

    public bool hascarkey = false;

    void Start()
    {
        // Make sure all in-hand objects and UI are off
        foreach (InventoryItem item in items)
        {
            if (item.inHandObject != null)
                item.inHandObject.SetActive(false);
            if (item.uiObject != null)
                item.uiObject.SetActive(false);
        }
    }

    void Update()
    {
        // Equip items with number keys (Alpha1, Alpha2, ...)
        for (int i = 0; i < items.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                if (items[i].isPickedUp)  // Only equip if picked up
                    EquipItem(items[i].itemName);
            }
        }

    }

    public void PickupItem(string itemName)
    {
        InventoryItem item = Array.Find(items, x => x.itemName == itemName);
        if (item == null) return;

        item.isPickedUp = true;  // Player now owns this item
        EquipItem(itemName);     // Equip it automatically
    }


    public void EquipItem(string itemName)
    {
        InventoryItem item = Array.Find(items, x => x.itemName == itemName);
        if (item == null) return;

        UnequipCurrentItem();

        currentItem = item;

        if (currentItem.inHandObject != null)
            currentItem.inHandObject.SetActive(true);

        if (currentItem.uiObject != null)
            currentItem.uiObject.SetActive(true);
    }

    private void UnequipCurrentItem()
    {
        if (currentItem == null) return;

        if (currentItem.inHandObject != null)
            currentItem.inHandObject.SetActive(false);
    }

    // Check if player has this item (for doors, etc.)
    public bool HasItem(string itemName)
    {
        return Array.Exists(items, x => x.itemName == itemName);
    }

    public string GetEquippedItemName()
    {
        return currentItem != null ? currentItem.itemName : null;
    }

}
