using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>Clock crates (<see cref="CrateSpec.Clock"/>): a front one counts down as crates open elsewhere, and opens itself at zero.</summary>
    public sealed partial class GameSession
    {
        private readonly List<int> rang = new List<int>();

        /// <summary>The columns whose clock crate opened itself in the last tap, in the order they opened (their cats poured last).</summary>
        public IReadOnlyList<int> Rang => rang;

        // A crate opened in a column counts down the clocks on the other columns' front crates.
        private void CountClocks(int column)
        {
            for (var c = 0; c < crates.Count; c++)
            {
                var clock = FrontCrate(c);
                if (c == column || clock == null || clock.Clock == 0) continue;
                clock.Clock--;
                events.Add(new GameEvent(GameEventType.ClockChanged, c));
            }
        }

        // Opens every front clock crate that ran down, while the funnel has room for its cats; one that waits opens on a later tap.
        private void Ring()
        {
            for (var c = 0; c < crates.Count; c++)
            {
                var crate = FrontCrate(c);
                if (crate == null || !crate.Timed || crate.Clock > 0 || pending.Count + Crate.CatCount > FunnelCapacity) continue;
                Open(c, crate, true);
                rang.Add(c);
                c = -1; // Its opening counted the other clocks down: look again from the left.
            }
        }
    }
}
