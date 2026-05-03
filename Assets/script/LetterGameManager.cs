using UnityEngine;
using System.Collections;   // Required for IEnumerator (coroutine)

public class LetterGameManager : MonoBehaviour
{
    public string[] correctOrder = { "C", "H", "A", "I", "R" };
    private int currentIndex = 0;

    public GameObject failUI;
    public GameObject successUI;

    [Header("Notification")]
    public BedtimeNotificationController bedtimeNotification;

    [Header("FX")]
    public Canvas fxCanvas;
    public ParticleSystem starParticle;
    public ParticleSystem confettiParticle;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip correctAudio;
    public AudioClip continueCorrectAudio;
    public AudioClip failAudio;
    public AudioClip successAudio;
    public AudioClip wordVoiceAudio;   // Pronunciation of the whole word

    private int correctStreak = 0;
    public float starScale = 1f;
    public float confettiScale = 5f;

    private DraggableLetter wrongLetter;

    private void Start()
    {
        if (failUI != null)
            failUI.SetActive(false);

        if (successUI != null)
            successUI.SetActive(false);

        StopAndClearParticle(starParticle);
        StopAndClearParticle(confettiParticle);
    }

    public bool CanPlaceLetter(string letterName)
    {
        if (currentIndex >= correctOrder.Length)
            return false;
        return letterName == correctOrder[currentIndex];
    }

    public void PlaceCorrectLetter()
    {
        currentIndex++;
        correctStreak++;

        if (currentIndex >= correctOrder.Length)
        {
            Debug.Log("Word completed!");

            // Play the word pronunciation first, then the cheering sound
            StartCoroutine(PlayWordThenCheer(wordVoiceAudio, successAudio));

            if (successUI != null)
            {
                successUI.SetActive(true);
                Debug.Log("Success UI ON");
            }
            else
            {
                Debug.LogWarning("Success UI is not assigned!");
            }

            PlayConfettiAtCenter();
        }
        else
        {
            if (correctStreak >= 3)
                PlaySound(continueCorrectAudio);
            else
                PlaySound(correctAudio);
        }
    }

    // Coroutine: word pronunciation plays first, then the cheer sound
    private IEnumerator PlayWordThenCheer(AudioClip wordClip, AudioClip cheerClip)
    {
        if (audioSource != null && wordClip != null)
        {
            audioSource.PlayOneShot(wordClip);
            yield return new WaitForSeconds(wordClip.length);
        }

        if (audioSource != null && cheerClip != null)
        {
            audioSource.PlayOneShot(cheerClip);
        }
    }

    public void PlayStarParticleAtScreenPosition(Vector2 screenPosition)
    {
        if (starParticle == null)
        {
            Debug.LogWarning("Star Particle is not assigned!");
            return;
        }

        if (fxCanvas == null)
        {
            Debug.LogWarning("FX Canvas is not assigned!");
            return;
        }

        RectTransform fxCanvasRect = fxCanvas.GetComponent<RectTransform>();

        Camera fxCamera = null;
        if (fxCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            fxCamera = fxCanvas.worldCamera;

        screenPosition.x = Mathf.Clamp(screenPosition.x, 0f, Screen.width);
        screenPosition.y = Mathf.Clamp(screenPosition.y, 0f, Screen.height);

        bool converted = RectTransformUtility.ScreenPointToLocalPointInRectangle(
            fxCanvasRect,
            screenPosition,
            fxCamera,
            out Vector2 localPoint
        );

        if (!converted)
        {
            Debug.LogWarning("Could not convert star position. Using fallback center.");
            localPoint = Vector2.zero;
        }

        starParticle.gameObject.SetActive(true);
        starParticle.transform.localPosition = new Vector3(localPoint.x, localPoint.y, 0f);
        starParticle.transform.localRotation = Quaternion.identity;
        starParticle.transform.localScale = Vector3.one * starScale;

        StopAndClearParticle(starParticle);
        starParticle.Simulate(0f, true, true);
        starParticle.Play(true);

        Debug.Log("Star Particle PLAY at FXCanvas local position: " + localPoint);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;
        audioSource.PlayOneShot(clip);
    }

    private void PlayConfettiAtCenter()
    {
        if (confettiParticle == null)
        {
            Debug.LogWarning("Confetti Particle is not assigned!");
            return;
        }

        confettiParticle.gameObject.SetActive(true);
        confettiParticle.transform.localPosition = Vector3.zero;
        confettiParticle.transform.localRotation = Quaternion.identity;
        confettiParticle.transform.localScale = Vector3.one * confettiScale;

        StopAndClearParticle(confettiParticle);
        confettiParticle.Play(true);

        Debug.Log("Confetti Particle PLAY at FXCanvas local center");
    }

    private void StopAndClearParticle(ParticleSystem particle)
    {
        if (particle == null)
            return;
        particle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        particle.Clear(true);
    }

    public void ShowFailUI(DraggableLetter letter)
    {
        wrongLetter = letter;
        correctStreak = 0;
        PlaySound(failAudio);
        if (failUI != null)
            failUI.SetActive(true);
    }

    public void OnRetryButton()
    {
        if (wrongLetter != null)
        {
            wrongLetter.ResetToStartPosition();
            wrongLetter = null;
        }
        if (failUI != null)
            failUI.SetActive(false);
    }

    public string GetCurrentLetter()
    {
        if (currentIndex >= correctOrder.Length)
            return "";
        return correctOrder[currentIndex];
    }
}
