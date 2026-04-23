using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// Game test script - automatically creates squads on game start
    /// </summary>
    public class GameTest : MonoBehaviour
    {
        private void Start()
        {
            Debug.Log("[GameTest] Starting game test...");

            // Wait for managers to initialize
            StartCoroutine(DelayedCreateSquads());
        }

        private System.Collections.IEnumerator DelayedCreateSquads()
        {
            yield return new WaitForSeconds(1f);

            if (MiningSquadManager.Instance == null)
            {
                Debug.LogError("[GameTest] MiningSquadManager not found!");
                yield break;
            }

            Debug.Log("[GameTest] Creating 3 mining squads...");

            // Create 3 squads
            for (int i = 0; i < 3; i++)
            {
                MiningSquad squad = MiningSquadManager.Instance.CreateSquad();
                if (squad != null)
                {
                    Debug.Log($"[GameTest] Created {squad.squadName}");
                }
            }

            Debug.Log($"[GameTest] Total squads: {MiningSquadManager.Instance.GetSquadCount()}");
        }
    }
}
