namespace RimWarOdds.Compare
{
    // The ask was "generally how difficult", so words lead and numbers sit
    // under them. Bands from architecture doc section 4.
    public static class Verdict
    {
        public static string Word(float squad, int theirs)
        {
            if (theirs <= 0)
            {
                return "no threat";
            }

            float ratio = squad / theirs;

            if (ratio >= 2.0f) return "easy";
            if (ratio >= 1.2f) return "favourable";
            if (ratio >= 0.8f) return "even";
            if (ratio >= 0.4f) return "risky";
            return "outmatched";
        }
    }
}
