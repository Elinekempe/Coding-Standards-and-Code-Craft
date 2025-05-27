# Testrapport – 2D Platformer Game

## 1. Doel van de test
Het doel van deze testsessie was het controleren van de kernfunctionaliteit van de eerste versie van de game. Hierbij lag de nadruk op de volgende onderdelen:

- Wall jump mechaniek  
- Coin collection  
- Dubbele sprong (extra jump)

## 2. Verwachte functionaliteit

| Functionaliteit   | Verwacht gedrag                                                                 |
|-------------------|----------------------------------------------------------------------------------|
| Wall jump         | Speler kan vanaf een muur omhoog springen, mits tegen de muur aangeleund        |
| Coin collection   | Speler verzamelt een coin bij aanraking; coin verdwijnt, score verhoogt         |
| Extra sprong      | Speler mag één extra sprong uitvoeren in de lucht, behalve na een wall jump     |

## 3. Uitgevoerde tests en resultaten

### Wall jump
- ✅ Wall jump activeert correct na aanleunen tegen een muur.
- ⚠️ Er is een korte "input freeze" geïmplementeerd zodat de jump consequent uitvoert – dit werkt functioneel, maar voelt soms onbedoeld stroef aan.
- ❌ Bug gedetecteerd: wanneer de speler exact op de hoek van grond én muur staat (collision overlap), faalt het springen of gebeurt het inconsistent.

### Coin collection
- ✅ Coins worden correct verzameld en verdwijnen visueel.
- ✅ Score verhoogt zoals verwacht.
- ❌ Geen bugs vastgesteld.

### Extra sprong
- ✅ Eén extra sprong is beschikbaar zolang de speler zich in de lucht bevindt.
- ✅ Reset correct bij grondcontact.
- ❌ Af en toe wordt de extra sprong gedaan wanneer de speler net tegen een muur springt, wat niet de bedoeling is.

## 4. Conclusie
De kernfunctionaliteiten werken in grote lijnen zoals bedoeld. De wall jump vereiste echter extra aandacht vanwege edge cases rondom collision detectie bij muurranden.

## 5. Aanbevelingen
- Fine-tunen van wall jump inputvertraging voor een natuurlijker gevoel.
- Mogelijk toevoegen van visuele feedback bij wall contact voor duidelijkere spelerinteractie.
