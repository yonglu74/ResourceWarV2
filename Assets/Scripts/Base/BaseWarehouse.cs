using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// Base warehouse - stores resources collected by mining squads
    /// </summary>
    [System.Serializable]
    public class WarehouseData
    {
        public float gold = 0f;
        public float oil = 0f;
        public float food = 0f;
    }

    /// <summary>
    /// Base warehouse manager
    /// </summary>
    public class BaseWarehouse : MonoBehaviour
    {
        [Header("Warehouse Resources")]
        public float gold = 0f;
        public float oil = 0f;
        public float food = 0f;

        [Header("Upgrade Requirements")]
        // Lv1 -> Lv2
        public float upgradeToLv2_Gold = 1000f;
        public float upgradeToLv2_Oil = 1000f;
        public float upgradeToLv2_Food = 1000f;

        // Lv2 -> Lv3
        public float upgradeToLv3_Gold = 5000f;
        public float upgradeToLv3_Oil = 5000f;
        public float upgradeToLv3_Food = 5000f;

        /// <summary>
        /// Add resource to warehouse
        /// </summary>
        public void AddResource(ResourceType type, float amount)
        {
            switch (type)
            {
                case ResourceType.Gold:
                    gold += amount;
                    break;
                case ResourceType.Oil:
                    oil += amount;
                    break;
                case ResourceType.Food:
                    food += amount;
                    break;
            }

            Debug.Log($"[BaseWarehouse] Added {amount} {type}, Total: Gold={gold}, Oil={oil}, Food={food}");
        }

        /// <summary>
        /// Check if base can upgrade to next level
        /// </summary>
        public bool CanUpgrade(int currentLevel)
        {
            if (currentLevel >= 3) return false; // Max level is 3

            if (currentLevel == 1)
            {
                return gold >= upgradeToLv2_Gold &&
                       oil >= upgradeToLv2_Oil &&
                       food >= upgradeToLv2_Food;
            }
            else if (currentLevel == 2)
            {
                return gold >= upgradeToLv3_Gold &&
                       oil >= upgradeToLv3_Oil &&
                       food >= upgradeToLv3_Food;
            }

            return false;
        }

        /// <summary>
        /// Consume resources for upgrade
        /// </summary>
        public void ConsumeForUpgrade(int currentLevel)
        {
            if (currentLevel == 1)
            {
                gold -= upgradeToLv2_Gold;
                oil -= upgradeToLv2_Oil;
                food -= upgradeToLv2_Food;
            }
            else if (currentLevel == 2)
            {
                gold -= upgradeToLv3_Gold;
                oil -= upgradeToLv3_Oil;
                food -= upgradeToLv3_Food;
            }

            Debug.Log($"[BaseWarehouse] Upgraded to Lv{currentLevel + 1}, Remaining: Gold={gold}, Oil={oil}, Food={food}");
        }

        /// <summary>
        /// Get warehouse data
        /// </summary>
        public WarehouseData GetData()
        {
            return new WarehouseData
            {
                gold = gold,
                oil = oil,
                food = food
            };
        }
    }
}
