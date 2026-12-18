namespace CatConveyor.Core
{
    /// <summary>The phone notifications that bring the player back (<see cref="Reminders"/>) and their setting.</summary>
    public static partial class Texts
    {
        public static string RemindersRow => L("Notificări", "Notifications", "Notificaciones", "Notificações", "Benachrichtigungen", "Notifications");
        public static string RemindersWhat => L("Cadoul zilnic, misiunile și un memento de revenire", "The daily gift, missions and a come-back nudge",
            "El regalo diario, las misiones y un recordatorio", "O presente diário, as missões e um lembrete",
            "Tagesgeschenk, Missionen und eine Erinnerung", "Le cadeau du jour, les missions et un rappel");
        /// <summary>The name of the notification group in the phone's settings (Android).</summary>
        public static string RemindersChannel => L("Mementouri", "Reminders", "Recordatorios", "Lembretes", "Erinnerungen", "Rappels");

        public static string GiftReminderTitle => L("Cadoul zilnic e gata", "Your daily gift is ready", "Tu regalo diario está listo",
            "Seu presente diário está pronto", "Dein Tagesgeschenk ist da", "Ton cadeau du jour est prêt");
        public static string GiftReminderText(int day, int coins) => L(
            $"Ziua {day}: {Coins(coins)} pentru tine.", $"Day {day}: {Coins(coins)} for you.", $"Día {day}: {Coins(coins)} para ti.",
            $"Dia {day}: {Coins(coins)} para você.", $"Tag {day}: {Coins(coins)} für dich.", $"Jour {day}\u00a0: {Coins(coins)} pour toi.");

        public static string MissionsReminderTitle => L("Misiunile zilei te așteaptă", "Today's missions are waiting",
            "Las misiones de hoy te esperan", "As missões de hoje esperam por você", "Die Tagesmissionen warten", "Les missions du jour t'attendent");
        public static string MissionsReminderText(int left) => left == 1
            ? L("Mai ai o misiune, apoi cufărul e al tău.", "One mission left, then the chest is yours.",
                "Te queda una misión y el cofre es tuyo.", "Falta uma missão e o baú é seu.",
                "Noch eine Mission, dann gehört die Truhe dir.", "Plus qu'une mission et le coffre est à toi.")
            : L($"Mai ai {left} misiuni, apoi cufărul e al tău.", $"{left} missions left, then the chest is yours.",
                $"Te quedan {left} misiones y el cofre es tuyo.", $"Faltam {left} missões e o baú é seu.",
                $"Noch {left} Missionen, dann gehört die Truhe dir.", $"Plus que {left} missions et le coffre est à toi.");

        public static string ComebackTitle => L("Pisicile te așteaptă", "The cats miss you", "Los gatos te esperan",
            "Os gatos estão esperando", "Die Katzen warten auf dich", "Les chats t'attendent");
        public static string ComebackText(int level) => L($"Nivelul {level} e gata de joc.", $"Level {level} is ready to play.",
            $"El nivel {level} está listo para jugar.", $"O nível {level} está pronto para jogar.",
            $"Level {level} ist bereit zum Spielen.", $"Le niveau {level} est prêt à jouer.");
    }
}
