using CatConveyor.Core;

namespace CatConveyor.LevelAudit
{
    /// <summary>One audited level: the catalog's choice plus the audit's own re-measured win rates.</summary>
    public sealed class AuditRow
    {
        public AuditRow(CatalogLevel level, double fresh, double skilled, double ms)
        {
            Number = level.Number;
            Tier = level.Tier;
            Params = DifficultyCurve.For(level.Number, level.Tier);
            Selected = level.WinRate;
            Attempt = level.Attempt;
            Fresh = fresh;
            Skilled = skilled;
            Ms = ms;
            Text = LevelChecks.Text(level.Data);
        }

        public int Number { get; }
        public LevelTier Tier { get; }
        /// <summary>The params of the tier the level was built with, which differs from the curve's after a fallback.</summary>
        public LevelParams Params { get; }
        /// <summary>The casual-bot rate the catalog selected the level by; NaN for handcrafted levels.</summary>
        public double Selected { get; }
        public int Attempt { get; }
        /// <summary>Casual-bot win rate re-measured over the audit's games with a fresh seed.</summary>
        public double Fresh { get; }
        /// <summary>Noise-free bot win rate.</summary>
        public double Skilled { get; }
        /// <summary>Time to generate the level.</summary>
        public double Ms { get; }
        public string Text { get; }

        public bool Handcrafted => Number <= HandcraftedLevels.Count;
        public bool FellBack => !Handcrafted && Tier != DifficultyCurve.TierOf(Number);
        public bool InBand => Handcrafted || double.IsNaN(Selected) || (Selected >= Params.MinWin && Selected <= Params.MaxWin);
    }
}
