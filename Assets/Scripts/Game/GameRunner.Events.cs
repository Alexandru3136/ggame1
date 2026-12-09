using CatConveyor.Core;
using UnityEngine;

namespace CatConveyor.Game
{
    public sealed partial class GameRunner
    {
        // What each game event does to coins, sounds, tutorials and views.
        private void Apply(GameEvent e)
        {
            profile.Wallet.Add(purse.Take(e));
            feedback.Play(e, profile);
            tutorials.Apply(e);
            var session = driver.Session;
            switch (e.Type)
            {
                case GameEventType.CrateOpened:
                case GameEventType.CrateRevealed:
                case GameEventType.CrateWoke:
                    board.Rebuild(session);
                    break;
                case GameEventType.CatDropped:
                    balls.Drop(e.Cat, e.Column);
                    break;
                case GameEventType.BasketCleared:
                    balls.Clear(e.Column);
                    baskets.Rebuild(session, e.Column);
                    break;
                case GameEventType.Won:
                    analytics.Log(Analytics.LevelWin(level.Number, level.Tier, session, continues));
                    profile.Reached = level.Number + 1;
                    Persist();
                    break;
                case GameEventType.Lost:
                    analytics.Log(Analytics.LevelLose(level.Number, level.Tier, session, continues));
                    Persist();
                    break;
            }
        }
    }
}
