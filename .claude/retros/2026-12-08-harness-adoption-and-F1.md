# Retrospective: harness adoption and step F1 (Nexus feedback fixes)

## Task
Adopt agent-harness-v2 in LMMI, fix four player reports, and write a gameplay roadmap.

## Skills
- grill-me: helped. Pre-step verdict HARNESS NO, GRILL-ME YES with two questions on the bout's end path. Both were settled by grep in two minutes.
- joker: helped. The reviewer found the same culture rule left in `CheerLine` (Q1). Fixed.
- catwoman: helped. One medium finding was rejected on evidence (see Settled findings).
- robin: used informally for N5. The cause was traced in decompiled `FollowAgentBehavior` before the fix was written.
- batman, alfred: not triggered.

## Settled findings (review of F1)
- S1 - Benched companions may be restored to a stale team object - rejected - vanilla `MissionFightHandler.ResetTeamsForFightAndDuel` (decompiled 1.5.7, lines 252-275) itself leaves the player on `new Team(old.MBTeam, None, mission)` after every fight while companions stay on the original `PlayerTeam`; restoring the saved object reproduces that state. R4 still has to confirm in game.
- S2 - `CheerLine` still read `_castle.Culture` - fixed - now uses `SpeakerCulture`.
- S3 - A local guard under the player's people gets GrudgingRespect, not Kin - rejected - by design: he is not kin, and he does not sneer at his lord's people.
- S4 - Other discovery gates may bypass `HasAccessToSettlement` - rejected for now - grep shows the access data is read only in `HasAccessToSettlement` and `HasFeatureAccess`; R4 covers the rest.

## What went wrong
- The harness README says not to copy `README.md`, but `CLAUDE.md.template` and `grill-me/SKILL.md` point at "the six-step cycle in `README.md`". Evidence: `README.md` step 1; `grill-me/SKILL.md` line 39. Worked around: copied it as `docs/harness.md` and changed the two references in this project.
- `scripts/harness_config.json` ships with placeholders and no Claude CLI example that matches Claude Code's JSON output. Copied the Codex block from another project. The Claude entry is not set up.
- The pre-step gatekeeper cost 54k tokens (Haiku) for an 8-line verdict. Most of it is fixed context. Evidence: subagent usage line.
- Two localization helper scripts lived only in a temp folder and are gone. Evidence: old scratchpad path no longer exists.
- First draft used `Team.Invalid`; the repository and vanilla both use `new Team(MBTeam.InvalidTeam, None, mission)`. Caught before the build was final.
- No decompiled sources are kept, so each engine fact costs a decompile run.

## Process check
- Work, reading or an investigation that was not needed or was repeated: no.
- An instruction that caused wrong or unexpected behavior: yes. "Do not copy README.md" against two references to it (above).
- A missing instruction or project fact that caused trouble: yes. Nothing said which game version is installed; the summary said 1.4.8, the game is 1.5.7. Now in `docs/engine-facts.md`.
- A repeated review or handoff that added no value: no.

## Where the fix belongs
- harness kit `README.md`: say where the six-step cycle lives in the target project. Owner to approve (it is the owner's kit).
- harness kit `scripts/harness_config.json`: add a filled Claude Code example. Owner to approve.
- docs `docs/RULES.md`: consider a rule that the gatekeeper for a HARNESS NO candidate runs on the cheapest model with only the step text. Wait for a second session before changing it.
- code `tools/`: rebuild the localization add and sync scripts inside the repository.

## Stats
One planner session (tokens unknown). Subagents: gatekeeper Haiku 54k, reviewer Sonnet 69k. Iterations: 1 per step. Final R1: 0 errors, 32 warnings (baseline), 22 unit checks.

## Developer notes
