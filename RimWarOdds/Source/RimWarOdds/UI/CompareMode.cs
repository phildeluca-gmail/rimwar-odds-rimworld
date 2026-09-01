using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;
using RimWarOdds.Compare;
using RimWarOdds.Core;

namespace RimWarOdds.UI
{
    // The mode the ask describes: "select troops, enter the mode, switch to
    // the world view, and choose a city there".
    //
    // Nothing here changes the game state. Worst case it wastes your time.
    public static class CompareMode
    {
        // worked out once on entry, not per hover - the pawns aren't moving
        // and neither is colony wealth while the world view is up
        private static float squad;
        private static int pawnCount;

        public static void Begin(List<Pawn> pawns)
        {
            squad = SquadStrength.Of(pawns, out pawnCount);

            if (pawnCount == 0)
            {
                Messages.Message("Nothing in the selection counts as a fighter.", MessageTypeDefOf.RejectInput, false);
                return;
            }

            CameraJumper.TryShowWorld();

            Find.WorldTargeter.BeginTargeting(
                OnPicked,
                canTargetTiles: false,
                mouseAttachment: null,
                closeWorldTabWhenFinished: true,
                onUpdate: null,
                extraLabelGetter: Label,
                canSelectTarget: HasData);
        }

        // returning true ends the mode. Picking is the whole interaction -
        // the answer was already on the cursor.
        private static bool OnPicked(GlobalTargetInfo target)
        {
            return HasData(target);
        }

        private static bool HasData(GlobalTargetInfo target)
        {
            return target.HasWorldObject && RimWarReader.Read(target.WorldObject).HasValue;
        }

        private static string Label(GlobalTargetInfo target)
        {
            if (!target.HasWorldObject)
            {
                return null;
            }

            var reading = RimWarReader.Read(target.WorldObject);
            if (!reading.HasValue)
            {
                return "no Rim War data";
            }

            var them = reading.Value;
            string word = Verdict.Word(squad, them.Effective);

            // "can field" for settlements, deliberately. Their points are a
            // spending budget that buys warbands over time, not a garrison
            // standing in the town waiting for you - assault the map and the
            // defenders come from vanilla map gen instead.
            string verb = them.IsSettlement ? "can field" : "fields";

            string theirs = them.Effective == them.Points
                ? $"{them.Points}"
                : $"{them.Effective} of {them.Points}";

            return $"{word}\n{verb} {theirs}  ·  your {pawnCount} pawns of {squad:0} strength";
        }
    }
}
