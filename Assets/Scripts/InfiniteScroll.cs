using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 实现无限滚动效果的组件。通过复制子项并动态调整位置，模拟水平方向上的无缝循环滚动。
/// </summary>
public class InfiniteScroll : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RectTransform viewPortTransform;
    public RectTransform contentPanelTransform;
    public HorizontalLayoutGroup HLG;

    public RectTransform[] itemList;

    private Vector2 oldVelocity;
    private bool isUpdated;
    private float groupWidth;

    /// <summary>
    /// 初始化无限滚动逻辑，在开始时实例化额外的UI元素以支持循环效果，并设置初始位置。
    /// </summary>
    private void Start()
    {
        isUpdated = false;
        oldVelocity = Vector2.zero;

        // 计算单个元素宽度加上间距后的总宽度
        float itemWidthWithSpacing = itemList[0].rect.width + HLG.spacing;
        int itemsToAdd = itemList.Length;
        groupWidth = itemsToAdd * itemWidthWithSpacing;

        // 在内容面板前面添加一组副本（用于向左滚动时的衔接）
        for (int i = itemsToAdd - 1; i >= 0; i--)
        {
            RectTransform rt = Instantiate(itemList[i], contentPanelTransform);
            rt.SetAsFirstSibling();
        }

        // 在内容面板后面添加一组副本（用于向右滚动时的衔接）
        for (int i = 0; i < itemsToAdd; i++)
        {
            RectTransform rt = Instantiate(itemList[i], contentPanelTransform);
            rt.SetAsLastSibling();
        }

        // 将内容面板偏移到中间区域，使其看起来是从原始位置开始显示
        contentPanelTransform.localPosition = new Vector3(
            -groupWidth,
            contentPanelTransform.localPosition.y,
            contentPanelTransform.localPosition.z
        );
    }

    /// <summary>
    /// 每帧检测是否需要重置内容面板的位置以实现无限循环效果。
    /// 当内容移动超出边界时，将其重新定位到可视范围内，并保持当前滚动速度不变。
    /// </summary>
    private void Update()
    {
        // 如果上一帧进行了位置修正，则恢复原来的滚动速度
        if (isUpdated)
        {
            isUpdated = false;
            scrollRect.velocity = oldVelocity;
        }

        float x = contentPanelTransform.localPosition.x;
        
        // 向右滚动超过右边界时，将内容整体左移一个单位长度
        if (x > 0f)
        {
            Canvas.ForceUpdateCanvases();
            oldVelocity = scrollRect.velocity;
            contentPanelTransform.localPosition = new Vector3(
                x - groupWidth,
                contentPanelTransform.localPosition.y,
                contentPanelTransform.localPosition.z
            );
            isUpdated = true;
        }
        
        // 向左滚动超过左边界时，将内容整体右移一个单位长度
        if (x < -groupWidth)
        {
            Canvas.ForceUpdateCanvases();
            oldVelocity = scrollRect.velocity;
            contentPanelTransform.localPosition = new Vector3(
                x + groupWidth,
                contentPanelTransform.localPosition.y,
                contentPanelTransform.localPosition.z
            );
            isUpdated = true;
        }
    }
}