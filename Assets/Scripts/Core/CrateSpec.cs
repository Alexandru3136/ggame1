using System;

namespace CatConveyor.Core
{
    public readonly partial struct CrateSpec
    {
        public CrateSpec(Coat coat, bool hidden = false, bool sleepy = false, int locked = 0, bool piled = false, bool tied = false, bool frozen = false,
            int fuse = 0, bool chameleon = false, bool key = false, int twin = 0, bool turn = false, bool glass = false, int portal = 0, Coat? second = null, int clock = 0, Coat? under = null, bool masked = false, bool wall = false,
            Way way = Way.None, bool sack = false, int box = 0, bool gate = false)
        {
            Way = way;
            Sack = sack;
            Box = box;
            Gate = gate;
            Wall = wall;
            Masked = masked;
            Under = under;
            Clock = clock;
            Second = second;
            Portal = portal;
            Glass = glass;
            Turn = turn;
            Twin = twin;
            Key = key;
            Chameleon = chameleon;
            Tied = tied;
            Frozen = frozen;
            Fuse = fuse;
            Coat = coat;
            Hidden = hidden;
            Sleepy = sleepy;
            Lock = locked;
            Piled = piled;
        }

        public Coat Coat { get; }
        public bool Hidden { get; }
        public bool Sleepy { get; }
        /// <summary>A padlock that opens after this many crates are opened elsewhere; 0 for none.</summary>
        public int Lock { get; }
        /// <summary>
        /// Waits in the pile behind its column, unseen: each crate opened in the column brings the next one
        /// out of the pile, at the back. A piled crate has nothing else on it.
        /// </summary>
        public bool Piled { get; }
        /// <summary>A front crate tied to the front crate of the column to its right: a tap on either opens both.</summary>
        public bool Tied { get; }
        /// <summary>Under ice: the first tap at the front cracks it, the next opens the crate. A frozen crate has nothing else on it.</summary>
        public bool Frozen { get; }
        /// <summary>
        /// A lit fuse of this many steps on a front crate: each crate opened elsewhere while it is at the front burns one,
        /// and the level is lost if it burns down before the crate opens; 0 for none. A fuse crate has nothing else on it.
        /// </summary>
        public int Fuse { get; }
        /// <summary>
        /// A front crate whose color moves on: each crate opened anywhere passes the colors of the front chameleon crates
        /// one column down, so each takes the color of the next one, a column up (the last the first's). A chameleon crate
        /// has nothing else on it.
        /// </summary>
        public bool Chameleon { get; }
        /// <summary>A key among its cats: opening it unlocks a locked basket (<see cref="Basket.Locked"/>). In sight, with nothing else on it.</summary>
        public bool Key { get; }
        /// <summary>
        /// The pair it belongs to, 1 to 9, with another twin crate in another column: when one opens at the front, the other
        /// opens too, wherever it is in its column. 0 for none. In sight, with nothing else on it.
        /// </summary>
        public int Twin { get; }
        /// <summary>A turn sign: opening it turns the belt the other way round (<see cref="Belt.Reversed"/>). In sight, with nothing else on it.</summary>
        public bool Turn { get; }
        /// <summary>
        /// Under glass: a tap on it does nothing; a crate opened in a column next to it breaks the glass while it is at the
        /// front, and so does running out of crates next to it. In sight, with nothing else on it.
        /// </summary>
        public bool Glass { get; }
        /// <summary>
        /// A portal to a column, counted from 1: opening it at the front opens that column's front crate too, whatever holds
        /// it shut (GameSession.PortalAt). 0 for none. In sight, with nothing else on it.
        /// </summary>
        public int Portal { get; }
        /// <summary>
        /// A two-color crate's second color, for the last row of its cats (<see cref="Crate.TwoColorCount"/> of them, the row
        /// nearest the funnel); null for a crate of one color. In sight, with nothing else on it.
        /// </summary>
        public Coat? Second { get; }
        /// <summary>
        /// A clock of this many crates: each crate opened elsewhere while it is at the front counts one down, and at zero it
        /// opens itself as soon as the funnel has room (GameSession.Ring). 0 for none. In sight, with nothing else on it.
        /// </summary>
        public int Clock { get; }
        /// <summary>
        /// The color of a two-layer crate's lower layer: the first tap pours the nine cats on top and leaves the crate in its
        /// place with nine of this color, for the next tap. Null for a crate of one layer. In sight, with nothing else on it.
        /// </summary>
        public Coat? Under { get; }
        /// <summary>Its cats wear masks: their color shows only once they are on the belt (<see cref="Cat.Masked"/>). Nothing else on it.</summary>
        public bool Masked { get; }
        /// <summary>No crate and no place at all: a gap in the board's shape, which nothing comes out through.</summary>
        public bool Wall { get; }
        /// <summary>
        /// An arrow on its lid: it comes out only once the place the arrow points at is empty, whatever else is empty around
        /// it, the front row included. <see cref="Core.Way.None"/> for none. Nothing else on it.
        /// </summary>
        public Way Way { get; }
        /// <summary>In a sack: its color shows only when a tap opens it. Nothing else on it.</summary>
        public bool Sack { get; }
        /// <summary>
        /// The wooden crate it lies under, 1 to 9, with the three others of a square of two by two: none of them comes out
        /// until <see cref="GameSession.BoxHits"/> crates opened beside the wood. 0 for none. Nothing else on it.
        /// </summary>
        public int Box { get; }
        /// <summary>
        /// Half of a gate, two places wide: a gap in the board (<see cref="Wall"/>) through which every cat of the crates
        /// further back in its column comes out twice.
        /// </summary>
        public bool Gate { get; }

        /// <summary>
        /// Parses "R", "R?" (hidden), "R*" (sleepy), "R3" (locked for 3 crates) "R+" (piled), "R~" (tied to the next column's
        /// front crate), "R#" (frozen), "R!5" (a fuse of 5), "R@" (a chameleon) "R%" (a key) "R&1" (a twin of pair 1) "R/" (a turn sign) "R$" (under glass) "R>3" (a portal to column 3) or "R:G" (two colors, red with a row of green) or "R^4" (a clock of 4) or "R=G" (two layers, red over green) or "R-" (masked cats), "." (a gap in the board), and the pieces of the board (<see cref="PieceSign"/>).
        /// </summary>
        public static CrateSpec Parse(string token)
        {
            if (token == ".") return new CrateSpec(default, wall: true);
            if (TryParsePiece(token, out var piece)) return piece;
            if (token != null && token.Length == 3 && token[1] == '!' && token[2] >= '1' && token[2] <= '9')
                return new CrateSpec(CoatCodes.Parse(token[0]), fuse: token[2] - '0');
            if (token != null && token.Length == 3 && token[1] == '^' && token[2] >= '1' && token[2] <= '9')
                return new CrateSpec(CoatCodes.Parse(token[0]), clock: token[2] - '0');
            if (token != null && token.Length == 3 && token[1] == '=')
                return new CrateSpec(CoatCodes.Parse(token[0]), under: CoatCodes.Parse(token[2]));
            if (token != null && token.Length == 3 && token[1] == ':')
                return new CrateSpec(CoatCodes.Parse(token[0]), second: CoatCodes.Parse(token[2]));
            if (token != null && token.Length == 3 && token[1] == '>' && token[2] >= '1' && token[2] <= '9')
                return new CrateSpec(CoatCodes.Parse(token[0]), portal: token[2] - '0');
            if (token != null && token.Length == 3 && token[1] == '&' && token[2] >= '1' && token[2] <= '9')
                return new CrateSpec(CoatCodes.Parse(token[0]), twin: token[2] - '0');
            if (string.IsNullOrEmpty(token) || token.Length > 2)
                throw new FormatException($"Invalid crate token '{token}'.");
            var coat = CoatCodes.Parse(token[0]);
            var modifier = token.Length == 2 ? token[1] : ' ';
            var locked = modifier >= '1' && modifier <= '9' ? modifier - '0' : 0;
            if (modifier != ' ' && modifier != '?' && modifier != '*' && modifier != '+' && modifier != '~' && modifier != '#' && modifier != '@' && modifier != '%'
                && modifier != '/' && modifier != '$' && modifier != '-' && locked == 0)
                throw new FormatException($"Invalid crate modifier in '{token}'.");
            return new CrateSpec(coat, modifier == '?', modifier == '*', locked, modifier == '+', modifier == '~', modifier == '#', chameleon: modifier == '@', key: modifier == '%', turn: modifier == '/', glass: modifier == '$', masked: modifier == '-');
        }
    }
}
