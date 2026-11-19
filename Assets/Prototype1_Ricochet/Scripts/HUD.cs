using UnityEngine;

namespace Ricochet
{
    /// <summary>On-screen controls and playtest counters (write these down after each playtest).</summary>
    public class HUD : MonoBehaviour
    {
        GUIStyle style;

        void OnGUI()
        {
            if (style == null)
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = Mathf.Max(14, Screen.height / 40)
                };

                style.normal.textColor =
                    new Color(0.9f, 0.92f, 1f);
            }

            float line = style.fontSize * 1.4f;
            float y = 8f;

            void Row(string s)
            {
                GUI.Label(
                    new Rect(12, y, 900, line),
                    s,
                    style
                );

                y += line;
            }

            Row("WASD move   ARROWS shoot (4 directions)   R restart");

            Row($"Targets left {ProtoStats.TargetsLeft}   hit {ProtoStats.TargetsHit}   " +
                $"bank-shot hits {ProtoStats.BankShotHits}   best bounce chain {ProtoStats.MaxBouncesOnAHit}");

            Row($"Shots {ProtoStats.ShotsFired}   bounces {ProtoStats.Bounces}   self-hits {ProtoStats.SelfHits}");

            Row("");
            Row("COLOR EFFECTS:");
            Row("RED = Speed Up");
            Row("BLUE = Slow Down");
            Row("GREEN = Extra Bounces");
            Row("BLACK = Destroy Bullet");
            Row("YELLOW = Speed Up");

            if (ProtoStats.TargetsLeft <= 0)
            {
                Row("City cleared! Press R to play again.");
            }
        }
    }
}
