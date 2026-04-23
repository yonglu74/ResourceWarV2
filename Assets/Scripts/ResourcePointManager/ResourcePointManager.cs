using UnityEngine;
using System.Collections.Generic;

namespace ResourceWarV2
{
    /// <summary>
    /// 资源点管理器
    /// </summary>
    public class ResourcePointManager : MonoBehaviour
    {
        public static ResourcePointManager Instance { get; private set; }

        [Header("生成配置")]
        public int resourcePointCount = 100;
        public bool autoGenerateOnStart = true;

        [Header("资源分布权重")]
        public int goldWeight = 1;
        public int oilWeight = 1;
        public int foodWeight = 1;

        private List<ResourcePoint> resourcePoints = new List<ResourcePoint>();

        private void Awake()
        {
            Debug.Log("[ResourcePointManager] Awake() 被调用");

            if (Instance == null)
            {
                Instance = this;
                Debug.Log("[ResourcePointManager] 设置为单例实例");
            }
            else if (Instance != this)
            {
                Debug.LogWarning("[ResourcePointManager] 发现重复实例，销毁当前对象");
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            Debug.Log("[ResourcePointManager] Start() 被调用");
            Debug.Log($"[ResourcePointManager] autoGenerateOnStart = {autoGenerateOnStart}");

            if (autoGenerateOnStart)
            {
                Debug.Log("[ResourcePointManager] 准备生成资源点...");
                GenerateResourcePoints();
            }
            else
            {
                Debug.LogWarning("[ResourcePointManager] autoGenerateOnStart = false，跳过生成");
            }
        }

        /// <summary>
        /// 生成资源点
        /// </summary>
        public void GenerateResourcePoints()
        {
            Debug.Log($"[ResourcePointManager] ========== 开始生成资源点 ==========");
            Debug.Log($"[ResourcePointManager] 目标数量: {resourcePointCount}");

            // 清除已存在的资源点
            ClearResourcePoints();

            // 确保有 MapManager
            if (MapManager.Instance == null)
            {
                Debug.LogError("[ResourcePointManager] ❌ 找不到 MapManager！请确保场景中有 MapManager 对象");
                return;
            }
            else
            {
                Debug.Log("[ResourcePointManager] ✓ MapManager 已找到");
            }

            // 生成资源点
            for (int i = 0; i < resourcePointCount; i++)
            {
                CreateResourcePoint(i);
            }

            Debug.Log($"[ResourcePointManager] ========== 资源点生成完成 ==========");
            Debug.Log($"[ResourcePointManager] 实际生成数量: {resourcePoints.Count}");
            LogResourceDistribution();
        }

        /// <summary>
        /// 创建单个资源点
        /// </summary>
        private void CreateResourcePoint(int index)
        {
            // 获取随机位置
            Vector2 position = MapManager.Instance.GetRandomMapPosition();
            Debug.Log($"[ResourcePointManager] 生成资源点 #{index}，位置: {position}");

            // 创建 GameObject
            GameObject resourcePointObj = new GameObject($"ResourcePoint_{index}");
            resourcePointObj.transform.position = new Vector3(position.x, position.y, 0);

            // 添加 ResourcePoint 脚本
            ResourcePoint resourcePoint = resourcePointObj.AddComponent<ResourcePoint>();

            // 随机类型和等级
            resourcePoint.type = GetRandomResourceType();
            resourcePoint.level = GetRandomResourceLevel();

            // 自动添加点击检测组件
            resourcePointObj.AddComponent<ResourcePointClickHandler>();

            Debug.Log($"[ResourcePointManager] ✓ 资源点 #{index} 创建成功: {resourcePoint.type} {resourcePoint.level}");

            // 添加到列表
            resourcePoints.Add(resourcePoint);
        }

        /// <summary>
        /// 获取随机资源类型
        /// </summary>
        private ResourceType GetRandomResourceType()
        {
            int totalWeight = goldWeight + oilWeight + foodWeight;
            int randomValue = Random.Range(0, totalWeight);

            if (randomValue < goldWeight)
            {
                return ResourceType.Gold;
            }
            else if (randomValue < goldWeight + oilWeight)
            {
                return ResourceType.Oil;
            }
            else
            {
                return ResourceType.Food;
            }
        }

        /// <summary>
        /// 获取随机资源等级
        /// </summary>
        private ResourceLevel GetRandomResourceLevel()
        {
            return (ResourceLevel)Random.Range(0, 5);
        }

        /// <summary>
        /// 清除所有资源点
        /// </summary>
        public void ClearResourcePoints()
        {
            if (resourcePoints.Count > 0)
            {
                Debug.Log($"[ResourcePointManager] 清除 {resourcePoints.Count} 个旧资源点");
            }

            foreach (ResourcePoint point in resourcePoints)
            {
                if (point != null)
                {
                    DestroyImmediate(point.gameObject);
                }
            }
            resourcePoints.Clear();
        }

        /// <summary>
        /// 记录资源分布
        /// </summary>
        private void LogResourceDistribution()
        {
            int goldCount = 0;
            int oilCount = 0;
            int foodCount = 0;

            foreach (ResourcePoint point in resourcePoints)
            {
                switch (point.type)
                {
                    case ResourceType.Gold:
                        goldCount++;
                        break;
                    case ResourceType.Oil:
                        oilCount++;
                        break;
                    case ResourceType.Food:
                        foodCount++;
                        break;
                }
            }

            Debug.Log($"[ResourcePointManager] 资源分布统计:");
            Debug.Log($"  - 金矿: {goldCount}");
            Debug.Log($"  - 石油: {oilCount}");
            Debug.Log($"  - 粮田: {foodCount}");
        }

        /// <summary>
        /// 获取所有资源点
        /// </summary>
        public List<ResourcePoint> GetAllResourcePoints()
        {
            return new List<ResourcePoint>(resourcePoints);
        }

        /// <summary>
        /// 根据类型获取资源点
        /// </summary>
        public List<ResourcePoint> GetResourcePointsByType(ResourceType type)
        {
            List<ResourcePoint> result = new List<ResourcePoint>();
            foreach (ResourcePoint point in resourcePoints)
            {
                if (point.type == type)
                {
                    result.Add(point);
                }
            }
            return result;
        }
    }
}
