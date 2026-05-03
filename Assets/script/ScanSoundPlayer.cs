using UnityEngine;

public class ScanSoundPlayer : MonoBehaviour
{
    [Header("Sound to play when scan succeeds")]
    public AudioClip scanSound;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;   // 2D sound
        audioSource.playOnAwake = false;
    }

    public void PlayScanSound()
    {
        if (scanSound != null)
            audioSource.PlayOneShot(scanSound);
    }
}
