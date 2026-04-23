using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// 资源类型
    /// </summary>
    public enum ResourceType
    {
        Gold,   // 金矿
        Oil,    // 石油
        Food    // 粮田
    }

    /// <summary>
    /// 资源等级
    /// </summary>
    public enum ResourceLevel
    {
        Lv1 = 0,
        Lv2 = 1,
        Lv3 = 2,
        Lv4 = 3,
        Lv5 = 4
    }

    /// <summary>
    /// 资源点 - Resource Point
    /// </summary>
    public class ResourcePoint : MonoBehaviour
    {
        [Header("Resource Info")]
        public ResourceType type = ResourceType.Gold;
        public ResourceLevel level = ResourceLevel.Lv1;

        [Header("Resource Amount")]
        public float maxAmount = 1000f;
        public float currentAmount = 1000f;

        [Header("Production Rate")]
        public float productionRate = 100f;

        [Header("Visualization")]
        public float displaySize = 20f;

        [Header("Mining Status")]
        public bool isBeingMined = false;
        public MiningSquad currentMiningSquad = null;

        private SpriteRenderer spriteRenderer;
        private Collider2D pointCollider;

        private void Awake()
        {
            InitializeResourcePoint();
            CreateVisuals();
            CreateCollider();
        }

        private void InitializeResourcePoint()
        {
            // 根据等级设置资源量和产出速度
            int levelValue = (int)level + 1; // Lv1 -> 1, Lv5 -> 5
            maxAmount = 1000f * levelValue;
            currentAmount = maxAmount;
            productionRate = 100f * levelValue;

            Debug.Log($"[ResourcePoint] 资源点初始化: {type} {level}, 资源量: {currentAmount}, 产出: {productionRate}/秒");
        }

        private void CreateVisuals()
        {
            // 创建或获取 SpriteRenderer
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null)
                {
                    spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                }
            }

            // 创建圆形 Sprite
            spriteRenderer.sprite = CreateCircleSprite();
            spriteRenderer.color = GetResourceColor();
            spriteRenderer.sortingOrder = 5;

            // 设置尺寸
            transform.localScale = Vector3.one * displaySize;
        }

        private void CreateCollider()
        {
            // 创建圆形碰撞体
            if (pointCollider == null)
            {
                pointCollider = GetComponent<Collider2D>();
                if (pointCollider == null)
                {
                    pointCollider = gameObject.AddComponent<CircleCollider2D>();
                }
            }
        }

        private Sprite CreateCircleSprite()
        {
            int textureSize = 128;
            Texture2D texture = new Texture2D(textureSize, textureSize);
            Color[] colors = new Color[textureSize * textureSize];

            Vector2 center = new Vector2(textureSize / 2f, textureSize / 2f);
            float radius = textureSize / 2f - 2;

            for (int y = 0; y < textureSize; y++)
            {
                for (int x = 0; x < textureSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist <= radius)
                    {
                        colors[y * textureSize + x] = Color.white;
                    }
                    else
                    {
                        colors[y * textureSize + x] = new Color(0, 0, 0, 0);
                    }
                }
            }

            texture.SetPixels(colors);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f), 64);
        }

        private Color GetResourceColor()
        {
            switch (type)
            {
                case ResourceType.Gold:
                    return Color.yellow;
                case ResourceType.Oil:
                    return Color.black;
                case ResourceType.Food:
                    return Color.green;
                default:
                    return Color.gray;
            }
        }

        /// <summary>
        /// 设置采集状态
        /// </summary>
        public void SetMiningStatus(bool mining, MiningSquad squad)
        {
            isBeingMined = mining;
            currentMiningSquad = squad;

            // 采集中改变颜色亮度
            if (isBeingMined)
            {
                spriteRenderer.color = GetResourceColor() * 0.7f; // 变暗
            }
            else
            {
                spriteRenderer.color = GetResourceColor(); // 恢复
            }

            Debug.Log($"[ResourcePoint] {type} {level} 采集状态: {mining}, 小队: {squad?.squadName}");
        }

        /// <summary>
        /// 采集资源
        /// </summary>
        public float Collect(float amount)
        {
            if (currentAmount <= 0f)
            {
                return 0f;
            }

            float actualAmount = Mathf.Min(amount, currentAmount);
            currentAmount -= actualAmount;

            Debug.Log($"[ResourcePoint] 采集: {actualAmount} {type}, 剩余: {currentAmount}");

            // 检查是否枯竭
            if (currentAmount <= 0f)
            {
                currentAmount = 0f;
                Debug.Log($"[ResourcePoint] {type} {level} 资源已枯竭！");
                // TODO: 视觉上标记为枯竭（如变灰、消失等）
            }

            return actualAmount;
        }

        /// <summary>
        /// 恢复资源（可选功能，如资源再生）
        /// </summary>
        public void Regenerate(float amount)
        {
            currentAmount = Mathf.Min(currentAmount + amount, maxAmount);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = GetResourceColor();
            Gizmos.DrawWireSphere(transform.position, displaySize / 2f);
        }

        private void OnDestroy()
        {
            // 从管理器移除（如果资源点管理器有这个功能）
        }
    }
}
