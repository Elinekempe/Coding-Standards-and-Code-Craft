# Game Design Document: 2D Platformer "Leap Of Faith" (Nederlandse versie)

## 1. Project Concept

### Game Overzicht
"Leap Of Faith" is een 2D platformspel waarbij spelers een blob-personage besturen dat zich door steeds uitdagendere levels beweegt. De kern van het spel draait om het ontwijken van vijanden, het vermijden van obstakels en zo lang mogelijk overleven terwijl de moeilijkheidsgraad geleidelijk toeneemt.

### Kern Gameplay Elementen:
- **Spelerbesturing**: WASD voor beweging met springmechanica
- **Basis Gameplay**: Vijanden ontwijken en het level overleven
- **Progressie**: Levels worden moeilijker naarmate de speler vordert
- **Game Over**: Wordt getriggerd door aanraking met spikes of vijanden

## 2. Technologie Stack

### Tools en Technologieën:
- **Game Engine**: Unity (optimaal voor 2D games met sterke physics en particlesystemen)
- **Programmeertaal**: C# (native Unity ondersteuning, robuust voor gamelogica)
- **IDE**: Visual Studio Community (gratis, uitstekende Unity-integratie)
- **Versiebeheer**: Git met GitHub (voor team samenwerking)
- **Art Tools**: Aseprite voor pixel art, Bosca Ceoil voor simpele geluidseffecten

### Reden voor Keuze:
- Unity biedt ingebouwde 2D physics, animatiesystemen en cross-platform ondersteuning
- C# biedt prestaties en flexibiliteit voor game mechanics
- Visual Studio biedt uitstekende debugtools voor game ontwikkeling
- GitHub maakt effectieve team samenwerking mogelijk

## 3. Scrum Implementatie

### Projectstructuur:
- **Daily Stand-ups**: 15-minuten meetings elke ochtend om voortgang te bespreken
- **Sprint Planning**: Wekelijkse planningssessies elke maandag
- **Sprint Reviews**: Demo van voltooide werkzaamheden elke vrijdag
- **Retrospectives**: Evaluatie van procesverbeteringen na elke sprint

### Scrum Board Structuur:
```
| Backlog | To Do | In Progress | Testing | Done |
```

### Projecttijdlijn (Sprint Opbouw):

#### Sprint 1 (3 dagen):
- Implementatie spelerbeweging (WASD + springen)
- Basis level platform opzet
- **Definition of Done**: Speler kan bewegen en springen op platforms

#### Sprint 2 (3 dagen):
- Vijand spawn systeem
- Verzamelbare items implementatie
- **Definition of Done**: Basis game objecten verschijnen in level

#### Sprint 3 (3 dagen):
- Collision detection (dood door vijanden/spikes)
- Scoresysteem voor verzamelbare items
- **Definition of Done**: Speler kan doodgaan en items verzamelen

#### Sprint 4 (3 dagen):
- Implementatie geluidseffecten
- Basis UI (score, level indicator)
- **Definition of Done**: Audio feedback en UI elementen functioneel

#### Sprint 5 (3 dagen):
- Particle effects systeem
- Game over scherm
- Pause menu functionaliteit
- **Definition of Done**: Afwerkings-elementen compleet, game loop functioneel

## 4. User Stories

### Prioriteit 1 (Kern Gameplay):
1. Als speler wil ik mijn personage kunnen besturen met WASD toetsen zodat ik door het level kan navigeren
2. Als speler wil ik kunnen springen zodat ik hogere platforms kan bereiken
3. Als speler wil ik vijanden zien die ik moet ontwijken
4. Als speler wil ik dat het game over gaat als ik gevaren aanraak

### Prioriteit 2 (Game Features):
5. Als speler wil ik verzamelbare items voor extra uitdaging
6. Als speler wil ik dat de moeilijkheid toeneemt naarmate ik vorder
7. Als speler wil ik geluidseffecten bij belangrijke acties

### Prioriteit 3 (Afwerking):
8. Als speler wil ik visuele effecten bij het verzamelen van items of doodgaan
9. Als speler wil ik een pause menu om pauzes te nemen
10. Als speler wil ik makkelijk opnieuw kunnen beginnen na doodgaan

## 5. Projectstructuur

### Maporganisatie (Unity):
```
Assets/
  ├── Scripts/
  ├── Prefabs/
  ├── Scenes/
  ├── Art/
  │   ├── Sprites/
  │   └── UI/
  ├── Audio/
  └── Materials/
```

### Teamrollen:
- **Lead Developer**: Implementeert kern game systemen
- **Game Designer**: Maakt levels en balanceert gameplay
- **Artist**: Maakt sprites en visuele assets
- **Sound Designer**: Maakt en implementeert audio
- **Scrum Master**: Begeleidt het agile proces

## 6. Voortgangsvolging

### Methoden:
- GitHub project board voor taakvolging
- Wekelijkse builds voor testing
- Burndown charts om sprintvoortgang te visualiseren
- Dagelijkse Slack updates voor communicatie op afstand

### Succescriteria:
- Werkend prototype na Sprint 3
- Alle kern gameplay geïmplementeerd voor Sprint 4
- Afgewerkte game klaar voor Sprint 5

## 7. Risicobeheer

### Potentiële Risico's:
1. Physics bugs in platformmechanica
   - Oplossing: Uitgebreid playtesten, simpele collision shapes
2. Performance issues met particle effects
   - Oplossing: Gebruik Unity's object pooling
3. Scope creep door extra features
   - Oplossing: Strikte focus op geprioriteerde backlog

## 8. Extra Features (Optioneel/Post-MVP)
- Meerdere personage skins
- Online leaderboards
- Level editor functionaliteit
- Speciale power-ups

Dit document dient als blauwdruk voor de ontwikkeling van "Leap Of Faith" en zorgt dat alle teamleden de visie, technische aanpak en ontwikkelingsproces begrijpen. We zullen dit document regelmatig evalueren en bijwerken tijdens de ontwikkeling.