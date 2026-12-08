# Nexus feedback (page 6717), 18 to 30 November 2026

One row per report. Status is what the code does today. "R4 open" means built, not yet checked in game.

| # | Who | Report | Cause (evidence) | Status |
|---|---|---|---|---|
| N1 | Infinikal | Imperial guards in a conquered town insult imperials. | Guard tone read `settlement.Culture`, the founding culture (`GuardDialogsBehavior.Tone`, `CastleCastellan.Resents`, `CastleYardBouts`). | Fixed in step F1: `Contacts/SpeakerCulture.cs`. R4 open. |
| N2 | malicious | Castle Market Towns (Nexus 14182): the castle smithy cannot be discovered. | `HasFeatureAccess` locked `smithy` in castles; a castle scene has no smith. | Fixed in F1: castles never lock town-only features. R4 open (needs that mod). |
| N3 | Friendly0 | Brawl attackers push the player around; punches hit very hard with RBM. | Staged chase movement ran into native combat. RBM damage not checked. | Movement fixed in 1.7.3. RBM damage: unchecked. |
| N4 | Friendly0 | Companions keep weapons in fistfights. | Followers join through `FollowAgentBehavior`. | Fixed in 1.7.3 (`FistfightEquipment`). |
| N5 | Friendly0 | Castle bouts: a companion joins; the opponent attacks a dismissed companion. | Companions stay on `PlayerTeam`; the fight handler makes the opponent that team's enemy (decompiled SandBox 1.5.7). | Fixed in F1: companions leave the team for the bout. R4 open. |
| N6 | Friendly0 | Wants an option for brawls with weapons. | Feature request. | Roadmap, slice S1 (brawl rules). |
| N7 | zoobooloot | Wants events without locked menus; short on time. | No single switch. `Full access clan tier = 0` opens towns but not recruiting or portraits. | Fixed in F1: MCM "Lock settlement menus until explored". R4 open. |
| N8 | overlord39999 | Asks about conflicts with a street mugging mod and Affairs of Calradia. | Owner used both without issues. | No action. |

## What the reports say together

- Five of eight reports are about a fight in a scene. Fights are the most played and the least finished part.
- Three are about companions. Companions have no role in scenes. They walk into whatever happens.
- Two are about access rules meeting other mods or a player's time. Locks need an off switch and must never lock what cannot be found.
- Nobody complained about too much text or too many events.

## Draft reply to zoobooloot (owner posts)

> Yes, from the next version. MCM > Less Menus More Immersion > General > "Lock settlement menus until explored": turn it off and every menu shortcut works as in the base game, while street events, feasts, court, castle life and the camp stay on. Until then: MCM > Automatic Access > "Full access clan tier" = 0 opens the town menus (recruiting still needs the arrangement).
