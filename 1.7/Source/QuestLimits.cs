using System;

namespace NzQuestScaleMod
{
    internal static class QuestLimits
    {
        internal static int PopulationCap(int population, int percent, int maximum)
        {
            return (int)Math.Min(maximum, (long)population * percent / 100);
        }

        internal static float WealthCap(float wealth, int percent, int maximum)
        {
            return Math.Min(maximum, wealth * (percent / 100f));
        }
    }
}
