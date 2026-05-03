using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ChairDetectionLogger : MonoBehaviour
{
    ARTrackedObjectManager m_ObjectManager;

    void Awake()
    {
        m_ObjectManager = GetComponent<ARTrackedObjectManager>();

        if (m_ObjectManager == null)
        {
            m_ObjectManager = GetComponentInParent<ARTrackedObjectManager>();
        }

        if (m_ObjectManager == null)
        {
            Debug.LogError("未找到 ARTrackedObjectManager！请将本脚本挂在 ARTrackedObjectManager 所在物体或其子物体上。");
            return;
        }

        // 使用旧事件（兼容 AR Foundation 4.x/5.x/6.x）
        m_ObjectManager.trackedObjectsChanged += OnTrackedObjectsChanged;
        Debug.Log("ChairDetectionLogger 已就绪，开始监听物体检测事件...");
    }

    void OnTrackedObjectsChanged(ARTrackedObjectsChangedEventArgs args)
    {
        foreach (var added in args.added)
        {
            // 不使用 ?. 运算符，直接判空
            if (added.referenceObject != null)
            {
                Debug.Log($"检测到物体！名称: {added.referenceObject.name}, GUID: {added.referenceObject.guid}");
            }
            else
            {
                Debug.Log("检测到物体，但 referenceObject 为空");
            }
        }

        foreach (var updated in args.updated)
        {
            if (updated.referenceObject != null)
            {
                Debug.Log($"物体更新：{updated.referenceObject.name}");
            }
        }

        foreach (var removed in args.removed)
        {
            if (removed.referenceObject != null)
            {
                Debug.Log($"物体丢失：{removed.referenceObject.name}");
            }
        }
    }

    void OnDestroy()
    {
        if (m_ObjectManager != null)
        {
            m_ObjectManager.trackedObjectsChanged -= OnTrackedObjectsChanged;
        }
    }
}
