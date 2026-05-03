using UnityEngine;

public class DraggableLetter : MonoBehaviour
{
    public string letterName;
    public Camera arCamera;
    public UISlot[] slots;
    public GameObject failMessage;
    public LetterGameManager gameManager;
    public Vector3 startPosition;

    // ★ 新增：每个字母的发音文件，在Inspector里拖入对应的音频
    public AudioClip letterSound;

    private bool isDragging;
    private float distanceFromCamera;

    private Vector3 startLocalPosition;
    private Quaternion startLocalRotation;

    private void Start()
    {
        if (arCamera == null)
            arCamera = Camera.main;

        slots = FindObjectsByType<UISlot>(FindObjectsSortMode.None);

        if (gameManager == null)
            gameManager = FindFirstObjectByType<LetterGameManager>();

        startLocalPosition = transform.localPosition;
        startLocalRotation = transform.localRotation;

        Debug.Log("Found slots: " + slots.Length + " on " + letterName);

        if (gameManager == null)
            Debug.LogError("GameManager still missing on " + letterName);
        else
            Debug.Log("GameManager found on " + letterName);
    }

    private void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            Ray ray = arCamera.ScreenPointToRay(touch.position);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    isDragging = true;
                    distanceFromCamera = Vector3.Distance(arCamera.transform.position, transform.position);

                    // ★ 播放字母发音
                    if (letterSound != null)
                    {
                        AudioSource audioSource = GetComponent<AudioSource>();
                        if (audioSource != null)
                        {
                            audioSource.PlayOneShot(letterSound);
                        }
                    }

                    Debug.Log("Picked up: " + letterName);
                }
            }
        }

        if (touch.phase == TouchPhase.Moved && isDragging)
        {
            Vector3 screenPos = new Vector3(touch.position.x, touch.position.y, distanceFromCamera);
            transform.position = arCamera.ScreenToWorldPoint(screenPos);
        }

        if ((touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) && isDragging)
        {
            isDragging = false;
            CheckSlotByScreenRect(touch.position);
        }
    }

    private void CheckSlotByScreenRect(Vector2 touchPosition)
    {
        if (slots == null || slots.Length == 0)
        {
            Debug.LogError("Slots array is empty on " + letterName);
            return;
        }

        foreach (UISlot slot in slots)
        {
            if (slot == null)
            {
                Debug.LogError("One slot element is missing on " + letterName);
                continue;
            }

            RectTransform rect = slot.GetComponent<RectTransform>();

            if (rect == null)
            {
                Debug.LogError("Slot has no RectTransform: " + slot.name);
                continue;
            }

            if (IsTouchInsideRect(rect, touchPosition))
            {
                Debug.Log("Slot detected: " + slot.correctLetter);

                if (gameManager == null)
                {
                    Debug.LogError("GameManager is missing on " + letterName);
                    return;
                }

                if (slot.correctLetter == letterName && gameManager.CanPlaceLetter(letterName))
                {
                    Debug.Log("Correct: " + letterName);

                    if (slot.filledLetterUI != null)
                        slot.filledLetterUI.SetActive(true);

                    Vector2 slotScreenPosition = RectTransformUtility.WorldToScreenPoint(null, rect.position);
                    gameManager.PlayStarParticleAtScreenPosition(slotScreenPosition);

                    if (letterName == "A" && gameManager.bedtimeNotification != null)
                    {
                        gameManager.bedtimeNotification.ShowAfterDelay();
                    }

                    gameManager.PlaceCorrectLetter();
                    gameObject.SetActive(false);
                }
                else
                {
                    Debug.Log("Wrong slot or wrong order.");

                    if (gameManager != null)
                        gameManager.ShowFailUI(this);
                    else if (failMessage != null)
                        failMessage.SetActive(true);
                }

                return;
            }
        }

        Debug.Log("No slot detected by rect.");
    }

    private Vector2 GetSlotScreenPosition(RectTransform slotRect)
    {
        Canvas parentCanvas = slotRect.GetComponentInParent<Canvas>();

        Camera uiCamera = null;

        if (parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCamera = parentCanvas.worldCamera;

        return RectTransformUtility.WorldToScreenPoint(uiCamera, slotRect.position);
    }

    private bool IsTouchInsideRect(RectTransform rectTransform, Vector2 touchPosition)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        float minX = corners[0].x;
        float maxX = corners[2].x;
        float minY = corners[0].y;
        float maxY = corners[2].y;

        return touchPosition.x >= minX &&
               touchPosition.x <= maxX &&
               touchPosition.y >= minY &&
               touchPosition.y <= maxY;
    }

    public void ResetToStartPosition()
    {
        transform.localPosition = startLocalPosition;
        transform.localRotation = startLocalRotation;
        gameObject.SetActive(true);
    }
}
