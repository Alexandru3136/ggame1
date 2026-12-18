namespace CatConveyor.Core
{
    /// <summary>The phone notifications that bring the player back (<see cref="Reminders"/>) and their setting.</summary>
    public static partial class Texts
    {
        public static string RemindersRow => L("Notificări", "Notifications", "Notificaciones", "Notificações", "Benachrichtigungen", "Notifications");
        public static string RemindersWhat => L("Cadoul zilnic și un memento de revenire", "The daily gift and a come-back nudge",
            "El regalo diario y un recordatorio para volver", "O presente diário e um lembrete para voltar",
            "Das Tagesgeschenk und eine Erinnerung", "Le cadeau du jour et un rappel pour revenir");
        /// <summary>The name of the notification group in the phone's settings (Android).</summary>
        public static string RemindersChannel => L("Mementouri", "Reminders", "Recordatorios", "Lembretes", "Erinnerungen", "Rappels");

        public static string GiftReminderTitle => L("Cadoul zilnic e gata", "Your daily gift is ready", "Tu regalo diario está listo",
            "Seu presente diário está pronto", "Dein Tagesgeschenk ist da", "Ton cadeau du jour est prêt");
        public static string GiftReminderText(int day, int coins) => L(
            $"Ziua {day}: {Coins(coins)} pentru tine.", $"Day {day}: {Coins(coins)} for you.", $"Día {day}: {Coins(coins)} para ti.",
            $"Dia {day}: {Coins(coins)} para você.", $"Tag {day}: {Coins(coins)} für dich.", $"Jour {day}\u00a0: {Coins(coins)} pour toi.");

        public static string ComebackTitle => L("Pisicile te așteaptă", "The cats miss you", "Los gatos te esperan",
            "Os gatos estão esperando", "Die Katzen warten auf dich", "Les chats t'attendent");
        public static string ComebackText(int level) => L($"Nivelul {level} e gata de joc.", $"Level {level} is ready to play.",
            $"El nivel {level} está listo para jugar.", $"O nível {level} está pronto para jogar.",
            $"Level {level} ist bereit zum Spielen.", $"Le niveau {level} est prêt à jouer.");
    }
}
