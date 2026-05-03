using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEditor.Events;

public class BatchAddButtonSound : EditorWindow
{
    [MenuItem("Tools/一键为所有按钮添加点击音效")]
    static void AddClickSoundToAllButtons()
    {
        // 1. 加载音频文件（需放在 Assets/Resources/click.wav）
        AudioClip clickClip = Resources.Load<AudioClip>("click");
        if (clickClip == null)
        {
            Debug.LogError("未找到音频文件！请确保 Assets/Resources/click.wav 存在。");
            return;
        }

        // 2. 获取场景中所有 Button（包括未激活的）
        Button[] allButtons = Resources.FindObjectsOfTypeAll<Button>();
        int count = 0;

        foreach (Button btn in allButtons)
        {
            // 排除预制体资源，只处理真正在场景里的物体
            if (btn.gameObject.scene.name == null) continue;

            // 3. 添加 UIButtonSound 组件（如果还没有的话）
            UIButtonSound sound = btn.GetComponent<UIButtonSound>();
            if (sound == null)
                sound = Undo.AddComponent<UIButtonSound>(btn.gameObject); // 使用 Undo 支持撤销，并防止空引用

            // 如果添加失败（极小概率），则跳过
            if (sound == null)
            {
                Debug.LogWarning($"无法为 {btn.name} 添加 UIButtonSound 组件");
                continue;
            }

            // 4. 把音频文件赋值给 clickSound 字段
            sound.clickSound = clickClip;

            // 5. 在按钮的 OnClick 事件里添加 PlayClickSound 方法
            //    先检查是否已经绑定了，避免重复
            bool alreadyBound = false;
            int eventCount = btn.onClick.GetPersistentEventCount();
            for (int i = 0; i < eventCount; i++)
            {
                if (btn.onClick.GetPersistentTarget(i) == sound &&
                    btn.onClick.GetPersistentMethodName(i) == "PlayClickSound")
                {
                    alreadyBound = true;
                    break;
                }
            }

            if (!alreadyBound)
            {
                UnityEventTools.AddPersistentListener(btn.onClick, sound.PlayClickSound);
            }

            EditorUtility.SetDirty(btn.gameObject);
            count++;
        }

        Debug.Log($"成功！已为 {count} 个按钮添加点击音效。");
    }
}
