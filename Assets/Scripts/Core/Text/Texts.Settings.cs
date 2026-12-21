namespace CatConveyor.Core
{
    /// <summary>The Settings screen and its credits.</summary>
    public static partial class Texts
    {
        public static string Settings => L("Setări", "Settings", "Ajustes", "Configurações", "Einstellungen", "Réglages");
        public static string SavedRightAway => L("Se salvează pe loc", "Saved right away",
            "Se guarda al instante", "Salvo na hora", "Wird sofort gespeichert", "Enregistré tout de suite");
        public static string Sound => L("Sunet", "Sound", "Sonido", "Som", "Ton", "Son");
        public static string SoundEffects => L("Efectele sonore", "Sound effects", "Efectos de sonido", "Efeitos sonoros", "Soundeffekte", "Effets sonores");
        public static string Music => L("Muzică", "Music", "Música", "Música", "Musik", "Musique");
        public static string MusicWhat => L("Melodia de fundal", "The background tune",
            "La melodía de fondo", "A música de fundo", "Die Hintergrundmusik", "La musique de fond");
        public static string Vibration => L("Vibrații", "Vibration", "Vibración", "Vibração", "Vibration", "Vibrations");
        public static string VibrationWhen => L("La deschideri, combo și câștig", "On openings, combos and wins",
            "Al abrir, en combos y al ganar", "Ao abrir, em combos e vitórias", "Beim Öffnen, bei Combos und Siegen", "Aux ouvertures, combos et victoires");
        /// <summary>Reduce motion: no bounces, squashes or shakes; on by default when the phone asks for less motion.</summary>
        public static string CalmMotion => L("Mai puține animații", "Reduce motion", "Reducir movimiento",
            "Reduzir movimento", "Bewegung reduzieren", "Réduire les animations");
        public static string CalmMotionWhat => L("Fără sărituri și tremurături", "No bouncing or shaking",
            "Sin rebotes ni sacudidas", "Sem pulos nem tremores", "Kein Hüpfen oder Wackeln", "Sans rebonds ni secousses");
        /// <summary>Larger text: body text at least a fifth larger; on by default when the phone's font is large.</summary>
        public static string LargeText => L("Text mai mare", "Larger text", "Texto más grande",
            "Texto maior", "Größere Schrift", "Texte plus grand");
        public static string LargeTextWhat => L("Textele mici, mai ușor de citit", "Small text, easier to read",
            "Textos pequeños, más fáciles de leer", "Textos pequenos, mais fáceis de ler",
            "Kleine Texte, leichter zu lesen", "Petits textes, plus faciles à lire");
        public static string ColorMarks => L("Simboluri pe culori", "Color symbols",
            "Símbolos de colores", "Símbolos nas cores", "Farbsymbole", "Symboles des couleurs");
        public static string ColorMarksWhat => L("O formă pe fiecare culoare, pentru daltoniști", "A shape on each color, for color blindness",
            "Una forma en cada color, para daltonismo", "Uma forma em cada cor, para daltonismo",
            "Eine Form auf jeder Farbe, bei Farbenblindheit", "Une forme sur chaque couleur, pour le daltonisme");
        public static string StatisticsWhat => L("Date despre niveluri, fără nume sau contact", "Level data, with no name or contact",
            "Datos de niveles, sin nombre ni contacto", "Dados dos níveis, sem nome nem contato",
            "Level-Daten, ohne Namen oder Kontakt", "Données de niveaux, sans nom ni contact");
        public static string PrivacyPolicyWhat => L("Ce date folosește jocul și de ce", "What data the game uses and why",
            "Qué datos usa el juego y por qué", "Quais dados o jogo usa e por quê",
            "Welche Daten das Spiel nutzt und warum", "Quelles données le jeu utilise et pourquoi");
        public static string Contact => L("Contact", "Contact", "Contacto", "Contato", "Kontakt", "Contact");
        public static string LanguageRow => L("Limba", "Language", "Idioma", "Idioma", "Sprache", "Langue");
        public static string CreditsRow => L("Credite și licențe", "Credits and licenses",
            "Créditos y licencias", "Créditos e licenças", "Credits und Lizenzen", "Crédits et licences");
        public static string CreditsWhat => L("Fonturile și uneltele jocului", "The game's fonts and tools",
            "Las fuentes y herramientas del juego", "As fontes e ferramentas do jogo",
            "Die Schriften und Werkzeuge des Spiels", "Les polices et outils du jeu");
        public static string AdPrivacy => L("Confidențialitate reclame", "Ad privacy",
            "Privacidad de anuncios", "Privacidade de anúncios", "Werbe-Datenschutz", "Confidentialité des pubs");
        /// <summary>The US-state "Do Not Sell or Share My Personal Information" choice, outside the GDPR regions.</summary>
        public static string DoNotSell => L("Nu vinde datele mele", "Do not sell my data", "No vender mis datos",
            "Não vender meus dados", "Daten nicht verkaufen", "Ne pas vendre mes données");
        public static string DoNotSellWhat => L("Nici nu le partaja pentru reclame", "Nor share it for targeted ads",
            "Ni compartirlos para anuncios", "Nem compartilhar para anúncios", "Auch nicht für Werbung teilen", "Ni les partager pour la pub");
        public static string Version(string version, bool test) =>
            L($"Versiunea {version}", $"Version {version}", $"Versión {version}", $"Versão {version}", $"Version {version}", $"Version {version}") +
            (test ? " (test)" : "");

        public static string Credits => L(
            "Cat Conveyor, făcut cu Unity.\n" +
            "Fonturi: Baloo 2 (The Baloo 2 Project Authors) și Nunito (The Nunito Project Authors), " +
            "sub SIL Open Font License 1.1.\n" +
            "Reclame prin AppLovin MAX.",
            "Cat Conveyor, made with Unity.\n" +
            "Fonts: Baloo 2 (The Baloo 2 Project Authors) and Nunito (The Nunito Project Authors), " +
            "under the SIL Open Font License 1.1.\n" +
            "Ads by AppLovin MAX.",
            "Cat Conveyor, hecho con Unity.\n" +
            "Fuentes: Baloo 2 (The Baloo 2 Project Authors) y Nunito (The Nunito Project Authors), " +
            "bajo la SIL Open Font License 1.1.\n" +
            "Anuncios de AppLovin MAX.",
            "Cat Conveyor, feito com Unity.\n" +
            "Fontes: Baloo 2 (The Baloo 2 Project Authors) e Nunito (The Nunito Project Authors), " +
            "sob a SIL Open Font License 1.1.\n" +
            "Anúncios por AppLovin MAX.",
            "Cat Conveyor, gemacht mit Unity.\n" +
            "Schriften: Baloo 2 (The Baloo 2 Project Authors) und Nunito (The Nunito Project Authors), " +
            "unter der SIL Open Font License 1.1.\n" +
            "Werbung über AppLovin MAX.",
            "Cat Conveyor, fait avec Unity.\n" +
            "Polices : Baloo 2 (The Baloo 2 Project Authors) et Nunito (The Nunito Project Authors), " +
            "sous la SIL Open Font License 1.1.\n" +
            "Publicités par AppLovin MAX.");
    }
}
