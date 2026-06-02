using UnityEngine;

[System.Serializable]
public class Sound
{ 
public string name;

public AudioClip clip;

[Range(0f, 1f)]
public float volume = 1f;

[Range(-3f, 3f)]
public float pitch = 1f;

public bool loop;

[Tooltip("Use for gunshots, footsteps, rapid sounds")]
public bool playOneShot;

[Tooltip("0 = 2D sound, 1 = 3D sound")]
[Range(0f, 1f)]

public float spatialBlend = 0f;

public SoundType type;

[HideInInspector]
public AudioSource source;
}
public enum SoundType {

    Music,
    SFX,
    UI
}