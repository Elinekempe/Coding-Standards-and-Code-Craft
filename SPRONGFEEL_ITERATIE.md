# Eerste iteratie: springbesturing

## Gekozen onderwerp

Ik verdiep me in het gevoel en de betrouwbaarheid van springen in een 2D-platformgame. Een sprong die net voor een landing wordt ingedrukt, of vlak na het verlaten van een richel, kan anders onbedoeld mislukken.

## Uitwerking

De eerste variant voegt twee korte toleranties toe aan `PlayerMovement`: een sprong wordt maximaal 0,15 seconde onthouden vóór de landing (jump buffer), en kan maximaal 0,1 seconde na het verlaten van een rand nog starten (coyote time). De bestaande spring-, wall-jump- en power-up-logica blijft behouden. Deze tijden zijn bewust eenvoudige startwaarden en moeten nog in het spel worden getest en afgesteld.

## Onderzoeksvraag

**Hoe kan ik springen vergevingsgezinder maken zonder dat de speler het gevoel krijgt dat een sprong automatisch of onnauwkeurig wordt?**

## Wat ik uit het onderzoek haal

Bij platformgames hangt een sprong niet alleen af van de hoogte of snelheid, maar ook van het precieze moment waarop de speler de knop indrukt. Als de game die input slechts op één exact moment accepteert, kan een kleine timingfout voelen alsof de besturing niet reageert. In het boek *Game Feel* beschrijft Steve Swink gamegevoel als een belangrijk, bewust te ontwerpen onderdeel van interactie; het gaat dus niet alleen om wat een mechaniek doet, maar ook om hoe de speler de respons ervaart.

Een concreet voorbeeld is *Celeste*. De ontwikkelaar Maddy Thorson beschreef verschillende kleine “game-feel”-technieken. Twee daarvan zijn direct relevant:

- **Coyote time**: na het verlaten van een richel kan de speler nog heel even springen. De speler krijgt hierdoor iets meer ruimte voor een late input.
- **Jump buffering**: een sprong die net vóór het landen wordt ingedrukt, wordt kort onthouden en uitgevoerd zodra springen weer mogelijk is. Dit helpt bij een vroege input.

De technieken helpen dus bij twee verschillende timingfouten: te laat en te vroeg. Ze geven geen nieuwe bewegingsactie aan de speler, maar maken de bestaande springactie betrouwbaarder. Dat past bij dit project, waar springen en kleine platformen al centraal staan. De voorbeelden zijn ontwerpprincipes, geen universele instellingen: een tolerantie die in één game goed voelt, hoeft niet bij een andere snelheid of moeilijkheid te passen.

## Vertaling naar deze eerste variant

Ik heb beide vensters klein gehouden: 0,1 seconde coyote time en 0,15 seconde jump buffer. Dit zijn startwaarden om mee te experimenteren, geen waarden die ik als “de juiste” uit het onderzoek overneem. De springbuffer blijft actief zolang de speler de sprong nog niet kon uitvoeren; na een normale sprong, wall jump of beschikbare power-up-sprong wordt de opgeslagen input verbruikt.

Mijn eerste ontwerpkeuzes zijn daarom:

1. De hulp moet de bestaande springknop ondersteunen, niet een nieuwe actie toevoegen.
2. De speler krijgt maar een kort tijdvenster, zodat timing en precisie nog steeds belangrijk blijven.
3. Beide kanten van het landingsmoment worden getest: springen vlak vóór landen en vlak na een richel.


## Bronnen

- Steve Swink, *Game Feel: A Game Designer's Guide to Virtual Sensation* (2008): [Google Books](https://books.google.com/books/about/Game_Feel.html?id=3oFjDwAAQBAJ).
Van de bibliotheek. 
- GameSpot, [“Celeste Dev Explains How They Made Their Game Feel So Good”](https://www.gamespot.com/articles/celeste-dev-explains-how-they-made-their-game-feel/1100-6474775/) (2020), over onder meer coyote time en jump buffering in *Celeste*.
- Coyote Time!, [Game](https://agentnam.itch.io/coyote-time-demo)

## Github
[Github page](https://github.com/Elinekempe/Coding-Standards-and-Code-Craft)