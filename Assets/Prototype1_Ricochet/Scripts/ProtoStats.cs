namespace Ricochet
{
    /// <summary>Playtest counters, reset whenever the arena is (re)built.</summary>
    public static class ProtoStats
    {
        public static int ShotsFired, Bounces, TargetsHit, BankShotHits, SelfHits, TargetsLeft;
        public static int MaxBouncesOnAHit;

        public static void Reset()
        {
            ShotsFired = Bounces = TargetsHit = BankShotHits = SelfHits = TargetsLeft = MaxBouncesOnAHit = 0;
        }
    }
}
