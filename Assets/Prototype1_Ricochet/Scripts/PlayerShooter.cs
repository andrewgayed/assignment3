using UnityEngine;

namespace Ricochet
{
    /// <summary>Vanguard-style 4-way fire: arrow keys punch out a ricochet shot up/down/left/right.</summary>
    [RequireComponent(typeof(Collider))]
    public class PlayerShooter : MonoBehaviour
    {
        public float fireCooldown = 0.25f;
        [Tooltip("How far from the player's center the shot appears (must clear the player's collider).")]
        public float spawnOffset = 1.0f;

        [Header("Shot tuning (copied onto each shot)")]
        public float shotSpeed = 14f;
        public int maxBounces = 3;
        public float shotLifetime = 4f;
        public float speedMultiplierPerBounce = 1f;
        public bool canHitSelf = false;
        public float shotRadius = 0.15f;

        float cooldown;
        Collider col;
        GorillaModel gorilla;

        void Awake()
        {
            col = GetComponent<Collider>();
            gorilla = GetComponent<GorillaModel>();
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
            if (gorilla != null) gorilla.Punch(dir);
        }

        public void OnHitBySelf() => gorilla?.Flash();
    }
}
