using System.Collections.Generic;
using RimWorld;
using Verse;
using RimWarOdds.Core;

namespace RimWarOdds.Compare
{
    // Turns the selected pawns into a number in the same unit Rim War uses -
    // vanilla raid points.
    //
    // The catch, and the whole reason this class isn't two lines: PawnKindDef
    // Colonist has combatPower 30, flat, and it does NOT move with gear.
    // Checked in Core/Defs/PawnKindDefs_Humanlikes/PawnKinds_Player.xml.
    // A naked colonist and one in marine armour with a charge rifle both
    // score 30. Pirate kinds run 35-65 for scale. So a raw sum of combatPower
    // would say a kitted squad is weaker than the raiders it eats alive.
    //
    // The gear term fixes that without inventing an exchange rate: ask the
    // colony what its own silver is worth in raid points right now.
    //   rate = DefaultThreatPointsNow(map) / PlayerWealthForStoryteller
    // That tracks difficulty, storyteller and adaptation for free.
    //
    // Invented, and said out loud: adding body and gear rather than
    // multiplying, and the health discount. Both are settings.
    public static class SquadStrength
    {
        public static float Of(List<Pawn> pawns, out int counted)
        {
            counted = 0;
            if (pawns == null || pawns.Count == 0)
            {
                return 0f;
            }

            var settings = RimWarOddsMod.Settings;
            float rate = PointsPerSilver(pawns[0].MapHeld);
            float total = 0f;

            foreach (var pawn in pawns)
            {
                if (pawn == null || pawn.Dead)
                {
                    continue;
                }

                if (pawn.RaceProps != null && !pawn.RaceProps.Humanlike && !settings.countAnimals)
                {
                    continue;
                }

                float body = pawn.kindDef?.combatPower ?? 0f;

                // SummaryHealthPercent is 0-1 and already accounts for what's
                // missing as well as what's bleeding
                float health = 1f;
                if (pawn.health?.summaryHealth != null)
                {
                    float pct = pawn.health.summaryHealth.SummaryHealthPercent;
                    health = 1f - (settings.healthWeight * (1f - pct));
                }

                total += (body * health) + (GearValue(pawn) * rate * settings.gearWeight);
                counted++;
            }

            Logger.Message($"squad = {total:0} points over {counted} pawns, rate {rate:0.0000}/silver");
            return total;
        }

        // silver -> raid points, as this colony currently stands
        private static float PointsPerSilver(Map map)
        {
            if (map == null)
            {
                return 0f;
            }

            float wealth = map.PlayerWealthForStoryteller;
            if (wealth < 1f)
            {
                return 0f;
            }

            return StorytellerUtility.DefaultThreatPointsNow(map) / wealth;
        }

        private static float GearValue(Pawn pawn)
        {
            float value = 0f;

            if (pawn.equipment != null)
            {
                foreach (var thing in pawn.equipment.AllEquipmentListForReading)
                {
                    value += thing.MarketValue;
                }
            }

            if (pawn.apparel != null)
            {
                foreach (var apparel in pawn.apparel.WornApparel)
                {
                    value += apparel.MarketValue;
                }
            }

            // inventory left out on purpose. A pawn hauling 300 silver isn't
            // 300 silver stronger, and packing meals shouldn't move the odds.
            return value;
        }
    }
}
