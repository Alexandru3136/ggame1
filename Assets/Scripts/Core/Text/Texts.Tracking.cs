using System;

namespace CatConveyor.Core
{
    /// <summary>The iPhone's App Tracking Transparency question, which the build puts in each language's Info.plist strings.</summary>
    public static partial class Texts
    {
        /// <summary>Why the game asks to track (NSUserTrackingUsageDescription), shown under the system's question.</summary>
        public static string TrackingAsk => L(
            "Așa îți putem arăta reclame mai potrivite pentru tine, iar jocul rămâne gratuit.",
            "This lets us show you ads that fit you better, which keeps the game free.",
            "Así podemos mostrarte anuncios más adecuados para ti, y el juego sigue siendo gratis.",
            "Assim podemos mostrar anúncios mais adequados para você, e o jogo continua grátis.",
            "So können wir dir passendere Werbung zeigen, und das Spiel bleibt kostenlos.",
            "Cela nous permet de te montrer des publicités plus adaptées, et le jeu reste gratuit.");

        /// <summary>A text in <paramref name="language"/>, whatever the game speaks now; for the build, which writes every language.</summary>
        public static string In(Language language, Func<string> text)
        {
            var now = Language;
            Language = language;
            try { return text(); }
            finally { Language = now; }
        }
    }
}
