namespace Tunnels
{
    /// <summary>Playtest counters for Prototype 2, reset when the arena is built.</summary>
    public static class TunnelStats
    {
        public static int Shots, RedBoostedShots, BlueBoostedShots, EnemiesDefeated, HitsTaken, PowerUpsUsed;
        public static int Health;
        public static bool GameOver;

        public static float BoostTimeLeft;
        public static bool ShieldActive;

        public static void Reset()
        {
            Shots = RedBoostedShots = BlueBoostedShots = 0;
            EnemiesDefeated = HitsTaken = PowerUpsUsed = 0;

            Health = 3;
            GameOver = false;

            BoostTimeLeft = 0f;
            ShieldActive = false;
        }

        public static void TakeDamage()
        {
            if (GameOver)
                return;

            HitsTaken++;
            Health--;

            if (Health <= 0)
            {
                Health = 0;
                GameOver = true;
            }
        }
    }
}