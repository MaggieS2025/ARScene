using UnityEngine;

public class PlaySoundOnStart : MonoBehaviour
{
    public AudioClip soundToPlay;
    public float delay = 0.1f;

    void Start()
    {
        if (soundToPlay != null)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
            
            audioSource.PlayOneShot(soundToPlay);
        }
    }
}
