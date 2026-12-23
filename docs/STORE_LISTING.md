# Store listing texts

Texts to paste into the Play Console and App Store Connect, in the six languages the game speaks.
Each says only what the game does today, in the words the game itself uses. The pictures are in
[store-pictures](store-pictures) (see *Pictures* below).

| Field | Limit | Where |
|---|---|---|
| Title | 30 characters | Play: app name; App Store: name |
| Short | 80 characters | Play: short description |
| Subtitle | 30 characters | App Store |
| Keywords | 100 bytes, commas without spaces | App Store |
| Promo | 170 characters | App Store: promotional text |
| Description | 4,000 characters | both |

**Languages in the consoles**

| Game | Play Console | App Store Connect |
|---|---|---|
| English | English (United States), the default | English (U.S.), the primary |
| Romanian | Romanian | Romanian |
| Spanish | Spanish (Spain) and Spanish (Latin America) | Spanish (Spain) and Spanish (Mexico) |
| Portuguese | Portuguese (Brazil) | Portuguese (Brazil) |
| German | German | German |
| French | French (France) | French |

**Before publishing**
- The last paragraph of each description says that capsules are not sold. Keep it true: nothing random
  may be bought with money or coins ([AGE_RATING.md](AGE_RATING.md)).
- Have a native speaker read Spanish, Portuguese, German and French: nobody has yet.
- Do not add rankings, prices or words like "best" or "free" to the title, the short text or the
  icon: Play's metadata policy refuses them.
- Suggested category: Games > Puzzle on both stores.

**Pictures**

| File in `docs/store-pictures` | Size | Where |
|---|---|---|
| `<language>/google-play/` | 1080 x 1920 | Play: phone screenshots |
| `<language>/app-store-iphone/` | 1320 x 2868 | App Store: 6.9-inch iPhone |
| `<language>/app-store-ipad/` | 2064 x 2752 | App Store: 13-inch iPad |
| `feature-graphic-1024x500.png` | 1024 x 500 | Play: feature graphic, every language |
| `icon-google-play-512.png`, `icon-app-store-1024.png` | 512, 1024 | the store icons |

- Upload the six of a language in their order, 1 to 6.
- They show the real game with a short caption: no rankings, prices, "new" or "free", and no capsules.
- The icon is the one drawn from code (`CiBranding`). When the art changes, make them all again.
- Have a native speaker read the captions too (`tools/StorePictures/make.py`).

To make them again, on an Android emulator with the APK installed and opened once (Git Bash, Python with
Pillow; `work` is any folder outside the repository):

```
adb shell cmd overlay disable com.android.internal.emulation.pixel_7   # a Pixel 7's camera cutout
tools/StorePictures/capture.sh work
dotnet run --project tools/StorePictures/Faces -- work/faces
python tools/StorePictures/make.py work docs/store-pictures
```

## English

**Title**
```
Purrloop: Cat Sort Puzzle
```
**Short**
```
Open crates, ride the belt, and drop every cat into the basket of its color.
```
**Subtitle**
```
Fill baskets, beat the belt
```
**Keywords**
```
marble,conveyor,color,kitten,ball,brain,match,crate,casual,relax,offline,logic,collect
```
**Promo**
```
Tap a crate, watch the cats roll onto the belt, and fill every basket before it jams. New kinds of crates and baskets keep turning up as you play.
```
**Description**
```
Every ball is a cat, and every cat has a basket.

Tap a crate and nine round cats tumble down the funnel onto a looping belt. When a cat passes a basket of its color, it hops in. Fill every basket to win, but watch the belt: if it stays full for a whole lap, the level is lost.

EASY TO LEARN, TRICKY TO MASTER
• Play with one finger: just choose which crate to open next.
• Plan ahead: each crate fills three baskets, and the order matters.
• Fill baskets quickly one after another for bigger combos.

ALWAYS SOMETHING NEW
• More than 20 twists: sleepy crates, frozen crates, fuses, twins, portals, rainbow baskets and more.
• Each one arrives with a short card that shows how it works.
• Levels go on without end, with calm ones between the hard ones.

COLLECT THE CATS
• 24 breeds, from Ginger to the Cosmic Cat. The ones you pick appear on the balls.
• Dress them up with bows, glasses, hats and a crown.
• Travel the Cat Road from the Kitchen to the Moon.

PLAY YOUR WAY
• No lives and no waiting: play as long as you like.
• Levels play without an internet connection.
• Daily missions, a weekly event and a festival every season.
• Magnet, Shuffle and extra slots help when the belt gets crowded.

Purrloop shows ads and offers optional in-app purchases. Capsules with random cats open with yarn won in levels; they are not sold.
```

## Romanian

**Title**
```
Purrloop: sortează pisici
```
**Short**
```
Deschide cutii și du fiecare pisică de pe bandă în coșul de culoarea ei.
```
**Subtitle**
```
Umple coșurile, golește banda
```
**Keywords**
```
puzzle,bile,culori,joc,logica,relaxare,colectie,pisicute,offline,minte,cutii,potrivire
```
**Promo**
```
Atinge o cutie, privește pisicile cum se rostogolesc pe bandă și umple coșurile înainte să se blocheze. Pe drum apar mereu alte feluri de cutii și coșuri.
```
**Description**
```
Fiecare bilă e o pisică, iar fiecare pisică are un coș.

Atinge o cutie și nouă pisici rotunde se rostogolesc prin pâlnie pe o bandă care se tot învârte. Când o pisică trece pe lângă un coș de culoarea ei, sare în el. Umple toate coșurile ca să câștigi, dar ai grijă la bandă: dacă rămâne plină un tur întreg, nivelul e pierdut.

UȘOR DE ÎNVĂȚAT, GREU DE STĂPÂNIT
• Joci cu un singur deget: alegi doar ce cutie deschizi.
• Gândește în avans: fiecare cutie umple trei coșuri, iar ordinea contează.
• Umple coșurile repede, unul după altul, pentru combo-uri mai mari.

MEREU CEVA NOU
• Peste 20 de surprize: cutii adormite, cutii înghețate, fitile, gemene, portaluri, coșuri curcubeu și altele.
• Fiecare vine cu o fișă scurtă care îți arată cum merge.
• Nivelurile continuă fără sfârșit, cu unele liniștite printre cele grele.

ADUNĂ PISICILE
• 24 de rase, de la Roșcată la Pisica cosmică. Cele pe care le alegi apar pe bile.
• Îmbracă-le cu funde, ochelari, pălării și o coroană.
• Mergi pe Drumul pisicilor, de la Bucătărie până pe Lună.

JOACĂ ÎN RITMUL TĂU
• Fără vieți și fără așteptare: joci cât vrei.
• Nivelurile merg și fără internet.
• Misiuni zilnice, un eveniment săptămânal și câte un festival în fiecare anotimp.
• Magnetul, amestecarea coșurilor și locurile în plus te ajută când banda se aglomerează.

Purrloop conține reclame și cumpărături opționale în aplicație. Capsulele cu pisici la întâmplare se deschid cu gheme câștigate în niveluri; nu sunt de vânzare.
```

## Spanish

**Title**
```
Purrloop: ordena gatos
```
**Short**
```
Abre cajas y lleva cada gato de la cinta a la cesta de su color.
```
**Subtitle**
```
Llena cestas y vacía la cinta
```
**Keywords**
```
puzzle,canicas,colores,bolas,gatitos,rompecabezas,logica,relajante,coleccion,offline,cajas
```
**Promo**
```
Toca una caja, mira cómo los gatos ruedan hasta la cinta y llena las cestas antes de que se atasque. Por el camino aparecen nuevos tipos de cajas y cestas.
```
**Description**
```
Cada bola es un gato, y cada gato tiene su cesta.

Toca una caja y nueve gatos redondos caerán por el embudo a una cinta que no deja de girar. Cuando un gato pasa junto a una cesta de su color, salta dentro. Llena todas las cestas para ganar, pero vigila la cinta: si sigue llena durante una vuelta entera, pierdes el nivel.

FÁCIL DE APRENDER, DIFÍCIL DE DOMINAR
• Se juega con un dedo: solo eliges qué caja abrir.
• Piensa con antelación: cada caja llena tres cestas, y el orden importa.
• Llena cestas seguidas, sin pausa, para lograr combos más grandes.

SIEMPRE HAY ALGO NUEVO
• Más de 20 sorpresas: cajas dormidas, cajas congeladas, mechas, gemelas, portales, cestas arcoíris y más.
• Cada una llega con una tarjeta breve que explica cómo funciona.
• Los niveles no se acaban, con algunos tranquilos entre los difíciles.

COLECCIONA GATOS
• 24 razas, y las que elijas aparecen en las bolas.
• Vístelos con lazos, gafas, sombreros y una corona.
• Recorre el camino de los gatos, de la cocina a la Luna.

JUEGA A TU MANERA
• Sin vidas ni esperas: juega todo lo que quieras.
• Los niveles funcionan sin conexión a internet.
• Misiones diarias, un evento semanal y un festival en cada estación.
• Potenciadores que ayudan cuando la cinta se llena.

Purrloop contiene anuncios y compras opcionales en la aplicación. Las cápsulas con gatos al azar se abren con ovillos ganados en los niveles; no se venden.
```

## Portuguese

**Title**
```
Purrloop: organize os gatos
```
**Short**
```
Abra caixas e leve cada gato da esteira até a cesta da cor dele.
```
**Subtitle**
```
Encha as cestas sem travar
```
**Keywords**
```
puzzle,bolinhas,cores,gatinhos,quebra,cabeca,logica,relaxante,colecao,offline,caixas,jogo
```
**Promo**
```
Toque em uma caixa, veja os gatos rolarem até a esteira e encha as cestas antes que ela trave. Pelo caminho aparecem novos tipos de caixas e cestas.
```
**Description**
```
Cada bola é um gato, e cada gato tem a sua cesta.

Toque em uma caixa e nove gatos redondos descem pelo funil até uma esteira que não para de girar. Quando um gato passa por uma cesta da cor dele, ele pula dentro. Encha todas as cestas para vencer, mas fique de olho na esteira: se ela continuar cheia por uma volta inteira, você perde o nível.

FÁCIL DE APRENDER, DIFÍCIL DE DOMINAR
• Jogue com um dedo: é só escolher qual caixa abrir.
• Pense à frente: cada caixa enche três cestas, e a ordem faz diferença.
• Encha uma cesta logo depois da outra para fazer combos maiores.

SEMPRE TEM NOVIDADE
• Mais de 20 surpresas: caixas dormindo, caixas congeladas, pavios, gêmeas, portais, cestas arco-íris e muito mais.
• Cada uma chega com um cartão curto que mostra como funciona.
• Os níveis não acabam, com alguns tranquilos entre os difíceis.

COLECIONE GATOS
• 24 raças, e as que você escolher aparecem nas bolas.
• Vista os gatos com laços, óculos, chapéus e uma coroa.
• Siga o caminho dos gatos, da cozinha até a Lua.

JOGUE DO SEU JEITO
• Sem vidas e sem espera: jogue o quanto quiser.
• Os níveis funcionam sem internet.
• Missões diárias, um evento semanal e um festival em cada estação.
• Reforços que ajudam quando a esteira enche.

Purrloop contém anúncios e compras opcionais no aplicativo. As cápsulas com gatos aleatórios são abertas com novelos ganhos nos níveis; elas não são vendidas.
```

## German

**Title**
```
Purrloop: Katzen sortieren
```
**Short**
```
Öffne Kisten und bring jede Katze vom Band in den Korb ihrer Farbe.
```
**Subtitle**
```
Körbe füllen, Band frei halten
```
**Keywords**
```
puzzle,murmeln,farben,kugeln,logik,denkspiel,entspannen,sammeln,offline,kisten,spiel
```
**Promo**
```
Tippe auf eine Kiste, lass die Katzen aufs Band rollen und fülle die Körbe, bevor es sich staut. Unterwegs warten neue Arten von Kisten und Körben.
```
**Description**
```
Jede Kugel ist eine Katze, und jede Katze hat ihren Korb.

Tippe auf eine Kiste, und neun runde Katzen purzeln durch den Trichter auf ein Band, das immer im Kreis läuft. Kommt eine Katze an einem Korb ihrer Farbe vorbei, springt sie hinein. Fülle alle Körbe, um zu gewinnen, aber behalte das Band im Auge: Bleibt es eine ganze Runde lang voll, ist das Level verloren.

LEICHT ZU LERNEN, SCHWER ZU MEISTERN
• Mit einem Finger spielbar: Du entscheidest nur, welche Kiste du öffnest.
• Denk voraus: Jede Kiste füllt drei Körbe, und die Reihenfolge zählt.
• Fülle Körbe schnell nacheinander für größere Combos.

IMMER ETWAS NEUES
• Über 20 Überraschungen: schlafende Kisten, gefrorene Kisten, Zündschnüre, Zwillinge, Portale, Regenbogenkörbe und mehr.
• Zu jeder gibt es eine kurze Karte, die zeigt, wie sie funktioniert.
• Endlos viele Level, mit ruhigen zwischen den schweren.

SAMMLE KATZEN
• 24 Rassen: Die du auswählst, erscheinen auf den Kugeln.
• Zieh ihnen Schleifen, Brillen, Hüte und eine Krone an.
• Folge dem Katzenweg von der Küche bis zum Mond.

SPIEL, WIE DU WILLST
• Keine Leben, keine Wartezeit: Spiel, so lange du möchtest.
• Die Level laufen ohne Internetverbindung.
• Tägliche Missionen, ein Wochenevent und ein Festival in jeder Jahreszeit.
• Booster helfen, wenn es auf dem Band eng wird.

Purrloop enthält Werbung und optionale In-App-Käufe. Kapseln mit zufälligen Katzen öffnest du mit Wollknäueln, die du in Leveln gewinnst; sie werden nicht verkauft.
```

## French

**Title**
```
Purrloop : trie les chats
```
**Short**
```
Ouvre des caisses et guide chaque chat du tapis vers le panier de sa couleur.
```
**Subtitle**
```
Remplis les paniers à temps
```
**Keywords**
```
puzzle,billes,couleurs,boules,chatons,logique,detente,collection,offline,caisses,tri,jeu
```
**Promo**
```
Touche une caisse, regarde les chats rouler sur le tapis et remplis les paniers avant qu'il ne se bloque. De nouvelles caisses t'attendent en chemin.
```
**Description**
```
Chaque boule est un chat, et chaque chat a son panier.

Touche une caisse et neuf chats tout ronds dévalent l'entonnoir jusqu'à un tapis qui tourne en boucle. Quand un chat passe devant un panier de sa couleur, il saute dedans. Remplis tous les paniers pour gagner, mais surveille le tapis : s'il reste plein pendant un tour entier, le niveau est perdu.

FACILE À APPRENDRE, DIFFICILE À MAÎTRISER
• Se joue d'un doigt : choisis simplement la caisse à ouvrir.
• Anticipe : chaque caisse remplit trois paniers, et l'ordre compte.
• Remplis les paniers coup sur coup pour de plus gros combos.

TOUJOURS DU NOUVEAU
• Plus de 20 surprises : caisses endormies, caisses gelées, mèches, jumelles, portails, paniers arc-en-ciel et bien d'autres.
• Chacune arrive avec une petite carte qui montre comment elle marche.
• Des niveaux sans fin, avec des moments calmes entre les plus durs.

COLLECTIONNE LES CHATS
• 24 races : celles que tu choisis apparaissent sur les boules.
• Habille-les avec des nœuds, des lunettes, des chapeaux et une couronne.
• Suis la route des chats, de la cuisine jusqu'à la Lune.

JOUE À TON RYTHME
• Pas de vies, pas d'attente : joue autant que tu veux.
• Les niveaux fonctionnent sans connexion internet.
• Des missions chaque jour, un événement chaque semaine et un festival à chaque saison.
• Des bonus t'aident quand le tapis se remplit.

Purrloop contient des publicités et des achats intégrés facultatifs. Les capsules avec des chats au hasard s'ouvrent avec des pelotes gagnées dans les niveaux ; elles ne sont pas vendues.
```
