using CatConveyor.Core;

namespace CatConveyor.Game
{
    /// <summary>
    /// The phone's reminders: the notifications assembly sets <see cref="Real"/> before the first
    /// scene when the package is in the build; without it the game leaves none.
    /// </summary>
    public static class Notifications
    {
        /// <summary>Set before the first scene by the notifications assembly; null without one.</summary>
        public static IReminderService Real { get; set; }
    }
}
