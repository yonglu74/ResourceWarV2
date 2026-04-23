using UnityEngine;
using UnityEngine.UI;

namespace ResourceWarV2
{
    /// <summary>
    /// 资源信息面板
    /// </summary>
    public class ResourceInfoPanel : MonoBehaviour
    {
        [Header("UI 元素")]
        public Text titleText;
        public Text typeText;
        public Text levelText;
        public Text amountText;
        public Text maxAmountText;
        public Text productionRateText;
        public Button closeButton;

        [Header("显示配置")]
        public bool showOnStart = false;

        private Canvas canvas;
        private RectTransform rectTransform;
        private ResourcePoint currentResourcePoint;

        private void Awake()
        {
            canvas = GetComponent<Canvas>();
            rectTransform = GetComponent<RectTransform>();

            // 初始化事件
            GameEvents.Instance.OnResourcePointClicked += OnResourcePointClicked;

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            // 初始状态
            if (!showOnStart)
            {
                Hide();
            }

            Debug.Log("[ResourceInfoPanel] 资源信息面板已初始化");
        }

        private void OnDestroy()
        {
            // 清理事件
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnResourcePointClicked -= OnResourcePointClicked;
            }
        }

        /// <summary>
        /// 资源点被点击事件
        /// </summary>
        private void OnResourcePointClicked(ResourcePoint resourcePoint)
        {
            if (resourcePoint != null)
            {
                Show(resourcePoint);
            }
        }

        /// <summary>
        /// 显示资源点信息
        /// </summary>
        public void Show(ResourcePoint resourcePoint)
        {
            if (resourcePoint == null) return;

            currentResourcePoint = resourcePoint;

            // 更新 UI 内容
            UpdateUI(resourcePoint);

            // 显示面板
            if (canvas != null)
            {
                canvas.enabled = true;
            }

            if (gameObject.activeSelf == false)
            {
                gameObject.SetActive(true);
            }

            Debug.Log($"[ResourceInfoPanel] 显示资源点信息: {resourcePoint.type} {resourcePoint.level}");
        }

        /// <summary>
        /// 更新 UI 内容
        /// </summary>
        private void UpdateUI(ResourcePoint resourcePoint)
        {
            if (resourcePoint == null) return;

            // 标题
            if (titleText != null)
            {
                titleText.text = "资源点详情";
            }

            // 类型
            if (typeText != null)
            {
                typeText.text = $"类型: {GetResourceTypeName(resourcePoint.type)}";
            }

            // 等级
            if (levelText != null)
            {
                levelText.text = $"等级: {(int)resourcePoint.level + 1}";
            }

            // 当前数量
            if (amountText != null)
            {
                amountText.text = $"剩余: {resourcePoint.currentAmount:F0}";
            }

            // 最大数量
            if (maxAmountText != null)
            {
                maxAmountText.text = $"容量: {resourcePoint.maxAmount:F0}";
            }

            // 产出速度
            if (productionRateText != null)
            {
                productionRateText.text = $"产出: {resourcePoint.productionRate:F0}/小时";
            }
        }

        /// <summary>
        /// 获取资源类型名称
        /// </summary>
        private string GetResourceTypeName(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.Gold:
                    return "金矿";
                case ResourceType.Oil:
                    return "石油";
                case ResourceType.Food:
                    return "粮田";
                default:
                    return "未知";
            }
        }

        /// <summary>
        /// 隐藏面板
        /// </summary>
        public void Hide()
        {
            if (canvas != null)
            {
                canvas.enabled = false;
            }

            currentResourcePoint = null;

            Debug.Log("[ResourceInfoPanel] 隐藏资源信息面板");
        }

        /// <summary>
        /// 实时更新当前显示的资源点信息
        /// </summary>
        private void Update()
        {
            if (currentResourcePoint != null && canvas != null && canvas.enabled)
            {
                UpdateUI(currentResourcePoint);
            }
        }
    }
}
