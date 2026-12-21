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
    /// <see cref="AnalyticsConsent"/> before the first scene, if the build's settings asset has game
    /// keys for this platform. CI writes that asset from secrets (CatConveyor.EditorTools.CiAnalytics);
    /// the keys are never in the repository. See docs/ANALYTICS.md.
    /// </summary>
    public sealed class GameAnalyticsService : IRemoteAnalytics
    {
        private bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            // Without keys the SDK would fail to start; the game then keeps only its local log.
            var settings = Resources.Load<GameAnalyticsSDK.Setup.Settings>("GameAnalytics/Settings");
            var at = settings == null ? -1 : settings.Platforms.IndexOf(Application.platform);
            if (at >= 0 && !string.IsNullOrEmpty(settings.GetGameKey(at)) && !string.IsNullOrEmpty(settings.GetSecretKey(at)))
                AnalyticsConsent.Remote = () => new GameAnalyticsService();
        }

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
            else if (call.Kind == GaCallKind.Business) GameAnalytics.NewBusinessEvent(call.Currency, (int)call.Value, "iap", call.Id, "store", fields);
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
