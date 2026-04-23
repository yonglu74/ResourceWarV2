using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// Base - Player's main base/castle
    /// </summary>
    public class Base : MonoBehaviour
    {
        public static Base Instance { get; private set; }

        [Header("Base Settings")]
        public int level = 1;
        public Vector2 position = Vector2.zero;
        public float size = 100f; // Base size (100m x 100m)

        [Header("Visualization")]
        public Color baseColor = Color.red;

        private SpriteRenderer spriteRenderer;
        private Collider2D baseCollider;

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

            InitializeBase();
            UpdateVisuals();
        }

        private void InitializeBase()
        {
            // Set position to center of map
            transform.position = new Vector3(position.x, position.y, 0);

            Debug.Log($"[Base] Base initialized at ({position.x}, {position.y}), Lv{level}");
        }

        private void UpdateVisuals()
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

            // Create a square sprite for base
            spriteRenderer.sprite = CreateSquareSprite();
            spriteRenderer.color = baseColor;
            spriteRenderer.sortingOrder = 10; // Base on top of resource points

            // Set size
            transform.localScale = Vector3.one * size;

            // Create collider
            if (baseCollider == null)
            {
                baseCollider = GetComponent<Collider2D>();
                if (baseCollider == null)
                {
                    baseCollider = gameObject.AddComponent<BoxCollider2D>();
                }
            }
        }

        private Sprite CreateSquareSprite()
        {
            int textureSize = 64;
            Texture2D texture = new Texture2D(textureSize, textureSize);
            Color[] colors = new Color[textureSize * textureSize];

            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = Color.white;
            }

            texture.SetPixels(colors);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, textureSize, textureSize), new Vector2(0.5f, 0.5f));
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = baseColor;
            Gizmos.DrawWireCube(transform.position, Vector3.one * size);
        }
    }
}
