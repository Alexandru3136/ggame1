namespace CatConveyor.Core
{
    /// <summary>What the player is told when the save was not read as it was left.</summary>
    public static class SaveText
    {
        /// <summary>A toast for a save that came from a backup or was lost; null when all is well.</summary>
        public static string Restored(SaveSource from)
        {
            switch (from)
            {
                case SaveSource.Backup:
                case SaveSource.Unfinished:
                    return Texts.SaveFromBackup;
                case SaveSource.Lost:
                    return Texts.SaveLost;
                default:
                    return null;
            }
        }
    }
}
