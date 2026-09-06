namespace RimWarOdds.Core
{
    // Named Logger, not Log - Verse.Log is in scope in most files here.
    // Same shape as the one in Do Not Be Lazy on purpose.
    //
    // **Changed 2026-09-06: Message no longer touches Verse.Log.** It writes to
    // RimWarOdds.log instead - see Core/LogFile. `Verse.Log` disables Unity's
    // logger outright at 1000 messages, which silences the whole game and not
    // just the mod that spent the budget. Ordered the same day - "each mod
    // should have a log."
    public static class Logger
    {
        public static bool VerboseLogging = false;

        private const string Prefix = "[RimWarOdds] ";

        public static void Message(string text)
        {
            if (!VerboseLogging)
            {
                return;
            }

            if (LogFile.Available)
            {
                LogFile.Write("MSG ", text);
                return;
            }

            // The file could not be opened. Better to spend the cap than to
            // hand back an empty verbose session.
            Verse.Log.Message(Prefix + text);
        }

        // Warnings and errors go BOTH places: the file, so this mod's log is
        // complete on its own, and Verse.Log, because a broken mod has to be
        // visible in-game.
        public static void Warning(string text)
        {
            LogFile.Write("WARN", text);
            Verse.Log.Warning(Prefix + text);
        }

        public static void Error(string text)
        {
            LogFile.Write("ERR ", text);
            Verse.Log.Error(Prefix + text);
        }
    }
}
