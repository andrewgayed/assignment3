using UnityEngine;

namespace Ricochet
{
    /// <summary>
    /// A thrown boomerang: flies forward while its heading keeps turning right, so it sweeps a wide arc
    /// and loops back to the thrower. Knocks out every target it passes through (doesn't stop),
    /// ricochets off buildings/walls, and is caught when it comes back to the gorilla.
    /// </summary>
    public class Boomerang : MonoBehaviour
    {
        [Header("Tuning")]
        public float speed = 13f;
        [Tooltip("How fast the flight path turns right. Higher = tighter curve; ~150 = a wide loop that comes back.")]
        public float curveDegreesPerSecond = 150f;
        public float radius = 0.35f;
        public float lifetime = 4f;
        [Tooltip("Seconds after the throw before it can be caught.")]
        public float catchDelay = 0.6f;
        public float catchDistance = 1.3f;
        public float spinDegreesPerSecond = 900f;

        public bool Alive => this != null;

        Vector3 direction;
        Transform thrower;
        Collider throwerCollider;
        Transform visual;
        float age;
        const float Skin = 0.01f;
        static readonly RaycastHit[] Hits = new RaycastHit[16];
        readonly System.Collections.Generic.HashSet<Target> alreadyHit = new System.Collections.Generic.HashSet<Target>();
        static readonly Color Yellow = new Color(1f, 0.85f, 0.1f);

        public void Throw(Vector3 dir, Transform from, Collider fromCollider)
        {
            dir.y = 0f;
            direction = dir.normalized;
            thrower = from;
            throwerCollider = fromCollider;
        }

        void Start()
        {
            // A "V" made of two flat bars, spinning around the vertical axis.
            visual = new GameObject("BoomerangVisual").transform;
            visual.SetParent(transform, false);
            foreach (float a in new[] { 40f, -40f })
            {
                var arm = ProtoShapes.Make(PrimitiveType.Cube, "Arm", Vector3.zero, Vector3.one, Yellow, keepCollider: false);
                arm.transform.SetParent(visual, false);
                arm.transform.localRotation = Quaternion.Euler(0f, a, 0f);
                arm.transform.localPosition = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, 0.3f);
                arm.transform.localScale = new Vector3(0.18f, 0.08f, 0.65f);
            }
            var trail = gameObject.AddComponent<TrailRenderer>();
            trail.material = ProtoShapes.LineMaterial;
            trail.time = 0.35f;
            trail.startWidth = 0.25f;
            trail.endWidth = 0f;
            trail.startColor = new Color(1f, 0.9f, 0.2f, 0.8f);
            trail.endColor = new Color(1f, 0.6f, 0.1f, 0f);
        }

        void Update()
        {
            if (visual != null) visual.Rotate(0f, spinDegreesPerSecond * Time.deltaTime, 0f, Space.Self);
        }

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            age += dt;
            if (age > lifetime || thrower == null) { Destroy(gameObject); return; }

            // Curve: turn the heading to the right (clockwise seen from above) every step.
            direction = Quaternion.Euler(0f, curveDegreesPerSecond * dt, 0f) * direction;

            Vector3 pos = transform.position;
            float remaining = speed * dt;
            for (int step = 0; step < 6 && remaining > 0f; step++)
            {
                if (!FirstWall(pos, remaining, out RaycastHit hit))
                {
                    pos += direction * remaining;
                    break;
                }
                pos += direction * hit.distance;
                remaining -= hit.distance;
                Vector3 n = hit.normal;
                n.y = 0f;
                if (n.sqrMagnitude < 1e-6f) n = -direction;
                n.Normalize();
                direction = Vector3.Reflect(direction, n);
                direction.y = 0f;
                direction.Normalize();
                pos += n * Skin;
                BounceFlash.Spawn(hit.point, Yellow);
            }
            transform.position = pos;

            // Pass through targets: knock out everything it overlaps.
            foreach (var c in Physics.OverlapSphere(pos, radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                var t = c.GetComponentInParent<Target>();
                if (t != null && alreadyHit.Add(t))
                {
                    t.Hit(1); // counts as a curved / bank hit
                    BounceFlash.Spawn(c.transform.position, new Color(1f, 0.3f, 0.6f));
                }
            }

            // Caught when it comes back.
            Vector3 toThrower = thrower.position - pos;
            toThrower.y = 0f;
            if (age > catchDelay && toThrower.magnitude < catchDistance) Destroy(gameObject);
        }

        // First solid, non-target, non-thrower surface along the path.
        bool FirstWall(Vector3 pos, float distance, out RaycastHit best)
        {
            best = default;
            int n = Physics.SphereCastNonAlloc(pos, radius * 0.5f, direction, Hits, distance,
                                               Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float bestDist = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                var h = Hits[i];
                if (h.collider == null || h.distance <= 0f) continue;
                if (h.collider == throwerCollider) continue;
                if (h.collider.GetComponentInParent<Target>() != null) continue;
                if (h.distance < bestDist) { bestDist = h.distance; best = h; found = true; }
            }
            return found;
        }
    }
}
