namespace CatConveyor.Core
{
    /// <summary>
    /// Holds the coins a level earns until it is won: baskets add to the purse, the win pays the
    /// purse plus the win reward. A loss keeps the purse, so a Continue that wins still pays every
    /// basket; leaving or retrying the level drops it with the purse.
    /// </summary>
    public sealed class LevelPurse
    {
        private readonly LevelTier tier;

        public LevelPurse(LevelTier tier) => this.tier = tier;

        /// <summary>Basket coins earned so far and not yet paid.</summary>
        public int Pending { get; private set; }

        /// <summary>The coins to pay for <paramref name="e"/> now: everything on the win, otherwise 0.</summary>
        public int Take(GameEvent e)
        {
            var coins = Economy.Reward(e, tier);
            if (e.Type != GameEventType.Won)
            {
                Pending += coins;
                return 0;
            }
            var paid = Pending + coins;
            Pending = 0;
            return paid;
        }
    }
}
