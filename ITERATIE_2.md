# Iteratie 2 – Bob the Blob

## Doel en veranderingen

Peerfeedback meldde dat de speler aan blokken kon blijven haken. Daarom heeft de speler nu een physics material met nul wrijving en stuitering. `PlayerMovement` controleert alle botsingscontacten, zodat grond- en muurcontacten bij blokhoeken beter worden herkend.

De extra sprong behoudt de horizontale beweging en is na een wall-jump pas weer beschikbaar na landen. Invoer-debuglogs zijn verwijderd. Ook is de bestandsnaam van het camerascript gelijkgemaakt aan de classnaam.

Voor betere prestaties is de actieve Unity-kwaliteit verlaagd van Ultra naar Low.

## Verwerking van feedback

- **Level design:** was te onduidelijk, is aangepast.
- **Dubbele sprong:** bestaande power-up behouden en de wall-jump-inconsistentie aangepakt.
- **Spikes:** bestaand schadegedrag behouden; wel duidelijker zichtbaar gemaakt.
- **Vastzitten aan blokken:** aangepakt met minder wrijving en betere contactherkenning.

## Onderbouwing en controle

Unity beschrijft dat physics materials wrijving en stuitering bepalen. De laagste materiaalcombinatie voorkomt dat de standaardwrijving van een blok de speler laat plakken. Omdat een botsing meerdere contactpunten kan hebben, controleert de code ze allemaal.

Bronnen: [Physics Material 2D](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-physics/physics-material-2d-reference) · [Collision2D.GetContact](https://docs.unity3d.com/6000.1/Documentation/ScriptReference/Collision2D.GetContact.html)

## Uitvoeren

Open `2D Platformer.exe` vanuit de uitgepakte Windows-buildmap en laat de bijbehorende runtimebestanden ernaast staan. Besturing: A/D of pijltjes om te bewegen; W of spatie om te springen.

Code: [GitHub-repository](https://github.com/Elinekempe/Coding-Standards-and-Code-Craft)
