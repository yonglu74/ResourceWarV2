using UnityEngine;
using TMPro;

namespace ResourceWarV2
{
    /// <summary>
    /// Mining squad - represents a single mining team
    /// </summary>
    public class MiningSquad : MonoBehaviour
    {
        [Header("Squad Info")]
        public int squadId;
        public string squadName;

        [Header("Squad Settings")]
        public float maxCapacity = 100f;  // Max load capacity
        public float currentLoad = 0f;     // Current load
        public float moveSpeed = 100f;     // Move speed (m/s)
        public float mineSpeed = 10f;      // Mine speed (units/s)

        [Header("Squad State")]
        public SquadState state = SquadState.Idle;
        public ResourcePoint targetResourcePoint;

        [Header("Visualization")]
        public Color squadColor = Color.blue;
        public float displaySize = 10f;

        private SpriteRenderer spriteRenderer;
        private TextMeshProUGUI label;

        private void Start()
        {
            // Initialize squad name if not set
            if (string.IsNullOrEmpty(squadName))
            {
                squadName = $"Squad {squadId}";
            }

            InitializeVisuals();

            Debug.Log($"[MiningSquad] {squadName} initialized");
        }

        private void InitializeVisuals()
        {
            // Create or get SpriteRenderer
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null)
                {
                    spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                }
            }

            // Create circle sprite
            spriteRenderer.sprite = CreateCircleSprite();
            spriteRenderer.color = squadColor;
            spriteRenderer.sortingOrder = 20; // Squad on top of base

            // Set size
            transform.localScale = Vector3.one * displaySize;

            // Add collider for click detection
            if (GetComponent<Collider2D>() == null)
            {
                gameObject.AddComponent<CircleCollider2D>();
            }

            // Add label (squad name)
            CreateLabel();
        }

        private void CreateLabel()
        {
            // Create child GameObject for label
            GameObject labelObj = new GameObject("SquadLabel");
            labelObj.transform.SetParent(transform);
            labelObj.transform.localPosition = Vector3.zero;

            label = labelObj.AddComponent<TextMeshProUGUI>();

            // TODO: Set TextMeshPro properties properly
            // For now, just log
            Debug.Log($"[MiningSquad] {squadName} label created");
        }

        private Sprite CreateCircleSprite()
        {
            int textureSize = 64;
            Texture2D texture = new Texture2D(textureSize, textureSize);
            Color[] colors = new Color[textureSize * textureSize];

            // Create circle
            Vector2 center = new Vector2(textureSize / 2f, textureSize / 2f);
            float radius = textureSize / 2f;

            for (int y = 0; y < textureSize; y++)
            {
                for (int x = 0; x < textureSize; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    if (dist <= radius)
                    {
                        colors[y * textureSize + x] = Color.white;
                    }
                    else
                    {
                        colors[y * textureSize + x] = new Color(0, 0, 0, 0); // Transparent
                    }
                }
            }

            texture.SetPixels(colors);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Assign squad to mine a resource point
        /// </summary>
        public void AssignToResourcePoint(ResourcePoint resourcePoint)
        {
            if (state != SquadState.Idle)
            {
                Debug.LogWarning($"[MiningSquad] {squadName} is not idle, cannot assign!");
                return;
            }

            if (resourcePoint == null)
            {
                Debug.LogError($"[MiningSquad] Resource point is null!");
                return;
            }

            targetResourcePoint = resourcePoint;
            state = SquadState.MovingTo;

            // Set resource point mining status
            targetResourcePoint.SetMiningStatus(true, this);

            Debug.Log($"[MiningSquad] {squadName} assigned to mine {resourcePoint.type}");
        }

        /// <summary>
        /// Recall squad to base immediately
        /// </summary>
        public void RecallToBase()
        {
            if (state == SquadState.Idle || state == SquadState.Unloading)
            {
                Debug.LogWarning($"[MiningSquad] {squadName} is already at base!");
                return;
            }

            // Clear resource point mining status
            if (targetResourcePoint != null)
            {
                targetResourcePoint.SetMiningStatus(false, null);
            }

            state = SquadState.Returning;
            targetResourcePoint = null;

            Debug.Log($"[MiningSquad] {squadName} recalled to base");
        }

        private void Update()
        {
            UpdateState();
        }

        private void UpdateState()
        {
            switch (state)
            {
                case SquadState.Idle:
                    // Stay at base
                    if (Base.Instance != null)
                    {
                        transform.position = Base.Instance.transform.position;
                    }
                    break;

                case SquadState.MovingTo:
                    // Move towards resource point
                    if (targetResourcePoint != null)
                    {
                        MoveTowards(targetResourcePoint.transform.position);

                        // Check if arrived
                        float dist = Vector3.Distance(transform.position, targetResourcePoint.transform.position);
                        if (dist < 5f)
                        {
                            state = SquadState.Mining;
                            Debug.Log($"[MiningSquad] {squadName} arrived at resource point, start mining");
                        }
                    }
                    break;

                case SquadState.Mining:
                    // Mine resource
                    MineResource();
                    break;

                case SquadState.Returning:
                    // Return to base
                    if (Base.Instance != null)
                    {
                        MoveTowards(Base.Instance.transform.position);

                        // Check if arrived
                        float dist = Vector3.Distance(transform.position, Base.Instance.transform.position);
                        if (dist < 5f)
                        {
                            state = SquadState.Unloading;
                            Debug.Log($"[MiningSquad] {squadName} returned to base, start unloading");
                        }
                    }
                    break;

                case SquadState.Unloading:
                    // Unload resource to base warehouse
                    UnloadResource();
                    break;
            }
        }

        private void MoveTowards(Vector3 targetPos)
        {
            Vector3 direction = (targetPos - transform.position).normalized;
            transform.position += direction * moveSpeed * Time.deltaTime;
        }

        private void MineResource()
        {
            if (targetResourcePoint == null)
            {
                Debug.LogWarning($"[MiningSquad] {squadName} target resource point is null!");
                state = SquadState.Returning;
                return;
            }

            // Check if resource point is depleted
            if (targetResourcePoint.currentAmount <= 0f)
            {
                Debug.Log($"[MiningSquad] {squadName} resource point depleted, returning to base");
                targetResourcePoint.SetMiningStatus(false, null);
                state = SquadState.Returning;
                return;
            }

            // Mine resource
            float mineAmount = mineSpeed * Time.deltaTime;

            // Check capacity
            if (currentLoad + mineAmount > maxCapacity)
            {
                mineAmount = maxCapacity - currentLoad;
            }

            // Collect from resource point
            float collected = targetResourcePoint.Collect(mineAmount);
            currentLoad += collected;

            // Check if full
            if (currentLoad >= maxCapacity)
            {
                Debug.Log($"[MiningSquad] {squadName} load full, returning to base");
                targetResourcePoint.SetMiningStatus(false, null);
                state = SquadState.Returning;
            }
        }

        private void UnloadResource()
        {
            if (Base.Instance != null)
            {
                BaseWarehouse warehouse = Base.Instance.GetComponent<BaseWarehouse>();
                if (warehouse != null)
                {
                    // Store the actual resource type from the target resource point
                    if (targetResourcePoint != null)
                    {
                        warehouse.AddResource(targetResourcePoint.type, currentLoad);
                    }
                    else
                    {
                        // Fallback to gold if target is null
                        warehouse.AddResource(ResourceType.Gold, currentLoad);
                    }
                }
            }

            currentLoad = 0f;

            // Check if resource point still has resources, go back to mine
            if (targetResourcePoint != null && targetResourcePoint.currentAmount > 0f)
            {
                state = SquadState.MovingTo;
                targetResourcePoint.SetMiningStatus(true, this);
                Debug.Log($"[MiningSquad] {squadName} unloaded, returning to mine");
            }
            else
            {
                // Resource point depleted or no target, go idle
                state = SquadState.Idle;
                targetResourcePoint = null;
                Debug.Log($"[MiningSquad] {squadName} unloaded, now idle");
            }
        }

        private void OnMouseDown()
        {
            Debug.Log($"[MiningSquad] {squadName} clicked, State: {state}");

            // Trigger squad clicked event
            if (GameEvents.Instance != null)
            {
                GameEvents.Instance.OnSquadClicked?.Invoke(this);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = squadColor;
            Gizmos.DrawWireSphere(transform.position, displaySize / 2f);

            // Draw line to target
            if (state == SquadState.MovingTo && targetResourcePoint != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, targetResourcePoint.transform.position);
            }
            else if (state == SquadState.Returning && Base.Instance != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, Base.Instance.transform.position);
            }
        }
    }
}
