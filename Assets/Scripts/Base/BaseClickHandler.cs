using UnityEngine;

namespace ResourceWarV2
{
    /// <summary>
    /// Base click handler - detects clicks on the base
    /// </summary>
    public class BaseClickHandler : MonoBehaviour
    {
        private void OnMouseDown()
        {
            if (Base.Instance != null)
            {
                Debug.Log("[BaseClickHandler] Base clicked!");

                // Trigger base clicked event
                if (GameEvents.Instance != null)
                {
                    GameEvents.Instance.OnBaseClicked?.Invoke();
                }
}
        }

        private void OnMouseEnter()
        {
            // TODO: Show cursor change
        }

        private void OnMouseExit()
        {
            // TODO: Reset cursor
        }
    }
}
