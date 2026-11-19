using UnityEngine;

namespace Ricochet
{
    /// <summary>
    /// The core mechanic: a shot that bounces off any solid collider (buildings, arena walls).
    /// It travels on the ground plane at a fixed height and moves itself with sphere casts instead of
    /// the physics solver, so every bounce is an exact mirror reflection (angle in = angle out),
    /// the speed is controlled, and it never tunnels through thin walls.
    /// </summary>
    public class RicochetBullet : MonoBehaviour
    {
        [Header("Tuning")]
        public float speed = 14f;
        public float radius = 0.15f;
        [Tooltip("Bounces allowed before the shot breaks. -1 = unlimited.")]
        public int maxBounces = 3;
        public float lifetime = 4f;
        [Tooltip("1 = constant speed. >1 = each bounce speeds the shot up.")]
        public float speedMultiplierPerBounce = 1f;
        [Tooltip("Risk variant: after at least one bounce the shot can hit its shooter.")]
        public bool canHitSelf = false;
        [Tooltip("On: stays on the ground plane (top-down). Off: full 3D bounces (FPS).")]
        public bool flattenToPlane = true;
        [Tooltip("Recolor the shot yellow. Off keeps the model's own materials (e.g. the banana).")]
        public bool tintShot = true;

        public int BounceCount { get; private set; }

        Vector3 direction;
        Collider owner;
        float age;
        const float Skin = 0.01f;
        static readonly RaycastHit[] Hits = new RaycastHit[16];
        static readonly Color ShotColor = new Color(1f, 0.85f, 0.2f);

        public void Launch(Vector3 dir, Collider shooter)
        {
            if (flattenToPlane) dir.y = 0f;
            direction = dir.normalized;
            owner = shooter;
        }

        void Start()
        {
            var r = GetComponent<Renderer>();
            if (r != null && tintShot) r.material.color = ShotColor;
            var trail = gameObject.AddComponent<TrailRenderer>();
            trail.material = ProtoShapes.LineMaterial;
            trail.time = 0.2f;
            trail.startWidth = radius * 1.6f;
            trail.endWidth = 0f;
            trail.startColor = new Color(1f, 0.85f, 0.2f, 0.9f);
            trail.endColor = new Color(1f, 0.4f, 0.1f, 0f);
        }

        void FixedUpdate()
        {
            age += Time.fixedDeltaTime;
            if (age > lifetime) { Destroy(gameObject); return; }

            Vector3 pos = transform.position;
            float remaining = speed * Time.fixedDeltaTime;

            // Several bounces can happen in one physics step (e.g. into a corner).
            for (int step = 0; step < 6 && remaining > 0f; step++)
            {
                RaycastHit hit;
                if (!FirstHit(pos, remaining, out hit))
                {
                    pos += direction * remaining;
                    break;
                }

                pos += direction * hit.distance;
                remaining -= hit.distance;

                var specialObject =
                    hit.collider.GetComponentInParent<SpecialObject>();

                if (specialObject != null)
                {
                    HandleSpecialObject(specialObject);

                    if (specialObject.objectType ==
                        SpecialObject.ObjectType.DestroyBullet)
                    {
                        return;
                    }

                    BounceFlash.Spawn(hit.point, Color.cyan);
                }

                var target = hit.collider.GetComponentInParent<Target>();
                if (target != null)
                {
                    target.Hit(BounceCount);
                    BounceFlash.Spawn(hit.point, new Color(1f, 0.3f, 0.6f));
                    Destroy(gameObject);
                    return;
                }

                if (hit.collider == owner)
                {
                    ProtoStats.SelfHits++;
                    owner.GetComponent<PlayerShooter>()?.OnHitBySelf();
                    BounceFlash.Spawn(hit.point, Color.white);
                    Destroy(gameObject);
                    return;
                }

                // Mirror the direction around the wall's normal (kept flat on the ground plane if flattenToPlane).
                Vector3 n = hit.normal;
                if (flattenToPlane) n.y = 0f;
                if (n.sqrMagnitude < 1e-6f) n = -direction;
                n.Normalize();
                direction = Vector3.Reflect(direction, n);
                if (flattenToPlane) direction.y = 0f;
                direction.Normalize();
                pos += n * Skin;
                BounceCount++;
                ProtoStats.Bounces++;
                speed *= speedMultiplierPerBounce;
                BounceFlash.Spawn(hit.point, ShotColor);

                if (maxBounces >= 0 && BounceCount > maxBounces)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            transform.position = pos;
        }

    void HandleSpecialObject(SpecialObject obj)
    {
        if (obj.objectType == SpecialObject.ObjectType.Speed)
        {
            speed *= 1.5f;
        }
        else if (obj.objectType == SpecialObject.ObjectType.Slow)
        {
            speed *= 0.5f;
        }
        else if (obj.objectType == SpecialObject.ObjectType.ExtraBounce)
        {
            if (maxBounces >= 0)
                maxBounces += 3;
        }
        else if (obj.objectType == SpecialObject.ObjectType.DestroyBullet)
        {
            Destroy(gameObject);
        }
    }

        bool FirstHit(Vector3 pos, float distance, out RaycastHit best)
        {
            best = default;
            int n = Physics.SphereCastNonAlloc(pos, radius, direction, Hits, distance,
                                               Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float bestDist = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                var h = Hits[i];
                if (h.collider == null) continue;
                if (h.collider.gameObject == gameObject) continue;
                if (h.collider == owner && !(canHitSelf && BounceCount > 0)) continue;
                // distance 0 = already overlapping at the start of the cast (e.g. just bounced): skip.
                if (h.distance <= 0f) continue;
                if (h.distance < bestDist) { bestDist = h.distance; best = h; found = true; }
            }
            return found;
        }
    }
}
