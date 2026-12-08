# Roadmap: what is missing, what is needed

Written 2026-12-08 by the planner. Nothing here is decided. The owner picks the order (decision D-003, open).
Sources: `docs/notes/nexus-feedback.md`, `drafts/market-analysis-2026-10-16.md`, `BACKLOG.md`, the code.

## The diagnosis

LMMI 1.7 fills scenes with things that happen **to** the player. Five gaps keep it from the next level.

1. **No reason to come back.** Discovery forces one walk per town. After that the menu is faster for trade, recruits and smithing. At clan tier 5 every lock opens and the mod's first idea ends.
2. **Nobody persists.** Every requester, thief and debtor is a fresh spawn. Help a widow and she is gone. "Being known" is a number, not people.
3. **Standing is hidden.** It changes prices, fines and ambush odds, but the player sees it only in messages. Rule: show every rule where it acts (`docs/principles/show-every-rule.md`).
4. **Companions are furniture.** They follow and walk into fights. Three of eight player reports are about this.
5. **Nothing is scheduled.** Every event is a roll on arrival. The player cannot plan a visit, so a scene is never a destination.

Two more hold back the pace of work:

6. **One 5,300-line file** stages every street event. A new event costs a day. There is one test project.
7. **Two audiences, one configuration.** Roleplayers want the locks. Time-pressed players want the life without errands.

## Themes

Each theme is a release. Each slice is one harness step with its own plan. Sizes: S about a day, M two to three, L a week.

### 1.8 "Faces" (recommended first)

People who remember you, and companions who take part.

- **S1 Brawl rules (S).** MCM choice: fists, clubs or steel. Steel is a crime and people die. Companion stance before a fight: "stay out of this" or "with me". Answers N3, N5, N6.
- **S2 Faces (L).** Each town keeps 3 to 5 named commoners, made from your deeds: the child you found, the debtor you saved, the thug you beat. They return in later events, greet or curse you, bring tips or friends. Saved data: T3.
- **S3 Standing you can see (M).** Crowd reactions by band (a bow, a spat word, children following), a line from the tavern keeper on what the town says, a standing line on the settlement tooltip.
- **S4 Companions in town (M).** Send one to haggle, to listen in the tavern, to watch your back. A companion gets into trouble (a brawl, a debt, the cells) and you find them in the scene.
- **S5 Presets (S).** Three MCM presets: Explorer (locks on), Living towns (locks off), Gentle (no executions, ambushes or treachery).

### 1.9 "Your Own Hall"

The late game, where the mod now goes quiet.

- **H1 Enter as conqueror (M).** After you take a town, walk in: the square decides how it meets you; you choose mercy, tribute or the sack, on foot.
- **H2 Walk your fief (L).** Inspect the garrison, the walls and the granary in the scene. Your steward reports in the hall. Projects start in person.
- **H3 Host a feast (M).** You lay the table: whom you invite and what you serve moves relations. Builds on B9 (`DESIGN_FEAST_MINGLING.md`).
- **H4 Petitioners in the street (S).** In your own town people stop you outside the hall.

### 2.0 "The Calendar"

Scenes become destinations.

- **C1 Market days and fairs (L).** Each town has a market day; fairs come by season. Criers and tavern keepers announce them days ahead. More crowd, rare goods, entertainers, pickpockets.
- **C2 In-person trade (M).** Haggle face to face with the merchant, pick your recruits in the tavern by looking at them, commission the smith. The scene beats the menu by a margin the player can see.
- **C3 Rumours with a clock (M).** Leads that exist only in talk and expire: a caravan route, a lord's secret, a hidden cache.
- **C4 Public justice (S).** Hangings and floggings as scheduled square scenes. Intervene, plead or watch.

### Smaller, any time

- **V1 Village days (M).** A wedding, a hunt with the villagers, a night raid on the granary.
- **K1 Camp at night (M).** Companion talk around the fire, prisoners you can question, a council before battle.
- **A1 After the battle (M).** Walk the field: your wounded, the captured lord, the loot.
- **P1 Ports (M).** War Sails harbours have no life yet.

### Foundation (pays for the rest)

- **F2 Event kit (M).** Move staging helpers out of `StreetEventsBehavior.cs`. One event becomes one small file. The outcome maths becomes engine-free with tests. Do this before S2.
- **F3 Checks we owe.** RBM with our fistfights. The Procedural Scenes bridge. 1.7.4 fixes in game.
- **F4 Translations.** No second language yet.

## Recommended order

1. F3 in-game checks, then release 1.7.4 (the fixes are built).
2. S1 Brawl rules: small, asked for, finishes the most played part.
3. F2 Event kit: makes S2 and every later event cheap.
4. S2 Faces, S3 Standing you can see.
5. S4, S5, then 1.9.

## Open for the owner (D-003)

Which theme first: "Faces", "Your Own Hall" or "The Calendar"? The planner recommends "Faces".
