using UnityEngine;

public class horn_sound : MonoBehaviour
{
    AudioManager manager;

    // Update is called once per frame
    void Update()
    {
        manager.Play("car_horn");
    }
}
