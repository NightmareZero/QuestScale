using RimWorld;
using RimWorld.QuestGen;
using Verse;
using HarmonyLib;
using System;

namespace NzQuestScaleMod
{
    [HarmonyPatch(typeof(QuestNode_Root_Mission_BanditCamp), "GetRequiredPawnCount")]
    public static class Patch_BanditCampCount
    {
        [HarmonyPostfix]
        public static void Postfix(int population, ref int __result)
        {
            if (__result > 0)
            {
                var settings = QuestScaleMod.Settings;
                __result = Math.Min(__result, settings.ColonistCap(population));
            }
        }
    }

    [HarmonyPatch(typeof(QuestNode_Root_Mission_AncientComplex), "TryGetRequiredColonistCount")]
    public static class Patch_AncientComplexCount
    {
        [HarmonyPostfix]
        public static void Postfix(int population, ref int requiredColonistCount, ref bool __result)
        {
            if (__result)
            {
                int cap = QuestScaleMod.Settings.ColonistCap(population);
                // 原版生成阶段忽略 bool；即使绕过资格测试，也不能写入无效座位数。
                requiredColonistCount = Math.Min(requiredColonistCount, Math.Max(1, cap));
                __result = cap > 0;
            }
        }
    }

    [HarmonyPatch(typeof(QuestNode_GetColonistCountFromColonyPercentage), "SetVars")]
    public static class Patch_PawnLendCount
    {
        [HarmonyPrefix]
        public static bool Prefix(QuestNode_GetColonistCountFromColonyPercentage __instance, Slate slate)
        {
            var settings = QuestScaleMod.Settings;
            if ((!settings.limitPopulation && !settings.excludeChildren && !settings.excludeSlaves) || !IsPawnLend(__instance, slate))
            {
                return true;
            }
            int population = CountEligible(__instance, slate);
            int requested = Math.Max(1, Math.Min(population - 1, (int)(population * __instance.colonyPercentage.GetValue(slate))));
            slate.Set(__instance.storeAs.GetValue(slate), Math.Min(requested, Math.Max(1, settings.ColonistCap(population))));
            return false;
        }

        internal static bool IsPawnLend(QuestNode_GetColonistCountFromColonyPercentage node, Slate slate)
        {
            // 更换继承人任务也用这个节点，但输出变量不同。
            return node.storeAs.GetValue(slate) == "colonistsToLendCount";
        }

        internal static int CountEligible(QuestNode_GetColonistCountFromColonyPercentage node, Slate slate)
        {
            float minAge = node.minAge.GetValue(slate).GetValueOrDefault();
            var settings = QuestScaleMod.Settings;
            return PawnsFinder.AllMaps_FreeColonistsSpawned.Count(pawn => !pawn.IsQuestLodger()
                && (!settings.excludeSlaves || !pawn.IsSlave) && pawn.ageTracker.AgeBiologicalYearsFloat >= minAge
                && (!settings.excludeChildren || pawn.DevelopmentalStage.Adult()));
        }
    }

    [HarmonyPatch(typeof(QuestNode_GetColonistCountFromColonyPercentage), "TestRunInt")]
    public static class Patch_PawnLendEligibility
    {
        [HarmonyPostfix]
        public static void Postfix(QuestNode_GetColonistCountFromColonyPercentage __instance, Slate slate, ref bool __result)
        {
            var settings = QuestScaleMod.Settings;
            if (__result && (settings.excludeChildren || settings.excludeSlaves || settings.limitPopulation)
                && Patch_PawnLendCount.IsPawnLend(__instance, slate))
            {
                int population = Patch_PawnLendCount.CountEligible(__instance, slate);
                __result = population >= __instance.mustHaveFreeColonistsAvailableCount.GetValue(slate)
                    && settings.ColonistCap(population) > 0;
            }
        }
    }
}
