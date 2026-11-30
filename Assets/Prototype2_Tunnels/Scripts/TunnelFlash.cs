using UnityEngine;

namespace Tunnels
{
    /// <summary>A small sphere that pops and shrinks: feedback for bounces, hits and pickups.</summary>
    public class TunnelFlash : MonoBehaviour
    {
        float t, size;
        const float Duration = 0.2f;

        public static void Spawn(Vector3 at, Color color, float size = 0.6f)
        {
            var go = TunnelShapes.Make(PrimitiveType.Sphere, "Flash", at, Vector3.one * size, color, keepCollider: false);
            go.AddComponent<TunnelFlash>().size = size;
        }

        void Update()
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.one * Mathf.Lerp(size, 0f, t / Duration);
            if (t >= Duration) Destroy(gameObject);
        }
    }
}
