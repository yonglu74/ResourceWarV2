using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// 地图管理器
    /// </summary>
    public class MapManager : MonoBehaviour
    {
        public static MapManager Instance { get; private set; }

        [Header("地图配置")]
        public float mapSize = 10000f; // 10km x 10km
        public float cellSize = 1f; // 1 Unity 单位 = 1 米

        [Header("边界可视化")]
        public bool showBoundary = true;
        public Color boundaryColor = Color.red;
        public float boundaryHeight = 100f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            InitializeMap();
        }

        private void InitializeMap()
        {
            Debug.Log($"[MapManager] 初始化地图: {mapSize}m x {mapSize}m");
            Debug.Log($"[MapManager] 地图范围: X=[{-mapSize/2}, {mapSize/2}], Y=[{-mapSize/2}, {mapSize/2}]");

            if (showBoundary)
            {
                CreateBoundaryVisuals();
            }
        }

        private void CreateBoundaryVisuals()
        {
            // 创建边界线对象
            string boundaryName = "MapBoundary";
            Transform existingBoundary = transform.Find(boundaryName);

            if (existingBoundary != null)
            {
                DestroyImmediate(existingBoundary.gameObject);
            }

            GameObject boundary = new GameObject(boundaryName);
            boundary.transform.SetParent(transform);
            boundary.transform.position = Vector3.zero;

            // 创建4条边界线
            float halfSize = mapSize / 2f;

            CreateBoundaryLine(boundary.transform, new Vector3(0, halfSize, 0), new Vector3(mapSize, 0, 0), "Top");
            CreateBoundaryLine(boundary.transform, new Vector3(0, -halfSize, 0), new Vector3(mapSize, 0, 0), "Bottom");
            CreateBoundaryLine(boundary.transform, new Vector3(-halfSize, 0, 0), new Vector3(0, mapSize, 0), "Left");
            CreateBoundaryLine(boundary.transform, new Vector3(halfSize, 0, 0), new Vector3(0, mapSize, 0), "Right");
        }

        private void CreateBoundaryLine(Transform parent, Vector3 position, Vector3 scale, string name)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = name;
            line.transform.SetParent(parent);
            line.transform.position = position;
            line.transform.localScale = new Vector3(scale.x, boundaryHeight, scale.z);

            // 去掉碰撞体
            Destroy(line.GetComponent<Collider>());

            // 设置颜色
            Renderer renderer = line.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Unlit/Color"));
            mat.color = boundaryColor;
            renderer.material = mat;
        }

        /// <summary>
        /// 获取随机地图位置（在10km范围内）
        /// </summary>
        public Vector2 GetRandomMapPosition()
        {
            float halfSize = mapSize / 2f;
            float x = Random.Range(-halfSize, halfSize);
            float y = Random.Range(-halfSize, halfSize);
            return new Vector2(x, y);
        }

        /// <summary>
        /// 检查位置是否在地图范围内
        /// </summary>
        public bool IsPositionInMap(Vector2 position)
        {
            float halfSize = mapSize / 2f;
            return position.x >= -halfSize && position.x <= halfSize &&
                   position.y >= -halfSize && position.y <= halfSize;
        }

        private void OnDrawGizmos()
        {
            if (!showBoundary) return;

            Gizmos.color = boundaryColor;
            float halfSize = mapSize / 2f;

            // 绘制边界框
            Gizmos.DrawLine(new Vector3(-halfSize, -halfSize), new Vector3(halfSize, -halfSize));
            Gizmos.DrawLine(new Vector3(halfSize, -halfSize), new Vector3(halfSize, halfSize));
            Gizmos.DrawLine(new Vector3(halfSize, halfSize), new Vector3(-halfSize, halfSize));
            Gizmos.DrawLine(new Vector3(-halfSize, halfSize), new Vector3(-halfSize, -halfSize));
        }
    }
}
