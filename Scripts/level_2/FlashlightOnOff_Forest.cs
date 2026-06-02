using UnityEngine;

public class FlashlightOnOff_Forest : MonoBehaviour
{
    public Light flashlightLight; // Assign your Point Light in the Inspector
    private bool isOn = false;

    void Start()
    {
        if (flashlightLight != null)
            flashlightLight.enabled = isOn; // Make sure it's off at start
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (flashlightLight != null)
            {
                isOn = !isOn;                 // Toggle state
                flashlightLight.enabled = isOn;
            }
        }
    }
}
