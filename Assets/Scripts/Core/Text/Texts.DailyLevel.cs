namespace CatConveyor.Core
{
    /// <summary>The level of the day (<see cref="DailyLevel"/>).</summary>
    public static partial class Texts
    {
        public static string DailyLevelTitle => L("Nivelul zilei", "Level of the day", "Nivel del día", "Nível do dia", "Level des Tages", "Niveau du jour");
        public static string DailyLevelDone => L("Nivelul zilei, gata!", "Level of the day done!", "¡Nivel del día completado!", "Nível do dia concluído!",
            "Level des Tages geschafft!", "Niveau du jour terminé\u00a0!");
        public static string DailyLevelOpen => L("S-a deschis nivelul zilei! Îl găsești în Misiuni", "The level of the day is open! Find it in Missions",
            "¡Ya hay nivel del día! Está en Misiones", "O nível do dia abriu! Está em Missões",
            "Das Level des Tages ist da! Du findest es in Missionen", "Le niveau du jour est ouvert\u00a0! Il est dans Missions");
        public static string PlayDaily => L("Joacă", "Play", "Jugar", "Jogar", "Spielen", "Jouer");
        public static string DailyWon => L("Câștigat", "Won", "Ganado", "Vencido", "Gewonnen", "Gagné");
        public static string LeaveDaily => L("Înapoi", "Back", "Volver", "Voltar", "Zurück", "Retour");

        /// <summary>Under the level of the day: what it pays and what leaving for it costs; tomorrow's once won; while in it, where Back leads.</summary>
        public static string DailyLevelWhat(bool won, bool playing, int reached)
        {
            if (playing) return L($"Înapoi la nivelul {reached}, de la început", $"Back to level {reached}, from its start", $"Vuelve al nivel {reached}, desde el principio",
                $"Volte ao nível {reached}, do começo", $"Zurück zu Level {reached}, von vorn", $"Retour au niveau {reached}, depuis le début");
            if (won) return L("Mâine vine altul nou", "A new one comes tomorrow", "Mañana llega otro nuevo", "Amanhã chega um novo", "Morgen kommt ein neues", "Un nouveau arrive demain");
            var bonus = Coins(DailyLevel.Bonus);
            return L($"+{bonus} în plus. Nivelul {reached} o ia apoi de la început.", $"+{bonus} extra. Level {reached} then starts over.",
                $"+{bonus} extra. Luego el nivel {reached} empieza de nuevo.", $"+{bonus} a mais. Depois o nível {reached} recomeça.",
                $"+{bonus} extra. Danach beginnt Level {reached} von vorn.", $"+{bonus} en plus. Le niveau {reached} recommence ensuite.");
        }
    }
}
