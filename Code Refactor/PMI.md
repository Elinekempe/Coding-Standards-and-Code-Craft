# PMI-reflectie

## Plus

- De refactor van `WonGameScript` vervangt herhaalde `GetComponent<SpriteRenderer>()`-aanroepen door een eenmaal gecachte `spriteRenderer`-referentie.
- De refactor van `CoinCollection` maakt muntverzameling overzichtelijker door zowel gewone als geheime munten via een gezamenlijke `CollectCoin`-methode te verwerken.
- Openings- en slothaakjes staan consequent op de volgende regel.
- Private velden en methodes gebruiken camelCase; publieke velden en functies gebruiken PascalCase.
- Afwijkende of overbodige comments zijn verwijderd, terwijl bestaande Unity-workflowlogica behouden blijft.
- Alle callsites van het publieke muntenveld zijn bijgewerkt van `coin` naar `Coin`.

## Minus

- De refactor is bewust beperkt gehouden om het oorspronkelijke gedrag niet te veranderen.
- Het vervangen van `coin` door `Coin` is een API-naamwijziging die extra callsite-controles en tests vereist.
- Er zijn geen losse unit tests toegevoegd, waardoor de controle vooral via Unity Play Mode met handmatige scenarios moet plaatsvinden.

## Interessant

- Een kleine helpermethode geeft in `CoinCollection` de gedeelde muntactie weer, terwijl het onderscheid tussen gewone en geheime muntentellers intact blijft.
- Door alleen de structuur te veranderen en niet de gebruikte condities of tellerwaarden, blijven beide scripts functioneel gelijk aan hun originele versies.

## Bronnen

- HKU Conventions: https://hku.instructure.com/courses/2927/pages/codesnippet-conventions
- Naamgevingsconventies: https://www.freecodecamp.org/news/snake-case-vs-camel-case-vs-pascal-case-vs-kebab-case-whats-the-difference/
- Unity Manual, Components: https://docs.unity3d.com/Manual/Components.html
- Unity Scripting API, `MonoBehaviour.GetComponent`: https://docs.unity3d.com/ScriptReference/GameObject.GetComponent.html
