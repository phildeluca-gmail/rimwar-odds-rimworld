using HarmonyLib;
using UnityEngine;
using Verse;

namespace RimWarOdds.Core
{
    // Mod entry point. RimWorld builds one of these per load and hands it the
    // ModContentPack. Applies the one Harmony patch and hosts the settings.
    public class RimWarOddsMod : Mod
    {
        public const string HarmonyId = "phildeluca.rimwarodds";

        public static RimWarOddsSettings Settings;

        public RimWarOddsMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<RimWarOddsSettings>();

            var harmony = new Harmony(HarmonyId);
            harmony.PatchAll();

            // probe once here rather than per-frame in the gizmo patch
            Compare.RimWarReader.Resolve();
            // LOCKED (rwo H1) - passed 5x in play 2026-10-10; do not change without the user's explicit order.
            Logger.Message(Compare.RimWarReader.Available
                ? "Rim War found, Compare strength is live."
                : "Rim War not found - Compare strength stays hidden.");
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Settings.DoWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "Ketjak's RimWar Odds";
        }
    }
}
