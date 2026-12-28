using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace CatConveyor.Core.Tests
{
    public class FeedbackTests
    {
        [Test]
        public void ARealLevelSoundsEveryLandingDropAndBasketAndVibratesOnlyOnBigMoments()
        {
            var events = PlayLevel12();
            Assert.That(events.Last().Type, Is.EqualTo(GameEventType.Won));
            var sounds = events.SelectMany(FeedbackRules.Sounds).ToList();
            int Count(GameEventType t) => events.Count(e => e.Type == t);

            Assert.That(sounds.Count(s => s.Cue == Cue.Click), Is.EqualTo(Count(GameEventType.CatSpawned)));
            Assert.That(sounds.Count(s => s.Cue == Cue.Drop), Is.EqualTo(Count(GameEventType.CatDropped)));
            Assert.That(sounds.Count(s => s.Cue == Cue.Lid), Is.EqualTo(Count(GameEventType.BasketCleared)));
            Assert.That(sounds.Count(s => s.Cue == Cue.CrateOpen), Is.EqualTo(Count(GameEventType.CrateOpened)));
            Assert.That(sounds.Count(s => s.Cue == Cue.Win), Is.EqualTo(1));
            var combos = events.Where(e => e.Type == GameEventType.BasketCleared && e.Combo >= 2).Select(e => e.Combo).ToList();
            Assert.That(combos, Is.Not.Empty, "a greedy player chains baskets");
            Assert.That(sounds.Where(s => s.Cue == Cue.Combo).Select(s => s.Step), Is.EqualTo(combos));

            var buzzing = events.Where(e => FeedbackRules.HapticFor(e) != Haptic.None).Select(e => e.Type).Distinct();
            Assert.That(buzzing, Is.EquivalentTo(new[] { GameEventType.CrateOpened, GameEventType.BasketCleared, GameEventType.Won }));
            Assert.That(FeedbackRules.HapticFor(events.Last()), Is.EqualTo(Haptic.Success));
        }

        [Test]
        public void ALossSoundsAndVibratesHard()
        {
            var lost = new GameEvent(GameEventType.Lost);
            Assert.That(FeedbackRules.Sounds(lost).Select(s => s.Cue), Is.EqualTo(new[] { Cue.Lose }));
            Assert.That(FeedbackRules.HapticFor(lost), Is.EqualTo(Haptic.Heavy));
            Assert.That(FeedbackRules.Sounds(new GameEvent(GameEventType.CrateRevealed, 0)), Is.Empty);
        }

        [TestCase(GameEventType.CrateThawed, Cue.Crack)]
        [TestCase(GameEventType.GlassBroken, Cue.Crack)]
        [TestCase(GameEventType.CrateUnlocked, Cue.Unlock)]
        [TestCase(GameEventType.BasketUnlocked, Cue.Unlock)]
        [TestCase(GameEventType.BeltReversed, Cue.Booster)]
        public void IceGlassLocksAndATurningBeltAreHeard(GameEventType type, Cue cue) =>
            Assert.That(FeedbackRules.Sounds(new GameEvent(type, 0)).Select(s => s.Cue), Is.EqualTo(new[] { cue }));

        [Test]
        public void ThePiecesOfTheBoardSoundLikeWhatTheyAre()
        {
            Cue Of(GameEvent e) => FeedbackRules.Sounds(e).Single().Cue;
            Assert.That(new[] { 2, 1, 0 }.Select(left => Of(new GameEvent(GameEventType.BoxHit, 1, left))), Is.EqualTo(new[] { Cue.Plank, Cue.Plank, Cue.Wood }), "wood, not ice");
            Assert.That(Of(new GameEvent(GameEventType.CrateOpened, 0, sack: true)), Is.EqualTo(Cue.Sack));
            var session = new GameSession(LevelText.Parse(36, "#R_|G", "R R|R G|G|G"), BeltLayout.Default);
            session.TapCrate(0);
            session.TapCrate(1);
            Assert.That(session.DrainEvents().Where(e => e.Type == GameEventType.CrateOpened).Select(e => Of(e)), Is.EqualTo(new[] { Cue.Sack, Cue.CrateOpen }));
        }

        [Test]
        public void EveryCueHasItsClipsAndTheComboAWholeScale()
        {
            var audio = System.IO.Path.Combine(Assets(), "Resources", "Audio");
            foreach (var cue in (Cue[])System.Enum.GetValues(typeof(Cue)))
                Assert.That(System.IO.Directory.GetFiles(System.IO.Path.Combine(audio, cue.ToString()), "*.ogg"),
                    cue == Cue.Combo ? Has.Length.EqualTo(SoundSynth.ComboNotes) : Is.Not.Empty, cue.ToString());
            Assert.That(System.IO.File.Exists(System.IO.Path.Combine(audio, "Music.ogg")), Is.True);
        }

        // The project's Assets folder, from this file's place in it.
        private static string Assets([System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
            System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(here), "..", ".."));

        [Test]
        public void EveryVibrationIsAValidAndroidWaveform()
        {
            foreach (var haptic in ((Haptic[])System.Enum.GetValues(typeof(Haptic))).Where(h => h != Haptic.None))
            {
                var timings = HapticPattern.Timings(haptic);
                var amplitudes = HapticPattern.Amplitudes(haptic);
                Assert.That(amplitudes.Length, Is.EqualTo(timings.Length), haptic.ToString());
                Assert.That(timings.All(t => t >= 0) && timings.Sum() <= 200, Is.True, haptic + ": short");
                Assert.That(amplitudes.All(a => a >= 0 && a <= 255) && amplitudes.Max() > 0, Is.True, haptic.ToString());
            }
            Assert.Throws<System.ArgumentOutOfRangeException>(() => HapticPattern.Timings(Haptic.None));
        }

        [Test]
        public void HapticNumbersMatchTheIosPlugin()
        {
            // CatHaptics.mm switches on these numbers.
            Assert.That(new[] { Haptic.None, Haptic.Light, Haptic.Medium, Haptic.Heavy, Haptic.Success, Haptic.Nope, Haptic.Burst, Haptic.Beat }
                .Select(h => (int)h), Is.EqualTo(new[] { 0, 1, 2, 3, 4, 5, 6, 7 }));
        }

        [Test]
        public void BiggerCombosVibrateHarder()
        {
            Haptic Cleared(int combo) => FeedbackRules.HapticFor(new GameEvent(GameEventType.BasketCleared, 0, combo: combo));
            Assert.That(new[] { 0, 1, 2, 3, 4, 5, 9 }.Select(Cleared), Is.EqualTo(new[]
                { Haptic.Light, Haptic.Light, Haptic.Medium, Haptic.Heavy, Haptic.Heavy, Haptic.Burst, Haptic.Burst }));
        }

        [Test]
        public void OnlyACrateThatDoesNotOpenSaysNo()
        {
            Assert.That(FeedbackRules.HapticFor(TapResult.Sleeping), Is.EqualTo(Haptic.Nope));
            Assert.That(FeedbackRules.HapticFor(TapResult.FunnelFull), Is.EqualTo(Haptic.Nope));
            foreach (var quiet in new[] { TapResult.Opened, TapResult.Empty, TapResult.GameOver })
                Assert.That(FeedbackRules.HapticFor(quiet), Is.EqualTo(Haptic.None), quiet.ToString());
        }

        [Test]
        public void AFullBeltBeatsFasterAsItsLapRunsOutAndStopsAtTheLoss()
        {
            var lap = new GameSession(TestLevels.Level12(), BeltLayout.Default).Belt.SlotCount;
            var beats = Enumerable.Range(-1, lap + 3).Where(t => FeedbackRules.Heartbeat(t, lap)).ToList();
            Assert.That(beats.First(), Is.EqualTo(1), "the first full tick warns at once");
            Assert.That(beats.Last(), Is.LessThan(lap));
            var gaps = beats.Zip(beats.Skip(1), (a, b) => b - a).ToList();
            Assert.That(gaps.First(), Is.EqualTo(4));
            Assert.That(gaps.Last(), Is.EqualTo(2));
            Assert.That(gaps, Is.Ordered.Descending, "never slows down");
        }

        // Level 12 with a greedy player, keeping every event the session produced.
        private static List<GameEvent> PlayLevel12()
        {
            var session = new GameSession(TestLevels.Level12(), BeltLayout.Default);
            var events = new List<GameEvent>();
            for (var tick = 0; tick < 3000 && session.Status == GameStatus.Playing; tick++)
            {
                if (session.PendingCount == 0 && session.Belt.Count + Crate.CatCount <= session.Capacity)
                {
                    var wanted = Enumerable.Range(0, session.BasketColumnCount).Select(session.ActiveBasket)
                        .Where(b => b != null).Select(b => b.Coat).ToList();
                    var crate = Enumerable.Range(0, session.CrateColumnCount)
                        .Where(c => session.FrontCrate(c) != null && !session.FrontCrate(c).Sleepy)
                        .OrderByDescending(c => wanted.Contains(session.FrontCrate(c).Coat)).Cast<int?>().FirstOrDefault() ?? -1;
                    if (crate >= 0) session.TapCrate(crate);
                }
                session.Tick();
                events.AddRange(session.DrainEvents());
            }
            return events;
        }
    }
}
