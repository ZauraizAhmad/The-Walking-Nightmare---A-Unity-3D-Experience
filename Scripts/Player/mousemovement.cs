using UnityEngine;

public class mousemovement : MonoBehaviour
{
    public Transform playerBody;

    // Reference to the player (for left-right rotation)

    public float mouseSensitivity = 100f;

    float xRotation = 0f;

    // Stores up-down rotation of the camera

    void Start()
    {

        // Lock and hide mouse cursor

        Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = false;
    }

    void Update()

    {

        // Read mouse movement

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Rotate player left-right on Y-axis

        playerBody.Rotate(Vector3.up * mouseX);

        // Rotate camera up-down on X-axis

        xRotation -= mouseY;

        xRotation = Mathf.Clamp(xRotation, -50f, 50f);

        // Apply rotation to camera

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
