using UnityEngine;

namespace Tunnels
{
    /// <summary>Power-up state: faster fire and movement for a few seconds (stepping on another pad refreshes it).</summary>
    public class TunnelPlayerBoost : MonoBehaviour
    {
        public float fireRateMultiplier = 2.5f;
        public float moveSpeedMultiplier = 1.6f;

        TunnelPlayerShooter shooter;
        TunnelPlayerMovement movement;
        TunnelGorilla gorilla;
        float pulse;

        void Awake()
        {
            shooter = GetComponent<TunnelPlayerShooter>();
            movement = GetComponent<TunnelPlayerMovement>();
            gorilla = GetComponent<TunnelGorilla>();
        }

        public void Activate(float seconds)
        {
            TunnelStats.BoostTimeLeft = Mathf.Max(TunnelStats.BoostTimeLeft, seconds);
            TunnelStats.PowerUpsUsed++;
        }

        void Update()
        {
            bool on = TunnelStats.BoostTimeLeft > 0f;
            if (on) TunnelStats.BoostTimeLeft = Mathf.Max(0f, TunnelStats.BoostTimeLeft - Time.deltaTime);
            if (shooter != null) shooter.fireRateMultiplier = on ? fireRateMultiplier : 1f;
            if (movement != null) movement.speedMultiplier = on ? moveSpeedMultiplier : 1f;

            // Green pulse on the gorilla while powered up.
            if (on && gorilla != null && (pulse -= Time.deltaTime) <= 0f)
            {
                gorilla.FlashColor(new Color(0.3f, 1f, 0.4f), 0.12f);
                pulse = 0.35f;
            }
        }
    }
}
