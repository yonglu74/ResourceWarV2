using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// 资源点点击检测
    /// </summary>
    public class ResourcePointClickHandler : MonoBehaviour
    {
        private ResourcePoint resourcePoint;
        private Collider2D pointCollider;

        private void Awake()
        {
            resourcePoint = GetComponent<ResourcePoint>();
            pointCollider = GetComponent<Collider2D>();

            if (resourcePoint == null)
            {
                Debug.LogError("[ResourcePointClickHandler] 找不到 ResourcePoint 组件！");
            }

            if (pointCollider == null)
            {
                Debug.LogError("[ResourcePointClickHandler] 找不到 Collider2D 组件！");
            }
        }

        private void OnMouseDown()
        {
            if (resourcePoint == null)
            {
                Debug.LogWarning("[ResourcePointClickHandler] ResourcePoint 为空，无法处理点击");
                return;
            }

            if (GameEvents.Instance == null)
            {
                Debug.LogError("[ResourcePointClickHandler] GameEvents.Instance 为空！请确保场景中有 GameEvents 对象");
                return;
            }

            // 发送事件：资源点被点击
            GameEvents.Instance.OnResourcePointClicked?.Invoke(resourcePoint);
            Debug.Log($"[ResourcePointClickHandler] 资源点被点击: {resourcePoint.type} {resourcePoint.level}");
        }
    }
}
