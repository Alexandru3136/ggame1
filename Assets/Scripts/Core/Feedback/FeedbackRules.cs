using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>A sound the game plays; the combo cue climbs a scale with <see cref="SoundCue.Step"/>.</summary>
    public enum Cue { Click, CrateOpen, Drop, Lid, Combo, Win, Lose, Crack, Knock, Button, Nope, Booster, Reward, Unlock, Beat, Plank, Wood, Sack, Gate }

    /// <summary>
    /// A vibration, from a light tick to the win pattern: <see cref="Nope"/> is a refused tap, <see cref="Burst"/>
    /// a big combo and <see cref="Beat"/> the heartbeat of a full belt. The values are fixed: the iOS plugin
    /// (Assets/Plugins/iOS/CatHaptics.mm) receives them as numbers.
    /// </summary>
    public enum Haptic { None = 0, Light = 1, Medium = 2, Heavy = 3, Success = 4, Nope = 5, Burst = 6, Beat = 7 }

    public readonly struct SoundCue
    {
        public SoundCue(Cue cue, int step = 0)
        {
            Cue = cue;
            Step = step;
        }

        public Cue Cue { get; }
        /// <summary>The combo for <see cref="Cue.Combo"/>, else 0.</summary>
        public int Step { get; }
    }

    /// <summary>
    /// Which sounds and vibration each game event makes: a click when a ball lands on the belt, a
    /// plop when it drops into a basket, a lid when a basket fills (plus a rising note from combo 2),
    /// ice and glass breaking, a lock opening, and the win and loss. Vibrations stay off the frequent events (landing, dropping) and grow with the combo;
    /// a crate that does not open says no, and a full belt beats faster as its lap runs out.
    /// </summary>
    public static class FeedbackRules
    {
        public static IReadOnlyList<SoundCue> Sounds(GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.CrateOpened: return new[] { new SoundCue(e.Sack ? Cue.Sack : Cue.CrateOpen) };
                case GameEventType.CrateThawed:
                case GameEventType.GlassBroken: return new[] { new SoundCue(Cue.Crack) };
                case GameEventType.BoxHit: return new[] { new SoundCue(e.Slot == 0 ? Cue.Wood : Cue.Plank) }; // A plank off, or the wood in pieces.
                case GameEventType.CrateUnlocked:
                case GameEventType.BasketUnlocked: return new[] { new SoundCue(Cue.Unlock) };
                case GameEventType.BeltReversed: return new[] { new SoundCue(Cue.Booster) }; // The rush of the belt turning.
                case GameEventType.CatSpawned: return new[] { new SoundCue(Cue.Click) };
                case GameEventType.CatDropped: return new[] { new SoundCue(Cue.Drop) };
                case GameEventType.BasketCleared:
                    return e.Combo >= 2 ? new[] { new SoundCue(Cue.Lid), new SoundCue(Cue.Combo, e.Combo) } : new[] { new SoundCue(Cue.Lid) };
                case GameEventType.Won: return new[] { new SoundCue(Cue.Win) };
                case GameEventType.Lost: return new[] { new SoundCue(Cue.Lose) };
                default: return new SoundCue[0];
            }
        }

        public static Haptic HapticFor(GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.CrateOpened: return Haptic.Light;
                case GameEventType.CrateThawed: return Haptic.Light;
                case GameEventType.BoxHit: return e.Slot == 0 ? Haptic.Medium : Haptic.Light;
                case GameEventType.BasketCleared: return Combo(e.Combo);
                case GameEventType.Won: return Haptic.Success;
                case GameEventType.Lost: return Haptic.Heavy;
                default: return Haptic.None;
            }
        }

        /// <summary>A tap on a crate that does not open (asleep, or no room in the funnel) says no.</summary>
        public static Haptic HapticFor(TapResult result) =>
            result == TapResult.Blocked || result == TapResult.Sleeping || result == TapResult.FunnelFull || result == TapResult.Locked ? Haptic.Nope : Haptic.None;

        /// <summary>
        /// Whether a full belt beats after <paramref name="ticks"/> ticks without a drop: every 4 ticks in the
        /// first half of the <paramref name="lap"/>, every 2 in the second, none at the loss itself.
        /// </summary>
        public static bool Heartbeat(int ticks, int lap)
        {
            if (ticks <= 0 || ticks >= lap) return false;
            var every = lap - ticks > lap / 2 ? 4 : 2;
            return (ticks - 1) % every == 0;
        }

        private static Haptic Combo(int combo) =>
            combo >= 5 ? Haptic.Burst : combo >= 3 ? Haptic.Heavy : combo == 2 ? Haptic.Medium : Haptic.Light;
    }
}
