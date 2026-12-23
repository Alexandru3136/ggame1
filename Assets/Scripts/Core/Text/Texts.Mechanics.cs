namespace CatConveyor.Core
{
    /// <summary>The tutorial cards of the mechanics after the fuse crate.</summary>
    public static partial class Texts
    {
        // A later mechanic's card title, or null for one Texts.Cards tells.
        private static string LaterTitle(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.ChameleonCrate: return L("Cutie cameleon", "Chameleon crate", "Caja camaleón", "Caixa camaleão", "Chamäleon-Kiste",
                    "Caisse caméléon");
                case Tutorial.ChainedBasket: return L("Coș cu lanț", "Chained basket", "Cesta encadenada", "Cesta acorrentada", "Angeketteter Korb",
                    "Panier enchaîné");
                case Tutorial.MovingBasket: return L("Coș călător", "Moving basket", "Cesta viajera", "Cesta viajante", "Wandernder Korb", "Panier voyageur");
                case Tutorial.MaskedCats: return L("Pisici mascate", "Masked cats", "Gatos enmascarados", "Gatos mascarados", "Maskierte Katzen", "Chats masqués");
                case Tutorial.BeltPuppy: return L("Cățel pe bandă", "Puppy on the belt", "Cachorro en la cinta", "Cachorrinho na esteira", "Welpe auf dem Band", "Chiot sur le tapis");
                case Tutorial.LayeredCrate: return L("Cutie cu două straturi", "Two-layer crate", "Caja de dos capas", "Caixa de duas camadas", "Zweilagige Kiste", "Caisse à deux couches");
                case Tutorial.LinkedBasket: return L("Coșuri legate", "Linked baskets", "Cestas unidas", "Cestas ligadas", "Verbundene Körbe", "Paniers liés");
                case Tutorial.MixedBasket: return L("Coș mixt", "Mixed basket", "Cesta mixta", "Cesta mista", "Gemischter Korb", "Panier mixte");
                case Tutorial.ImpatientBasket: return L("Coș nerăbdător", "Impatient basket", "Cesta impaciente", "Cesta impaciente", "Ungeduldiger Korb", "Panier impatient");
                case Tutorial.ClockCrate: return L("Cutie cu ceas", "Clock crate", "Caja con reloj", "Caixa com relógio", "Uhrkiste", "Caisse à horloge");
                case Tutorial.TwoColorCrate: return L("Cutie bicoloră", "Two-color crate", "Caja bicolor", "Caixa bicolor", "Zweifarbige Kiste", "Caisse bicolore");
                case Tutorial.PortalCrate: return L("Cutie portal", "Portal crate", "Caja portal", "Caixa portal", "Portalkiste", "Caisse portail");
                case Tutorial.GlassCrate: return L("Cutie de sticlă", "Glass crate", "Caja de cristal", "Caixa de vidro", "Glaskiste", "Caisse en verre");
                case Tutorial.ColorBasket: return L("Coș care își schimbă culoarea", "Color-changing basket", "Cesta que cambia de color", "Cesta que muda de cor", "Farbwechselkorb", "Panier caméléon");
                case Tutorial.TurnCrate: return L("Bandă care se întoarce", "Turning belt", "Cinta que gira al revés", "Esteira que inverte", "Wendeband", "Tapis qui fait demi-tour");
                case Tutorial.BlinkingBasket: return L("Coș care clipește", "Blinking basket", "Cesta que parpadea", "Cesta que pisca", "Blinzelnder Korb", "Panier qui cligne");
                case Tutorial.TwinCrates: return L("Cutii gemene", "Twin crates", "Cajas gemelas", "Caixas gêmeas", "Zwillingskisten", "Caisses jumelles");
                case Tutorial.KeyCrate: return L("Cutie cu cheie", "Key crate", "Caja con llave", "Caixa com chave", "Kiste mit Schlüssel", "Caisse à clé");
                case Tutorial.RainbowBasket: return L("Coș curcubeu", "Rainbow basket", "Cesta arcoíris", "Cesta arco-íris", "Regenbogenkorb", "Panier arc-en-ciel");
                default: return null;
            }
        }

        // A later mechanic's card text, or null for one Texts.Cards tells.
        private static string LaterBody(Tutorial tutorial)
        {
            switch (tutorial)
            {
                case Tutorial.ChameleonCrate:
                    return L("La fiecare cutie deschisă, cutiile cameleon își dau culoarea mai departe. Bulina din colț arată culoarea pe care o ia cutia data viitoare.",
                        "Each time a crate opens, the chameleon crates pass their colors along. The dot in the corner shows the color this crate takes next.",
                        "Cada vez que se abre una caja, las cajas camaleón se pasan los colores. El punto de la esquina muestra el color que tomará después.",
                        "Cada vez que uma caixa abre, as caixas camaleão passam as cores adiante. O ponto no canto mostra a cor que esta caixa terá depois.",
                        "Jedes Mal, wenn eine Kiste aufgeht, geben die Chamäleon-Kisten ihre Farben weiter. Der Punkt in der Ecke zeigt die Farbe, die diese Kiste als Nächstes bekommt.",
                        "Chaque fois qu'une caisse s'ouvre, les caisses caméléon se passent leurs couleurs. Le point dans le coin montre la couleur que cette caisse prendra ensuite.");
                case Tutorial.ChainedBasket:
                    return L("Când ajunge în față, coșul cu lanț nu primește pisici până nu se umplu alte coșuri: câte o bulină pe lacăt pentru fiecare.",
                        "Once it reaches the front, a chained basket takes no cats until other baskets fill: one dot on the padlock for each.",
                        "Cuando llega al frente, la cesta encadenada no recibe gatos hasta que se llenen otras cestas: un punto en el candado por cada una.",
                        "Quando chega na frente, a cesta acorrentada não recebe gatos até outras cestas encherem: um ponto no cadeado para cada uma.",
                        "Vorne angekommen nimmt ein angeketteter Korb keine Katzen, bis sich andere Körbe füllen: ein Punkt am Schloss für jeden.",
                        "Une fois devant, un panier enchaîné ne prend aucun chat tant que d'autres paniers ne sont pas remplis : un point sur le cadenas pour chacun.");
                case Tutorial.MovingBasket:
                    return L("Când ajunge în față, coșul călător trece o coloană mai departe, în direcția săgeții, de fiecare dată când se umple un alt coș.",
                        "Once it reaches the front, a moving basket goes one column on, the way its arrow points, each time another basket fills.",
                        "Cuando llega al frente, la cesta viajera pasa a la columna siguiente, hacia donde apunta su flecha, cada vez que se llena otra cesta.",
                        "Quando chega na frente, a cesta viajante passa para a próxima coluna, na direção da seta, toda vez que outra cesta enche.",
                        "Vorne angekommen wandert der Korb jedes Mal eine Spalte weiter in Pfeilrichtung, wenn sich ein anderer Korb füllt.",
                        "Une fois devant, le panier voyageur passe à la colonne suivante, dans le sens de sa flèche, chaque fois qu'un autre panier se remplit.");
                case Tutorial.MaskedCats:
                    return L("Pisicile din cutia asta poartă măști. Le afli culoarea abia pe bandă, așa că lasă loc liber înainte să o deschizi.",
                        "The cats in this crate wear masks. You see their color only on the belt, so leave some room before you open it.",
                        "Los gatos de esta caja llevan máscara. Solo verás su color en la cinta, así que deja sitio antes de abrirla.",
                        "Os gatos desta caixa usam máscara. Você só vê a cor deles na esteira, então deixe espaço antes de abrir.",
                        "Die Katzen in dieser Kiste tragen Masken. Ihre Farbe siehst du erst auf dem Band, also lass vor dem Öffnen etwas Platz.",
                        "Les chats de cette caisse portent un masque. Leur couleur n'apparaît que sur le tapis, alors garde de la place avant de l'ouvrir.");
                case Tutorial.BeltPuppy:
                    return L("Un cățel se plimbă pe bandă și ocupă un loc. Fiecare coș umplut îi ia un punct de deasupra capului. Fără puncte, coboară.",
                        "A puppy rides the belt and takes up one place. Each basket you fill removes a dot above its head. With no dots left, it gets off.",
                        "Un cachorro pasea por la cinta y ocupa un sitio. Cada cesta llena le quita un punto de encima. Sin puntos, se baja.",
                        "Um cachorrinho passeia na esteira e ocupa um lugar. Cada cesta cheia tira um ponto acima dele. Sem pontos, ele desce.",
                        "Ein Welpe fährt auf dem Band mit und belegt einen Platz. Jeder volle Korb nimmt ihm einen Punkt über dem Kopf. Ohne Punkte steigt er ab.",
                        "Un chiot se promène sur le tapis et prend une place. Chaque panier rempli lui enlève un point au-dessus de la tête. Sans point, il descend.");
                case Tutorial.LayeredCrate:
                    return L("Cutia asta are două straturi de pisici. Prima atingere le varsă pe cele de sus, a doua pe cele de dedesubt, în culoarea din colț.",
                        "This crate holds two layers of cats. The first tap pours the top one, the second the one below, in the color shown in the corner.",
                        "Esta caja tiene dos capas de gatos. El primer toque vierte la de arriba y el segundo la de abajo, del color de la esquina.",
                        "Esta caixa tem duas camadas de gatos. O primeiro toque despeja a de cima e o segundo a de baixo, da cor do canto.",
                        "Diese Kiste hat zwei Lagen Katzen. Das erste Tippen schüttet die obere aus, das zweite die untere in der Farbe aus der Ecke.",
                        "Cette caisse contient deux couches de chats. Le premier appui verse celle du haut, le second celle du bas, de la couleur du coin.");
                case Tutorial.LinkedBasket:
                    return L("Coșurile legate cu o fundă pleacă doar împreună. Cel plin își așteaptă perechea, așa că umple-le pe amândouă.",
                        "Baskets tied with a bow leave only together. The full one waits for the other, so fill them both.",
                        "Las cestas unidas con un lazo solo se van juntas. La que está llena espera a la otra, así que llena las dos.",
                        "As cestas ligadas por um laço só saem juntas. A que está cheia espera a outra, então encha as duas.",
                        "Körbe mit einer Schleife gehen nur gemeinsam. Der volle wartet auf den anderen, also fülle beide.",
                        "Les paniers liés par un nœud ne partent qu'ensemble. Le panier plein attend l'autre, alors remplis les deux.");
                case Tutorial.MixedBasket:
                    return L("Fiecare loc din coșul mixt are culoarea lui și primește doar o pisică de acea culoare. Coșul e gata când toate cele trei locuri sunt ocupate.",
                        "Each spot in a mixed basket has its own color and takes only a cat of that color. The basket is done when all three spots are filled.",
                        "Cada hueco de la cesta mixta tiene su color y solo acepta un gato de ese color. La cesta se completa con los tres huecos llenos.",
                        "Cada lugar da cesta mista tem sua cor e só aceita um gato dessa cor. A cesta fica pronta com os três lugares cheios.",
                        "Jeder Platz im gemischten Korb hat seine eigene Farbe und nimmt nur eine Katze dieser Farbe. Fertig ist er, wenn alle drei Plätze voll sind.",
                        "Chaque place du panier mixte a sa couleur et n'accepte qu'un chat de cette couleur. Le panier est fini quand les trois places sont prises.");
                case Tutorial.ImpatientBasket:
                    return L("Când ajunge în față, coșul cu puncte portocalii pierde un punct la fiecare cutie deschisă. Fără nicio pisică până la ultimul punct, trece la coada coloanei.",
                        "At the front, the basket with orange dots loses one for each crate you open. If no cat comes before the last dot goes, it moves to the back of its column.",
                        "Al frente, la cesta con puntos naranjas pierde uno con cada caja que abres. Si no llega ningún gato antes del último, pasa al final de su columna.",
                        "Na frente, a cesta com pontos laranja perde um a cada caixa aberta. Se nenhum gato chegar antes do último, ela vai para o fim da coluna.",
                        "Vorne verliert der Korb mit den orangen Punkten einen pro geöffneter Kiste. Kommt vor dem letzten keine Katze, rückt er ans Ende seiner Spalte.",
                        "À l'avant, le panier aux points orange en perd un à chaque caisse ouverte. Si aucun chat n'arrive avant le dernier, il passe au fond de sa colonne.");
                case Tutorial.ClockCrate:
                    return L("Ceasul scade cu fiecare cutie deschisă în altă parte. La zero, cutia se deschide singură, dacă pâlnia are loc pentru pisicile ei.",
                        "The clock counts down with each crate opened elsewhere. At zero the crate opens by itself, if the funnel has room for its cats.",
                        "El reloj baja con cada caja abierta en otro lugar. En cero, la caja se abre sola si el embudo tiene sitio para sus gatos.",
                        "O relógio diminui a cada caixa aberta em outro lugar. No zero, a caixa abre sozinha, se o funil tiver espaço para os gatos.",
                        "Die Uhr zählt mit jeder anderswo geöffneten Kiste herunter. Bei null öffnet sich die Kiste von selbst, wenn der Trichter Platz hat.",
                        "L'horloge descend à chaque caisse ouverte ailleurs. À zéro, la caisse s'ouvre seule si l'entonnoir a de la place pour ses chats.");
                case Tutorial.TwoColorCrate:
                    return L("Cutia bicoloră are două culori: rândul de pisici dinspre pâlnie e de altă culoare. Când o deschizi, cad amândouă culorile.",
                        "A two-color crate holds two colors: the row of cats nearest the funnel is another color. Open it and both colors pour out.",
                        "La caja bicolor tiene dos colores: la fila de gatos más cercana al embudo es de otro color. Al abrirla, caen los dos colores.",
                        "A caixa bicolor tem duas cores: a fileira de gatos mais perto do funil é de outra cor. Ao abri-la, caem as duas cores.",
                        "Die zweifarbige Kiste hat zwei Farben: Die Katzenreihe am Trichter hat eine andere Farbe. Öffnest du sie, fallen beide Farben heraus.",
                        "La caisse bicolore a deux couleurs : la rangée de chats près de l'entonnoir est d'une autre couleur. Ouvre-la et les deux tombent.");
                case Tutorial.PortalCrate:
                    return L("Cutia cu inel violet are un portal: când o deschizi, se deschide și cutia din față a coloanei spre care arată săgețile, orice ar ține-o închisă.",
                        "The crate with a violet ring holds a portal: open it and the front crate of the column its arrows point to opens too, whatever keeps it shut.",
                        "La caja con un anillo violeta tiene un portal: al abrirla se abre también la caja delantera de la columna a la que apuntan sus flechas.",
                        "A caixa com um anel violeta tem um portal: ao abri-la, abre também a caixa da frente da coluna para onde apontam as setas.",
                        "Die Kiste mit dem violetten Ring hat ein Portal: Öffnest du sie, öffnet sich auch die vordere Kiste der Spalte, auf die ihre Pfeile zeigen.",
                        "La caisse à l'anneau violet a un portail : quand tu l'ouvres, la caisse de devant de la colonne vers laquelle pointent ses flèches s'ouvre aussi.");
                case Tutorial.GlassCrate:
                    return L("Cutia de sticlă nu se deschide dacă o atingi. Deschide o cutie dintr-o coloană vecină și sticla se sparge; apoi o deschizi dintr-o atingere.",
                        "A glass crate won't open when you tap it. Open a crate in a column next to it and the glass breaks; then one tap opens it.",
                        "La caja de cristal no se abre al tocarla. Abre una caja de una columna vecina y el cristal se rompe; luego se abre con un toque.",
                        "A caixa de vidro não abre ao tocá-la. Abra uma caixa de uma coluna vizinha e o vidro quebra; depois, um toque a abre.",
                        "Die Glaskiste öffnet sich nicht beim Antippen. Öffne eine Kiste in einer Nachbarspalte, dann zerbricht das Glas; danach öffnet sie ein Tippen.",
                        "La caisse en verre ne s'ouvre pas quand on la touche. Ouvre une caisse d'une colonne voisine et le verre se brise ; un toucher l'ouvre alors.");
                case Tutorial.ColorBasket:
                    return L("Coșul cu vârtejuri își schimbă culoarea cât e gol: la fiecare cutie deschisă trece la culoarea următoare. Prima pisică primită îi fixează culoarea.",
                        "The basket with swirls changes color while empty: each crate you open moves it to the next color. The first cat it takes fixes its color.",
                        "La cesta con remolinos cambia de color mientras está vacía: cada caja que abres la pasa al color siguiente. El primer gato que recibe fija su color.",
                        "A cesta com redemoinhos muda de cor enquanto está vazia: cada caixa aberta a passa para a próxima cor. O primeiro gato que recebe fixa a cor.",
                        "Der Korb mit Wirbeln wechselt die Farbe, solange er leer ist: Jede geöffnete Kiste gibt ihm die nächste Farbe. Die erste Katze legt seine Farbe fest.",
                        "Le panier aux tourbillons change de couleur tant qu'il est vide : chaque caisse ouverte lui donne la couleur suivante. Le premier chat fixe sa couleur.");
                case Tutorial.TurnCrate:
                    return L("Cutia cu săgeată rotundă întoarce banda: după ce o deschizi, pisicile merg în sens invers până la următoarea astfel de cutie.",
                        "The crate with a round arrow turns the belt: once you open it, the cats ride the other way until the next such crate.",
                        "La caja con la flecha redonda gira la cinta: al abrirla, los gatos van en sentido contrario hasta la siguiente caja así.",
                        "A caixa com a seta redonda inverte a esteira: ao abri-la, os gatos andam no sentido contrário até a próxima caixa assim.",
                        "Die Kiste mit dem runden Pfeil dreht das Band um: Öffnest du sie, fahren die Katzen andersherum bis zur nächsten solchen Kiste.",
                        "La caisse à la flèche ronde fait tourner le tapis : une fois ouverte, les chats roulent dans l'autre sens jusqu'à la prochaine.");
                case Tutorial.BlinkingBasket:
                    return L("Coșul cu ochi clipește: la fiecare cutie deschisă se închide sau se deschide. Cât e închis nu ia pisici, așa că alege bine când deschizi.",
                        "The basket with an eye blinks: each crate you open shuts it or opens it. While shut it takes no cats, so pick your moment.",
                        "La cesta con un ojo parpadea: cada caja que abres la cierra o la abre. Cerrada no acepta gatos, así que elige bien el momento.",
                        "A cesta com um olho pisca: cada caixa que você abre a fecha ou a abre. Fechada, não aceita gatos, então escolha bem a hora.",
                        "Der Korb mit dem Auge blinzelt: Jede Kiste, die du öffnest, schließt oder öffnet ihn. Geschlossen nimmt er keine Katzen, also wähle den Moment gut.",
                        "Le panier à l'œil cligne : chaque caisse ouverte le ferme ou l'ouvre. Fermé, il ne prend aucun chat, alors choisis bien ton moment.");
                case Tutorial.TwinCrates:
                    return L("Cutiile cu același semn sunt gemene: deschizi una și se deschide și cealaltă, chiar dacă e mai în spate. Fă loc pentru pisicile amândurora.",
                        "Crates with the same sign are twins: open one and the other opens too, even from further back. Make room for both crates' cats.",
                        "Las cajas con el mismo signo son gemelas: abres una y se abre también la otra, aunque esté más atrás. Haz sitio para los gatos de las dos.",
                        "Caixas com o mesmo sinal são gêmeas: abra uma e a outra abre também, mesmo lá atrás. Deixe espaço para os gatos das duas.",
                        "Kisten mit demselben Zeichen sind Zwillinge: Öffnest du eine, öffnet sich auch die andere, selbst weiter hinten. Mach Platz für die Katzen beider.",
                        "Les caisses au même signe sont jumelles : ouvre l'une et l'autre s'ouvre aussi, même plus loin derrière. Fais de la place pour les chats des deux.");
                case Tutorial.KeyCrate:
                    return L("Coșurile cu lacăt nu iau pisici. Deschide cutia cu cheie și se descuie coșul cu lacăt cel mai din față.",
                        "Baskets with a padlock take no cats. Open the key crate and the padlocked basket nearest the front unlocks.",
                        "Las cestas con candado no aceptan gatos. Abre la caja con llave y se abre la cesta con candado más adelantada.",
                        "Cestas com cadeado não aceitam gatos. Abra a caixa com chave e a cesta com cadeado mais à frente se abre.",
                        "Körbe mit Schloss nehmen keine Katzen. Öffne die Kiste mit Schlüssel, dann öffnet sich der vorderste Korb mit Schloss.",
                        "Les paniers à cadenas ne prennent pas de chats. Ouvre la caisse à clé et le panier à cadenas le plus avancé s'ouvre.");
                case Tutorial.RainbowBasket:
                    return L("Coșul curcubeu ia pisici de orice culoare, dar numai pe cele pentru care nu e în față niciun coș de culoarea lor.",
                        "The rainbow basket takes cats of any color, but only those with no basket of their color at the front.",
                        "La cesta arcoíris acepta gatos de cualquier color, pero solo los que no tienen delante una cesta de su color.",
                        "A cesta arco-íris aceita gatos de qualquer cor, mas só os que não têm na frente uma cesta da sua cor.",
                        "Der Regenbogenkorb nimmt Katzen jeder Farbe, aber nur die, für die vorne kein Korb ihrer Farbe steht.",
                        "Le panier arc-en-ciel prend des chats de toutes les couleurs, mais seulement ceux sans panier de leur couleur devant.");
                default: return null;
            }
        }
    }
}
