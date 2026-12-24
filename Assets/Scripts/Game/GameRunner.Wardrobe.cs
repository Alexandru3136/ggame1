using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private WardrobeScreen wardrobeScreen;

        // The wardrobe: its screen, opened from the collection; the faces follow each color's accessory. And the cats the collection sells and its sets' prizes.
        private void SetUpWardrobe()
        {
            wardrobeScreen = new WardrobeScreen(profile, faces, screens.Toast);
            collectionScreen.OpenWardrobe += () => Open(wardrobeScreen);
            collectionScreen.Bought += breed =>
            {
                analytics.Log(Analytics.BreedBought(breed));
                feedback.Buzz(Haptic.Success, profile);
                Persist();
            };
            collectionScreen.Claimed += rarity =>
            {
                analytics.Log(Analytics.SetPrize(rarity));
                feedback.Buzz(Haptic.Success, profile);
                Dress();
                Persist();
            };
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

        // The cat of a color as it is on the board, in its breed and accessory of now; small, with drawn ears, in a crate.
        private Sprite Head(Coat coat, Mood mood, bool inCrate) =>
            faces.OnBall(coat, profile.Collection.EquippedOn(coat), mood, profile.Wardrobe.WornOn(coat), inCrate);

        // Shows a new accessory on the board: the balls' faces follow on their next frame; the crates' on a rebuild.
        private void Dress()
        {
            board.Reset();
            board.Rebuild(driver.Session);
        }
    }
}
