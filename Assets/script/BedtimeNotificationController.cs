using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class BedtimeNotificationController : MonoBehaviour
{
    public GameObject notificationUI;
    public VideoPlayer videoPlayer;

    public float delayBeforeShow = 3f;
    public float showDuration = 5f;

    private Coroutine playRoutine;

    private void Start()
    {
        if (notificationUI != null)
            notificationUI.SetActive(false);

        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.waitForFirstFrame = true;
        }
    }

    public void ShowAfterDelay()
    {
        if (playRoutine != null)
            StopCoroutine(playRoutine);

        playRoutine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        yield return new WaitForSeconds(delayBeforeShow);

        if (notificationUI == null || videoPlayer == null)
            yield break;

        notificationUI.SetActive(true);

        videoPlayer.Stop();
        videoPlayer.time = 0;
        videoPlayer.Prepare();

        while (!videoPlayer.isPrepared)
            yield return null;

        videoPlayer.Play();

        yield return new WaitForSeconds(showDuration);

        videoPlayer.Stop();
        notificationUI.SetActive(false);
    }
}