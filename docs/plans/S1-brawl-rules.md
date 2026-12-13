# Plan: S1 brawl rules and companion stance

Decisions: D-003, D-005, D-006. Facts: `docs/engine-facts.md`, `docs/notes/nexus-feedback.md` (N5, N6). Plan-check: not required (gatekeeper: HARNESS NO, GRILL-ME YES, questions settled below).

## Goal
The player chooses how street brawls are fought (fists, clubs or steel) and whether companions join. Default behaviour does not change.

## Not in scope
- Castle yard bouts and the camp spar keep their own rules.
- The watch does not react to a steel brawl. No new Harmony patch. No saved data.

## Steps
1. **Pure rules.** New `Behaviors/BrawlRules.cs`, engine-free (no `TaleWorlds` or `SandBox` usings):
   - `internal enum BrawlRules { Fists = 0, Clubs = 1, Steel = 2 }`.
   - `internal static class BrawlRulesMath`: `FromSetting(int)` (below 1 is Fists, 1 is Clubs, above 1 is Steel); `StandingCost(BrawlRules, int deaths)` = -2 per death under Steel, else 0; `CrimeCost(BrawlRules, int deaths)` = 5 per death under Steel, capped at 30, else 0.
   **Done when** the file compiles in the test project (R1).
2. **Equipment owner.** `Behaviors/FistfightEquipment.cs`. `Begin` gains optional parameters after `opponents`: `BrawlRules rules = BrawlRules.Fists, bool companionsJoin = true, Func<Agent, bool, bool>? arm = null, Action<Agent>? standAside = null, Action<Agent>? comeBack = null`. `arm(agent, club)` hands out a weapon and returns false if it could not. Keep the file free of new engine types so the test doubles still compile.
   - Fists: exactly as today (repeated disarm on every tick, item use disabled).
   - Clubs: save the fighter's equipment and remove his weapons once, leave `IsItemUseDisabled` unchanged, then `arm(agent, true)`. If `arm` is null or returns false, fall back to the Fists treatment for that agent. Never strip the club on later ticks.
   - Steel: an armed fighter is not touched. An opponent with no weapon is saved once and gets `arm(agent, false)`. Companions keep their weapons. Nobody on the player's side is handed a weapon.
   - Followers (`IsPlayerCompanion`) when `companionsJoin` is false: call `standAside(agent)` once per agent, from `OnMissionTick` only, never from `Begin`. Under Fists and Clubs still disarm them (no club). Under Steel leave their weapons.
   - Followers when `companionsJoin` is true: same kit as the player side.
   - Late joiners (`OnJoiningFight`, `OnAgentBuild`) get the kit of the active rules.
   - `Restore`: as today (weapons and item-use flag back for every saved agent), then `comeBack()` once if anyone stood aside, then clear all state. A given weapon is removed by the existing restore loop.
   **Done when** the 22 existing checks pass unchanged and the new checks of step 7 pass (R1).
3. **Shared bench.** New `Behaviors/FightBench.cs`: `internal static class FightBench` with `StandAside(Mission mission, Agent agent, Dictionary<Agent, Team> saved)` and `ComeBack(Dictionary<Agent, Team> saved)`. Move the bodies from `CastleYardBouts.Bench` / `Unbench` (team `new Team(MBTeam.InvalidTeam, BattleSideEnum.None, mission)`, watch state Patrolling, `InvalidateTargetAgent`, one log line on first bench, restore only active agents). `CastleYardBouts` calls the shared helper; its behaviour does not change. **Done when** `CastleYardBouts.cs` holds no team code of its own (R1).
4. **Arms.** New `Behaviors/BrawlArms.cs`: `internal static bool Give(Agent agent, bool club)`. Club: `wooden_sword_t1`, else `peasant_hammer_1_t1`. Steel: a random one of `peasant_hatchet_1_t1`, `peasant_sickle_1_t1`, `peasant_hammer_1_t1`. Equip in `EquipmentIndex.Weapon0` and wield, the way `CastleYardBouts.Arm` does (copy its calls; no shield). Return false when no item is found or equipping throws (log it). These ids exist in the 1.5.7 game data. **Done when** it compiles (R1).
5. **Entry point.** `Behaviors/StreetEventsBehavior.cs`, method `Fistfight` only (find it with `grep -n "internal static bool Fistfight"`; read about 60 lines; never read the whole file). Add a last parameter `bool sparring = false`. `Behaviors/CampBehavior.cs` (the one `Fistfight` call) passes `sparring: true`.
   - `rules` = Fists when `sparring`, else `BrawlRulesMath.FromSetting(LmmiSettingsProvider.BrawlRules)`. `companionsJoin` = true when `sparring`, else `BrawlStance.CompanionsJoin`.
   - Pass `rules`, `companionsJoin`, `BrawlArms.Give`, and closures over a local `Dictionary<Agent, Team>` and `FightBench` to `equipment.Begin`.
   - `StartCustomFight(... isItemUseDisabled: rules == BrawlRules.Fists ...)`.
   - In the end callback, after `equipment.Restore()` and before `onEnd(won)`: under Steel, count foes with `State == AgentState.Killed`. If any and `Settlement.CurrentSettlement` is not null: `TownStandingBehavior.Adjust(settlement, StandingCost, "blood in the street")`, `ChangeCrimeRatingAction.Apply(settlement.MapFaction, CrimeCost)` when the faction is not null, one yellow `InformationManager.DisplayMessage` with `{=lmmi_brawl_blood}Blood in the street: {DEAD} dead. {SETTLEMENT} will remember it, and so will the watch.`, and one `LmmiLog.Info` line. Wrap in try/catch with `LmmiLog.Error`.
   - Log the rules and the stance in the existing "Street: fistfight" info line.
   **Done when** the build has 0 errors and no new warnings (R1).
6. **Stance and settings.**
   - New `Behaviors/BrawlStance.cs`: `internal static class BrawlStance` with `CompanionsJoin` (an override set by talk, valid only while `Settlement.CurrentSettlement?.StringId` equals the id it was set in; otherwise `LmmiSettingsProvider.CompanionsJoinBrawls`), `Set(bool)`, and `AddDialogs(CampaignGameStarter starter)`.
   - Dialogue on a companion (`Hero.OneToOneConversationHero` is a player companion in the main party, `Settlement.CurrentSettlement != null`, `Mission.Current != null`, `LmmiSettingsProvider.EnableStreetEvents`), from `hero_main_options`, the way `ContactsBehavior.cs` line 84 adds a player line:
     - when companions join: player `{=lmmi_brawl_stance_out}If there's trouble here, stay out of it.` Reply `{=lmmi_brawl_stance_out_resp}As you say. I'll keep my hands to myself.` or `{=lmmi_brawl_stance_out_resp_2}If you're sure. I'll watch from the side.` Then back to `hero_main_options`.
     - when they stay out: player `{=lmmi_brawl_stance_in}If there's trouble here, back me up.` Reply `{=lmmi_brawl_stance_in_resp}Gladly. I was hoping you'd say that.` or `{=lmmi_brawl_stance_in_resp_2}With you, then. Whatever comes.`
     - Use `Flavor.Pick` for the two replies. The consequence only calls `BrawlStance.Set`. It changes no team.
   - Call `BrawlStance.AddDialogs(starter)` from `StreetEventsBehavior.OnSessionLaunched` (one line, in its own try/catch).
   - `Settings/LmmiSettingsProvider.cs`: `BrawlRules` (int, 0 to 2, default 0) and `CompanionsJoinBrawls` (bool, default true), next to `StreetAmbushPercent` in the same MCM group. Copy the pattern of that setting (constant, `_values` default, getter, `AddInteger` / `AddBool`). Hints: rules = "How street brawls are fought. 0 = fists (default). 1 = clubs: everyone gets a wooden weapon, nobody dies. 2 = steel: everyone fights with what they carry, people die, and each death costs you standing in the town and adds to your crime rating. Castle bouts and camp sparring keep their own rules." Join = "ON (default): companions who follow you into a settlement join your street brawls, under the same rules. OFF: they stand aside. You can also tell a companion in the scene; that lasts until you leave the settlement."
   **Done when** the build has 0 errors (R1).
7. **Tests and text.**
   - `tests/FistfightEquipment.Tests`: link `Behaviors/BrawlRules.cs`. Add checks, written from this plan and not from the code: Clubs gives each fighter one club and keeps it across three ticks; Clubs restore returns the original weapons and flag; Clubs with a failing `arm` leaves the fighter bare-handed with item use disabled; Steel leaves armed fighters untouched; Steel arms an unarmed opponent once and restore leaves him unarmed; with `companionsJoin` false `standAside` is called exactly once per follower and not from `Begin`, and `comeBack` once on restore; the cost functions (Fists 0, Clubs 0, Steel -2 and 5 per death, crime capped at 30). Extend `GameStubs.cs` only as far as needed.
   - Add every new `lmmi_brawl_*` id to `_Module/ModuleData/Languages/std_module_strings_xml.xml` as `<string id="..." text="..." />` next to other `lmmi_` entries. Find the place with `grep -n "lmmi_castle_spar_begin" <file>`; never read or print the whole file.
   **Done when** `dotnet run --project tests/FistfightEquipment.Tests -c Release` prints PASS with more than 22 checks, and `python tools/extract_localization_strings.py` lists no missing `lmmi_` id (R1, R2).

## Risks and limits
- Thread or order rule: no team change inside a conversation callback. Benching runs from `OnMissionTick` only. `BrawlStance.Set` changes a flag only.
- Under Steel, event code after the fight may meet dead actors. Do not rework events. Existing handlers are wrapped in try/catch.
- Save or schema impact: none. Two MCM values live in MCM's own json.
- Work limit: each rule treatment runs once per agent per fight, except the Fists disarm, which repeats per tick as today.

## Verify
- R1: `dotnet build LessMenusMoreImmersion.csproj -c Debug -p:ModuleId= -nologo -v q` (0 errors, 32 warnings or fewer). `dotnet run --project tests/FistfightEquipment.Tests -c Release`.
- R2: `python tools/extract_localization_strings.py`. L4: `python scripts/check_conventions.py`.
- R4 (owner, later): a street brawl under each rule with a companion; stance by MCM and by talk; a death under steel shows the message.

## Open questions for the owner
- Steel costs: -2 standing and +5 crime per death (crime capped at 30). Recommended as written; D-006 is proposed.

## Settled findings
- S1 - Gatekeeper: steel costs are an owner choice - settled as proposed D-006 - off by default, two constants in `BrawlRules.cs`.
- S2 - Gatekeeper: re-teaming in a conversation callback - fixed by design - benching only from `OnMissionTick`; the dialogue sets a flag.
- S3 - Gatekeeper: stance when the MCM value changes mid-game - settled - the MCM value applies from the next fight; a spoken stance wins until the player leaves the settlement.
- S4 - Review (Opus): Steel armed any unarmed fighter, the player and companions included; the plan says opponents only - fixed - `_opponents` set in `FistfightEquipment`; the join patch passes `isPlayerSide`; three new checks.
- S5 - Review: two collections tracked the benched agents and `comeBack` took an agent it ignored - fixed - `comeBack` is one `Action`, called once.
- S6 - Review: `BrawlArms.Item` swallowed an exception - fixed - it logs. The second guard in `TryArm` stays: a delegate boundary, and the tests pass a throwing delegate.
- S7 - Review: `CountTheDead` counts only `AgentState.Killed`; whether a town fight kills or only knocks out is unchecked - open for R4 - recorded in `docs/engine-facts.md` under Unchecked.
- S8 - Review: tests missed late joiners, steel with companions joining, and the mission-end and handler-over paths - fixed - 9 checks added (54 in total).
