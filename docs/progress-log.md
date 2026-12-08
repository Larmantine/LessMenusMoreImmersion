# Progress log (append only)

Add at most 10 lines per step. Never rewrite old lines. Never read this file in full.

## meta-harness-01 - 2026-12-08
- Changed: adopted agent-harness-v2 (game-mod profile). CLAUDE.md, AGENTS.md, docs/RULES.md, STATE, engine facts, one path rule, hooks, skills, config. D-001, D-002.
- R1: build 0 errors (32 warnings, baseline), 22 unit checks. L4: OK. Each hook run once by hand.
- Gatekeeper: none (process step). Open: owner confirms roles (D-002).

## F1 - 2026-12-08
- Changed: garrison speaks as its own culture (SpeakerCulture); castle bouts bench companions; castles never lock town-only features; MCM LockSettlementMenus (D-004).
- R1: build 0 errors (32 warnings), 22 unit checks. R2: 0 missing lmmi ids. R4: not run.
- Gatekeeper: pre HARNESS NO / GRILL-ME YES (2 questions, settled by grep). Post: MATCHED. Review: 1 fixed, 3 rejected (retro).
- Also written: docs/roadmap.md, docs/notes/nexus-feedback.md. Open: D-003 theme order; in-game check.
