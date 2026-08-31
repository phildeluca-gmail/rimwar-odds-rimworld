using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using RimWarOdds.Compare;
using RimWarOdds.Core;

namespace RimWarOdds.UI
{
    // Patches Verse.Pawn.GetGizmos to hang the Compare strength button off any
    // selected player pawn. Postfix, per CLAUDE.md 4.
    //
    // Every selected pawn produces one of these, which would be a row of
    // identical buttons - groupKey collapses them into one. The action reads
    // the live selection rather than the pawn it came from, so it doesn't
    // matter which of the merged ones you actually clicked.
    [HarmonyPatch(typeof(Pawn), nameof(Pawn.GetGizmos))]
    public static class PawnGizmoPatch
    {
        private const int GroupKey = 0x52574F44; // "RWOD", just needs to be ours

        public static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> gizmos, Pawn __instance)
        {
            foreach (var gizmo in gizmos)
            {
                yield return gizmo;
            }

            if (!RimWarReader.Available)
            {
                yield break;
            }

            if (__instance == null || __instance.Faction != Faction.OfPlayer || !__instance.Spawned)
            {
                yield break;
            }

            // TODO: should this be drafted-only? leaving it on any player pawn
            // for now - you might want to know the odds before you draft
            yield return new Command_Action
            {
                defaultLabel = "Compare strength",
                defaultDesc = "Opens the world view. Hover a Rim War warband or settlement to see how the selected pawns measure up.",
                icon = TexCommand.SquadAttack,
                groupKey = GroupKey,
                action = () =>
                {
                    var selected = Find.Selector.SelectedPawns
                        .Where(p => p != null && p.Faction == Faction.OfPlayer)
                        .ToList();

                    CompareMode.Begin(selected);
                }
            };
        }
    }
}
