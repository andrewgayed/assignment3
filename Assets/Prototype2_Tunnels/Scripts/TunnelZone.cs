using UnityEngine;

namespace Tunnels
{
    /// <summary>The trigger over a red or blue floor tile. A shot passing over it gets the tile's effect (once per color).</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class TunnelZone : MonoBehaviour
    {
        public enum Kind
        {
            Red,
            Blue,
            Purple,
            Yellow,
            White,
            Pink
        }
        public static readonly Color RedColor = new Color(1f, 0.25f, 0.2f);
        public static readonly Color BlueColor = new Color(0.25f, 0.55f, 1f);
        public static readonly Color PurpleColor = new Color(0.65f, 0.1f, 0.95f);
        public static readonly Color YellowColor = new Color(1f, 0.9f, 0.05f);
        public static readonly Color WhiteColor = new Color(0.95f, 0.95f, 0.95f);

        public static readonly Color PinkColor = new Color(1f, 0.25f, 0.65f);

        public Kind kind = Kind.Red;
        [Header("Red: speed")]
        public float speedMultiplier = 2f;
        [Tooltip("Extra seconds of life so a sped-up shot reaches further.")]
        public float extraLifetime = 0.6f;
        
        [Header("Blue: size")]
        public float sizeMultiplier = 2.5f;
        
        [Header("Yellow: split shot")]
        public float splitAngle = 20f;

        [Header("White: extra ricochets")]
        public int extraBounces = 3;
        public float ricochetLifetime = 1.5f;

        [Header("Pink: redirection")]
        public float redirectAngle = 90f;
        public static Color GetColor(Kind kind){
            switch (kind)
            {
                case Kind.Red:
                    return RedColor;
                case Kind.Blue:
                    return BlueColor;
                case Kind.Purple:
                    return PurpleColor;
                case Kind.Yellow:
                    return YellowColor;
                case Kind.White:
                    return WhiteColor;
                case Kind.Pink:
                    return PinkColor;
                default:
                    return Color.white;
            }
        }
    }
}
