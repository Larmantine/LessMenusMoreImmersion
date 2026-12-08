# Decision ledger (append only)

Add one entry per T2 or T3 decision. Never read the whole file. Find entries with `.claude/decisions/INDEX.md`.
Heading format must stay `## D-<nnn> - <title>` (the index script reads it).

## D-001 - Adopt agent-harness-v2 as the LMMI workflow

T2 - Accepted - owner, 2026-12-08 ("lets adopt agent-harness-v2 in our workflow")

### Choice
1. Copy the kit from `C:\Projectsgent-harness-v2` (game-mod profile). The cycle text lives in `docs/harness.md`.
2. Hooks run from `.claude/settings.json`. Existing root docs (BACKLOG, TESTING, FEATURES, DESIGN_*) stay where they are.

### Reason
One repeatable process across sessions and tools; state in the repository, not in chat summaries.

## D-002 - Roles and worker tools

T2 - Proposed - planner, 2026-12-08 (owner to confirm)

### Choice
1. Planner and checker: the Claude Code main session. Coder: a Sonnet subagent with a narrow brief; the planner codes steps of 3 files or fewer.
2. Plan-check and code review: Codex CLI through `scripts/run_agent.py` (a different model family than the coder).
3. In-game checks (R4): the owner.

### Reason
Matches how 1.7.0 was built (narrow Sonnet briefs cost a third of large ones) and how 1.7.2/1.7.3 were built (Codex).

## D-003 - Which theme comes after 1.7.4

T2 - Open - planner asked the owner, 2026-12-08

### Choice
1. Open. Options: "Faces" (people who persist, companions take part), "Your Own Hall" (late game in your fief), "The Calendar" (scheduled events, in-person trade).
2. Planner recommends "Faces", starting with slice S1 (brawl rules).

### Reason
Five of eight Nexus reports are about fights in scenes and three about companions (`docs/notes/nexus-feedback.md`).

## D-004 - A switch that turns the menu locks off

T2 - Accepted on evidence, owner to confirm - planner, 2026-12-08

### Choice
1. MCM `LockSettlementMenus`, default on. Off opens discovery, recruiting arrangements and portrait actions together.

### Reason
A player asked for events without locks (N7). The market analysis (section 7) found no complete switch. The default keeps the mod's design.
