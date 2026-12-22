namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        // The player picked the other language in Settings: saved, and every word on screen follows it.
        private void Relabel()
        {
            Persist();
            hud.Relabel();
            screens.Relabel();
            foreach (var screen in new MetaScreen[] { storeScreen, capsuleScreen, collectionScreen, settingsScreen, missionsScreen, roadScreen, wardrobeScreen })
                screen.Rebuild();
        }
    }
}
