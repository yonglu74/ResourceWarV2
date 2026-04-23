using System.Collections.Generic;
using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// Mining squad manager - manages all mining squads
    /// </summary>
    public class MiningSquadManager : MonoBehaviour
    {
        public static MiningSquadManager Instance { get; private set; }

        [Header("Squad Settings")]
        public int maxSquadsPerLevel1 = 3; // Lv1 base: 3 squads
        public int maxSquadsPerLevel2 = 5; // Lv2 base: 5 squads
        public int maxSquadsPerLevel3 = 8; // Lv3 base: 8 squads

        [Header("Squad Visualization")]
        public Color squadColor = Color.blue;
        public float squadSize = 10f;

        [Header("Squad Prefab")]
        public GameObject squadPrefab;

        private List<MiningSquad> squads = new List<MiningSquad>();
        private int nextSquadId = 1;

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

            Debug.Log("[MiningSquadManager] Squad manager initialized");
        }

        private void Start()
        {
            // Try to find or create squad prefab
            if (squadPrefab == null)
            {
                squadPrefab = CreateSquadPrefab();
                Debug.Log("[MiningSquadManager] Squad prefab created");
            }
        }

        private GameObject CreateSquadPrefab()
        {
            GameObject prefab = new GameObject("MiningSquadPrefab");
            prefab.AddComponent<MiningSquad>();

            return prefab;
        }

        /// <summary>
        /// Create a new mining squad
        /// </summary>
        public MiningSquad CreateSquad()
        {
            if (Base.Instance == null)
            {
                Debug.LogError("[MiningSquadManager] Base not found!");
                return null;
            }

            // Check max squads limit
            int baseLevel = Base.Instance.level;
            int maxSquads = GetMaxSquads(baseLevel);

            if (squads.Count >= maxSquads)
            {
                Debug.LogWarning($"[MiningSquadManager] Max squads ({maxSquads}) reached!");
                return null;
            }

            // Create squad
            GameObject squadObj = Instantiate(squadPrefab, Base.Instance.transform.position, Quaternion.identity);
            MiningSquad squad = squadObj.GetComponent<MiningSquad>();

            if (squad == null)
            {
                Debug.LogError("[MiningSquadManager] Failed to get MiningSquad component!");
                Destroy(squadObj);
                return null;
            }

            // Configure squad
            squad.squadId = nextSquadId++;
            squad.squadName = $"Squad {squad.squadId}";
            squad.squadColor = squadColor;
            squad.displaySize = squadSize;

            squads.Add(squad);

            Debug.Log($"[MiningSquadManager] Created {squad.squadName}, Total squads: {squads.Count}");

            return squad;
        }

        /// <summary>
        /// Get max squads for given base level
        /// </summary>
        public int GetMaxSquads(int baseLevel)
        {
            switch (baseLevel)
            {
                case 1:
                    return maxSquadsPerLevel1;
                case 2:
                    return maxSquadsPerLevel2;
                case 3:
                    return maxSquadsPerLevel3;
                default:
                    return 3;
            }
        }

        /// <summary>
        /// Get squad by ID
        /// </summary>
        public MiningSquad GetSquad(int squadId)
        {
            foreach (MiningSquad squad in squads)
            {
                if (squad.squadId == squadId)
                {
                    return squad;
                }
            }
            return null;
        }

        /// <summary>
        /// Get all squads
        /// </summary>
        public List<MiningSquad> GetAllSquads()
        {
            return new List<MiningSquad>(squads);
        }

        /// <summary>
        /// Recall all squads to base
        /// </summary>
        public void RecallAllSquads()
        {
            foreach (MiningSquad squad in squads)
            {
                squad.RecallToBase();
            }

            Debug.Log($"[MiningSquadManager] Recalled {squads.Count} squads");
        }

        /// <summary>
        /// Get squad count
        /// </summary>
        public int GetSquadCount()
        {
            return squads.Count;
        }
    }
}
