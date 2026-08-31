namespace RimWarOdds.Core
{
    // Named Logger, not Log - Verse.Log is in scope in most files here.
    // Same shape as the one in Do Not Be Lazy on purpose.
    public static class Logger
    {
        public static bool VerboseLogging = false;

        private const string Prefix = "[RimWarOdds] ";

        public static void Message(string text)
        {
            if (VerboseLogging)
            {
                Verse.Log.Message(Prefix + text);
            }
        }

        public static void Warning(string text)
        {
            Verse.Log.Warning(Prefix + text);
        }

        public static void Error(string text)
        {
            Verse.Log.Error(Prefix + text);
        }
    }
}
