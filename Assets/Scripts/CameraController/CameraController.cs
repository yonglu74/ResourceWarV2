using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// 相机控制器 - 支持拖拽平移和滚轮缩放
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("边界限制")]
        public bool enableBoundary = true;
        public Vector2 minBounds = new Vector2(-5000, -5000);
        public Vector2 maxBounds = new Vector2(5000, 5000);

        [Header("缩放配置")]
        public float minZoom = 10f;      // 最小缩放（看细节）
        public float maxZoom = 5000f;    // 最大缩放（看全局）
        public float zoomSpeed = 50f;    // 滚轮缩放速度
        public bool useExponentialZoom = true; // 是否使用指数缩放（更平滑）

        [Header("平移配置")]
        public float dragSpeed = 1f;     // 拖拽速度
        public bool enableDrag = true;   // 是否启用拖拽
        public float clickDistanceThreshold = 5f; // 鼠标移动多少算点击（不算拖拽）

        [Header("调试")]
        public bool enableDebugLog = false;

        private Camera cam;
        private Vector3 dragOrigin;
        private bool isDragging = false;
        private bool hasMovedSignificantly = false; // 鼠标是否显著移动

        private void Awake()
        {
            cam = GetComponent<Camera>();

            if (cam == null)
            {
                Debug.LogError("[CameraController] 找不到 Camera 组件！");
                return;
            }

            Debug.Log("[CameraController] 初始化完成");
            Debug.Log($"[CameraController] 地图边界: X[{minBounds.x}, {maxBounds.x}], Y[{minBounds.y}, {maxBounds.y}]");
        }

        private void Update()
        {
            if (cam == null) return;

            HandleZoom();
            HandleDrag();
        }

        /// <summary>
        /// 处理滚轮缩放
        /// </summary>
        private void HandleZoom()
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");

            if (Mathf.Abs(scroll) > 0.01f)
            {
                float newSize;

                if (useExponentialZoom)
                {
                    // 指数缩放（更平滑）
                    float zoomFactor = 0.1f; // 每次滚动变化 10%
                    newSize = cam.orthographicSize * (1f - scroll * zoomFactor);
                }
                else
                {
                    // 线性缩放
                    newSize = cam.orthographicSize - scroll * zoomSpeed;
                }

                // 限制缩放范围
                newSize = Mathf.Clamp(newSize, minZoom, maxZoom);
                cam.orthographicSize = newSize;

                if (enableDebugLog)
                {
                    Debug.Log($"[CameraController] 缩放: {cam.orthographicSize:F2}");
                }

                // 缩放后确保不超出边界
                ClampToBounds();
            }
        }

        /// <summary>
        /// 处理鼠标拖拽
        /// </summary>
        private void HandleDrag()
        {
            if (!enableDrag) return;

            // 鼠标按下
            if (Input.GetMouseButtonDown(0))
            {
                isDragging = true;
                hasMovedSignificantly = false;
                dragOrigin = Input.mousePosition;

                if (enableDebugLog)
                {
                    Debug.Log("[CameraController] 开始拖拽");
                }
            }

            // 鼠标拖拽中
            if (isDragging && Input.GetMouseButton(0))
            {
                Vector3 currentMousePos = Input.mousePosition;
                Vector3 delta = currentMousePos - dragOrigin;

                // 检查鼠标移动是否显著
                if (Vector3.Distance(currentMousePos, dragOrigin) > clickDistanceThreshold)
                {
                    hasMovedSignificantly = true;

                    // 计算相机移动距离（考虑缩放）
                    float moveX = delta.x * dragSpeed * cam.orthographicSize / Screen.height;
                    float moveY = delta.y * dragSpeed * cam.orthographicSize / Screen.height;

                    transform.position += new Vector3(-moveX, -moveY, 0);

                    dragOrigin = currentMousePos;
                }
            }

            // 鼠标释放
            if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;

                // 如果鼠标没有显著移动，视为点击空白处
                if (!hasMovedSignificantly)
                {
                    OnEmptySpaceClicked();
                }

                if (enableDebugLog)
                {
                    Debug.Log("[CameraController] 结束拖拽");
                }
            }

            // 拖拽后确保不超出边界
            ClampToBounds();
        }

        /// <summary>
        /// 点击空白处时的处理
        /// </summary>
        private void OnEmptySpaceClicked()
        {
            // 触发点击空白处事件
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnEmptySpaceClicked?.Invoke();
            }

            if (enableDebugLog)
            {
                Debug.Log("[CameraController] 点击空白处");
            }
        }

        /// <summary>
        /// 限制相机在地图边界内
        /// </summary>
        private void ClampToBounds()
        {
            if (!enableBoundary) return;

            // 根据当前缩放计算可见范围
            float visibleHeight = cam.orthographicSize * 2f;
            float visibleWidth = visibleHeight * cam.aspect;

            // 计算相机位置的边界
            float minX = minBounds.x + visibleWidth / 2f;
            float maxX = maxBounds.x - visibleWidth / 2f;
            float minY = minBounds.y + visibleHeight / 2f;
            float maxY = maxBounds.y - visibleHeight / 2f;

            // 限制相机位置
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            pos.y = Mathf.Clamp(pos.y, minY, maxY);
            transform.position = pos;
        }

        /// <summary>
        /// 设置地图边界
        /// </summary>
        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;

            Debug.Log($"[CameraController] 更新边界: X[{min.x}, {max.x}], Y[{min.y}, {max.y}]");
            ClampToBounds();
        }

        private void OnDrawGizmosSelected()
        {
            if (!enableBoundary) return;

            Gizmos.color = Color.cyan;

            // 绘制边界框
            Vector3[] corners = new Vector3[4];
            corners[0] = new Vector3(minBounds.x, minBounds.y, 0);
            corners[1] = new Vector3(maxBounds.x, minBounds.y, 0);
            corners[2] = new Vector3(maxBounds.x, maxBounds.y, 0);
            corners[3] = new Vector3(minBounds.x, maxBounds.y, 0);

            for (int i = 0; i < 4; i++)
            {
                Gizmos.DrawLine(corners[i], corners[(i + 1) % 4]);
            }
        }
    }
}
