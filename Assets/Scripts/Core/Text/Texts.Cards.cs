namespace CatConveyor.Core
{
    /// <summary>The cards over the level: tutorials, pause, consent, daily gift and save notices.</summary>
    public static partial class Texts
    {
        public static string GotIt => L("Am înțeles", "Got it", "Entendido", "Entendi", "Verstanden", "Compris");
        public static string AddSlotsButtonSays => L("Butonul ăsta trimite 9 pisici de pe bandă direct în coșurile lor.", "This button sends 9 cats from the belt straight to their baskets.",
            "Este botón envía 9 gatos de la cinta directos a sus cestas.", "Este botão manda 9 gatos da esteira direto para as cestas.",
            "Dieser Knopf schickt 9 Katzen vom Band direkt in ihre Körbe.", "Ce bouton envoie 9 chats du tapis droit dans leurs paniers.");

        /// <summary>A tutorial card's title.</summary>
        public static string TutorialTitle(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.HiddenCrate: return L("Cutie ascunsă", "Hidden crate", "Caja oculta", "Caixa oculta", "Versteckte Kiste", "Caisse cachée");
                case Tutorial.SleepyCrate: return L("Cutie adormită", "Sleepy crate", "Caja dormida", "Caixa dormindo", "Schlafende Kiste", "Caisse endormie");
                case Tutorial.LockedCrate: return L("Cutie cu lacăt", "Padlocked crate", "Caja con candado", "Caixa com cadeado", "Kiste mit Schloss", "Caisse cadenassée");
                case Tutorial.CratePile: return L("Teanc de cutii", "Crate pile", "Pila de cajas", "Pilha de caixas", "Kistenstapel", "Pile de caisses");
                case Tutorial.TiedCrates: return L("Cutii legate", "Tied crates", "Cajas atadas", "Caixas amarradas", "Verbundene Kisten", "Caisses liées");
                case Tutorial.CoveredBasket: return L("Coș acoperit", "Covered basket", "Cesta tapada", "Cesta tampada", "Abgedeckter Korb", "Panier couvert");
                case Tutorial.FrozenCrate: return L("Cutie înghețată", "Frozen crate", "Caja congelada", "Caixa congelada", "Gefrorene Kiste", "Caisse gelée");
                case Tutorial.DoubleBasket: return L("Coș dublu", "Double basket", "Cesta doble", "Cesta dupla", "Doppelkorb", "Panier double");
                case Tutorial.FuseCrate: return L("Cutie cu fitil", "Fuse crate", "Caja con mecha", "Caixa com pavio", "Kiste mit Zündschnur",
                    "Caisse à mèche");
                default: return LaterTitle(tutorial) ?? PieceTitle(tutorial) ?? L("Banda e plină!", "The belt is full!", "¡La cinta está llena!", "A esteira está cheia!", "Das Band ist voll!", "Le tapis est plein !");
            }
        }

        /// <summary>A tutorial card's text.</summary>
        public static string TutorialBody(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.HiddenCrate:
                    return L("Nu știi ce pisici are până nu se golește un loc lângă ea. Atunci îi apare culoarea.",
                        "You don't know which cats it holds until a place next to it is empty. Then its color shows.",
                        "No sabes qué gatos tiene hasta que queda un hueco a su lado. Entonces se ve su color.",
                        "Você não sabe quais gatos ela tem até ficar um lugar vazio ao lado. Aí a cor aparece.",
                        "Du weißt nicht, welche Katzen drin sind, bis ein Platz neben ihr frei wird. Dann zeigt sie ihre Farbe.",
                        "Tu ne sais pas quels chats elle contient tant qu'une place à côté n'est pas vide. Sa couleur apparaît alors.");
                case Tutorial.SleepyCrate:
                    return L("Nu se deschide încă. Se trezește când deschizi o cutie de lângă ea.",
                        "It doesn't open yet. It wakes up when you open a crate next to it.",
                        "Todavía no se abre. Se despierta cuando abres una caja que está a su lado.",
                        "Ela ainda não abre. Ela acorda quando você abre uma caixa ao lado dela.",
                        "Sie öffnet sich noch nicht. Sie wacht auf, wenn du eine Kiste neben ihr öffnest.",
                        "Elle ne s'ouvre pas encore. Elle se réveille quand tu ouvres une caisse à côté d'elle.");
                case Tutorial.LockedCrate:
                    return L("Fiecare buliniță e o cutie de deschis în altă parte. Când se termină bulinițele, lacătul cade.",
                        "Each dot is a crate to open somewhere else. When the dots run out, the padlock falls off.",
                        "Cada punto es una caja que abrir en otro sitio. Cuando se acaban los puntos, el candado cae.",
                        "Cada bolinha é uma caixa para abrir em outro lugar. Quando as bolinhas acabam, o cadeado cai.",
                        "Jeder Punkt ist eine Kiste, die du woanders öffnest. Sind die Punkte weg, fällt das Schloss ab.",
                        "Chaque point est une caisse à ouvrir ailleurs. Quand il n'y a plus de points, le cadenas tombe.");
                case Tutorial.CratePile:
                    return L("Fiecare punct alb e o cutie în plus dedesubt. Când o deschizi pe cea de sus, vine următoarea în locul ei.",
                        "Each white dot is one more crate underneath. When you open the top one, the next one takes its place.",
                        "Cada punto blanco es una caja más debajo. Cuando abres la de arriba, la siguiente ocupa su lugar.",
                        "Cada ponto branco é mais uma caixa embaixo. Quando você abre a de cima, a próxima toma o lugar dela.",
                        "Jeder weiße Punkt ist eine weitere Kiste darunter. Öffnest du die obere, kommt die nächste an ihren Platz.",
                        "Chaque point blanc est une caisse de plus en dessous. Quand tu ouvres celle du dessus, la suivante prend sa place.");
                case Tutorial.TiedCrates:
                    return L("Cutiile legate cu sfoară se deschid împreună: 18 pisici deodată. Merge doar când pâlnia e goală.",
                        "Tied crates open together: 18 cats at once. It only works when the funnel is empty.",
                        "Las cajas atadas se abren juntas: 18 gatos a la vez. Solo funciona con el embudo vacío.",
                        "Caixas amarradas abrem juntas: 18 gatos de uma vez. Só funciona com o funil vazio.",
                        "Verbundene Kisten öffnen sich zusammen: 18 Katzen auf einmal. Das geht nur, wenn der Trichter leer ist.",
                        "Les caisses liées s'ouvrent ensemble : 18 chats d'un coup. Ça ne marche que si l'entonnoir est vide.");
                case Tutorial.CoveredBasket:
                    return L("Un coș cu capac își arată culoarea abia când ajunge în față. Până atunci nu știi ce pisici vrea.",
                        "A covered basket shows its color only when it reaches the front. Until then, you can't tell which cats it wants.",
                        "Una cesta tapada muestra su color solo cuando llega al frente. Hasta entonces no sabes qué gatos quiere.",
                        "Uma cesta tampada só mostra a cor quando chega à frente. Até lá, você não sabe quais gatos ela quer.",
                        "Ein abgedeckter Korb zeigt seine Farbe erst, wenn er nach vorn kommt. Bis dahin weißt du nicht, welche Katzen er will.",
                        "Un panier couvert ne montre sa couleur qu'en arrivant devant. D'ici là, tu ne sais pas quels chats il veut.");
                case Tutorial.FrozenCrate:
                    return L("O atingere sparge gheața, a doua deschide cutia. Poți sparge gheața și când pâlnia e plină.",
                        "One tap cracks the ice, the next opens the crate. You can crack the ice even when the funnel is full.",
                        "Un toque rompe el hielo y el siguiente abre la caja. Puedes romper el hielo aunque el embudo esté lleno.",
                        "Um toque quebra o gelo e o próximo abre a caixa. Você pode quebrar o gelo mesmo com o funil cheio.",
                        "Ein Tippen bricht das Eis, das nächste öffnet die Kiste. Das Eis kannst du auch brechen, wenn der Trichter voll ist.",
                        "Un toucher brise la glace, le suivant ouvre la caisse. Tu peux briser la glace même si l'entonnoir est plein.");
                case Tutorial.DoubleBasket:
                    return L("Un coș dublu ia 6 pisici, nu 3. Până nu se umple, coloana lui așteaptă aceeași culoare.",
                        "A double basket takes 6 cats, not 3. Until it fills, its column waits for that color.",
                        "Una cesta doble recibe 6 gatos, no 3. Hasta que se llene, su columna espera ese color.",
                        "Uma cesta dupla recebe 6 gatos, não 3. Até encher, a coluna dela espera essa cor.",
                        "Ein Doppelkorb nimmt 6 Katzen statt 3. Bis er voll ist, wartet seine Spalte auf diese Farbe.",
                        "Un panier double prend 6 chats, pas 3. Tant qu'il n'est pas plein, sa colonne attend cette couleur.");
                case Tutorial.FuseCrate:
                    return L("Fiecare altă cutie deschisă arde un punct din fitil. Deschide cutia înainte să ardă tot fitilul, altfel pierzi nivelul.",
                        "Each other crate you open burns one dot of the fuse. Open this crate before the fuse burns down, or you lose the level.",
                        "Cada otra caja que abres quema un punto de la mecha. Abre esta caja antes de que se consuma la mecha o perderás el nivel.",
                        "Cada outra caixa que você abre queima um ponto do pavio. Abra esta caixa antes que o pavio acabe, ou você perde o nível.",
                        "Jede andere Kiste, die du öffnest, brennt einen Punkt der Zündschnur ab. Öffne diese Kiste, bevor sie abgebrannt ist, sonst verlierst du das Level.",
                        "Chaque autre caisse que tu ouvres brûle un point de la mèche. Ouvre cette caisse avant que la mèche soit consumée, sinon tu perds le niveau.");
                default:
                    return LaterBody(tutorial) ?? PieceBody(tutorial) ?? L("Dacă nicio pisică nu intră într-un coș cât banda face un tur întreg, pierzi nivelul. " +
                        "Eticheta benzii se înroșește, iar bara de sub ea arată cât timp mai ai.",
                        "If no cat drops into a basket while the belt goes round once, you lose the level. " +
                        "The belt's label turns red, and the bar under it shows how much time you have left.",
                        "Si ningún gato entra en una cesta mientras la cinta da una vuelta entera, pierdes el nivel. " +
                        "La etiqueta de la cinta se pone roja y la barra de abajo muestra cuánto tiempo te queda.",
                        "Se nenhum gato cair numa cesta enquanto a esteira dá uma volta inteira, você perde o nível. " +
                        "A etiqueta da esteira fica vermelha, e a barra embaixo mostra quanto tempo ainda resta.",
                        "Wenn keine Katze in einen Korb fällt, während das Band eine ganze Runde dreht, verlierst du das Level. " +
                        "Das Schild des Bands wird rot, und der Balken darunter zeigt, wie viel Zeit dir bleibt.",
                        "Si aucun chat ne tombe dans un panier pendant que le tapis fait un tour complet, tu perds le niveau. " +
                        "L'étiquette du tapis devient rouge et la barre en dessous montre le temps qu'il te reste.");
            }
        }

        public static string Paused => L("Pauză", "Paused", "Pausa", "Pausa", "Pause", "Pause");
        public static string PausedText => L("Nivelul te așteaptă exact unde l-ai lăsat.", "Your level is waiting right where you left it.",
            "Tu nivel te espera justo donde lo dejaste.", "Seu nível está esperando bem onde você parou.",
            "Dein Level wartet genau da, wo du aufgehört hast.", "Ton niveau t'attend exactement là où tu l'as laissé.");
        public static string QuitGame => L("Ieși din joc", "Quit the game", "Salir del juego", "Sair do jogo", "Spiel beenden", "Quitter le jeu");

        public static string Statistics => L("Statistici de joc", "Game statistics",
            "Estadísticas de juego", "Estatísticas de jogo", "Spielstatistiken", "Statistiques de jeu");
        public static string ConsentText => L(
            "Ne ajuți să facem jocul mai bun? Trimitem date despre cum joci (niveluri, boostere), " +
            "fără nume sau date de contact. Poți schimba oricând din Setări.",
            "Will you help us make the game better? We send data about how you play (levels, boosters), " +
            "with no name or contact details. You can change this anytime in Settings.",
            "¿Nos ayudas a mejorar el juego? Enviamos datos sobre cómo juegas (niveles, boosters), " +
            "sin nombre ni datos de contacto. Puedes cambiarlo cuando quieras en Ajustes.",
            "Você nos ajuda a melhorar o jogo? Enviamos dados sobre como você joga (níveis, boosters), " +
            "sem nome nem dados de contato. Você pode mudar isso quando quiser em Configurações.",
            "Hilfst du uns, das Spiel besser zu machen? Wir senden Daten dazu, wie du spielst (Levels, Booster), " +
            "ohne Namen oder Kontaktdaten. Du kannst das jederzeit in den Einstellungen ändern.",
            "Tu nous aides à améliorer le jeu ? Nous envoyons des données sur ta façon de jouer (niveaux, boosters), " +
            "sans nom ni coordonnées. Tu peux changer ça à tout moment dans les Réglages.");
        public static string ConsentYes => L("Da, sunt de acord", "Yes, I agree", "Sí, acepto", "Sim, eu aceito", "Ja, einverstanden", "Oui, j'accepte");
        public static string ConsentNo => L("Nu, mulțumesc", "No, thanks", "No, gracias", "Não, obrigado", "Nein, danke", "Non merci");
        public static string PrivacyPolicy => L("Politica de confidențialitate", "Privacy policy",
            "Política de privacidad", "Política de privacidade", "Datenschutzerklärung", "Politique de confidentialité");

        public static string DailyGift => L("Cadou zilnic", "Daily gift", "Regalo diario", "Presente diário", "Tagesgeschenk", "Cadeau du jour");
        public static string DailyGiftText => L("Câte un cadou pe zi, tot mai mare. Dacă lipsești, continui de unde ai rămas.",
            "One gift a day, each bigger than the last. Miss a day and you carry on where you were.",
            "Un regalo al día, cada vez mayor. Si faltas un día, sigues donde estabas.",
            "Um presente por dia, cada vez maior. Se faltar um dia, você continua de onde parou.",
            "Jeden Tag ein Geschenk, immer ein größeres. Verpasst du einen Tag, geht es dort weiter, wo du warst.",
            "Un cadeau par jour, toujours plus grand. Si tu rates un jour, tu reprends où tu en étais.");
        public static string Day(int day) => L($"Ziua {day}", $"Day {day}", $"Día {day}", $"Dia {day}", $"Tag {day}", $"Jour {day}");
        public static string TakeGift => L("Ia cadoul", "Take the gift", "Tomar el regalo", "Pegar o presente", "Geschenk nehmen", "Prendre le cadeau");

        public static string SaveFromBackup => L("Salvarea era stricată, așa că am refăcut-o din copia de rezervă.",
            "Your save was damaged, so we restored it from the backup.",
            "Tu partida guardada estaba dañada, así que la recuperamos de la copia de seguridad.",
            "Seu progresso salvo estava corrompido, então o restauramos do backup.",
            "Dein Spielstand war beschädigt, deshalb haben wir ihn aus der Sicherung wiederhergestellt.",
            "Ta sauvegarde était abîmée, alors nous l'avons restaurée depuis la copie de secours.");
        public static string SaveLost => L(
            "Salvarea nu s-a putut citi, așa că jocul începe de la capăt. Am păstrat-o deoparte; scrie-ne din Setări.",
            "Your save couldn't be read, so the game starts over. We kept it aside; write to us from Settings.",
            "No se pudo leer tu partida guardada, así que el juego empieza de cero. La guardamos aparte; escríbenos desde Ajustes.",
            "Não foi possível ler seu progresso salvo, então o jogo começa do zero. Nós o guardamos à parte; escreva para nós em Configurações.",
            "Dein Spielstand konnte nicht gelesen werden, deshalb beginnt das Spiel von vorn. Wir haben ihn aufbewahrt; schreib uns über die Einstellungen.",
            "Ta sauvegarde n'a pas pu être lue, alors le jeu recommence à zéro. Nous l'avons gardée de côté ; écris-nous depuis les Réglages.");
    }
}
