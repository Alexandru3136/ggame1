using System;
using System.Threading.Tasks;

namespace CatConveyor.Core
{
    /// <summary>
    /// Builds levels off the main thread, so "Next" finds the next level ready instead of freezing
    /// while the bots pick it (up to hundreds of ms on a slow phone). Taking a level starts the one
    /// after it; a retry takes the level it already holds. <see cref="LevelCatalog"/> is pure, so it is
    /// safe on a worker thread.
    /// </summary>
    public sealed class LevelPrefetch
    {
        private readonly Func<int, CatalogLevel> build;
        private int currentNumber, nextNumber;
        private CatalogLevel current;
        private Task<CatalogLevel> next;

        public LevelPrefetch() : this(LevelCatalog.Get)
        {
        }

        /// <param name="build">Makes a level by number; <see cref="LevelCatalog.Get"/> in the game.</param>
        public LevelPrefetch(Func<int, CatalogLevel> build) => this.build = build;

        /// <summary>Starts building <paramref name="number"/> in the background, unless it is held or on its way.</summary>
        public void Warm(int number)
        {
            if (number == currentNumber || (next != null && number == nextNumber)) return;
            nextNumber = number;
            next = Task.Run(() => build(number));
        }

        /// <summary>True when <paramref name="number"/> can be taken without waiting.</summary>
        public bool Ready(int number) =>
            number == currentNumber || (next != null && number == nextNumber && next.IsCompleted);

        /// <summary>
        /// Level <paramref name="number"/>: the one held, the one built ahead (waiting for it if it is
        /// not done yet), or one built now; then the level after it starts in the background.
        /// </summary>
        public CatalogLevel Take(int number)
        {
            if (number != currentNumber)
            {
                current = next != null && number == nextNumber ? Finish(next, number) : build(number);
                currentNumber = number;
                if (number == nextNumber) next = null;
            }
            Warm(number + 1);
            return current;
        }

        // A background build that failed is built again here, so its error shows on the main thread.
        private CatalogLevel Finish(Task<CatalogLevel> task, int number)
        {
            try
            {
                return task.GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                return build(number);
            }
        }
    }
}
