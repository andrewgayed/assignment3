using UnityEngine;

namespace Ricochet
{
    /// <summary>A small sphere that pops and shrinks where a shot bounces or hits: makes ricochets readable.</summary>
    public class BounceFlash : MonoBehaviour
    {
        float t;
        const float Duration = 0.18f;

        public static void Spawn(Vector3 at, Color color)
        {
            var go = ProtoShapes.Make(PrimitiveType.Sphere, "BounceFlash", at, Vector3.one * 0.6f, color,
                                      keepCollider: false);
            go.AddComponent<BounceFlash>();
        }

        void Update()
        {
            t += Time.deltaTime;
            float k = t / Duration;
            transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 0f, k);
            if (k >= 1f) Destroy(gameObject);
        }
    }
}
