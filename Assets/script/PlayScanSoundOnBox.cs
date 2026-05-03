using UnityEngine;

public class PlayScanSoundOnBox : MonoBehaviour
{
    [Header("Sound to play when box appears (scan success)")]
    public AudioClip scanSound;

    private AudioSource audioSource;
    private static bool soundPlayed = false;

    private void Awake()
    {
        // Add AudioSource automatically
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;   // 2D sound
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        // Start is called after the object is activated.
        // Since boxUI starts hidden and becomes active on scan, this will fire at the right time.
        if (!soundPlayed && scanSound != null)
        {
            audioSource.PlayOneShot(scanSound);
            soundPlayed = true;
            Debug.Log("Scan sound played from boxUI");
        }
    }
}
