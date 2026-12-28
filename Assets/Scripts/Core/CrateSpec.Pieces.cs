using System;

namespace CatConveyor.Core
{
    /// <summary>The pieces of the board that change how it opens: arrows, wooden crates, sacks and gates.</summary>
    public readonly partial struct CrateSpec
    {
        /// <summary>The same crate under wooden crate <paramref name="box"/>; whatever else was on it is gone.</summary>
        internal static CrateSpec Boxed(Coat coat, int box) => new CrateSpec(coat, box: box);

        private const string Ways = " v^<>"; // As the arrow is written, in the order of Way.

        // "Rv", "R^", "R<", "R>" (arrows to the front, the back, the column before and the next), "R_" (a sack), "R[1" (under wooden crate 1), "x" (a gate).
        private static bool TryParsePiece(string token, out CrateSpec spec)
        {
            spec = default;
            if (token == "x") spec = new CrateSpec(default, wall: true, gate: true);
            else if (token == null || token.Length < 2) return false;
            else if (token.Length == 2 && token[1] == '_') spec = new CrateSpec(CoatCodes.Parse(token[0]), sack: true);
            else if (token.Length == 2 && Ways.IndexOf(token[1]) > 0) spec = new CrateSpec(CoatCodes.Parse(token[0]), way: (Way)Ways.IndexOf(token[1]));
            else if (token.Length == 3 && token[1] == '[' && token[2] >= '1' && token[2] <= '9') spec = new CrateSpec(CoatCodes.Parse(token[0]), box: token[2] - '0');
            else return false;
            return true;
        }

        /// <summary>The sign of a piece after its color, as <see cref="Parse"/> reads it; null for a crate that is none.</summary>
        internal string PieceSign => Way != Way.None ? Ways[(int)Way].ToString() : Sack ? "_" : Box > 0 ? "[" + Box : null;

        /// <summary>Whether it is an arrow, a sack or under a wooden crate.</summary>
        public bool Piece => Way != Way.None || Sack || Box > 0;
    }
}
