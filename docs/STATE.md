# Current state (read this first, keep it under 40 lines)

Updated: 2026-12-08 (meta-harness-01, F1).

**Branch:** `beingKnown`. Pushed up to `5bc2049` (1.7.1). Everything after is local only.
**Uncommitted:** 1.7.2 and 1.7.3 work (released on Nexus from this tree), harness files, F1 fixes, docs.

**Released:** 1.7.3 on Nexus for game 1.5.7 and 1.4.8. Installed game: 1.5.7.
**Harness:** adopted (D-001). Roles proposed (D-002), owner to confirm.
**F1 (1.7.4 fixes):** built, not deployed, not checked in game. See `CHANGELOG.md` [Unreleased] and `docs/notes/nexus-feedback.md`.
**Roadmap:** `docs/roadmap.md`. Three themes proposed; the order is open (D-003).

**Checks:** R1: build 0 errors, 32 warnings (baseline); 22 unit checks pass. R2: 0 missing `lmmi_*` ids. L4: OK. R4: not run.
**Open for the owner:** D-002 roles. D-003 which theme first. Commit the working tree? Deploy F1 to test?
**Open low / medium:** RBM fistfight damage unchecked. Procedural Scenes bridge unchecked. Localization helper scripts (`loc2.py`, `locsync.py`) were lost with an old temp folder; rebuild them in `tools/` before the next text change.

## Next brief
1. Owner in game (R4), after `deploy-mod.ps1 -Debug`: a castle bout with a companion following (he stands aside, is not attacked, follows again after); guards in a town held by your culture but founded by another; MCM "Lock settlement menus" off in an unknown town (menus, recruiting, portraits all open); street events still fire.
2. If the owner picks "Faces": plan slice S1 (brawl rules and companion stance). Run the gatekeeper first. Read `docs/roadmap.md` S1 and `Behaviors/FistfightEquipment.cs`. Expect HARNESS YES only if a saved key is added.
3. Bump the version to 1.7.4 and build the zip only when the owner asks.

## Review brief
`git diff -- Contacts/SpeakerCulture.cs Behaviors/CastleYardBouts.cs Behaviors/GuardDialogsBehavior.cs Behaviors/DisableMenuBehavior.cs Settings/LmmiSettingsProvider.cs`. Question: can a benched companion end a bout on the wrong team? Verdict plus at most 5 findings.
