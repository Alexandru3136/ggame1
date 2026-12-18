#if UNITY_NOTIFICATIONS
using System;
using System.Collections.Generic;
using CatConveyor.Core;
using CatConveyor.Game;
using Unity.Notifications;
using UnityEngine;

namespace CatConveyor.Notifications
{
    /// <summary>
    /// <see cref="IReminderService"/> through Unity's Mobile Notifications package (Android and iOS),
    /// compiled only when the package is installed (the UNITY_NOTIFICATIONS define). Android gets one
    /// channel, "Reminders", and the white cat head as the small icon (<see cref="ReminderIconArt"/>); the build turns off iOS's own ask at launch (CiNotifications), so the
    /// game asks when it chooses to.
    /// </summary>
    public sealed class MobileReminders : IReminderService
    {
        private bool ready;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Register()
        {
            if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
                Game.Notifications.Real = new MobileReminders();
        }

        public void Ask()
        {
            if (Start()) NotificationCenter.RequestPermission();
        }

        public void Replace(IReadOnlyList<Reminder> reminders)
        {
            if (!Start()) return;
            try
            {
                NotificationCenter.CancelAllScheduledNotifications();
                NotificationCenter.CancelAllDeliveredNotifications();
                foreach (var reminder in reminders)
                    NotificationCenter.ScheduleNotification(
                        new Notification { Identifier = reminder.Id, Title = reminder.Title, Text = reminder.Text },
                        new NotificationDateTimeSchedule(reminder.When));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Reminders: not scheduled: {e.Message}");
            }
        }

        // The channel takes the language the game has when it is first made; Android keeps that name.
        private bool Start()
        {
            if (ready) return true;
            try
            {
                var args = NotificationCenterArgs.Default;
                args.AndroidChannelId = "reminders";
                args.AndroidChannelName = Texts.RemindersChannel;
                args.AndroidChannelDescription = Texts.RemindersWhat;
                args.AndroidSmallIcon = ReminderIconArt.AndroidName;
                NotificationCenter.Initialize(args);
                ready = true;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"Reminders: notifications are off: {e.Message}");
            }
            return ready;
        }
    }
}
#endif
