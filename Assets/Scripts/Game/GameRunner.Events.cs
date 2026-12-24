using System.Collections.Generic;
using System.Linq;
using CatConveyor.Core;
using CatConveyor.Machine;
using UnityEngine;
using static CatConveyor.Game.Shapes;
using static CatConveyor.Machine.MachineGeometry;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        private const float TextHeight = .5f, ComboZ = -4.2f; // Combos show in the empty floor under the crates.
        private const float CoinsAfter = BasketView.ClearPop + Motion.PopTime * .8f; // Once the happy cats have popped.
        private readonly List<Coat> lastCoats = new List<Coat>(); // The colors dropped in this level, the latest last.
        private readonly Rng streakRng = new Rng((ulong)System.DateTime.Now.Ticks);
        private int streakAtLoss; // The win streak a Continue on the lost card gives back.

        // What each game event does to coins, sounds, tutorials, views and effects.
        private void Apply(GameEvent e)
        {
            var paid = purse.Take(e);
            profile.Wallet.Add(paid);
            feedback.Play(e, profile);
            tutorials.Apply(e);
            CountMissions(e);
            var session = driver.Session;
            switch (e.Type)
            {
                case GameEventType.CrateOpened:
                case GameEventType.CrateRevealed:
                case GameEventType.CrateUnlocked:
                case GameEventType.CrateReleased:
                case GameEventType.CrateThawed:
                case GameEventType.FuseChanged:
                case GameEventType.CrateRecolored:
                case GameEventType.GlassBroken:
                case GameEventType.ClockChanged:
                    board.Rebuild(session);
                    break;
                case GameEventType.CrateWoke:
                    board.Rebuild(session);
                    var woke = BoardView.CrateTop(session, e.Column, session.CrateColumn(e.Column).Count - 1);
                    hud.FloatAt(Texts.Meow, woke + Vector3.up * .5f, view);
                    break;
                case GameEventType.PuppyLeft:
                    hud.FloatAt(Texts.Woof, Shapes.World(driver.SlotPoint(e.Slot), MachineView.BeltTop) + Vector3.up * .8f, view);
                    break;
                case GameEventType.CatDropped:
                    balls.Drop(e.Cat, e.Column, e.Hole);
                    lastCoats.Remove(e.Cat.Coat);
                    lastCoats.Add(e.Cat.Coat);
                    break;
                case GameEventType.BasketChainChanged:
                case GameEventType.BasketUnlocked:
                case GameEventType.BasketBlinked:
                case GameEventType.BasketShifted:
                case GameEventType.BasketWaited:
                    baskets.Rebuild(session);
                    break;
                case GameEventType.BasketMoved:
                    balls.Swap(e.Column, e.Slot);
                    baskets.Rebuild(session);
                    break;
                case GameEventType.BasketCleared:
                    balls.Clear(e.Column, e.Holes);
                    baskets.Rebuild(session, e.Column);
                    Cheer(e);
                    break;
                case GameEventType.Won when OnDaily:
                    DailyWon(paid);
                    break;
                case GameEventType.Lost when OnDaily:
                    DailyLost();
                    break;
                case GameEventType.Won:
                    hud.Paid(paid, WonExtras(), Winners());
                    analytics.Log(Analytics.LevelWin(level.Number, level.Tier, session, continues));
                    profile.Reached = level.Number + 1;
                    ChapterEnded(level.Number);
                    if (profile.Reached == DailyLevel.FirstLevel) screens.Toast(Texts.DailyLevelOpen, 3.5f);
                    Persist();
                    break;
                case GameEventType.Lost:
                    analytics.Log(Analytics.LevelLose(level.Number, level.Tier, session, continues));
                    streakAtLoss = profile.WinStreak; // Saved as ended, so closing the app on the card ends it too;
                    profile.WinStreak = 0;            // a Continue gives it back.
                    Persist();
                    break;
            }
        }

        // A tap on the board opens the crate under it; screens in UI Toolkit take their own taps.
        private void ReadTap()
        {
            if (!Input.GetMouseButtonDown(0)) return; // A touch counts as the mouse.
            idle = 0;
            var at = Input.mousePosition; // Bottom-left origin; the HUD picks from the top-left.
            if (hud.Blocks(new Vector2(at.x, Screen.height - at.y))) return; // HUD taps are not crate taps.
            if (Physics.Raycast(view.ScreenPointToRay(at), out var hit) && hit.collider.TryGetComponent<CrateColumn>(out var crate)) TapCrate(crate.Column);
        }
        // A crate that does not open (asleep, padlocked, or the funnel has no room for its cats) twists and says no.
        private void TapCrate(int column)
        {
            var result = driver.Tap(column);
            feedback.Tapped(result, profile);
            if (result == TapResult.Sleeping || result == TapResult.FunnelFull || result == TapResult.Locked) board.Wobble(driver.Session, column);
        }

        // The won card's lines under the coins: the level's yarn, and the streak's booster if it brought one.
        private string WonExtras()
        {
            var yarn = Texts.YarnWon(profile.Wallet.WinYarn(level.Tier));
            return StreakGift() is string gift ? yarn + "\n" + gift : yarn;
        }

        // Counts the win; every third in a row puts a booster in the inventory. Returns the won card's line for it.
        private string StreakGift()
        {
            profile.WinStreak++;
            if (!(WinStreak.Reward(profile.WinStreak, streakRng) is Booster gift)) return null;
            profile.Boosters.Add(gift);
            return Texts.WinStreakGift(profile.WinStreak, gift);
        }

        // The cats on the won card: the last three colors dropped, the very last in the middle.
        private List<(Coat, string, Accessory)> Winners()
        {
            var coats = lastCoats.Skip(lastCoats.Count - 3).ToList();
            if (coats.Count == 3) (coats[1], coats[2]) = (coats[2], coats[1]);
            return coats.Select(c => (c, profile.Collection.EquippedOn(c), profile.Wardrobe.WornOn(c))).ToList();
        }

        // Where a basket was cleared, the coins it earned; the combo over the empty floor, clear of the belt and its count.
        private void Cheer(GameEvent e)
        {
            var basket = BasketPoint(e.Column, 0);
            hud.CoinsAt(Economy.Reward(e, level.Tier), World(basket, TextHeight), view, CoinsAfter);
            if (e.Combo > 1)
                hud.FloatAt(Texts.Combo(e.Combo), World(new P2(0, ComboZ), TextHeight), view, true, BasketView.ClearPop);
        }
    }
}
