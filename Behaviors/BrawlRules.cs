namespace LessMenusMoreImmersion.Behaviors
{
    /// <summary>How a street brawl is fought. Chosen by the MCM setting; camp sparring and castle bouts ignore it.</summary>
    internal enum BrawlRules { Fists = 0, Clubs = 1, Steel = 2 }

    /// <summary>The numbers behind <see cref="BrawlRules"/>. No engine types, so the test project compiles it too.</summary>
    internal static class BrawlRulesMath
    {
        internal const float StandingPerDeath = -2f;
        internal const float CrimePerDeath = 5f;
        internal const float CrimeCap = 30f;

        internal static BrawlRules FromSetting(int value) => value < 1 ? BrawlRules.Fists : value == 1 ? BrawlRules.Clubs : BrawlRules.Steel;

        /// <summary>Town standing lost for the dead of a fight: only steel kills.</summary>
        internal static float StandingCost(BrawlRules rules, int deaths) =>
            rules == BrawlRules.Steel && deaths > 0 ? StandingPerDeath * deaths : 0f;

        /// <summary>Crime rating gained for the dead of a fight: only steel kills; capped.</summary>
        internal static float CrimeCost(BrawlRules rules, int deaths) =>
            rules == BrawlRules.Steel && deaths > 0 ? System.Math.Min(CrimeCap, CrimePerDeath * deaths) : 0f;
    }
}
