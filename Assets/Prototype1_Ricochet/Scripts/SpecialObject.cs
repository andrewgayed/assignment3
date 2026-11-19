using UnityEngine;

namespace Ricochet
{
    public class SpecialObject : MonoBehaviour
    {
        public enum ObjectType
        {
            Speed,
            Slow,
            ExtraBounce,
            DestroyBullet
        }

        public ObjectType objectType;
    }
}
