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
        public static readonly Color NormalColor = new Color(1f, 0.85f, 0.2f);

        public float speed = 14f;
        public float radius = 0.15f;
        public float lifetime = 2.9f;
        public int maxBounces = 1;

        Vector3 direction;
        Collider owner;
        float age;
        int bounces;
        bool red, blue, piercing;
        readonly HashSet<TunnelEnemy> enemiesHit =
        new HashSet<TunnelEnemy>();
        TrailRenderer trail;
        readonly HashSet<TunnelZone> zonesUsed = new HashSet<TunnelZone>();
        static readonly RaycastHit[] Hits = new RaycastHit[16];
        static readonly Collider[] Overlaps = new Collider[16];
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
            SetLook(NormalColor);
        }

        void SetLook(Color c)
        {
            GetComponent<Renderer>().material.color = c;
            transform.localScale = Vector3.one * radius * 2f;
            if (trail == null) return;
            trail.startWidth = radius * 1.6f;
            trail.startColor = new Color(c.r, c.g, c.b, 0.9f);
            trail.endColor = new Color(c.r, c.g, c.b, 0f);
        }

        void FixedUpdate()
        {
            age += Time.fixedDeltaTime;
            if (age > lifetime) { Destroy(gameObject); return; }

            CheckTunnels(transform.position);

            Vector3 pos = transform.position;
            float remaining = speed * Time.fixedDeltaTime;
            for (int step = 0; step < 6 && remaining > 0f; step++)
            {
                if (!FirstHit(pos, remaining, out RaycastHit hit))
                {
                    pos += direction * remaining;
                    break;
                }
                pos += direction * hit.distance;
                remaining -= hit.distance;

                var enemy = hit.collider.GetComponentInParent<TunnelEnemy>();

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
                Vector3 n = hit.normal;
                n.y = 0f;
                if (n.sqrMagnitude < 1e-6f) n = -direction;
                n.Normalize();
                direction = Vector3.Reflect(direction, n);
                direction.y = 0f;
                direction.Normalize();
                pos += n * Skin;
                TunnelFlash.Spawn(hit.point, NormalColor, 0.4f);
                if (++bounces > maxBounces) { Destroy(gameObject); return; }
            }
            transform.position = pos;
        }

        void CheckTunnels(Vector3 pos)
        {
            int n = Physics.OverlapSphereNonAlloc(pos, radius, Overlaps, Physics.DefaultRaycastLayers,
                                                  QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
            {
                var zone = Overlaps[i].GetComponent<TunnelZone>();
                if (zone == null || !zonesUsed.Add(zone)) continue;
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
                }

                Color c = NormalColor;

                if (piercing)
                    c = TunnelZone.PurpleColor;
                else if (red && blue)
                    c = new Color(0.8f, 0.3f, 1f);
                else if (red)
                    c = TunnelZone.RedColor;
                else if (blue)
                    c = TunnelZone.BlueColor;

                SetLook(c);
                TunnelFlash.Spawn(pos, c, radius * 3f);
            }
        }
                /*if (zone.kind == TunnelZone.Kind.Red)
                {
                    if (red) continue; // already sped up
                    speed *= zone.speedMultiplier;
                    lifetime += zone.extraLifetime;
                    TunnelStats.RedBoostedShots++;
                    red = true;
                }
                else
                {
                    if (blue) continue; // already enlarged
                    radius *= zone.sizeMultiplier;
                    TunnelStats.BlueBoostedShots++;
                    blue = true;
                }
                Color c = red && blue ? new Color(0.8f, 0.3f, 1f) : red ? TunnelZone.RedColor : TunnelZone.BlueColor;
                SetLook(c);
                TunnelFlash.Spawn(pos, c, radius * 3f);
            }
        }*/

        bool FirstHit(Vector3 pos, float distance, out RaycastHit best)
        {
            best = default;
            int n = Physics.SphereCastNonAlloc(pos, radius, direction, Hits, distance, Physics.DefaultRaycastLayers,
                                               QueryTriggerInteraction.Ignore);
            float bestDist = float.MaxValue;
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                var h = Hits[i];
                if (h.collider == null || h.collider == owner || h.distance <= 0f) continue;
                var enemy = h.collider.GetComponentInParent<TunnelEnemy>();

                if (enemy != null && enemiesHit.Contains(enemy))
                    continue;
                if (h.distance < bestDist) { bestDist = h.distance; best = h; found = true; }
            }
            return found;
        }
    }
}
