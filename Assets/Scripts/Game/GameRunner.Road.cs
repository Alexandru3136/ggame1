using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private RoadScreen roadScreen;

        // The cat road: its screen, opened from the level pill, and its prizes; one with a capsule
        // closes the road for the capsule machine, where it is opened.
        private void SetUpRoad()
        {
            roadScreen = new RoadScreen(profile, screens.Toast);
            hud.OpenRoad += () => Open(roadScreen);
            roadScreen.Claimed += (chapter, gift) =>
            {
                analytics.Log(Analytics.ChapterPrize(chapter, gift.Coins));
                feedback.Buzz(Haptic.Success, profile);
                Persist();
                if (Chapters.Capsule(chapter)) Open(capsuleScreen);
            };
        }

        // A won level that ends its chapter says so, after the missions' and paws' messages; its prize waits on the road.
        private void ChapterEnded(int number)
        {
            if (Chapters.Ends(number)) screens.Toast(Texts.ChapterDone(Chapters.Of(number)), 3.5f);
        }
    }
}
