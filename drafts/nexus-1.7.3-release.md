# LMMI 1.7.3 — fistfight companions

Prepared on 19 November 2026; updated on 20 November 2026. The 1.4.8 release is published. The 1.5.7 release is built, packaged and published. Native combat and RBM testing remain pending.

Nexus page: https://www.nexusmods.com/mountandblade2bannerlord/mods/6717

## File fields

- Name: Less Menus More Immersion 1.7.3 — Bannerlord 1.4.8
- Version: 1.7.3
- Category: Main files
- Archive: `LessMenusMoreImmersion-v1.7.3-BL1.4.8.zip`
- Game: Bannerlord 1.4.8; War Sails 1.2.8 when enabled

Description:

> Companions now fight unarmed during LMMI fistfights, including companions already following you and late arrivals. Original weapons are restored when the fight ends or you leave the scene. Weapon pickups are disabled during these fights. Street attackers also stop their scripted approach/chase movement before native combat takes over. Save compatible; replace the existing LMMI folder.

The 1.4.8 archive was published on 20 November 2026 as Nexus file 73469. The existing 1.7.2 file for Bannerlord 1.5.7 / War Sails 1.3.7 remains a Main file and the primary download.

Keep the Discord invitation at the beginning of the mod description: https://discord.gg/Uc28fnruM

## Verification

- Production equipment behavior linked into the regression runner: 22 checks passed. Covers present and late companions, late fight participants, re-equipping attempts, original ammunition and item-use flags, unrelated fights, mission cleanup, inactive agents and individual restoration failures. Game objects are doubles; this does not run native combat.
- Release build for .NET Framework 4.7.2 against the installed Bannerlord 1.4.8: zero errors, 18 existing warnings.
- Native assembly loading and Harmony smoke check: all 18 targets patched successfully, including `MissionFightHandler.AddAgentToSide`.
- Archive contains module data, manifest v1.7.3, and matching DLL/PDB; no game assemblies or test files.

The current source retains the prior 1.5 compatibility work. The 1.4.8 build used the five compatibility files from commit `5bc2049` (`CastleCastellan`, `HallPetitions`, `Favors`, `CustomSettlementAccessModel`, `SubModule`) in an isolated build under `obj/BrawlFix/build148`, with the new fistfight code linked from the current source. Original 1.7.1 and 1.7.2 release archives remain available locally.

Before publishing, check a street brawl with an armed follower: unarmed throughout, no weapon pickup, original equipment afterward. Repeat after losing and leaving the scene. Check a normal armed raider fight. Compare the rushing report with and without RBM; clearing scripted movement has not yet been confirmed to resolve its collision or damage behavior.

## Bannerlord 1.5.7 build (20 November 2026)

- Archive: `LessMenusMoreImmersion-v1.7.3-BL1.5.7.zip` in the project root. Published on 20 November 2026 as Nexus file 73470 in Main files. The existing 1.7.2 release remains available and is still the primary download.
- Built from the current project sources, including the existing 1.5 compatibility edits and the fistfight fix, against BUTR Bannerlord.ReferenceAssemblies version 1.5.7.125802 from NuGet.
- Build: net472, 0 errors and 18 existing warnings. The 22 equipment regression checks passed using engine doubles.
- Metadata check: the compiled `Mission.SpawnAgent(AgentBuildData, Boolean, Equipment, ItemObject)` call matches the 1.5.7 reference assembly.
- Packaging: the published 1.7.2 archive supplied the assets; only the manifest version, DLL and PDB were replaced. All seven packaged files were checked. No reference assemblies or game DLLs are bundled.
- Isolated build project, logs and downloaded reference packages are in `C:/Users/Ervins/.codex/visualizations/2026/11/05/01a1ad35-15e7-71f2-a64e-d8bdbf79e703/lmmi157`.
- Native Harmony loading and in-game/RBM checks on 1.5.7 were not run because the installed game is 1.4.8. Reference assemblies contain metadata only.
