using UnityEngine;
using TMPro;

namespace ResourceWarV2
{
    /// <summary>
    /// Resource point information display - shows clicked resource point details in UI
    /// </summary>
    public class ResourceInfoDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI infoText;

        [Header("Settings")]
        [SerializeField] private float autoHideDelay = 5f; // 5秒后自动消失

        private float hideTimer = 0f;
        private bool shouldAutoHide = false;

        private void Start()
        {
            ClearInfo();

            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnResourcePointClicked += OnResourcePointClicked;
                GameEvents.Instance.OnEmptySpaceClicked += OnEmptySpaceClicked;
            }
        }

        private void OnDestroy()
        {
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnResourcePointClicked -= OnResourcePointClicked;
                GameEvents.Instance.OnEmptySpaceClicked -= OnEmptySpaceClicked;
            }
        }

        private void Update()
        {
            if (shouldAutoHide)
            {
                hideTimer += Time.deltaTime;
                if (hideTimer >= autoHideDelay)
                {
                    ClearInfo();
                    shouldAutoHide = false;
                }
            }
        }

        private void OnResourcePointClicked(ResourcePoint resourcePoint)
        {
            if (resourcePoint == null) return;

            string info = $"RESOURCE POINT INFO\n\n";
            info += $"Type: {resourcePoint.type}\n";
            info += $"Level: Lv{(int)resourcePoint.level + 1}\n";
            info += $"Resource Amount: {resourcePoint.currentAmount:F0}/{resourcePoint.maxAmount:F0}\n";
            info += $"Output Rate: {resourcePoint.productionRate:F0}/h\n";
            info += $"Position: ({resourcePoint.transform.position.x:F1}, {resourcePoint.transform.position.y:F1})";

            if (infoText != null)
            {
                infoText.text = info;
            }

            // 启动自动消失计时器
            hideTimer = 0f;
            shouldAutoHide = true;

            // 自动派一个空闲小队去采集
            AssignIdleSquadToResourcePoint(resourcePoint);
        }

        private void OnEmptySpaceClicked()
        {
            ClearInfo();
            shouldAutoHide = false;
        }

        private void ClearInfo()
        {
            if (infoText != null)
            {
                infoText.text = "";
            }
        }

        /// <summary>
        /// 自动派一个空闲小队去采集资源点
        /// </summary>
        private void AssignIdleSquadToResourcePoint(ResourcePoint resourcePoint)
        {
            if (MiningSquadManager.Instance == null)
            {
                Debug.LogWarning("[ResourceInfoDisplay] MiningSquadManager not found!");
                return;
            }

            // 获取所有小队
            System.Collections.Generic.List<MiningSquad> squads = MiningSquadManager.Instance.GetAllSquads();

            // 找一个空闲小队
            MiningSquad idleSquad = null;
            foreach (MiningSquad squad in squads)
            {
                if (squad.state == SquadState.Idle)
                {
                    idleSquad = squad;
                    break;
                }
            }

            if (idleSquad != null)
            {
                idleSquad.AssignToResourcePoint(resourcePoint);
                Debug.Log($"[ResourceInfoDisplay] Assigned {idleSquad.squadName} to mine {resourcePoint.type}");
            }
            else
            {
                Debug.LogWarning("[ResourceInfoDisplay] No idle squad available!");
            }
        }
    }
}
