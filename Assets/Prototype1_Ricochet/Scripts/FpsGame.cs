using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ricochet
{
    /// <summary>FPS scene's game object: resets the playtest counters, shows the HUD in FPS mode, R restarts.
    /// (The top-down scene does this in ArenaBootstrap.)</summary>
    [DefaultExecutionOrder(-1000)]
    public class FpsGame : MonoBehaviour
    {
        void Awake()
        {
            ProtoStats.Reset();
            var hud = GetComponent<HUD>();
            if (hud == null) hud = gameObject.AddComponent<HUD>();
            hud.fpsMode = true;
        }

        void Start()
        {
            // Targets are already in the scene, so count them rather than rely on OnEnable order.
#if UNITY_2023_1_OR_NEWER
            ProtoStats.TargetsLeft = FindObjectsByType<Target>(FindObjectsSortMode.None).Length;
#else
            ProtoStats.TargetsLeft = FindObjectsOfType<Target>().Length;
#endif
        }

        void Update()
        {
            if (ProtoInput.RestartPressed())
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
