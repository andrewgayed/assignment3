using UnityEngine;

namespace Tunnels
{
    /// <summary>A green floor tile with a spinning energy bolt. Step on it: power-up for a few seconds, then it recharges.</summary>
    public class TunnelPowerStation : MonoBehaviour
    {
        public static readonly Color PadColor = new Color(0.2f, 0.85f, 0.35f);
        public float boostSeconds = 3f;
        public float rechargeSeconds = 6f;
        [Tooltip("Width of the square green tile; standing anywhere on it triggers the power-up.")]
        public float tileSize = 2f;

        Transform player;
        Transform bolt;
        Renderer pad;
        float recharge;

        public void Init(Transform target) => player = target;

        void Start()
        {
            pad = TunnelShapes.Make(PrimitiveType.Cube, "Pad", transform.position + Vector3.up * 0.03f,
                                    new Vector3(tileSize, 0.06f, tileSize), PadColor, keepCollider: false, parent: transform)
                .GetComponent<Renderer>();

            // Energy symbol: a zigzag lightning bolt of three bars, floating and spinning above the pad.
            bolt = new GameObject("EnergyBolt").transform;
            bolt.SetParent(transform, false);
            bolt.localPosition = Vector3.up * 1.4f;
            bolt.localScale = Vector3.one * Mathf.Clamp(tileSize / 2f, 1f, 3f);
            var yellow = new Color(1f, 0.9f, 0.15f);
            Bar(new Vector3(0.12f, 0.35f, 0f), 25f, yellow);
            Bar(new Vector3(0f, 0f, 0f), -55f, yellow);
            Bar(new Vector3(-0.12f, -0.35f, 0f), 25f, yellow);
        }

        void Bar(Vector3 localPos, float angleZ, Color c)
        {
            var b = TunnelShapes.Make(PrimitiveType.Cube, "Bar", Vector3.zero, Vector3.one, c, keepCollider: false);
            b.transform.SetParent(bolt, false);
            b.transform.localPosition = localPos;
            b.transform.localRotation = Quaternion.Euler(0f, 0f, angleZ);
            b.transform.localScale = new Vector3(0.14f, 0.5f, 0.14f);
        }

        void Update()
        {
            bolt.Rotate(0f, 120f * Time.deltaTime, 0f, Space.World);
            bool ready = recharge <= 0f;
            if (!ready) recharge -= Time.deltaTime;
            bolt.gameObject.SetActive(ready);
            pad.material.color = ready ? PadColor : PadColor * 0.35f;

            if (!ready || player == null) return;
            Vector3 d = player.position - transform.position;
            float half = tileSize / 2f;
            if (Mathf.Abs(d.x) > half || Mathf.Abs(d.z) > half) return;
            player.GetComponent<TunnelPlayerBoost>()?.Activate(boostSeconds);
            TunnelFlash.Spawn(transform.position + Vector3.up, PadColor, 2f);
            recharge = rechargeSeconds;
        }
    }
}
