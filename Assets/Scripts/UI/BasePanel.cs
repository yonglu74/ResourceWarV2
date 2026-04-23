using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ResourceWarV2
{
    /// <summary>
    /// Base panel - shows base info, warehouse, and squad list
    /// </summary>
    public class BasePanel : MonoBehaviour
    {
        [Header("UI References - Warehouse")]
        [SerializeField] private TextMeshProUGUI goldText;
        [SerializeField] private TextMeshProUGUI oilText;
        [SerializeField] private TextMeshProUGUI foodText;

        [Header("UI References - Base Info")]
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("UI References - Buttons")]
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Button createSquadButton;
        [SerializeField] private Button recallAllButton;

        [Header("UI References - Squad List")]
        [SerializeField] private Transform squadListContainer;
        [SerializeField] private GameObject squadItemPrefab;

        private bool isShowing = false;
        private float hideTimer = 0f;
        [SerializeField] private float autoHideDelay = 5f;

        private void Start()
        {
            InitializePanel();

            // Subscribe to events
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnBaseClicked += ShowPanel;
            }

            // Hide panel initially
            HidePanel();
        }

        private void OnDestroy()
        {
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnBaseClicked -= ShowPanel;
            }
        }

        private void InitializePanel()
        {
            Debug.Log("[BasePanel] Initializing base panel...");

            // Initialize buttons
            if (upgradeButton != null)
            {
                upgradeButton.onClick.AddListener(OnUpgradeClicked);
            }

            if (createSquadButton != null)
            {
                createSquadButton.onClick.AddListener(OnCreateSquadClicked);
            }

            if (recallAllButton != null)
            {
                recallAllButton.onClick.AddListener(OnRecallAllClicked);
            }

            Debug.Log("[BasePanel] Base panel initialized");
        }

        private void Update()
        {
            if (isShowing)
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
            if (Base.Instance == null) return;

            // Update warehouse info
            BaseWarehouse warehouse = Base.Instance.GetComponent<BaseWarehouse>();
            if (warehouse != null)
            {
                if (goldText != null) goldText.text = $"Gold: {warehouse.gold:F0}";
                if (oilText != null) oilText.text = $"Oil: {warehouse.oil:F0}";
                if (foodText != null) foodText.text = $"Food: {warehouse.food:F0}";

                // Update upgrade button state
                if (upgradeButton != null)
                {
                    upgradeButton.interactable = warehouse.CanUpgrade(Base.Instance.level);
                }
            }

            // Update base level
            if (levelText != null)
            {
                levelText.text = $"Level: Lv{Base.Instance.level}";
            }

            // Update buttons state
            UpdateButtonsState();

            // Update squad list
            UpdateSquadList();
        }

        private void UpdateButtonsState()
        {
            if (MiningSquadManager.Instance == null) return;

            System.Collections.Generic.List<MiningSquad> squads = MiningSquadManager.Instance.GetAllSquads();
            int maxSquads = MiningSquadManager.Instance.GetMaxSquads(Base.Instance.level);

            // Create Squad button state
            if (createSquadButton != null)
            {
                createSquadButton.interactable = (squads.Count < maxSquads);
            }

            // Recall All button state
            if (recallAllButton != null)
            {
                bool hasSquadsOut = false;
                foreach (MiningSquad squad in squads)
                {
                    if (squad.state != SquadState.Idle && squad.state != SquadState.Unloading)
                    {
                        hasSquadsOut = true;
                        break;
                    }
                }
                recallAllButton.interactable = hasSquadsOut;
            }
        }

        private void UpdateSquadList()
        {
            // Clear existing squad items
            foreach (Transform child in squadListContainer)
            {
                Destroy(child.gameObject);
            }

            // Get all squads
            if (MiningSquadManager.Instance == null) return;

            System.Collections.Generic.List<MiningSquad> squads = MiningSquadManager.Instance.GetAllSquads();

            foreach (MiningSquad squad in squads)
            {
                CreateSquadItem(squad);
            }
        }

        private void CreateSquadItem(MiningSquad squad)
        {
            if (squadItemPrefab == null) return;

            GameObject item = Instantiate(squadItemPrefab, squadListContainer);
            TextMeshProUGUI itemText = item.GetComponent<TextMeshProUGUI>();

            if (itemText != null)
            {
                string stateString = GetStateString(squad.state);
                itemText.text = $"{squad.squadName}: [{stateString}] Load: {squad.currentLoad:F0}/{squad.maxCapacity:F0}";

                // Set vertical position based on squad count
                int squadCount = squad.squadId - 1;
                itemText.rectTransform.anchoredPosition = new Vector2(0, -squadCount * 40f);
            }
        }

        private string GetStateString(SquadState state)
        {
            switch (state)
            {
                case SquadState.Idle:
                    return "Idle";
                case SquadState.MovingTo:
                    return "Moving";
                case SquadState.Mining:
                    return "Mining";
                case SquadState.Returning:
                    return "Returning";
                case SquadState.Unloading:
                    return "Unloading";
                default:
                    return "Unknown";
            }
        }

        private void ShowPanel()
        {
            gameObject.SetActive(true);
            isShowing = true;
            hideTimer = 0f;
            UpdatePanel();

            Debug.Log("[BasePanel] Show panel");
        }

        public void HidePanel()
        {
            gameObject.SetActive(false);
            isShowing = false;
            hideTimer = 0f;

            Debug.Log("[BasePanel] Hide panel");
        }

        private void OnUpgradeClicked()
        {
            if (Base.Instance == null) return;

            BaseWarehouse warehouse = Base.Instance.GetComponent<BaseWarehouse>();
            if (warehouse != null)
            {
                if (warehouse.CanUpgrade(Base.Instance.level))
                {
                    warehouse.ConsumeForUpgrade(Base.Instance.level);
                    Base.Instance.level++;

                    Debug.Log($"[BasePanel] Base upgraded to Lv{Base.Instance.level}");
                }
            }
        }

        private void OnCreateSquadClicked()
        {
            if (MiningSquadManager.Instance == null) return;

            MiningSquad squad = MiningSquadManager.Instance.CreateSquad();
            if (squad != null)
            {
                Debug.Log($"[BasePanel] Created {squad.squadName}");
            }
            else
            {
                Debug.LogWarning("[BasePanel] Failed to create squad - maybe max limit reached?");
            }
        }

        private void OnRecallAllClicked()
        {
            if (MiningSquadManager.Instance == null) return;

            MiningSquadManager.Instance.RecallAllSquads();

            Debug.Log("[BasePanel] Recalled all squads");
        }
    }
}
