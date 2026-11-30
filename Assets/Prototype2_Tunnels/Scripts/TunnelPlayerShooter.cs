using UnityEngine;

namespace Tunnels
{
    /// <summary>Arrow keys punch out a shot up/down/left/right. A power-up shortens the cooldown.</summary>
    [RequireComponent(typeof(Collider))]
    public class TunnelPlayerShooter : MonoBehaviour
    {
        public float fireCooldown = 0.3f;
        [HideInInspector] public float fireRateMultiplier = 1f;
        [Tooltip("Must clear the player's collider (half-width 0.7).")]
        public float spawnOffset = 1.0f;

        [Header("Shot tuning")]
        public float shotSpeed = 14f;
        [Tooltip("Seconds before a shot disappears (a red tile adds a little more).")]
        public float shotLifetime = 2.9f;
        public int maxBounces = 1;
        public float shotRadius = 0.15f;

        float cooldown;
        Collider col;
        TunnelGorilla gorilla;

        void Awake()
        {
            col = GetComponent<Collider>();
            gorilla = GetComponent<TunnelGorilla>();
        }

        void Update()
        {
            cooldown -= Time.deltaTime;
            Vector2 d = TunnelInput.FireDirection();
            if (d == Vector2.zero || cooldown > 0f) return;
            Vector3 dir = new Vector3(d.x, 0f, d.y);
            Fire(dir);
            cooldown = fireCooldown / Mathf.Max(0.01f, fireRateMultiplier);
        }

        void Fire(Vector3 dir)
        {
            var go = TunnelShapes.Make(PrimitiveType.Sphere, "Shot", transform.position + dir * spawnOffset,
                                       Vector3.one * shotRadius * 2f, TunnelBullet.NormalColor, keepCollider: false);
            var b = go.AddComponent<TunnelBullet>();
            b.speed = shotSpeed;
            b.radius = shotRadius;
            b.lifetime = shotLifetime;
            b.maxBounces = maxBounces;
            b.Launch(dir, col);
            TunnelStats.Shots++;
            if (gorilla != null) gorilla.Punch(dir);
        }
    }
}
