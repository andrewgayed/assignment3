using System.Collections.Generic;
using UnityEngine;

namespace Tunnels
{
    /// <summary>
    /// A shot on the ground plane. Passing over a colored floor tile changes it (each color once per shot):
    /// RED = faster (and lives a little longer, so it reaches further), BLUE = much bigger.
    /// Bounces off the arena walls, destroys enemies.
    /// </summary>
    public class TunnelBullet : MonoBehaviour
    {
        public static readonly Color NormalColor =
            new Color(1f, 0.85f, 0.2f);

        public float speed = 14f;
        public float radius = 0.15f;
        public float lifetime = 2.9f;
        public int maxBounces = 1;

        Vector3 direction;
        Collider owner;

        float age;
        int bounces;

        bool red, blue, piercing;
        bool split, extraRicochet, redirected;

        TrailRenderer trail;

        readonly HashSet<TunnelZone> zonesUsed =
            new HashSet<TunnelZone>();

        readonly HashSet<TunnelEnemy> enemiesHit =
            new HashSet<TunnelEnemy>();

        static readonly RaycastHit[] Hits =
            new RaycastHit[16];

        static readonly Collider[] Overlaps =
            new Collider[16];

        const float Skin = 0.01f;

        public void Launch(Vector3 dir, Collider shooter)
        {
            dir.y = 0f;
            direction = dir.normalized;
            owner = shooter;
        }

        void Start()
        {
            trail = gameObject.AddComponent<TrailRenderer>();
            trail.material = TunnelShapes.LineMaterial;
            trail.time = 0.2f;
            trail.endWidth = 0f;

            SetLook(GetShotColor());
        }

        void SetLook(Color c)
        {
            GetComponent<Renderer>().material.color = c;
            transform.localScale = Vector3.one * radius * 2f;

            if (trail == null) return;

            trail.startWidth = radius * 1.6f;
            trail.startColor =
                new Color(c.r, c.g, c.b, 0.9f);

            trail.endColor =
                new Color(c.r, c.g, c.b, 0f);
        }

        Color GetShotColor()
        {
            if (redirected)
                return TunnelZone.PinkColor;

            if (extraRicochet)
                return TunnelZone.WhiteColor;

            if (piercing)
                return TunnelZone.PurpleColor;

            if (split)
                return TunnelZone.YellowColor;

            if (red && blue)
                return new Color(0.8f, 0.3f, 1f);

            if (red)
                return TunnelZone.RedColor;

            if (blue)
                return TunnelZone.BlueColor;

            return NormalColor;
        }

        void SpawnSplitBullet(float angle)
        {
            Vector3 newDirection =
                Quaternion.Euler(0f, angle, 0f) * direction;

            var go = TunnelShapes.Make(
                PrimitiveType.Sphere,
                "SplitShot",
                transform.position,
                Vector3.one * radius * 2f,
                GetShotColor(),
                keepCollider: false);

            var bullet = go.AddComponent<TunnelBullet>();

            // Inherit the original projectile's properties.
            bullet.speed = speed;
            bullet.radius = radius;
            bullet.lifetime = lifetime - age;
            bullet.maxBounces = maxBounces;
            bullet.bounces = bounces;

            // Inherit all collected abilities.
            bullet.red = red;
            bullet.blue = blue;
            bullet.piercing = piercing;
            bullet.split = true;
            bullet.extraRicochet = extraRicochet;
            bullet.redirected = redirected;

            bullet.zonesUsed.UnionWith(zonesUsed);
            bullet.enemiesHit.UnionWith(enemiesHit);

            bullet.Launch(newDirection, owner);
        }

        void FixedUpdate()
        {
            age += Time.fixedDeltaTime;

            if (age > lifetime)
            {
                Destroy(gameObject);
                return;
            }

            CheckTunnels(transform.position);

            Vector3 pos = transform.position;
            float remaining = speed * Time.fixedDeltaTime;

            for (int step = 0;
                 step < 6 && remaining > 0f;
                 step++)
            {
                if (!FirstHit(pos, remaining, out RaycastHit hit))
                {
                    pos += direction * remaining;
                    break;
                }

                pos += direction * hit.distance;
                remaining -= hit.distance;

                var enemy =
                    hit.collider.GetComponentInParent<TunnelEnemy>();

                if (enemy != null)
                {
                    enemiesHit.Add(enemy);
                    enemy.Defeat();

                    if (!piercing)
                    {
                        Destroy(gameObject);
                        return;
                    }

                    continue;
                }

                // Reflect the projectile off a solid surface.
                Vector3 n = hit.normal;
                n.y = 0f;

                if (n.sqrMagnitude < 1e-6f)
                    n = -direction;

                n.Normalize();

                direction = Vector3.Reflect(direction, n);
                direction.y = 0f;
                direction.Normalize();

                pos += n * Skin;

                TunnelFlash.Spawn(
                    hit.point, GetShotColor(), 0.4f);

                if (++bounces > maxBounces)
                {
                    Destroy(gameObject);
                    return;
                }
            }

            transform.position = pos;
        }

        void CheckTunnels(Vector3 pos)
        {
            int n = Physics.OverlapSphereNonAlloc(
                pos,
                radius,
                Overlaps,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Collide);

            bool shouldSplit = false;
            float splitAngle = 20f;

            for (int i = 0; i < n; i++)
            {
                var zone =
                    Overlaps[i].GetComponent<TunnelZone>();

                if (zone == null || !zonesUsed.Add(zone))
                    continue;

                switch (zone.kind)
                {
                    case TunnelZone.Kind.Red:

                        if (red) continue;

                        speed *= zone.speedMultiplier;
                        lifetime += zone.extraLifetime;

                        TunnelStats.RedBoostedShots++;
                        red = true;

                        break;

                    case TunnelZone.Kind.Blue:

                        if (blue) continue;

                        radius *= zone.sizeMultiplier;

                        TunnelStats.BlueBoostedShots++;
                        blue = true;

                        break;

                    case TunnelZone.Kind.Purple:

                        if (piercing) continue;

                        piercing = true;

                        break;

                    case TunnelZone.Kind.Yellow:

                        if (split) continue;

                        split = true;
                        shouldSplit = true;
                        splitAngle = zone.splitAngle;

                        break;

                    case TunnelZone.Kind.White:

                        if (extraRicochet) continue;

                        extraRicochet = true;

                        maxBounces += zone.extraBounces;
                        lifetime += zone.ricochetLifetime;

                        break;

                    case TunnelZone.Kind.Pink:

                        if (redirected) continue;

                        redirected = true;

                        direction =
                            Quaternion.Euler(
                                0f,
                                zone.redirectAngle,
                                0f) * direction;

                        direction.Normalize();

                        break;
                }

                SetLook(GetShotColor());

                TunnelFlash.Spawn(
                    pos,
                    TunnelZone.GetColor(zone.kind),
                    radius * 3f);
            }

            // Split after processing the current tunnel effects.
            // This makes sure the new shots inherit every ability.
            if (shouldSplit)
            {
                SpawnSplitBullet(splitAngle);
                SpawnSplitBullet(-splitAngle);
            }
        }

        bool FirstHit(
            Vector3 pos,
            float distance,
            out RaycastHit best)
        {
            best = default;

            int n = Physics.SphereCastNonAlloc(
                pos,
                radius,
                direction,
                Hits,
                distance,
                Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            float bestDist = float.MaxValue;
            bool found = false;

            for (int i = 0; i < n; i++)
            {
                var h = Hits[i];

                if (h.collider == null ||
                    h.collider == owner ||
                    h.distance <= 0f)
                {
                    continue;
                }

                var enemy =
                    h.collider.GetComponentInParent<TunnelEnemy>();

                if (enemy != null && enemiesHit.Contains(enemy))
                    continue;

                if (h.distance < bestDist)
                {
                    bestDist = h.distance;
                    best = h;
                    found = true;
                }
            }

            return found;
        }
    }
}