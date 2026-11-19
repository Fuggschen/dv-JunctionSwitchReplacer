using UnityEngine;

namespace JunctionSwitchReplacer.Components
{
    // Original hitbox state on a VisualSwitch, indexed in GetComponents<BoxCollider>() order.
    public class OriginalHitboxReference : MonoBehaviour
    {
        public Vector3[] originalCenters;
        public Vector3[] originalSizes;

        // Set when a non-box hitbox was swapped for an added BoxCollider.
        public Collider[] replacedColliders;
        public BoxCollider addedBox;
    }
}
