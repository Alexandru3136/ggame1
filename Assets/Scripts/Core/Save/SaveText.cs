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
                    return "Salvarea era stricată, așa că am refăcut-o din copia de rezervă.";
                case SaveSource.Lost:
                    return "Salvarea nu s-a putut citi, așa că jocul începe de la capăt. Am păstrat-o deoparte; scrie-ne din Setări.";
                default:
                    return null;
            }
        }
    }
}
