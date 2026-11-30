using UnityEngine;

namespace Tunnels
{
    /// <summary>The trigger over a red or blue floor tile. A shot passing over it gets the tile's effect (once per color).</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class TunnelZone : MonoBehaviour
    {
        public enum Kind { Red, Blue }
        public static readonly Color RedColor = new Color(1f, 0.25f, 0.2f);
        public static readonly Color BlueColor = new Color(0.25f, 0.55f, 1f);

        public Kind kind = Kind.Red;
        [Header("Red: speed")]
        public float speedMultiplier = 2f;
        [Tooltip("Extra seconds of life so a sped-up shot reaches further.")]
        public float extraLifetime = 0.6f;
        [Header("Blue: size")]
        public float sizeMultiplier = 2.5f;
    }
}
