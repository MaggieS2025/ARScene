using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.UI;
using System.Collections;

public class DetectionStatusUI : MonoBehaviour
{
    public ARTrackedObjectManager trackedObjectManager;
    public Image statusImage;

    public Sprite startSprite;
    public Sprite notFoundSprite;
    public GameObject boxUI;

    public float notFoundDelay = 3f;

    [Header("Scan Success Sound")]
    public AudioClip scanSuccessSound;

    private AudioSource audioSource;
    private bool objectDetected = false;
    private bool scanSoundPlayed = false;   // Prevent multiple plays
    private Coroutine notFoundCoroutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;
        audioSource.playOnAwake = false;
    }

    private void Start()
    {
        ShowStartImage();

        if (boxUI != null)
            boxUI.SetActive(false);

        notFoundCoroutine = StartCoroutine(ShowNotFoundAfterDelay());
    }

    private void OnEnable()
    {
        if (trackedObjectManager != null)
            trackedObjectManager.trackablesChanged.AddListener(OnTrackedObjectsChanged);
    }

    private void OnDisable()
    {
        if (trackedObjectManager != null)
            trackedObjectManager.trackablesChanged.RemoveListener(OnTrackedObjectsChanged);
    }

    private void OnTrackedObjectsChanged(ARTrackablesChangedEventArgs<ARTrackedObject> args)
    {
        foreach (var obj in args.added)
        {
            if (obj.trackingState == TrackingState.Tracking)
            {
                ObjectDetected();
                return;
            }
        }

        foreach (var obj in args.updated)
        {
            if (obj.trackingState == TrackingState.Tracking)
            {
                ObjectDetected();
                return;
            }
        }

        foreach (var obj in args.removed)
        {
            objectDetected = false;
            scanSoundPlayed = false;   // Reset so it can play again on next detection
            ShowStartImage();
            RestartNotFoundTimer();
        }
    }

    private void ObjectDetected()
    {
        objectDetected = true;
        StopNotFoundTimer();

        if (statusImage != null)
            statusImage.enabled = false;

        if (boxUI != null)
            boxUI.SetActive(true);

        // Play scan success sound only once per detection
        if (!scanSoundPlayed && scanSuccessSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(scanSuccessSound);
            scanSoundPlayed = true;
            Debug.Log("[DetectionStatusUI] Scan success sound played.");
        }
    }

    private void ShowStartImage()
    {
        if (statusImage != null && startSprite != null)
        {
            statusImage.enabled = true;
            statusImage.sprite = startSprite;
        }
    }

    private IEnumerator ShowNotFoundAfterDelay()
    {
        yield return new WaitForSeconds(notFoundDelay);

        if (!objectDetected && statusImage != null && notFoundSprite != null)
        {
            statusImage.enabled = true;
            statusImage.sprite = notFoundSprite;
        }
    }

    private void RestartNotFoundTimer()
    {
        StopNotFoundTimer();
        notFoundCoroutine = StartCoroutine(ShowNotFoundAfterDelay());
    }

    private void StopNotFoundTimer()
    {
        if (notFoundCoroutine != null)
        {
            StopCoroutine(notFoundCoroutine);
            notFoundCoroutine = null;
        }
    }
}
