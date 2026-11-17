using UnityEngine;

namespace Ricochet
{
    /// <summary>Vanguard-style 4-way fire: arrow keys shoot up/down/left/right across the city.</summary>
    [RequireComponent(typeof(Collider))]
    public class PlayerShooter : MonoBehaviour
    {
        public float fireCooldown = 0.25f;
        [Tooltip("How far from the ship's center the shot appears.")]
        public float spawnOffset = 0.75f;

        [Header("Shot tuning (copied onto each shot)")]
        public float shotSpeed = 14f;
        public int maxBounces = 3;
        public float shotLifetime = 4f;
        public float speedMultiplierPerBounce = 1f;
        public bool canHitSelf = false;
        public float shotRadius = 0.15f;

        float cooldown;
        Collider col;
        Renderer rend;
        float hurtFlash;

        void Awake()
        {
            col = GetComponent<Collider>();
            rend = GetComponent<Renderer>();
        }

        void Update()
        {
            cooldown -= Time.deltaTime;
            Vector2 d = ProtoInput.FireDirection();
            if (d != Vector2.zero && cooldown <= 0f)
            {
                Fire(new Vector3(d.x, 0f, d.y)); // screen up = +Z (away from the camera)
                cooldown = fireCooldown;
            }

            if (rend != null && hurtFlash > 0f)
            {
                hurtFlash -= Time.deltaTime;
                rend.material.color = hurtFlash > 0f ? Color.white : PlayerMovement.ShipColor;
            }
        }

        void Fire(Vector3 dir)
        {
            var go = ProtoShapes.Make(PrimitiveType.Sphere, "Shot", transform.position + dir * spawnOffset,
                                      Vector3.one * shotRadius * 2f, Color.yellow, keepCollider: false);
            var b = go.AddComponent<RicochetBullet>();
            b.speed = shotSpeed;
            b.radius = shotRadius;
            b.maxBounces = maxBounces;
            b.lifetime = shotLifetime;
            b.speedMultiplierPerBounce = speedMultiplierPerBounce;
            b.canHitSelf = canHitSelf;
            b.Launch(dir, col);
            ProtoStats.ShotsFired++;
        }

        public void OnHitBySelf() => hurtFlash = 0.15f;
    }
}
