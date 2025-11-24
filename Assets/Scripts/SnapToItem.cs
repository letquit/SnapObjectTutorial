using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// SnapToItem类用于实现滚动列表的自动吸附功能，当用户停止滚动时，
/// 自动将列表项吸附到中心位置，并显示当前选中项的名称。
/// </summary>
public class SnapToItem : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RectTransform contentPanel;
    public RectTransform sampleListItem;

    public HorizontalLayoutGroup HLG;

    public TMP_Text NameLabel;
    public string[] ItemNames;

    private bool isSnapped;

    public float snapForce;
    private float snapSpeed;

    /// <summary>
    /// Start方法在脚本实例被启用时调用，初始化吸附状态为false。
    /// </summary>
    private void Start()
    {
        isSnapped = false;
    }
    
    /// <summary>
    /// Update方法每帧调用，处理滚动列表的吸附逻辑和当前选中项的文本更新。
    /// 当滚动速度低于阈值且未完成吸附时，执行吸附动画；
    /// 当滚动速度高于阈值时，重置吸附状态并显示占位文本。
    /// </summary>
    private void Update()
    {
        // 计算当前应该吸附到的列表项索引
        int currentItem =
            Mathf.RoundToInt(0 - contentPanel.localPosition.x / (sampleListItem.rect.width + HLG.spacing));

        // 当滚动速度较慢且尚未完成吸附时，执行吸附逻辑
        if (scrollRect.velocity.magnitude < 200 && !isSnapped)
        {
            scrollRect.velocity = Vector2.zero;
            snapSpeed += snapForce * Time.deltaTime;
            contentPanel.localPosition = new Vector3(
                Mathf.MoveTowards(contentPanel.localPosition.x, 0 - currentItem * (sampleListItem.rect.width + HLG.spacing), snapSpeed),
                contentPanel.localPosition.y,
                contentPanel.localPosition.z);
            NameLabel.text = ItemNames[currentItem];
            
            // 检查是否已完成吸附到目标位置
            if (contentPanel.localPosition.x == 0 - currentItem * (sampleListItem.rect.width + HLG.spacing))
            {
                isSnapped = true;
            }
        }

        // 当滚动速度较快时，重置吸附状态并显示占位文本
        if (scrollRect.velocity.magnitude > 200)
        {
            NameLabel.text = "_______";
            isSnapped = false;
            snapSpeed = 0;
        }
    }
}