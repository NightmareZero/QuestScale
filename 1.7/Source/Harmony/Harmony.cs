using UnityEngine;
using Verse;
using HarmonyLib;
using System.Reflection;

namespace NzQuestScaleMod
{
    public class QuestScaleMod : Mod
    {
        internal static QuestScaleSettings Settings { get; private set; }

        public QuestScaleMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<QuestScaleSettings>();
            var harmony = new Harmony("nightz.questscale");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        public override string SettingsCategory() => "NzQuestScale_Name".Translate();

        public override void DoSettingsWindowContents(Rect inRect) => Settings.Draw(inRect);
    }
}
