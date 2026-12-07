using UnityEngine;

namespace Tunnels
{
    /// <summary>
    /// A simple box that chases the player but steers around obstacles instead of grinding into them:
    /// it looks ahead toward the player; if a wall is in the way it tries headings fanning out to one side
    /// (it remembers which side so it follows the wall instead of jittering), swaps side if it gets stuck,
    /// and keeps a little distance from other enemies. One shot destroys it; touching the player counts a hit.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class TunnelEnemy : MonoBehaviour
    {
        public static readonly Color EnemyColor = new Color(1f, 0.2f, 0.65f);
        public float speed = 2.6f;
        public float touchDistance = 1.3f;
        [Tooltip("How far ahead it checks for walls.")]
        public float lookAhead = 2.2f;
        public float turnSpeedDegrees = 360f;
        public float separationRadius = 1.6f;

        Transform player;
        Rigidbody rb;
        Collider col;
        bool dead;
        Vector3 heading;
        float sideSign = 1f, sideMemory, stuckTimer;
        Vector3 lastPos;
        static readonly RaycastHit[] Hits = new RaycastHit[8];
        static readonly Collider[] Near = new Collider[16];
        static readonly float[] FanAngles = { 0f, 25f, 50f, 75f, 100f, 125f, 150f };

        public void Init(Transform target) => player = target;

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            col = GetComponent<Collider>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
            sideSign = Random.value < 0.5f ? -1f : 1f;
            lastPos = transform.position;
        }

        void FixedUpdate()
        {
            if (player == null || dead || TunnelStats.GameOver) return;
            float dt = Time.fixedDeltaTime;
            Vector3 to = player.position - transform.position;
            to.y = 0f;
            if (to.magnitude < touchDistance)
            {
                if (TunnelStats.ShieldActive)
                {
                    TunnelStats.ShieldActive = false;

                    TunnelFlash.Spawn(
                        player.position + Vector3.up,
                        Color.yellow,
                        2f
                    );
                }
                else
                {
                    TunnelStats.TakeDamage();
                    player.GetComponent<TunnelGorilla>()?.Flash();
                }
                TunnelFlash.Spawn(transform.position, Color.white, 1.2f);
                dead = true;
                Destroy(gameObject);
                return;
            }

            Vector3 desired = to.normalized;
            Vector3 chosen = desired;
            float distToPlayer = to.magnitude;

            if (Blocked(desired, Mathf.Min(lookAhead, distToPlayer)))
            {
                // Fan out to the remembered side first, then the other side.
                bool found = false;
                for (int pass = 0; pass < 2 && !found; pass++)
                {
                    float s = pass == 0 ? sideSign : -sideSign;
                    foreach (float a in FanAngles)
                    {
                        if (a == 0f) continue;
                        Vector3 d = Quaternion.Euler(0f, a * s, 0f) * desired;
                        if (!Blocked(d, lookAhead))
                        {
                            chosen = d;
                            found = true;
                            if (pass == 1) sideSign = -sideSign;
                            sideMemory = 1.5f;
                            break;
                        }
                    }
                }
                if (!found) chosen = -desired; // boxed in: back off
            }
            else if (sideMemory > 0f)
            {
                sideMemory -= dt; // clear path: forget the wall side after a while
            }

            // Separation from other enemies so they don't stack into one blob.
            Vector3 push = Vector3.zero;
            int n = Physics.OverlapSphereNonAlloc(transform.position, separationRadius, Near);
            for (int i = 0; i < n; i++)
            {
                if (Near[i] == col || Near[i].GetComponent<TunnelEnemy>() == null) continue;
                Vector3 away = transform.position - Near[i].transform.position;
                away.y = 0f;
                if (away.sqrMagnitude > 1e-4f) push += away.normalized * (1f - away.magnitude / separationRadius);
            }
            chosen = (chosen + push * 0.8f).normalized;

            // Turn smoothly toward the chosen heading.
            if (heading == Vector3.zero) heading = chosen;
            heading = Vector3.RotateTowards(heading, chosen, turnSpeedDegrees * Mathf.Deg2Rad * dt, 0f).normalized;

            // Stuck detection: barely moved for a while -> try the other side.
            if ((transform.position - lastPos).sqrMagnitude < 0.0004f) stuckTimer += dt; else stuckTimer = 0f;
            lastPos = transform.position;
            if (stuckTimer > 0.6f) { sideSign = -sideSign; stuckTimer = 0f; }

            Vector3 v = heading * speed;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = v;
#else
            rb.velocity = v;
#endif
        }

        // Is there a solid obstacle (not the player, not another enemy) within `distance` along dir?
        bool Blocked(Vector3 dir, float distance)
        {
            float r = transform.localScale.x * 0.45f;
            int n = Physics.SphereCastNonAlloc(transform.position, r, dir, Hits, distance,
                                               Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = Hits[i].collider;
                if (c == null || c == col) continue;
                if (player != null && c.transform == player) continue;
                if (c.GetComponent<TunnelEnemy>() != null) continue;
                return true;
            }
            return false;
        }

        public void Defeat()
        {
            if (dead) return;
            dead = true;
            TunnelStats.EnemiesDefeated++;
            TunnelFlash.Spawn(transform.position, EnemyColor, 1.4f);
            Destroy(gameObject);
        }
    }
}
