using UnityEngine;

namespace Tunnels
{
    /// <summary>Controls, tile legend and playtest counters.</summary>
    public class TunnelHUD : MonoBehaviour
    {
        GUIStyle style;

        void OnGUI()
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 42) };
                style.normal.textColor = new Color(0.9f, 0.92f, 1f);
            }
            float line = style.fontSize * 1.4f, y = 8f;
            void Row(string s) { GUI.Label(new Rect(12, y, Screen.width - 24, line), s, style); y += line; }

            Row("WASD move   ARROWS shoot   R restart");
            Row("RED tile = faster shot   BLUE tile = bigger shot   GREEN tile = 3s power-up");
            Row($"Enemies defeated {TunnelStats.EnemiesDefeated}   hits taken {TunnelStats.HitsTaken}");
            Row($"Shots {TunnelStats.Shots}   red-boosted {TunnelStats.RedBoostedShots}   blue-boosted {TunnelStats.BlueBoostedShots}   power-ups {TunnelStats.PowerUpsUsed}");
            if (TunnelStats.BoostTimeLeft > 0f) Row($"POWERED UP {TunnelStats.BoostTimeLeft:0.0}s");
        }
    }
}
