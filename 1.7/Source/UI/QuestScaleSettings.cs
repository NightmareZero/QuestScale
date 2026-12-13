using UnityEngine;
using Verse;

namespace NzQuestScaleMod
{
    public class QuestScaleSettings : ModSettings
    {
        public bool excludeChildren = true;
        public bool excludeSlaves = true;
        public bool limitPopulation = true;
        public int populationPercent = 25;
        public int maxColonists = 5;
        public bool limitWealth = true;
        public int wealthPercent = 5;
        public int maxWealth = 5000;

        private Vector2 scrollPosition;
        private float listingHeight = 300f;
        private string populationPercentBuffer;
        private string maxColonistsBuffer;
        private string wealthPercentBuffer;
        private string maxWealthBuffer;

        internal int ColonistCap(int population)
        {
            return limitPopulation ? QuestLimits.PopulationCap(population, populationPercent, maxColonists) : int.MaxValue;
        }

        internal float WealthCap(Map map) => QuestLimits.WealthCap(map.wealthWatcher.WealthTotal, wealthPercent, maxWealth);

        public override void ExposeData()
        {
            Scribe_Values.Look(ref excludeChildren, "excludeChildren", true);
            Scribe_Values.Look(ref excludeSlaves, "excludeSlaves", true);
            Scribe_Values.Look(ref limitPopulation, "limitPopulation", true);
            Scribe_Values.Look(ref populationPercent, "populationPercent", 25);
            Scribe_Values.Look(ref maxColonists, "maxColonists", 5);
            Scribe_Values.Look(ref limitWealth, "limitWealth", true);
            Scribe_Values.Look(ref wealthPercent, "wealthPercent", 5);
            Scribe_Values.Look(ref maxWealth, "maxWealth", 5000);

            populationPercent = Mathf.Clamp(populationPercent, 1, 100);
            maxColonists = Mathf.Clamp(maxColonists, 1, 10000);
            wealthPercent = Mathf.Clamp(wealthPercent, 1, 100);
            maxWealth = Mathf.Clamp(maxWealth, 1, 100000000);
        }

        public void Draw(Rect inRect)
        {
            var viewRect = new Rect(0f, 0f, inRect.width - 16f, listingHeight);
            Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);
            var listing = new Listing_Standard { maxOneColumn = true };
            listing.Begin(viewRect);
            listing.Label("NzQuestScale_Intro".Translate());
            listing.GapLine();
            listing.CheckboxLabeled("NzQuestScale_ExcludeChildren".Translate(), ref excludeChildren);
            listing.CheckboxLabeled("NzQuestScale_ExcludeSlaves".Translate(), ref excludeSlaves);
            listing.Label("NzQuestScale_Eligibility".Translate());
            listing.GapLine();
            listing.CheckboxLabeled("NzQuestScale_LimitPopulation".Translate(), ref limitPopulation);
            if (limitPopulation)
            {
                listing.TextFieldNumericLabeled("NzQuestScale_PopulationPercent".Translate(), ref populationPercent, ref populationPercentBuffer, 1, 100);
                listing.TextFieldNumericLabeled("NzQuestScale_MaxColonists".Translate(), ref maxColonists, ref maxColonistsBuffer, 1, 10000);
            }
            listing.GapLine();
            listing.CheckboxLabeled("NzQuestScale_LimitWealth".Translate(), ref limitWealth);
            if (limitWealth)
            {
                listing.TextFieldNumericLabeled("NzQuestScale_WealthPercent".Translate(), ref wealthPercent, ref wealthPercentBuffer, 1, 100);
                listing.TextFieldNumericLabeled("NzQuestScale_MaxWealth".Translate(), ref maxWealth, ref maxWealthBuffer, 1, 100000000);
            }
            listing.GapLine();
            listing.Label("NzQuestScale_LimitNotes".Translate());
            listingHeight = listing.CurHeight;
            listing.End();
            Widgets.EndScrollView();
        }
    }
}
