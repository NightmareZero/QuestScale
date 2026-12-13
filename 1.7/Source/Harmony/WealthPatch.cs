using RimWorld;
using RimWorld.QuestGen;
using Verse;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NzQuestScaleMod
{
    [HarmonyPatch(typeof(QuestNode_GetMonumentSketch), "DoWork")]
    public static class Patch_MonumentBudget
    {
        [HarmonyPostfix]
        public static void Postfix(QuestNode_GetMonumentSketch __instance, Slate slate, bool __result)
        {
            var settings = QuestScaleMod.Settings;
            if (!settings.limitWealth || !__result)
            {
                return;
            }
            var map = __instance.useOnlyResourcesAvailableOnMap.GetValue(slate) ?? slate.Get<Map>("map");
            string key = __instance.storeAs.GetValue(slate);
            var sketch = slate.Get<Sketch>(key);
            if (map == null || sketch == null)
            {
                return;
            }

            var costs = new Dictionary<(BuildableDef, ThingDef), float>();
            float remaining = settings.WealthCap(map);
            var center = sketch.OccupiedRect.CenterCell;
            // 保留中心附近放得下的设计；材料说明和奖励随后由原版按新蓝图计算。
            var compact = new Sketch();
            var original = sketch.Buildables.OrderBy(part => (part.pos - center).LengthHorizontalSquared).ToList();
            foreach (var part in original)
            {
                var costKey = (part.Buildable, part.Stuff);
                if (part is SketchTerrain terrain && terrain.treatSimilarAsSame)
                {
                    // 可替代地砖的官方文字与估价都按整类处理；超预算时改用明确的地砖。
                    costKey = (terrain.def, null);
                }
                if (!costs.TryGetValue(costKey, out float cost))
                {
                    cost = MaterialValue(costKey.Item1, costKey.Item2);
                    costs.Add(costKey, cost);
                }
                if (cost <= remaining)
                {
                    if (part is SketchTerrain tile)
                    {
                        compact.AddTerrain(tile.def, tile.pos);
                    }
                    else
                    {
                        compact.Add(part, wipeIfCollides: false);
                    }
                    remaining -= cost;
                }
            }
            if (compact.Entities.Count == original.Count && original.Count > 0)
            {
                return;
            }
            if (compact.Entities.Count == 0)
            {
                // 缩到只剩一格可建造的原版木地板；预算再低也不能返回空蓝图。
                compact.AddTerrain(TerrainDefOf.WoodPlankFloor, IntVec3.Zero);
            }
            slate.Set(key, compact);
        }

        private static float MaterialValue(BuildableDef def, ThingDef stuff)
        {
            if (!def.MadeFromStuff || stuff != null)
            {
                return def.CostListAdjusted(stuff).Sum(cost => cost.count * cost.thingDef.BaseMarketValue);
            }
            return GenStuff.AllowedStuffsFor(def)
                .Select(material => MaterialValue(def, material))
                .DefaultIfEmpty(float.PositiveInfinity).Min();
        }
    }

    [HarmonyPatch(typeof(QuestNode_Root_Beggars), "TryFindRandomRequestedThing")]
    public static class Patch_BeggarBudget
    {
        [HarmonyPrefix]
        public static bool Prefix(Map map, float value, out ThingDef thingDef, out int count,
            IEnumerable<ThingDef> allowedThings, ref bool __result)
        {
            thingDef = null;
            count = 0;
            var settings = QuestScaleMod.Settings;
            if (!settings.limitWealth || map == null)
            {
                return true;
            }

            float budget = settings.WealthCap(map);
            var candidates = new List<(ThingDef def, int count)>();
            foreach (var item in allowedThings)
            {
                float unitPrice = item.BaseMarketValue;
                if (!item.PlayerAcquirable || unitPrice <= 0f || unitPrice > budget)
                {
                    continue;
                }
                int vanillaCount = ThingUtility.RoundedResourceStackCount(Math.Max(1, (int)Math.Round(value / unitPrice)));
                int cappedCount = Math.Min(vanillaCount, (int)Math.Floor((double)budget / unitPrice));
                if (PlayerItemAccessibilityUtility.Accessible(item, cappedCount, map))
                {
                    candidates.Add((item, cappedCount));
                }
            }
            __result = candidates.TryRandomElement(out var chosen);
            (thingDef, count) = chosen;
            return false;
        }
    }
}
