namespace CatConveyor.Core
{
    /// <summary>Runtime crate on the board. Created from a <see cref="CrateSpec"/>.</summary>
    public sealed class Crate
    {
        public const int CatCount = 9;
        /// <summary>The cats of a two-color crate in its second color: its last row, the one nearest the funnel.</summary>
        public const int TwoColorCount = 3;

        public Crate(CrateSpec spec)
        {
            Coat = spec.Coat;
            Hidden = spec.Hidden;
            Sleepy = spec.Sleepy;
            Lock = spec.Lock;
            Frozen = spec.Frozen;
            Fuse = spec.Fuse;
            Chameleon = spec.Chameleon;
            Key = spec.Key;
            Twin = spec.Twin;
            Turn = spec.Turn;
            Glass = spec.Glass;
            Portal = spec.Portal;
            Second = spec.Second;
            Clock = spec.Clock;
            Under = spec.Under;
            Masked = spec.Masked;
            Way = spec.Way;
            Sack = spec.Sack;
            Timed = spec.Clock > 0;
            Special = spec.Sleepy || spec.Lock > 0 || spec.Frozen || spec.Fuse > 0 || spec.Chameleon || spec.Key || spec.Twin > 0 || spec.Turn || spec.Glass
                || spec.Portal > 0 || spec.Second != null || spec.Clock > 0 || spec.Under != null || spec.Masked || spec.Piece;
        }

        /// <summary>Born sleepy, padlocked, frozen, with a fuse, a chameleon, a key, a twin, a turn sign, glass, a portal, two colors, a clock, two layers, masked cats, an arrow, a sack or wood over it, whatever it is now; a tie is told when it opens.</summary>
        public bool Special { get; }

        /// <summary>The color of its cats; a chameleon crate's moves on as crates open (<see cref="CrateSpec.Chameleon"/>).</summary>
        public Coat Coat { get; internal set; }
        public bool Chameleon { get; }
        /// <summary>Opening it unlocks the locked basket nearest the front (GameSession.Unlock).</summary>
        public bool Key { get; }
        /// <summary>Its pair of twin crates (<see cref="CrateSpec.Twin"/>), 0 for none: opening one opens the other (GameSession.TwinOf).</summary>
        public int Twin { get; }
        /// <summary>A turn sign (<see cref="CrateSpec.Turn"/>): opening it turns the belt the other way round.</summary>
        public bool Turn { get; }
        public bool Hidden { get; internal set; }
        public bool Sleepy { get; internal set; }
        /// <summary>Crates still to open elsewhere before this one opens; 0 when it is not locked.</summary>
        public int Lock { get; internal set; }
        /// <summary>The front crate in the next column this one is tied to: a tap opens both. Null when not tied.</summary>
        public Crate Tie { get; internal set; }
        /// <summary>Under ice: a tap at the front cracks it (<see cref="TapResult.Cracked"/>) and the next one opens the crate.</summary>
        public bool Frozen { get; internal set; }
        /// <summary>Steps left on a lit fuse: each crate opened elsewhere while this one is at the front burns one. 0 when none.</summary>
        public int Fuse { get; internal set; }
        /// <summary>Under glass (<see cref="CrateSpec.Glass"/>): a tap does nothing until a crate opens in a column next to it.</summary>
        public bool Glass { get; internal set; }
        /// <summary>The column, from 1, whose front crate opens with this one (<see cref="CrateSpec.Portal"/>); 0 for none.</summary>
        public int Portal { get; }
        /// <summary>A two-color crate's second color (<see cref="CrateSpec.Second"/>); null for one color.</summary>
        public Coat? Second { get; }
        /// <summary>Crates still to open elsewhere before a clock crate opens itself (<see cref="CrateSpec.Clock"/>); 0 once it ran down.</summary>
        public int Clock { get; internal set; }
        /// <summary>Born with a clock (<see cref="CrateSpec.Clock"/>), run down or not.</summary>
        public bool Timed { get; }

        /// <summary>The color of the layer under its cats (<see cref="CrateSpec.Under"/>); null once it is on top, or for one layer.</summary>
        public Coat? Under { get; internal set; }

        /// <summary>Its cats hide their color until they are on the belt (<see cref="CrateSpec.Masked"/>); the player sees none on the crate.</summary>
        public bool Masked { get; }

        /// <summary>Where the arrow on its lid points (<see cref="CrateSpec.Way"/>).</summary>
        public Way Way { get; }
        /// <summary>In a sack (<see cref="CrateSpec.Sack"/>): the player does not see its color.</summary>
        public bool Sack { get; }
        /// <summary>Behind a gate of its column (<see cref="CrateSpec.Gate"/>): each of its cats comes out twice.</summary>
        public bool Twice { get; internal set; }
        /// <summary>The cats a tap on it lets out.</summary>
        public int Cats => Twice ? 2 * CatCount : CatCount;

        /// <summary>The color of cat <paramref name="i"/> of the crate, counted row by row from the back (as it pours).</summary>
        public Coat CoatAt(int i) => Second != null && i >= CatCount - TwoColorCount ? Second.Value : Coat;

        /// <summary>Whether any of its cats is of that color.</summary>
        public bool Has(Coat coat) => Coat == coat || Second == coat || Under == coat;
    }
}
