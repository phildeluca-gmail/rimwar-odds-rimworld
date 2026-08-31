using UnityEngine;
using Verse;

namespace RimWarOdds.Core
{
    // Architecture doc section 3 says both weights have to be tunable - the
    // squad formula is partly invented and arguing with a hardcoded number
    // is no fun.
    public class RimWarOddsSettings : ModSettings
    {
        // multiplies the gear term. 1 = the colony's own live silver-to-points
        // rate, straight. Push it down if a rich colony reads too strong.
        public float gearWeight = 1f;

        // how much a wounded pawn is discounted. 0 = injuries ignored,
        // 1 = full SummaryHealthPercent multiplier.
        public float healthWeight = 1f;

        public bool countAnimals = false;
        public bool verboseLogging = false;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref gearWeight, "gearWeight", 1f);
            Scribe_Values.Look(ref healthWeight, "healthWeight", 1f);
            Scribe_Values.Look(ref countAnimals, "countAnimals", false);
            Scribe_Values.Look(ref verboseLogging, "verboseLogging", false);

            // same trap DNBL hit - a saved "on" reads as off until the
            // settings window is opened unless we sync on load too
            Logger.VerboseLogging = verboseLogging;
        }

        public void DoWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label($"Gear weight: {gearWeight:0.00}");
            listing.Label("How much carried and worn gear adds. 1.00 uses your colony's own wealth-to-raid-points rate.");
            gearWeight = listing.Slider(gearWeight, 0f, 3f);

            listing.Gap();
            listing.Label($"Injury weight: {healthWeight:0.00}");
            listing.Label("0 ignores wounds, 1 discounts a hurt pawn by their health percentage.");
            healthWeight = listing.Slider(healthWeight, 0f, 1f);

            listing.Gap();
            listing.CheckboxLabeled("Count selected animals", ref countAnimals,
                "Animals use their own combat power. Off by default - a selected pack of haulers shouldn't read as an army.");

            listing.Gap();
            listing.CheckboxLabeled("Verbose logging", ref verboseLogging,
                "Writes [RimWarOdds] lines. Off unless you're chasing something.");
            Logger.VerboseLogging = verboseLogging;

            listing.End();
        }
    }
}
