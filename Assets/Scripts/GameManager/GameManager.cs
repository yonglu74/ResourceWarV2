using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// 游戏主控制器
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("地图配置")]
        public float mapSize = 10000f; // 10km x 10km

        [Header("资源点配置")]
        public int resourcePointCount = 100;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            Debug.Log($"[GameManager] 游戏启动！地图大小: {mapSize}m x {mapSize}m");
        }
    }
}

