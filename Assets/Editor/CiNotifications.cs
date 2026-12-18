#if UNITY_NOTIFICATIONS
using Unity.Notifications;
using UnityEngine;

namespace CatConveyor.EditorTools
{
    /// <summary>
    /// The Mobile Notifications settings of a build: iOS does not ask for notifications at launch
    /// (the game asks after the first daily gift, CatConveyor.Notifications.MobileReminders), and
    /// Android puts the reminders back after the phone restarts.
    /// </summary>
    public static class CiNotifications
    {
        public static void SetUp()
        {
            NotificationSettings.iOSSettings.RequestAuthorizationOnAppLaunch = false;
            NotificationSettings.AndroidSettings.RescheduleOnDeviceRestart = true;
            Debug.Log("CiNotifications: iOS asks in game; Android reschedules after a restart.");
        }
    }
}
#endif
