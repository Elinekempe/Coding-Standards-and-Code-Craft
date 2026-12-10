# Instructies

## Project starten

1. Installeer Unity Hub en open deze projectmap via **Open Project**.
2. Gebruik Unity 6000.0.49f1, zoals vermeld in `ProjectSettings/ProjectVersion.txt`, of kies een compatibele Unity 6000-versie.
3. Open in Unity de scene **Level_1**.
4. Klik op de Play-knop bovenaan de Unity Editor.

## Bediening

- **A / D** of linker/rechter pijltjestoets: horizontaal bewegen.
- **Spatie / W**: springen.
- Verzamel gewone munten en geheime munten door ertegenaan te lopen.
- Raak het zichtbare portaal aan om te winnen.
- Druk op Spatie in het win- of verlies-scherm om het spel te herstarten.

## Gerefactorde scripts gebruiken

Open in het Unity-project:

- `Assets/Scripts/CoinCollection.cs`
- `Assets/Scripts/WonGameScript.cs`


## Wat testen

1. Verzamel een gewone munt en controleer dat het muntenteller met één stijgt.
2. Verzamel een geheime munt en controleer dat `SecretCoin` met één stijgt.
3. Controleer dat het muntgeluid wordt afgespeeld en dat het muntobject verdwijnt.
4. Raak het portaal aan en controleer het winnende scherm en `YOU WIN`.
5. Druk op Spatie en controleer dat munten, scherm en tijd opnieuw worden gereset.
