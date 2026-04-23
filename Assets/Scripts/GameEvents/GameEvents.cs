using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// 游戏事件管理器
    /// </summary>
    public class GameEvents : MonoBehaviour
    {
        public static GameEvents Instance { get; private set; }

        // 资源点被点击事件
        public System.Action<ResourcePoint> OnResourcePointClicked;

        // 点击空白处事件（清空信息显示）
        public System.Action OnEmptySpaceClicked;

        // 基地被点击事件
        public System.Action OnBaseClicked;

        // 小队被点击事件
        public System.Action<MiningSquad> OnSquadClicked;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            Debug.Log("[GameEvents] 游戏事件管理器已启动");
        }
    }
}
