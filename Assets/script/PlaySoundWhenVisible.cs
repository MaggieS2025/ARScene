using UnityEngine;

public class PlaySoundWhenVisible : MonoBehaviour
{
    [Header("Sound to play when this letter first appears on screen")]
    public AudioClip scanSound;

    private AudioSource audioSource;
    private bool hasPlayed = false;

    // Static flag to ensure only one letter plays the sound globally
    private static bool soundAlreadyPlayed = false;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;   // 2D sound
        audioSource.playOnAwake = false;
    }

    private void Update()
    {
        // If the sound hasn't been played yet, and this letter is now visible in the hierarchy...
        if (!soundAlreadyPlayed && isActiveAndEnabled && scanSound != null)
        {
            audioSource.PlayOneShot(scanSound);
            soundAlreadyPlayed = true;   // Make sure no other letter plays it again
            hasPlayed = true;
            Debug.Log("Scan success sound played from " + gameObject.name);
        }
    }
}

