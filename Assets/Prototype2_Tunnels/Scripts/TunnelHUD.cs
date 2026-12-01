
using UnityEngine;

namespace Tunnels
{
    /// <summary>
    /// Displays player controls, colored tunnel abilities,
    /// playtest statistics, and the remaining player boost duration.
    /// Helps players understand projectile modifiers and combinations.
    /// </summary>
    public class TunnelHUD : MonoBehaviour
    {
        GUIStyle style;

        void OnGUI()
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = Mathf.Max(14, Screen.height / 42),
                    richText = true
                };

                style.normal.textColor = new Color(0.9f, 0.92f, 1f);
            }

            float line = style.fontSize * 1.4f, y = 8f;

            void Row(string s)
            {
                GUI.Label(new Rect(12, y, Screen.width - 24, line), s, style);
                y += line;
            }

            Row("WASD move   ARROWS shoot   R restart");

            Row("<color=#FF4040>RED = Faster shots</color>     " +
                "<color=#408CFF>BLUE = Bigger shots</color>");

            Row("<color=#B366FF>PURPLE = Piercing shots</color>     " +
                "<color=#FFE60D>YELLOW = Split shots</color>");

            Row("<color=#FFFFFF>WHITE = Extra ricochets</color>     " +
                "<color=#FF40A6>PINK = Redirect shots</color>");

            Row("<color=#40FF66>GREEN = Movement + fire rate boost</color>");

            Row("SCROLL = Camera zoom");

            y += line * 0.5f;

            Row($"Enemies defeated {TunnelStats.EnemiesDefeated}   hits taken {TunnelStats.HitsTaken}");

            Row($"Shots {TunnelStats.Shots}   red-boosted {TunnelStats.RedBoostedShots}   blue-boosted {TunnelStats.BlueBoostedShots}   power-ups {TunnelStats.PowerUpsUsed}");

            if (TunnelStats.BoostTimeLeft > 0f)
                Row($"<color=#40FF66>POWERED UP {TunnelStats.BoostTimeLeft:0.0}s</color>");
        }
    }
}
