namespace Tunnels
{
    /// <summary>Playtest counters for Prototype 2, reset when the arena is built.</summary>
    public static class TunnelStats
    {
        public static int Shots, RedBoostedShots, BlueBoostedShots, EnemiesDefeated, HitsTaken, PowerUpsUsed;
        public static float BoostTimeLeft;

        public static void Reset()
        {
            Shots = RedBoostedShots = BlueBoostedShots = 0;
            EnemiesDefeated = HitsTaken = PowerUpsUsed = 0;
            BoostTimeLeft = 0f;
        }
    }
}
