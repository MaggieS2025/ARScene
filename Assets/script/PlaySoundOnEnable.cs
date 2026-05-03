using UnityEngine;

public class PlaySoundOnEnable : MonoBehaviour
{
    public AudioClip soundToPlay;
    public float delay = 0.1f;

    private AudioSource audioSource;

    void Awake()
    {
        // 确保有AudioSource组件
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void OnEnable()
    {
        if (soundToPlay != null)
            StartCoroutine(PlayWithDelay());
    }

    System.Collections.IEnumerator PlayWithDelay()
    {
        yield return new WaitForSeconds(delay);
        audioSource.PlayOneShot(soundToPlay);
    }
}
