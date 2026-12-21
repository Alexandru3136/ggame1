using CatConveyor.Core;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        // The color-blind symbols follow the Settings switch: the crates and baskets are built again with
        // or without them, and the balls pick the change up on their next frame. Reduce motion applies
        // from the next animation on; the text size on every screen shown at once.
        private void ApplyMarks()
        {
            Motion.Calm = profile.CalmMotion ?? SystemMotion.Reduced();
            var text = TextSize.Factor(profile.LargeText, SystemText.Scale());
            if (text != BodyLabel.Factor)
            {
                BodyLabel.Factor = text;
                UnityEngine.Debug.Log("Text size x" + text.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture));
            }
            if (CoatMarkSprites.On == profile.ColorMarks) return;
            CoatMarkSprites.On = profile.ColorMarks;
            if (driver == null) return; // Before the first level: it is built with them.
            board.Reset();
            board.Rebuild(driver.Session);
            baskets.Reset();
            baskets.Rebuild(driver.Session);
        }
    }
}
