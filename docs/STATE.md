# Current state (read this first, keep it under 40 lines)

Updated: 2026-12-08 (S1-brawl-01 done at R1).

**Branch:** `beingKnown`, 3 commits ahead of origin (8cbeec2, 400d1c0, 6a19516). Not pushed.
**Uncommitted:** all of S1 (code, tests, strings, plan, docs, retro) and ledger entries D-005, D-006.

**Released:** 1.7.3 on Nexus for game 1.5.7 and 1.4.8. Installed game: 1.5.7. Nothing newer is deployed.
**Harness:** adopted (D-001). Roles accepted (D-005). Codex reviewer does not work yet (see `docs/engine-facts.md#tools-checked-2026-12-08`).
**F1 (1.7.4 fixes):** committed. Not checked in game (owner: no test for now).
**Theme:** release 1.8 "Faces" (D-005). Roadmap: `docs/roadmap.md`.
**S1 (brawl rules, companion stance):** built and reviewed. Plan and settled findings: `docs/plans/S1-brawl-rules.md`.

**Checks:** R1: build 0 errors, 32 warnings (baseline); 54 unit checks. R2: 0 missing `lmmi_*` ids. L4: OK. R4: not run for F1 or S1.
**Open for the owner:** D-006 steel costs (-2 standing, +5 crime per death). A Codex model name the account accepts. Commit S1? Push?
**Open low / medium:** four unchecked engine facts (`docs/engine-facts.md`, Unchecked): RBM damage, Procedural Scenes bridge, Killed versus unconscious in town fights, a benched companion staying benched. Localization helper scripts lost; strings are added by hand.

## Next brief
1. Slice F2 "event kit": run the gatekeeper (expect HARNESS YES: many files, unclear boundaries). Then research before a plan: list the staging helpers in `Behaviors/StreetEventsBehavior.cs` with `grep -n "internal static\|private static"` (never read the file in full), and count their callers in other files. Write the facts to `docs/notes/F2-event-kit.md`.
2. Plan F2 in `docs/plans/`. Goal: one street event is one small file; outcome maths is engine-free with tests. No behaviour change. An independent plan-check must say READY before code.
3. When the owner agrees to test: deploy with `deploy-mod.ps1 -Debug` and walk the R4 lists in `docs/plans/S1-brawl-rules.md` and the F1 list in the progress log.

## Review brief
None open. S1 was reviewed; findings are settled in its plan.
