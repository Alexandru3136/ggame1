using System;
using UnityEngine;

namespace CatConveyor.Game
{
    /// <summary>
    /// Asks the store for its rating card: Apple's review prompt on iOS, Google Play's in-app review on
    /// Android (the com.google.android.play:review library, which Assets/Editor/ReviewDependencies.xml
    /// puts in the build). The store decides whether it shows; the game is never told, and a failure
    /// is only logged. <see cref="CatConveyor.Core.ReviewAsk"/> says when.
    /// </summary>
    public static class StoreReview
    {
        public static void Request()
        {
#if UNITY_IOS && !UNITY_EDITOR
            UnityEngine.iOS.Device.RequestStoreReview();
#elif UNITY_ANDROID && !UNITY_EDITOR
            try { PlayReview.Start(); }
            catch (Exception e) { Debug.LogWarning($"Store review: {e.Message}"); }
#else
            Debug.Log("Store review: asked (no store here).");
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        // Play's two steps: ask for a review flow, then launch it over the game's activity.
        private sealed class PlayReview : AndroidJavaProxy
        {
            private readonly AndroidJavaObject activity, manager;

            private PlayReview(AndroidJavaObject activity, AndroidJavaObject manager) : base("com.google.android.gms.tasks.OnCompleteListener")
            {
                this.activity = activity;
                this.manager = manager;
            }

            public static void Start()
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var factory = new AndroidJavaClass("com.google.android.play.core.review.ReviewManagerFactory"))
                {
                    var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                    var manager = factory.CallStatic<AndroidJavaObject>("create", activity);
                    using (var task = manager.Call<AndroidJavaObject>("requestReviewFlow"))
                        task.Call<AndroidJavaObject>("addOnCompleteListener", new PlayReview(activity, manager)).Dispose();
                }
            }

            // Called on Android's main thread once Play answers.
            public void onComplete(AndroidJavaObject task)
            {
                try
                {
                    if (!task.Call<bool>("isSuccessful")) { Debug.LogWarning("Store review: Play gave no review flow."); return; }
                    using (var info = task.Call<AndroidJavaObject>("getResult"))
                        manager.Call<AndroidJavaObject>("launchReviewFlow", activity, info).Dispose();
                    Debug.Log("Store review: launched.");
                }
                catch (Exception e) { Debug.LogWarning($"Store review: {e.Message}"); }
                finally
                {
                    manager.Dispose();
                    activity.Dispose();
                }
            }
        }
#endif
    }
}
