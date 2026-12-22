using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private WardrobeScreen wardrobeScreen;

        // The wardrobe: its screen, opened from the collection; the faces follow each color's accessory.
        private void SetUpWardrobe()
        {
            wardrobeScreen = new WardrobeScreen(profile, faces, screens.Toast);
            collectionScreen.OpenWardrobe += () => Open(wardrobeScreen);
            wardrobeScreen.Changed += (accessory, bought) =>
            {
                if (bought)
                {
                    analytics.Log(Analytics.AccessoryBought(accessory));
                    feedback.Buzz(Haptic.Success, profile);
                }
                Dress();
                Persist();
            };
        }

        // Shows a new accessory on the board: the balls' faces follow on their next frame; the crates' on a rebuild.
        private void Dress()
        {
            board.Reset();
            board.Rebuild(driver.Session);
        }
    }
}
