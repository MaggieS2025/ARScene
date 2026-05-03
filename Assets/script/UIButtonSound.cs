using UnityEngine;

public class UIButtonSound : MonoBehaviour
{
    public AudioClip clickSound;
    public float volume = 0.5f;   // ← 新加的，默认 0.5，你可以改小一点比如 0.3

    public void PlayClickSound()
    {
        if (clickSound != null)
            AudioSource.PlayClipAtPoint(clickSound, Camera.main.transform.position, volume);
    }
}
