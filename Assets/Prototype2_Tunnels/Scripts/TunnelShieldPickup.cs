using UnityEngine;

namespace Tunnels
{
    /// <summary>
    /// Yellow pickup that gives the player a shield.
    /// The shield blocks the next enemy hit.
    /// </summary>
    public class TunnelShieldPickup : MonoBehaviour
    {
        public static readonly Color ShieldColor =
            new Color(1f, 0.85f, 0.15f);

        public float pickupSize = 4f;
        public float rechargeSeconds = 8f;

        Transform player;
        Transform shieldIcon;
        Renderer pad;
        float recharge;

        public void Init(Transform target)
        {
            player = target;
        }

        void Start()
        {
            pad = TunnelShapes.Make(
                PrimitiveType.Cube,
                "ShieldPad",
                transform.position + Vector3.up * 0.03f,
                new Vector3(pickupSize, 0.06f, pickupSize),
                ShieldColor,
                keepCollider: false,
                parent: transform
            ).GetComponent<Renderer>();

            shieldIcon = TunnelShapes.Make(
                PrimitiveType.Sphere,
                "ShieldIcon",
                transform.position + Vector3.up * 1.2f,
                Vector3.one * 0.8f,
                ShieldColor,
                keepCollider: false,
                parent: transform
            ).transform;
        }

        void Update()
        {
            bool ready = recharge <= 0f;

            if (!ready)
                recharge -= Time.deltaTime;

            shieldIcon.gameObject.SetActive(ready);

            pad.material.color =
                ready ? ShieldColor : ShieldColor * 0.35f;

            if (!ready || player == null)
                return;

            Vector3 d = player.position - transform.position;
            float half = pickupSize / 2f;

            if (Mathf.Abs(d.x) > half ||
                Mathf.Abs(d.z) > half)
                return;

            TunnelStats.ShieldActive = true;

            TunnelFlash.Spawn(
                transform.position + Vector3.up,
                ShieldColor,
                2f
            );

            recharge = rechargeSeconds;
        }
    }
}