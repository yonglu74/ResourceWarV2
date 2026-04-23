using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ResourceWarV2
{
    /// <summary>
    /// Squad panel - shows squad info and controls
    /// </summary>
    public class SquadPanel : MonoBehaviour
    {
        [Header("UI References - Squad Info")]
        [SerializeField] private TextMeshProUGUI squadNameText;
        [SerializeField] private TextMeshProUGUI stateText;
        [SerializeField] private TextMeshProUGUI loadText;
        [SerializeField] private TextMeshProUGUI targetText;

        [Header("UI References - Buttons")]
        [SerializeField] private Button assignButton;
        [SerializeField] private Button recallButton;

        [Header("Settings")]
        [SerializeField] private float autoHideDelay = 5f;

        private MiningSquad currentSquad;
        private bool isShowing = false;
        private float hideTimer = 0f;

        private void Start()
        {
            InitializePanel();

            // Subscribe to events
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnSquadClicked += ShowPanel;
            }

            // Hide panel initially
            HidePanel();
        }

        private void OnDestroy()
        {
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnSquadClicked -= ShowPanel;
            }
        }

        private void InitializePanel()
        {
            Debug.Log("[SquadPanel] Initializing squad panel...");

            // Initialize buttons
            if (assignButton != null)
            {
                assignButton.onClick.AddListener(OnAssignClicked);
            }

            if (recallButton != null)
            {
                recallButton.onClick.AddListener(OnRecallClicked);
            }

            Debug.Log("[SquadPanel] Squad panel initialized");
        }

        private void Update()
        {
            if (isShowing && currentSquad != null)
            {
                UpdatePanel();

                // Auto hide after delay
                hideTimer += Time.deltaTime;
                if (hideTimer >= autoHideDelay)
                {
                    HidePanel();
                }
            }
        }

        private void UpdatePanel()
        {
            if (currentSquad == null) return;

            // Update squad info
            if (squadNameText != null)
            {
                squadNameText.text = $"Squad: {currentSquad.squadName}";
            }

            if (stateText != null)
            {
                stateText.text = $"State: {GetStateString(currentSquad.state)}";
            }

            if (loadText != null)
            {
                loadText.text = $"Load: {currentSquad.currentLoad:F0}/{currentSquad.maxCapacity:F0}";
            }

            if (targetText != null)
            {
                if (currentSquad.targetResourcePoint != null)
                {
                    targetText.text = $"Target: {currentSquad.targetResourcePoint.type} Lv{(int)currentSquad.targetResourcePoint.level + 1}";
                }
                else
                {
                    targetText.text = "Target: None";
                }
            }

            // Update button states
            if (assignButton != null)
            {
                assignButton.interactable = (currentSquad.state == SquadState.Idle);
            }

            if (recallButton != null)
            {
                recallButton.interactable = (currentSquad.state != SquadState.Idle && currentSquad.state != SquadState.Unloading);
            }
        }

        private string GetStateString(SquadState state)
        {
            switch (state)
            {
                case SquadState.Idle:
                    return "Idle";
                case SquadState.MovingTo:
                    return "Moving to Resource";
                case SquadState.Mining:
                    return "Mining";
                case SquadState.Returning:
                    return "Returning to Base";
                case SquadState.Unloading:
                    return "Unloading";
                default:
                    return "Unknown";
            }
        }

        private void ShowPanel(MiningSquad squad)
        {
            currentSquad = squad;
            gameObject.SetActive(true);
            isShowing = true;
            hideTimer = 0f;
            UpdatePanel();

            Debug.Log($"[SquadPanel] Show panel for {squad.squadName}");
        }

        public void HidePanel()
        {
            gameObject.SetActive(false);
            isShowing = false;
            currentSquad = null;
            hideTimer = 0f;

            Debug.Log("[SquadPanel] Hide panel");
        }

        private void OnAssignClicked()
        {
            // TODO: Show resource point selection dialog
            Debug.Log($"[SquadPanel] Assign button clicked for {currentSquad.squadName}");
        }

        private void OnRecallClicked()
        {
            if (currentSquad != null)
            {
                currentSquad.RecallToBase();
                Debug.Log($"[SquadPanel] Recalled {currentSquad.squadName}");
            }
        }
    }
}
