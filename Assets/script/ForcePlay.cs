using UnityEngine;

public class ForcePlay : MonoBehaviour
{
    public AudioClip clip;

    void Start()
    {
        if (clip != null)
        {
            AudioSource src = GetComponent<AudioSource>();
            if (src != null)
            {
                src.PlayOneShot(clip);
                Debug.Log("ForcePlay: 已播放 " + clip.name);
            }
            else
            {
                Debug.LogError("ForcePlay: 没有 AudioSource 组件！");
            }
        }
        else
        {
            Debug.LogError("ForcePlay: clip 为空！");
        }
    }
}
