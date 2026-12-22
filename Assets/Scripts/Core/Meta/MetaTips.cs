using System.Collections.Generic;
using System.Linq;

namespace CatConveyor.Core
{
    /// <summary>
    /// The one-time arrows on the meta screens' buttons, during play: the collection once a new breed joined
    /// it, the capsules from the second level on (a level was won) when the coins pay for one, the daily
    /// missions once they open, the cat road (on the level pill) once a chapter's prize waits, and the store the first time a booster would act but must be paid and the coins are short.
    /// </summary>
    public static class MetaTips
    {
        private static readonly int Starters = new Collection().Owned.Count;

        /// <summary>The screen whose button to point at now on level <paramref name="number"/>, or null.</summary>
        public static Tutorial? Due(GameSession session, int number, Wallet wallet, Collection collection, BoosterInventory held,
            ICollection<Tutorial> seen, bool chapterPrize = false)
        {
            if (session.Status != GameStatus.Playing) return null;
            if (!seen.Contains(Tutorial.Collection) && collection.Owned.Count > Starters) return Tutorial.Collection;
            if (!seen.Contains(Tutorial.Capsules) && number >= 2 && wallet.CanAfford(Capsule.Cost)) return Tutorial.Capsules;
            if (!seen.Contains(Tutorial.Missions) && Missions.Open(number)) return Tutorial.Missions;
            if (!seen.Contains(Tutorial.Road) && chapterPrize) return Tutorial.Road;
            if (!seen.Contains(Tutorial.Store) && BoosterInventory.All.Any(b => Short(session, wallet, held, seen, b))) return Tutorial.Store;
            return null;
        }

        // A booster that would act, past its free use, with none held and too few coins: only an ad pays.
        private static bool Short(GameSession session, Wallet wallet, BoosterInventory held, ICollection<Tutorial> seen, Booster booster) =>
            session.CanUse(booster) && seen.Contains(Tutorials.Of(booster)) && held.Count(booster) == 0 &&
            !wallet.CanAfford(Economy.Cost(booster));
    }
}
