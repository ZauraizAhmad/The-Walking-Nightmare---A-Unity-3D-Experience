using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LEVEL_1_END : MonoBehaviour
{
    private bool playerInside = false;
    public GameObject CarKeyText;
    public GameObject Cartext;
    void Update()
    {
        Cartext.SetActive(playerInside);

        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            InventoryManager inventory = FindObjectOfType<InventoryManager>();




            if (inventory != null && inventory.hascarkey)
            {
                SceneManager.LoadScene(2);
            }
            else
            {
                Debug.Log("You need the car key!");
                Cartext.SetActive(false);
                CarKeyText.SetActive(true);
                Invoke("hideCarText", 2f);
            }
        }
    }


private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }

    private void hideCarText()
    {
        CarKeyText.SetActive(false);
    }
}
