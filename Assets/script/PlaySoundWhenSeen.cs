using UnityEngine;

public class PlaySoundWhenSeen : MonoBehaviour
{
    [Header("Sound to play when first seen by camera")]
    public AudioClip scanSound;

    private AudioSource audioSource;
    private static bool soundPlayed = false;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;   // 2D sound
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        if (soundPlayed || scanSound == null) return;

        Renderer r = GetComponent<Renderer>();
        if (r != null && r.isVisible)
        {
            audioSource.PlayOneShot(scanSound);
            soundPlayed = true;
            Debug.Log("Scan sound played on " + gameObject.name);
        }
    }
}
