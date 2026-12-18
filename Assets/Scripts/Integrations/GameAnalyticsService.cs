#if GAMEANALYTICS
using System.Linq;
using CatConveyor.Core;
using CatConveyor.Game;
using GameAnalyticsSDK;
using UnityEngine;

namespace CatConveyor.Integrations
{
    /// <summary>
    /// Sends events to GameAnalytics as mapped by <see cref="GaMapping"/>. Compiled only when the
    /// SDK package is installed (the GAMEANALYTICS define); it registers itself with
    /// <see cref="AnalyticsConsent"/> before the first scene. The game keys live in the SDK's
    /// settings asset (Window > GameAnalytics > Select Settings), never in code.
    /// </summary>
    public sealed class GameAnalyticsService : IRemoteAnalytics
    {
        private bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register() => AnalyticsConsent.Remote = () => new GameAnalyticsService();

        public void SetEnabled(bool enabled)
        {
            if (started)
            {
                GameAnalytics.SetEnabledEventSubmission(enabled);
                return;
            }
            if (!enabled) return;
            // The SDK's component ends the session when the app quits; Initialize starts it.
            if (Object.FindFirstObjectByType<GameAnalytics>() == null) new GameObject("GameAnalytics").AddComponent<GameAnalytics>();
            GameAnalytics.Initialize();
            started = true;
        }

        public void Log(AnalyticsEvent e)
        {
            if (!started) return;
            var call = GaMapping.Map(e);
            var fields = call.Fields.ToDictionary(p => p.Key, p => p.Value);
            if (call.Kind == GaCallKind.Progression) GameAnalytics.NewProgressionEvent(Status(call.Progression), call.Id, fields);
            else if (call.Value is float value) GameAnalytics.NewDesignEvent(call.Id, value, fields);
            else GameAnalytics.NewDesignEvent(call.Id, fields);
        }

        private static GAProgressionStatus Status(GaProgression progression) =>
            progression == GaProgression.Start ? GAProgressionStatus.Start
            : progression == GaProgression.Complete ? GAProgressionStatus.Complete
            : GAProgressionStatus.Fail;
    }
}
#endif
