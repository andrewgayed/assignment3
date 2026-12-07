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
        GUIStyle panelStyle;

        void OnGUI()
        {
            if (smallStyle == null)
            {
                smallStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14
                };
                smallStyle.normal.textColor = Color.white;

                titleStyle = new GUIStyle(smallStyle)
                {
                    fontSize = 18,
                    fontStyle = FontStyle.Bold
                };

                redStyle = new GUIStyle(smallStyle);
                redStyle.normal.textColor = new Color(1f, 0.4f, 0.4f);

                blueStyle = new GUIStyle(smallStyle);
                blueStyle.normal.textColor = new Color(0.4f, 0.7f, 1f);

                greenStyle = new GUIStyle(smallStyle);
                greenStyle.normal.textColor = new Color(0.4f, 1f, 0.5f);

                panelStyle = new GUIStyle(GUI.skin.box);
            }

            float x = 12f;
            float y = 12f;
            float width = 300f;
            float height = TunnelStats.BoostTimeLeft > 0f ? 120f : 100f;

            GUI.Box(
                new Rect(x, y, width, height),
                "",
                panelStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 6, 280, 25),
                "GORILLA TUNNEL",
                titleStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 30, 280, 20),
                "WASD Move  |  Arrows Shoot  |  R Restart",
                smallStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 52, 90, 20),
                "RED Speed",
                redStyle
            );

            GUI.Label(
                new Rect(x + 100, y + 52, 90, 20),
                "BLUE Size",
                blueStyle
            );

            GUI.Label(
                new Rect(x + 190, y + 52, 100, 20),
                "GREEN Boost",
                greenStyle
            );

            GUI.Label(
                new Rect(x + 12, y + 74, 280, 20),
                $"HP {TunnelStats.Health}/3   Enemies {TunnelStats.EnemiesDefeated}   Shots {TunnelStats.Shots}",
                smallStyle
            );

            if (TunnelStats.BoostTimeLeft > 0f)
            {
                GUI.Label(
                    new Rect(x + 12, y + 94, 280, 20),
                    $"BOOST {TunnelStats.BoostTimeLeft:0.0}s",
                    greenStyle
                );
            }

            if (TunnelStats.GameOver)
            {
                GUIStyle gameOverStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 42,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter
                };

                gameOverStyle.normal.textColor = Color.red;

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