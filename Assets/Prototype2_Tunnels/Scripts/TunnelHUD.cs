using UnityEngine;

namespace Tunnels
{
    public class TunnelHUD : MonoBehaviour
    {
        GUIStyle titleStyle;
        GUIStyle smallStyle;
        GUIStyle redStyle;
        GUIStyle blueStyle;
        GUIStyle greenStyle;
        GUIStyle yellowStyle;
        GUIStyle gameOverStyle;

        void OnGUI()
        {
            if (smallStyle == null)
            {
                smallStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13
                };
                smallStyle.normal.textColor = Color.white;

                titleStyle = new GUIStyle(smallStyle)
                {
                    fontSize = 18,
                    fontStyle = FontStyle.Bold
                };

                redStyle = new GUIStyle(smallStyle);
                redStyle.normal.textColor = new Color(1f, 0.35f, 0.35f);

                blueStyle = new GUIStyle(smallStyle);
                blueStyle.normal.textColor = new Color(0.4f, 0.7f, 1f);

                greenStyle = new GUIStyle(smallStyle);
                greenStyle.normal.textColor = new Color(0.4f, 1f, 0.5f);

                yellowStyle = new GUIStyle(smallStyle);
                yellowStyle.normal.textColor = new Color(1f, 0.85f, 0.15f);

                gameOverStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 42,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };

                gameOverStyle.normal.textColor = Color.red;
            }

            float x = 12f;
            float y = 12f;
            float width = 190f;

            bool boostActive = TunnelStats.BoostTimeLeft > 0f;
            bool shieldActive = TunnelStats.ShieldActive;

            float height = 190f;

            if (boostActive)
                height += 20f;

            if (shieldActive)
                height += 20f;

            GUI.Box(
                new Rect(x, y, width, height),
                ""
            );

            GUI.Label(
                new Rect(x + 12, y + 8, 165, 24),
                "GORILLA TUNNEL",
                titleStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 36, 165, 20),
                "WASD - Move",
                smallStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 56, 165, 20),
                "Arrows - Shoot",
                smallStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 76, 165, 20),
                "R - Restart",
                smallStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 104, 165, 20),
                "RED - Speed Shot",
                redStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 124, 165, 20),
                "BLUE - Bigger Shot",
                blueStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 144, 165, 20),
                "GREEN - Boost",
                greenStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 164, 165, 20),
                "YELLOW - Shield",
                yellowStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 188, 165, 20),
                $"HP {TunnelStats.Health}/3",
                smallStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 208, 165, 20),
                $"Enemies {TunnelStats.EnemiesDefeated}",
                smallStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 228, 165, 20),
                $"Shots {TunnelStats.Shots}",
                smallStyle
            );

            float statusY = y + 252;

            if (boostActive)
            {
                GUI.Label(
                    new Rect(x + 12, statusY, 165, 20),
                    $"BOOST {TunnelStats.BoostTimeLeft:0.0}s",
                    greenStyle
                );

                statusY += 20f;
            }

            if (shieldActive)
            {
                GUI.Label(
                    new Rect(x + 12, statusY, 165, 20),
                    "SHIELD READY",
                    yellowStyle
                );
            }

            if (TunnelStats.GameOver)
            {
                GUI.Label(
                    new Rect(
                        Screen.width / 2f - 250f,
                        Screen.height / 2f - 60f,
                        500f,
                        120f
                    ),
                    "GAME OVER\nPress R to Restart",
                    gameOverStyle
                );
            }
        }
    }
}