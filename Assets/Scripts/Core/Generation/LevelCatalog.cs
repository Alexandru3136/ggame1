using System;

namespace CatConveyor.Core
{
    public readonly struct CatalogLevel
    {
        public CatalogLevel(int number, LevelTier tier, LevelData data, double winRate, int attempt)
        {
            Number = number;
            Tier = tier;
            Data = data;
            WinRate = winRate;
            Attempt = attempt;
        }

        public int Number { get; }
        public LevelTier Tier { get; }
        public LevelData Data { get; }
        /// <summary>Casual-bot win rate measured when the level was picked.</summary>
        public double WinRate { get; }
        /// <summary>Generator attempt that was kept; -1 for a handcrafted level.</summary>
        public int Attempt { get; }
    }

    /// <summary>
    /// Every level by number: the handcrafted ones first, then generated ones without end. A generated
    /// level is the first seed attempt whose casual-bot win rate lands near the middle of its tier's band,
    /// confirmed over as many games again (else the closest one), among those the noise-free bot also wins at least once, so a kept level is
    /// both proved solvable and winnable by careful play rather than only by luck.
    /// </summary>
    public static class LevelCatalog
    {
        public const int Attempts = 24, Games = 50, SkilledGames = 10;
        /// <summary>The share of careful games a level with pieces of the board (<see cref="LevelPieces"/>) should win at least.</summary>
        public const double LeastSkilled = .6;
        public const double CasualNoise = 0.35, SelectionMargin = 0.25;

        public static CatalogLevel Get(int number)
        {
            if (number < 1) throw new ArgumentOutOfRangeException(nameof(number));
            if (number <= HandcraftedLevels.Count)
                return new CatalogLevel(number, DifficultyCurve.TierOf(number), HandcraftedLevels.Get(number), double.NaN, -1);
            return Generate(number);
        }

        /// <summary>
        /// Never fails: if no attempt at the level's own tier was ever won, it steps one tier down at a
        /// time (super hard, hard, normal, relief; see <see cref="DifficultyCurve.Easier"/>) with fresh
        /// seeds, so a spike stays as hard as it can, and as a last resort takes a handcrafted level
        /// (all of which are known to be solvable).
        /// </summary>
        public static CatalogLevel Generate(int number) => Generate(number, number);

        /// <summary>Level <paramref name="number"/>'s seeds with the tier and pattern of level <paramref name="like"/> (<see cref="DailyLevel"/>).</summary>
        public static CatalogLevel Generate(int number, int like)
        {
            var tier = DifficultyCurve.TierOf(like);
            for (var step = 0; ; step++)
            {
                var level = TryGenerate(number, DifficultyCurve.For(like, tier), step * Attempts);
                if (level != null) return level.Value;
                if (tier == LevelTier.Relief) break;
                tier = DifficultyCurve.Easier(tier);
            }
            return new CatalogLevel(number, LevelTier.Relief, HandcraftedLevels.Get((number - 1) % HandcraftedLevels.Count + 1), double.NaN, -1);
        }

        /// <summary>
        /// Tries <see cref="Attempts"/> seeds from <paramref name="firstAttempt"/> and keeps the first whose
        /// win rate lands in <see cref="SelectionBand"/>, else the closest; null if none was won by both bots.
        /// </summary>
        public static CatalogLevel? TryGenerate(int number, LevelParams p, int firstAttempt)
        {
            var (min, max) = SelectionBand(p);
            CatalogLevel? best = null;
            var bestDistance = double.MaxValue;
            for (var attempt = firstAttempt; attempt < firstAttempt + Attempts; attempt++)
            {
                var data = LevelGenerator.Generate(p, Rng.Seed(number, attempt));
                var rate = LevelBot.WinRate(data, BeltLayout.Default, Games, CasualNoise, Rng.Seed(number, attempt) + 1);
                if (rate <= 0) continue;
                double Distance() => rate < min ? min - rate : rate > max ? rate - max : 0;
                var distance = Distance();
                if (distance == 0) // A rate in band could be luck: it stays only if as many games again keep the average in band.
                {
                    rate = (rate + LevelBot.WinRate(data, BeltLayout.Default, Games, CasualNoise, Rng.Seed(number, attempt) + 3)) / 2;
                    distance = Distance();
                }
                if (distance >= bestDistance) continue;
                var skilled = Skilled(data, Rng.Seed(number, attempt) + 2);
                if (skilled <= 0) continue;
                if (p.HasPieces) distance += Math.Max(0, LeastSkilled - skilled); // Not one that only a plan many taps long wins.
                if (distance < bestDistance)
                {
                    best = new CatalogLevel(number, p.Tier, data, rate, attempt);
                    bestDistance = distance;
                }
                if (distance == 0) break;
            }
            return best;
        }

        // A level that only luck can win feels unfair to a careful player: the noise-free bot must win at least once.
        private static double Skilled(LevelData data, ulong seed) => LevelBot.WinRate(data, BeltLayout.Default, SkilledGames, 0, seed);

        /// <summary>
        /// The tier band shrunk by a quarter of its width on each side (an upper bound of 1 stays):
        /// a rate measured over 50 games is noisy, so picking near the middle keeps the level in band
        /// when real play re-measures it.
        /// </summary>
        public static (double Min, double Max) SelectionBand(LevelParams p)
        {
            var margin = SelectionMargin * (p.MaxWin - p.MinWin);
            return (p.MinWin + margin, p.MaxWin >= 1 ? 1 : p.MaxWin - margin);
        }
    }
}
