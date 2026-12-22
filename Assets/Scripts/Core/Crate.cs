namespace CatConveyor.Core
{
    /// <summary>Runtime crate on the board. Created from a <see cref="CrateSpec"/>.</summary>
    public sealed class Crate
    {
        public const int CatCount = 9;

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
            Special = spec.Sleepy || spec.Lock > 0 || spec.Frozen || spec.Fuse > 0 || spec.Chameleon || spec.Key || spec.Twin > 0 || spec.Turn || spec.Glass
                || spec.Portal > 0;
        }

        /// <summary>Born sleepy, padlocked, frozen, with a fuse, a chameleon, a key, a twin, a turn sign, glass or a portal, whatever it is now; a tie is told when it opens.</summary>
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
    }
}
