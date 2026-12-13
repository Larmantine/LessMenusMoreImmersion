# Engine facts (verified)

Each fact was checked in the game or its assemblies. Add a fact only with its evidence. Game: Bannerlord v1.5.7 (installed), v1.4.8 (older build).

## Paths

- Game: `C:\Program Files (x86)\Steam\steamapps\common\Mount & Blade II Bannerlord`.
- Installed mod: `<game>\Modules\LessMenusMoreImmersion`.
- Live log and crash reports (RickLauncher): `<game>\Modules\RickLauncherData\Mount & Blade II Bannerlord_270d4e21\Documents\Logs\lmmi.log`. Not under Documents.
- No decompiled sources are kept. Decompile on demand with `%USERPROFILE%\.dotnet\tools\ilspycmd.exe`, or read metadata by reflection.

## Harmony and load order

- Patching a method of `Agent` at module load runs Agent's static constructor too early. Every cached action index is then wrong for the session. Symptom: folded characters in menus and the encyclopedia. Evidence: playtest 2026-10-01.
- Fix: apply such patches at the first mission (`HiredBeatDownPatch.ApplyLate` from `SubModule.OnMissionBehaviorInitialize`).
- Never create `ActionIndexCache` in a static initializer reachable at load.
- Runtime texture creation was suspected of the same symptom and cleared. The camp icon loads a texture at runtime on the map and works.

## Combat

- `MortalityState.Immortal` zeroes all damage in `Agent.HandleBlow` (1.4.8). For "hurt, not knocked out" use `HiredBeatDownPatch.Guarded` / `AlsoGuarded`.
- A fight started through `MissionFightHandler` pulls in followers. `FistfightEquipment` patches `MissionFightHandler.AddAgentToSide` to disarm late joiners.

## Version differences (1.4.8 to 1.5.7)

- `Hideout.IsSpotted` is gone. Use `Settlement.IsVisible`. Evidence: build against 1.5.7, 2026-11-13.
- Register a replacement model with `starter.AddModel<SettlementAccessModel>(...)` (generic overload).
- `Mission.SpawnAgent(AgentBuildData, bool, Equipment, ItemObject)` is the 1.5.7 signature.
- `MobileParty.Position` is a `CampaignVec2`. Use `.ToVec2()`. `MobileParty.Bearing` is a `Vec2`.

## UI

- The map bar is data-driven (`MapNavigationHandler.OnCreateElements`). Insert the camp element after Party. Appending after Kingdom breaks the end cap.
- `LoadingWindow.EnableGlobalLoadingWindow()` / `DisableGlobalLoadingWindow()` are static in `TaleWorlds.Engine`.

## Other mods

- Procedural Scenes (Nexus 14407, module id `ProceduralScenes`) is obfuscated. Only metadata is readable. Internal static `ProceduralBattleSceneGenerator.TryGenerate(Vec2, out string sceneName, out string error)` and static `EncounterCoordinates` / `EncounterDirection`. It patches `SandBoxMissions.OpenBattleMission` and `OpenCaravanBattleMission`. Our bridge is untested in game.

## Unchecked (do not rely on these)

- Whether our fistfights behave under RBM (Realistic Battle Mod). A player reports very high punch damage.
- Whether the Procedural Scenes bridge sets the coordinates the generator reads.
- Whether a fighter cut down in a town street fight ends as `AgentState.Killed` or only unconscious. The steel brawl costs count `Killed` only.
- Whether a companion taken off the player's team stays off it for a whole street fight (castle bouts re-check every tick; street brawls bench once).

## Tools (checked 2026-12-08)

- Codex CLI 0.162.1 with the ChatGPT account refuses its configured default model `gpt-6.2-sol` ("not supported when using Codex with a ChatGPT account"). Evidence: `artifacts/agent-runs/20261208T181833Z-63136-S1-brawl-01-codex.out`. Until the owner names a working model, reviews run on a fresh Claude subagent of a different model than the coder.
- Game item ids that exist in 1.5.7 data: `wooden_sword_t1`, `wooden_2hsword_t1`, `practice_spear_t1`, `peasant_hatchet_1_t1`, `peasant_sickle_1_t1`, `peasant_hammer_1_t1`, `peasant_pitchfork_1_t1`, `peasant_maul_t1`.
