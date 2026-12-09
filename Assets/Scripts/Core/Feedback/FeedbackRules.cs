using System.Collections.Generic;

namespace CatConveyor.Core
{
    /// <summary>A sound the game plays; the combo cue climbs a scale with <see cref="SoundCue.Step"/>.</summary>
    public enum Cue { Click, CrateOpen, Drop, Lid, Combo, Win, Lose }

    /// <summary>
    /// A vibration, from a light tick to the win pattern. The values are fixed: the iOS plugin
    /// (Assets/Plugins/iOS/CatHaptics.mm) receives them as numbers.
    /// </summary>
    public enum Haptic { None = 0, Light = 1, Medium = 2, Heavy = 3, Success = 4 }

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
    /// and the win and loss. Vibrations stay off the frequent events (landing, dropping).
    /// </summary>
    public static class FeedbackRules
    {
        public static IReadOnlyList<SoundCue> Sounds(GameEvent e)
        {
            switch (e.Type)
            {
                case GameEventType.CrateOpened: return new[] { new SoundCue(Cue.CrateOpen) };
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
                case GameEventType.BasketCleared: return e.Combo >= 2 ? Haptic.Medium : Haptic.Light;
                case GameEventType.Won: return Haptic.Success;
                case GameEventType.Lost: return Haptic.Heavy;
                default: return Haptic.None;
            }
        }
    }
}
