namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        // Android's back button: the open screen answers it; in play it pauses; an ad keeps it.
        private void Back()
        {
            if (ads.Showing) return;
            if (simulatedStore.Showing) simulatedStore.Answer(false); // The simulated payment sheet: cancel.
            else if (shown != null) shown.Back();
            else Open(new PauseCard());
        }

        private void Show(MetaScreen next)
        {
            shown = next;
            screen = screens.Show(next);
        }
    }
}
